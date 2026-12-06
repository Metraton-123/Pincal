using System;
using System.IO;
using System.Net.NetworkInformation;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Microsoft.Web.WebView2.Core;

namespace PinCal
{
    public partial class MainWindow : Window
    {
        private bool _isLocked = false;
        private bool _isLoadedSuccessfully = false;
        private bool _isRetrying = false;
        private const string CalendarUrl = "https://calendar.google.com/calendar/u/0/r";

        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            DesktopPinner.PinToDesktop(this);

            string userDataFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "PinCal", "WebView2Data");
            var env = await CoreWebView2Environment.CreateAsync(null, userDataFolder);
            await CalendarWebView.EnsureCoreWebView2Async(env);
            CalendarWebView.CoreWebView2.Settings.AreDefaultContextMenusEnabled = true;

            CalendarWebView.CoreWebView2.NewWindowRequested += (s, args) =>
            {
                args.Handled = true;
                CalendarWebView.CoreWebView2.Navigate(args.Uri);
            };

            // 监听加载结果：失败则每 5 秒自动重试
            CalendarWebView.CoreWebView2.NavigationCompleted += async (s, args) =>
            {
                if (args.IsSuccess)
                {
                    _isLoadedSuccessfully = true;
                    _isRetrying = false;
                }
                else if (!_isRetrying)
                {
                    _isRetrying = true;
                    await Task.Delay(5000);
                    _isRetrying = false;
                    if (!_isLoadedSuccessfully)
                    {
                        CalendarWebView.CoreWebView2?.Navigate(CalendarUrl);
                    }
                }
            };

            // 监听系统网络恢复：断网重连后立刻重新加载
            NetworkChange.NetworkAvailabilityChanged += (s, args) =>
            {
                if (args.IsAvailable && !_isLoadedSuccessfully)
                {
                    Dispatcher.Invoke(() => CalendarWebView.CoreWebView2?.Navigate(CalendarUrl));
                }
            };

            // 智能开机延迟：仅在开机 2 分钟内自动延迟 5 秒，等 Wi-Fi 和代理软件就绪
            if (Environment.TickCount64 < 120_000)
            {
                await Task.Delay(5000);
            }

            CalendarWebView.CoreWebView2.Navigate(CalendarUrl);
        }

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (!_isLocked && e.ChangedButton == MouseButton.Left) DragMove();
        }

        private void BtnLock_Click(object sender, RoutedEventArgs e)
        {
            _isLocked = !_isLocked;
            BtnLock.Content = _isLocked ? "🔒 已锁定" : "🔓 未锁定";
            ResizeMode = _isLocked ? ResizeMode.NoResize : ResizeMode.CanResizeWithGrip;
            CalendarWebView.IsEnabled = !_isLocked; // 锁定时彻底禁止日历界面交互与编辑
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            if (_isLoadedSuccessfully)
            {
                CalendarWebView.CoreWebView2?.Reload();
            }
            else
            {
                CalendarWebView.CoreWebView2?.Navigate(CalendarUrl);
            }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e) => Application.Current.Shutdown();
    }
}

using System;
using System.IO;
using System.Windows;
using System.Windows.Input;
using Microsoft.Web.WebView2.Core;

namespace PinCal
{
    public partial class MainWindow : Window
    {
        private bool _isLocked = false;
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

        private void BtnRefresh_Click(object sender, RoutedEventArgs e) => CalendarWebView.CoreWebView2?.Reload();
        private void BtnClose_Click(object sender, RoutedEventArgs e) => Application.Current.Shutdown();
    }
}

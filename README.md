# PinCal

<p align="center">
  <a href="#简体中文">简体中文</a> •
  <a href="#english">English</a> •
  <a href="#deutsch">Deutsch</a> •
  <a href="#français">Français</a>
</p>

---

## 简体中文

一款轻量级 Windows 桌面工具，将 **Google 日历** 直接固定在桌面底层，随时查看日程且不遮挡日常工作窗口。

### ✨ 核心特性
- **固定在桌面底层**：窗口始终垫在所有普通软件下方，不抢占焦点，不在 `Alt + Tab` 中显示，且按 `Win + D` 返回桌面时依然稳稳停留。
- **防误触锁定模式**：一键切换 `🔓 未锁定` / `🔒 已锁定`。锁定后禁止拖拽、缩放以及日历页面的点击编辑，防止误触修改日程。
- **原生登录态持久化**：基于 Microsoft WebView2，登录一次 Google 账号后自动保存本地缓存，下次启动无需重复登录。
- **单窗口防跳出**：自动拦截网页新窗口弹窗，登录和日程操作全部保留在 PinCal 窗口内部。
- **极简轻量**：基于 .NET 8.0 + WPF 构建，支持打包为单个便携 `.exe` 文件。

### 🚀 快速使用

**方式一：直接下载成品（推荐）**
1. 前往 **[Releases](https://github.com/Metraton-123/Pincal/releases)** 页面下载最新的 `PinCal.exe`。
2. 双击运行，在窗口内登录你的 Google 账号。
3. 拖动顶部标题栏调整好位置和大小后，点击右上角 **🔓 未锁定** 切换为 **🔒 已锁定** 即可。

> **开机自启**：右键 `PinCal.exe` 创建快捷方式 -> 按 `Win + R` 输入 `shell:startup` 回车 -> 将快捷方式拖入该文件夹即可。

**方式二：从源码编译**
- 环境要求：Windows 10/11 (x64)、[.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)、Edge WebView2 Runtime。
```powershell
git clone [https://github.com/Metraton-123/Pincal.git](https://github.com/Metraton-123/Pincal.git)
cd Pincal
dotnet run

# 打包为单文件 exe
dotnet publish -c Release -r win-x64 -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true --self-contained false

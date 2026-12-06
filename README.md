# PinCal

[简体中文](#简体中文) • [English](#english) • [Deutsch](#deutsch) • [Français](#français)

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
```

### 🛠️ 技术栈
- .NET 8.0 / WPF / Microsoft.Web.WebView2 / Windows API (`SetWindowLongPtr`, `SetWindowPos`, `HwndSource`)

---

## English

A lightweight Windows desktop utility that pins **Google Calendar** directly to your desktop layer, keeping your schedule visible without interrupting your workflow.

### ✨ Features
- **Pinned to Desktop Layer**: Stays strictly behind all normal application windows, hidden from `Alt + Tab`, and resists `Win + D` (Show Desktop).
- **Read-Only Lock Mode**: Toggle between `🔓 Unlocked` and `🔒 Locked`. When locked, dragging, resizing, and clicking/editing inside the calendar are disabled to prevent accidental changes.
- **Persistent Login**: Powered by Microsoft WebView2. Sign in to your Google account once and your session is cached locally.
- **Single-Window Containment**: Intercepts popup/new-window requests so authentication and calendar navigation stay inside PinCal.
- **Lightweight & Portable**: Built with .NET 8.0 + WPF, publishable as a single standalone `.exe`.

### 🚀 Quick Start

**Option 1: Download Pre-built Binary (Recommended)**
1. Download the latest `PinCal.exe` from the **[Releases](https://github.com/Metraton-123/Pincal/releases)** page.
2. Run `PinCal.exe` and sign in to your Google account.
3. Drag the title bar to position and resize the window, then click **🔓 Unlocked** to lock it in place.

> **Run at Startup**: Create a shortcut to `PinCal.exe` -> press `Win + R`, type `shell:startup`, hit Enter -> move the shortcut into that folder.

**Option 2: Build from Source**
- Requirements: Windows 10/11 (x64), [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0), Edge WebView2 Runtime.

```powershell
git clone [https://github.com/Metraton-123/Pincal.git](https://github.com/Metraton-123/Pincal.git)
cd Pincal
dotnet run

# Publish as a single-file executable
dotnet publish -c Release -r win-x64 -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true --self-contained false
```

### 🛠️ Tech Stack
- .NET 8.0 / WPF / Microsoft.Web.WebView2 / Windows API (`SetWindowLongPtr`, `SetWindowPos`, `HwndSource`)

---

## Deutsch

Ein leichtgewichtiges Windows-Desktop-Tool, das **Google Kalender** direkt auf der Desktop-Ebene anheftet, damit deine Termine immer im Blick bleiben, ohne andere Fenster zu verdecken.

### ✨ Funktionen
- **Auf der Desktop-Ebene fixiert**: Bleibt dauerhaft hinter allen normalen Programmfenstern, erscheint nicht in `Alt + Tab` und bleibt auch bei `Win + D` (Desktop anzeigen) sichtbar.
- **Schreibgeschützter Sperrmodus**: Wechsel per Klick zwischen `🔓 Entsperrt` und `🔒 Gesperrt`. Im gesperrten Zustand sind Verschieben, Größenänderung sowie Klicks und Bearbeitungen im Kalender deaktiviert.
- **Dauerhafte Anmeldung**: Basiert auf Microsoft WebView2. Nach einmaliger Anmeldung wird die Google-Sitzung lokal gespeichert.
- **Kein Ausbrechen in neue Fenster**: Popups und neue Fenster werden abgefangen, sodass Anmeldung und Navigation vollständig in PinCal bleiben.
- **Leichtgewichtig & Portabel**: Entwickelt mit .NET 8.0 + WPF, als einzelne `.exe`-Datei paketierbar.

### 🚀 Schnellstart

**Option 1: Fertige Version herunterladen (Empfohlen)**
1. Lade die neueste `PinCal.exe` unter **[Releases](https://github.com/Metraton-123/Pincal/releases)** herunter.
2. Starte `PinCal.exe` und melde dich mit deinem Google-Konto an.
3. Positioniere und skaliere das Fenster über die Titelleiste und aktiviere anschließend den Sperrmodus.

> **Autostart**: Verknüpfung zu `PinCal.exe` erstellen -> `Win + R` drücken, `shell:startup` eingeben und bestätigen -> Verknüpfung in den Ordner verschieben.

**Option 2: Aus dem Quellcode kompilieren**
- Voraussetzungen: Windows 10/11 (x64), [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0), Edge WebView2 Runtime.

```powershell
git clone [https://github.com/Metraton-123/Pincal.git](https://github.com/Metraton-123/Pincal.git)
cd Pincal
dotnet run

# Als einzelne .exe-Datei veröffentlichen
dotnet publish -c Release -r win-x64 -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true --self-contained false
```

### 🛠️ Technologie-Stack
- .NET 8.0 / WPF / Microsoft.Web.WebView2 / Windows API (`SetWindowLongPtr`, `SetWindowPos`, `HwndSource`)

---

## Français

Un utilitaire Windows léger qui épingle **Google Agenda** directement sur le bureau, vous permettant de consulter votre emploi du temps en un coup d'œil sans gêner vos fenêtres actives.

### ✨ Fonctionnalités
- **Épinglé en arrière-plan du bureau** : Reste en permanence derrière toutes les fenêtres classiques, invisible dans `Alt + Tab`, et résiste au raccourci `Win + D` (Afficher le bureau).
- **Mode verrouillage anti-fausse manipulation** : Basculez entre `🔓 Déverrouillé` et `🔒 Verrouillé`. Une fois verrouillé, le déplacement, le redimensionnement et l'édition dans l'agenda sont désactivés.
- **Session persistante** : Propulsé par Microsoft WebView2. Connectez-vous une seule fois à votre compte Google ; vos identifiants sont mis en cache localement.
- **Navigation confinée** : Intercepte les nouvelles fenêtres et popups afin que toute l'expérience reste dans la fenêtre PinCal.
- **Léger et portable** : Développé avec .NET 8.0 + WPF, compilable en un seul fichier `.exe`.

### 🚀 Démarrage rapide

**Option 1 : Télécharger l'exécutable (Recommandé)**
1. Téléchargez la dernière version de `PinCal.exe` dans la section **[Releases](https://github.com/Metraton-123/Pincal/releases)**.
2. Lancez `PinCal.exe` et connectez-vous à votre compte Google.
3. Ajustez la position et la taille via la barre de titre, puis activez le mode verrouillé.

> **Démarrage automatique** : Créez un raccourci de `PinCal.exe` -> appuyez sur `Win + R`, tapez `shell:startup` puis Entrée -> déplacez le raccourci dans ce dossier.

**Option 2 : Compiler depuis les sources**
- Prérequis : Windows 10/11 (x64), [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0), Edge WebView2 Runtime.

```powershell
git clone [https://github.com/Metraton-123/Pincal.git](https://github.com/Metraton-123/Pincal.git)
cd Pincal
dotnet run

# Compiler en fichier .exe unique
dotnet publish -c Release -r win-x64 -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true --self-contained false
```

### 🛠️ Stack technique
- .NET 8.0 / WPF / Microsoft.Web.WebView2 / API Windows (`SetWindowLongPtr`, `SetWindowPos`, `HwndSource`)

---

## 📄 License

MIT License

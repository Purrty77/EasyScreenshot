# EasyScreenshot

EasyScreenshot is a simple Windows screenshot tool built for one job: press your screenshot key, drag over the area you want, and instantly save the image.

It runs quietly in the system tray, supports custom keybinds, can launch with Windows, and includes a one-file installer for easy sharing.

## How It Works

1. Launch EasyScreenshot.
2. It stays in the system tray instead of opening a big main window.
3. Press the screenshot key you configured.
4. Drag to select the zone you want to capture.
5. The screenshot is saved to `Pictures\EasyScreenshot` and copied to the clipboard.

## Features

- Tray-based app with a lightweight startup experience
- Region selection capture
- Custom screenshot hotkey
- Optional launch on Windows startup
- Quiet bottom-right notifications
- Clipboard copy after every screenshot
- One-file installer
- Installed app entry with uninstall support

## Project Structure

- `EasyScreenshot`
  The main Windows Forms screenshot application.
- `EasyScreenshot.Setup`
  The installer and uninstaller application.
- `build-installer.ps1`
  Builds the app and packages the installer.

## Build the App

```powershell
dotnet build .\EasyScreenshot\EasyScreenshot.csproj
```

## Build the Installer

```powershell
powershell -ExecutionPolicy Bypass -File .\build-installer.ps1
```

The generated installer is written to:

```text
artifacts\installer\EasyScreenshot.Setup.exe
```

## Installation

The installer places the application in:

```text
C:\Program Files\EasyScreenshot
```

User settings are stored in:

```text
%LocalAppData%\EasyScreenshot
```

Screenshots are saved in:

```text
Pictures\EasyScreenshot
```

## Safety And Open Source

EasyScreenshot is open source, so the full source code is available in this repository for inspection.

The app is intentionally small and local-first:

- it captures screenshots on your own machine
- it saves files locally
- it stores settings locally
- it does not need an online service to work

That makes it easy to review, build yourself, and verify what it does.

## Notes

- Some keys may already be reserved by Windows or another app.
- `PrintScreen` can conflict with Windows screen capture shortcuts.
- For some exclusive full-screen games, Windows may still limit how desktop notifications appear above the game window.

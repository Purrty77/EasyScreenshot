# EasyScreenshot

EasyScreenshot is a lightweight Windows screenshot app with tray access, a selectable capture region, custom hotkeys, startup control, and a bundled installer.

## Projects
- `EasyScreenshot`: the main screenshot application
- `EasyScreenshot.Setup`: the Windows installer/uninstaller

## Build the app
```powershell
dotnet build .\EasyScreenshot\EasyScreenshot.csproj
```

## Build the installer
```powershell
powershell -ExecutionPolicy Bypass -File .\build-installer.ps1
```

The final installer is written to `artifacts\installer\EasyScreenshot.Setup.exe`.

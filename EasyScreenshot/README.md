# EasyScreenshot

Small Windows screenshot tool built with WinForms.

## What it does

- Runs in the system tray.
- Listens for the `PrintScreen` key.
- Lets you drag a rectangle over the screen.
- Saves the result as a `.png` in `Pictures\EasyScreenshot`.
- Copies the captured image to the clipboard when possible.

## Run it

```powershell
dotnet run
```

## Important note about PrintScreen

Windows can reserve the `PrintScreen` key for Snipping Tool.

If pressing `PrintScreen` does not open EasyScreenshot, disable this Windows setting and restart the app:

`Settings -> Accessibility -> Keyboard -> Use the Print Screen key to open screen capture`

using System.Drawing.Imaging;
using Microsoft.Win32;

namespace EasyScreenshot;

internal sealed class ScreenshotApplicationContext : ApplicationContext
{
    private readonly MainForm mainForm;

    public ScreenshotApplicationContext()
    {
        mainForm = new MainForm();
        mainForm.ExitRequested += (_, _) => ExitThread();
        mainForm.BeginInvoke(mainForm.ShowStartupToast);
    }

    protected override void ExitThreadCore()
    {
        mainForm.Dispose();
        base.ExitThreadCore();
    }
}

internal sealed class MainForm : Form
{
    private const int HotkeyId = 1;
    private const int WmHotkey = 0x0312;

    private readonly NotifyIcon notifyIcon;
    private readonly AppSettings settings;
    private bool isCaptureInProgress;
    private bool startupToastShown;
    private Keys currentHotkey;

    public event EventHandler? ExitRequested;

    public MainForm()
    {
        settings = AppSettings.Load();
        currentHotkey = settings.ScreenshotKey;
        ApplyStartupRegistration(settings.LaunchOnStartup);

        ShowInTaskbar = false;
        FormBorderStyle = FormBorderStyle.FixedToolWindow;
        WindowState = FormWindowState.Minimized;
        Opacity = 0;

        var menu = new ContextMenuStrip();
        menu.Items.Add("Take screenshot", null, (_, _) => BeginCapture());
        menu.Items.Add("Settings", null, (_, _) => OpenSettings());
        menu.Items.Add("Exit", null, (_, _) => ExitRequested?.Invoke(this, EventArgs.Empty));

        notifyIcon = new NotifyIcon
        {
            Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath) ?? SystemIcons.Application,
            Text = "EasyScreenshot",
            Visible = true,
            ContextMenuStrip = menu
        };
        notifyIcon.DoubleClick += (_, _) => BeginCapture();

        // Force creation of the native window so the global hotkey has a target.
        _ = Handle;
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        RegisterCurrentHotkey(showFailureMessage: true);
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == WmHotkey && m.WParam == HotkeyId)
        {
            BeginCapture();
            return;
        }

        base.WndProc(ref m);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            notifyIcon.Visible = false;
            notifyIcon.Dispose();
        }

        if (IsHandleCreated)
        {
            NativeMethods.UnregisterHotKey(Handle, HotkeyId);
        }

        base.Dispose(disposing);
    }

    public void ShowStartupToast()
    {
        if (startupToastShown)
        {
            return;
        }

        startupToastShown = true;
        using var toast = StartupToastForm.CreateStartupToast();
        toast.ShowDialog();
    }

    private void OpenSettings()
    {
        using var settingsForm = new SettingsForm(currentHotkey, settings.LaunchOnStartup);
        if (settingsForm.ShowDialog() != DialogResult.OK || settingsForm.SelectedHotkey is not Keys selectedHotkey)
        {
            return;
        }

        var hotkeyChanged = selectedHotkey != currentHotkey;
        var startupChanged = settingsForm.LaunchOnStartup != settings.LaunchOnStartup;

        if (!hotkeyChanged && !startupChanged)
        {
            return;
        }

        var previousHotkey = currentHotkey;

        if (hotkeyChanged && !TryUpdateHotkey(selectedHotkey))
        {
            MessageBox.Show(
                $"The key '{FormatKeyName(selectedHotkey)}' is already used by another app or Windows shortcut. Please choose a different key.",
                "EasyScreenshot Settings",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        settings.ScreenshotKey = selectedHotkey;
        settings.LaunchOnStartup = settingsForm.LaunchOnStartup;
        settings.Save();
        ApplyStartupRegistration(settings.LaunchOnStartup);

        using var toast = StartupToastForm.CreateSettingsToast(
            hotkeyChanged
                ? $"{FormatKeyName(previousHotkey)} -> {FormatKeyName(selectedHotkey)}"
                : $"Startup {(settings.LaunchOnStartup ? "enabled" : "disabled")}");
        toast.ShowDialog();
    }

    private void BeginCapture()
    {
        if (isCaptureInProgress)
        {
            return;
        }

        isCaptureInProgress = true;

        try
        {
            using var fullScreenshot = CaptureVirtualScreen();
            using var overlay = new SelectionOverlayForm(fullScreenshot);

            if (overlay.ShowDialog() == DialogResult.OK && overlay.SelectedRegion is Rectangle region)
            {
                SaveSelection(fullScreenshot, region);
            }
        }
        finally
        {
            isCaptureInProgress = false;
        }
    }

    private static Bitmap CaptureVirtualScreen()
    {
        var bounds = SystemInformation.VirtualScreen;
        var bitmap = new Bitmap(bounds.Width, bounds.Height);

        using var graphics = Graphics.FromImage(bitmap);
        graphics.CopyFromScreen(bounds.Location, Point.Empty, bounds.Size);

        return bitmap;
    }

    private static void SaveSelection(Bitmap fullScreenshot, Rectangle selectedRegion)
    {
        var safeRegion = Rectangle.Intersect(
            new Rectangle(Point.Empty, fullScreenshot.Size),
            selectedRegion);

        if (safeRegion.Width <= 0 || safeRegion.Height <= 0)
        {
            return;
        }

        using var result = fullScreenshot.Clone(safeRegion, fullScreenshot.PixelFormat);

        var targetFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyPictures),
            "EasyScreenshot");

        Directory.CreateDirectory(targetFolder);

        var fileName = $"Screenshot_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.png";
        var filePath = Path.Combine(targetFolder, fileName);
        result.Save(filePath, ImageFormat.Png);

        try
        {
            Clipboard.SetImage(result);
        }
        catch
        {
            // Clipboard access can fail if another app is locking it.
        }

        var shortPath = filePath.Length > 46
            ? "..." + filePath[^43..]
            : filePath;

        using var toast = StartupToastForm.CreateScreenshotToast(
            shortPath,
            "It is also copied to your clipboard.");
        toast.ShowDialog();
    }

    private bool TryUpdateHotkey(Keys newHotkey)
    {
        if (IsHandleCreated)
        {
            NativeMethods.UnregisterHotKey(Handle, HotkeyId);
        }

        if (NativeMethods.RegisterHotKey(Handle, HotkeyId, 0, (uint)newHotkey))
        {
            currentHotkey = newHotkey;
            return true;
        }

        NativeMethods.RegisterHotKey(Handle, HotkeyId, 0, (uint)currentHotkey);
        return false;
    }

    private void RegisterCurrentHotkey(bool showFailureMessage)
    {
        if (NativeMethods.RegisterHotKey(Handle, HotkeyId, 0, (uint)currentHotkey))
        {
            return;
        }

        if (showFailureMessage)
        {
            MessageBox.Show(
                $"EasyScreenshot could not register the {FormatKeyName(currentHotkey)} hotkey.\n\nPlease choose a different key in Settings, or free that key and restart the app.",
                "EasyScreenshot",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    private static string FormatKeyName(Keys key) => key switch
    {
        Keys.Snapshot => "PrintScreen",
        _ => key.ToString()
    };

    private static void ApplyStartupRegistration(bool enabled)
    {
        try
        {
            using var runKey = Registry.CurrentUser.OpenSubKey(
                @"Software\Microsoft\Windows\CurrentVersion\Run",
                writable: true);

            if (enabled)
            {
                runKey?.SetValue("EasyScreenshot", $"\"{Application.ExecutablePath}\"");
            }
            else
            {
                runKey?.DeleteValue("EasyScreenshot", throwOnMissingValue: false);
            }
        }
        catch
        {
            // If startup registration fails, the app still works normally.
        }
    }
}

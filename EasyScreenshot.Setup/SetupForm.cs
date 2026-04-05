using System.Diagnostics;
using System.Reflection;
using Microsoft.Win32;

namespace EasyScreenshot.Setup;

internal sealed class SetupForm : Form
{
    private const string InstallFolderName = "EasyScreenshot";
    private const string EmbeddedPayloadName = "EasyScreenshot.Payload.exe";
    private const string ProductDisplayName = "EasyScreenshot";
    private const string PublisherName = "EasyScreenshot";
    private const string UninstallRegistryKey = @"Software\Microsoft\Windows\CurrentVersion\Uninstall\EasyScreenshot";

    private readonly Label statusLabel;
    private readonly Button actionButton;
    private readonly CheckBox launchCheckBox;
    private readonly bool uninstallMode;

    public SetupForm(string[] args)
    {
        uninstallMode = args.Any(arg => string.Equals(arg, "/uninstall", StringComparison.OrdinalIgnoreCase));

        Text = "EasyScreenshot Setup";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(460, 280);
        BackColor = Color.White;
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);

        var titleLabel = new Label
        {
            Text = uninstallMode ? "Uninstall EasyScreenshot" : "Install EasyScreenshot",
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(24, 24)
        };

        var subtitleLabel = new Label
        {
            Text = uninstallMode
                ? "Remove EasyScreenshot from this computer, including its program files and shortcuts."
                : "A simple screenshot tool with tray access, custom hotkeys, and automatic startup support.",
            Font = new Font("Segoe UI", 9.5f),
            AutoSize = false,
            Location = new Point(24, 64),
            Size = new Size(408, 42)
        };

        var installPathTitle = new Label
        {
            Text = uninstallMode ? "Installed location" : "Install location",
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(24, 118)
        };

        var installPathValue = new Label
        {
            Text = GetInstallPath(),
            Font = new Font("Consolas", 10),
            AutoSize = false,
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.FromArgb(247, 249, 252),
            Location = new Point(24, 142),
            Size = new Size(408, 32),
            Padding = new Padding(8, 7, 8, 0)
        };

        launchCheckBox = new CheckBox
        {
            Text = "Launch EasyScreenshot after install",
            Checked = true,
            AutoSize = true,
            Location = new Point(24, 190),
            Visible = !uninstallMode
        };

        statusLabel = new Label
        {
            Text = uninstallMode ? "Ready to uninstall." : "Ready to install.",
            Font = new Font("Segoe UI", 9),
            AutoSize = false,
            ForeColor = Color.FromArgb(66, 76, 92),
            Location = new Point(24, 222),
            Size = new Size(250, 24)
        };

        actionButton = new Button
        {
            Text = uninstallMode ? "Uninstall" : "Install",
            Location = new Point(336, 218),
            Size = new Size(96, 34)
        };
        actionButton.Click += ActionButtonOnClick;

        Controls.Add(titleLabel);
        Controls.Add(subtitleLabel);
        Controls.Add(installPathTitle);
        Controls.Add(installPathValue);
        Controls.Add(launchCheckBox);
        Controls.Add(statusLabel);
        Controls.Add(actionButton);
    }

    private async void ActionButtonOnClick(object? sender, EventArgs e)
    {
        actionButton.Enabled = false;
        statusLabel.Text = uninstallMode ? "Uninstalling EasyScreenshot..." : "Installing EasyScreenshot...";

        try
        {
            if (uninstallMode)
            {
                await UninstallAsync();
            }
            else
            {
                await InstallAsync();
            }

            Close();
        }
        catch (Exception ex)
        {
            statusLabel.Text = uninstallMode ? "Uninstall failed." : "Installation failed.";
            MessageBox.Show(
                $"The setup could not complete the operation.\n\n{ex.Message}",
                "EasyScreenshot Setup",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            actionButton.Enabled = true;
        }
    }

    private async Task InstallAsync()
    {
        var installPath = GetInstallPath();
        Directory.CreateDirectory(installPath);

        var targetExePath = Path.Combine(installPath, "EasyScreenshot.exe");
        var uninstallerPath = Path.Combine(installPath, "Uninstall EasyScreenshot.exe");

        await ExtractPayloadAsync(targetExePath);
        File.Copy(Application.ExecutablePath, uninstallerPath, overwrite: true);

        CreateStartMenuShortcut(targetExePath);
        RegisterInstalledProgram(targetExePath, uninstallerPath);

        statusLabel.Text = "Installation complete.";

        if (launchCheckBox.Checked)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = targetExePath,
                UseShellExecute = true,
                WorkingDirectory = installPath
            });
        }

        MessageBox.Show(
            $"EasyScreenshot was installed to:\n{installPath}",
            "EasyScreenshot Setup",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private static Task UninstallAsync()
    {
        var installPath = GetInstallPath();
        var appExePath = Path.Combine(installPath, "EasyScreenshot.exe");
        var uninstallerPath = Path.Combine(installPath, "Uninstall EasyScreenshot.exe");

        TryStopRunningApp();
        RemoveStartMenuShortcut();
        RemoveStartupRegistration();
        UnregisterInstalledProgram();

        if (File.Exists(appExePath))
        {
            File.Delete(appExePath);
        }

        var currentExecutablePath = Application.ExecutablePath;
        var tempUninstallerPath = Path.Combine(Path.GetTempPath(), $"EasyScreenshot-Uninstall-{Guid.NewGuid():N}.exe");
        File.Copy(currentExecutablePath, tempUninstallerPath, overwrite: true);

        var cleanupCommand =
            $"/c timeout /t 1 /nobreak >nul & del /f /q \"{currentExecutablePath}\" & del /f /q \"{tempUninstallerPath}\" & rmdir /s /q \"{installPath}\"";

        Process.Start(new ProcessStartInfo
        {
            FileName = "cmd.exe",
            Arguments = cleanupCommand,
            CreateNoWindow = true,
            UseShellExecute = false
        });

        MessageBox.Show(
            "EasyScreenshot was removed from this computer.",
            "EasyScreenshot Setup",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);

        return Task.CompletedTask;
    }

    private static async Task ExtractPayloadAsync(string targetExePath)
    {
        await using var resourceStream = Assembly.GetExecutingAssembly()
            .GetManifestResourceStream(EmbeddedPayloadName)
            ?? throw new InvalidOperationException("The app payload is missing from this installer.");

        await using var fileStream = new FileStream(targetExePath, FileMode.Create, FileAccess.Write, FileShare.None);
        await resourceStream.CopyToAsync(fileStream);
    }

    private static void CreateStartMenuShortcut(string targetExePath)
    {
        var programsPath = Environment.GetFolderPath(Environment.SpecialFolder.CommonPrograms);
        var shortcutDirectory = Path.Combine(programsPath, InstallFolderName);
        Directory.CreateDirectory(shortcutDirectory);

        var shortcutPath = Path.Combine(shortcutDirectory, "EasyScreenshot.lnk");

        var shellType = Type.GetTypeFromProgID("WScript.Shell")
            ?? throw new InvalidOperationException("Windows Script Host is unavailable.");

        dynamic shell = Activator.CreateInstance(shellType)
            ?? throw new InvalidOperationException("Could not create the shortcut helper.");

        dynamic shortcut = shell.CreateShortcut(shortcutPath);
        shortcut.TargetPath = targetExePath;
        shortcut.WorkingDirectory = Path.GetDirectoryName(targetExePath);
        shortcut.IconLocation = targetExePath;
        shortcut.Save();
    }

    private static void RemoveStartMenuShortcut()
    {
        var programsPath = Environment.GetFolderPath(Environment.SpecialFolder.CommonPrograms);
        var shortcutDirectory = Path.Combine(programsPath, InstallFolderName);
        var shortcutPath = Path.Combine(shortcutDirectory, "EasyScreenshot.lnk");

        if (File.Exists(shortcutPath))
        {
            File.Delete(shortcutPath);
        }

        if (Directory.Exists(shortcutDirectory) && !Directory.EnumerateFileSystemEntries(shortcutDirectory).Any())
        {
            Directory.Delete(shortcutDirectory);
        }
    }

    private static void RegisterInstalledProgram(string targetExePath, string uninstallerPath)
    {
        using var uninstallKey = Registry.LocalMachine.CreateSubKey(UninstallRegistryKey, writable: true)
            ?? throw new InvalidOperationException("Could not register the installed application.");

        uninstallKey.SetValue("DisplayName", ProductDisplayName);
        uninstallKey.SetValue("Publisher", PublisherName);
        uninstallKey.SetValue("DisplayVersion", "1.1.0");
        uninstallKey.SetValue("InstallLocation", GetInstallPath());
        uninstallKey.SetValue("DisplayIcon", targetExePath);
        uninstallKey.SetValue("UninstallString", $"\"{uninstallerPath}\" /uninstall");
        uninstallKey.SetValue("QuietUninstallString", $"\"{uninstallerPath}\" /uninstall");
        uninstallKey.SetValue("NoModify", 1, RegistryValueKind.DWord);
        uninstallKey.SetValue("NoRepair", 1, RegistryValueKind.DWord);
    }

    private static void UnregisterInstalledProgram()
    {
        Registry.LocalMachine.DeleteSubKeyTree(UninstallRegistryKey, throwOnMissingSubKey: false);
    }

    private static void RemoveStartupRegistration()
    {
        using var runKey = Registry.CurrentUser.OpenSubKey(
            @"Software\Microsoft\Windows\CurrentVersion\Run",
            writable: true);

        runKey?.DeleteValue("EasyScreenshot", throwOnMissingValue: false);
    }

    private static void TryStopRunningApp()
    {
        foreach (var process in Process.GetProcessesByName("EasyScreenshot"))
        {
            try
            {
                process.Kill(entireProcessTree: false);
                process.WaitForExit(3000);
            }
            catch
            {
                // Best effort.
            }
        }
    }

    private static string GetInstallPath() =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), InstallFolderName);
}

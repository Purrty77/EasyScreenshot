namespace EasyScreenshot;

internal sealed class SettingsForm : Form
{
    private readonly TextBox hotkeyTextBox;
    private readonly CheckBox startupCheckBox;
    private Keys currentSelection;

    public Keys? SelectedHotkey { get; private set; }
    public bool LaunchOnStartup { get; private set; }

    public SettingsForm(Keys currentHotkey, bool launchOnStartup)
    {
        currentSelection = currentHotkey;
        LaunchOnStartup = launchOnStartup;

        Text = "EasyScreenshot Settings";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        ShowInTaskbar = false;
        KeyPreview = true;
        ClientSize = new Size(360, 292);
        BackColor = Color.White;

        var titleLabel = new Label
        {
            Text = "Screenshot Keybind",
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(20, 18)
        };

        var descriptionLabel = new Label
        {
            Text = "Click the field below, then press any key you want to use for screenshots.",
            Font = new Font("Segoe UI", 9),
            AutoSize = false,
            Location = new Point(20, 48),
            Size = new Size(320, 40)
        };

        var keyLabel = new Label
        {
            Text = "Screenshot key",
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(20, 96)
        };

        hotkeyTextBox = new TextBox
        {
            ReadOnly = true,
            Location = new Point(20, 120),
            Size = new Size(320, 31),
            Font = new Font("Segoe UI", 10),
            Text = FormatKeyName(currentSelection),
            TextAlign = HorizontalAlignment.Center
        };
        hotkeyTextBox.PreviewKeyDown += (_, e) => e.IsInputKey = true;
        hotkeyTextBox.KeyDown += HotkeyTextBoxOnKeyDown;

        var helperLabel = new Label
        {
            Text = "Examples: PrintScreen, F8, A, 1, Home, Insert, PageUp",
            Font = new Font("Segoe UI", 8.5f),
            ForeColor = Color.FromArgb(95, 104, 118),
            AutoSize = false,
            Location = new Point(20, 158),
            Size = new Size(320, 18),
            TextAlign = ContentAlignment.MiddleCenter
        };

        var printScreenButton = new Button
        {
            Text = "Use PrintScreen",
            Location = new Point(20, 184),
            Size = new Size(130, 28)
        };
        printScreenButton.Click += (_, _) =>
        {
            currentSelection = Keys.Snapshot;
            hotkeyTextBox.Text = FormatKeyName(currentSelection);
            hotkeyTextBox.Focus();
        };

        startupCheckBox = new CheckBox
        {
            Text = "Launch EasyScreenshot when Windows starts",
            Checked = launchOnStartup,
            AutoSize = false,
            Location = new Point(20, 220),
            Size = new Size(320, 24),
            Font = new Font("Segoe UI", 9)
        };
        startupCheckBox.CheckedChanged += (_, _) =>
        {
            LaunchOnStartup = startupCheckBox.Checked;
        };

        var saveButton = new Button
        {
            Text = "Save",
            DialogResult = DialogResult.OK,
            Location = new Point(184, 250),
            Size = new Size(74, 28)
        };
        saveButton.Click += (_, _) =>
        {
            SelectedHotkey = currentSelection;
            LaunchOnStartup = startupCheckBox.Checked;
        };

        var cancelButton = new Button
        {
            Text = "Cancel",
            DialogResult = DialogResult.Cancel,
            Location = new Point(266, 250),
            Size = new Size(74, 28)
        };

        Controls.Add(titleLabel);
        Controls.Add(descriptionLabel);
        Controls.Add(keyLabel);
        Controls.Add(hotkeyTextBox);
        Controls.Add(helperLabel);
        Controls.Add(printScreenButton);
        Controls.Add(startupCheckBox);
        Controls.Add(saveButton);
        Controls.Add(cancelButton);

        AcceptButton = saveButton;
        CancelButton = cancelButton;
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (TryApplyKey(keyData))
        {
            return true;
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }

    private void HotkeyTextBoxOnKeyDown(object? sender, KeyEventArgs e)
    {
        if (TryApplyKey(e.KeyCode))
        {
            e.SuppressKeyPress = true;
        }
    }

    private bool TryApplyKey(Keys key)
    {
        var normalizedKey = key & Keys.KeyCode;
        if (normalizedKey is Keys.None or Keys.ShiftKey or Keys.ControlKey or Keys.Menu)
        {
            return false;
        }

        currentSelection = normalizedKey;
        hotkeyTextBox.Text = FormatKeyName(normalizedKey);
        return true;
    }

    private static string FormatKeyName(Keys key) => key switch
    {
        Keys.Snapshot => "PrintScreen",
        Keys.Next => "PageDown",
        Keys.Prior => "PageUp",
        _ => key.ToString()
    };
}

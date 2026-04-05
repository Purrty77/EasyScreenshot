namespace EasyScreenshot;

internal sealed class StartupToastForm : Form
{
    private readonly System.Windows.Forms.Timer holdTimer;
    private readonly System.Windows.Forms.Timer fadeTimer;
    private readonly Button closeButton;
    private bool isFadingOut;

    private StartupToastForm(string title, string message, string? detail = null)
    {
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
        TopMost = true;
        BackColor = Color.FromArgb(28, 31, 38);
        ForeColor = Color.White;
        ClientSize = new Size(344, detail is null ? 76 : 98);
        Padding = new Padding(18, 16, 18, 16);
        Opacity = 1;

        var titleLabel = new Label
        {
            AutoSize = false,
            Text = title,
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            ForeColor = Color.White,
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(18, 8),
            Size = new Size(280, 24)
        };

        var bodyLabel = new Label
        {
            AutoSize = false,
            Text = message,
            Font = new Font("Segoe UI", 9),
            ForeColor = Color.FromArgb(220, 228, 238),
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(18, 30),
            Size = new Size(280, 20)
        };

        Label? detailLabel = null;
        if (detail is not null)
        {
            detailLabel = new Label
            {
                AutoSize = false,
                Text = detail,
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = Color.FromArgb(170, 215, 245),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(18, 50),
                Size = new Size(280, 20)
            };
        }

        closeButton = new Button
        {
            FlatStyle = FlatStyle.Flat,
            Text = "X",
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            ForeColor = Color.FromArgb(235, 240, 248),
            BackColor = Color.Transparent,
            TabStop = false,
            Location = new Point(298, 4),
            Size = new Size(34, 28),
            Cursor = Cursors.Hand
        };
        closeButton.FlatAppearance.BorderSize = 0;
        closeButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 55, 66);
        closeButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(60, 68, 81);
        closeButton.Click += (_, _) => BeginFadeOut();

        Controls.Add(titleLabel);
        Controls.Add(bodyLabel);
        if (detailLabel is not null)
        {
            Controls.Add(detailLabel);
        }
        Controls.Add(closeButton);

        holdTimer = new System.Windows.Forms.Timer { Interval = 7000 };
        holdTimer.Tick += (_, _) =>
        {
            holdTimer.Stop();
            BeginFadeOut();
        };

        fadeTimer = new System.Windows.Forms.Timer { Interval = 40 };
        fadeTimer.Tick += (_, _) =>
        {
            Opacity -= 0.08;
            if (Opacity <= 0.02)
            {
                fadeTimer.Stop();
                Close();
            }
        };
    }

    public static StartupToastForm CreateStartupToast() =>
        new("EasyScreenshot is on", "The software is running in the system tray.");

    public static StartupToastForm CreateScreenshotToast(string location, string detail) =>
        new("Screenshot saved", location, detail);

    public static StartupToastForm CreateKeybindToast(string previousKey, string newKey) =>
        new("Keybind updated", $"{previousKey} -> {newKey}");

    public static StartupToastForm CreateAlreadyRunningToast() =>
        new("EasyScreenshot is already on", "The software is already running in the system tray.");

    public static StartupToastForm CreateSettingsToast(string message) =>
        new("Settings updated", message);

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);

        NativeMethods.SetWindowPos(
            Handle,
            NativeMethods.HwndTopmost,
            0,
            0,
            0,
            0,
            NativeMethods.SwpNomove | NativeMethods.SwpNosize | NativeMethods.SwpShowwindow);

        var workingArea = Screen.PrimaryScreen?.WorkingArea ?? Screen.FromPoint(Cursor.Position).WorkingArea;
        Location = new Point(
            workingArea.Right - Width - 16,
            workingArea.Bottom - Height - 16);

        using var path = RoundedRect(ClientRectangle, 18);
        Region = new Region(path);

        holdTimer.Start();
    }

    protected override void OnClick(EventArgs e)
    {
        BeginFadeOut();
        base.OnClick(e);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            holdTimer.Dispose();
            fadeTimer.Dispose();
            closeButton.Dispose();
        }

        base.Dispose(disposing);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        using var borderPen = new Pen(Color.FromArgb(70, 132, 209, 255));
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        var borderRect = ClientRectangle;
        borderRect.Width -= 1;
        borderRect.Height -= 1;

        using var path = RoundedRect(borderRect, 18);
        e.Graphics.DrawPath(borderPen, path);
    }

    private void BeginFadeOut()
    {
        if (isFadingOut)
        {
            return;
        }

        isFadingOut = true;
        holdTimer.Stop();
        fadeTimer.Start();
    }

    private static System.Drawing.Drawing2D.GraphicsPath RoundedRect(Rectangle bounds, int radius)
    {
        var path = new System.Drawing.Drawing2D.GraphicsPath();
        var diameter = radius * 2;

        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();

        return path;
    }
}

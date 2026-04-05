namespace EasyScreenshot;

internal sealed class SelectionOverlayForm : Form
{
    private readonly Bitmap screenshot;
    private Point dragStart;
    private Point dragCurrent;
    private bool isDragging;

    public Rectangle? SelectedRegion { get; private set; }

    public SelectionOverlayForm(Bitmap screenshot)
    {
        this.screenshot = (Bitmap)screenshot.Clone();

        Bounds = SystemInformation.VirtualScreen;
        DoubleBuffered = true;
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
        TopMost = true;
        Cursor = Cursors.Cross;
        KeyPreview = true;
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        Activate();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            screenshot.Dispose();
        }

        base.Dispose(disposing);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Escape)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        base.OnKeyDown(e);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left)
        {
            base.OnMouseDown(e);
            return;
        }

        isDragging = true;
        dragStart = e.Location;
        dragCurrent = e.Location;
        Invalidate();
        base.OnMouseDown(e);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        if (isDragging)
        {
            dragCurrent = e.Location;
            Invalidate();
        }

        base.OnMouseMove(e);
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left && isDragging)
        {
            isDragging = false;
            dragCurrent = e.Location;

            var selection = NormalizeRectangle(dragStart, dragCurrent);
            if (selection.Width > 1 && selection.Height > 1)
            {
                SelectedRegion = selection;
                DialogResult = DialogResult.OK;
                Close();
                return;
            }
        }

        base.OnMouseUp(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.DrawImageUnscaled(screenshot, Point.Empty);

        using var dimBrush = new SolidBrush(Color.FromArgb(120, Color.Black));
        e.Graphics.FillRectangle(dimBrush, ClientRectangle);

        var selection = NormalizeRectangle(dragStart, dragCurrent);
        if ((isDragging || SelectedRegion is not null) && selection.Width > 0 && selection.Height > 0)
        {
            e.Graphics.DrawImage(screenshot, selection, selection, GraphicsUnit.Pixel);

            using var borderPen = new Pen(Color.DeepSkyBlue, 2);
            e.Graphics.DrawRectangle(borderPen, selection);
        }

        using var textBrush = new SolidBrush(Color.White);
        using var font = new Font("Segoe UI", 14, FontStyle.Bold);
        e.Graphics.DrawString("Drag to capture a region. Press Esc to cancel.", font, textBrush, new PointF(24, 24));

        base.OnPaint(e);
    }

    private static Rectangle NormalizeRectangle(Point start, Point end)
    {
        var x = Math.Min(start.X, end.X);
        var y = Math.Min(start.Y, end.Y);
        var width = Math.Abs(end.X - start.X);
        var height = Math.Abs(end.Y - start.Y);

        return new Rectangle(x, y, width, height);
    }
}

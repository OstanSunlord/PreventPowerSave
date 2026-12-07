using PreventPowerSave.CoreElements;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace PreventPowerSave.Client.SystemTray
{
    /// <summary>Paints context menus like Windows 11: flat surface, rounded highlight, no image margin.</summary>
    internal class ModernMenuRenderer : ToolStripRenderer
    {
        private static Color MenuBack => Themes.IsDark ? Color.FromArgb(0x2C, 0x2C, 0x2C) : Color.FromArgb(0xF9, 0xF9, 0xF9);

        private static Color MenuHover => Themes.IsDark ? Color.FromArgb(0x3A, 0x3A, 0x3A) : Color.FromArgb(0xEA, 0xEA, 0xEA);

        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        {
            using (var brush = new SolidBrush(MenuBack))
                e.Graphics.FillRectangle(brush, e.AffectedBounds);
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            var bounds = new Rectangle(Point.Empty, e.ToolStrip.Size);
            bounds.Width -= 1;
            bounds.Height -= 1;
            using (var pen = new Pen(Themes.ControlBorder))
                e.Graphics.DrawRectangle(pen, bounds);
        }

        protected override void OnRenderImageMargin(ToolStripRenderEventArgs e)
        {
            // No grey icon gutter.
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            if (!e.Item.Selected || !e.Item.Enabled) return;

            float scale = e.ToolStrip.DeviceDpi / 96f;
            var bounds = new RectangleF(4 * scale, 1, e.Item.Width - 8 * scale, e.Item.Height - 2);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            UiDraw.FillRounded(e.Graphics, MenuHover, bounds, 4 * scale);
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = e.Item.Enabled ? Themes.ForeColor : Themes.DisabledForeColor;
            base.OnRenderItemText(e);
        }

        protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
        {
            int y = e.Item.Height / 2;
            using (var pen = new Pen(Themes.ControlBorder))
                e.Graphics.DrawLine(pen, 0, y, e.Item.Width, y);
        }

        protected override void OnRenderItemImage(ToolStripItemImageRenderEventArgs e)
        {
            if (e.Image == null) return;
            e.Graphics.DrawImage(e.Image, e.ImageRectangle);
        }

        /// <summary>Renders an icon-font glyph to a bitmap for use as a menu item image.</summary>
        internal static Bitmap GlyphImage(string glyph, Color color, int size)
        {
            var bitmap = new Bitmap(size, size);
            using (var g = Graphics.FromImage(bitmap))
            using (var brush = new SolidBrush(color))
            using (var font = new Font(Themes.IconFontName, size * 0.75f, GraphicsUnit.Pixel))
            using (var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                g.DrawString(glyph, font, brush, new RectangleF(0, 0, size, size), format);
            }
            return bitmap;
        }
    }
}

using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PreventPowerSave.Client
{
    /// <summary>
    /// A control that colours itself from <see cref="CoreElements.Themes"/>.
    /// <see cref="BaseDialog"/> calls <see cref="ApplyTheme"/> instead of
    /// recolouring the control from outside.
    /// </summary>
    public interface IThemeAware
    {
        void ApplyTheme();
    }

    /// <summary>Drawing helpers shared by the custom controls.</summary>
    internal static class UiDraw
    {
        /// <summary>Scale factor for the control's monitor (1.0 at 96 DPI).</summary>
        internal static float Scale(Control control) => control.DeviceDpi / 96f;

        internal static GraphicsPath RoundedRect(RectangleF bounds, float radius)
        {
            var path = new GraphicsPath();
            float d = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));

            if (d <= 0.5f)
            {
                path.AddRectangle(bounds);
                return path;
            }

            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        internal static void FillRounded(Graphics g, Color color, RectangleF bounds, float radius)
        {
            using (var path = RoundedRect(bounds, radius))
            using (var brush = new SolidBrush(color))
                g.FillPath(brush, path);
        }

        internal static void DrawRounded(Graphics g, Color color, RectangleF bounds, float radius, float width = 1f)
        {
            using (var path = RoundedRect(bounds, radius))
            using (var pen = new Pen(color, width))
                g.DrawPath(pen, path);
        }

        /// <summary>The colour the control sits on, for painting outside rounded corners.</summary>
        internal static Color ParentBack(Control control) =>
            control.Parent?.BackColor ?? CoreElements.Themes.BackColor;
    }
}

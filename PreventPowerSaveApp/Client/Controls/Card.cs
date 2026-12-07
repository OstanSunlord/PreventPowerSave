using PreventPowerSave.CoreElements;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PreventPowerSave.Client
{
    /// <summary>A rounded, raised surface that groups content (Windows 11 card).</summary>
    public class Card : Panel, IThemeAware
    {
        public Card()
        {
            SetStyle(ControlStyles.UserPaint
                   | ControlStyles.AllPaintingInWmPaint
                   | ControlStyles.OptimizedDoubleBuffer
                   | ControlStyles.ResizeRedraw, true);
            BackColor = Themes.CardColor;
        }

        public virtual void ApplyTheme()
        {
            BackColor = Themes.CardColor;
            Invalidate();
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            var g = e.Graphics;
            float scale = UiDraw.Scale(this);
            g.Clear(UiDraw.ParentBack(this));
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var bounds = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            UiDraw.FillRounded(g, BackColor, bounds, 6 * scale);
            UiDraw.DrawRounded(g, Themes.CardBorderColor, bounds, 6 * scale);
        }
    }

    /// <summary>
    /// A settings row as in Windows 11 Settings: icon, title and description on
    /// the left; the control that edits the setting (its single child) on the right.
    /// </summary>
    public class SettingsRow : Card
    {
        private string _title = string.Empty;
        private string _description = string.Empty;
        private string _glyph = string.Empty;

        [Category("Appearance"), DefaultValue("")]
        public string Title
        {
            get => _title;
            set { _title = value ?? string.Empty; Invalidate(); }
        }

        [Category("Appearance"), DefaultValue("")]
        public string Description
        {
            get => _description;
            set { _description = value ?? string.Empty; Invalidate(); }
        }

        [Category("Appearance"), DefaultValue("")]
        public string Glyph
        {
            get => _glyph;
            set { _glyph = value ?? string.Empty; Invalidate(); }
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);

            // Keep the editor control right-aligned and vertically centred.
            float scale = UiDraw.Scale(this);
            int right = Width - (int)(16 * scale);
            foreach (Control child in Controls)
            {
                child.Location = new Point(right - child.Width, (Height - child.Height) / 2);
                right -= child.Width + (int)(8 * scale);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            var g = e.Graphics;
            float scale = UiDraw.Scale(this);
            int x = (int)(16 * scale);

            if (!string.IsNullOrEmpty(Glyph))
            {
                var iconRect = new Rectangle(x, 0, (int)(24 * scale), Height);
                TextRenderer.DrawText(g, Glyph, Themes.IconFont(12f), iconRect, Themes.ForeColor,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPadding);
                x += (int)(40 * scale);
            }

            int textRight = Width - (int)(24 * scale);
            foreach (Control child in Controls)
                textRight = System.Math.Min(textRight, child.Left - (int)(12 * scale));

            var titleFont = Font;
            var descFont = Themes.TextFont(Font.SizeInPoints - 1.5f);
            int titleH = TextRenderer.MeasureText(g, "Ag", titleFont).Height;
            int descH = string.IsNullOrEmpty(Description) ? 0 : TextRenderer.MeasureText(g, "Ag", descFont).Height;
            int top = (Height - titleH - descH) / 2;

            const TextFormatFlags flags = TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding;
            TextRenderer.DrawText(g, Title, titleFont, new Rectangle(x, top, textRight - x, titleH), Themes.ForeColor, flags);
            if (descH > 0)
                TextRenderer.DrawText(g, Description, descFont, new Rectangle(x, top + titleH, textRight - x, descH), Themes.SecondaryForeColor, flags);
        }
    }

    /// <summary>The band at the bottom of a dialog that holds its buttons.</summary>
    public class FooterPanel : Panel, IThemeAware
    {
        public FooterPanel()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Themes.FooterColor;
        }

        public void ApplyTheme()
        {
            BackColor = Themes.FooterColor;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (var pen = new Pen(Themes.CardBorderColor))
                e.Graphics.DrawLine(pen, 0, 0, Width, 0);
        }
    }
}

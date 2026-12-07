using PreventPowerSave.CoreElements;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PreventPowerSave.Client
{
    public enum ButtonKind
    {
        /// <summary>Neutral button with a subtle border.</summary>
        Standard,
        /// <summary>Filled with the Windows accent colour: the main action.</summary>
        Accent,
        /// <summary>Filled red: a stopping or destructive action.</summary>
        Danger,
        /// <summary>No fill or border until hovered: secondary toolbar actions.</summary>
        Subtle
    }

    /// <summary>
    /// A Windows 11 style button: rounded corners, hover and pressed states,
    /// an optional icon glyph and a keyboard focus ring.
    /// </summary>
    public class AButton : Button, IThemeAware
    {
        private bool _hover;
        private bool _pressed;
        private ButtonKind _kind = ButtonKind.Standard;
        private string _glyph = string.Empty;

        public AButton()
        {
            SetStyle(ControlStyles.UserPaint
                   | ControlStyles.AllPaintingInWmPaint
                   | ControlStyles.OptimizedDoubleBuffer
                   | ControlStyles.ResizeRedraw
                   | ControlStyles.SupportsTransparentBackColor, true);

            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            UseVisualStyleBackColor = false;
            Cursor = Cursors.Hand;
        }

        public AButton(IContainer container) : this()
        {
            container?.Add(this);
        }

        [Category("Appearance"), DefaultValue(ButtonKind.Standard)]
        public ButtonKind Kind
        {
            get => _kind;
            set { _kind = value; Invalidate(); }
        }

        /// <summary>An icon from Segoe Fluent Icons, drawn before the text (see Themes.Glyphs).</summary>
        [Category("Appearance"), DefaultValue("")]
        public string Glyph
        {
            get => _glyph;
            set { _glyph = value ?? string.Empty; Invalidate(); }
        }

        public void ApplyTheme() => Invalidate();

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; _pressed = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { if (e.Button == MouseButtons.Left) { _pressed = true; Invalidate(); } base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _pressed = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            float scale = UiDraw.Scale(this);
            float radius = 4 * scale;

            g.Clear(UiDraw.ParentBack(this));
            g.SmoothingMode = SmoothingMode.AntiAlias;

            GetColors(out Color fill, out Color border, out Color text);

            var bounds = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            if (fill.A > 0) UiDraw.FillRounded(g, fill, bounds, radius);
            if (border.A > 0) UiDraw.DrawRounded(g, border, bounds, radius);

            if (Focused && ShowFocusCues)
            {
                var ring = RectangleF.Inflate(bounds, -2 * scale, -2 * scale);
                UiDraw.DrawRounded(g, Themes.ForeColor, ring, radius - scale, 1.5f * scale);
            }

            DrawContent(g, text, scale);
        }

        private void DrawContent(Graphics g, Color color, float scale)
        {
            const TextFormatFlags flags = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter;

            Font iconFont = Themes.IconFont(Font.SizeInPoints);
            Size textSize = string.IsNullOrEmpty(Text) ? Size.Empty : TextRenderer.MeasureText(g, Text, Font, Size.Empty, flags);
            Size glyphSize = string.IsNullOrEmpty(Glyph) ? Size.Empty : TextRenderer.MeasureText(g, Glyph, iconFont, Size.Empty, flags);
            int gap = glyphSize.IsEmpty || textSize.IsEmpty ? 0 : (int)(8 * scale);

            int totalWidth = glyphSize.Width + gap + textSize.Width;
            int x = (Width - totalWidth) / 2;

            if (!glyphSize.IsEmpty)
            {
                // Nudge the glyph down a pixel: the icon font's ascent sits higher than text.
                var glyphRect = new Rectangle(x, (int)scale, glyphSize.Width, Height);
                TextRenderer.DrawText(g, Glyph, iconFont, glyphRect, color, flags);
                x += glyphSize.Width + gap;
            }

            if (!textSize.IsEmpty)
            {
                var textRect = new Rectangle(x, 0, textSize.Width + 1, Height);
                TextRenderer.DrawText(g, Text, Font, textRect, color, flags | TextFormatFlags.HidePrefix);
            }
        }

        private void GetColors(out Color fill, out Color border, out Color text)
        {
            if (!Enabled)
            {
                fill = Kind == ButtonKind.Subtle ? Color.Transparent : Themes.ControlFillPressed;
                border = Kind == ButtonKind.Subtle ? Color.Transparent : Themes.ControlBorder;
                text = Themes.DisabledForeColor;
                return;
            }

            switch (Kind)
            {
                case ButtonKind.Accent:
                    fill = _pressed ? Themes.AccentPressed : _hover ? Themes.AccentHover : Themes.Accent;
                    border = Color.Transparent;
                    text = Themes.AccentForeColor;
                    break;

                case ButtonKind.Danger:
                    var danger = Themes.Danger;
                    var shade = Themes.IsDark ? Color.Black : Color.White;
                    fill = _pressed ? Themes.Blend(danger, shade, 0.2) : _hover ? Themes.Blend(danger, shade, 0.1) : danger;
                    border = Color.Transparent;
                    text = Themes.DangerForeColor;
                    break;

                case ButtonKind.Subtle:
                    fill = _pressed ? Themes.SubtlePressed : _hover ? Themes.SubtleHover : Color.Transparent;
                    border = Color.Transparent;
                    text = _pressed ? Themes.SecondaryForeColor : Themes.ForeColor;
                    break;

                default:
                    fill = _pressed ? Themes.ControlFillPressed : _hover ? Themes.ControlFillHover : Themes.ControlFill;
                    border = Themes.ControlBorder;
                    text = _pressed ? Themes.SecondaryForeColor : Themes.ForeColor;
                    break;
            }
        }
    }
}

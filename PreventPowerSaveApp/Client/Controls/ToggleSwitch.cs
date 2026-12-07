using PreventPowerSave.CoreElements;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PreventPowerSave.Client
{
    /// <summary>
    /// A Windows 11 toggle switch with an "On"/"Off" label, drawn right-aligned.
    /// It is a <see cref="CheckBox"/> underneath, so <c>Checked</c>, keyboard
    /// (Space) and accessibility work as before.
    /// </summary>
    public class ToggleSwitch : CheckBox, IThemeAware
    {
        private readonly Timer _animation;
        private float _knob;   // 0 = off position, 1 = on position
        private bool _hover;

        public ToggleSwitch()
        {
            SetStyle(ControlStyles.UserPaint
                   | ControlStyles.AllPaintingInWmPaint
                   | ControlStyles.OptimizedDoubleBuffer
                   | ControlStyles.ResizeRedraw, true);

            AutoSize = false;
            Size = new Size(100, 28);
            Cursor = Cursors.Hand;
            Text = string.Empty;

            _animation = new Timer { Interval = 15 };
            _animation.Tick += Animation_Tick;
        }

        public void ApplyTheme() => Invalidate();

        protected override void Dispose(bool disposing)
        {
            if (disposing) _animation.Dispose();
            base.Dispose(disposing);
        }

        protected override void OnCheckedChanged(EventArgs e)
        {
            base.OnCheckedChanged(e);
            if (IsHandleCreated && Visible) _animation.Start();
            else { _knob = Checked ? 1 : 0; Invalidate(); }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            _knob = Checked ? 1 : 0;
        }

        private void Animation_Tick(object sender, EventArgs e)
        {
            float target = Checked ? 1 : 0;
            _knob += Math.Sign(target - _knob) * 0.2f;
            if (Math.Abs(target - _knob) < 0.2f)
            {
                _knob = target;
                _animation.Stop();
            }
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            float scale = UiDraw.Scale(this);
            g.Clear(UiDraw.ParentBack(this));
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float trackW = 40 * scale, trackH = 20 * scale;
            var track = new RectangleF(Width - trackW - 2 * scale, (Height - trackH) / 2f, trackW, trackH);

            Color accent = _hover ? Themes.AccentHover : Themes.Accent;
            Color offBorder = Themes.SecondaryForeColor;

            if (!Enabled)
            {
                accent = Themes.DisabledForeColor;
                offBorder = Themes.DisabledForeColor;
            }

            // Track: filled when on, outlined when off; cross-fade while animating.
            if (_knob > 0)
                UiDraw.FillRounded(g, Color.FromArgb((int)(255 * _knob), accent), track, trackH / 2);
            if (_knob < 1)
                UiDraw.DrawRounded(g, Color.FromArgb((int)(255 * (1 - _knob)), offBorder), track, trackH / 2, scale);

            // Knob grows slightly on hover, like Windows 11.
            float knobD = (_hover && Enabled ? 14 : 12) * scale;
            float travel = trackW - trackH;
            float cx = track.X + trackH / 2 + travel * _knob;
            float cy = track.Y + trackH / 2;
            Color knobColor = Checked && Enabled ? Themes.AccentForeColor : offBorder;
            using (var brush = new SolidBrush(knobColor))
                g.FillEllipse(brush, cx - knobD / 2, cy - knobD / 2, knobD, knobD);

            if (Focused && ShowFocusCues)
            {
                var ring = RectangleF.Inflate(track, 3 * scale, 3 * scale);
                UiDraw.DrawRounded(g, Themes.ForeColor, ring, ring.Height / 2, 1.5f * scale);
            }

            // "On" / "Off" to the left of the track.
            var textRect = new Rectangle(0, 0, (int)(track.X - 10 * scale), Height);
            TextRenderer.DrawText(g, Checked ? "On" : "Off", Font, textRect,
                Enabled ? Themes.ForeColor : Themes.DisabledForeColor,
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        }
    }
}

using PreventPowerSave.CoreElements;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PreventPowerSave.Client
{
    /// <summary>
    /// A thin Windows 11 progress bar: a hairline track with a rounded accent fill.
    /// <see cref="ProgressBarStyle.Marquee"/> shows an indeterminate sliding segment.
    /// Same Minimum / Maximum / Value / Style surface as <see cref="ProgressBar"/>.
    /// </summary>
    public class ModernProgressBar : Control, IThemeAware
    {
        private readonly Timer _marquee;
        private int _minimum;
        private int _maximum = 100;
        private int _value;
        private float _marqueePos;
        private ProgressBarStyle _style = ProgressBarStyle.Blocks;

        public ModernProgressBar()
        {
            SetStyle(ControlStyles.UserPaint
                   | ControlStyles.AllPaintingInWmPaint
                   | ControlStyles.OptimizedDoubleBuffer
                   | ControlStyles.ResizeRedraw, true);
            SetStyle(ControlStyles.Selectable, false);
            TabStop = false;

            _marquee = new Timer { Interval = 16 };
            _marquee.Tick += (s, e) =>
            {
                _marqueePos += 0.012f;
                if (_marqueePos > 1.4f) _marqueePos = -0.4f;
                Invalidate();
            };
        }

        [DefaultValue(0)]
        public int Minimum
        {
            get => _minimum;
            set { _minimum = value; Invalidate(); }
        }

        [DefaultValue(100)]
        public int Maximum
        {
            get => _maximum;
            set { _maximum = value; Invalidate(); }
        }

        [DefaultValue(0)]
        public int Value
        {
            get => _value;
            set { _value = Math.Max(_minimum, Math.Min(_maximum, value)); Invalidate(); }
        }

        [DefaultValue(ProgressBarStyle.Blocks)]
        public ProgressBarStyle Style
        {
            get => _style;
            set
            {
                _style = value;
                if (_style == ProgressBarStyle.Marquee) { _marqueePos = -0.4f; _marquee.Start(); }
                else _marquee.Stop();
                Invalidate();
            }
        }

        /// <summary>Accepted for ProgressBar compatibility; the animation speed is fixed.</summary>
        [DefaultValue(100)]
        public int MarqueeAnimationSpeed { get; set; } = 100;

        public void ApplyTheme() => Invalidate();

        protected override void Dispose(bool disposing)
        {
            if (disposing) _marquee.Dispose();
            base.Dispose(disposing);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            float scale = UiDraw.Scale(this);
            g.Clear(UiDraw.ParentBack(this));
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float barH = Math.Min(Height, 4 * scale);
            float y = (Height - barH) / 2f;

            // Hairline track.
            float trackH = Math.Max(1, scale);
            using (var brush = new SolidBrush(Themes.TrackColor))
                g.FillRectangle(brush, 0, (Height - trackH) / 2f, Width, trackH);

            RectangleF bar;
            if (_style == ProgressBarStyle.Marquee)
            {
                float segment = Width * 0.35f;
                float x = _marqueePos * Width;
                float left = Math.Max(0, x), right = Math.Min(Width, x + segment);
                if (right <= left) return;
                bar = new RectangleF(left, y, right - left, barH);
            }
            else
            {
                int range = _maximum - _minimum;
                if (range <= 0 || _value <= _minimum) return;
                float fraction = (float)(_value - _minimum) / range;
                bar = new RectangleF(0, y, Math.Max(barH, Width * fraction), barH);
            }

            UiDraw.FillRounded(g, Themes.Accent, bar, barH / 2);
        }
    }
}

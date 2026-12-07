using Microsoft.Win32;
using PreventPowerSave.CoreElements.State;
using System;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;

namespace PreventPowerSave.CoreElements
{
    /// <summary>
    /// Central design tokens for the application, modelled on the Windows 11
    /// Fluent palette. All forms and controls read from here — no hardcoded
    /// colours or fonts elsewhere.
    ///
    /// Subscribe to <see cref="Changed"/> to repaint when the user picks another
    /// theme, or when Windows switches between light and dark while the theme
    /// is set to follow Windows.
    /// </summary>
    public static class Themes
    {
        private static bool _hooked;
        private static bool? _windowsDark;
        private static Color? _windowsAccent;

        /// <summary>Raised on the UI thread whenever the effective theme or accent changes.</summary>
        public static event EventHandler Changed;

        public static THEMEMODE_STATE Mode => Controller.ConfigData.ThemeMode;

        public static bool IsDark =>
            Mode == THEMEMODE_STATE.DarkMode ||
            (Mode == THEMEMODE_STATE.System && WindowsDark);

        // Registry reads are cached; RaiseChanged refreshes them.
        private static bool WindowsDark => (_windowsDark ?? (_windowsDark = NativeMethods.IsWindowsInDarkMode())).Value;

        private static Color WindowsAccent =>
            (_windowsAccent ?? (_windowsAccent = NativeMethods.GetWindowsAccentColor() ?? Rgb(0x0067C0))).Value;

        /// <summary>Wires up the theme sources. Call once from the UI thread at startup.</summary>
        public static void Initialize()
        {
            if (_hooked) return;
            _hooked = true;

            Controller.ConfigData.ThemeChanged += (s, e) => RaiseChanged();
            SystemEvents.UserPreferenceChanged += (s, e) =>
            {
                if (e.Category == UserPreferenceCategory.General || e.Category == UserPreferenceCategory.Color)
                    RaiseChanged();
            };
        }

        public static void RaiseChanged()
        {
            _windowsDark = null;
            _windowsAccent = null;
            Changed?.Invoke(null, EventArgs.Empty);
        }

        // ── Surfaces ─────────────────────────────────────────────────────────
        /// <summary>Window background (Mica-like base layer).</summary>
        public static Color BackColor => IsDark ? Rgb(0x202020) : Rgb(0xF3F3F3);

        /// <summary>Raised card / settings row background.</summary>
        public static Color CardColor => IsDark ? Rgb(0x2B2B2B) : Rgb(0xFBFBFB);

        /// <summary>Hairline border around cards.</summary>
        public static Color CardBorderColor => IsDark ? Rgb(0x1C1C1C) : Rgb(0xE5E5E5);

        /// <summary>Footer band behind dialog buttons.</summary>
        public static Color FooterColor => IsDark ? Rgb(0x1C1C1C) : Rgb(0xEBEBEB);

        // ── Text ─────────────────────────────────────────────────────────────
        public static Color ForeColor => IsDark ? Rgb(0xFFFFFF) : Rgb(0x1A1A1A);

        public static Color SecondaryForeColor => IsDark ? Rgb(0xC5C5C5) : Rgb(0x5F5F5F);

        public static Color DisabledForeColor => IsDark ? Rgb(0x787878) : Rgb(0xA0A0A0);

        // ── Standard controls (buttons, inputs) ──────────────────────────────
        public static Color ControlFill => IsDark ? Rgb(0x2D2D2D) : Rgb(0xFFFFFF);

        public static Color ControlFillHover => IsDark ? Rgb(0x323232) : Rgb(0xF9F9F9);

        public static Color ControlFillPressed => IsDark ? Rgb(0x272727) : Rgb(0xF0F0F0);

        public static Color ControlBorder => IsDark ? Rgb(0x3A3A3A) : Rgb(0xD5D5D5);

        /// <summary>Background for editable input controls (TextBox, ComboBox, NumericUpDown).</summary>
        public static Color InputBackColor => IsDark ? Rgb(0x2D2D2D) : Rgb(0xFFFFFF);

        /// <summary>Subtle (borderless) button hover fill.</summary>
        public static Color SubtleHover => IsDark ? Color.FromArgb(20, 255, 255, 255) : Color.FromArgb(10, 0, 0, 0);

        public static Color SubtlePressed => IsDark ? Color.FromArgb(12, 255, 255, 255) : Color.FromArgb(6, 0, 0, 0);

        // ── Accent ───────────────────────────────────────────────────────────
        /// <summary>The Windows accent colour, adjusted for the current theme.</summary>
        public static Color Accent
        {
            get
            {
                var accent = WindowsAccent;
                // Windows 11 uses a lighter accent shade on dark surfaces.
                return IsDark ? Blend(accent, Color.White, 0.45) : Darken(accent);
            }
        }

        public static Color AccentHover => Blend(Accent, IsDark ? Color.Black : Color.White, 0.10);

        public static Color AccentPressed => Blend(Accent, IsDark ? Color.Black : Color.White, 0.20);

        /// <summary>Text drawn on top of the accent colour.</summary>
        public static Color AccentForeColor => Luminance(Accent) > 0.55 ? Color.Black : Color.White;

        // ── Status ───────────────────────────────────────────────────────────
        public static Color Success => IsDark ? Rgb(0x6CCB5F) : Rgb(0x0F7B0F);

        public static Color Danger => IsDark ? Rgb(0xFF99A4) : Rgb(0xC42B1C);

        public static Color DangerForeColor => IsDark ? Color.Black : Color.White;

        /// <summary>Track behind progress bars and toggle switches.</summary>
        public static Color TrackColor => IsDark ? Rgb(0x3D3D3D) : Rgb(0xE0E0E0);

        // ── DataGridView ─────────────────────────────────────────────────────
        public static Color GridBackColor => CardColor;

        public static Color GridRowBackColor => CardColor;

        public static Color GridRowAltBackColor => CardColor;

        public static Color GridRowForeColor => ForeColor;

        public static Color GridHeaderBackColor => CardColor;

        public static Color GridHeaderForeColor => SecondaryForeColor;

        public static Color GridLineColor => IsDark ? Rgb(0x3A3A3A) : Rgb(0xEAEAEA);

        public static Color GridSelectionBackColor => Blend(Accent, CardColor, 0.78);

        public static Color GridSelectionForeColor => ForeColor;

        // ── Typography ───────────────────────────────────────────────────────
        private static readonly Lazy<string[]> InstalledFonts = new Lazy<string[]>(() =>
        {
            using (var fonts = new InstalledFontCollection())
                return fonts.Families.Select(f => f.Name).ToArray();
        });

        private static string FirstInstalled(params string[] names) =>
            names.FirstOrDefault(n => InstalledFonts.Value.Contains(n)) ?? "Segoe UI";

        /// <summary>Body text font (Segoe UI Variable on Windows 11).</summary>
        public static string TextFontName => FirstInstalled("Segoe UI Variable Text", "Segoe UI");

        /// <summary>Large headline font.</summary>
        public static string DisplayFontName => FirstInstalled("Segoe UI Variable Display", "Segoe UI");

        /// <summary>Icon font: Segoe Fluent Icons on Windows 11, Segoe MDL2 Assets on Windows 10.</summary>
        public static string IconFontName => FirstInstalled("Segoe Fluent Icons", "Segoe MDL2 Assets");

        // Fonts are cached: creating a GDI font on every paint leaks handles.
        private static readonly System.Collections.Generic.Dictionary<string, Font> FontCache =
            new System.Collections.Generic.Dictionary<string, Font>();

        private static Font CachedFont(string name, float size, FontStyle style)
        {
            string key = $"{name}|{size}|{style}";
            lock (FontCache)
            {
                if (!FontCache.TryGetValue(key, out var font))
                {
                    font = new Font(name, size, style);
                    FontCache[key] = font;
                }
                return font;
            }
        }

        /// <summary>A shared font instance — never dispose it.</summary>
        public static Font TextFont(float size, FontStyle style = FontStyle.Regular) => CachedFont(TextFontName, size, style);

        /// <summary>A shared font instance — never dispose it.</summary>
        public static Font DisplayFont(float size, FontStyle style = FontStyle.Regular) => CachedFont(DisplayFontName, size, style);

        /// <summary>A shared font instance — never dispose it.</summary>
        public static Font IconFont(float size) => CachedFont(IconFontName, size, FontStyle.Regular);

        // ── Icon glyphs (Segoe Fluent Icons / MDL2 code points) ──────────────
        public static class Glyphs
        {
            public const string Play = "\uE768";
            public const string Stop = "\uE71A";
            public const string Settings = "\uE713";
            public const string Calendar = "\uE787";
            public const string Add = "\uE710";
            public const string Edit = "\uE70F";
            public const string Delete = "\uE74D";
            public const string Lightning = "\uE945";
            public const string Stopwatch = "\uE916";
            public const string Repeat = "\uE8EE";
            public const string Person = "\uE716";
            public const string Color = "\uE790";
            public const string Window = "\uE737";
            public const string Power = "\uE7E8";
        }

        // ── Colour helpers ───────────────────────────────────────────────────
        private static Color Rgb(int rgb) => Color.FromArgb((rgb >> 16) & 0xFF, (rgb >> 8) & 0xFF, rgb & 0xFF);

        public static Color Blend(Color from, Color to, double amount) => Color.FromArgb(
            (int)Math.Round(from.R + (to.R - from.R) * amount),
            (int)Math.Round(from.G + (to.G - from.G) * amount),
            (int)Math.Round(from.B + (to.B - from.B) * amount));

        /// <summary>Darkens very light accents so white text stays readable in light mode.</summary>
        private static Color Darken(Color color)
        {
            var result = color;
            for (int i = 0; i < 6 && Luminance(result) > 0.35; i++)
                result = Blend(result, Color.Black, 0.15);
            return result;
        }

        private static double Luminance(Color c) => (0.2126 * c.R + 0.7152 * c.G + 0.0722 * c.B) / 255.0;
    }
}

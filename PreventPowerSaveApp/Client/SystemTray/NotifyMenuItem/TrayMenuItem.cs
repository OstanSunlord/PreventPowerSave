using PreventPowerSave.CoreElements;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PreventPowerSave.Client.SystemTray.NotifyMenuItem
{
    /// <summary>A tray menu item with a Fluent icon glyph that follows the theme.</summary>
    internal abstract class TrayMenuItem : ToolStripMenuItem
    {
        protected TrayMenuItem(string text, string name, string glyph)
        {
            Text = text;
            Name = name;
            Glyph = glyph;
            Padding = new Padding(0, 4, 0, 4);
        }

        public string Glyph { get; }

        /// <summary>Re-renders the icon in the current theme colours.</summary>
        public void ApplyTheme(int iconSize)
        {
            if (string.IsNullOrEmpty(Glyph)) return;

            var old = Image;
            Image = ModernMenuRenderer.GlyphImage(Glyph, Themes.ForeColor, iconSize);
            old?.Dispose();
        }

        /// <summary>Runs <paramref name="action"/> on the UI thread; program state events come from timer threads.</summary>
        protected static void OnUiThread(Action action) => NotifyIconLogic.OnUiThread(action);
    }
}

using Microsoft.Win32;
using System;
using System.Drawing;
using System.Runtime.InteropServices;

namespace PreventPowerSave.CoreElements
{
    /// <summary>
    /// Windows 10/11 shell integration: dark title bars, rounded corners,
    /// caption colours and the user's light/dark and accent colour choices.
    /// Every call fails silently on Windows versions that lack the feature.
    /// </summary>
    internal static class NativeMethods
    {
        private const int DWMWA_USE_IMMERSIVE_DARK_MODE_OLD = 19;   // Windows 10 1809 – 1909
        private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;       // Windows 10 2004+
        private const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;      // Windows 11
        private const int DWMWA_BORDER_COLOR = 34;                  // Windows 11
        private const int DWMWA_CAPTION_COLOR = 35;                 // Windows 11
        private const int DWMWA_TEXT_COLOR = 36;                    // Windows 11

        internal enum CornerPreference
        {
            Default = 0,
            DoNotRound = 1,
            Round = 2,
            RoundSmall = 3
        }

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

        /// <summary>Colours the window frame so the title bar blends into the window surface.</summary>
        internal static void ApplyWindowFrame(IntPtr handle, bool dark, Color caption, Color text, Color border)
        {
            if (handle == IntPtr.Zero) return;

            try
            {
                int useDark = dark ? 1 : 0;
                if (DwmSetWindowAttribute(handle, DWMWA_USE_IMMERSIVE_DARK_MODE, ref useDark, sizeof(int)) != 0)
                    DwmSetWindowAttribute(handle, DWMWA_USE_IMMERSIVE_DARK_MODE_OLD, ref useDark, sizeof(int));

                SetCorners(handle, CornerPreference.Round);

                int captionColor = ToColorRef(caption);
                int textColor = ToColorRef(text);
                int borderColor = ToColorRef(border);
                DwmSetWindowAttribute(handle, DWMWA_CAPTION_COLOR, ref captionColor, sizeof(int));
                DwmSetWindowAttribute(handle, DWMWA_TEXT_COLOR, ref textColor, sizeof(int));
                DwmSetWindowAttribute(handle, DWMWA_BORDER_COLOR, ref borderColor, sizeof(int));
            }
            catch (DllNotFoundException) { }
            catch (EntryPointNotFoundException) { }
        }

        /// <summary>Asks Windows 11 to round the corners of a window or popup.</summary>
        internal static void SetCorners(IntPtr handle, CornerPreference preference)
        {
            if (handle == IntPtr.Zero) return;

            try
            {
                int value = (int)preference;
                DwmSetWindowAttribute(handle, DWMWA_WINDOW_CORNER_PREFERENCE, ref value, sizeof(int));
            }
            catch (DllNotFoundException) { }
            catch (EntryPointNotFoundException) { }
        }

        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
        private static extern int SetWindowTheme(IntPtr hwnd, string subAppName, string subIdList);

        /// <summary>
        /// Switches a native control (combo box, scroll bar) between Windows' light
        /// and dark visual styles. <paramref name="darkClass"/> is "DarkMode_CFD" for
        /// combo boxes and "DarkMode_Explorer" for scroll bars.
        /// </summary>
        internal static void SetControlTheme(IntPtr handle, bool dark, string darkClass)
        {
            if (handle == IntPtr.Zero) return;

            try
            {
                SetWindowTheme(handle, dark ? darkClass : "Explorer", null);
            }
            catch (DllNotFoundException) { }
            catch (EntryPointNotFoundException) { }
        }

        /// <summary>True when Windows is set to dark mode for apps (Settings → Personalization → Colors).</summary>
        internal static bool IsWindowsInDarkMode()
        {
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                {
                    return key?.GetValue("AppsUseLightTheme") is int light && light == 0;
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>The user's Windows accent colour, or null if it can't be read.</summary>
        internal static Color? GetWindowsAccentColor()
        {
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\DWM"))
                {
                    if (key?.GetValue("AccentColor") is int abgr)
                    {
                        // Stored as 0xAABBGGRR.
                        return Color.FromArgb(abgr & 0xFF, (abgr >> 8) & 0xFF, (abgr >> 16) & 0xFF);
                    }
                }
            }
            catch
            {
                // Fall through to the default accent.
            }

            return null;
        }

        private static int ToColorRef(Color color) => color.R | (color.G << 8) | (color.B << 16);
    }
}

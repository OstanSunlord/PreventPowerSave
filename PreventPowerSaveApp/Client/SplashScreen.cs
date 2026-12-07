using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using PreventPowerSave.Client.SystemTray;
using PreventPowerSave.CoreElements;
using Microsoft.Win32;

namespace PreventPowerSave.Client
{
    /// <summary>
    /// Startup window. Shows a short themed splash, then either hides itself and
    /// lives on as the owner of the tray icon, or opens the main window.
    /// </summary>
    public partial class SplashScreen : Form
    {
        private const int CS_DROPSHADOW = 0x00020000;

        KeyboardHook hook = new KeyboardHook();

        private Timer waitTimer;

        public SplashScreen()
        {
            // Load settings first so the splash already uses the chosen theme.
            Controller.ConfigData.Load();
            Themes.Initialize();

            InitializeComponent();
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
            BackColor = Themes.BackColor;
            Icon = Properties.Resources.lightning;

            hook.KeyPressed += Hook_KeyPressed;

            try
            {
                hook.RegisterHotKey(CoreElements.ModifierKeys.Control | CoreElements.ModifierKeys.Alt,
                Keys.S);
            }
            catch (InvalidOperationException)
            {
                // Another app (or another copy of this one) owns Ctrl+Alt+S.
                // The app still works without the hotkey, so don't crash at startup.
            }
        }

        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;
                cp.ClassStyle |= CS_DROPSHADOW;
                return cp;
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            NativeMethods.SetCorners(Handle, NativeMethods.CornerPreference.Round);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            float scale = DeviceDpi / 96f;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Themes.BackColor);

            // Accent tile with the lightning glyph.
            float tile = 64 * scale;
            var tileRect = new RectangleF(32 * scale, (Height - tile) / 2f - 12 * scale, tile, tile);
            UiDraw.FillRounded(g, Themes.Accent, tileRect, 14 * scale);
            TextRenderer.DrawText(g, Themes.Glyphs.Lightning, Themes.IconFont(24f), Rectangle.Round(tileRect),
                Themes.AccentForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

            // Name and tagline.
            int textX = (int)(tileRect.Right + 20 * scale);
            var titleFont = Themes.DisplayFont(20f, FontStyle.Bold);
            var taglineFont = Themes.TextFont(10.5f);
            int titleH = TextRenderer.MeasureText(g, "Ag", titleFont).Height;
            int taglineH = TextRenderer.MeasureText(g, "Ag", taglineFont).Height;
            int top = (int)(tileRect.Y + (tile - titleH - taglineH) / 2f);

            TextRenderer.DrawText(g, Controller.ScreenName, titleFont, new Point(textX, top), Themes.ForeColor, TextFormatFlags.NoPadding);
            TextRenderer.DrawText(g, "Keeps your PC awake — on your terms", taglineFont, new Point(textX, top + titleH), Themes.SecondaryForeColor, TextFormatFlags.NoPadding);

            // Hairline border so the splash stands out on any wallpaper.
            using (var pen = new Pen(Themes.CardBorderColor))
                g.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
        }

        private void Hook_KeyPressed(object sender, KeyPressedEventArgs e)
        {
            Controller.CurrentLogic.SwitchState(Controller.ConfigData.Interval);
        }

        #region Properties

        public NotifyIcon QuickMenu { get; set; }

        #endregion

        private void SplashScreen_Shown(object sender, EventArgs e)
        {
            loadingBar.Style = ProgressBarStyle.Marquee;

            waitTimer = new Timer()
            {
                Interval = 900,
                Enabled = true
            };

            waitTimer.Tick += WaitTimer_Tick;
        }

        private void WaitTimer_Tick(object sender, EventArgs e)
        {
            waitTimer.Stop();
            loadingBar.Style = ProgressBarStyle.Blocks;

            Controller.ConfigData.RunOnStartUpChanged += ConfigData_RunOnStartUpChanged;
            Controller.ConfigData.RunInSystemTrayChanged += ConfigData_RunInSystemTrayChanged;
            Controller.ApplyAfkPrevention();

            Controller.CurrentLogic.StartScheduler();

            this.Hide();

            if (Controller.ConfigData.RunInSystemTray)
            {
                QuickMenu = NotifyIconLogic.GetNotify(Controller.ScreenName);
            }
            else
            {
                Controller.ShowRunDialog(this);
                Application.Exit();
            }
        }

        private void ConfigData_RunInSystemTrayChanged(object sender, EventArgs e)
        {
            if(sender is ConfigData config)
            {
                if(MessageBox.Show(this, "Restart Prevent PowerSave now to apply this change?", "Restart required", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    config.Save();
                    Application.Restart();
                }
            }
        }

        private void ConfigData_RunOnStartUpChanged(object sender, EventArgs e)
        {
            string AppName = System.Reflection.Assembly.GetExecutingAssembly().GetName().Name;

            using (RegistryKey rk = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true))
            {
                if (rk == null) return;

                if (Controller.ConfigData.RunOnStartUp)
                {
                    rk.SetValue(AppName, $"\"{Application.ExecutablePath}\"");
                }
                else
                {
                    rk.DeleteValue(AppName, false);
                }
            }
        }

        private void SplashScreen_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (Controller.CurrentLogic.State == CoreElements.State.PROGRAM_STATE.Running)
                Controller.CurrentLogic.Stop();
        }
    }
}

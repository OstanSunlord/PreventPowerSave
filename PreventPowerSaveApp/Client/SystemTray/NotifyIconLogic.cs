using PreventPowerSave.Client.SystemTray.NotifyMenuItem;
using PreventPowerSave.CoreElements;
using PreventPowerSave.CoreElements.State;
using System;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

namespace PreventPowerSave.Client.SystemTray
{
    /// <summary>The tray icon, its tooltip and its Windows 11 style context menu.</summary>
    public static class NotifyIconLogic
    {
        private static NotifyIcon _trayIcon;
        private static ContextMenuStrip _menu;
        private static SynchronizationContext _uiContext;

        public static NotifyIcon GetNotify(string text)
        {
            if (_trayIcon == null)
            {
                // Created on the UI thread: remember it so timer-thread events can be marshalled back.
                _uiContext = SynchronizationContext.Current;

                _menu = CreateMenu();
                _trayIcon = new NotifyIcon
                {
                    Icon = Properties.Resources.lightning,
                    ContextMenuStrip = _menu,
                    Text = text
                };

                // Single left-click opens the window, like modern tray apps.
                _trayIcon.MouseUp += (s, e) =>
                {
                    if (e.Button == MouseButtons.Left) Controller.ShowRunDialog(s);
                };

                Controller.CurrentLogic.StateChanged += (s, e) => OnUiThread(UpdateTooltip);
                Themes.Changed += (s, e) => OnUiThread(ApplyTheme);
                UpdateTooltip();
            }

            _trayIcon.Visible = true;
            return _trayIcon;
        }

        internal static void OnUiThread(Action action)
        {
            if (_uiContext != null && SynchronizationContext.Current != _uiContext)
                _uiContext.Post(_ => action(), null);
            else
                action();
        }

        private static ContextMenuStrip CreateMenu()
        {
            var menu = new ContextMenuStrip
            {
                Renderer = new ModernMenuRenderer(),
                ShowImageMargin = true,
                Padding = new Padding(0, 4, 0, 4),
                Font = Themes.TextFont(9.75f)
            };

            menu.Items.AddRange(new ToolStripItem[]
            {
                new StatusNTCommand(),
                new ToolStripSeparator(),
                new StartNTCommand(),
                new StopNTCommand(),
                new ToolStripSeparator(),
                new SchedulerNTCommand(),
                new ConfigurationNTCommand(),
                new ToolStripSeparator(),
                new ExitNTCommand()
            });

            ApplyTheme(menu);
            menu.Opening += (s, e) => ApplyTheme(menu);
            menu.Opened += (s, e) => NativeMethods.SetCorners(menu.Handle, NativeMethods.CornerPreference.Round);
            return menu;
        }

        private static void ApplyTheme() => ApplyTheme(_menu);

        private static void ApplyTheme(ContextMenuStrip menu)
        {
            if (menu == null) return;

            // The font height already follows the monitor's DPI (17 px at 100 %).
            int iconSize = menu.Font.Height - 1;
            menu.ImageScalingSize = new System.Drawing.Size(iconSize, iconSize);
            menu.BackColor = Themes.CardColor;
            menu.ForeColor = Themes.ForeColor;
            foreach (var item in menu.Items.OfType<TrayMenuItem>())
                item.ApplyTheme(iconSize);
            menu.Invalidate();
        }

        private static void UpdateTooltip()
        {
            if (_trayIcon == null) return;

            var logic = Controller.CurrentLogic;
            string text;
            if (logic.State != PROGRAM_STATE.Running) text = $"{Controller.ScreenName}\nIdle";
            else if (logic.IsEndless) text = $"{Controller.ScreenName}\nActive — endless mode";
            else text = $"{Controller.ScreenName}\nActive until {logic.EndDateTime.ToShortTimeString()}";

            // NotifyIcon.Text is limited to 63 characters.
            _trayIcon.Text = text.Length > 63 ? text.Substring(0, 63) : text;
        }

        internal static void Exit()
        {
            Controller.CurrentLogic.Stop();
            if (_trayIcon != null) _trayIcon.Visible = false;
            Application.Exit();
        }
    }
}

using PreventPowerSave.Client.SystemTray.NotifyMenuItem;
using PreventPowerSave.CoreElements;
using PreventPowerSave.CoreElements.State;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PreventPowerSave.Client
{
    /// <summary>
    /// The main window: shows whether the PC is being kept awake, a live
    /// countdown, and the Start/Stop button.
    /// </summary>
    public partial class RunDialog : BaseDialog
    {
        public RunDialog()
        {
            InitializeComponent();

            btnScheduler.Glyph = Themes.Glyphs.Calendar;
            btnConfig.Glyph = Themes.Glyphs.Settings;

            Controller.CurrentLogic.Started += CurrentLogic_StateChanged;
            Controller.CurrentLogic.Stoped += CurrentLogic_StateChanged;

            RefreshView();
        }

        public RunDialog(object sender) : this()
        {
            if (sender is ConfigurationNTCommand)
            {
                StartPosition = FormStartPosition.CenterParent;
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            Controller.CurrentLogic.Started -= CurrentLogic_StateChanged;
            Controller.CurrentLogic.Stoped -= CurrentLogic_StateChanged;
            clockTimer.Stop();
            base.OnFormClosed(e);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            clockTimer.Start();
            bthStartAndStop.Focus();
        }

        protected override void OnThemeApplied() => RefreshView();

        private bool IsRunning => Controller.CurrentLogic.State == PROGRAM_STATE.Running;

        private void CurrentLogic_StateChanged(object sender, EventArgs e)
        {
            // Raised from timer threads as well as the UI thread.
            if (IsDisposed || !IsHandleCreated) return;
            if (InvokeRequired) BeginInvoke((Action)RefreshView);
            else RefreshView();
        }

        private void clockTimer_Tick(object sender, EventArgs e) => RefreshView();

        private void RefreshView()
        {
            var logic = Controller.CurrentLogic;
            bool running = IsRunning;

            Text = Controller.ScreenName;

            // Status line
            lbStatus.ForeColor = running ? Themes.Success : Themes.SecondaryForeColor;
            lbStatus.Text = running ? "●  KEEPING YOUR PC AWAKE" : "●  IDLE";

            // Big number + detail line
            if (running && logic.IsEndless)
            {
                lbCountdown.Text = FormatSpan(DateTime.Now - logic.StartDateTime);
                lbDetail.Text = "Endless mode — runs until you stop it";
            }
            else if (running)
            {
                lbCountdown.Text = FormatSpan(logic.EndDateTime - DateTime.Now);
                lbDetail.Text = $"Until {FormatEnd(logic.EndDateTime)}";
            }
            else if (Controller.ConfigData.EndlessMode)
            {
                lbCountdown.Text = "∞";
                lbDetail.Text = "Endless mode — press Start to keep your PC awake";
            }
            else
            {
                lbCountdown.Text = FormatSpan(TimeSpan.FromMinutes(Controller.ConfigData.Interval));
                lbDetail.Text = "Press Start to keep your PC awake";
            }

            lbCountdown.ForeColor = running ? Themes.ForeColor : Themes.SecondaryForeColor;
            lbDetail.ForeColor = Themes.SecondaryForeColor;
            lbHotkey.ForeColor = Themes.SecondaryForeColor;
            lbHotkey.Text = Controller.ConfigData.AfkPreventionEnabled
                ? "Teams status kept active  ·  Ctrl+Alt+S"
                : "Ctrl+Alt+S to start or stop";

            // Progress
            if (running && logic.IsEndless)
            {
                if (pbWorkingStatus.Style != ProgressBarStyle.Marquee)
                    pbWorkingStatus.Style = ProgressBarStyle.Marquee;
            }
            else
            {
                if (pbWorkingStatus.Style != ProgressBarStyle.Blocks)
                    pbWorkingStatus.Style = ProgressBarStyle.Blocks;

                if (running && logic.TotalTickInterval > 0)
                {
                    pbWorkingStatus.Maximum = logic.TotalTickInterval;
                    pbWorkingStatus.Value = Math.Min(logic.TotalTickInterval, logic.RunningTicks);
                }
                else
                {
                    pbWorkingStatus.Value = 0;
                }
            }

            // Start / Stop
            bthStartAndStop.Kind = running ? ButtonKind.Danger : ButtonKind.Accent;
            bthStartAndStop.Glyph = running ? Themes.Glyphs.Stop : Themes.Glyphs.Play;
            bthStartAndStop.Text = running ? "Stop" : "Start";
        }

        private static string FormatSpan(TimeSpan span)
        {
            if (span < TimeSpan.Zero) span = TimeSpan.Zero;
            return span.TotalHours >= 1
                ? $"{(int)span.TotalHours}:{span.Minutes:00}:{span.Seconds:00}"
                : $"{span.Minutes:00}:{span.Seconds:00}";
        }

        private static string FormatEnd(DateTime end)
        {
            string time = end.ToShortTimeString();
            if (end.Date == DateTime.Today) return $"{time} today";
            if (end.Date == DateTime.Today.AddDays(1)) return $"{time} tomorrow";
            return $"{end.ToShortDateString()} {time}";
        }

        private void bthStartAndStop_Click(object sender, EventArgs e)
        {
            if (IsRunning) Controller.CurrentLogic.Stop();
            else Controller.StartConfigured();
            RefreshView();
        }

        private void btnConfig_Click(object sender, EventArgs e)
        {
            Controller.ShowConfigurationDialog(FormStartPosition.CenterParent);
            RefreshView();
        }

        private void btnScheduler_Click(object sender, EventArgs e)
        {
            Controller.ShowSchedulerDialog(FormStartPosition.CenterParent);
        }
    }
}

using PreventPowerSave.Client;
using PreventPowerSave.Client.SystemTray.NotifyMenuItem;
using System;
using System.Windows.Forms;

namespace PreventPowerSave.CoreElements
{
    public static class Controller
    {
        public const string ScreenName = "Prevent PowerSave";

        public static ConfigData ConfigData { get; set; } = new ConfigData();
        public static ConfigurationDialog ConfigurationDialog { get; set; } = null;
        public static SchedulerCollection Schedulers { get; set; } = new SchedulerCollection();
        public static SchedulerDialog SchedulerDialog { get; set; } = null;
        public static RunDialog RunDialog { get; set; } = null;
        public static CurrentLogic CurrentLogic { get; } = new CurrentLogic();

        /// <summary>Starts with the configured mode: endless or the configured interval.</summary>
        internal static void StartConfigured()
        {
            if (ConfigData.EndlessMode)
                CurrentLogic.StartEndless();
            else
                CurrentLogic.Start(ConfigData.Interval);
        }

        public static void ShowConfigurationDialog(FormStartPosition formStartPosition)
        {
            if (ConfigurationDialog != null)
            {
                ConfigurationDialog.Activate();
                return;
            }

            using (ConfigurationDialog = new ConfigurationDialog(ConfigData, "Settings") { StartPosition = formStartPosition })
            {
                try
                {
                    if (ConfigurationDialog.ShowDialog() == DialogResult.Yes)
                    {
                        ConfigData.SetInterval(ConfigurationDialog.InterVal);
                        ConfigData.SetThemeMode(ConfigurationDialog.ThemeMode);
                        ConfigData.SetRunOnStartUp(ConfigurationDialog.RunOnStartUp);
                        ConfigData.SetRunInSystemTray(ConfigurationDialog.RunInSystemTray);
                        ConfigData.SetEndlessMode(ConfigurationDialog.EndlessMode);
                        ConfigData.SetAfkPreventionEnabled(ConfigurationDialog.AfkPreventionEnabled);
                        ConfigData.Save();
                        ApplyAfkPrevention();
                    }
                }
                finally
                {
                    ConfigurationDialog = null;
                }
            }
        }

        internal static void ShowSchedulerDialog(FormStartPosition formStartPosition)
        {
            if (SchedulerDialog != null)
            {
                SchedulerDialog.Activate();
                return;
            }

            using (SchedulerDialog = new SchedulerDialog("Schedule") { StartPosition = formStartPosition })
            {
                try
                {
                    if (SchedulerDialog.ShowDialog() == DialogResult.Yes)
                    {
                        Schedulers.Override(SchedulerDialog.GetSchedulerList());
                        ConfigData.SetScheduler(Schedulers.GetConfigString());
                        ConfigData.Save();
                    }
                }
                finally
                {
                    SchedulerDialog = null;
                }
            }
        }

        internal static void ApplyAfkPrevention()
        {
            if (ConfigData.AfkPreventionEnabled)
                AfkPrevention.Start();
            else
                AfkPrevention.Stop();
        }

        internal static void ShowRunDialog(object sender)
        {
            if (RunDialog != null)
            {
                if (RunDialog.WindowState == FormWindowState.Minimized)
                    RunDialog.WindowState = FormWindowState.Normal;
                RunDialog.Activate();
                return;
            }

            using (RunDialog = new RunDialog(sender))
            {
                try
                {
                    RunDialog.ShowDialog();
                }
                finally
                {
                    RunDialog = null;
                }
            }
        }
    }
}

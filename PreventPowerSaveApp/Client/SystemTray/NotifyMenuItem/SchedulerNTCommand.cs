using PreventPowerSave.CoreElements;
using System.Windows.Forms;

namespace PreventPowerSave.Client.SystemTray.NotifyMenuItem
{
    internal class SchedulerNTCommand : TrayMenuItem
    {
        internal SchedulerNTCommand() : base("Sc&hedule…", "Scheduler", Themes.Glyphs.Calendar)
        {
            Click += (s, e) => Controller.ShowSchedulerDialog(FormStartPosition.CenterScreen);
        }
    }
}

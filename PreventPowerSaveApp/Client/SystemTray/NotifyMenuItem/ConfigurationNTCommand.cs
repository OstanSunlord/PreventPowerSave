using PreventPowerSave.CoreElements;
using System.Windows.Forms;

namespace PreventPowerSave.Client.SystemTray.NotifyMenuItem
{
    internal class ConfigurationNTCommand : TrayMenuItem
    {
        internal ConfigurationNTCommand() : base("Se&ttings…", "Config", Themes.Glyphs.Settings)
        {
            Click += (s, e) => Controller.ShowConfigurationDialog(FormStartPosition.CenterScreen);
        }
    }
}

using PreventPowerSave.CoreElements;

namespace PreventPowerSave.Client.SystemTray.NotifyMenuItem
{
    internal class ExitNTCommand : TrayMenuItem
    {
        internal ExitNTCommand() : base("E&xit", "Exit", Themes.Glyphs.Power)
        {
            Click += (s, e) => NotifyIconLogic.Exit();
        }
    }
}

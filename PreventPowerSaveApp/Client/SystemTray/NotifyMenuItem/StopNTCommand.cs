using PreventPowerSave.CoreElements;
using PreventPowerSave.CoreElements.State;

namespace PreventPowerSave.Client.SystemTray.NotifyMenuItem
{
    internal class StopNTCommand : TrayMenuItem
    {
        internal StopNTCommand() : base("S&top", "Stop", Themes.Glyphs.Stop)
        {
            Click += (s, e) => Controller.CurrentLogic.Stop();
            Controller.CurrentLogic.StateChanged += (s, e) => OnUiThread(UpdateEnabled);
            UpdateEnabled();
        }

        private void UpdateEnabled() => Enabled = Controller.CurrentLogic.State == PROGRAM_STATE.Running;
    }
}

using PreventPowerSave.CoreElements;
using PreventPowerSave.CoreElements.State;

namespace PreventPowerSave.Client.SystemTray.NotifyMenuItem
{
    internal class StartNTCommand : TrayMenuItem
    {
        internal StartNTCommand() : base("&Start", "Start", Themes.Glyphs.Play)
        {
            Click += (s, e) => Controller.StartConfigured();
            Controller.CurrentLogic.StateChanged += (s, e) => OnUiThread(UpdateEnabled);
            UpdateEnabled();
        }

        private void UpdateEnabled() => Enabled = Controller.CurrentLogic.State != PROGRAM_STATE.Running;
    }
}

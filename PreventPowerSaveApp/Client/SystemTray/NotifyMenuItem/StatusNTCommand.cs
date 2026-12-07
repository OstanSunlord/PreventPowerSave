using PreventPowerSave.CoreElements;
using PreventPowerSave.CoreElements.State;
using System.Drawing;

namespace PreventPowerSave.Client.SystemTray.NotifyMenuItem
{
    /// <summary>The menu header: app name and current state. Opens the main window.</summary>
    internal class StatusNTCommand : TrayMenuItem
    {
        internal StatusNTCommand() : base(Controller.ScreenName, "Status", Themes.Glyphs.Lightning)
        {
            Font = Themes.TextFont(9.75f, FontStyle.Bold);
            Click += (s, e) => Controller.ShowRunDialog(this);
            Controller.CurrentLogic.StateChanged += (s, e) => OnUiThread(UpdateText);
            UpdateText();
        }

        private void UpdateText()
        {
            Text = Controller.CurrentLogic.State == PROGRAM_STATE.Running
                ? $"{Controller.ScreenName}  ·  Active"
                : Controller.ScreenName;
        }
    }
}

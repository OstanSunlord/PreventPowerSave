using PreventPowerSave.CoreElements;
using PreventPowerSave.CoreElements.State;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PreventPowerSave.Client
{
    public partial class ConfigurationDialog : BaseDialog
    {
        public ConfigurationDialog(ConfigData configData, string text)
        {
            InitializeComponent();
            Text = text;
            ConfigData = configData;

            rowDuration.Glyph = Themes.Glyphs.Stopwatch;
            rowEndless.Glyph = Themes.Glyphs.Repeat;
            rowAfk.Glyph = Themes.Glyphs.Person;
            rowTheme.Glyph = Themes.Glyphs.Color;
            rowTray.Glyph = Themes.Glyphs.Window;
            rowStartup.Glyph = Themes.Glyphs.Power;

            cbEndlessMode.CheckedChanged += (s, e) => nudInterval.Enabled = !cbEndlessMode.Checked;
        }

        public ConfigData ConfigData { get; }

        public string InterVal
        {
            get => ((int)nudInterval.Value).ToString();
            set
            {
                if (int.TryParse(value, out int minutes))
                    nudInterval.Value = Math.Max(nudInterval.Minimum, Math.Min(nudInterval.Maximum, minutes));
            }
        }

        public string ThemeMode
        {
            get => cbThemeSelect.Text;
            set => cbThemeSelect.SelectedItem = value;
        }

        public bool RunOnStartUp
        {
            get => cbRunOnStart.Checked;
            set => cbRunOnStart.Checked = value;
        }

        public bool RunInSystemTray
        {
            get => cbRunAsSystemTray.Checked;
            set => cbRunAsSystemTray.Checked = value;
        }

        public bool EndlessMode
        {
            get => cbEndlessMode.Checked;
            set => cbEndlessMode.Checked = value;
        }

        public bool AfkPreventionEnabled
        {
            get => cbAfkPrevention.Checked;
            set => cbAfkPrevention.Checked = value;
        }

        protected override void OnLoad(EventArgs e)
        {
            cbThemeSelect.Items.Clear();
            foreach (THEMEMODE_STATE item in new[] { THEMEMODE_STATE.System, THEMEMODE_STATE.LightMode, THEMEMODE_STATE.DarkMode })
            {
                cbThemeSelect.Items.Add(item.GetEnumDescription());
            }

            InterVal = ConfigData.Interval.ToString();
            ThemeMode = ConfigData.ThemeMode.GetEnumDescription();
            RunOnStartUp = ConfigData.RunOnStartUp;
            RunInSystemTray = ConfigData.RunInSystemTray;
            EndlessMode = ConfigData.EndlessMode;
            AfkPreventionEnabled = ConfigData.AfkPreventionEnabled;
            nudInterval.Enabled = !EndlessMode;

            base.OnLoad(e);
        }

        protected override void OnThemeApplied()
        {
            lbSessionHeader.ForeColor = Themes.ForeColor;
            lbAppHeader.ForeColor = Themes.ForeColor;
        }

        private void btn_Click(object sender, EventArgs e)
        {
            if (sender is Button button)
            {
                DialogResult = button.DialogResult;
                Close();
            }
        }
    }
}

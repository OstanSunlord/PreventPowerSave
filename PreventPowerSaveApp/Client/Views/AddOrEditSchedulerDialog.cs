using PreventPowerSave.CoreElements;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PreventPowerSave.Client
{
    public partial class AddOrEditSchedulerDialog : BaseDialog
    {
        public AddOrEditSchedulerDialog(string text)
        {
            InitializeComponent();
            Text = text;
            lbHeader.Text = text;

            // From: 00:00 – 23:00, To: 01:00 – 24:00
            for (int hour = 0; hour < 24; hour++) cbStart.Items.Add($"{hour:00}:00");
            for (int hour = 1; hour <= 24; hour++) cbEnd.Items.Add($"{hour:00}:00");

            Start = 8;
            End = 17;

            txTitle.TextChanged += (s, e) => lbError.Text = string.Empty;
            cbStart.SelectedIndexChanged += (s, e) => lbError.Text = string.Empty;
            cbEnd.SelectedIndexChanged += (s, e) => lbError.Text = string.Empty;
        }

        public string Title
        {
            get => txTitle.Text.Trim();
            set => txTitle.Text = value;
        }

        /// <summary>Start hour, 0–23.</summary>
        public int Start
        {
            get => cbStart.SelectedIndex;
            private set => cbStart.SelectedIndex = Math.Max(0, Math.Min(23, value));
        }

        /// <summary>End hour, 1–24.</summary>
        public int End
        {
            get => cbEnd.SelectedIndex + 1;
            private set => cbEnd.SelectedIndex = Math.Max(1, Math.Min(24, value)) - 1;
        }

        internal void SetStart(string start)
        {
            if (int.TryParse(start, out int value))
            {
                Start = value;
            }
        }

        internal void SetEnd(string end)
        {
            if (int.TryParse(end, out int value))
            {
                // 0 has always meant midnight at the end of the day.
                End = value == 0 ? 24 : value;
            }
        }

        protected override void OnThemeApplied()
        {
            lbError.ForeColor = Themes.Danger;
            lbTitleHeader.ForeColor = Themes.SecondaryForeColor;
            lbStartHeader.ForeColor = Themes.SecondaryForeColor;
            lbEndHeader.ForeColor = Themes.SecondaryForeColor;
        }

        private void btn_Click(object sender, EventArgs e)
        {
            if (sender is Button button)
            {
                DialogResult = button.DialogResult;
                Close();
            }
        }

        private string ValidateInput()
        {
            if (string.IsNullOrEmpty(Title)) return "Give the schedule a name.";
            if (End <= Start) return "The end time must be after the start time.";
            return null;
        }

        private void AddOrEditSchedulerDialog_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (DialogResult != DialogResult.Yes) return;

            string error = ValidateInput();
            if (error != null)
            {
                lbError.Text = error;
                e.Cancel = true;
                DialogResult = DialogResult.None;
                (string.IsNullOrEmpty(Title) ? (Control)txTitle : cbEnd).Focus();
            }
        }
    }
}

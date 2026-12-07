using PreventPowerSave.CoreElements;
using System;
using System.Windows.Forms;

namespace PreventPowerSave.Client
{
    /// <summary>
    /// Base for every window in the app. Applies the current theme to the window
    /// frame (dark title bar, caption colour, rounded corners on Windows 11) and to
    /// all child controls, and re-applies it when the theme changes.
    /// </summary>
    public partial class BaseDialog : Form
    {
        public BaseDialog()
        {
            // InitializeComponent() is not called here: each derived dialog runs its own.
            Icon = Properties.Resources.lightning;
            KeyPreview = true;
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            Themes.Changed += Themes_Changed;
            UpdateTheme();
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            Themes.Changed -= Themes_Changed;
            base.OnHandleDestroyed(e);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            // Child controls created by InitializeComponent() in the derived form exist now.
            UpdateTheme();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Escape && !e.Handled)
            {
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private void Themes_Changed(object sender, EventArgs e)
        {
            if (IsDisposed || !IsHandleCreated) return;

            if (InvokeRequired) BeginInvoke((Action)UpdateTheme);
            else UpdateTheme();
        }

        private void UpdateTheme()
        {
            SuspendLayout();
            BackColor = Themes.BackColor;
            ForeColor = Themes.ForeColor;
            ApplyTheme(Controls);
            OnThemeApplied();
            ResumeLayout();

            NativeMethods.ApplyWindowFrame(Handle, Themes.IsDark, Themes.BackColor, Themes.ForeColor, Themes.CardBorderColor);
            Invalidate(true);
        }

        /// <summary>Override to colour controls that need more than the defaults (headings, grids).</summary>
        protected virtual void OnThemeApplied() { }

        private static void ApplyTheme(Control.ControlCollection controls)
        {
            foreach (Control ctrl in controls)
            {
                if (ctrl is IThemeAware themed)
                {
                    themed.ApplyTheme();
                }
                else if (ctrl is ComboBox combo)
                {
                    // Native styling: Windows draws a proper dark combo box with DarkMode_CFD.
                    combo.FlatStyle = FlatStyle.Standard;
                    combo.BackColor = Themes.InputBackColor;
                    combo.ForeColor = Themes.ForeColor;
                    NativeMethods.SetControlTheme(combo.Handle, Themes.IsDark, "DarkMode_CFD");
                }
                else if (ctrl is ScrollBar)
                {
                    NativeMethods.SetControlTheme(ctrl.Handle, Themes.IsDark, "DarkMode_Explorer");
                }
                else if (ctrl is TextBox || ctrl is NumericUpDown)
                {
                    ctrl.BackColor = Themes.InputBackColor;
                    ctrl.ForeColor = Themes.ForeColor;
                }
                else if (ctrl is DataGridView)
                {
                    // Cells are themed by the owning dialog in OnThemeApplied();
                    // its scroll bars are handled by the recursion below.
                }
                else
                {
                    ctrl.ForeColor = Themes.ForeColor;
                }

                // Recurse into containers (cards, panels, settings rows).
                if (ctrl.Controls.Count > 0 && !(ctrl is NumericUpDown))
                    ApplyTheme(ctrl.Controls);
            }
        }
    }
}

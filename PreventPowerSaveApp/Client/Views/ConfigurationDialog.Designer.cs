
namespace PreventPowerSave.Client
{
    partial class ConfigurationDialog
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lbHeader = new System.Windows.Forms.Label();
            this.lbSessionHeader = new System.Windows.Forms.Label();
            this.lbAppHeader = new System.Windows.Forms.Label();
            this.rowDuration = new PreventPowerSave.Client.SettingsRow();
            this.rowEndless = new PreventPowerSave.Client.SettingsRow();
            this.rowAfk = new PreventPowerSave.Client.SettingsRow();
            this.rowTheme = new PreventPowerSave.Client.SettingsRow();
            this.rowTray = new PreventPowerSave.Client.SettingsRow();
            this.rowStartup = new PreventPowerSave.Client.SettingsRow();
            this.nudInterval = new System.Windows.Forms.NumericUpDown();
            this.cbThemeSelect = new System.Windows.Forms.ComboBox();
            this.cbEndlessMode = new PreventPowerSave.Client.ToggleSwitch();
            this.cbAfkPrevention = new PreventPowerSave.Client.ToggleSwitch();
            this.cbRunAsSystemTray = new PreventPowerSave.Client.ToggleSwitch();
            this.cbRunOnStart = new PreventPowerSave.Client.ToggleSwitch();
            this.footer = new PreventPowerSave.Client.FooterPanel();
            this.btnAmend = new PreventPowerSave.Client.AButton(this.components);
            this.btnClose = new PreventPowerSave.Client.AButton(this.components);
            this.rowDuration.SuspendLayout();
            this.rowEndless.SuspendLayout();
            this.rowAfk.SuspendLayout();
            this.rowTheme.SuspendLayout();
            this.rowTray.SuspendLayout();
            this.rowStartup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudInterval)).BeginInit();
            this.footer.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbHeader
            // 
            this.lbHeader.Font = new System.Drawing.Font("Segoe UI Semibold", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbHeader.Location = new System.Drawing.Point(20, 16);
            this.lbHeader.Name = "lbHeader";
            this.lbHeader.Size = new System.Drawing.Size(416, 44);
            this.lbHeader.TabIndex = 0;
            this.lbHeader.Text = "Settings";
            this.lbHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbSessionHeader
            // 
            this.lbSessionHeader.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbSessionHeader.Location = new System.Drawing.Point(24, 68);
            this.lbSessionHeader.Name = "lbSessionHeader";
            this.lbSessionHeader.Size = new System.Drawing.Size(412, 22);
            this.lbSessionHeader.TabIndex = 1;
            this.lbSessionHeader.Text = "Session";
            // 
            // lbAppHeader
            // 
            this.lbAppHeader.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbAppHeader.Location = new System.Drawing.Point(24, 306);
            this.lbAppHeader.Name = "lbAppHeader";
            this.lbAppHeader.Size = new System.Drawing.Size(412, 22);
            this.lbAppHeader.TabIndex = 5;
            this.lbAppHeader.Text = "App";
            // 
            // rowDuration
            // 
            this.rowDuration.Controls.Add(this.nudInterval);
            this.rowDuration.Description = "How long to keep your PC awake";
            this.rowDuration.Location = new System.Drawing.Point(24, 94);
            this.rowDuration.Name = "rowDuration";
            this.rowDuration.Size = new System.Drawing.Size(412, 64);
            this.rowDuration.TabIndex = 2;
            this.rowDuration.Title = "Duration (minutes)";
            // 
            // rowEndless
            // 
            this.rowEndless.Controls.Add(this.cbEndlessMode);
            this.rowEndless.Description = "Keep running until you stop it";
            this.rowEndless.Location = new System.Drawing.Point(24, 162);
            this.rowEndless.Name = "rowEndless";
            this.rowEndless.Size = new System.Drawing.Size(412, 64);
            this.rowEndless.TabIndex = 3;
            this.rowEndless.Title = "Endless mode";
            // 
            // rowAfk
            // 
            this.rowAfk.Controls.Add(this.cbAfkPrevention);
            this.rowAfk.Description = "Nudges the mouse 1 px after 4½ minutes idle";
            this.rowAfk.Location = new System.Drawing.Point(24, 230);
            this.rowAfk.Name = "rowAfk";
            this.rowAfk.Size = new System.Drawing.Size(412, 64);
            this.rowAfk.TabIndex = 4;
            this.rowAfk.Title = "Keep Teams status active";
            // 
            // rowTheme
            // 
            this.rowTheme.Controls.Add(this.cbThemeSelect);
            this.rowTheme.Description = "Light, dark, or follow Windows";
            this.rowTheme.Location = new System.Drawing.Point(24, 332);
            this.rowTheme.Name = "rowTheme";
            this.rowTheme.Size = new System.Drawing.Size(412, 64);
            this.rowTheme.TabIndex = 6;
            this.rowTheme.Title = "App theme";
            // 
            // rowTray
            // 
            this.rowTray.Controls.Add(this.cbRunAsSystemTray);
            this.rowTray.Description = "Takes effect after a restart";
            this.rowTray.Location = new System.Drawing.Point(24, 400);
            this.rowTray.Name = "rowTray";
            this.rowTray.Size = new System.Drawing.Size(412, 64);
            this.rowTray.TabIndex = 7;
            this.rowTray.Title = "Run in the system tray";
            // 
            // rowStartup
            // 
            this.rowStartup.Controls.Add(this.cbRunOnStart);
            this.rowStartup.Description = "Open Prevent PowerSave when you sign in";
            this.rowStartup.Location = new System.Drawing.Point(24, 468);
            this.rowStartup.Name = "rowStartup";
            this.rowStartup.Size = new System.Drawing.Size(412, 64);
            this.rowStartup.TabIndex = 8;
            this.rowStartup.Title = "Start with Windows";
            // 
            // nudInterval
            // 
            this.nudInterval.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudInterval.Increment = new decimal(new int[] { 15, 0, 0, 0 });
            this.nudInterval.Maximum = new decimal(new int[] { 1440, 0, 0, 0 });
            this.nudInterval.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudInterval.Name = "nudInterval";
            this.nudInterval.Size = new System.Drawing.Size(90, 25);
            this.nudInterval.TabIndex = 0;
            this.nudInterval.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudInterval.Value = new decimal(new int[] { 120, 0, 0, 0 });
            // 
            // cbThemeSelect
            // 
            this.cbThemeSelect.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbThemeSelect.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.cbThemeSelect.Name = "cbThemeSelect";
            this.cbThemeSelect.Size = new System.Drawing.Size(180, 25);
            this.cbThemeSelect.TabIndex = 0;
            // 
            // cbEndlessMode
            // 
            this.cbEndlessMode.Name = "cbEndlessMode";
            this.cbEndlessMode.Size = new System.Drawing.Size(100, 28);
            this.cbEndlessMode.TabIndex = 0;
            // 
            // cbAfkPrevention
            // 
            this.cbAfkPrevention.Name = "cbAfkPrevention";
            this.cbAfkPrevention.Size = new System.Drawing.Size(100, 28);
            this.cbAfkPrevention.TabIndex = 0;
            // 
            // cbRunAsSystemTray
            // 
            this.cbRunAsSystemTray.Name = "cbRunAsSystemTray";
            this.cbRunAsSystemTray.Size = new System.Drawing.Size(100, 28);
            this.cbRunAsSystemTray.TabIndex = 0;
            // 
            // cbRunOnStart
            // 
            this.cbRunOnStart.Name = "cbRunOnStart";
            this.cbRunOnStart.Size = new System.Drawing.Size(100, 28);
            this.cbRunOnStart.TabIndex = 0;
            // 
            // footer
            // 
            this.footer.Controls.Add(this.btnAmend);
            this.footer.Controls.Add(this.btnClose);
            this.footer.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.footer.Location = new System.Drawing.Point(0, 552);
            this.footer.Name = "footer";
            this.footer.Size = new System.Drawing.Size(460, 72);
            this.footer.TabIndex = 9;
            // 
            // btnAmend
            // 
            this.btnAmend.DialogResult = System.Windows.Forms.DialogResult.Yes;
            this.btnAmend.Kind = PreventPowerSave.Client.ButtonKind.Accent;
            this.btnAmend.Location = new System.Drawing.Point(228, 20);
            this.btnAmend.Name = "btnAmend";
            this.btnAmend.Size = new System.Drawing.Size(100, 32);
            this.btnAmend.TabIndex = 0;
            this.btnAmend.Text = "Save";
            this.btnAmend.Click += new System.EventHandler(this.btn_Click);
            // 
            // btnClose
            // 
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Location = new System.Drawing.Point(336, 20);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 32);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "Cancel";
            this.btnClose.Click += new System.EventHandler(this.btn_Click);
            // 
            // ConfigurationDialog
            // 
            this.AcceptButton = this.btnAmend;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(460, 624);
            this.Controls.Add(this.footer);
            this.Controls.Add(this.rowStartup);
            this.Controls.Add(this.rowTray);
            this.Controls.Add(this.rowTheme);
            this.Controls.Add(this.rowAfk);
            this.Controls.Add(this.rowEndless);
            this.Controls.Add(this.rowDuration);
            this.Controls.Add(this.lbAppHeader);
            this.Controls.Add(this.lbSessionHeader);
            this.Controls.Add(this.lbHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ConfigurationDialog";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Settings";
            this.rowDuration.ResumeLayout(false);
            this.rowEndless.ResumeLayout(false);
            this.rowAfk.ResumeLayout(false);
            this.rowTheme.ResumeLayout(false);
            this.rowTray.ResumeLayout(false);
            this.rowStartup.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudInterval)).EndInit();
            this.footer.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lbHeader;
        private System.Windows.Forms.Label lbSessionHeader;
        private System.Windows.Forms.Label lbAppHeader;
        private SettingsRow rowDuration;
        private SettingsRow rowEndless;
        private SettingsRow rowAfk;
        private SettingsRow rowTheme;
        private SettingsRow rowTray;
        private SettingsRow rowStartup;
        private System.Windows.Forms.NumericUpDown nudInterval;
        private System.Windows.Forms.ComboBox cbThemeSelect;
        private ToggleSwitch cbEndlessMode;
        private ToggleSwitch cbAfkPrevention;
        private ToggleSwitch cbRunAsSystemTray;
        private ToggleSwitch cbRunOnStart;
        private FooterPanel footer;
        private AButton btnAmend;
        private AButton btnClose;
    }
}

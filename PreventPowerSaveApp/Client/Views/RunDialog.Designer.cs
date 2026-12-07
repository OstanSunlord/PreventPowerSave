
namespace PreventPowerSave.Client
{
    partial class RunDialog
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
            this.lbStatus = new System.Windows.Forms.Label();
            this.lbCountdown = new System.Windows.Forms.Label();
            this.lbDetail = new System.Windows.Forms.Label();
            this.pbWorkingStatus = new PreventPowerSave.Client.ModernProgressBar();
            this.bthStartAndStop = new PreventPowerSave.Client.AButton(this.components);
            this.btnScheduler = new PreventPowerSave.Client.AButton(this.components);
            this.btnConfig = new PreventPowerSave.Client.AButton(this.components);
            this.lbHotkey = new System.Windows.Forms.Label();
            this.clockTimer = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            //
            // lbStatus
            //
            this.lbStatus.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbStatus.Location = new System.Drawing.Point(22, 22);
            this.lbStatus.Name = "lbStatus";
            this.lbStatus.Size = new System.Drawing.Size(356, 20);
            this.lbStatus.TabIndex = 1;
            this.lbStatus.Text = "●  IDLE";
            this.lbStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lbCountdown
            //
            this.lbCountdown.Font = new System.Drawing.Font("Segoe UI Semibold", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCountdown.Location = new System.Drawing.Point(16, 46);
            this.lbCountdown.Name = "lbCountdown";
            this.lbCountdown.Size = new System.Drawing.Size(368, 60);
            this.lbCountdown.TabIndex = 2;
            this.lbCountdown.Text = "2:00:00";
            this.lbCountdown.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbCountdown.UseMnemonic = false;
            //
            // lbDetail
            //
            this.lbDetail.AutoEllipsis = true;
            this.lbDetail.Location = new System.Drawing.Point(22, 106);
            this.lbDetail.Name = "lbDetail";
            this.lbDetail.Size = new System.Drawing.Size(356, 22);
            this.lbDetail.TabIndex = 3;
            this.lbDetail.Text = "Press Start to keep your PC awake";
            this.lbDetail.UseMnemonic = false;
            //
            // pbWorkingStatus
            //
            this.pbWorkingStatus.Location = new System.Drawing.Point(24, 142);
            this.pbWorkingStatus.Name = "pbWorkingStatus";
            this.pbWorkingStatus.Size = new System.Drawing.Size(352, 8);
            this.pbWorkingStatus.TabIndex = 4;
            //
            // bthStartAndStop
            //
            this.bthStartAndStop.Kind = PreventPowerSave.Client.ButtonKind.Accent;
            this.bthStartAndStop.Location = new System.Drawing.Point(24, 168);
            this.bthStartAndStop.Name = "bthStartAndStop";
            this.bthStartAndStop.Size = new System.Drawing.Size(352, 40);
            this.bthStartAndStop.TabIndex = 5;
            this.bthStartAndStop.Text = "Start";
            this.bthStartAndStop.Click += new System.EventHandler(this.bthStartAndStop_Click);
            //
            // btnScheduler
            //
            this.btnScheduler.Kind = PreventPowerSave.Client.ButtonKind.Subtle;
            this.btnScheduler.Location = new System.Drawing.Point(16, 222);
            this.btnScheduler.Name = "btnScheduler";
            this.btnScheduler.Size = new System.Drawing.Size(112, 34);
            this.btnScheduler.TabIndex = 6;
            this.btnScheduler.Text = "Schedule";
            this.btnScheduler.Click += new System.EventHandler(this.btnScheduler_Click);
            //
            // btnConfig
            //
            this.btnConfig.Kind = PreventPowerSave.Client.ButtonKind.Subtle;
            this.btnConfig.Location = new System.Drawing.Point(130, 222);
            this.btnConfig.Name = "btnConfig";
            this.btnConfig.Size = new System.Drawing.Size(108, 34);
            this.btnConfig.TabIndex = 7;
            this.btnConfig.Text = "Settings";
            this.btnConfig.Click += new System.EventHandler(this.btnConfig_Click);
            //
            // lbHotkey
            //
            this.lbHotkey.AutoEllipsis = true;
            this.lbHotkey.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbHotkey.Location = new System.Drawing.Point(238, 222);
            this.lbHotkey.Name = "lbHotkey";
            this.lbHotkey.Size = new System.Drawing.Size(140, 34);
            this.lbHotkey.TabIndex = 8;
            this.lbHotkey.Text = "Ctrl+Alt+S to start or stop";
            this.lbHotkey.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lbHotkey.UseMnemonic = false;
            //
            // clockTimer
            //
            this.clockTimer.Interval = 1000;
            this.clockTimer.Tick += new System.EventHandler(this.clockTimer_Tick);
            //
            // RunDialog
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(400, 272);
            this.Controls.Add(this.lbHotkey);
            this.Controls.Add(this.btnConfig);
            this.Controls.Add(this.btnScheduler);
            this.Controls.Add(this.bthStartAndStop);
            this.Controls.Add(this.pbWorkingStatus);
            this.Controls.Add(this.lbDetail);
            this.Controls.Add(this.lbCountdown);
            this.Controls.Add(this.lbStatus);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "RunDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Prevent PowerSave";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lbStatus;
        private System.Windows.Forms.Label lbCountdown;
        private System.Windows.Forms.Label lbDetail;
        private ModernProgressBar pbWorkingStatus;
        private AButton bthStartAndStop;
        private AButton btnScheduler;
        private AButton btnConfig;
        private System.Windows.Forms.Label lbHotkey;
        private System.Windows.Forms.Timer clockTimer;
    }
}

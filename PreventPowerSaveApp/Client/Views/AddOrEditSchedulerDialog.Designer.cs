
namespace PreventPowerSave.Client
{
    partial class AddOrEditSchedulerDialog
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
            this.lbTitleHeader = new System.Windows.Forms.Label();
            this.txTitle = new System.Windows.Forms.TextBox();
            this.lbStartHeader = new System.Windows.Forms.Label();
            this.cbStart = new System.Windows.Forms.ComboBox();
            this.lbEndHeader = new System.Windows.Forms.Label();
            this.cbEnd = new System.Windows.Forms.ComboBox();
            this.lbError = new System.Windows.Forms.Label();
            this.footer = new PreventPowerSave.Client.FooterPanel();
            this.btnAmend = new PreventPowerSave.Client.AButton(this.components);
            this.btnCancel = new PreventPowerSave.Client.AButton(this.components);
            this.footer.SuspendLayout();
            this.SuspendLayout();
            //
            // lbHeader
            //
            this.lbHeader.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbHeader.Location = new System.Drawing.Point(20, 16);
            this.lbHeader.Name = "lbHeader";
            this.lbHeader.Size = new System.Drawing.Size(320, 36);
            this.lbHeader.TabIndex = 0;
            this.lbHeader.Text = "Add schedule";
            this.lbHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lbTitleHeader
            //
            this.lbTitleHeader.Location = new System.Drawing.Point(24, 62);
            this.lbTitleHeader.Name = "lbTitleHeader";
            this.lbTitleHeader.Size = new System.Drawing.Size(312, 20);
            this.lbTitleHeader.TabIndex = 1;
            this.lbTitleHeader.Text = "Name";
            //
            // txTitle
            //
            this.txTitle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txTitle.Location = new System.Drawing.Point(24, 84);
            this.txTitle.MaxLength = 60;
            this.txTitle.Name = "txTitle";
            this.txTitle.Size = new System.Drawing.Size(312, 25);
            this.txTitle.TabIndex = 2;
            //
            // lbStartHeader
            //
            this.lbStartHeader.Location = new System.Drawing.Point(24, 122);
            this.lbStartHeader.Name = "lbStartHeader";
            this.lbStartHeader.Size = new System.Drawing.Size(148, 20);
            this.lbStartHeader.TabIndex = 3;
            this.lbStartHeader.Text = "From";
            //
            // cbStart
            //
            this.cbStart.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbStart.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.cbStart.Location = new System.Drawing.Point(24, 144);
            this.cbStart.MaxDropDownItems = 12;
            this.cbStart.Name = "cbStart";
            this.cbStart.Size = new System.Drawing.Size(148, 25);
            this.cbStart.TabIndex = 4;
            //
            // lbEndHeader
            //
            this.lbEndHeader.Location = new System.Drawing.Point(188, 122);
            this.lbEndHeader.Name = "lbEndHeader";
            this.lbEndHeader.Size = new System.Drawing.Size(148, 20);
            this.lbEndHeader.TabIndex = 5;
            this.lbEndHeader.Text = "To";
            //
            // cbEnd
            //
            this.cbEnd.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbEnd.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.cbEnd.Location = new System.Drawing.Point(188, 144);
            this.cbEnd.MaxDropDownItems = 12;
            this.cbEnd.Name = "cbEnd";
            this.cbEnd.Size = new System.Drawing.Size(148, 25);
            this.cbEnd.TabIndex = 6;
            //
            // lbError
            //
            this.lbError.Location = new System.Drawing.Point(24, 180);
            this.lbError.Name = "lbError";
            this.lbError.Size = new System.Drawing.Size(312, 22);
            this.lbError.TabIndex = 7;
            //
            // footer
            //
            this.footer.Controls.Add(this.btnAmend);
            this.footer.Controls.Add(this.btnCancel);
            this.footer.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.footer.Location = new System.Drawing.Point(0, 214);
            this.footer.Name = "footer";
            this.footer.Size = new System.Drawing.Size(360, 72);
            this.footer.TabIndex = 8;
            //
            // btnAmend
            //
            this.btnAmend.DialogResult = System.Windows.Forms.DialogResult.Yes;
            this.btnAmend.Kind = PreventPowerSave.Client.ButtonKind.Accent;
            this.btnAmend.Location = new System.Drawing.Point(128, 20);
            this.btnAmend.Name = "btnAmend";
            this.btnAmend.Size = new System.Drawing.Size(100, 32);
            this.btnAmend.TabIndex = 0;
            this.btnAmend.Text = "Save";
            this.btnAmend.Click += new System.EventHandler(this.btn_Click);
            //
            // btnCancel
            //
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(236, 20);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 32);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btn_Click);
            //
            // AddOrEditSchedulerDialog
            //
            this.AcceptButton = this.btnAmend;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(360, 286);
            this.Controls.Add(this.footer);
            this.Controls.Add(this.lbError);
            this.Controls.Add(this.cbEnd);
            this.Controls.Add(this.lbEndHeader);
            this.Controls.Add(this.cbStart);
            this.Controls.Add(this.lbStartHeader);
            this.Controls.Add(this.txTitle);
            this.Controls.Add(this.lbTitleHeader);
            this.Controls.Add(this.lbHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddOrEditSchedulerDialog";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Add schedule";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.AddOrEditSchedulerDialog_FormClosing);
            this.footer.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbHeader;
        private System.Windows.Forms.Label lbTitleHeader;
        private System.Windows.Forms.TextBox txTitle;
        private System.Windows.Forms.Label lbStartHeader;
        private System.Windows.Forms.ComboBox cbStart;
        private System.Windows.Forms.Label lbEndHeader;
        private System.Windows.Forms.ComboBox cbEnd;
        private System.Windows.Forms.Label lbError;
        private FooterPanel footer;
        private AButton btnAmend;
        private AButton btnCancel;
    }
}


namespace PreventPowerSave.Client
{
    partial class SchedulerDialog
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
            this.lbDescription = new System.Windows.Forms.Label();
            this.btnAdd = new PreventPowerSave.Client.AButton(this.components);
            this.btnEdit = new PreventPowerSave.Client.AButton(this.components);
            this.btnDelete = new PreventPowerSave.Client.AButton(this.components);
            this.cardGrid = new PreventPowerSave.Client.Card();
            this.lbEmpty = new System.Windows.Forms.Label();
            this.dgvScheduler = new System.Windows.Forms.DataGridView();
            this.Title = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.StartTid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.EndTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.footer = new PreventPowerSave.Client.FooterPanel();
            this.btnAmend = new PreventPowerSave.Client.AButton(this.components);
            this.btnClose = new PreventPowerSave.Client.AButton(this.components);
            this.cardGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvScheduler)).BeginInit();
            this.footer.SuspendLayout();
            this.SuspendLayout();
            //
            // lbHeader
            //
            this.lbHeader.Font = new System.Drawing.Font("Segoe UI Semibold", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbHeader.Location = new System.Drawing.Point(20, 16);
            this.lbHeader.Name = "lbHeader";
            this.lbHeader.Size = new System.Drawing.Size(476, 44);
            this.lbHeader.TabIndex = 0;
            this.lbHeader.Text = "Schedule";
            this.lbHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lbDescription
            //
            this.lbDescription.Location = new System.Drawing.Point(24, 60);
            this.lbDescription.Name = "lbDescription";
            this.lbDescription.Size = new System.Drawing.Size(472, 22);
            this.lbDescription.TabIndex = 1;
            this.lbDescription.Text = "Prevent PowerSave starts on its own during these hours, every day.";
            //
            // btnAdd
            //
            this.btnAdd.Kind = PreventPowerSave.Client.ButtonKind.Accent;
            this.btnAdd.Location = new System.Drawing.Point(24, 94);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(96, 32);
            this.btnAdd.TabIndex = 2;
            this.btnAdd.Text = "Add";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            //
            // btnEdit
            //
            this.btnEdit.Kind = PreventPowerSave.Client.ButtonKind.Subtle;
            this.btnEdit.Location = new System.Drawing.Point(126, 94);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(88, 32);
            this.btnEdit.TabIndex = 3;
            this.btnEdit.Text = "Edit";
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            //
            // btnDelete
            //
            this.btnDelete.Kind = PreventPowerSave.Client.ButtonKind.Subtle;
            this.btnDelete.Location = new System.Drawing.Point(218, 94);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(100, 32);
            this.btnDelete.TabIndex = 4;
            this.btnDelete.Text = "Delete";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            //
            // cardGrid
            //
            this.cardGrid.Controls.Add(this.lbEmpty);
            this.cardGrid.Controls.Add(this.dgvScheduler);
            this.cardGrid.Location = new System.Drawing.Point(24, 138);
            this.cardGrid.Name = "cardGrid";
            this.cardGrid.Padding = new System.Windows.Forms.Padding(6);
            this.cardGrid.Size = new System.Drawing.Size(472, 236);
            this.cardGrid.TabIndex = 5;
            //
            // lbEmpty
            //
            this.lbEmpty.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lbEmpty.Location = new System.Drawing.Point(8, 110);
            this.lbEmpty.Name = "lbEmpty";
            this.lbEmpty.Size = new System.Drawing.Size(456, 44);
            this.lbEmpty.TabIndex = 1;
            this.lbEmpty.Text = "No schedules yet.\r\nSelect Add to keep your PC awake during set hours.";
            this.lbEmpty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // dgvScheduler
            //
            this.dgvScheduler.AllowUserToAddRows = false;
            this.dgvScheduler.AllowUserToDeleteRows = false;
            this.dgvScheduler.AllowUserToResizeRows = false;
            this.dgvScheduler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvScheduler.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvScheduler.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvScheduler.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvScheduler.ColumnHeadersHeight = 36;
            this.dgvScheduler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvScheduler.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Title,
            this.StartTid,
            this.EndTime});
            this.dgvScheduler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvScheduler.Location = new System.Drawing.Point(6, 6);
            this.dgvScheduler.MultiSelect = false;
            this.dgvScheduler.Name = "dgvScheduler";
            this.dgvScheduler.ReadOnly = true;
            this.dgvScheduler.RowHeadersVisible = false;
            this.dgvScheduler.RowTemplate.Height = 36;
            this.dgvScheduler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvScheduler.Size = new System.Drawing.Size(460, 224);
            this.dgvScheduler.TabIndex = 0;
            this.dgvScheduler.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvScheduler_CellDoubleClick);
            this.dgvScheduler.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvScheduler_CellFormatting);
            this.dgvScheduler.SelectionChanged += new System.EventHandler(this.dgvScheduler_SelectionChanged);
            //
            // Title
            //
            this.Title.FillWeight = 200F;
            this.Title.HeaderText = "Name";
            this.Title.Name = "Title";
            this.Title.ReadOnly = true;
            //
            // StartTid
            //
            this.StartTid.HeaderText = "From";
            this.StartTid.Name = "StartTid";
            this.StartTid.ReadOnly = true;
            //
            // EndTime
            //
            this.EndTime.HeaderText = "To";
            this.EndTime.Name = "EndTime";
            this.EndTime.ReadOnly = true;
            //
            // footer
            //
            this.footer.Controls.Add(this.btnAmend);
            this.footer.Controls.Add(this.btnClose);
            this.footer.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.footer.Location = new System.Drawing.Point(0, 394);
            this.footer.Name = "footer";
            this.footer.Size = new System.Drawing.Size(520, 72);
            this.footer.TabIndex = 6;
            //
            // btnAmend
            //
            this.btnAmend.DialogResult = System.Windows.Forms.DialogResult.Yes;
            this.btnAmend.Kind = PreventPowerSave.Client.ButtonKind.Accent;
            this.btnAmend.Location = new System.Drawing.Point(288, 20);
            this.btnAmend.Name = "btnAmend";
            this.btnAmend.Size = new System.Drawing.Size(100, 32);
            this.btnAmend.TabIndex = 0;
            this.btnAmend.Text = "Save";
            this.btnAmend.Click += new System.EventHandler(this.btnAmend_Click);
            //
            // btnClose
            //
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Location = new System.Drawing.Point(396, 20);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 32);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "Cancel";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            //
            // SchedulerDialog
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(520, 466);
            this.Controls.Add(this.footer);
            this.Controls.Add(this.cardGrid);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.lbDescription);
            this.Controls.Add(this.lbHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SchedulerDialog";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Schedule";
            this.cardGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvScheduler)).EndInit();
            this.footer.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lbHeader;
        private System.Windows.Forms.Label lbDescription;
        private AButton btnAdd;
        private AButton btnEdit;
        private AButton btnDelete;
        private Card cardGrid;
        private System.Windows.Forms.Label lbEmpty;
        private System.Windows.Forms.DataGridView dgvScheduler;
        private System.Windows.Forms.DataGridViewTextBoxColumn Title;
        private System.Windows.Forms.DataGridViewTextBoxColumn StartTid;
        private System.Windows.Forms.DataGridViewTextBoxColumn EndTime;
        private FooterPanel footer;
        private AButton btnAmend;
        private AButton btnClose;
    }
}

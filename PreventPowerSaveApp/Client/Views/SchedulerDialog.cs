using PreventPowerSave.CoreElements;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace PreventPowerSave.Client
{
    public partial class SchedulerDialog : BaseDialog
    {
        public SchedulerDialog(string text)
        {
            InitializeComponent();
            Text = text;

            btnAdd.Glyph = Themes.Glyphs.Add;
            btnEdit.Glyph = Themes.Glyphs.Edit;
            btnDelete.Glyph = Themes.Glyphs.Delete;

            dgvScheduler.ColumnHeadersDefaultCellStyle.Font = Themes.TextFont(9f, FontStyle.Bold);
            dgvScheduler.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
            dgvScheduler.DefaultCellStyle.Padding = new Padding(8, 0, 0, 0);

            InitCells();
            UpdateCommandState();
        }

        private void InitCells()
        {
            foreach (var item in Controller.Schedulers)
            {
                dgvScheduler.Rows.Add(item.Title, item.Start, item.End);
            }
            dgvScheduler.ClearSelection();
        }

        protected override void OnThemeApplied()
        {
            lbDescription.ForeColor = Themes.SecondaryForeColor;
            lbEmpty.ForeColor = Themes.SecondaryForeColor;
            lbEmpty.BackColor = Themes.CardColor;

            // Must be false so our header colours are rendered instead of the system style.
            dgvScheduler.EnableHeadersVisualStyles = false;

            dgvScheduler.BackgroundColor = Themes.GridBackColor;
            dgvScheduler.GridColor = Themes.GridLineColor;

            dgvScheduler.DefaultCellStyle.BackColor = Themes.GridRowBackColor;
            dgvScheduler.DefaultCellStyle.ForeColor = Themes.GridRowForeColor;
            dgvScheduler.DefaultCellStyle.SelectionBackColor = Themes.GridSelectionBackColor;
            dgvScheduler.DefaultCellStyle.SelectionForeColor = Themes.GridSelectionForeColor;

            dgvScheduler.AlternatingRowsDefaultCellStyle.BackColor = Themes.GridRowAltBackColor;
            dgvScheduler.AlternatingRowsDefaultCellStyle.ForeColor = Themes.GridRowForeColor;

            dgvScheduler.ColumnHeadersDefaultCellStyle.BackColor = Themes.GridHeaderBackColor;
            dgvScheduler.ColumnHeadersDefaultCellStyle.ForeColor = Themes.GridHeaderForeColor;
            dgvScheduler.ColumnHeadersDefaultCellStyle.SelectionBackColor = Themes.GridHeaderBackColor;
            dgvScheduler.ColumnHeadersDefaultCellStyle.SelectionForeColor = Themes.GridHeaderForeColor;
        }

        private void dgvScheduler_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // Hours are stored as integers; show them as clock times.
            if ((e.ColumnIndex == StartTid.Index || e.ColumnIndex == EndTime.Index) && e.Value is int hour)
            {
                e.Value = $"{hour:00}:00";
                e.FormattingApplied = true;
            }
        }

        private void UpdateCommandState()
        {
            bool hasSelection = dgvScheduler.SelectedRows.Count > 0;
            btnEdit.Enabled = hasSelection;
            btnDelete.Enabled = hasSelection;
            lbEmpty.Visible = dgvScheduler.Rows.Count == 0;
        }

        private void dgvScheduler_SelectionChanged(object sender, EventArgs e) => UpdateCommandState();

        private void dgvScheduler_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) btnEdit_Click(sender, e);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            if (sender is Button button)
            {
                DialogResult = button.DialogResult;
                Close();
            }
        }

        private void btnAmend_Click(object sender, EventArgs e)
        {
            if (sender is Button button)
            {
                DialogResult = button.DialogResult;
                Close();
            }
        }

        public List<SchedulerItem> GetSchedulerList()
        {
            List<SchedulerItem> list = new List<SchedulerItem>();
            foreach (DataGridViewRow row in dgvScheduler.Rows)
            {
                if (row.Cells[1].Value == null) continue;
                if (!int.TryParse(row.Cells[1].Value.ToString(), out int start)) start = 0;
                if (!int.TryParse(row.Cells[2].Value.ToString(), out int end)) end = 0;

                if (start < 0 || start > 23) start = 0;
                if (end > 24 || end == 0) end = 24;
                if (start == end && start == 0) end = 24;
                if (list.Any(x => x.Start == start && x.End == end)) continue;

                list.Add(new SchedulerItem()
                {
                    Title = row.Cells[0].Value.ToString(),
                    Start = start,
                    End = end
                });
            }

            return list;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var dialog = new AddOrEditSchedulerDialog("Add schedule") { StartPosition = FormStartPosition.CenterParent })
            {
                if (dialog.ShowDialog(this) == DialogResult.Yes)
                {
                    int index = dgvScheduler.Rows.Add(dialog.Title, dialog.Start, dialog.End);
                    dgvScheduler.ClearSelection();
                    dgvScheduler.Rows[index].Selected = true;
                }
            }
            UpdateCommandState();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvScheduler.SelectedRows.Count == 0) return;

            var row = dgvScheduler.SelectedRows[0];
            using (var dialog = new AddOrEditSchedulerDialog("Edit schedule") { StartPosition = FormStartPosition.CenterParent })
            {
                dialog.Title = row.Cells[0].Value?.ToString();
                dialog.SetStart(row.Cells[1].Value?.ToString());
                dialog.SetEnd(row.Cells[2].Value?.ToString());

                if (dialog.ShowDialog(this) == DialogResult.Yes)
                {
                    row.Cells[0].Value = dialog.Title;
                    row.Cells[1].Value = dialog.Start;
                    row.Cells[2].Value = dialog.End;
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvScheduler.SelectedRows.Count > 0)
            {
                dgvScheduler.Rows.Remove(dgvScheduler.SelectedRows[0]);
            }
            UpdateCommandState();
        }
    }
}

using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;
using LendingSystem.Theme;

namespace LendingSystem.Forms.LoanApplications
{
    partial class SubmissionHistoryForm
    {
        private IContainer components = null;
        private TableLayoutPanel layout;
        private KryptonLabel lblTitle;
        private KryptonLabel lblReference;
        private KryptonLabel lblCount;
        private KryptonButton btnClose;
        private KryptonDataGridView dgvHistory;
        private KryptonDataGridViewTextBoxColumn colDate;
        private KryptonDataGridViewTextBoxColumn colPrevious;
        private KryptonDataGridViewTextBoxColumn colNew;
        private KryptonDataGridViewTextBoxColumn colActor;
        private KryptonDataGridViewTextBoxColumn colRemarks;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.layout = new TableLayoutPanel();
            this.lblTitle = new KryptonLabel();
            this.lblReference = new KryptonLabel();
            this.lblCount = new KryptonLabel();
            this.btnClose = new KryptonButton();
            this.dgvHistory = new KryptonDataGridView();
            this.colDate = new KryptonDataGridViewTextBoxColumn();
            this.colPrevious = new KryptonDataGridViewTextBoxColumn();
            this.colNew = new KryptonDataGridViewTextBoxColumn();
            this.colActor = new KryptonDataGridViewTextBoxColumn();
            this.colRemarks = new KryptonDataGridViewTextBoxColumn();
            this.layout.SuspendLayout();
            ((ISupportInitialize)this.dgvHistory).BeginInit();
            this.SuspendLayout();

            this.layout.Name = "layout";
            this.layout.Dock = DockStyle.Fill;
            this.layout.Padding = new Padding(24, 16, 24, 16);
            this.layout.ColumnCount = 2;
            this.layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            this.layout.RowCount = 4;
            this.layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.layout.Controls.Add(this.lblTitle, 0, 0);
            this.layout.Controls.Add(this.lblReference, 0, 1);
            this.layout.Controls.Add(this.dgvHistory, 0, 2);
            this.layout.SetColumnSpan(this.dgvHistory, 2);
            this.layout.Controls.Add(this.lblCount, 0, 3);
            this.layout.Controls.Add(this.btnClose, 1, 3);

            this.lblTitle.Name = "lblTitle";
            this.lblTitle.LabelStyle = LabelStyle.TitlePanel;
            this.lblTitle.Values.Text = "Submission History";
            this.lblReference.Name = "lblReference";
            this.lblReference.LabelStyle = LabelStyle.Custom2;
            this.lblReference.Values.Text = "Latest changes first";

            this.dgvHistory.Name = "dgvHistory";
            this.dgvHistory.Dock = DockStyle.Fill;
            this.dgvHistory.Margin = new Padding(0, 14, 0, 12);
            this.dgvHistory.BorderStyle = BorderStyle.None;
            this.dgvHistory.AllowUserToAddRows = false;
            this.dgvHistory.AllowUserToDeleteRows = false;
            this.dgvHistory.AllowUserToResizeRows = false;
            this.dgvHistory.RowHeadersVisible = false;
            this.dgvHistory.ReadOnly = true;
            this.dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHistory.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvHistory.ColumnHeadersHeight = 38;
            this.dgvHistory.RowTemplate.MinimumHeight = 38;
            this.dgvHistory.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            this.dgvHistory.Columns.AddRange(new DataGridViewColumn[] {
                this.colDate, this.colPrevious, this.colNew, this.colActor, this.colRemarks });

            this.colDate.Name = "colDate";
            this.colDate.DataPropertyName = "Date and Time";
            this.colDate.HeaderText = "Date and time";
            this.colDate.MinimumWidth = 150;
            this.colDate.FillWeight = 21F;
            this.colDate.SortMode = DataGridViewColumnSortMode.Automatic;

            this.colPrevious.Name = "colPrevious";
            this.colPrevious.DataPropertyName = "Previous Status";
            this.colPrevious.HeaderText = "Previous status";
            this.colPrevious.MinimumWidth = 130;
            this.colPrevious.FillWeight = 16F;
            this.colPrevious.SortMode = DataGridViewColumnSortMode.Automatic;

            this.colNew.Name = "colNew";
            this.colNew.DataPropertyName = "New Status";
            this.colNew.HeaderText = "New status";
            this.colNew.MinimumWidth = 120;
            this.colNew.FillWeight = 15F;
            this.colNew.SortMode = DataGridViewColumnSortMode.Automatic;

            this.colActor.Name = "colActor";
            this.colActor.DataPropertyName = "Performed By";
            this.colActor.HeaderText = "Performed by";
            this.colActor.MinimumWidth = 120;
            this.colActor.FillWeight = 15F;
            this.colActor.SortMode = DataGridViewColumnSortMode.Automatic;

            this.colRemarks.Name = "colRemarks";
            this.colRemarks.DataPropertyName = "Remarks";
            this.colRemarks.HeaderText = "Remarks";
            this.colRemarks.MinimumWidth = 180;
            this.colRemarks.FillWeight = 33F;
            this.colRemarks.SortMode = DataGridViewColumnSortMode.Automatic;
            this.colDate.DefaultCellStyle.Format = "MMM d, yyyy h:mm tt";
            this.colPrevious.DefaultCellStyle.NullValue = "—";
            this.colRemarks.DefaultCellStyle.NullValue = "—";

            this.lblCount.Name = "lblCount";
            this.lblCount.LabelStyle = LabelStyle.Custom2;
            this.lblCount.Anchor = AnchorStyles.Left;
            this.lblCount.Values.Text = "No history recorded for this submission.";
            this.btnClose.Name = "btnClose";
            this.btnClose.ButtonStyle = ButtonStyle.Alternate;
            this.btnClose.Values.Text = "Close";
            this.btnClose.Size = new Size(112, 38);
            this.btnClose.DialogResult = DialogResult.Cancel;

            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = ThemeColors.Background;
            this.Font = new Font("Segoe UI", 9.75F);
            this.ClientSize = new Size(1000, 500);
            this.MinimumSize = new Size(800, 360);
            this.Controls.Add(this.layout);
            this.CancelButton = this.btnClose;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Name = "SubmissionHistoryForm";
            this.Text = "Submission History";
            ((ISupportInitialize)this.dgvHistory).EndInit();
            this.layout.ResumeLayout(false);
            this.layout.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}

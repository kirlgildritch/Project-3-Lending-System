using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;
using LendingSystem.Theme;

namespace LendingSystem.Forms
{
    partial class RepaymentScheduleForm
    {
        private IContainer components = null;
        private TableLayoutPanel tableMain;
        private TableLayoutPanel tableHeader;
        private TableLayoutPanel tableScheduleHeader;
        private TableLayoutPanel tableFooter;
        private KryptonPanel panelSchedule;
        private KryptonPanel panelGrid;
        private KryptonLabel lblTitle;
        private KryptonLabel lblLoanContext;
        private KryptonLabel lblDescription;
        private KryptonLabel lblScheduleTitle;
        private KryptonLabel lblInstallmentCount;
        private KryptonLabel lblEmptyState;
        private KryptonLabel lblReadOnlyNote;
        private KryptonButton btnClose;
        private KryptonDataGridView dgvSchedule;
        private KryptonDataGridViewTextBoxColumn colInstallmentNumber;
        private KryptonDataGridViewTextBoxColumn colDueDate;
        private KryptonDataGridViewTextBoxColumn colPrincipal;
        private KryptonDataGridViewTextBoxColumn colInterest;
        private KryptonDataGridViewTextBoxColumn colServiceCharge;
        private KryptonDataGridViewTextBoxColumn colTotalDue;
        private KryptonDataGridViewTextBoxColumn colAmountPaid;
        private KryptonDataGridViewTextBoxColumn colPaymentStatus;
        private KryptonDataGridViewTextBoxColumn colPaidDate;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tableMain = new TableLayoutPanel();
            this.tableHeader = new TableLayoutPanel();
            this.lblTitle = new KryptonLabel();
            this.lblLoanContext = new KryptonLabel();
            this.lblDescription = new KryptonLabel();
            this.panelSchedule = new KryptonPanel();
            this.tableScheduleHeader = new TableLayoutPanel();
            this.lblScheduleTitle = new KryptonLabel();
            this.lblInstallmentCount = new KryptonLabel();
            this.panelGrid = new KryptonPanel();
            this.dgvSchedule = new KryptonDataGridView();
            this.colInstallmentNumber = new KryptonDataGridViewTextBoxColumn();
            this.colDueDate = new KryptonDataGridViewTextBoxColumn();
            this.colPrincipal = new KryptonDataGridViewTextBoxColumn();
            this.colInterest = new KryptonDataGridViewTextBoxColumn();
            this.colServiceCharge = new KryptonDataGridViewTextBoxColumn();
            this.colTotalDue = new KryptonDataGridViewTextBoxColumn();
            this.colAmountPaid = new KryptonDataGridViewTextBoxColumn();
            this.colPaymentStatus = new KryptonDataGridViewTextBoxColumn();
            this.colPaidDate = new KryptonDataGridViewTextBoxColumn();
            this.lblEmptyState = new KryptonLabel();
            this.tableFooter = new TableLayoutPanel();
            this.lblReadOnlyNote = new KryptonLabel();
            this.btnClose = new KryptonButton();
            this.tableMain.SuspendLayout();
            this.tableHeader.SuspendLayout();
            ((ISupportInitialize)(this.panelSchedule)).BeginInit();
            this.panelSchedule.SuspendLayout();
            this.tableScheduleHeader.SuspendLayout();
            ((ISupportInitialize)(this.panelGrid)).BeginInit();
            this.panelGrid.SuspendLayout();
            ((ISupportInitialize)(this.dgvSchedule)).BeginInit();
            this.tableFooter.SuspendLayout();
            this.SuspendLayout();

            // Form
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = ThemeColors.Background;
            this.ClientSize = new Size(1120, 680);
            this.MinimumSize = new Size(860, 520);
            this.Name = "RepaymentScheduleForm";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Repayment Schedule";
            this.MaximizeBox = true;
            this.MinimizeBox = false;

            // Main layout
            this.tableMain.ColumnCount = 1;
            this.tableMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tableMain.BackColor = ThemeColors.Background;
            this.tableMain.Dock = DockStyle.Fill;
            this.tableMain.Padding = new Padding(20, 16, 20, 14);
            this.tableMain.RowCount = 3;
            this.tableMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 78F));
            this.tableMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tableMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            this.tableMain.Controls.Add(this.tableHeader, 0, 0);
            this.tableMain.Controls.Add(this.panelSchedule, 0, 1);
            this.tableMain.Controls.Add(this.tableFooter, 0, 2);

            // Header
            this.tableHeader.ColumnCount = 2;
            this.tableHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            this.tableHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            this.tableHeader.BackColor = ThemeColors.Background;
            this.tableHeader.Dock = DockStyle.Fill;
            this.tableHeader.RowCount = 2;
            this.tableHeader.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            this.tableHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tableHeader.Controls.Add(this.lblTitle, 0, 0);
            this.tableHeader.Controls.Add(this.lblLoanContext, 1, 0);
            this.tableHeader.Controls.Add(this.lblDescription, 0, 1);
            this.tableHeader.SetColumnSpan(this.lblDescription, 2);

            this.lblTitle.Dock = DockStyle.Fill;
            this.lblTitle.LabelStyle = LabelStyle.TitlePanel;
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Values.Text = "Repayment Schedule";

            this.lblLoanContext.Dock = DockStyle.Fill;
            this.lblLoanContext.LabelStyle = LabelStyle.Custom2;
            this.lblLoanContext.StateCommon.ShortText.TextH = PaletteRelativeAlign.Far;
            this.lblLoanContext.Name = "lblLoanContext";
            this.lblLoanContext.Values.Text = "Loan details";

            this.lblDescription.Dock = DockStyle.Fill;
            this.lblDescription.LabelStyle = LabelStyle.Custom2;
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Values.Text = "Installment details for the selected loan.";

            // Schedule card
            this.panelSchedule.Dock = DockStyle.Fill;
            this.panelSchedule.Margin = new Padding(0, 8, 0, 8);
            this.panelSchedule.Padding = new Padding(12);
            this.panelSchedule.PanelBackStyle = PaletteBackStyle.PanelAlternate;
            this.panelSchedule.Controls.Add(this.panelGrid);
            this.panelSchedule.Controls.Add(this.tableScheduleHeader);

            this.tableScheduleHeader.ColumnCount = 2;
            this.tableScheduleHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tableScheduleHeader.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            this.tableScheduleHeader.BackColor = ThemeColors.Surface;
            this.tableScheduleHeader.Dock = DockStyle.Top;
            this.tableScheduleHeader.Height = 40;
            this.tableScheduleHeader.RowCount = 1;
            this.tableScheduleHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tableScheduleHeader.Controls.Add(this.lblScheduleTitle, 0, 0);
            this.tableScheduleHeader.Controls.Add(this.lblInstallmentCount, 1, 0);

            this.lblScheduleTitle.Anchor = AnchorStyles.Left;
            this.lblScheduleTitle.LabelStyle = LabelStyle.Custom1;
            this.lblScheduleTitle.Name = "lblScheduleTitle";
            this.lblScheduleTitle.Values.Text = "Installments";

            this.lblInstallmentCount.Anchor = AnchorStyles.Right;
            this.lblInstallmentCount.LabelStyle = LabelStyle.Custom2;
            this.lblInstallmentCount.Name = "lblInstallmentCount";
            this.lblInstallmentCount.Values.Text = "0 installments";

            this.panelGrid.Dock = DockStyle.Fill;
            this.panelGrid.Margin = new Padding(0, 4, 0, 0);
            this.panelGrid.PanelBackStyle = PaletteBackStyle.PanelAlternate;
            this.panelGrid.Controls.Add(this.dgvSchedule);
            this.panelGrid.Controls.Add(this.lblEmptyState);

            // Read-only schedule table. AppTheme supplies the shared grid palette.
            this.dgvSchedule.AllowUserToAddRows = false;
            this.dgvSchedule.AllowUserToDeleteRows = false;
            this.dgvSchedule.AllowUserToResizeColumns = false;
            this.dgvSchedule.AllowUserToResizeRows = false;
            this.dgvSchedule.AutoGenerateColumns = false;
            this.dgvSchedule.AutoGenerateKryptonColumns = false;
            this.dgvSchedule.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSchedule.BorderStyle = BorderStyle.None;
            this.dgvSchedule.ColumnHeadersHeight = 38;
            this.dgvSchedule.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvSchedule.Columns.AddRange(new DataGridViewColumn[] {
                this.colInstallmentNumber,
                this.colDueDate,
                this.colPrincipal,
                this.colInterest,
                this.colServiceCharge,
                this.colTotalDue,
                this.colAmountPaid,
                this.colPaymentStatus,
                this.colPaidDate });
            this.dgvSchedule.Dock = DockStyle.Fill;
            this.dgvSchedule.MultiSelect = false;
            this.dgvSchedule.Name = "dgvSchedule";
            this.dgvSchedule.ReadOnly = true;
            this.dgvSchedule.RowHeadersVisible = false;
            this.dgvSchedule.RowTemplate.Height = 36;
            this.dgvSchedule.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            this.colInstallmentNumber.Name = "colInstallmentNumber";
            this.colInstallmentNumber.HeaderText = "Installment";
            this.colInstallmentNumber.FillWeight = 10F;
            this.colInstallmentNumber.MinimumWidth = 82;
            this.colInstallmentNumber.ReadOnly = true;
            this.colInstallmentNumber.SortMode = DataGridViewColumnSortMode.NotSortable;

            this.colDueDate.Name = "colDueDate";
            this.colDueDate.HeaderText = "Due date";
            this.colDueDate.FillWeight = 14F;
            this.colDueDate.MinimumWidth = 105;
            this.colDueDate.DefaultCellStyle.Format = "MMM dd, yyyy";
            this.colDueDate.ReadOnly = true;
            this.colDueDate.SortMode = DataGridViewColumnSortMode.NotSortable;

            this.colPrincipal.Name = "colPrincipal";
            this.colPrincipal.HeaderText = "Principal";
            this.colPrincipal.FillWeight = 13F;
            this.colPrincipal.MinimumWidth = 100;
            this.colPrincipal.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            this.colPrincipal.ReadOnly = true;
            this.colPrincipal.SortMode = DataGridViewColumnSortMode.NotSortable;

            this.colInterest.Name = "colInterest";
            this.colInterest.HeaderText = "Interest";
            this.colInterest.FillWeight = 12F;
            this.colInterest.MinimumWidth = 95;
            this.colInterest.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            this.colInterest.ReadOnly = true;
            this.colInterest.SortMode = DataGridViewColumnSortMode.NotSortable;

            this.colServiceCharge.Name = "colServiceCharge";
            this.colServiceCharge.HeaderText = "Service charge";
            this.colServiceCharge.FillWeight = 14F;
            this.colServiceCharge.MinimumWidth = 110;
            this.colServiceCharge.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            this.colServiceCharge.ReadOnly = true;
            this.colServiceCharge.SortMode = DataGridViewColumnSortMode.NotSortable;

            this.colTotalDue.Name = "colTotalDue";
            this.colTotalDue.HeaderText = "Total due";
            this.colTotalDue.FillWeight = 13F;
            this.colTotalDue.MinimumWidth = 100;
            this.colTotalDue.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            this.colTotalDue.ReadOnly = true;
            this.colTotalDue.SortMode = DataGridViewColumnSortMode.NotSortable;

            this.colAmountPaid.Name = "colAmountPaid";
            this.colAmountPaid.HeaderText = "Paid";
            this.colAmountPaid.FillWeight = 12F;
            this.colAmountPaid.MinimumWidth = 95;
            this.colAmountPaid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            this.colAmountPaid.ReadOnly = true;
            this.colAmountPaid.SortMode = DataGridViewColumnSortMode.NotSortable;

            this.colPaymentStatus.Name = "colPaymentStatus";
            this.colPaymentStatus.HeaderText = "Status";
            this.colPaymentStatus.FillWeight = 11F;
            this.colPaymentStatus.MinimumWidth = 88;
            this.colPaymentStatus.ReadOnly = true;
            this.colPaymentStatus.SortMode = DataGridViewColumnSortMode.NotSortable;

            this.colPaidDate.Name = "colPaidDate";
            this.colPaidDate.HeaderText = "Paid date";
            this.colPaidDate.FillWeight = 14F;
            this.colPaidDate.MinimumWidth = 105;
            this.colPaidDate.DefaultCellStyle.Format = "MMM dd, yyyy";
            this.colPaidDate.ReadOnly = true;
            this.colPaidDate.SortMode = DataGridViewColumnSortMode.NotSortable;

            this.lblEmptyState.Dock = DockStyle.Fill;
            this.lblEmptyState.LabelStyle = LabelStyle.Custom2;
            this.lblEmptyState.Name = "lblEmptyState";
            this.lblEmptyState.Values.Text = "No installment schedule is available for this loan.";
            this.lblEmptyState.Visible = false;

            // Footer
            this.tableFooter.ColumnCount = 2;
            this.tableFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tableFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            this.tableFooter.BackColor = ThemeColors.Background;
            this.tableFooter.Dock = DockStyle.Fill;
            this.tableFooter.RowCount = 1;
            this.tableFooter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tableFooter.Controls.Add(this.lblReadOnlyNote, 0, 0);
            this.tableFooter.Controls.Add(this.btnClose, 1, 0);

            this.lblReadOnlyNote.Anchor = AnchorStyles.Left;
            this.lblReadOnlyNote.LabelStyle = LabelStyle.Custom2;
            this.lblReadOnlyNote.Name = "lblReadOnlyNote";
            this.lblReadOnlyNote.Values.Text = "Schedule records are read-only.";

            this.btnClose.Anchor = AnchorStyles.Right;
            this.btnClose.ButtonStyle = ButtonStyle.Standalone;
            this.btnClose.DialogResult = DialogResult.Cancel;
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new Size(110, 36);
            this.btnClose.TabIndex = 0;
            this.btnClose.Values.Text = "Close";

            this.CancelButton = this.btnClose;
            this.Controls.Add(this.tableMain);
            this.tableMain.ResumeLayout(false);
            this.tableHeader.ResumeLayout(false);
            ((ISupportInitialize)(this.panelSchedule)).EndInit();
            this.panelSchedule.ResumeLayout(false);
            this.tableScheduleHeader.ResumeLayout(false);
            ((ISupportInitialize)(this.panelGrid)).EndInit();
            this.panelGrid.ResumeLayout(false);
            ((ISupportInitialize)(this.dgvSchedule)).EndInit();
            this.tableFooter.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}

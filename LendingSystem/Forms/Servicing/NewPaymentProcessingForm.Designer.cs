using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;
using LendingSystem.Controls;
using LendingSystem.Theme;

namespace LendingSystem.Forms
{
    partial class NewPaymentProcessingForm
    {
        private IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelBackground = new KryptonPanel();
            this.tableMain = new KryptonTableLayoutPanel();
            this.tableHeader = new KryptonTableLayoutPanel();
            this.lblDescription = new KryptonLabel();
            this.tableSummary = new KryptonTableLayoutPanel();
            this.cardCollectibleLoans = new KryptonPanel();
            this.cardPaymentsToday = new KryptonPanel();
            this.cardCollectedToday = new KryptonPanel();
            this.lblCollectibleLoansTitle = new KryptonLabel();
            this.lblCollectibleLoansValue = new KryptonLabel();
            this.lblPaymentsTodayTitle = new KryptonLabel();
            this.lblPaymentsTodayValue = new KryptonLabel();
            this.lblCollectedTodayTitle = new KryptonLabel();
            this.lblCollectedTodayValue = new KryptonLabel();
            this.panelRecords = new KryptonPanel();
            this.tableRecords = new KryptonTableLayoutPanel();
            this.tableFilters = new KryptonTableLayoutPanel();
            this.lblSearch = new KryptonLabel();
            this.txtSearch = new AppTextBox();
            this.cmbStatus = new AppComboBox();
            this.btnRefresh = new KryptonButton();
            this.dgvCollectibleLoans = new KryptonDataGridView();
            this.colLoanId = new KryptonDataGridViewTextBoxColumn();
            this.colBorrower = new KryptonDataGridViewTextBoxColumn();
            this.colLoanAmount = new KryptonDataGridViewTextBoxColumn();
            this.colOutstanding = new KryptonDataGridViewTextBoxColumn();
            this.colOutstandingPenalties = new KryptonDataGridViewTextBoxColumn();
            this.colLoanStatus = new KryptonDataGridViewTextBoxColumn();
            this.lblRecordCount = new KryptonLabel();
            this.tableActions = new KryptonTableLayoutPanel();
            this.lblSelectedLoan = new KryptonLabel();
            this.btnClearSelection = new KryptonButton();
            this.btnViewPaymentHistory = new KryptonButton();
            this.btnRecordPayment = new KryptonButton();

            ((ISupportInitialize)(this.panelBackground)).BeginInit();
            ((ISupportInitialize)(this.cardCollectibleLoans)).BeginInit();
            ((ISupportInitialize)(this.cardPaymentsToday)).BeginInit();
            ((ISupportInitialize)(this.cardCollectedToday)).BeginInit();
            ((ISupportInitialize)(this.panelRecords)).BeginInit();
            ((ISupportInitialize)(this.cmbStatus)).BeginInit();
            ((ISupportInitialize)(this.dgvCollectibleLoans)).BeginInit();
            this.panelBackground.SuspendLayout();
            this.tableMain.SuspendLayout();
            this.tableHeader.SuspendLayout();
            this.tableSummary.SuspendLayout();
            this.cardCollectibleLoans.SuspendLayout();
            this.cardPaymentsToday.SuspendLayout();
            this.cardCollectedToday.SuspendLayout();
            this.panelRecords.SuspendLayout();
            this.tableRecords.SuspendLayout();
            this.tableFilters.SuspendLayout();
            this.tableActions.SuspendLayout();
            this.SuspendLayout();

            // panelBackground
            this.panelBackground.Dock = DockStyle.Fill;
            this.panelBackground.Name = "panelBackground";
            this.panelBackground.Padding = new Padding(24);
            this.panelBackground.PanelBackStyle = PaletteBackStyle.PanelClient;
            this.panelBackground.Controls.Add(this.tableMain);

            // tableMain
            this.tableMain.ColumnCount = 1;
            this.tableMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tableMain.RowCount = 3;
            this.tableMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            this.tableMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));
            this.tableMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tableMain.Dock = DockStyle.Fill;
            this.tableMain.Margin = new Padding(0);
            this.tableMain.Name = "tableMain";
            this.tableMain.Controls.Add(this.tableHeader, 0, 0);
            this.tableMain.Controls.Add(this.tableSummary, 0, 1);
            this.tableMain.Controls.Add(this.panelRecords, 0, 2);

            // tableHeader
            this.tableHeader.ColumnCount = 1;
            this.tableHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tableHeader.RowCount = 1;
            this.tableHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tableHeader.Dock = DockStyle.Fill;
            this.tableHeader.Margin = new Padding(0);
            this.tableHeader.Name = "tableHeader";
            this.tableHeader.Controls.Add(this.lblDescription, 0, 0);

            this.lblDescription.Anchor = AnchorStyles.Left;
            this.lblDescription.LabelStyle = LabelStyle.Custom2;
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Values.Text =
                "Process loan repayments and monitor payment transactions.";

            // Summary cards use the same 88 px height and spacing as Loan Applications.
            this.tableSummary.ColumnCount = 3;
            this.tableSummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            this.tableSummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            this.tableSummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            this.tableSummary.RowCount = 1;
            this.tableSummary.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tableSummary.Dock = DockStyle.Fill;
            this.tableSummary.Margin = new Padding(0, 0, 0, 10);
            this.tableSummary.Name = "tableSummary";
            this.tableSummary.Controls.Add(this.cardCollectibleLoans, 0, 0);
            this.tableSummary.Controls.Add(this.cardPaymentsToday, 1, 0);
            this.tableSummary.Controls.Add(this.cardCollectedToday, 2, 0);

            this.cardCollectibleLoans.Dock = DockStyle.Fill;
            this.cardCollectibleLoans.Margin = new Padding(0, 0, 8, 0);
            this.cardCollectibleLoans.Name = "cardCollectibleLoans";
            this.cardCollectibleLoans.PanelBackStyle = PaletteBackStyle.PanelAlternate;
            this.cardCollectibleLoans.Controls.Add(this.lblCollectibleLoansTitle);
            this.cardCollectibleLoans.Controls.Add(this.lblCollectibleLoansValue);

            this.cardPaymentsToday.Dock = DockStyle.Fill;
            this.cardPaymentsToday.Margin = new Padding(4, 0, 4, 0);
            this.cardPaymentsToday.Name = "cardPaymentsToday";
            this.cardPaymentsToday.PanelBackStyle = PaletteBackStyle.PanelAlternate;
            this.cardPaymentsToday.Controls.Add(this.lblPaymentsTodayTitle);
            this.cardPaymentsToday.Controls.Add(this.lblPaymentsTodayValue);

            this.cardCollectedToday.Dock = DockStyle.Fill;
            this.cardCollectedToday.Margin = new Padding(8, 0, 0, 0);
            this.cardCollectedToday.Name = "cardCollectedToday";
            this.cardCollectedToday.PanelBackStyle = PaletteBackStyle.PanelAlternate;
            this.cardCollectedToday.Controls.Add(this.lblCollectedTodayTitle);
            this.cardCollectedToday.Controls.Add(this.lblCollectedTodayValue);

            this.lblCollectibleLoansTitle.LabelStyle = LabelStyle.Custom2;
            this.lblCollectibleLoansTitle.Location = new Point(10, 6);
            this.lblCollectibleLoansTitle.Name = "lblCollectibleLoansTitle";
            this.lblCollectibleLoansTitle.Values.Text = "Collectible loans";
            this.lblCollectibleLoansValue.LabelStyle = LabelStyle.BoldPanel;
            this.lblCollectibleLoansValue.Location = new Point(10, 34);
            this.lblCollectibleLoansValue.Name = "lblCollectibleLoansValue";
            this.lblCollectibleLoansValue.Values.Text = "—";

            this.lblPaymentsTodayTitle.LabelStyle = LabelStyle.Custom2;
            this.lblPaymentsTodayTitle.Location = new Point(10, 6);
            this.lblPaymentsTodayTitle.Name = "lblPaymentsTodayTitle";
            this.lblPaymentsTodayTitle.Values.Text = "Payments today";
            this.lblPaymentsTodayValue.LabelStyle = LabelStyle.BoldPanel;
            this.lblPaymentsTodayValue.StateCommon.ShortText.Color1 = ThemeColors.Success;
            this.lblPaymentsTodayValue.Location = new Point(10, 34);
            this.lblPaymentsTodayValue.Name = "lblPaymentsTodayValue";
            this.lblPaymentsTodayValue.Values.Text = "—";

            this.lblCollectedTodayTitle.LabelStyle = LabelStyle.Custom2;
            this.lblCollectedTodayTitle.Location = new Point(10, 6);
            this.lblCollectedTodayTitle.Name = "lblCollectedTodayTitle";
            this.lblCollectedTodayTitle.Values.Text = "Collected today";
            this.lblCollectedTodayValue.LabelStyle = LabelStyle.BoldPanel;
            this.lblCollectedTodayValue.StateCommon.ShortText.Color1 = ThemeColors.Primary;
            this.lblCollectedTodayValue.Location = new Point(10, 34);
            this.lblCollectedTodayValue.Name = "lblCollectedTodayValue";
            this.lblCollectedTodayValue.Values.Text = "—";

            // Records panel
            this.panelRecords.Dock = DockStyle.Fill;
            this.panelRecords.Margin = new Padding(0);
            this.panelRecords.Name = "panelRecords";
            this.panelRecords.Padding = new Padding(12);
            this.panelRecords.PanelBackStyle = PaletteBackStyle.PanelAlternate;
            this.panelRecords.Controls.Add(this.tableRecords);

            this.tableRecords.ColumnCount = 1;
            this.tableRecords.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tableRecords.RowCount = 4;
            this.tableRecords.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            this.tableRecords.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tableRecords.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            this.tableRecords.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            this.tableRecords.Dock = DockStyle.Fill;
            this.tableRecords.Margin = new Padding(0);
            this.tableRecords.Name = "tableRecords";
            this.tableRecords.Controls.Add(this.tableFilters, 0, 0);
            this.tableRecords.Controls.Add(this.dgvCollectibleLoans, 0, 1);
            this.tableRecords.Controls.Add(this.lblRecordCount, 0, 2);
            this.tableRecords.Controls.Add(this.tableActions, 0, 3);

            // Search / status / refresh row follows Loan Applications sizing.
            this.tableFilters.ColumnCount = 4;
            this.tableFilters.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 65F));
            this.tableFilters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tableFilters.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
            this.tableFilters.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            this.tableFilters.RowCount = 1;
            this.tableFilters.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tableFilters.Dock = DockStyle.Fill;
            this.tableFilters.Margin = new Padding(0);
            this.tableFilters.Name = "tableFilters";
            this.tableFilters.Size = new Size(1076, 58);
            this.tableFilters.Controls.Add(this.lblSearch, 0, 0);
            this.tableFilters.Controls.Add(this.txtSearch, 1, 0);
            this.tableFilters.Controls.Add(this.cmbStatus, 2, 0);
            this.tableFilters.Controls.Add(this.btnRefresh, 3, 0);

            this.lblSearch.Anchor = AnchorStyles.Left;
            this.lblSearch.LabelStyle = LabelStyle.NormalPanel;
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Values.Text = "Search";

            this.txtSearch.CueHint.CueHintText = "Search loan ID or borrower...";
            this.txtSearch.CueHint.Padding = new Padding(0);
            this.txtSearch.CueHint.TextH = PaletteRelativeAlign.Near;
            this.txtSearch.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.txtSearch.InputControlStyle = InputControlStyle.Custom1;
            this.txtSearch.Margin = new Padding(3, 3, 12, 3);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.TabIndex = 0;

            this.cmbStatus.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbStatus.InputControlStyle = InputControlStyle.Custom1;
            this.cmbStatus.Items.AddRange(new object[]
            {
                "All Statuses", "Active", "Overdue", "Fully Paid"
            });
            this.cmbStatus.Margin = new Padding(0, 8, 12, 8);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.SelectedIndex = 0;
            this.cmbStatus.TabIndex = 1;

            this.btnRefresh.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.btnRefresh.ButtonStyle = ButtonStyle.Alternate;
            this.btnRefresh.Height = 38;
            this.btnRefresh.Margin = new Padding(0, 2, 0, 2);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Values.Text = "Refresh";

            // Collectible loans table
            this.dgvCollectibleLoans.AllowUserToAddRows = false;
            this.dgvCollectibleLoans.AllowUserToDeleteRows = false;
            this.dgvCollectibleLoans.AllowUserToResizeColumns = false;
            this.dgvCollectibleLoans.AllowUserToResizeRows = false;
            this.dgvCollectibleLoans.AutoGenerateColumns = false;
            this.dgvCollectibleLoans.AutoGenerateKryptonColumns = false;
            this.dgvCollectibleLoans.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCollectibleLoans.BorderStyle = BorderStyle.None;
            this.dgvCollectibleLoans.ColumnHeadersHeight = 38;
            this.dgvCollectibleLoans.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvCollectibleLoans.Columns.AddRange(new DataGridViewColumn[]
            {
                this.colLoanId,
                this.colBorrower,
                this.colLoanAmount,
                this.colOutstanding,
                this.colOutstandingPenalties,
                this.colLoanStatus
            });
            this.dgvCollectibleLoans.Dock = DockStyle.Fill;
            this.dgvCollectibleLoans.MultiSelect = false;
            this.dgvCollectibleLoans.Name = "dgvCollectibleLoans";
            this.dgvCollectibleLoans.ReadOnly = true;
            this.dgvCollectibleLoans.RowHeadersVisible = false;
            this.dgvCollectibleLoans.RowTemplate.Height = 38;
            this.dgvCollectibleLoans.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvCollectibleLoans.TabIndex = 3;

            this.colLoanId.DataPropertyName = "LoanId";
            this.colLoanId.HeaderText = "Loan ID";
            this.colLoanId.Name = "colLoanId";
            this.colLoanId.MinimumWidth = 72;
            this.colLoanId.FillWeight = 10F;
            this.colLoanId.ReadOnly = true;
            this.colLoanId.SortMode = DataGridViewColumnSortMode.NotSortable;

            this.colBorrower.DataPropertyName = "BorrowerName";
            this.colBorrower.HeaderText = "Borrower";
            this.colBorrower.Name = "colBorrower";
            this.colBorrower.MinimumWidth = 150;
            this.colBorrower.FillWeight = 27F;
            this.colBorrower.ReadOnly = true;
            this.colBorrower.SortMode = DataGridViewColumnSortMode.NotSortable;

            this.colLoanAmount.DataPropertyName = "LoanAmount";
            this.colLoanAmount.DefaultCellStyle.Format = "\"₱\"#,##0.00";
            this.colLoanAmount.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            this.colLoanAmount.HeaderText = "Loan amount";
            this.colLoanAmount.Name = "colLoanAmount";
            this.colLoanAmount.MinimumWidth = 125;
            this.colLoanAmount.FillWeight = 17F;
            this.colLoanAmount.ReadOnly = true;
            this.colLoanAmount.SortMode = DataGridViewColumnSortMode.NotSortable;

            this.colOutstanding.DataPropertyName = "OutstandingBalance";
            this.colOutstanding.DefaultCellStyle.Format = "\"₱\"#,##0.00";
            this.colOutstanding.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            this.colOutstanding.HeaderText = "Scheduled balance";
            this.colOutstanding.Name = "colOutstanding";
            this.colOutstanding.MinimumWidth = 125;
            this.colOutstanding.FillWeight = 17F;
            this.colOutstanding.ReadOnly = true;
            this.colOutstanding.SortMode = DataGridViewColumnSortMode.NotSortable;

            this.colOutstandingPenalties.DataPropertyName = "OutstandingPenalties";
            this.colOutstandingPenalties.HeaderText = "Penalty balance";
            this.colOutstandingPenalties.Name = "colOutstandingPenalties";
            this.colOutstandingPenalties.MinimumWidth = 125;
            this.colOutstandingPenalties.FillWeight = 17F;
            this.colOutstandingPenalties.ReadOnly = true;
            this.colOutstandingPenalties.SortMode = DataGridViewColumnSortMode.NotSortable;

            this.colLoanStatus.DataPropertyName = "LoanStatus";
            this.colLoanStatus.HeaderText = "Status";
            this.colLoanStatus.Name = "colLoanStatus";
            this.colLoanStatus.MinimumWidth = 95;
            this.colLoanStatus.FillWeight = 12F;
            this.colLoanStatus.ReadOnly = true;
            this.colLoanStatus.SortMode = DataGridViewColumnSortMode.NotSortable;

            this.lblRecordCount.Dock = DockStyle.Fill;
            this.lblRecordCount.LabelStyle = LabelStyle.Custom2;
            this.lblRecordCount.Name = "lblRecordCount";
            this.lblRecordCount.Values.Text = "0 loans shown.";

            // Footer actions
            this.tableActions.ColumnCount = 4;
            this.tableActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tableActions.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140F));
            this.tableActions.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 175F));
            this.tableActions.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 165F));
            this.tableActions.RowCount = 1;
            this.tableActions.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tableActions.Dock = DockStyle.Fill;
            this.tableActions.Margin = new Padding(0);
            this.tableActions.Name = "tableActions";
            this.tableActions.Controls.Add(this.lblSelectedLoan, 0, 0);
            this.tableActions.Controls.Add(this.btnClearSelection, 1, 0);
            this.tableActions.Controls.Add(this.btnViewPaymentHistory, 2, 0);
            this.tableActions.Controls.Add(this.btnRecordPayment, 3, 0);

            this.lblSelectedLoan.Anchor = AnchorStyles.Left;
            this.lblSelectedLoan.LabelStyle = LabelStyle.Custom2;
            this.lblSelectedLoan.Name = "lblSelectedLoan";
            this.lblSelectedLoan.Values.Text = "Select a loan to record a payment.";

            this.btnClearSelection.ButtonStyle = ButtonStyle.Alternate;
            this.btnClearSelection.Dock = DockStyle.Fill;
            this.btnClearSelection.Enabled = false;
            this.btnClearSelection.Margin = new Padding(4, 2, 6, 2);
            this.btnClearSelection.Name = "btnClearSelection";
            this.btnClearSelection.TabIndex = 4;
            this.btnClearSelection.Values.Text = "Clear Selection";

            this.btnViewPaymentHistory.ButtonStyle = ButtonStyle.Alternate;
            this.btnViewPaymentHistory.Dock = DockStyle.Fill;
            this.btnViewPaymentHistory.Margin = new Padding(0, 2, 6, 2);
            this.btnViewPaymentHistory.Name = "btnViewPaymentHistory";
            this.btnViewPaymentHistory.TabIndex = 5;
            this.btnViewPaymentHistory.Values.Text = "Payment History";

            this.btnRecordPayment.ButtonStyle = ButtonStyle.Standalone;
            this.btnRecordPayment.Dock = DockStyle.Fill;
            this.btnRecordPayment.Enabled = false;
            this.btnRecordPayment.Margin = new Padding(0, 2, 0, 2);
            this.btnRecordPayment.Name = "btnRecordPayment";
            this.btnRecordPayment.TabIndex = 6;
            this.btnRecordPayment.Values.Text = "Record Payment";

            // NewPaymentProcessingForm
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = ThemeColors.Background;
            this.ClientSize = new Size(1148, 749);
            this.Font = new Font("Segoe UI", 9.75F);
            this.Controls.Add(this.panelBackground);
            this.FormBorderStyle = FormBorderStyle.None;
            this.Name = "NewPaymentProcessingForm";
            this.Text = "Payment Processing";

            ((ISupportInitialize)(this.panelBackground)).EndInit();
            ((ISupportInitialize)(this.cardCollectibleLoans)).EndInit();
            ((ISupportInitialize)(this.cardPaymentsToday)).EndInit();
            ((ISupportInitialize)(this.cardCollectedToday)).EndInit();
            ((ISupportInitialize)(this.panelRecords)).EndInit();
            ((ISupportInitialize)(this.cmbStatus)).EndInit();
            ((ISupportInitialize)(this.dgvCollectibleLoans)).EndInit();
            this.panelBackground.ResumeLayout(false);
            this.tableMain.ResumeLayout(false);
            this.tableHeader.ResumeLayout(false);
            this.tableSummary.ResumeLayout(false);
            this.cardCollectibleLoans.ResumeLayout(false);
            this.cardCollectibleLoans.PerformLayout();
            this.cardPaymentsToday.ResumeLayout(false);
            this.cardPaymentsToday.PerformLayout();
            this.cardCollectedToday.ResumeLayout(false);
            this.cardCollectedToday.PerformLayout();
            this.panelRecords.ResumeLayout(false);
            this.tableRecords.ResumeLayout(false);
            this.tableFilters.ResumeLayout(false);
            this.tableFilters.PerformLayout();
            this.tableActions.ResumeLayout(false);
            this.tableActions.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private KryptonPanel panelBackground;
        private KryptonTableLayoutPanel tableMain;
        private KryptonTableLayoutPanel tableHeader;
        private KryptonLabel lblDescription;
        private KryptonTableLayoutPanel tableSummary;
        private KryptonPanel cardCollectibleLoans;
        private KryptonPanel cardPaymentsToday;
        private KryptonPanel cardCollectedToday;
        private KryptonLabel lblCollectibleLoansTitle;
        private KryptonLabel lblCollectibleLoansValue;
        private KryptonLabel lblPaymentsTodayTitle;
        private KryptonLabel lblPaymentsTodayValue;
        private KryptonLabel lblCollectedTodayTitle;
        private KryptonLabel lblCollectedTodayValue;
        private KryptonPanel panelRecords;
        private KryptonTableLayoutPanel tableRecords;
        private KryptonTableLayoutPanel tableFilters;
        private KryptonLabel lblSearch;
        private AppTextBox txtSearch;
        private AppComboBox cmbStatus;
        private KryptonButton btnRefresh;
        private KryptonDataGridView dgvCollectibleLoans;
        private KryptonDataGridViewTextBoxColumn colLoanId;
        private KryptonDataGridViewTextBoxColumn colBorrower;
        private KryptonDataGridViewTextBoxColumn colLoanAmount;
        private KryptonDataGridViewTextBoxColumn colOutstanding;
        private KryptonDataGridViewTextBoxColumn colOutstandingPenalties;
        private KryptonDataGridViewTextBoxColumn colLoanStatus;
        private KryptonLabel lblRecordCount;
        private KryptonTableLayoutPanel tableActions;
        private KryptonLabel lblSelectedLoan;
        private KryptonButton btnClearSelection;
        private KryptonButton btnViewPaymentHistory;
        private KryptonButton btnRecordPayment;
    }
}

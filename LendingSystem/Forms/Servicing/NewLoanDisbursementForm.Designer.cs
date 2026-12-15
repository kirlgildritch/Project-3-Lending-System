
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;
using LendingSystem.Controls;
using LendingSystem.Theme;

namespace LendingSystem.Forms
{
    partial class NewLoanDisbursementForm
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

            // Header
            this.tableHeader = new KryptonTableLayoutPanel();
            this.lblDescription = new KryptonLabel();

            // Summary cards
            this.tableSummary = new KryptonTableLayoutPanel();

            this.cardPendingLoans = new KryptonPanel();
            this.cardReleasedToday = new KryptonPanel();
            this.cardReleasedAmount = new KryptonPanel();

            this.lblPendingLoansTitle = new KryptonLabel();
            this.lblReleasedTodayTitle = new KryptonLabel();
            this.lblReleasedAmountTitle = new KryptonLabel();

            this.lblPendingLoansCount = new KryptonLabel();
            this.lblReleasedTodayCount = new KryptonLabel();
            this.lblReleasedAmountToday = new KryptonLabel();

            // Navigation tabs
            this.tableTabs = new KryptonTableLayoutPanel();
            this.btnPendingLoansTab = new KryptonCheckButton();
            this.btnDisbursementHistoryTab = new KryptonCheckButton();

            // Records
            this.panelRecords = new KryptonPanel();
            this.tableRecords = new KryptonTableLayoutPanel();

            // Search and filters
            this.tableFilters = new KryptonTableLayoutPanel();
            this.lblSearch = new KryptonLabel();
            this.txtSearch = new AppTextBox();
            this.btnRefresh = new KryptonButton();

            // Pending loans grid
            this.dgvPendingLoans = new KryptonDataGridView();

            this.colLoanId =
                new KryptonDataGridViewTextBoxColumn();

            this.colCustomerName =
                new KryptonDataGridViewTextBoxColumn();

            this.colLoanAmount =
                new KryptonDataGridViewTextBoxColumn();

            this.colTotalPayable =
                new KryptonDataGridViewTextBoxColumn();

            this.colLoanStatus =
                new KryptonDataGridViewTextBoxColumn();

            this.lblRecordCount = new KryptonLabel();

            // Footer actions
            this.tableActions = new KryptonTableLayoutPanel();
            this.lblSelectedLoan = new KryptonLabel();

            this.btnClearSelection = new KryptonButton();
            this.btnDisburseLoan = new KryptonButton();

            ((ISupportInitialize)this.dgvPendingLoans).BeginInit();

            this.panelBackground.SuspendLayout();
            this.tableMain.SuspendLayout();
            this.tableHeader.SuspendLayout();
            this.tableSummary.SuspendLayout();

            this.cardPendingLoans.SuspendLayout();
            this.cardReleasedToday.SuspendLayout();
            this.cardReleasedAmount.SuspendLayout();

            this.tableTabs.SuspendLayout();
            this.panelRecords.SuspendLayout();
            this.tableRecords.SuspendLayout();
            this.tableFilters.SuspendLayout();
            this.tableActions.SuspendLayout();

            this.SuspendLayout();

            //
            // panelBackground
            //
            this.panelBackground.Dock = DockStyle.Fill;

            this.panelBackground.PanelBackStyle =
                PaletteBackStyle.PanelClient;

            this.panelBackground.Padding = new Padding(24);
            this.panelBackground.Name = "panelBackground";

            this.panelBackground.Controls.Add(this.tableMain);

            //
            // tableMain
            //
            this.tableMain.ColumnCount = 1;

            this.tableMain.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.tableMain.RowCount = 4;

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 32F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 112F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 58F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableMain.Dock = DockStyle.Fill;
            this.tableMain.Margin = new Padding(0);
            this.tableMain.Name = "tableMain";

            this.tableMain.Controls.Add(
                this.tableHeader, 0, 0);

            this.tableMain.Controls.Add(
                this.tableSummary, 0, 1);

            this.tableMain.Controls.Add(
                this.tableTabs, 0, 2);

            this.tableMain.Controls.Add(
                this.panelRecords, 0, 3);

            //
            // tableHeader
            //
            this.tableHeader.ColumnCount = 1;

            this.tableHeader.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.tableHeader.RowCount = 1;


            this.tableHeader.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableHeader.Dock = DockStyle.Fill;
            this.tableHeader.Margin = new Padding(0);
            this.tableHeader.Name = "tableHeader";


            this.tableHeader.Controls.Add(
                this.lblDescription, 0, 0);

            //
            //
            // lblDescription
            //
            this.lblDescription.Anchor = AnchorStyles.Left;

            this.lblDescription.LabelStyle =
                LabelStyle.Custom2;

            this.lblDescription.Name = "lblDescription";

            this.lblDescription.Values.Text =
                "Manage loan releases and monitor " +
                "disbursement transactions.";

            //
            // tableSummary
            //
            this.tableSummary.ColumnCount = 3;

            this.tableSummary.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 33.33F));

            this.tableSummary.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 33.33F));

            this.tableSummary.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 33.34F));

            this.tableSummary.RowCount = 1;

            this.tableSummary.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableSummary.Dock = DockStyle.Fill;
            this.tableSummary.Margin = new Padding(0, 0, 0, 12);
            this.tableSummary.Name = "tableSummary";

            //
            // cardPendingLoans
            //
            this.cardPendingLoans.Dock = DockStyle.Fill;

            this.cardPendingLoans.PanelBackStyle =
                PaletteBackStyle.PanelAlternate;

            this.cardPendingLoans.Margin =
                new Padding(0, 0, 8, 0);

            this.cardPendingLoans.Name =
                "cardPendingLoans";

            this.cardPendingLoans.Controls.Add(
                this.lblPendingLoansTitle);

            this.cardPendingLoans.Controls.Add(
                this.lblPendingLoansCount);

            //
            // lblPendingLoansTitle
            //
            this.lblPendingLoansTitle.LabelStyle =
                LabelStyle.Custom2;

            this.lblPendingLoansTitle.Location =
                new Point(16, 14);

            this.lblPendingLoansTitle.Name =
                "lblPendingLoansTitle";

            this.lblPendingLoansTitle.Values.Text =
                "Awaiting release";

            //
            // lblPendingLoansCount
            //
            this.lblPendingLoansCount.LabelStyle =
                LabelStyle.BoldPanel;

            this.lblPendingLoansCount.StateCommon
                .ShortText.Color1 = ThemeColors.Warning;

            this.lblPendingLoansCount.Location =
                new Point(16, 42);

            this.lblPendingLoansCount.Name =
                "lblPendingLoansCount";

            this.lblPendingLoansCount.Values.Text = "—";

            //
            // cardReleasedToday
            //
            this.cardReleasedToday.Dock = DockStyle.Fill;

            this.cardReleasedToday.PanelBackStyle =
                PaletteBackStyle.PanelAlternate;

            this.cardReleasedToday.Margin =
                new Padding(4, 0, 4, 0);

            this.cardReleasedToday.Name =
                "cardReleasedToday";

            this.cardReleasedToday.Controls.Add(
                this.lblReleasedTodayTitle);

            this.cardReleasedToday.Controls.Add(
                this.lblReleasedTodayCount);

            //
            // lblReleasedTodayTitle
            //
            this.lblReleasedTodayTitle.LabelStyle =
                LabelStyle.Custom2;

            this.lblReleasedTodayTitle.Location =
                new Point(16, 14);

            this.lblReleasedTodayTitle.Name =
                "lblReleasedTodayTitle";

            this.lblReleasedTodayTitle.Values.Text =
                "Released today";

            //
            // lblReleasedTodayCount
            //
            this.lblReleasedTodayCount.LabelStyle =
                LabelStyle.BoldPanel;

            this.lblReleasedTodayCount.StateCommon
                .ShortText.Color1 = ThemeColors.Success;

            this.lblReleasedTodayCount.Location =
                new Point(16, 42);

            this.lblReleasedTodayCount.Name =
                "lblReleasedTodayCount";

            this.lblReleasedTodayCount.Values.Text = "—";

            //
            // cardReleasedAmount
            //
            this.cardReleasedAmount.Dock = DockStyle.Fill;

            this.cardReleasedAmount.PanelBackStyle =
                PaletteBackStyle.PanelAlternate;

            this.cardReleasedAmount.Margin =
                new Padding(8, 0, 0, 0);

            this.cardReleasedAmount.Name =
                "cardReleasedAmount";

            this.cardReleasedAmount.Controls.Add(
                this.lblReleasedAmountTitle);

            this.cardReleasedAmount.Controls.Add(
                this.lblReleasedAmountToday);

            //
            // lblReleasedAmountTitle
            //
            this.lblReleasedAmountTitle.LabelStyle =
                LabelStyle.Custom2;

            this.lblReleasedAmountTitle.Location =
                new Point(16, 14);

            this.lblReleasedAmountTitle.Name =
                "lblReleasedAmountTitle";

            this.lblReleasedAmountTitle.Values.Text =
                "Released amount today";

            //
            // lblReleasedAmountToday
            //
            this.lblReleasedAmountToday.LabelStyle =
                LabelStyle.BoldPanel;

            this.lblReleasedAmountToday.StateCommon
                .ShortText.Color1 = ThemeColors.Primary;

            this.lblReleasedAmountToday.Location =
                new Point(16, 42);

            this.lblReleasedAmountToday.Name =
                "lblReleasedAmountToday";

            this.lblReleasedAmountToday.Values.Text = "—";

            //
            // Add summary cards
            //
            this.tableSummary.Controls.Add(
                this.cardPendingLoans, 0, 0);

            this.tableSummary.Controls.Add(
                this.cardReleasedToday, 1, 0);

            this.tableSummary.Controls.Add(
                this.cardReleasedAmount, 2, 0);

            //
            // tableTabs
            //
            this.tableTabs.ColumnCount = 2;

            this.tableTabs.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            this.tableTabs.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            this.tableTabs.RowCount = 1;

            this.tableTabs.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableTabs.Dock = DockStyle.Fill;
            this.tableTabs.Margin = new Padding(0, 0, 0, 12);
            this.tableTabs.Name = "tableTabs";

            //
            // btnPendingLoansTab
            //
            this.btnPendingLoansTab.Dock = DockStyle.Fill;

            this.btnPendingLoansTab.ButtonStyle =
                ButtonStyle.Custom3;

            this.btnPendingLoansTab.Checked = true;
            this.btnPendingLoansTab.Margin = new Padding(0);

            this.btnPendingLoansTab.Name =
                "btnPendingLoansTab";

            this.btnPendingLoansTab.Values.Text =
                "Awaiting Release";

            this.btnPendingLoansTab.TabIndex = 0;

            //
            // btnDisbursementHistoryTab
            //
            this.btnDisbursementHistoryTab.Dock =
                DockStyle.Fill;

            this.btnDisbursementHistoryTab.ButtonStyle =
                ButtonStyle.Custom3;

            this.btnDisbursementHistoryTab.Checked = false;

            this.btnDisbursementHistoryTab.Margin =
                new Padding(0);

            this.btnDisbursementHistoryTab.Name =
                "btnDisbursementHistoryTab";

            this.btnDisbursementHistoryTab.Values.Text =
                "Disbursement History";

            this.btnDisbursementHistoryTab.TabIndex = 1;

            this.tableTabs.Controls.Add(
                this.btnPendingLoansTab, 0, 0);

            this.tableTabs.Controls.Add(
                this.btnDisbursementHistoryTab, 1, 0);

            //
            // panelRecords
            //
            this.panelRecords.Dock = DockStyle.Fill;

            this.panelRecords.PanelBackStyle =
                PaletteBackStyle.PanelAlternate;

            this.panelRecords.Padding = new Padding(12);
            this.panelRecords.Margin = new Padding(0);
            this.panelRecords.Name = "panelRecords";

            this.panelRecords.Controls.Add(
                this.tableRecords);

            //
            // tableRecords
            //
            this.tableRecords.ColumnCount = 1;

            this.tableRecords.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.tableRecords.RowCount = 4;

            this.tableRecords.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 52F));

            this.tableRecords.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableRecords.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 30F));

            this.tableRecords.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 52F));

            this.tableRecords.Dock = DockStyle.Fill;
            this.tableRecords.Margin = new Padding(0);
            this.tableRecords.Name = "tableRecords";

            this.tableRecords.Controls.Add(
                this.tableFilters, 0, 0);

            this.tableRecords.Controls.Add(
                this.dgvPendingLoans, 0, 1);

            this.tableRecords.Controls.Add(
                this.lblRecordCount, 0, 2);

            this.tableRecords.Controls.Add(
                this.tableActions, 0, 3);

            //
            // tableFilters
            //
            this.tableFilters.ColumnCount = 3;

            this.tableFilters.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 65F));

            this.tableFilters.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.tableFilters.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 115F));

            this.tableFilters.RowCount = 1;

            this.tableFilters.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableFilters.Dock = DockStyle.Fill;
            this.tableFilters.Margin = new Padding(0);
            this.tableFilters.Name = "tableFilters";

            //
            // lblSearch
            //
            this.lblSearch.Anchor = AnchorStyles.Left;

            this.lblSearch.LabelStyle =
                LabelStyle.NormalPanel;

            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Values.Text = "Search";

            //
            // txtSearch
            //
            this.txtSearch.CueHint.CueHintText = "Search loan ID or borrower...";
            this.txtSearch.CueHint.Padding = new Padding(0);
            this.txtSearch.CueHint.TextH = PaletteRelativeAlign.Near;
            this.txtSearch.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.txtSearch.InputControlStyle =
                InputControlStyle.Custom1;

            this.txtSearch.Margin =
                new Padding(3, 3, 12, 3);

            this.txtSearch.Name = "txtSearch";
            this.txtSearch.TabIndex = 2;

            //
            // btnRefresh
            //
            this.btnRefresh.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.btnRefresh.ButtonStyle =
                ButtonStyle.Alternate;

            this.btnRefresh.Height = 38;
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Values.Text = "Refresh";
            this.btnRefresh.TabIndex = 3;

            //
            // Add search controls
            //
            this.tableFilters.Controls.Add(
                this.lblSearch, 0, 0);

            this.tableFilters.Controls.Add(
                this.txtSearch, 1, 0);

            this.tableFilters.Controls.Add(
                this.btnRefresh, 2, 0);

            //
            // dgvPendingLoans
            //
            this.dgvPendingLoans.AllowUserToAddRows = false;
            this.dgvPendingLoans.AllowUserToDeleteRows = false;
            this.dgvPendingLoans.AllowUserToResizeRows = false;
            this.dgvPendingLoans.AllowUserToResizeColumns = false;

            this.dgvPendingLoans.AutoGenerateColumns = false;

            this.dgvPendingLoans.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            this.dgvPendingLoans.BorderStyle =
                BorderStyle.None;

            this.dgvPendingLoans.Dock = DockStyle.Fill;
            this.dgvPendingLoans.MultiSelect = false;
            this.dgvPendingLoans.ReadOnly = true;
            this.dgvPendingLoans.RowHeadersVisible = false;

            this.dgvPendingLoans.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            this.dgvPendingLoans.RowTemplate.Height = 38;
            this.dgvPendingLoans.ColumnHeadersHeight = 38;

            this.dgvPendingLoans.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode
                    .DisableResizing;

            this.dgvPendingLoans.Margin =
                new Padding(3, 8, 3, 3);

            this.dgvPendingLoans.Name = "dgvPendingLoans";
            this.dgvPendingLoans.TabIndex = 4;

            this.dgvPendingLoans.Columns.AddRange(
                new DataGridViewColumn[]
                {
                    this.colLoanId,
                    this.colCustomerName,
                    this.colLoanAmount,
                    this.colTotalPayable,
                    this.colLoanStatus
                });

            //
            // colLoanId
            //
            this.colLoanId.Name = "LoanId";
            this.colLoanId.DataPropertyName = "LoanId";
            this.colLoanId.HeaderText = "Loan ID";
            this.colLoanId.FillWeight = 12F;
            this.colLoanId.MinimumWidth = 70;
            this.colLoanId.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            this.colLoanId.Width = 95;
            this.colLoanId.ReadOnly = true;

            this.colLoanId.SortMode =
                DataGridViewColumnSortMode.NotSortable;

            //
            // colCustomerName
            //
            this.colCustomerName.Name = "CustomerName";

            this.colCustomerName.DataPropertyName =
                "CustomerName";

            this.colCustomerName.HeaderText = "Borrower";
            this.colCustomerName.FillWeight = 30F;
            this.colCustomerName.MinimumWidth = 160;
            this.colCustomerName.ReadOnly = true;

            this.colCustomerName.SortMode =
                DataGridViewColumnSortMode.NotSortable;

            //
            // colLoanAmount
            //
            this.colLoanAmount.Name = "LoanAmount";

            this.colLoanAmount.DataPropertyName =
                "LoanAmount";

            this.colLoanAmount.HeaderText = "Loan amount";
            this.colLoanAmount.FillWeight = 20F;
            this.colLoanAmount.MinimumWidth = 120;
            this.colLoanAmount.ReadOnly = true;

            this.colLoanAmount.DefaultCellStyle.Format =
                "\"₱\"#,##0.00";

            this.colLoanAmount.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            this.colLoanAmount.SortMode =
                DataGridViewColumnSortMode.NotSortable;

            //
            // colTotalPayable
            //
            this.colTotalPayable.Name = "TotalPayable";

            this.colTotalPayable.DataPropertyName =
                "TotalPayable";

            this.colTotalPayable.HeaderText =
                "Total payable";

            this.colTotalPayable.FillWeight = 20F;
            this.colTotalPayable.MinimumWidth = 120;
            this.colTotalPayable.ReadOnly = true;

            this.colTotalPayable.DefaultCellStyle.Format =
                "\"₱\"#,##0.00";

            this.colTotalPayable.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            this.colTotalPayable.SortMode =
                DataGridViewColumnSortMode.NotSortable;

            //
            // colLoanStatus
            //
            this.colLoanStatus.Name = "LoanStatus";

            this.colLoanStatus.DataPropertyName =
                "LoanStatus";

            this.colLoanStatus.HeaderText = "Status";
            this.colLoanStatus.FillWeight = 18F;
            this.colLoanStatus.MinimumWidth = 110;
            this.colLoanStatus.ReadOnly = true;

            this.colLoanStatus.SortMode =
                DataGridViewColumnSortMode.NotSortable;

            //
            // lblRecordCount
            //
            this.lblRecordCount.Anchor =
                AnchorStyles.Left;

            this.lblRecordCount.LabelStyle =
                LabelStyle.Custom2;

            this.lblRecordCount.Name = "lblRecordCount";

            this.lblRecordCount.Values.Text =
                "0 loan(s) shown";

            //
            // tableActions
            //
            this.tableActions.ColumnCount = 3;

            this.tableActions.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.tableActions.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 145F));

            this.tableActions.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 210F));

            this.tableActions.RowCount = 1;

            this.tableActions.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableActions.Dock = DockStyle.Fill;
            this.tableActions.Margin = new Padding(0);
            this.tableActions.Name = "tableActions";

            //
            // lblSelectedLoan
            //
            this.lblSelectedLoan.Anchor =
                AnchorStyles.Left;

            this.lblSelectedLoan.LabelStyle =
                LabelStyle.Custom2;

            this.lblSelectedLoan.Name =
                "lblSelectedLoan";

            this.lblSelectedLoan.Values.Text =
                "Select a loan to process its release.";

            //
            // btnClearSelection
            //
            this.btnClearSelection.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.btnClearSelection.ButtonStyle =
                ButtonStyle.Alternate;

            this.btnClearSelection.Height = 38;

            this.btnClearSelection.Name =
                "btnClearSelection";

            this.btnClearSelection.Values.Text =
                "Clear Selection";

            this.btnClearSelection.Enabled = false;
            this.btnClearSelection.TabIndex = 5;

            //
            // btnDisburseLoan
            //
            this.btnDisburseLoan.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.btnDisburseLoan.ButtonStyle =
                ButtonStyle.Standalone;

            this.btnDisburseLoan.Height = 38;
            this.btnDisburseLoan.Name = "btnDisburseLoan";

            this.btnDisburseLoan.Values.Text =
                "Process Disbursement";

            this.btnDisburseLoan.Enabled = false;
            this.btnDisburseLoan.TabIndex = 6;

            //
            // Add footer controls
            //
            this.tableActions.Controls.Add(
                this.lblSelectedLoan, 0, 0);

            this.tableActions.Controls.Add(
                this.btnClearSelection, 1, 0);

            this.tableActions.Controls.Add(
                this.btnDisburseLoan, 2, 0);

            //
            // NewLoanDisbursementForm
            //
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;

            this.BackColor = ThemeColors.Background;
            this.ClientSize = new Size(1148, 749);

            this.Font = new Font("Segoe UI", 9.75F);

            this.FormBorderStyle =
                FormBorderStyle.None;

            this.Controls.Add(this.panelBackground);

            this.Name = "NewLoanDisbursementForm";
            this.Text = "Loan Disbursement";

            ((ISupportInitialize)this.dgvPendingLoans).EndInit();

            this.cardPendingLoans.ResumeLayout(false);
            this.cardPendingLoans.PerformLayout();

            this.cardReleasedToday.ResumeLayout(false);
            this.cardReleasedToday.PerformLayout();

            this.cardReleasedAmount.ResumeLayout(false);
            this.cardReleasedAmount.PerformLayout();

            this.tableHeader.ResumeLayout(false);
            this.tableHeader.PerformLayout();

            this.tableSummary.ResumeLayout(false);
            this.tableTabs.ResumeLayout(false);

            this.tableFilters.ResumeLayout(false);
            this.tableFilters.PerformLayout();

            this.tableActions.ResumeLayout(false);
            this.tableActions.PerformLayout();

            this.tableRecords.ResumeLayout(false);
            this.tableRecords.PerformLayout();

            this.panelRecords.ResumeLayout(false);
            this.tableMain.ResumeLayout(false);
            this.panelBackground.ResumeLayout(false);

            this.ResumeLayout(false);
        }

        #endregion

        private KryptonPanel panelBackground;
        private KryptonTableLayoutPanel tableMain;

        // Header
        private KryptonTableLayoutPanel tableHeader;

        private KryptonLabel lblDescription;

        // Summary cards
        private KryptonTableLayoutPanel tableSummary;

        private KryptonPanel cardPendingLoans;
        private KryptonPanel cardReleasedToday;
        private KryptonPanel cardReleasedAmount;

        private KryptonLabel lblPendingLoansTitle;
        private KryptonLabel lblReleasedTodayTitle;
        private KryptonLabel lblReleasedAmountTitle;

        private KryptonLabel lblPendingLoansCount;
        private KryptonLabel lblReleasedTodayCount;
        private KryptonLabel lblReleasedAmountToday;

        // Navigation tabs
        private KryptonTableLayoutPanel tableTabs;

        private KryptonCheckButton btnPendingLoansTab;
        private KryptonCheckButton btnDisbursementHistoryTab;

        // Records
        private KryptonPanel panelRecords;
        private KryptonTableLayoutPanel tableRecords;

        // Search
        private KryptonTableLayoutPanel tableFilters;

        private KryptonLabel lblSearch;
        private AppTextBox txtSearch;
        private KryptonButton btnRefresh;

        // Loans grid
        private KryptonDataGridView dgvPendingLoans;

        private KryptonDataGridViewTextBoxColumn colLoanId;
        private KryptonDataGridViewTextBoxColumn colCustomerName;
        private KryptonDataGridViewTextBoxColumn colLoanAmount;
        private KryptonDataGridViewTextBoxColumn colTotalPayable;
        private KryptonDataGridViewTextBoxColumn colLoanStatus;

        private KryptonLabel lblRecordCount;

        // Footer actions
        private KryptonTableLayoutPanel tableActions;

        private KryptonLabel lblSelectedLoan;
        private KryptonButton btnClearSelection;
        private KryptonButton btnDisburseLoan;
    }
}

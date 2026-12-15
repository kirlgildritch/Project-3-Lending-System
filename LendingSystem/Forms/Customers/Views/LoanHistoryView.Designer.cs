using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;
using LendingSystem.Controls;

namespace LendingSystem.Forms.Customers.Views
{
    partial class LoanHistoryView
    {
        private IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tableMain = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.tableSummary = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.cardTotalLoans = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.lblTotalLoans = new Krypton.Toolkit.KryptonLabel();
            this.lblTotalLoansValue = new Krypton.Toolkit.KryptonLabel();
            this.cardActiveLoans = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.lblActiveLoans = new Krypton.Toolkit.KryptonLabel();
            this.lblActiveLoansValue = new Krypton.Toolkit.KryptonLabel();
            this.cardOutstandingBalance = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.lblOutstandingBalance = new Krypton.Toolkit.KryptonLabel();
            this.lblOutstandingBalanceValue = new Krypton.Toolkit.KryptonLabel();
            this.tableToolbar = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.lblTitle = new Krypton.Toolkit.KryptonLabel();
            this.btnRefresh = new Krypton.Toolkit.KryptonButton();
            this.dgvLoans = new Krypton.Toolkit.KryptonDataGridView();
            this.tableFooter = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.lblRecordCount = new Krypton.Toolkit.KryptonLabel();
            this.btnViewDetails = new Krypton.Toolkit.KryptonButton();
            this.colLoanId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLoanAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTermMonths = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotalPayable = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOutstandingBalance = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReleaseDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLoanStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cmbLoanStatus = new LendingSystem.Controls.AppComboBox();
            this.tableMain.SuspendLayout();
            this.tableSummary.SuspendLayout();
            this.cardTotalLoans.SuspendLayout();
            this.cardActiveLoans.SuspendLayout();
            this.cardOutstandingBalance.SuspendLayout();
            this.tableToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoans)).BeginInit();
            this.tableFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbLoanStatus)).BeginInit();
            this.SuspendLayout();
            // 
            // tableMain
            // 
            this.tableMain.ColumnCount = 1;
            this.tableMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableMain.Controls.Add(this.tableSummary, 0, 0);
            this.tableMain.Controls.Add(this.tableToolbar, 0, 1);
            this.tableMain.Controls.Add(this.dgvLoans, 0, 2);
            this.tableMain.Controls.Add(this.tableFooter, 0, 3);
            this.tableMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableMain.Location = new System.Drawing.Point(0, 0);
            this.tableMain.Name = "tableMain";
            this.tableMain.Padding = new System.Windows.Forms.Padding(16);
            this.tableMain.RowCount = 4;
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 112F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.tableMain.Size = new System.Drawing.Size(1050, 500);
            this.tableMain.TabIndex = 0;
            // 
            // tableSummary
            // 
            this.tableSummary.ColumnCount = 3;
            this.tableSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tableSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tableSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
            this.tableSummary.Controls.Add(this.cardTotalLoans, 0, 0);
            this.tableSummary.Controls.Add(this.cardActiveLoans, 1, 0);
            this.tableSummary.Controls.Add(this.cardOutstandingBalance, 2, 0);
            this.tableSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableSummary.Location = new System.Drawing.Point(16, 16);
            this.tableSummary.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.tableSummary.Name = "tableSummary";
            this.tableSummary.RowCount = 1;
            this.tableSummary.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableSummary.Size = new System.Drawing.Size(1018, 100);
            this.tableSummary.TabIndex = 0;
            // 
            // cardTotalLoans
            // 
            this.cardTotalLoans.ColumnCount = 1;
            this.cardTotalLoans.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.cardTotalLoans.Controls.Add(this.lblTotalLoans, 0, 0);
            this.cardTotalLoans.Controls.Add(this.lblTotalLoansValue, 0, 1);
            this.cardTotalLoans.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardTotalLoans.Location = new System.Drawing.Point(0, 0);
            this.cardTotalLoans.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.cardTotalLoans.Name = "cardTotalLoans";
            this.cardTotalLoans.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
            this.cardTotalLoans.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.cardTotalLoans.RowCount = 2;
            this.cardTotalLoans.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.cardTotalLoans.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.cardTotalLoans.Size = new System.Drawing.Size(331, 100);
            this.cardTotalLoans.TabIndex = 0;
            // 
            // lblTotalLoans
            // 
            this.lblTotalLoans.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTotalLoans.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblTotalLoans.Location = new System.Drawing.Point(19, 13);
            this.lblTotalLoans.Name = "lblTotalLoans";
            this.lblTotalLoans.Size = new System.Drawing.Size(73, 20);
            this.lblTotalLoans.TabIndex = 0;
            this.lblTotalLoans.Values.Text = "Total Loans";
            // 
            // lblTotalLoansValue
            // 
            this.lblTotalLoansValue.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTotalLoansValue.LabelStyle = Krypton.Toolkit.LabelStyle.TitlePanel;
            this.lblTotalLoansValue.Location = new System.Drawing.Point(19, 48);
            this.lblTotalLoansValue.Name = "lblTotalLoansValue";
            this.lblTotalLoansValue.Size = new System.Drawing.Size(23, 29);
            this.lblTotalLoansValue.TabIndex = 1;
            this.lblTotalLoansValue.Values.Text = "0";
            // 
            // cardActiveLoans
            // 
            this.cardActiveLoans.ColumnCount = 1;
            this.cardActiveLoans.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.cardActiveLoans.Controls.Add(this.lblActiveLoans, 0, 0);
            this.cardActiveLoans.Controls.Add(this.lblActiveLoansValue, 0, 1);
            this.cardActiveLoans.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardActiveLoans.Location = new System.Drawing.Point(343, 0);
            this.cardActiveLoans.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.cardActiveLoans.Name = "cardActiveLoans";
            this.cardActiveLoans.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
            this.cardActiveLoans.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.cardActiveLoans.RowCount = 2;
            this.cardActiveLoans.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.cardActiveLoans.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.cardActiveLoans.Size = new System.Drawing.Size(331, 100);
            this.cardActiveLoans.TabIndex = 1;
            // 
            // lblActiveLoans
            // 
            this.lblActiveLoans.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblActiveLoans.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblActiveLoans.Location = new System.Drawing.Point(19, 13);
            this.lblActiveLoans.Name = "lblActiveLoans";
            this.lblActiveLoans.Size = new System.Drawing.Size(79, 20);
            this.lblActiveLoans.TabIndex = 0;
            this.lblActiveLoans.Values.Text = "Active Loans";
            // 
            // lblActiveLoansValue
            // 
            this.lblActiveLoansValue.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblActiveLoansValue.LabelStyle = Krypton.Toolkit.LabelStyle.TitlePanel;
            this.lblActiveLoansValue.Location = new System.Drawing.Point(19, 48);
            this.lblActiveLoansValue.Name = "lblActiveLoansValue";
            this.lblActiveLoansValue.Size = new System.Drawing.Size(23, 29);
            this.lblActiveLoansValue.TabIndex = 1;
            this.lblActiveLoansValue.Values.Text = "0";
            // 
            // cardOutstandingBalance
            // 
            this.cardOutstandingBalance.ColumnCount = 1;
            this.cardOutstandingBalance.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.cardOutstandingBalance.Controls.Add(this.lblOutstandingBalance, 0, 0);
            this.cardOutstandingBalance.Controls.Add(this.lblOutstandingBalanceValue, 0, 1);
            this.cardOutstandingBalance.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardOutstandingBalance.Location = new System.Drawing.Point(686, 0);
            this.cardOutstandingBalance.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.cardOutstandingBalance.Name = "cardOutstandingBalance";
            this.cardOutstandingBalance.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
            this.cardOutstandingBalance.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.cardOutstandingBalance.RowCount = 2;
            this.cardOutstandingBalance.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.cardOutstandingBalance.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.cardOutstandingBalance.Size = new System.Drawing.Size(332, 100);
            this.cardOutstandingBalance.TabIndex = 2;
            // 
            // lblOutstandingBalance
            // 
            this.lblOutstandingBalance.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblOutstandingBalance.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblOutstandingBalance.Location = new System.Drawing.Point(19, 13);
            this.lblOutstandingBalance.Name = "lblOutstandingBalance";
            this.lblOutstandingBalance.Size = new System.Drawing.Size(123, 20);
            this.lblOutstandingBalance.TabIndex = 0;
            this.lblOutstandingBalance.Values.Text = "Outstanding Balance";
            // 
            // lblOutstandingBalanceValue
            // 
            this.lblOutstandingBalanceValue.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblOutstandingBalanceValue.LabelStyle = Krypton.Toolkit.LabelStyle.TitlePanel;
            this.lblOutstandingBalanceValue.Location = new System.Drawing.Point(19, 48);
            this.lblOutstandingBalanceValue.Name = "lblOutstandingBalanceValue";
            this.lblOutstandingBalanceValue.Size = new System.Drawing.Size(61, 29);
            this.lblOutstandingBalanceValue.TabIndex = 1;
            this.lblOutstandingBalanceValue.Values.Text = "₱0.00";
            // 
            // tableToolbar
            // 
            this.tableToolbar.ColumnCount = 3;
            this.tableToolbar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableToolbar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 180F));
            this.tableToolbar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.tableToolbar.Controls.Add(this.lblTitle, 0, 0);
            this.tableToolbar.Controls.Add(this.cmbLoanStatus, 1, 0);
            this.tableToolbar.Controls.Add(this.btnRefresh, 2, 0);
            this.tableToolbar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableToolbar.Location = new System.Drawing.Point(16, 128);
            this.tableToolbar.Margin = new System.Windows.Forms.Padding(0);
            this.tableToolbar.Name = "tableToolbar";
            this.tableToolbar.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.tableToolbar.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.tableToolbar.RowCount = 1;
            this.tableToolbar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableToolbar.Size = new System.Drawing.Size(1018, 54);
            this.tableToolbar.TabIndex = 1;
            // 
            // lblTitle
            // 
            this.lblTitle.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblTitle.Location = new System.Drawing.Point(15, 17);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(79, 20);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Values.Text = "Loan History";
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.ButtonStyle = Krypton.Toolkit.ButtonStyle.Alternate;
            this.btnRefresh.Location = new System.Drawing.Point(899, 9);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(104, 36);
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Values.Text = "Refresh";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // dgvLoans
            // 
            this.dgvLoans.AllowUserToAddRows = false;
            this.dgvLoans.AllowUserToDeleteRows = false;
            this.dgvLoans.AllowUserToResizeColumns = false;
            this.dgvLoans.AllowUserToResizeRows = false;
            this.dgvLoans.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLoans.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvLoans.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colLoanId,
            this.colLoanAmount,
            this.colTermMonths,
            this.colTotalPayable,
            this.colOutstandingBalance,
            this.colReleaseDate,
            this.colLoanStatus});
            this.dgvLoans.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLoans.Location = new System.Drawing.Point(16, 182);
            this.dgvLoans.Margin = new System.Windows.Forms.Padding(0);
            this.dgvLoans.MultiSelect = false;
            this.dgvLoans.Name = "dgvLoans";
            this.dgvLoans.ReadOnly = true;
            this.dgvLoans.RowHeadersVisible = false;
            this.dgvLoans.RowTemplate.Height = 42;
            this.dgvLoans.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLoans.Size = new System.Drawing.Size(1018, 248);
            this.dgvLoans.TabIndex = 2;
            this.dgvLoans.SelectionChanged += new System.EventHandler(this.dgvLoans_SelectionChanged);
            // 
            // tableFooter
            // 
            this.tableFooter.ColumnCount = 2;
            this.tableFooter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableFooter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 170F));
            this.tableFooter.Controls.Add(this.lblRecordCount, 0, 0);
            this.tableFooter.Controls.Add(this.btnViewDetails, 1, 0);
            this.tableFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableFooter.Location = new System.Drawing.Point(16, 430);
            this.tableFooter.Margin = new System.Windows.Forms.Padding(0);
            this.tableFooter.Name = "tableFooter";
            this.tableFooter.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.tableFooter.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.tableFooter.RowCount = 1;
            this.tableFooter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableFooter.Size = new System.Drawing.Size(1018, 54);
            this.tableFooter.TabIndex = 3;
            // 
            // lblRecordCount
            // 
            this.lblRecordCount.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblRecordCount.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblRecordCount.Location = new System.Drawing.Point(15, 17);
            this.lblRecordCount.Name = "lblRecordCount";
            this.lblRecordCount.Size = new System.Drawing.Size(138, 20);
            this.lblRecordCount.TabIndex = 0;
            this.lblRecordCount.Values.Text = "Showing 0 loan records";
            // 
            // btnViewDetails
            // 
            this.btnViewDetails.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnViewDetails.ButtonStyle = Krypton.Toolkit.ButtonStyle.Alternate;
            this.btnViewDetails.Enabled = false;
            this.btnViewDetails.Location = new System.Drawing.Point(839, 9);
            this.btnViewDetails.Name = "btnViewDetails";
            this.btnViewDetails.Size = new System.Drawing.Size(164, 36);
            this.btnViewDetails.TabIndex = 3;
            this.btnViewDetails.Values.Text = "View Loan Details";
            this.btnViewDetails.Click += new System.EventHandler(this.btnViewDetails_Click);
            // 
            // colLoanId
            // 
            this.colLoanId.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colLoanId.DataPropertyName = "LoanId";
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colLoanId.DefaultCellStyle = dataGridViewCellStyle1;
            this.colLoanId.FillWeight = 65F;
            this.colLoanId.HeaderText = "Loan ID";
            this.colLoanId.MinimumWidth = 65;
            this.colLoanId.Name = "colLoanId";
            this.colLoanId.ReadOnly = true;
            this.colLoanId.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colLoanAmount
            // 
            this.colLoanAmount.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colLoanAmount.DataPropertyName = "LoanAmount";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle2.Format = "\'₱\'#,##0.00";
            this.colLoanAmount.DefaultCellStyle = dataGridViewCellStyle2;
            this.colLoanAmount.FillWeight = 110F;
            this.colLoanAmount.HeaderText = "Loan Amount";
            this.colLoanAmount.MinimumWidth = 100;
            this.colLoanAmount.Name = "colLoanAmount";
            this.colLoanAmount.ReadOnly = true;
            this.colLoanAmount.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colTermMonths
            // 
            this.colTermMonths.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colTermMonths.DataPropertyName = "TermMonths";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.Format = "0 \'mos.\'";
            this.colTermMonths.DefaultCellStyle = dataGridViewCellStyle3;
            this.colTermMonths.FillWeight = 65F;
            this.colTermMonths.HeaderText = "Term";
            this.colTermMonths.MinimumWidth = 75;
            this.colTermMonths.Name = "colTermMonths";
            this.colTermMonths.ReadOnly = true;
            this.colTermMonths.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colTotalPayable
            // 
            this.colTotalPayable.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colTotalPayable.DataPropertyName = "TotalPayable";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle4.Format = "\'₱\'#,##0.00";
            this.colTotalPayable.DefaultCellStyle = dataGridViewCellStyle4;
            this.colTotalPayable.FillWeight = 110F;
            this.colTotalPayable.HeaderText = "Total Payable";
            this.colTotalPayable.MinimumWidth = 110;
            this.colTotalPayable.Name = "colTotalPayable";
            this.colTotalPayable.ReadOnly = true;
            this.colTotalPayable.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colOutstandingBalance
            // 
            this.colOutstandingBalance.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colOutstandingBalance.DataPropertyName = "OutstandingBalance";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle5.Format = "\'₱\'#,##0.00";
            this.colOutstandingBalance.DefaultCellStyle = dataGridViewCellStyle5;
            this.colOutstandingBalance.FillWeight = 145F;
            this.colOutstandingBalance.HeaderText = "Outstanding Balance";
            this.colOutstandingBalance.MinimumWidth = 145;
            this.colOutstandingBalance.Name = "colOutstandingBalance";
            this.colOutstandingBalance.ReadOnly = true;
            this.colOutstandingBalance.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colReleaseDate
            // 
            this.colReleaseDate.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colReleaseDate.DataPropertyName = "ReleaseDate";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.Format = "MMM dd, yyyy";
            dataGridViewCellStyle6.NullValue = "-";
            this.colReleaseDate.DefaultCellStyle = dataGridViewCellStyle6;
            this.colReleaseDate.FillWeight = 105F;
            this.colReleaseDate.HeaderText = "Release Date";
            this.colReleaseDate.MinimumWidth = 105;
            this.colReleaseDate.Name = "colReleaseDate";
            this.colReleaseDate.ReadOnly = true;
            this.colReleaseDate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colLoanStatus
            // 
            this.colLoanStatus.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colLoanStatus.DataPropertyName = "LoanStatus";
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colLoanStatus.DefaultCellStyle = dataGridViewCellStyle7;
            this.colLoanStatus.HeaderText = "Status";
            this.colLoanStatus.MinimumWidth = 95;
            this.colLoanStatus.Name = "colLoanStatus";
            this.colLoanStatus.ReadOnly = true;
            this.colLoanStatus.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // cmbLoanStatus
            // 
            this.cmbLoanStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbLoanStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLoanStatus.Items.AddRange(new object[] {
            "All Statuses",
            "Pending",
            "Active",
            "Overdue",
            "Defaulted",
            "Fully Paid"});
            this.cmbLoanStatus.Location = new System.Drawing.Point(719, 16);
            this.cmbLoanStatus.Name = "cmbLoanStatus";
            this.cmbLoanStatus.Size = new System.Drawing.Size(174, 22);
            this.cmbLoanStatus.TabIndex = 0;
            this.cmbLoanStatus.SelectedIndexChanged += new System.EventHandler(this.cmbLoanStatus_SelectedIndexChanged);
            // 
            // LoanHistoryView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.Controls.Add(this.tableMain);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "LoanHistoryView";
            this.Size = new System.Drawing.Size(1050, 500);
            this.tableMain.ResumeLayout(false);
            this.tableSummary.ResumeLayout(false);
            this.cardTotalLoans.ResumeLayout(false);
            this.cardTotalLoans.PerformLayout();
            this.cardActiveLoans.ResumeLayout(false);
            this.cardActiveLoans.PerformLayout();
            this.cardOutstandingBalance.ResumeLayout(false);
            this.cardOutstandingBalance.PerformLayout();
            this.tableToolbar.ResumeLayout(false);
            this.tableToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoans)).EndInit();
            this.tableFooter.ResumeLayout(false);
            this.tableFooter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbLoanStatus)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private KryptonTableLayoutPanel tableMain;
        private KryptonTableLayoutPanel tableSummary;

        private KryptonTableLayoutPanel cardTotalLoans;
        private KryptonTableLayoutPanel cardActiveLoans;
        private KryptonTableLayoutPanel cardOutstandingBalance;

        private KryptonLabel lblTotalLoans;
        private KryptonLabel lblTotalLoansValue;
        private KryptonLabel lblActiveLoans;
        private KryptonLabel lblActiveLoansValue;
        private KryptonLabel lblOutstandingBalance;
        private KryptonLabel lblOutstandingBalanceValue;

        private KryptonTableLayoutPanel tableToolbar;
        private KryptonLabel lblTitle;
        private AppComboBox cmbLoanStatus;
        private KryptonButton btnRefresh;

        private KryptonDataGridView dgvLoans;

     

        private KryptonTableLayoutPanel tableFooter;
        private KryptonLabel lblRecordCount;
        private KryptonButton btnViewDetails;
        private DataGridViewTextBoxColumn colLoanId;
        private DataGridViewTextBoxColumn colLoanAmount;
        private DataGridViewTextBoxColumn colTermMonths;
        private DataGridViewTextBoxColumn colTotalPayable;
        private DataGridViewTextBoxColumn colOutstandingBalance;
        private DataGridViewTextBoxColumn colReleaseDate;
        private DataGridViewTextBoxColumn colLoanStatus;
    }
}
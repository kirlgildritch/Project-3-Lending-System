
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;
using LendingSystem.Controls;
using LendingSystem.Theme;

namespace LendingSystem.Forms.Cashier
{
    partial class CashierDailyReportForm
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
            this.panelBackground = new System.Windows.Forms.Panel();
            this.tableMain = new System.Windows.Forms.TableLayoutPanel();
            this.tableHeader = new System.Windows.Forms.TableLayoutPanel();
            this.lblDescription = new Krypton.Toolkit.KryptonLabel();
            this.tableFilters = new System.Windows.Forms.TableLayoutPanel();
            this.lblCashier = new Krypton.Toolkit.KryptonLabel();
            this.lblReportDate = new Krypton.Toolkit.KryptonLabel();
            this.dtpReportDate = new LendingSystem.Controls.AppDateTimePicker();
            this.btnGenerateReport = new Krypton.Toolkit.KryptonButton();
            this.tableSummary = new System.Windows.Forms.TableLayoutPanel();
            this.cardCollections = new Krypton.Toolkit.KryptonPanel();
            this.lblCollectionsTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblTotalCollections = new Krypton.Toolkit.KryptonLabel();
            this.cardDisbursements = new Krypton.Toolkit.KryptonPanel();
            this.lblDisbursementsTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblTotalDisbursements = new Krypton.Toolkit.KryptonLabel();
            this.cardPayments = new Krypton.Toolkit.KryptonPanel();
            this.lblPaymentsTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblPaymentCount = new Krypton.Toolkit.KryptonLabel();
            this.cardReleasedLoans = new Krypton.Toolkit.KryptonPanel();
            this.lblReleasedLoansTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblReleasedLoanCount = new Krypton.Toolkit.KryptonLabel();
            this.tableBreakdown = new System.Windows.Forms.TableLayoutPanel();
            this.lblBreakdownTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblBreakdownDescription = new Krypton.Toolkit.KryptonLabel();
            this.dgvPaymentMethodBreakdown = new Krypton.Toolkit.KryptonDataGridView();
            this.colPaymentMethod = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.colCollectionCount = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.colCollectionAmount = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.colDisbursementCount = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.colDisbursementAmount = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.lblBreakdownTotal = new Krypton.Toolkit.KryptonLabel();
            this.tableReconciliation = new System.Windows.Forms.TableLayoutPanel();
            this.lblReconciliationTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblReconciliationDescription = new Krypton.Toolkit.KryptonLabel();
            this.lblOpeningCashTitle = new Krypton.Toolkit.KryptonLabel();
            this.txtOpeningCash = new LendingSystem.Controls.AppTextBox();
            this.lblCashCollectionsTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblCashCollections = new Krypton.Toolkit.KryptonLabel();
            this.lblCashReleasesTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblCashReleases = new Krypton.Toolkit.KryptonLabel();
            this.lblOtherCashMovementsTitle = new Krypton.Toolkit.KryptonLabel();
            this.txtOtherCashMovements = new LendingSystem.Controls.AppTextBox();
            this.lblExpectedCashTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblExpectedCash = new Krypton.Toolkit.KryptonLabel();
            this.lblActualCashTitle = new Krypton.Toolkit.KryptonLabel();
            this.txtActualCash = new LendingSystem.Controls.AppTextBox();
            this.lblVarianceTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblCashVariance = new Krypton.Toolkit.KryptonLabel();
            this.lblReconciliationStatus = new Krypton.Toolkit.KryptonLabel();
            this.btnCalculate = new Krypton.Toolkit.KryptonButton();
            this.tableActions = new System.Windows.Forms.TableLayoutPanel();
            this.lblReportNotice = new Krypton.Toolkit.KryptonLabel();
            this.btnViewTransactions = new Krypton.Toolkit.KryptonButton();
            this.btnPrintReport = new Krypton.Toolkit.KryptonButton();
            this.panelBackground.SuspendLayout();
            this.tableMain.SuspendLayout();
            this.tableHeader.SuspendLayout();
            this.tableFilters.SuspendLayout();
            this.tableSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cardCollections)).BeginInit();
            this.cardCollections.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cardDisbursements)).BeginInit();
            this.cardDisbursements.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cardPayments)).BeginInit();
            this.cardPayments.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cardReleasedLoans)).BeginInit();
            this.cardReleasedLoans.SuspendLayout();
            this.tableBreakdown.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPaymentMethodBreakdown)).BeginInit();
            this.tableReconciliation.SuspendLayout();
            this.tableActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelBackground
            // 
            this.panelBackground.AutoScroll = true;
            this.panelBackground.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(247)))), ((int)(((byte)(244)))));
            this.panelBackground.Controls.Add(this.tableMain);
            this.panelBackground.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBackground.Location = new System.Drawing.Point(0, 0);
            this.panelBackground.Name = "panelBackground";
            this.panelBackground.Padding = new System.Windows.Forms.Padding(24);
            this.panelBackground.Size = new System.Drawing.Size(1148, 749);
            this.panelBackground.TabIndex = 0;
            // 
            // tableMain
            // 
            this.tableMain.ColumnCount = 1;
            this.tableMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableMain.Controls.Add(this.tableHeader, 0, 0);
            this.tableMain.Controls.Add(this.tableFilters, 0, 1);
            this.tableMain.Controls.Add(this.tableSummary, 0, 2);
            this.tableMain.Controls.Add(this.tableBreakdown, 0, 3);
            this.tableMain.Controls.Add(this.tableReconciliation, 0, 4);
            this.tableMain.Controls.Add(this.tableActions, 0, 5);
            this.tableMain.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableMain.Location = new System.Drawing.Point(24, 24);
            this.tableMain.Margin = new System.Windows.Forms.Padding(0);
            this.tableMain.Name = "tableMain";
            this.tableMain.RowCount = 6;
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 72F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 112F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 310F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 432F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tableMain.Size = new System.Drawing.Size(1083, 1018);
            this.tableMain.TabIndex = 0;
            // 
            // tableHeader
            // 
            this.tableHeader.ColumnCount = 1;
            this.tableHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableHeader.Controls.Add(this.lblDescription, 0, 0);
            this.tableHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableHeader.Location = new System.Drawing.Point(0, 0);
            this.tableHeader.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.tableHeader.Name = "tableHeader";
            this.tableHeader.RowCount = 1;
            this.tableHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableHeader.Size = new System.Drawing.Size(1083, 24);
            this.tableHeader.TabIndex = 0;
            // 
            // 
            // lblDescription
            // 
            this.lblDescription.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblDescription.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblDescription.Location = new System.Drawing.Point(3, 2);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(334, 20);
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Values.Text = "Review daily financial activities and reconcile cash balances.";
            // 
            // tableFilters
            // 
            this.tableFilters.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.tableFilters.ColumnCount = 4;
            this.tableFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 105F));
            this.tableFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 190F));
            this.tableFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 165F));
            this.tableFilters.Controls.Add(this.lblCashier, 0, 0);
            this.tableFilters.Controls.Add(this.lblReportDate, 1, 0);
            this.tableFilters.Controls.Add(this.dtpReportDate, 2, 0);
            this.tableFilters.Controls.Add(this.btnGenerateReport, 3, 0);
            this.tableFilters.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableFilters.Location = new System.Drawing.Point(0, 76);
            this.tableFilters.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.tableFilters.Name = "tableFilters";
            this.tableFilters.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            this.tableFilters.RowCount = 1;
            this.tableFilters.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableFilters.Size = new System.Drawing.Size(1083, 60);
            this.tableFilters.TabIndex = 1;
            // 
            // lblCashier
            // 
            this.lblCashier.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblCashier.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblCashier.Location = new System.Drawing.Point(15, 20);
            this.lblCashier.Name = "lblCashier";
            this.lblCashier.Size = new System.Drawing.Size(69, 20);
            this.lblCashier.TabIndex = 0;
            this.lblCashier.Values.Text = "Cashier: —";
            // 
            // lblReportDate
            // 
            this.lblReportDate.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblReportDate.Location = new System.Drawing.Point(614, 20);
            this.lblReportDate.Name = "lblReportDate";
            this.lblReportDate.Size = new System.Drawing.Size(75, 20);
            this.lblReportDate.TabIndex = 1;
            this.lblReportDate.Values.Text = "Report date";
            // 
            // dtpReportDate
            // 
            this.dtpReportDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpReportDate.CustomFormat = "MMM dd, yyyy";
            this.dtpReportDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpReportDate.Location = new System.Drawing.Point(719, 19);
            this.dtpReportDate.Margin = new System.Windows.Forms.Padding(3, 3, 12, 3);
            this.dtpReportDate.Name = "dtpReportDate";
            this.dtpReportDate.Size = new System.Drawing.Size(175, 21);
            this.dtpReportDate.TabIndex = 0;
            // 
            // btnGenerateReport
            // 
            this.btnGenerateReport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGenerateReport.Location = new System.Drawing.Point(909, 11);
            this.btnGenerateReport.Name = "btnGenerateReport";
            this.btnGenerateReport.Size = new System.Drawing.Size(159, 38);
            this.btnGenerateReport.TabIndex = 1;
            this.btnGenerateReport.Values.Text = "Generate Report";
            // 
            // tableSummary
            // 
            this.tableSummary.ColumnCount = 4;
            this.tableSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableSummary.Controls.Add(this.cardCollections, 0, 0);
            this.tableSummary.Controls.Add(this.cardDisbursements, 1, 0);
            this.tableSummary.Controls.Add(this.cardPayments, 2, 0);
            this.tableSummary.Controls.Add(this.cardReleasedLoans, 3, 0);
            this.tableSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableSummary.Location = new System.Drawing.Point(0, 148);
            this.tableSummary.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.tableSummary.Name = "tableSummary";
            this.tableSummary.RowCount = 1;
            this.tableSummary.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableSummary.Size = new System.Drawing.Size(1083, 100);
            this.tableSummary.TabIndex = 2;
            // 
            // cardCollections
            // 
            this.cardCollections.Controls.Add(this.lblCollectionsTitle);
            this.cardCollections.Controls.Add(this.lblTotalCollections);
            this.cardCollections.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardCollections.Location = new System.Drawing.Point(0, 0);
            this.cardCollections.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.cardCollections.Name = "cardCollections";
            this.cardCollections.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.cardCollections.Size = new System.Drawing.Size(262, 100);
            this.cardCollections.TabIndex = 0;
            // 
            // lblCollectionsTitle
            // 
            this.lblCollectionsTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblCollectionsTitle.Location = new System.Drawing.Point(14, 14);
            this.lblCollectionsTitle.Name = "lblCollectionsTitle";
            this.lblCollectionsTitle.Size = new System.Drawing.Size(99, 20);
            this.lblCollectionsTitle.TabIndex = 0;
            this.lblCollectionsTitle.Values.Text = "Total collections";
            // 
            // lblTotalCollections
            // 
            this.lblTotalCollections.LabelStyle = Krypton.Toolkit.LabelStyle.BoldPanel;
            this.lblTotalCollections.Location = new System.Drawing.Point(14, 42);
            this.lblTotalCollections.Name = "lblTotalCollections";
            this.lblTotalCollections.Size = new System.Drawing.Size(23, 20);
            this.lblTotalCollections.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.lblTotalCollections.TabIndex = 1;
            this.lblTotalCollections.Values.Text = "—";
            // 
            // cardDisbursements
            // 
            this.cardDisbursements.Controls.Add(this.lblDisbursementsTitle);
            this.cardDisbursements.Controls.Add(this.lblTotalDisbursements);
            this.cardDisbursements.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardDisbursements.Location = new System.Drawing.Point(274, 0);
            this.cardDisbursements.Margin = new System.Windows.Forms.Padding(4, 0, 8, 0);
            this.cardDisbursements.Name = "cardDisbursements";
            this.cardDisbursements.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.cardDisbursements.Size = new System.Drawing.Size(258, 100);
            this.cardDisbursements.TabIndex = 1;
            // 
            // lblDisbursementsTitle
            // 
            this.lblDisbursementsTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblDisbursementsTitle.Location = new System.Drawing.Point(14, 14);
            this.lblDisbursementsTitle.Name = "lblDisbursementsTitle";
            this.lblDisbursementsTitle.Size = new System.Drawing.Size(85, 20);
            this.lblDisbursementsTitle.TabIndex = 0;
            this.lblDisbursementsTitle.Values.Text = "Total releases";
            // 
            // lblTotalDisbursements
            // 
            this.lblTotalDisbursements.LabelStyle = Krypton.Toolkit.LabelStyle.BoldPanel;
            this.lblTotalDisbursements.Location = new System.Drawing.Point(14, 42);
            this.lblTotalDisbursements.Name = "lblTotalDisbursements";
            this.lblTotalDisbursements.Size = new System.Drawing.Size(23, 20);
            this.lblTotalDisbursements.TabIndex = 1;
            this.lblTotalDisbursements.Values.Text = "—";
            // 
            // cardPayments
            // 
            this.cardPayments.Controls.Add(this.lblPaymentsTitle);
            this.cardPayments.Controls.Add(this.lblPaymentCount);
            this.cardPayments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardPayments.Location = new System.Drawing.Point(544, 0);
            this.cardPayments.Margin = new System.Windows.Forms.Padding(4, 0, 8, 0);
            this.cardPayments.Name = "cardPayments";
            this.cardPayments.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.cardPayments.Size = new System.Drawing.Size(258, 100);
            this.cardPayments.TabIndex = 2;
            // 
            // lblPaymentsTitle
            // 
            this.lblPaymentsTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblPaymentsTitle.Location = new System.Drawing.Point(14, 14);
            this.lblPaymentsTitle.Name = "lblPaymentsTitle";
            this.lblPaymentsTitle.Size = new System.Drawing.Size(112, 20);
            this.lblPaymentsTitle.TabIndex = 0;
            this.lblPaymentsTitle.Values.Text = "Payments received";
            // 
            // lblPaymentCount
            // 
            this.lblPaymentCount.LabelStyle = Krypton.Toolkit.LabelStyle.BoldPanel;
            this.lblPaymentCount.Location = new System.Drawing.Point(14, 42);
            this.lblPaymentCount.Name = "lblPaymentCount";
            this.lblPaymentCount.Size = new System.Drawing.Size(23, 20);
            this.lblPaymentCount.TabIndex = 1;
            this.lblPaymentCount.Values.Text = "—";
            // 
            // cardReleasedLoans
            // 
            this.cardReleasedLoans.Controls.Add(this.lblReleasedLoansTitle);
            this.cardReleasedLoans.Controls.Add(this.lblReleasedLoanCount);
            this.cardReleasedLoans.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardReleasedLoans.Location = new System.Drawing.Point(814, 0);
            this.cardReleasedLoans.Margin = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.cardReleasedLoans.Name = "cardReleasedLoans";
            this.cardReleasedLoans.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.cardReleasedLoans.Size = new System.Drawing.Size(269, 100);
            this.cardReleasedLoans.TabIndex = 3;
            // 
            // lblReleasedLoansTitle
            // 
            this.lblReleasedLoansTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblReleasedLoansTitle.Location = new System.Drawing.Point(14, 14);
            this.lblReleasedLoansTitle.Name = "lblReleasedLoansTitle";
            this.lblReleasedLoansTitle.Size = new System.Drawing.Size(91, 20);
            this.lblReleasedLoansTitle.TabIndex = 0;
            this.lblReleasedLoansTitle.Values.Text = "Loans released";
            // 
            // lblReleasedLoanCount
            // 
            this.lblReleasedLoanCount.LabelStyle = Krypton.Toolkit.LabelStyle.BoldPanel;
            this.lblReleasedLoanCount.Location = new System.Drawing.Point(14, 42);
            this.lblReleasedLoanCount.Name = "lblReleasedLoanCount";
            this.lblReleasedLoanCount.Size = new System.Drawing.Size(23, 20);
            this.lblReleasedLoanCount.TabIndex = 1;
            this.lblReleasedLoanCount.Values.Text = "—";
            // 
            // tableBreakdown
            // 
            this.tableBreakdown.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.tableBreakdown.ColumnCount = 1;
            this.tableBreakdown.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableBreakdown.Controls.Add(this.lblBreakdownTitle, 0, 0);
            this.tableBreakdown.Controls.Add(this.lblBreakdownDescription, 0, 1);
            this.tableBreakdown.Controls.Add(this.dgvPaymentMethodBreakdown, 0, 2);
            this.tableBreakdown.Controls.Add(this.lblBreakdownTotal, 0, 3);
            this.tableBreakdown.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableBreakdown.Location = new System.Drawing.Point(0, 260);
            this.tableBreakdown.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.tableBreakdown.Name = "tableBreakdown";
            this.tableBreakdown.Padding = new System.Windows.Forms.Padding(12);
            this.tableBreakdown.RowCount = 4;
            this.tableBreakdown.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tableBreakdown.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableBreakdown.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableBreakdown.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tableBreakdown.Size = new System.Drawing.Size(1083, 298);
            this.tableBreakdown.TabIndex = 3;
            // 
            // lblBreakdownTitle
            // 
            this.lblBreakdownTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBreakdownTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblBreakdownTitle.Location = new System.Drawing.Point(15, 15);
            this.lblBreakdownTitle.Name = "lblBreakdownTitle";
            this.lblBreakdownTitle.Size = new System.Drawing.Size(1053, 30);
            this.lblBreakdownTitle.TabIndex = 0;
            this.lblBreakdownTitle.Values.Text = "Payment method breakdown";
            // 
            // lblBreakdownDescription
            // 
            this.lblBreakdownDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBreakdownDescription.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblBreakdownDescription.Location = new System.Drawing.Point(15, 51);
            this.lblBreakdownDescription.Name = "lblBreakdownDescription";
            this.lblBreakdownDescription.Size = new System.Drawing.Size(1053, 22);
            this.lblBreakdownDescription.TabIndex = 1;
            this.lblBreakdownDescription.Values.Text = "Collections and releases grouped by transaction method.";
            // 
            // dgvPaymentMethodBreakdown
            // 
            this.dgvPaymentMethodBreakdown.AllowUserToAddRows = false;
            this.dgvPaymentMethodBreakdown.AllowUserToDeleteRows = false;
            this.dgvPaymentMethodBreakdown.AllowUserToResizeRows = false;
            this.dgvPaymentMethodBreakdown.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPaymentMethodBreakdown.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvPaymentMethodBreakdown.ColumnHeadersHeight = 36;
            this.dgvPaymentMethodBreakdown.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvPaymentMethodBreakdown.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPaymentMethod,
            this.colCollectionCount,
            this.colCollectionAmount,
            this.colDisbursementCount,
            this.colDisbursementAmount});
            this.dgvPaymentMethodBreakdown.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPaymentMethodBreakdown.Location = new System.Drawing.Point(15, 82);
            this.dgvPaymentMethodBreakdown.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
            this.dgvPaymentMethodBreakdown.MultiSelect = false;
            this.dgvPaymentMethodBreakdown.Name = "dgvPaymentMethodBreakdown";
            this.dgvPaymentMethodBreakdown.ReadOnly = true;
            this.dgvPaymentMethodBreakdown.RowHeadersVisible = false;
            this.dgvPaymentMethodBreakdown.RowTemplate.Height = 32;
            this.dgvPaymentMethodBreakdown.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPaymentMethodBreakdown.Size = new System.Drawing.Size(1053, 165);
            this.dgvPaymentMethodBreakdown.TabIndex = 2;
            // 
            // colPaymentMethod
            // 
            this.colPaymentMethod.FillWeight = 26F;
            this.colPaymentMethod.HeaderText = "Method";
            this.colPaymentMethod.MinimumWidth = 140;
            this.colPaymentMethod.Name = "colPaymentMethod";
            this.colPaymentMethod.ReadOnly = true;
            this.colPaymentMethod.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colPaymentMethod.Width = 241;
            // 
            // colCollectionCount
            // 
            this.colCollectionCount.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colCollectionCount.FillWeight = 15F;
            this.colCollectionCount.HeaderText = "Payments";
            this.colCollectionCount.MinimumWidth = 90;
            this.colCollectionCount.Name = "colCollectionCount";
            this.colCollectionCount.ReadOnly = true;
            this.colCollectionCount.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colCollectionCount.Width = 181;
            // 
            // colCollectionAmount
            // 
            this.colCollectionAmount.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colCollectionAmount.DefaultCellStyle.Format = "\"₱\"#,##0.00";
            this.colCollectionAmount.FillWeight = 22F;
            this.colCollectionAmount.HeaderText = "Collections";
            this.colCollectionAmount.MinimumWidth = 130;
            this.colCollectionAmount.Name = "colCollectionAmount";
            this.colCollectionAmount.ReadOnly = true;
            this.colCollectionAmount.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colCollectionAmount.Width = 223;
            // 
            // colDisbursementCount
            // 
            this.colDisbursementCount.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colDisbursementCount.FillWeight = 15F;
            this.colDisbursementCount.HeaderText = "Loans released";
            this.colDisbursementCount.MinimumWidth = 110;
            this.colDisbursementCount.Name = "colDisbursementCount";
            this.colDisbursementCount.ReadOnly = true;
            this.colDisbursementCount.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colDisbursementCount.Width = 185;
            // 
            // colDisbursementAmount
            // 
            this.colDisbursementAmount.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colDisbursementAmount.DefaultCellStyle.Format = "\"₱\"#,##0.00";
            this.colDisbursementAmount.FillWeight = 22F;
            this.colDisbursementAmount.HeaderText = "Releases";
            this.colDisbursementAmount.MinimumWidth = 130;
            this.colDisbursementAmount.Name = "colDisbursementAmount";
            this.colDisbursementAmount.ReadOnly = true;
            this.colDisbursementAmount.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colDisbursementAmount.Width = 222;
            // 
            // lblBreakdownTotal
            // 
            this.lblBreakdownTotal.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblBreakdownTotal.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblBreakdownTotal.Location = new System.Drawing.Point(884, 258);
            this.lblBreakdownTotal.Name = "lblBreakdownTotal";
            this.lblBreakdownTotal.Size = new System.Drawing.Size(184, 20);
            this.lblBreakdownTotal.TabIndex = 3;
            this.lblBreakdownTotal.Values.Text = "Collections: —    |    Releases: —";
            // 
            // tableReconciliation
            // 
            this.tableReconciliation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.tableReconciliation.ColumnCount = 2;
            this.tableReconciliation.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 65F));
            this.tableReconciliation.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tableReconciliation.Controls.Add(this.lblReconciliationTitle, 0, 0);
            this.tableReconciliation.Controls.Add(this.lblReconciliationDescription, 0, 1);
            this.tableReconciliation.Controls.Add(this.lblOpeningCashTitle, 0, 2);
            this.tableReconciliation.Controls.Add(this.txtOpeningCash, 1, 2);
            this.tableReconciliation.Controls.Add(this.lblCashCollectionsTitle, 0, 3);
            this.tableReconciliation.Controls.Add(this.lblCashCollections, 1, 3);
            this.tableReconciliation.Controls.Add(this.lblCashReleasesTitle, 0, 4);
            this.tableReconciliation.Controls.Add(this.lblCashReleases, 1, 4);
            this.tableReconciliation.Controls.Add(this.lblOtherCashMovementsTitle, 0, 5);
            this.tableReconciliation.Controls.Add(this.txtOtherCashMovements, 1, 5);
            this.tableReconciliation.Controls.Add(this.lblExpectedCashTitle, 0, 6);
            this.tableReconciliation.Controls.Add(this.lblExpectedCash, 1, 6);
            this.tableReconciliation.Controls.Add(this.lblActualCashTitle, 0, 7);
            this.tableReconciliation.Controls.Add(this.txtActualCash, 1, 7);
            this.tableReconciliation.Controls.Add(this.lblVarianceTitle, 0, 8);
            this.tableReconciliation.Controls.Add(this.lblCashVariance, 1, 8);
            this.tableReconciliation.Controls.Add(this.lblReconciliationStatus, 0, 9);
            this.tableReconciliation.Controls.Add(this.btnCalculate, 1, 9);
            this.tableReconciliation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableReconciliation.Location = new System.Drawing.Point(0, 570);
            this.tableReconciliation.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.tableReconciliation.Name = "tableReconciliation";
            this.tableReconciliation.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.tableReconciliation.RowCount = 10;
            this.tableReconciliation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tableReconciliation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableReconciliation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tableReconciliation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tableReconciliation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tableReconciliation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tableReconciliation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.tableReconciliation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tableReconciliation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableReconciliation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableReconciliation.Size = new System.Drawing.Size(1083, 420);
            this.tableReconciliation.TabIndex = 4;
            // 
            // lblReconciliationTitle
            // 
            this.tableReconciliation.SetColumnSpan(this.lblReconciliationTitle, 2);
            this.lblReconciliationTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblReconciliationTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblReconciliationTitle.Location = new System.Drawing.Point(19, 15);
            this.lblReconciliationTitle.Name = "lblReconciliationTitle";
            this.lblReconciliationTitle.Size = new System.Drawing.Size(1045, 28);
            this.lblReconciliationTitle.TabIndex = 0;
            this.lblReconciliationTitle.Values.Text = "Cash reconciliation";
            // 
            // lblReconciliationDescription
            // 
            this.tableReconciliation.SetColumnSpan(this.lblReconciliationDescription, 2);
            this.lblReconciliationDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblReconciliationDescription.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblReconciliationDescription.Location = new System.Drawing.Point(19, 49);
            this.lblReconciliationDescription.Name = "lblReconciliationDescription";
            this.lblReconciliationDescription.Size = new System.Drawing.Size(1045, 22);
            this.lblReconciliationDescription.TabIndex = 1;
            this.lblReconciliationDescription.Values.Text = "Reconcile physical cash separately from electronic transactions.";
            // 
            // lblOpeningCashTitle
            // 
            this.lblOpeningCashTitle.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblOpeningCashTitle.Location = new System.Drawing.Point(19, 85);
            this.lblOpeningCashTitle.Name = "lblOpeningCashTitle";
            this.lblOpeningCashTitle.Size = new System.Drawing.Size(149, 20);
            this.lblOpeningCashTitle.TabIndex = 2;
            this.lblOpeningCashTitle.Values.Text = "Opening cash balance (₱)";
            // 
            // txtOpeningCash
            // 
            this.txtOpeningCash.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtOpeningCash.Enabled = false;
            this.txtOpeningCash.InputControlStyle = Krypton.Toolkit.InputControlStyle.Custom1;
            this.txtOpeningCash.Location = new System.Drawing.Point(702, 77);
            this.txtOpeningCash.Name = "txtOpeningCash";
            this.txtOpeningCash.Size = new System.Drawing.Size(362, 36);
            this.txtOpeningCash.TabIndex = 3;
            this.txtOpeningCash.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblCashCollectionsTitle
            // 
            this.lblCashCollectionsTitle.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblCashCollectionsTitle.Location = new System.Drawing.Point(19, 125);
            this.lblCashCollectionsTitle.Name = "lblCashCollectionsTitle";
            this.lblCashCollectionsTitle.Size = new System.Drawing.Size(98, 20);
            this.lblCashCollectionsTitle.TabIndex = 4;
            this.lblCashCollectionsTitle.Values.Text = "Cash collections";
            // 
            // lblCashCollections
            // 
            this.lblCashCollections.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblCashCollections.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblCashCollections.Location = new System.Drawing.Point(1041, 125);
            this.lblCashCollections.Name = "lblCashCollections";
            this.lblCashCollections.Size = new System.Drawing.Size(23, 20);
            this.lblCashCollections.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.lblCashCollections.TabIndex = 5;
            this.lblCashCollections.Values.Text = "—";
            // 
            // lblCashReleasesTitle
            // 
            this.lblCashReleasesTitle.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblCashReleasesTitle.Location = new System.Drawing.Point(19, 163);
            this.lblCashReleasesTitle.Name = "lblCashReleasesTitle";
            this.lblCashReleasesTitle.Size = new System.Drawing.Size(84, 20);
            this.lblCashReleasesTitle.TabIndex = 6;
            this.lblCashReleasesTitle.Values.Text = "Cash releases";
            // 
            // lblCashReleases
            // 
            this.lblCashReleases.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblCashReleases.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblCashReleases.Location = new System.Drawing.Point(1041, 163);
            this.lblCashReleases.Name = "lblCashReleases";
            this.lblCashReleases.Size = new System.Drawing.Size(23, 20);
            this.lblCashReleases.TabIndex = 7;
            this.lblCashReleases.Values.Text = "—";
            // 
            // lblOtherCashMovementsTitle
            // 
            this.lblOtherCashMovementsTitle.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblOtherCashMovementsTitle.Location = new System.Drawing.Point(19, 203);
            this.lblOtherCashMovementsTitle.Name = "lblOtherCashMovementsTitle";
            this.lblOtherCashMovementsTitle.Size = new System.Drawing.Size(204, 20);
            this.lblOtherCashMovementsTitle.TabIndex = 8;
            this.lblOtherCashMovementsTitle.Values.Text = "Other net cash movements (₱, +/−)";
            // 
            // txtOtherCashMovements
            // 
            this.txtOtherCashMovements.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtOtherCashMovements.Enabled = false;
            this.txtOtherCashMovements.InputControlStyle = Krypton.Toolkit.InputControlStyle.Custom1;
            this.txtOtherCashMovements.Location = new System.Drawing.Point(702, 195);
            this.txtOtherCashMovements.Name = "txtOtherCashMovements";
            this.txtOtherCashMovements.Size = new System.Drawing.Size(362, 36);
            this.txtOtherCashMovements.TabIndex = 4;
            this.txtOtherCashMovements.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblExpectedCashTitle
            // 
            this.lblExpectedCashTitle.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblExpectedCashTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblExpectedCashTitle.Location = new System.Drawing.Point(19, 247);
            this.lblExpectedCashTitle.Name = "lblExpectedCashTitle";
            this.lblExpectedCashTitle.Size = new System.Drawing.Size(136, 20);
            this.lblExpectedCashTitle.TabIndex = 9;
            this.lblExpectedCashTitle.Values.Text = "Expected cash on hand";
            // 
            // lblExpectedCash
            // 
            this.lblExpectedCash.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblExpectedCash.LabelStyle = Krypton.Toolkit.LabelStyle.BoldPanel;
            this.lblExpectedCash.Location = new System.Drawing.Point(1041, 247);
            this.lblExpectedCash.Name = "lblExpectedCash";
            this.lblExpectedCash.Size = new System.Drawing.Size(23, 20);
            this.lblExpectedCash.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(120)))), ((int)(((byte)(87)))));
            this.lblExpectedCash.TabIndex = 10;
            this.lblExpectedCash.Values.Text = "—";
            // 
            // lblActualCashTitle
            // 
            this.lblActualCashTitle.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblActualCashTitle.Location = new System.Drawing.Point(19, 291);
            this.lblActualCashTitle.Name = "lblActualCashTitle";
            this.lblActualCashTitle.Size = new System.Drawing.Size(139, 20);
            this.lblActualCashTitle.TabIndex = 11;
            this.lblActualCashTitle.Values.Text = "Actual cash counted (₱)";
            // 
            // txtActualCash
            // 
            this.txtActualCash.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtActualCash.Enabled = false;
            this.txtActualCash.InputControlStyle = Krypton.Toolkit.InputControlStyle.Custom1;
            this.txtActualCash.Location = new System.Drawing.Point(702, 283);
            this.txtActualCash.Name = "txtActualCash";
            this.txtActualCash.Size = new System.Drawing.Size(362, 36);
            this.txtActualCash.TabIndex = 5;
            this.txtActualCash.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblVarianceTitle
            // 
            this.lblVarianceTitle.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblVarianceTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblVarianceTitle.Location = new System.Drawing.Point(19, 332);
            this.lblVarianceTitle.Name = "lblVarianceTitle";
            this.lblVarianceTitle.Size = new System.Drawing.Size(85, 20);
            this.lblVarianceTitle.TabIndex = 12;
            this.lblVarianceTitle.Values.Text = "Cash variance";
            // 
            // lblCashVariance
            // 
            this.lblCashVariance.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblCashVariance.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblCashVariance.Location = new System.Drawing.Point(1041, 332);
            this.lblCashVariance.Name = "lblCashVariance";
            this.lblCashVariance.Size = new System.Drawing.Size(23, 20);
            this.lblCashVariance.TabIndex = 13;
            this.lblCashVariance.Values.Text = "—";
            // 
            // lblReconciliationStatus
            // 
            this.lblReconciliationStatus.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblReconciliationStatus.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblReconciliationStatus.Location = new System.Drawing.Point(19, 375);
            this.lblReconciliationStatus.Name = "lblReconciliationStatus";
            this.lblReconciliationStatus.Size = new System.Drawing.Size(248, 20);
            this.lblReconciliationStatus.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(161)))), ((int)(((byte)(98)))), ((int)(((byte)(7)))));
            this.lblReconciliationStatus.TabIndex = 14;
            this.lblReconciliationStatus.Values.Text = "Cash reconciliation has not been calculated.";
            // 
            // btnCalculate
            // 
            this.btnCalculate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCalculate.ButtonStyle = Krypton.Toolkit.ButtonStyle.Alternate;
            this.btnCalculate.Enabled = false;
            this.btnCalculate.Location = new System.Drawing.Point(702, 367);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(362, 36);
            this.btnCalculate.TabIndex = 6;
            this.btnCalculate.Values.Text = "Calculate Variance";
            // 
            // tableActions
            // 
            this.tableActions.ColumnCount = 3;
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 185F));
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 165F));
            this.tableActions.Controls.Add(this.lblReportNotice, 0, 0);
            this.tableActions.Controls.Add(this.btnViewTransactions, 1, 0);
            this.tableActions.Controls.Add(this.btnPrintReport, 2, 0);
            this.tableActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableActions.Location = new System.Drawing.Point(0, 1002);
            this.tableActions.Margin = new System.Windows.Forms.Padding(0);
            this.tableActions.Name = "tableActions";
            this.tableActions.RowCount = 1;
            this.tableActions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableActions.Size = new System.Drawing.Size(1083, 60);
            this.tableActions.TabIndex = 5;
            // 
            // lblReportNotice
            // 
            this.lblReportNotice.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblReportNotice.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblReportNotice.Location = new System.Drawing.Point(3, 20);
            this.lblReportNotice.Name = "lblReportNotice";
            this.lblReportNotice.Size = new System.Drawing.Size(225, 20);
            this.lblReportNotice.TabIndex = 0;
            this.lblReportNotice.Values.Text = "Generate a report for the selected date.";
            // 
            // btnViewTransactions
            // 
            this.btnViewTransactions.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnViewTransactions.ButtonStyle = Krypton.Toolkit.ButtonStyle.Alternate;
            this.btnViewTransactions.Enabled = false;
            this.btnViewTransactions.Location = new System.Drawing.Point(736, 11);
            this.btnViewTransactions.Name = "btnViewTransactions";
            this.btnViewTransactions.Size = new System.Drawing.Size(179, 38);
            this.btnViewTransactions.TabIndex = 7;
            this.btnViewTransactions.Values.Text = "View Transactions";
            // 
            // btnPrintReport
            // 
            this.btnPrintReport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPrintReport.Enabled = false;
            this.btnPrintReport.Location = new System.Drawing.Point(921, 11);
            this.btnPrintReport.Name = "btnPrintReport";
            this.btnPrintReport.Size = new System.Drawing.Size(159, 38);
            this.btnPrintReport.TabIndex = 8;
            this.btnPrintReport.Values.Text = "Print Report";
            // 
            // CashierDailyReportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(247)))), ((int)(((byte)(244)))));
            this.ClientSize = new System.Drawing.Size(1148, 749);
            this.Controls.Add(this.panelBackground);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "CashierDailyReportForm";
            this.Text = "Daily Cashier Report";
            this.panelBackground.ResumeLayout(false);
            this.tableMain.ResumeLayout(false);
            this.tableHeader.ResumeLayout(false);
            this.tableHeader.PerformLayout();
            this.tableFilters.ResumeLayout(false);
            this.tableFilters.PerformLayout();
            this.tableSummary.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.cardCollections)).EndInit();
            this.cardCollections.ResumeLayout(false);
            this.cardCollections.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cardDisbursements)).EndInit();
            this.cardDisbursements.ResumeLayout(false);
            this.cardDisbursements.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cardPayments)).EndInit();
            this.cardPayments.ResumeLayout(false);
            this.cardPayments.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cardReleasedLoans)).EndInit();
            this.cardReleasedLoans.ResumeLayout(false);
            this.cardReleasedLoans.PerformLayout();
            this.tableBreakdown.ResumeLayout(false);
            this.tableBreakdown.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPaymentMethodBreakdown)).EndInit();
            this.tableReconciliation.ResumeLayout(false);
            this.tableReconciliation.PerformLayout();
            this.tableActions.ResumeLayout(false);
            this.tableActions.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Panel panelBackground;
        private TableLayoutPanel tableMain;

        // Header
        private TableLayoutPanel tableHeader;
        private KryptonLabel lblDescription;

        // Report filters
        private TableLayoutPanel tableFilters;
        private KryptonLabel lblCashier;
        private KryptonLabel lblReportDate;
        private LendingSystem.Controls.AppDateTimePicker dtpReportDate;
        private KryptonButton btnGenerateReport;

        // Summary cards
        private TableLayoutPanel tableSummary;

        private KryptonPanel cardCollections;
        private KryptonPanel cardDisbursements;
        private KryptonPanel cardPayments;
        private KryptonPanel cardReleasedLoans;

        private KryptonLabel lblCollectionsTitle;
        private KryptonLabel lblDisbursementsTitle;
        private KryptonLabel lblPaymentsTitle;
        private KryptonLabel lblReleasedLoansTitle;

        private KryptonLabel lblTotalCollections;
        private KryptonLabel lblTotalDisbursements;
        private KryptonLabel lblPaymentCount;
        private KryptonLabel lblReleasedLoanCount;

        // Payment method breakdown
        private TableLayoutPanel tableBreakdown;
        private KryptonLabel lblBreakdownTitle;
        private KryptonLabel lblBreakdownDescription;
        private KryptonDataGridView dgvPaymentMethodBreakdown;
        private KryptonLabel lblBreakdownTotal;

        // Cash reconciliation
        private TableLayoutPanel tableReconciliation;

        private KryptonLabel lblReconciliationTitle;
        private KryptonLabel lblReconciliationDescription;

        private KryptonLabel lblOpeningCashTitle;
        private AppTextBox txtOpeningCash;

        private KryptonLabel lblCashCollectionsTitle;
        private KryptonLabel lblCashCollections;

        private KryptonLabel lblCashReleasesTitle;
        private KryptonLabel lblCashReleases;

        private KryptonLabel lblOtherCashMovementsTitle;
        private AppTextBox txtOtherCashMovements;

        private KryptonLabel lblExpectedCashTitle;
        private KryptonLabel lblExpectedCash;

        private KryptonLabel lblActualCashTitle;
        private AppTextBox txtActualCash;

        private KryptonLabel lblVarianceTitle;
        private KryptonLabel lblCashVariance;

        private KryptonLabel lblReconciliationStatus;
        private KryptonButton btnCalculate;

        // Footer
        private TableLayoutPanel tableActions;

        private KryptonLabel lblReportNotice;
        private KryptonButton btnViewTransactions;
        private KryptonButton btnPrintReport;

        private KryptonDataGridViewTextBoxColumn colPaymentMethod;
        private KryptonDataGridViewTextBoxColumn colCollectionCount;
        private KryptonDataGridViewTextBoxColumn colCollectionAmount;
        private KryptonDataGridViewTextBoxColumn colDisbursementCount;
        private KryptonDataGridViewTextBoxColumn colDisbursementAmount;
    }
}

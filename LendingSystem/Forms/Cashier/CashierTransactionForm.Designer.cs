
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;
using LendingSystem.Controls;
using LendingSystem.Theme;

namespace LendingSystem.Forms.Cashier
{
    partial class CashierTransactionForm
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
            this.btnRefresh = new Krypton.Toolkit.KryptonButton();
            this.tableSummary = new System.Windows.Forms.TableLayoutPanel();
            this.cardTransactions = new Krypton.Toolkit.KryptonPanel();
            this.lblTransactionsTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblTotalTransactions = new Krypton.Toolkit.KryptonLabel();
            this.cardCollections = new Krypton.Toolkit.KryptonPanel();
            this.lblCollectionsTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblTotalCollections = new Krypton.Toolkit.KryptonLabel();
            this.cardDisbursements = new Krypton.Toolkit.KryptonPanel();
            this.lblDisbursementsTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblTotalDisbursements = new Krypton.Toolkit.KryptonLabel();
            this.tableTabs = new System.Windows.Forms.TableLayoutPanel();
            this.btnAllTransactionsTab = new Krypton.Toolkit.KryptonCheckButton();
            this.btnCollectionsTab = new Krypton.Toolkit.KryptonCheckButton();
            this.btnDisbursementsTab = new Krypton.Toolkit.KryptonCheckButton();
            this.panelRecords = new Krypton.Toolkit.KryptonPanel();
            this.tableRecords = new System.Windows.Forms.TableLayoutPanel();
            this.tableDateFilters = new System.Windows.Forms.TableLayoutPanel();
            this.lblFromDate = new Krypton.Toolkit.KryptonLabel();
            this.dtpFromDate = new LendingSystem.Controls.AppDateTimePicker();
            this.lblToDate = new Krypton.Toolkit.KryptonLabel();
            this.dtpToDate = new LendingSystem.Controls.AppDateTimePicker();
            this.btnToday = new Krypton.Toolkit.KryptonButton();
            this.tableSearchFilters = new System.Windows.Forms.TableLayoutPanel();
            this.lblSearch = new Krypton.Toolkit.KryptonLabel();
            this.txtSearch = new LendingSystem.Controls.AppTextBox();
            this.cmbPaymentMethod = new LendingSystem.Controls.AppComboBox();
            this.btnApplyFilters = new Krypton.Toolkit.KryptonButton();
            this.btnClearFilters = new Krypton.Toolkit.KryptonButton();
            this.dgvTransactions = new Krypton.Toolkit.KryptonDataGridView();
            this.colTransactionId = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.colTransactionDate = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.colReferenceNumber = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.colLoanId = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.colCustomerName = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.colTransactionType = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.colPaymentMethod = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.colAmount = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.colProcessedBy = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.lblRecordCount = new Krypton.Toolkit.KryptonLabel();
            this.tableActions = new System.Windows.Forms.TableLayoutPanel();
            this.lblSelectedTransaction = new Krypton.Toolkit.KryptonLabel();
            this.btnClearSelection = new Krypton.Toolkit.KryptonButton();
            this.btnReprint = new Krypton.Toolkit.KryptonButton();
            this.btnViewDetails = new Krypton.Toolkit.KryptonButton();
            this.panelBackground.SuspendLayout();
            this.tableMain.SuspendLayout();
            this.tableHeader.SuspendLayout();
            this.tableSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cardTransactions)).BeginInit();
            this.cardTransactions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cardCollections)).BeginInit();
            this.cardCollections.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cardDisbursements)).BeginInit();
            this.cardDisbursements.SuspendLayout();
            this.tableTabs.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelRecords)).BeginInit();
            this.panelRecords.SuspendLayout();
            this.tableRecords.SuspendLayout();
            this.tableDateFilters.SuspendLayout();
            this.tableSearchFilters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbPaymentMethod)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransactions)).BeginInit();
            this.tableActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelBackground
            // 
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
            this.tableMain.Controls.Add(this.tableSummary, 0, 1);
            this.tableMain.Controls.Add(this.tableTabs, 0, 2);
            this.tableMain.Controls.Add(this.panelRecords, 0, 3);
            this.tableMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableMain.Location = new System.Drawing.Point(24, 24);
            this.tableMain.Margin = new System.Windows.Forms.Padding(0);
            this.tableMain.Name = "tableMain";
            this.tableMain.RowCount = 4;
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 112F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableMain.Size = new System.Drawing.Size(1100, 701);
            this.tableMain.TabIndex = 0;
            // 
            // tableHeader
            // 
            this.tableHeader.ColumnCount = 2;
            this.tableHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tableHeader.Controls.Add(this.lblDescription, 0, 0);
            this.tableHeader.Controls.Add(this.btnRefresh, 1, 0);
            this.tableHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableHeader.Location = new System.Drawing.Point(0, 0);
            this.tableHeader.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.tableHeader.Name = "tableHeader";
            this.tableHeader.RowCount = 1;
            this.tableHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableHeader.Size = new System.Drawing.Size(1100, 44);
            this.tableHeader.TabIndex = 0;
            // 
            // 
            // lblDescription
            // 
            this.lblDescription.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblDescription.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblDescription.Location = new System.Drawing.Point(3, 12);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(289, 20);
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Values.Text = "Review your payment collections and loan releases.";
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.ButtonStyle = Krypton.Toolkit.ButtonStyle.Alternate;
            this.btnRefresh.Location = new System.Drawing.Point(983, 3);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(114, 38);
            this.btnRefresh.TabIndex = 0;
            this.btnRefresh.Values.Text = "Refresh";
            // 
            // tableSummary
            // 
            this.tableSummary.ColumnCount = 3;
            this.tableSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tableSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tableSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
            this.tableSummary.Controls.Add(this.cardTransactions, 0, 0);
            this.tableSummary.Controls.Add(this.cardCollections, 1, 0);
            this.tableSummary.Controls.Add(this.cardDisbursements, 2, 0);
            this.tableSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableSummary.Location = new System.Drawing.Point(0, 76);
            this.tableSummary.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.tableSummary.Name = "tableSummary";
            this.tableSummary.RowCount = 1;
            this.tableSummary.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableSummary.Size = new System.Drawing.Size(1100, 100);
            this.tableSummary.TabIndex = 1;
            // 
            // cardTransactions
            // 
            this.cardTransactions.Controls.Add(this.lblTransactionsTitle);
            this.cardTransactions.Controls.Add(this.lblTotalTransactions);
            this.cardTransactions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardTransactions.Location = new System.Drawing.Point(0, 0);
            this.cardTransactions.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.cardTransactions.Name = "cardTransactions";
            this.cardTransactions.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.cardTransactions.Size = new System.Drawing.Size(358, 100);
            this.cardTransactions.TabIndex = 0;
            // 
            // lblTransactionsTitle
            // 
            this.lblTransactionsTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblTransactionsTitle.Location = new System.Drawing.Point(16, 14);
            this.lblTransactionsTitle.Name = "lblTransactionsTitle";
            this.lblTransactionsTitle.Size = new System.Drawing.Size(107, 20);
            this.lblTransactionsTitle.TabIndex = 0;
            this.lblTransactionsTitle.Values.Text = "Total transactions";
            // 
            // lblTotalTransactions
            // 
            this.lblTotalTransactions.LabelStyle = Krypton.Toolkit.LabelStyle.BoldPanel;
            this.lblTotalTransactions.Location = new System.Drawing.Point(16, 42);
            this.lblTotalTransactions.Name = "lblTotalTransactions";
            this.lblTotalTransactions.Size = new System.Drawing.Size(23, 20);
            this.lblTotalTransactions.TabIndex = 1;
            this.lblTotalTransactions.Values.Text = "—";
            // 
            // cardCollections
            // 
            this.cardCollections.Controls.Add(this.lblCollectionsTitle);
            this.cardCollections.Controls.Add(this.lblTotalCollections);
            this.cardCollections.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardCollections.Location = new System.Drawing.Point(370, 0);
            this.cardCollections.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.cardCollections.Name = "cardCollections";
            this.cardCollections.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.cardCollections.Size = new System.Drawing.Size(358, 100);
            this.cardCollections.TabIndex = 1;
            // 
            // lblCollectionsTitle
            // 
            this.lblCollectionsTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblCollectionsTitle.Location = new System.Drawing.Point(16, 14);
            this.lblCollectionsTitle.Name = "lblCollectionsTitle";
            this.lblCollectionsTitle.Size = new System.Drawing.Size(99, 20);
            this.lblCollectionsTitle.TabIndex = 0;
            this.lblCollectionsTitle.Values.Text = "Total collections";
            // 
            // lblTotalCollections
            // 
            this.lblTotalCollections.LabelStyle = Krypton.Toolkit.LabelStyle.BoldPanel;
            this.lblTotalCollections.Location = new System.Drawing.Point(16, 42);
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
            this.cardDisbursements.Location = new System.Drawing.Point(740, 0);
            this.cardDisbursements.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.cardDisbursements.Name = "cardDisbursements";
            this.cardDisbursements.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.cardDisbursements.Size = new System.Drawing.Size(360, 100);
            this.cardDisbursements.TabIndex = 2;
            // 
            // lblDisbursementsTitle
            // 
            this.lblDisbursementsTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblDisbursementsTitle.Location = new System.Drawing.Point(16, 14);
            this.lblDisbursementsTitle.Name = "lblDisbursementsTitle";
            this.lblDisbursementsTitle.Size = new System.Drawing.Size(85, 20);
            this.lblDisbursementsTitle.TabIndex = 0;
            this.lblDisbursementsTitle.Values.Text = "Total releases";
            // 
            // lblTotalDisbursements
            // 
            this.lblTotalDisbursements.LabelStyle = Krypton.Toolkit.LabelStyle.BoldPanel;
            this.lblTotalDisbursements.Location = new System.Drawing.Point(16, 42);
            this.lblTotalDisbursements.Name = "lblTotalDisbursements";
            this.lblTotalDisbursements.Size = new System.Drawing.Size(23, 20);
            this.lblTotalDisbursements.TabIndex = 1;
            this.lblTotalDisbursements.Values.Text = "—";
            // 
            // tableTabs
            // 
            this.tableTabs.ColumnCount = 3;
            this.tableTabs.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tableTabs.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tableTabs.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
            this.tableTabs.Controls.Add(this.btnAllTransactionsTab, 0, 0);
            this.tableTabs.Controls.Add(this.btnCollectionsTab, 1, 0);
            this.tableTabs.Controls.Add(this.btnDisbursementsTab, 2, 0);
            this.tableTabs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableTabs.Location = new System.Drawing.Point(0, 188);
            this.tableTabs.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.tableTabs.Name = "tableTabs";
            this.tableTabs.RowCount = 1;
            this.tableTabs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableTabs.Size = new System.Drawing.Size(1100, 46);
            this.tableTabs.TabIndex = 2;
            // 
            // btnAllTransactionsTab
            // 
            this.btnAllTransactionsTab.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom3;
            this.btnAllTransactionsTab.Checked = true;
            this.btnAllTransactionsTab.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAllTransactionsTab.Location = new System.Drawing.Point(0, 0);
            this.btnAllTransactionsTab.Margin = new System.Windows.Forms.Padding(0);
            this.btnAllTransactionsTab.Name = "btnAllTransactionsTab";
            this.btnAllTransactionsTab.Size = new System.Drawing.Size(366, 46);
            this.btnAllTransactionsTab.TabIndex = 1;
            this.btnAllTransactionsTab.Values.Text = "All Transactions";
            // 
            // btnCollectionsTab
            // 
            this.btnCollectionsTab.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom3;
            this.btnCollectionsTab.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCollectionsTab.Location = new System.Drawing.Point(366, 0);
            this.btnCollectionsTab.Margin = new System.Windows.Forms.Padding(0);
            this.btnCollectionsTab.Name = "btnCollectionsTab";
            this.btnCollectionsTab.Size = new System.Drawing.Size(366, 46);
            this.btnCollectionsTab.TabIndex = 2;
            this.btnCollectionsTab.Values.Text = "Collections";
            // 
            // btnDisbursementsTab
            // 
            this.btnDisbursementsTab.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom3;
            this.btnDisbursementsTab.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDisbursementsTab.Location = new System.Drawing.Point(732, 0);
            this.btnDisbursementsTab.Margin = new System.Windows.Forms.Padding(0);
            this.btnDisbursementsTab.Name = "btnDisbursementsTab";
            this.btnDisbursementsTab.Size = new System.Drawing.Size(368, 46);
            this.btnDisbursementsTab.TabIndex = 3;
            this.btnDisbursementsTab.Values.Text = "Disbursements";
            // 
            // panelRecords
            // 
            this.panelRecords.Controls.Add(this.tableRecords);
            this.panelRecords.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRecords.Location = new System.Drawing.Point(0, 246);
            this.panelRecords.Margin = new System.Windows.Forms.Padding(0);
            this.panelRecords.Name = "panelRecords";
            this.panelRecords.Padding = new System.Windows.Forms.Padding(12);
            this.panelRecords.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.panelRecords.Size = new System.Drawing.Size(1100, 455);
            this.panelRecords.TabIndex = 3;
            // 
            // tableRecords
            // 
            this.tableRecords.ColumnCount = 1;
            this.tableRecords.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableRecords.Controls.Add(this.tableDateFilters, 0, 0);
            this.tableRecords.Controls.Add(this.tableSearchFilters, 0, 1);
            this.tableRecords.Controls.Add(this.dgvTransactions, 0, 2);
            this.tableRecords.Controls.Add(this.lblRecordCount, 0, 3);
            this.tableRecords.Controls.Add(this.tableActions, 0, 4);
            this.tableRecords.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableRecords.Location = new System.Drawing.Point(12, 12);
            this.tableRecords.Margin = new System.Windows.Forms.Padding(0);
            this.tableRecords.Name = "tableRecords";
            this.tableRecords.RowCount = 5;
            this.tableRecords.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.tableRecords.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.tableRecords.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableRecords.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableRecords.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.tableRecords.Size = new System.Drawing.Size(1076, 431);
            this.tableRecords.TabIndex = 0;
            // 
            // tableDateFilters
            // 
            this.tableDateFilters.ColumnCount = 6;
            this.tableDateFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 85F));
            this.tableDateFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 190F));
            this.tableDateFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 75F));
            this.tableDateFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 190F));
            this.tableDateFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tableDateFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableDateFilters.Controls.Add(this.lblFromDate, 0, 0);
            this.tableDateFilters.Controls.Add(this.dtpFromDate, 1, 0);
            this.tableDateFilters.Controls.Add(this.lblToDate, 2, 0);
            this.tableDateFilters.Controls.Add(this.dtpToDate, 3, 0);
            this.tableDateFilters.Controls.Add(this.btnToday, 4, 0);
            this.tableDateFilters.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableDateFilters.Location = new System.Drawing.Point(0, 0);
            this.tableDateFilters.Margin = new System.Windows.Forms.Padding(0);
            this.tableDateFilters.Name = "tableDateFilters";
            this.tableDateFilters.RowCount = 1;
            this.tableDateFilters.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableDateFilters.Size = new System.Drawing.Size(1076, 52);
            this.tableDateFilters.TabIndex = 0;
            // 
            // lblFromDate
            // 
            this.lblFromDate.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblFromDate.Location = new System.Drawing.Point(3, 16);
            this.lblFromDate.Name = "lblFromDate";
            this.lblFromDate.Size = new System.Drawing.Size(66, 20);
            this.lblFromDate.TabIndex = 0;
            this.lblFromDate.Values.Text = "From date";
            // 
            // dtpFromDate
            // 
            this.dtpFromDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpFromDate.CustomFormat = "MMM dd, yyyy";
            this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFromDate.Location = new System.Drawing.Point(88, 15);
            this.dtpFromDate.Margin = new System.Windows.Forms.Padding(3, 3, 12, 3);
            this.dtpFromDate.Name = "dtpFromDate";
            this.dtpFromDate.Size = new System.Drawing.Size(175, 21);
            this.dtpFromDate.TabIndex = 4;
            // 
            // lblToDate
            // 
            this.lblToDate.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblToDate.Location = new System.Drawing.Point(278, 16);
            this.lblToDate.Name = "lblToDate";
            this.lblToDate.Size = new System.Drawing.Size(52, 20);
            this.lblToDate.TabIndex = 5;
            this.lblToDate.Values.Text = "To date";
            // 
            // dtpToDate
            // 
            this.dtpToDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpToDate.CustomFormat = "MMM dd, yyyy";
            this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpToDate.Location = new System.Drawing.Point(353, 15);
            this.dtpToDate.Margin = new System.Windows.Forms.Padding(3, 3, 12, 3);
            this.dtpToDate.Name = "dtpToDate";
            this.dtpToDate.Size = new System.Drawing.Size(175, 21);
            this.dtpToDate.TabIndex = 5;
            // 
            // btnToday
            // 
            this.btnToday.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnToday.ButtonStyle = Krypton.Toolkit.ButtonStyle.Alternate;
            this.btnToday.Location = new System.Drawing.Point(543, 8);
            this.btnToday.Name = "btnToday";
            this.btnToday.Size = new System.Drawing.Size(94, 36);
            this.btnToday.TabIndex = 6;
            this.btnToday.Values.Text = "Today";
            // 
            // tableSearchFilters
            // 
            this.tableSearchFilters.ColumnCount = 5;
            this.tableSearchFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 65F));
            this.tableSearchFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableSearchFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 175F));
            this.tableSearchFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 135F));
            this.tableSearchFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 115F));
            this.tableSearchFilters.Controls.Add(this.lblSearch, 0, 0);
            this.tableSearchFilters.Controls.Add(this.txtSearch, 1, 0);
            this.tableSearchFilters.Controls.Add(this.cmbPaymentMethod, 2, 0);
            this.tableSearchFilters.Controls.Add(this.btnApplyFilters, 3, 0);
            this.tableSearchFilters.Controls.Add(this.btnClearFilters, 4, 0);
            this.tableSearchFilters.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableSearchFilters.Location = new System.Drawing.Point(0, 52);
            this.tableSearchFilters.Margin = new System.Windows.Forms.Padding(0);
            this.tableSearchFilters.Name = "tableSearchFilters";
            this.tableSearchFilters.RowCount = 1;
            this.tableSearchFilters.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableSearchFilters.Size = new System.Drawing.Size(1076, 52);
            this.tableSearchFilters.TabIndex = 1;
            // 
            // lblSearch
            // 
            this.lblSearch.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblSearch.Location = new System.Drawing.Point(3, 16);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(47, 20);
            this.lblSearch.TabIndex = 0;
            this.lblSearch.Values.Text = "Search";
            // 
            // txtSearch
            // 
            this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearch.InputControlStyle = Krypton.Toolkit.InputControlStyle.Custom1;
            this.txtSearch.Location = new System.Drawing.Point(68, 8);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(3, 3, 12, 3);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(571, 36);
            this.txtSearch.TabIndex = 7;
            // 
            // cmbPaymentMethod
            // 
            this.cmbPaymentMethod.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbPaymentMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPaymentMethod.InputControlStyle = Krypton.Toolkit.InputControlStyle.Custom1;
            this.cmbPaymentMethod.Items.AddRange(new object[] {
            "All Methods"});
            this.cmbPaymentMethod.Location = new System.Drawing.Point(654, 15);
            this.cmbPaymentMethod.Margin = new System.Windows.Forms.Padding(3, 3, 8, 3);
            this.cmbPaymentMethod.Name = "cmbPaymentMethod";
            this.cmbPaymentMethod.Size = new System.Drawing.Size(164, 22);
            this.cmbPaymentMethod.TabIndex = 8;
            this.cmbPaymentMethod.Text = "All Methods";
            // 
            // btnApplyFilters
            // 
            this.btnApplyFilters.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnApplyFilters.Location = new System.Drawing.Point(829, 7);
            this.btnApplyFilters.Name = "btnApplyFilters";
            this.btnApplyFilters.Size = new System.Drawing.Size(129, 38);
            this.btnApplyFilters.TabIndex = 9;
            this.btnApplyFilters.Values.Text = "Apply Filters";
            // 
            // btnClearFilters
            // 
            this.btnClearFilters.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClearFilters.ButtonStyle = Krypton.Toolkit.ButtonStyle.Alternate;
            this.btnClearFilters.Location = new System.Drawing.Point(964, 7);
            this.btnClearFilters.Name = "btnClearFilters";
            this.btnClearFilters.Size = new System.Drawing.Size(109, 38);
            this.btnClearFilters.TabIndex = 10;
            this.btnClearFilters.Values.Text = "Clear Filters";
            // 
            // dgvTransactions
            // 
            this.dgvTransactions.AllowUserToAddRows = false;
            this.dgvTransactions.AllowUserToDeleteRows = false;
            this.dgvTransactions.AllowUserToResizeRows = false;
            this.dgvTransactions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTransactions.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvTransactions.ColumnHeadersHeight = 40;
            this.dgvTransactions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvTransactions.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTransactionId,
            this.colTransactionDate,
            this.colReferenceNumber,
            this.colLoanId,
            this.colCustomerName,
            this.colTransactionType,
            this.colPaymentMethod,
            this.colAmount,
            this.colProcessedBy});
            this.dgvTransactions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTransactions.Location = new System.Drawing.Point(3, 112);
            this.dgvTransactions.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this.dgvTransactions.MultiSelect = false;
            this.dgvTransactions.Name = "dgvTransactions";
            this.dgvTransactions.ReadOnly = true;
            this.dgvTransactions.RowHeadersVisible = false;
            this.dgvTransactions.RowTemplate.Height = 38;
            this.dgvTransactions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTransactions.Size = new System.Drawing.Size(1070, 234);
            this.dgvTransactions.TabIndex = 11;
            // 
            // colTransactionId
            // 
            this.colTransactionId.HeaderText = "Transaction ID";
            this.colTransactionId.Name = "colTransactionId";
            this.colTransactionId.ReadOnly = true;
            this.colTransactionId.Visible = false;
            this.colTransactionId.Width = 100;
            // 
            // colTransactionDate
            // 
            this.colTransactionDate.DefaultCellStyle.Format = "MMM dd, yyyy hh:mm tt";
            this.colTransactionDate.FillWeight = 19F;
            this.colTransactionDate.HeaderText = "Date and time";
            this.colTransactionDate.MinimumWidth = 145;
            this.colTransactionDate.Name = "colTransactionDate";
            this.colTransactionDate.ReadOnly = true;
            this.colTransactionDate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colTransactionDate.Width = 187;
            // 
            // colReferenceNumber
            // 
            this.colReferenceNumber.DefaultCellStyle.NullValue = "—";
            this.colReferenceNumber.FillWeight = 13F;
            this.colReferenceNumber.HeaderText = "Reference";
            this.colReferenceNumber.MinimumWidth = 100;
            this.colReferenceNumber.Name = "colReferenceNumber";
            this.colReferenceNumber.ReadOnly = true;
            this.colReferenceNumber.Width = 143;
            // 
            // colLoanId
            // 
            this.colLoanId.FillWeight = 8F;
            this.colLoanId.HeaderText = "Loan ID";
            this.colLoanId.MinimumWidth = 65;
            this.colLoanId.Name = "colLoanId";
            this.colLoanId.ReadOnly = true;
            this.colLoanId.Width = 105;
            // 
            // colCustomerName
            // 
            this.colCustomerName.FillWeight = 20F;
            this.colCustomerName.HeaderText = "Borrower";
            this.colCustomerName.MinimumWidth = 135;
            this.colCustomerName.Name = "colCustomerName";
            this.colCustomerName.ReadOnly = true;
            this.colCustomerName.Width = 183;
            // 
            // colTransactionType
            // 
            this.colTransactionType.FillWeight = 15F;
            this.colTransactionType.HeaderText = "Type";
            this.colTransactionType.MinimumWidth = 115;
            this.colTransactionType.Name = "colTransactionType";
            this.colTransactionType.ReadOnly = true;
            this.colTransactionType.Width = 157;
            // 
            // colPaymentMethod
            // 
            this.colPaymentMethod.FillWeight = 12F;
            this.colPaymentMethod.HeaderText = "Method";
            this.colPaymentMethod.MinimumWidth = 105;
            this.colPaymentMethod.Name = "colPaymentMethod";
            this.colPaymentMethod.ReadOnly = true;
            this.colPaymentMethod.Width = 142;
            // 
            // colAmount
            // 
            this.colAmount.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colAmount.DefaultCellStyle.Format = "+\"₱\"#,##0.00;-\"₱\"#,##0.00;\"₱\"0.00";
            this.colAmount.FillWeight = 13F;
            this.colAmount.HeaderText = "Amount";
            this.colAmount.MinimumWidth = 115;
            this.colAmount.Name = "colAmount";
            this.colAmount.ReadOnly = true;
            this.colAmount.Width = 152;
            // 
            // colProcessedBy
            // 
            this.colProcessedBy.HeaderText = "Processed by";
            this.colProcessedBy.Name = "colProcessedBy";
            this.colProcessedBy.ReadOnly = true;
            this.colProcessedBy.Visible = false;
            this.colProcessedBy.Width = 100;
            // 
            // lblRecordCount
            // 
            this.lblRecordCount.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblRecordCount.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblRecordCount.Location = new System.Drawing.Point(3, 354);
            this.lblRecordCount.Name = "lblRecordCount";
            this.lblRecordCount.Size = new System.Drawing.Size(144, 20);
            this.lblRecordCount.TabIndex = 12;
            this.lblRecordCount.Values.Text = "Transactions not loaded.";
            // 
            // tableActions
            // 
            this.tableActions.ColumnCount = 4;
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 135F));
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 175F));
            this.tableActions.Controls.Add(this.lblSelectedTransaction, 0, 0);
            this.tableActions.Controls.Add(this.btnClearSelection, 1, 0);
            this.tableActions.Controls.Add(this.btnReprint, 2, 0);
            this.tableActions.Controls.Add(this.btnViewDetails, 3, 0);
            this.tableActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableActions.Location = new System.Drawing.Point(0, 379);
            this.tableActions.Margin = new System.Windows.Forms.Padding(0);
            this.tableActions.Name = "tableActions";
            this.tableActions.RowCount = 1;
            this.tableActions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableActions.Size = new System.Drawing.Size(1076, 52);
            this.tableActions.TabIndex = 13;
            // 
            // lblSelectedTransaction
            // 
            this.lblSelectedTransaction.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblSelectedTransaction.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblSelectedTransaction.Location = new System.Drawing.Point(3, 16);
            this.lblSelectedTransaction.Name = "lblSelectedTransaction";
            this.lblSelectedTransaction.Size = new System.Drawing.Size(216, 20);
            this.lblSelectedTransaction.TabIndex = 0;
            this.lblSelectedTransaction.Values.Text = "Select a transaction to view its details.";
            // 
            // btnClearSelection
            // 
            this.btnClearSelection.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClearSelection.ButtonStyle = Krypton.Toolkit.ButtonStyle.Alternate;
            this.btnClearSelection.Enabled = false;
            this.btnClearSelection.Location = new System.Drawing.Point(619, 7);
            this.btnClearSelection.Name = "btnClearSelection";
            this.btnClearSelection.Size = new System.Drawing.Size(144, 38);
            this.btnClearSelection.TabIndex = 12;
            this.btnClearSelection.Values.Text = "Clear Selection";
            // 
            // btnReprint
            // 
            this.btnReprint.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnReprint.ButtonStyle = Krypton.Toolkit.ButtonStyle.Alternate;
            this.btnReprint.Enabled = false;
            this.btnReprint.Location = new System.Drawing.Point(769, 7);
            this.btnReprint.Name = "btnReprint";
            this.btnReprint.Size = new System.Drawing.Size(129, 38);
            this.btnReprint.TabIndex = 13;
            this.btnReprint.Values.Text = "Reprint";
            // 
            // btnViewDetails
            // 
            this.btnViewDetails.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnViewDetails.Enabled = false;
            this.btnViewDetails.Location = new System.Drawing.Point(904, 7);
            this.btnViewDetails.Name = "btnViewDetails";
            this.btnViewDetails.Size = new System.Drawing.Size(169, 38);
            this.btnViewDetails.TabIndex = 14;
            this.btnViewDetails.Values.Text = "View Details";
            // 
            // CashierTransactionForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(247)))), ((int)(((byte)(244)))));
            this.ClientSize = new System.Drawing.Size(1148, 749);
            this.Controls.Add(this.panelBackground);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "CashierTransactionForm";
            this.Text = "Transaction History";
            this.panelBackground.ResumeLayout(false);
            this.tableMain.ResumeLayout(false);
            this.tableHeader.ResumeLayout(false);
            this.tableHeader.PerformLayout();
            this.tableSummary.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.cardTransactions)).EndInit();
            this.cardTransactions.ResumeLayout(false);
            this.cardTransactions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cardCollections)).EndInit();
            this.cardCollections.ResumeLayout(false);
            this.cardCollections.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cardDisbursements)).EndInit();
            this.cardDisbursements.ResumeLayout(false);
            this.cardDisbursements.PerformLayout();
            this.tableTabs.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelRecords)).EndInit();
            this.panelRecords.ResumeLayout(false);
            this.tableRecords.ResumeLayout(false);
            this.tableRecords.PerformLayout();
            this.tableDateFilters.ResumeLayout(false);
            this.tableDateFilters.PerformLayout();
            this.tableSearchFilters.ResumeLayout(false);
            this.tableSearchFilters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbPaymentMethod)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransactions)).EndInit();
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
        private KryptonButton btnRefresh;

        // Summary cards
        private TableLayoutPanel tableSummary;

        private KryptonPanel cardTransactions;
        private KryptonPanel cardCollections;
        private KryptonPanel cardDisbursements;

        private KryptonLabel lblTransactionsTitle;
        private KryptonLabel lblCollectionsTitle;
        private KryptonLabel lblDisbursementsTitle;

        private KryptonLabel lblTotalTransactions;
        private KryptonLabel lblTotalCollections;
        private KryptonLabel lblTotalDisbursements;

        // Navigation tabs
        private TableLayoutPanel tableTabs;

        private KryptonCheckButton btnAllTransactionsTab;
        private KryptonCheckButton btnCollectionsTab;
        private KryptonCheckButton btnDisbursementsTab;

        // Records
        private KryptonPanel panelRecords;
        private TableLayoutPanel tableRecords;

        // Date filters
        private TableLayoutPanel tableDateFilters;

        private KryptonLabel lblFromDate;
        private LendingSystem.Controls.AppDateTimePicker dtpFromDate;

        private KryptonLabel lblToDate;
        private LendingSystem.Controls.AppDateTimePicker dtpToDate;

        private KryptonButton btnToday;

        // Search filters
        private TableLayoutPanel tableSearchFilters;

        private KryptonLabel lblSearch;
        private AppTextBox txtSearch;
        private AppComboBox cmbPaymentMethod;

        private KryptonButton btnApplyFilters;
        private KryptonButton btnClearFilters;

        // Transaction records
        private KryptonDataGridView dgvTransactions;
        private KryptonLabel lblRecordCount;

        // Footer
        private TableLayoutPanel tableActions;
        private KryptonLabel lblSelectedTransaction;

        private KryptonButton btnClearSelection;
        private KryptonButton btnReprint;
        private KryptonButton btnViewDetails;

        private KryptonDataGridViewTextBoxColumn colTransactionId;
        private KryptonDataGridViewTextBoxColumn colTransactionDate;
        private KryptonDataGridViewTextBoxColumn colReferenceNumber;
        private KryptonDataGridViewTextBoxColumn colLoanId;
        private KryptonDataGridViewTextBoxColumn colCustomerName;
        private KryptonDataGridViewTextBoxColumn colTransactionType;
        private KryptonDataGridViewTextBoxColumn colPaymentMethod;
        private KryptonDataGridViewTextBoxColumn colAmount;
        private KryptonDataGridViewTextBoxColumn colProcessedBy;
    }
}

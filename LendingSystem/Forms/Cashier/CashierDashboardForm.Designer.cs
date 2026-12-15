
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;
using LendingSystem.Theme;

namespace LendingSystem.Forms.Cashier
{
    partial class CashierDashboardForm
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
            this.lblBusinessDate = new Krypton.Toolkit.KryptonLabel();
            this.btnRefresh = new Krypton.Toolkit.KryptonButton();
            this.tableSummary = new System.Windows.Forms.TableLayoutPanel();
            this.cardCollections = new Krypton.Toolkit.KryptonPanel();
            this.lblCollectionsTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblCollectionsToday = new Krypton.Toolkit.KryptonLabel();
            this.cardDisbursements = new Krypton.Toolkit.KryptonPanel();
            this.lblDisbursementsTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblDisbursementsToday = new Krypton.Toolkit.KryptonLabel();
            this.cardPayments = new Krypton.Toolkit.KryptonPanel();
            this.lblPaymentsTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblPaymentsToday = new Krypton.Toolkit.KryptonLabel();
            this.cardPendingRelease = new Krypton.Toolkit.KryptonPanel();
            this.lblPendingReleaseTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblPendingReleaseCount = new Krypton.Toolkit.KryptonLabel();
            this.panelTransactions = new Krypton.Toolkit.KryptonPanel();
            this.tableTransactions = new System.Windows.Forms.TableLayoutPanel();
            this.tableTransactionsHeader = new System.Windows.Forms.TableLayoutPanel();
            this.lblTransactionsTitle = new Krypton.Toolkit.KryptonLabel();
            this.btnViewAllTransactions = new Krypton.Toolkit.KryptonButton();
            this.dgvRecentTransactions = new Krypton.Toolkit.KryptonDataGridView();
            this.colTransactionId = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.colTransactionDate = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.colCustomerName = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.colTransactionType = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.colPaymentMethod = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.colAmount = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.lblTransactionCount = new Krypton.Toolkit.KryptonLabel();
            this.panelBackground.SuspendLayout();
            this.tableMain.SuspendLayout();
            this.tableHeader.SuspendLayout();
            this.tableSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cardCollections)).BeginInit();
            this.cardCollections.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cardDisbursements)).BeginInit();
            this.cardDisbursements.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cardPayments)).BeginInit();
            this.cardPayments.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cardPendingRelease)).BeginInit();
            this.cardPendingRelease.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelTransactions)).BeginInit();
            this.panelTransactions.SuspendLayout();
            this.tableTransactions.SuspendLayout();
            this.tableTransactionsHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentTransactions)).BeginInit();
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
            this.tableMain.Controls.Add(this.panelTransactions, 0, 2);
            this.tableMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableMain.Location = new System.Drawing.Point(24, 24);
            this.tableMain.Margin = new System.Windows.Forms.Padding(0);
            this.tableMain.Name = "tableMain";
            this.tableMain.RowCount = 3;
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 112F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableMain.Size = new System.Drawing.Size(1100, 701);
            this.tableMain.TabIndex = 0;
            // 
            // tableHeader
            // 
            this.tableHeader.ColumnCount = 2;
            this.tableHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tableHeader.Controls.Add(this.lblBusinessDate, 0, 0);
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
            // lblBusinessDate
            // 
            this.lblBusinessDate.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblBusinessDate.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblBusinessDate.Location = new System.Drawing.Point(3, 12);
            this.lblBusinessDate.Name = "lblBusinessDate";
            this.lblBusinessDate.Size = new System.Drawing.Size(245, 20);
            this.lblBusinessDate.TabIndex = 1;
            this.lblBusinessDate.Values.Text = "Business date";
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
            this.tableSummary.ColumnCount = 4;
            this.tableSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableSummary.Controls.Add(this.cardCollections, 0, 0);
            this.tableSummary.Controls.Add(this.cardDisbursements, 1, 0);
            this.tableSummary.Controls.Add(this.cardPayments, 2, 0);
            this.tableSummary.Controls.Add(this.cardPendingRelease, 3, 0);
            this.tableSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableSummary.Location = new System.Drawing.Point(0, 52);
            this.tableSummary.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.tableSummary.Name = "tableSummary";
            this.tableSummary.RowCount = 1;
            this.tableSummary.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableSummary.Size = new System.Drawing.Size(1100, 100);
            this.tableSummary.TabIndex = 2;
            // 
            // cardCollections
            // 
            this.cardCollections.Controls.Add(this.lblCollectionsTitle);
            this.cardCollections.Controls.Add(this.lblCollectionsToday);
            this.cardCollections.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardCollections.Location = new System.Drawing.Point(0, 0);
            this.cardCollections.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.cardCollections.Name = "cardCollections";
            this.cardCollections.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.cardCollections.Size = new System.Drawing.Size(267, 100);
            this.cardCollections.TabIndex = 0;
            // 
            // lblCollectionsTitle
            // 
            this.lblCollectionsTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblCollectionsTitle.Location = new System.Drawing.Point(14, 14);
            this.lblCollectionsTitle.Name = "lblCollectionsTitle";
            this.lblCollectionsTitle.Size = new System.Drawing.Size(123, 20);
            this.lblCollectionsTitle.TabIndex = 0;
            this.lblCollectionsTitle.Values.Text = "My collections today (₱)";
            // 
            // lblCollectionsToday
            // 
            this.lblCollectionsToday.LabelStyle = Krypton.Toolkit.LabelStyle.BoldPanel;
            this.lblCollectionsToday.Location = new System.Drawing.Point(14, 42);
            this.lblCollectionsToday.Name = "lblCollectionsToday";
            this.lblCollectionsToday.Size = new System.Drawing.Size(23, 20);
            this.lblCollectionsToday.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(120)))), ((int)(((byte)(87)))));
            this.lblCollectionsToday.TabIndex = 1;
            this.lblCollectionsToday.Values.Text = "—";
            // 
            // cardDisbursements
            // 
            this.cardDisbursements.Controls.Add(this.lblDisbursementsTitle);
            this.cardDisbursements.Controls.Add(this.lblDisbursementsToday);
            this.cardDisbursements.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardDisbursements.Location = new System.Drawing.Point(279, 0);
            this.cardDisbursements.Margin = new System.Windows.Forms.Padding(4, 0, 8, 0);
            this.cardDisbursements.Name = "cardDisbursements";
            this.cardDisbursements.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.cardDisbursements.Size = new System.Drawing.Size(263, 100);
            this.cardDisbursements.TabIndex = 1;
            // 
            // lblDisbursementsTitle
            // 
            this.lblDisbursementsTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblDisbursementsTitle.Location = new System.Drawing.Point(14, 14);
            this.lblDisbursementsTitle.Name = "lblDisbursementsTitle";
            this.lblDisbursementsTitle.Size = new System.Drawing.Size(109, 20);
            this.lblDisbursementsTitle.TabIndex = 0;
            this.lblDisbursementsTitle.Values.Text = "My releases today (₱)";
            // 
            // lblDisbursementsToday
            // 
            this.lblDisbursementsToday.LabelStyle = Krypton.Toolkit.LabelStyle.BoldPanel;
            this.lblDisbursementsToday.Location = new System.Drawing.Point(14, 42);
            this.lblDisbursementsToday.Name = "lblDisbursementsToday";
            this.lblDisbursementsToday.Size = new System.Drawing.Size(23, 20);
            this.lblDisbursementsToday.TabIndex = 1;
            this.lblDisbursementsToday.Values.Text = "—";
            // 
            // cardPayments
            // 
            this.cardPayments.Controls.Add(this.lblPaymentsTitle);
            this.cardPayments.Controls.Add(this.lblPaymentsToday);
            this.cardPayments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardPayments.Location = new System.Drawing.Point(554, 0);
            this.cardPayments.Margin = new System.Windows.Forms.Padding(4, 0, 8, 0);
            this.cardPayments.Name = "cardPayments";
            this.cardPayments.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.cardPayments.Size = new System.Drawing.Size(263, 100);
            this.cardPayments.TabIndex = 2;
            // 
            // lblPaymentsTitle
            // 
            this.lblPaymentsTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblPaymentsTitle.Location = new System.Drawing.Point(14, 14);
            this.lblPaymentsTitle.Name = "lblPaymentsTitle";
            this.lblPaymentsTitle.Size = new System.Drawing.Size(118, 20);
            this.lblPaymentsTitle.TabIndex = 0;
            this.lblPaymentsTitle.Values.Text = "Payments I recorded today";
            // 
            // lblPaymentsToday
            // 
            this.lblPaymentsToday.LabelStyle = Krypton.Toolkit.LabelStyle.BoldPanel;
            this.lblPaymentsToday.Location = new System.Drawing.Point(14, 42);
            this.lblPaymentsToday.Name = "lblPaymentsToday";
            this.lblPaymentsToday.Size = new System.Drawing.Size(23, 20);
            this.lblPaymentsToday.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.lblPaymentsToday.TabIndex = 1;
            this.lblPaymentsToday.Values.Text = "—";
            // 
            // cardPendingRelease
            // 
            this.cardPendingRelease.Controls.Add(this.lblPendingReleaseTitle);
            this.cardPendingRelease.Controls.Add(this.lblPendingReleaseCount);
            this.cardPendingRelease.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardPendingRelease.Location = new System.Drawing.Point(829, 0);
            this.cardPendingRelease.Margin = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.cardPendingRelease.Name = "cardPendingRelease";
            this.cardPendingRelease.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.cardPendingRelease.Size = new System.Drawing.Size(271, 100);
            this.cardPendingRelease.TabIndex = 3;
            // 
            // lblPendingReleaseTitle
            // 
            this.lblPendingReleaseTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblPendingReleaseTitle.Location = new System.Drawing.Point(14, 14);
            this.lblPendingReleaseTitle.Name = "lblPendingReleaseTitle";
            this.lblPendingReleaseTitle.Size = new System.Drawing.Size(133, 20);
            this.lblPendingReleaseTitle.TabIndex = 0;
            this.lblPendingReleaseTitle.Values.Text = "Loans awaiting release";
            // 
            // lblPendingReleaseCount
            // 
            this.lblPendingReleaseCount.LabelStyle = Krypton.Toolkit.LabelStyle.BoldPanel;
            this.lblPendingReleaseCount.Location = new System.Drawing.Point(14, 42);
            this.lblPendingReleaseCount.Name = "lblPendingReleaseCount";
            this.lblPendingReleaseCount.Size = new System.Drawing.Size(23, 20);
            this.lblPendingReleaseCount.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(161)))), ((int)(((byte)(98)))), ((int)(((byte)(7)))));
            this.lblPendingReleaseCount.TabIndex = 1;
            this.lblPendingReleaseCount.Values.Text = "—";
            // 
            // panelTransactions
            // 
            this.panelTransactions.Controls.Add(this.tableTransactions);
            this.panelTransactions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelTransactions.Location = new System.Drawing.Point(0, 164);
            this.panelTransactions.Margin = new System.Windows.Forms.Padding(0);
            this.panelTransactions.Name = "panelTransactions";
            this.panelTransactions.Padding = new System.Windows.Forms.Padding(12);
            this.panelTransactions.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.panelTransactions.Size = new System.Drawing.Size(1100, 537);
            this.panelTransactions.TabIndex = 5;
            // 
            // tableTransactions
            // 
            this.tableTransactions.ColumnCount = 1;
            this.tableTransactions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableTransactions.Controls.Add(this.tableTransactionsHeader, 0, 0);
            this.tableTransactions.Controls.Add(this.dgvRecentTransactions, 0, 1);
            this.tableTransactions.Controls.Add(this.lblTransactionCount, 0, 2);
            this.tableTransactions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableTransactions.Location = new System.Drawing.Point(12, 12);
            this.tableTransactions.Margin = new System.Windows.Forms.Padding(0);
            this.tableTransactions.Name = "tableTransactions";
            this.tableTransactions.RowCount = 3;
            this.tableTransactions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tableTransactions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableTransactions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableTransactions.Size = new System.Drawing.Size(1076, 513);
            this.tableTransactions.TabIndex = 0;
            // 
            // tableTransactionsHeader
            // 
            this.tableTransactionsHeader.ColumnCount = 2;
            this.tableTransactionsHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableTransactionsHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.tableTransactionsHeader.Controls.Add(this.lblTransactionsTitle, 0, 0);
            this.tableTransactionsHeader.Controls.Add(this.btnViewAllTransactions, 1, 0);
            this.tableTransactionsHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableTransactionsHeader.Location = new System.Drawing.Point(0, 0);
            this.tableTransactionsHeader.Margin = new System.Windows.Forms.Padding(0);
            this.tableTransactionsHeader.Name = "tableTransactionsHeader";
            this.tableTransactionsHeader.RowCount = 1;
            this.tableTransactionsHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableTransactionsHeader.Size = new System.Drawing.Size(1076, 44);
            this.tableTransactionsHeader.TabIndex = 0;
            // 
            // lblTransactionsTitle
            // 
            this.lblTransactionsTitle.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTransactionsTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblTransactionsTitle.Location = new System.Drawing.Point(3, 12);
            this.lblTransactionsTitle.Name = "lblTransactionsTitle";
            this.lblTransactionsTitle.Size = new System.Drawing.Size(134, 20);
            this.lblTransactionsTitle.TabIndex = 0;
            this.lblTransactionsTitle.Values.Text = "My recent transactions";
            // 
            // btnViewAllTransactions
            // 
            this.btnViewAllTransactions.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnViewAllTransactions.ButtonStyle = Krypton.Toolkit.ButtonStyle.LowProfile;
            this.btnViewAllTransactions.Location = new System.Drawing.Point(949, 6);
            this.btnViewAllTransactions.Name = "btnViewAllTransactions";
            this.btnViewAllTransactions.Size = new System.Drawing.Size(124, 32);
            this.btnViewAllTransactions.TabIndex = 5;
            this.btnViewAllTransactions.Values.Text = "View All";
            // 
            // dgvRecentTransactions
            // 
            this.dgvRecentTransactions.AllowUserToAddRows = false;
            this.dgvRecentTransactions.AllowUserToDeleteRows = false;
            this.dgvRecentTransactions.AllowUserToResizeRows = false;
            this.dgvRecentTransactions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRecentTransactions.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRecentTransactions.ColumnHeadersHeight = 38;
            this.dgvRecentTransactions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvRecentTransactions.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTransactionId,
            this.colTransactionDate,
            this.colCustomerName,
            this.colTransactionType,
            this.colPaymentMethod,
            this.colAmount});
            this.dgvRecentTransactions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRecentTransactions.Location = new System.Drawing.Point(3, 50);
            this.dgvRecentTransactions.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
            this.dgvRecentTransactions.MultiSelect = false;
            this.dgvRecentTransactions.Name = "dgvRecentTransactions";
            this.dgvRecentTransactions.ReadOnly = true;
            this.dgvRecentTransactions.RowHeadersVisible = false;
            this.dgvRecentTransactions.RowTemplate.Height = 36;
            this.dgvRecentTransactions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRecentTransactions.Size = new System.Drawing.Size(1070, 176);
            this.dgvRecentTransactions.TabIndex = 6;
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
            this.colTransactionDate.DefaultCellStyle.Format = "MMM dd, hh:mm tt";
            this.colTransactionDate.FillWeight = 22F;
            this.colTransactionDate.HeaderText = "Date and time";
            this.colTransactionDate.MinimumWidth = 150;
            this.colTransactionDate.Name = "colTransactionDate";
            this.colTransactionDate.ReadOnly = true;
            this.colTransactionDate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colTransactionDate.Width = 231;
            // 
            // colCustomerName
            // 
            this.colCustomerName.FillWeight = 26F;
            this.colCustomerName.HeaderText = "Borrower";
            this.colCustomerName.MinimumWidth = 150;
            this.colCustomerName.Name = "colCustomerName";
            this.colCustomerName.ReadOnly = true;
            this.colCustomerName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colCustomerName.Width = 246;
            // 
            // colTransactionType
            // 
            this.colTransactionType.FillWeight = 18F;
            this.colTransactionType.HeaderText = "Transaction";
            this.colTransactionType.MinimumWidth = 120;
            this.colTransactionType.Name = "colTransactionType";
            this.colTransactionType.ReadOnly = true;
            this.colTransactionType.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colTransactionType.Width = 203;
            // 
            // colPaymentMethod
            // 
            this.colPaymentMethod.FillWeight = 16F;
            this.colPaymentMethod.HeaderText = "Method";
            this.colPaymentMethod.MinimumWidth = 100;
            this.colPaymentMethod.Name = "colPaymentMethod";
            this.colPaymentMethod.ReadOnly = true;
            this.colPaymentMethod.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colPaymentMethod.Width = 188;
            // 
            // colAmount
            // 
            this.colAmount.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colAmount.DefaultCellStyle.Format = "+\"₱\"#,##0.00;-\"₱\"#,##0.00;\"₱\"0.00";
            this.colAmount.FillWeight = 18F;
            this.colAmount.HeaderText = "Amount";
            this.colAmount.MinimumWidth = 115;
            this.colAmount.Name = "colAmount";
            this.colAmount.ReadOnly = true;
            this.colAmount.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colAmount.Width = 201;
            // 
            // lblTransactionCount
            // 
            this.lblTransactionCount.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTransactionCount.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblTransactionCount.Location = new System.Drawing.Point(3, 233);
            this.lblTransactionCount.Name = "lblTransactionCount";
            this.lblTransactionCount.Size = new System.Drawing.Size(144, 20);
            this.lblTransactionCount.TabIndex = 7;
            this.lblTransactionCount.Values.Text = "Transactions not loaded.";
            // 
            // CashierDashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(247)))), ((int)(((byte)(244)))));
            this.ClientSize = new System.Drawing.Size(1148, 749);
            this.Controls.Add(this.panelBackground);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "CashierDashboardForm";
            this.Text = "Cashier Dashboard";
            this.panelBackground.ResumeLayout(false);
            this.tableMain.ResumeLayout(false);
            this.tableMain.PerformLayout();
            this.tableHeader.ResumeLayout(false);
            this.tableHeader.PerformLayout();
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
            ((System.ComponentModel.ISupportInitialize)(this.cardPendingRelease)).EndInit();
            this.cardPendingRelease.ResumeLayout(false);
            this.cardPendingRelease.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelTransactions)).EndInit();
            this.panelTransactions.ResumeLayout(false);
            this.tableTransactions.ResumeLayout(false);
            this.tableTransactions.PerformLayout();
            this.tableTransactionsHeader.ResumeLayout(false);
            this.tableTransactionsHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentTransactions)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Panel panelBackground;
        private TableLayoutPanel tableMain;

        // Header
        private TableLayoutPanel tableHeader;
        private KryptonLabel lblBusinessDate;
        private KryptonButton btnRefresh;

        // Summary cards
        private TableLayoutPanel tableSummary;

        private KryptonPanel cardCollections;
        private KryptonPanel cardDisbursements;
        private KryptonPanel cardPayments;
        private KryptonPanel cardPendingRelease;

        private KryptonLabel lblCollectionsTitle;
        private KryptonLabel lblDisbursementsTitle;
        private KryptonLabel lblPaymentsTitle;
        private KryptonLabel lblPendingReleaseTitle;

        private KryptonLabel lblCollectionsToday;
        private KryptonLabel lblDisbursementsToday;
        private KryptonLabel lblPaymentsToday;
        private KryptonLabel lblPendingReleaseCount;

        // Recent transactions
        private KryptonPanel panelTransactions;
        private TableLayoutPanel tableTransactions;
        private TableLayoutPanel tableTransactionsHeader;

        private KryptonLabel lblTransactionsTitle;
        private KryptonButton btnViewAllTransactions;

        private KryptonDataGridView dgvRecentTransactions;
        private KryptonLabel lblTransactionCount;

        private KryptonDataGridViewTextBoxColumn colTransactionId;
private KryptonDataGridViewTextBoxColumn colTransactionDate;
private KryptonDataGridViewTextBoxColumn colCustomerName;
private KryptonDataGridViewTextBoxColumn colTransactionType;
private KryptonDataGridViewTextBoxColumn colPaymentMethod;
private KryptonDataGridViewTextBoxColumn colAmount;
    }
}

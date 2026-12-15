namespace LendingSystem.Forms.Dashboard
{
    partial class DashboardForm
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title2 = new System.Windows.Forms.DataVisualization.Charting.Title();
            this.panelDashboard = new Krypton.Toolkit.KryptonPanel();
            this.tableDashboard = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.tableSummaryCards = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.panelOutstandingPrincipal = new Krypton.Toolkit.KryptonPanel();
            this.tableOutstandingPrincipal = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.lblOutstandingPrincipalValue = new Krypton.Toolkit.KryptonLabel();
            this.picOutstandingPrincipal = new Krypton.Toolkit.KryptonPictureBox();
            this.lblOutstandingPrincipal = new Krypton.Toolkit.KryptonLabel();
            this.panelTotalCollected = new Krypton.Toolkit.KryptonPanel();
            this.tableTotalCollected = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.lblTotalCollectedValue = new Krypton.Toolkit.KryptonLabel();
            this.picTotalCollected = new Krypton.Toolkit.KryptonPictureBox();
            this.lblTotalCollected = new Krypton.Toolkit.KryptonLabel();
            this.panelTotalDisbursed = new Krypton.Toolkit.KryptonPanel();
            this.tableTotalDisbursed = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.lblTotalDisbursedValue = new Krypton.Toolkit.KryptonLabel();
            this.picTotalDisbursed = new Krypton.Toolkit.KryptonPictureBox();
            this.lblTotalDisbursed = new Krypton.Toolkit.KryptonLabel();
            this.panelOverdueLoans = new Krypton.Toolkit.KryptonPanel();
            this.tableOverdueLoans = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.lblOverdueLoansValue = new Krypton.Toolkit.KryptonLabel();
            this.picOverdueLoans = new Krypton.Toolkit.KryptonPictureBox();
            this.lblOverdueLoans = new Krypton.Toolkit.KryptonLabel();
            this.panelActiveLoans = new Krypton.Toolkit.KryptonPanel();
            this.tableActiveLoans = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.lblActiveLoansValue = new Krypton.Toolkit.KryptonLabel();
            this.picActiveLoans = new Krypton.Toolkit.KryptonPictureBox();
            this.lblActiveLoans = new Krypton.Toolkit.KryptonLabel();
            this.panelTotalCustomers = new Krypton.Toolkit.KryptonPanel();
            this.tableTotalCustomers = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.lblTotalCustomersValue = new Krypton.Toolkit.KryptonLabel();
            this.picTotalCustomers = new Krypton.Toolkit.KryptonPictureBox();
            this.lblTotalCustomers = new Krypton.Toolkit.KryptonLabel();
            this.tableOverview = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.lblOverviewDescription = new Krypton.Toolkit.KryptonLabel();
            this.lblOverview = new Krypton.Toolkit.KryptonLabel();
            this.panelRequiresAttention = new Krypton.Toolkit.KryptonPanel();
            this.tableRequiresAttention = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.tableAttentionOverdueLoans = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.lblAttentionOverdueLoansValue = new Krypton.Toolkit.KryptonLabel();
            this.kryptonPictureBox7 = new Krypton.Toolkit.KryptonPictureBox();
            this.lblAttentionOverdueLoans = new Krypton.Toolkit.KryptonLabel();
            this.picOverdueLoansArrow = new Krypton.Toolkit.KryptonPictureBox();
            this.tablePaymentsDueToday = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.lblPaymentsDueTodayValue = new Krypton.Toolkit.KryptonLabel();
            this.kryptonPictureBox5 = new Krypton.Toolkit.KryptonPictureBox();
            this.lblPaymentsDueToday = new Krypton.Toolkit.KryptonLabel();
            this.picPaymentsDueTodayArrow = new Krypton.Toolkit.KryptonPictureBox();
            this.tablePendingDisbursement = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.lblPendingDisbursementValue = new Krypton.Toolkit.KryptonLabel();
            this.kryptonPictureBox3 = new Krypton.Toolkit.KryptonPictureBox();
            this.lblPendingDisbursement = new Krypton.Toolkit.KryptonLabel();
            this.picPendingDisbursementArrow = new Krypton.Toolkit.KryptonPictureBox();
            this.tableAwaitingApproval = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.lblAwaitingApprovalValue = new Krypton.Toolkit.KryptonLabel();
            this.kryptonPictureBox1 = new Krypton.Toolkit.KryptonPictureBox();
            this.lblAwaitingApproval = new Krypton.Toolkit.KryptonLabel();
            this.picWaitingApprovalArrow = new Krypton.Toolkit.KryptonPictureBox();
            this.tablePendingApplications = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.lblPendingApplicationsValue = new Krypton.Toolkit.KryptonLabel();
            this.picPendingApplications = new Krypton.Toolkit.KryptonPictureBox();
            this.lblPendingApplications = new Krypton.Toolkit.KryptonLabel();
            this.picPendingApplicationsArrow = new Krypton.Toolkit.KryptonPictureBox();
            this.lblRequiresAttention = new Krypton.Toolkit.KryptonLabel();
            this.tableFinancialCharts = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.panelFinancialPerformance = new Krypton.Toolkit.KryptonPanel();
            this.chartFinancialPerformance = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panelPortfolioStatus = new Krypton.Toolkit.KryptonPanel();
            this.chartPortfolioStatus = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panelOverdueLoansList = new Krypton.Toolkit.KryptonPanel();
            this.tableOverdueLoansList = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.tableOverdueHeader = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.lblOverdueLoansTitle = new Krypton.Toolkit.KryptonLabel();
            this.btnViewAllOverdue = new Krypton.Toolkit.KryptonButton();
            this.dgvOverdueLoans = new Krypton.Toolkit.KryptonDataGridView();
            this.colBorrower = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOverdueAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDaysLate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.panelDashboard)).BeginInit();
            this.panelDashboard.SuspendLayout();
            this.tableDashboard.SuspendLayout();
            this.tableSummaryCards.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelOutstandingPrincipal)).BeginInit();
            this.panelOutstandingPrincipal.SuspendLayout();
            this.tableOutstandingPrincipal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picOutstandingPrincipal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelTotalCollected)).BeginInit();
            this.panelTotalCollected.SuspendLayout();
            this.tableTotalCollected.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picTotalCollected)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelTotalDisbursed)).BeginInit();
            this.panelTotalDisbursed.SuspendLayout();
            this.tableTotalDisbursed.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picTotalDisbursed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelOverdueLoans)).BeginInit();
            this.panelOverdueLoans.SuspendLayout();
            this.tableOverdueLoans.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picOverdueLoans)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelActiveLoans)).BeginInit();
            this.panelActiveLoans.SuspendLayout();
            this.tableActiveLoans.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picActiveLoans)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelTotalCustomers)).BeginInit();
            this.panelTotalCustomers.SuspendLayout();
            this.tableTotalCustomers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picTotalCustomers)).BeginInit();
            this.tableOverview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelRequiresAttention)).BeginInit();
            this.panelRequiresAttention.SuspendLayout();
            this.tableRequiresAttention.SuspendLayout();
            this.tableAttentionOverdueLoans.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPictureBox7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picOverdueLoansArrow)).BeginInit();
            this.tablePaymentsDueToday.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPictureBox5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPaymentsDueTodayArrow)).BeginInit();
            this.tablePendingDisbursement.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPendingDisbursementArrow)).BeginInit();
            this.tableAwaitingApproval.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picWaitingApprovalArrow)).BeginInit();
            this.tablePendingApplications.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPendingApplications)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPendingApplicationsArrow)).BeginInit();
            this.tableFinancialCharts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelFinancialPerformance)).BeginInit();
            this.panelFinancialPerformance.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartFinancialPerformance)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelPortfolioStatus)).BeginInit();
            this.panelPortfolioStatus.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartPortfolioStatus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelOverdueLoansList)).BeginInit();
            this.panelOverdueLoansList.SuspendLayout();
            this.tableOverdueLoansList.SuspendLayout();
            this.tableOverdueHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOverdueLoans)).BeginInit();
            this.SuspendLayout();
            // 
            // panelDashboard
            // 
            this.panelDashboard.AutoScroll = true;
            this.panelDashboard.Controls.Add(this.tableDashboard);
            this.panelDashboard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDashboard.Location = new System.Drawing.Point(0, 0);
            this.panelDashboard.Name = "panelDashboard";
            this.panelDashboard.Padding = new System.Windows.Forms.Padding(24);
            this.panelDashboard.Size = new System.Drawing.Size(984, 661);
            this.panelDashboard.TabIndex = 0;
            // 
            // tableDashboard
            // 
            this.tableDashboard.ColumnCount = 1;
            this.tableDashboard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableDashboard.Controls.Add(this.tableSummaryCards, 0, 1);
            this.tableDashboard.Controls.Add(this.tableOverview, 0, 0);
            this.tableDashboard.Controls.Add(this.panelRequiresAttention, 0, 2);
            this.tableDashboard.Controls.Add(this.tableFinancialCharts, 0, 3);
            this.tableDashboard.Controls.Add(this.panelOverdueLoansList, 0, 4);
            this.tableDashboard.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableDashboard.Location = new System.Drawing.Point(24, 24);
            this.tableDashboard.Margin = new System.Windows.Forms.Padding(0);
            this.tableDashboard.Name = "tableDashboard";
            this.tableDashboard.RowCount = 5;
            this.tableDashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 70F));
            this.tableDashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 240F));
            this.tableDashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 300F));
            this.tableDashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 350F));
            this.tableDashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 260F));
            this.tableDashboard.Size = new System.Drawing.Size(919, 1220);
            this.tableDashboard.TabIndex = 0;
            this.tableDashboard.Tag = new System.Drawing.Point(24, 24);
            // 
            // tableSummaryCards
            // 
            this.tableSummaryCards.ColumnCount = 3;
            this.tableSummaryCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tableSummaryCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tableSummaryCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
            this.tableSummaryCards.Controls.Add(this.panelOutstandingPrincipal, 2, 1);
            this.tableSummaryCards.Controls.Add(this.panelTotalCollected, 1, 1);
            this.tableSummaryCards.Controls.Add(this.panelTotalDisbursed, 0, 1);
            this.tableSummaryCards.Controls.Add(this.panelOverdueLoans, 2, 0);
            this.tableSummaryCards.Controls.Add(this.panelActiveLoans, 1, 0);
            this.tableSummaryCards.Controls.Add(this.panelTotalCustomers, 0, 0);
            this.tableSummaryCards.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableSummaryCards.Location = new System.Drawing.Point(0, 70);
            this.tableSummaryCards.Margin = new System.Windows.Forms.Padding(0);
            this.tableSummaryCards.Name = "tableSummaryCards";
            this.tableSummaryCards.RowCount = 2;
            this.tableSummaryCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableSummaryCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableSummaryCards.Size = new System.Drawing.Size(919, 240);
            this.tableSummaryCards.TabIndex = 0;
            // 
            // panelOutstandingPrincipal
            // 
            this.panelOutstandingPrincipal.Controls.Add(this.tableOutstandingPrincipal);
            this.panelOutstandingPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelOutstandingPrincipal.Location = new System.Drawing.Point(618, 126);
            this.panelOutstandingPrincipal.Margin = new System.Windows.Forms.Padding(6);
            this.panelOutstandingPrincipal.Name = "panelOutstandingPrincipal";
            this.panelOutstandingPrincipal.Padding = new System.Windows.Forms.Padding(12);
            this.panelOutstandingPrincipal.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.panelOutstandingPrincipal.Size = new System.Drawing.Size(295, 108);
            this.panelOutstandingPrincipal.TabIndex = 1;
            // 
            // tableOutstandingPrincipal
            // 
            this.tableOutstandingPrincipal.ColumnCount = 1;
            this.tableOutstandingPrincipal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableOutstandingPrincipal.Controls.Add(this.lblOutstandingPrincipalValue, 0, 2);
            this.tableOutstandingPrincipal.Controls.Add(this.picOutstandingPrincipal, 0, 0);
            this.tableOutstandingPrincipal.Controls.Add(this.lblOutstandingPrincipal, 0, 1);
            this.tableOutstandingPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableOutstandingPrincipal.Location = new System.Drawing.Point(12, 12);
            this.tableOutstandingPrincipal.Margin = new System.Windows.Forms.Padding(0);
            this.tableOutstandingPrincipal.Name = "tableOutstandingPrincipal";
            this.tableOutstandingPrincipal.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.tableOutstandingPrincipal.RowCount = 3;
            this.tableOutstandingPrincipal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableOutstandingPrincipal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableOutstandingPrincipal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableOutstandingPrincipal.Size = new System.Drawing.Size(271, 84);
            this.tableOutstandingPrincipal.TabIndex = 3;
            // 
            // lblOutstandingPrincipalValue
            // 
            this.lblOutstandingPrincipalValue.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblOutstandingPrincipalValue.LabelStyle = Krypton.Toolkit.LabelStyle.BoldPanel;
            this.lblOutstandingPrincipalValue.Location = new System.Drawing.Point(0, 56);
            this.lblOutstandingPrincipalValue.Margin = new System.Windows.Forms.Padding(0);
            this.lblOutstandingPrincipalValue.Name = "lblOutstandingPrincipalValue";
            this.lblOutstandingPrincipalValue.Size = new System.Drawing.Size(23, 20);
            this.lblOutstandingPrincipalValue.TabIndex = 2;
            this.lblOutstandingPrincipalValue.Values.Text = "—";
            // 
            // picOutstandingPrincipal
            // 
            this.picOutstandingPrincipal.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.picOutstandingPrincipal.Image = global::LendingSystem.Properties.Resources.landmark;
            this.picOutstandingPrincipal.Location = new System.Drawing.Point(0, 2);
            this.picOutstandingPrincipal.Margin = new System.Windows.Forms.Padding(0);
            this.picOutstandingPrincipal.Name = "picOutstandingPrincipal";
            this.picOutstandingPrincipal.Size = new System.Drawing.Size(20, 20);
            this.picOutstandingPrincipal.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.picOutstandingPrincipal.TabIndex = 0;
            this.picOutstandingPrincipal.TabStop = false;
            // 
            // lblOutstandingPrincipal
            // 
            this.lblOutstandingPrincipal.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblOutstandingPrincipal.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblOutstandingPrincipal.Location = new System.Drawing.Point(0, 26);
            this.lblOutstandingPrincipal.Margin = new System.Windows.Forms.Padding(0);
            this.lblOutstandingPrincipal.Name = "lblOutstandingPrincipal";
            this.lblOutstandingPrincipal.Size = new System.Drawing.Size(128, 20);
            this.lblOutstandingPrincipal.TabIndex = 1;
            this.lblOutstandingPrincipal.Values.Text = "Outstanding principal";
            // 
            // panelTotalCollected
            // 
            this.panelTotalCollected.Controls.Add(this.tableTotalCollected);
            this.panelTotalCollected.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelTotalCollected.Location = new System.Drawing.Point(312, 126);
            this.panelTotalCollected.Margin = new System.Windows.Forms.Padding(6);
            this.panelTotalCollected.Name = "panelTotalCollected";
            this.panelTotalCollected.Padding = new System.Windows.Forms.Padding(12);
            this.panelTotalCollected.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.panelTotalCollected.Size = new System.Drawing.Size(294, 108);
            this.panelTotalCollected.TabIndex = 1;
            // 
            // tableTotalCollected
            // 
            this.tableTotalCollected.ColumnCount = 1;
            this.tableTotalCollected.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableTotalCollected.Controls.Add(this.lblTotalCollectedValue, 0, 2);
            this.tableTotalCollected.Controls.Add(this.picTotalCollected, 0, 0);
            this.tableTotalCollected.Controls.Add(this.lblTotalCollected, 0, 1);
            this.tableTotalCollected.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableTotalCollected.Location = new System.Drawing.Point(12, 12);
            this.tableTotalCollected.Margin = new System.Windows.Forms.Padding(0);
            this.tableTotalCollected.Name = "tableTotalCollected";
            this.tableTotalCollected.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.tableTotalCollected.RowCount = 3;
            this.tableTotalCollected.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableTotalCollected.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableTotalCollected.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableTotalCollected.Size = new System.Drawing.Size(270, 84);
            this.tableTotalCollected.TabIndex = 1;
            // 
            // lblTotalCollectedValue
            // 
            this.lblTotalCollectedValue.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTotalCollectedValue.LabelStyle = Krypton.Toolkit.LabelStyle.BoldPanel;
            this.lblTotalCollectedValue.Location = new System.Drawing.Point(0, 56);
            this.lblTotalCollectedValue.Margin = new System.Windows.Forms.Padding(0);
            this.lblTotalCollectedValue.Name = "lblTotalCollectedValue";
            this.lblTotalCollectedValue.Size = new System.Drawing.Size(23, 20);
            this.lblTotalCollectedValue.TabIndex = 2;
            this.lblTotalCollectedValue.Values.Text = "—";
            // 
            // picTotalCollected
            // 
            this.picTotalCollected.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.picTotalCollected.Image = global::LendingSystem.Properties.Resources.hand_coins;
            this.picTotalCollected.Location = new System.Drawing.Point(0, 2);
            this.picTotalCollected.Margin = new System.Windows.Forms.Padding(0);
            this.picTotalCollected.Name = "picTotalCollected";
            this.picTotalCollected.Size = new System.Drawing.Size(20, 20);
            this.picTotalCollected.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.picTotalCollected.TabIndex = 0;
            this.picTotalCollected.TabStop = false;
            // 
            // lblTotalCollected
            // 
            this.lblTotalCollected.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTotalCollected.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblTotalCollected.Location = new System.Drawing.Point(0, 26);
            this.lblTotalCollected.Margin = new System.Windows.Forms.Padding(0);
            this.lblTotalCollected.Name = "lblTotalCollected";
            this.lblTotalCollected.Size = new System.Drawing.Size(90, 20);
            this.lblTotalCollected.TabIndex = 1;
            this.lblTotalCollected.Values.Text = "Total collected";
            // 
            // panelTotalDisbursed
            // 
            this.panelTotalDisbursed.Controls.Add(this.tableTotalDisbursed);
            this.panelTotalDisbursed.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelTotalDisbursed.Location = new System.Drawing.Point(6, 126);
            this.panelTotalDisbursed.Margin = new System.Windows.Forms.Padding(6);
            this.panelTotalDisbursed.Name = "panelTotalDisbursed";
            this.panelTotalDisbursed.Padding = new System.Windows.Forms.Padding(12);
            this.panelTotalDisbursed.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.panelTotalDisbursed.Size = new System.Drawing.Size(294, 108);
            this.panelTotalDisbursed.TabIndex = 1;
            // 
            // tableTotalDisbursed
            // 
            this.tableTotalDisbursed.ColumnCount = 1;
            this.tableTotalDisbursed.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableTotalDisbursed.Controls.Add(this.lblTotalDisbursedValue, 0, 2);
            this.tableTotalDisbursed.Controls.Add(this.picTotalDisbursed, 0, 0);
            this.tableTotalDisbursed.Controls.Add(this.lblTotalDisbursed, 0, 1);
            this.tableTotalDisbursed.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableTotalDisbursed.Location = new System.Drawing.Point(12, 12);
            this.tableTotalDisbursed.Margin = new System.Windows.Forms.Padding(0);
            this.tableTotalDisbursed.Name = "tableTotalDisbursed";
            this.tableTotalDisbursed.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.tableTotalDisbursed.RowCount = 3;
            this.tableTotalDisbursed.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableTotalDisbursed.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableTotalDisbursed.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableTotalDisbursed.Size = new System.Drawing.Size(270, 84);
            this.tableTotalDisbursed.TabIndex = 1;
            // 
            // lblTotalDisbursedValue
            // 
            this.lblTotalDisbursedValue.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTotalDisbursedValue.LabelStyle = Krypton.Toolkit.LabelStyle.BoldPanel;
            this.lblTotalDisbursedValue.Location = new System.Drawing.Point(0, 56);
            this.lblTotalDisbursedValue.Margin = new System.Windows.Forms.Padding(0);
            this.lblTotalDisbursedValue.Name = "lblTotalDisbursedValue";
            this.lblTotalDisbursedValue.Size = new System.Drawing.Size(23, 20);
            this.lblTotalDisbursedValue.TabIndex = 2;
            this.lblTotalDisbursedValue.Values.Text = "—";
            // 
            // picTotalDisbursed
            // 
            this.picTotalDisbursed.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.picTotalDisbursed.Image = global::LendingSystem.Properties.Resources.banknote;
            this.picTotalDisbursed.Location = new System.Drawing.Point(0, 2);
            this.picTotalDisbursed.Margin = new System.Windows.Forms.Padding(0);
            this.picTotalDisbursed.Name = "picTotalDisbursed";
            this.picTotalDisbursed.Size = new System.Drawing.Size(20, 20);
            this.picTotalDisbursed.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.picTotalDisbursed.TabIndex = 0;
            this.picTotalDisbursed.TabStop = false;
            // 
            // lblTotalDisbursed
            // 
            this.lblTotalDisbursed.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTotalDisbursed.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblTotalDisbursed.Location = new System.Drawing.Point(0, 26);
            this.lblTotalDisbursed.Margin = new System.Windows.Forms.Padding(0);
            this.lblTotalDisbursed.Name = "lblTotalDisbursed";
            this.lblTotalDisbursed.Size = new System.Drawing.Size(94, 20);
            this.lblTotalDisbursed.TabIndex = 1;
            this.lblTotalDisbursed.Values.Text = "Total disbursed";
            // 
            // panelOverdueLoans
            // 
            this.panelOverdueLoans.Controls.Add(this.tableOverdueLoans);
            this.panelOverdueLoans.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelOverdueLoans.Location = new System.Drawing.Point(618, 6);
            this.panelOverdueLoans.Margin = new System.Windows.Forms.Padding(6);
            this.panelOverdueLoans.Name = "panelOverdueLoans";
            this.panelOverdueLoans.Padding = new System.Windows.Forms.Padding(12);
            this.panelOverdueLoans.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.panelOverdueLoans.Size = new System.Drawing.Size(295, 108);
            this.panelOverdueLoans.TabIndex = 1;
            // 
            // tableOverdueLoans
            // 
            this.tableOverdueLoans.ColumnCount = 1;
            this.tableOverdueLoans.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableOverdueLoans.Controls.Add(this.lblOverdueLoansValue, 0, 2);
            this.tableOverdueLoans.Controls.Add(this.picOverdueLoans, 0, 0);
            this.tableOverdueLoans.Controls.Add(this.lblOverdueLoans, 0, 1);
            this.tableOverdueLoans.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableOverdueLoans.Location = new System.Drawing.Point(12, 12);
            this.tableOverdueLoans.Margin = new System.Windows.Forms.Padding(0);
            this.tableOverdueLoans.Name = "tableOverdueLoans";
            this.tableOverdueLoans.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.tableOverdueLoans.RowCount = 3;
            this.tableOverdueLoans.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableOverdueLoans.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableOverdueLoans.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableOverdueLoans.Size = new System.Drawing.Size(271, 84);
            this.tableOverdueLoans.TabIndex = 3;
            // 
            // lblOverdueLoansValue
            // 
            this.lblOverdueLoansValue.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblOverdueLoansValue.LabelStyle = Krypton.Toolkit.LabelStyle.BoldControl;
            this.lblOverdueLoansValue.Location = new System.Drawing.Point(0, 56);
            this.lblOverdueLoansValue.Margin = new System.Windows.Forms.Padding(0);
            this.lblOverdueLoansValue.Name = "lblOverdueLoansValue";
            this.lblOverdueLoansValue.Size = new System.Drawing.Size(23, 20);
            this.lblOverdueLoansValue.TabIndex = 2;
            this.lblOverdueLoansValue.Values.Text = "—";
            // 
            // picOverdueLoans
            // 
            this.picOverdueLoans.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.picOverdueLoans.Image = global::LendingSystem.Properties.Resources.circle_exclamation_point;
            this.picOverdueLoans.Location = new System.Drawing.Point(0, 2);
            this.picOverdueLoans.Margin = new System.Windows.Forms.Padding(0);
            this.picOverdueLoans.Name = "picOverdueLoans";
            this.picOverdueLoans.Size = new System.Drawing.Size(20, 20);
            this.picOverdueLoans.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.picOverdueLoans.TabIndex = 0;
            this.picOverdueLoans.TabStop = false;
            // 
            // lblOverdueLoans
            // 
            this.lblOverdueLoans.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblOverdueLoans.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblOverdueLoans.Location = new System.Drawing.Point(0, 26);
            this.lblOverdueLoans.Margin = new System.Windows.Forms.Padding(0);
            this.lblOverdueLoans.Name = "lblOverdueLoans";
            this.lblOverdueLoans.Size = new System.Drawing.Size(89, 20);
            this.lblOverdueLoans.TabIndex = 1;
            this.lblOverdueLoans.Values.Text = "Overdue loans";
            // 
            // panelActiveLoans
            // 
            this.panelActiveLoans.Controls.Add(this.tableActiveLoans);
            this.panelActiveLoans.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelActiveLoans.Location = new System.Drawing.Point(312, 6);
            this.panelActiveLoans.Margin = new System.Windows.Forms.Padding(6);
            this.panelActiveLoans.Name = "panelActiveLoans";
            this.panelActiveLoans.Padding = new System.Windows.Forms.Padding(12);
            this.panelActiveLoans.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.panelActiveLoans.Size = new System.Drawing.Size(294, 108);
            this.panelActiveLoans.TabIndex = 1;
            // 
            // tableActiveLoans
            // 
            this.tableActiveLoans.ColumnCount = 1;
            this.tableActiveLoans.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableActiveLoans.Controls.Add(this.lblActiveLoansValue, 0, 2);
            this.tableActiveLoans.Controls.Add(this.picActiveLoans, 0, 0);
            this.tableActiveLoans.Controls.Add(this.lblActiveLoans, 0, 1);
            this.tableActiveLoans.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableActiveLoans.Location = new System.Drawing.Point(12, 12);
            this.tableActiveLoans.Margin = new System.Windows.Forms.Padding(0);
            this.tableActiveLoans.Name = "tableActiveLoans";
            this.tableActiveLoans.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.tableActiveLoans.RowCount = 3;
            this.tableActiveLoans.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableActiveLoans.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableActiveLoans.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableActiveLoans.Size = new System.Drawing.Size(270, 84);
            this.tableActiveLoans.TabIndex = 1;
            // 
            // lblActiveLoansValue
            // 
            this.lblActiveLoansValue.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblActiveLoansValue.LabelStyle = Krypton.Toolkit.LabelStyle.BoldPanel;
            this.lblActiveLoansValue.Location = new System.Drawing.Point(0, 56);
            this.lblActiveLoansValue.Margin = new System.Windows.Forms.Padding(0);
            this.lblActiveLoansValue.Name = "lblActiveLoansValue";
            this.lblActiveLoansValue.Size = new System.Drawing.Size(23, 20);
            this.lblActiveLoansValue.TabIndex = 2;
            this.lblActiveLoansValue.Values.Text = "—";
            // 
            // picActiveLoans
            // 
            this.picActiveLoans.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.picActiveLoans.ErrorImage = null;
            this.picActiveLoans.Image = global::LendingSystem.Properties.Resources.wallet;
            this.picActiveLoans.Location = new System.Drawing.Point(0, 2);
            this.picActiveLoans.Margin = new System.Windows.Forms.Padding(0);
            this.picActiveLoans.Name = "picActiveLoans";
            this.picActiveLoans.Size = new System.Drawing.Size(20, 20);
            this.picActiveLoans.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.picActiveLoans.TabIndex = 0;
            this.picActiveLoans.TabStop = false;
            // 
            // lblActiveLoans
            // 
            this.lblActiveLoans.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblActiveLoans.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblActiveLoans.Location = new System.Drawing.Point(0, 26);
            this.lblActiveLoans.Margin = new System.Windows.Forms.Padding(0);
            this.lblActiveLoans.Name = "lblActiveLoans";
            this.lblActiveLoans.Size = new System.Drawing.Size(76, 20);
            this.lblActiveLoans.TabIndex = 1;
            this.lblActiveLoans.Values.Text = "Active loans";
            // 
            // panelTotalCustomers
            // 
            this.panelTotalCustomers.Controls.Add(this.tableTotalCustomers);
            this.panelTotalCustomers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelTotalCustomers.Location = new System.Drawing.Point(6, 6);
            this.panelTotalCustomers.Margin = new System.Windows.Forms.Padding(6);
            this.panelTotalCustomers.Name = "panelTotalCustomers";
            this.panelTotalCustomers.Padding = new System.Windows.Forms.Padding(12);
            this.panelTotalCustomers.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.panelTotalCustomers.Size = new System.Drawing.Size(294, 108);
            this.panelTotalCustomers.TabIndex = 0;
            // 
            // tableTotalCustomers
            // 
            this.tableTotalCustomers.ColumnCount = 1;
            this.tableTotalCustomers.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableTotalCustomers.Controls.Add(this.lblTotalCustomersValue, 0, 2);
            this.tableTotalCustomers.Controls.Add(this.picTotalCustomers, 0, 0);
            this.tableTotalCustomers.Controls.Add(this.lblTotalCustomers, 0, 1);
            this.tableTotalCustomers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableTotalCustomers.Location = new System.Drawing.Point(12, 12);
            this.tableTotalCustomers.Margin = new System.Windows.Forms.Padding(0);
            this.tableTotalCustomers.Name = "tableTotalCustomers";
            this.tableTotalCustomers.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.tableTotalCustomers.RowCount = 3;
            this.tableTotalCustomers.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableTotalCustomers.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableTotalCustomers.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableTotalCustomers.Size = new System.Drawing.Size(270, 84);
            this.tableTotalCustomers.TabIndex = 0;
            // 
            // lblTotalCustomersValue
            // 
            this.lblTotalCustomersValue.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTotalCustomersValue.LabelStyle = Krypton.Toolkit.LabelStyle.BoldPanel;
            this.lblTotalCustomersValue.Location = new System.Drawing.Point(0, 56);
            this.lblTotalCustomersValue.Margin = new System.Windows.Forms.Padding(0);
            this.lblTotalCustomersValue.Name = "lblTotalCustomersValue";
            this.lblTotalCustomersValue.Size = new System.Drawing.Size(23, 20);
            this.lblTotalCustomersValue.TabIndex = 2;
            this.lblTotalCustomersValue.Values.Text = "—";
            // 
            // picTotalCustomers
            // 
            this.picTotalCustomers.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.picTotalCustomers.Image = global::LendingSystem.Properties.Resources.users;
            this.picTotalCustomers.Location = new System.Drawing.Point(0, 2);
            this.picTotalCustomers.Margin = new System.Windows.Forms.Padding(0);
            this.picTotalCustomers.Name = "picTotalCustomers";
            this.picTotalCustomers.Size = new System.Drawing.Size(20, 20);
            this.picTotalCustomers.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.picTotalCustomers.TabIndex = 0;
            this.picTotalCustomers.TabStop = false;
            // 
            // lblTotalCustomers
            // 
            this.lblTotalCustomers.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTotalCustomers.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblTotalCustomers.Location = new System.Drawing.Point(0, 26);
            this.lblTotalCustomers.Margin = new System.Windows.Forms.Padding(0);
            this.lblTotalCustomers.Name = "lblTotalCustomers";
            this.lblTotalCustomers.Size = new System.Drawing.Size(97, 20);
            this.lblTotalCustomers.TabIndex = 1;
            this.lblTotalCustomers.Values.Text = "Total customers";
            // 
            // tableOverview
            // 
            this.tableOverview.ColumnCount = 1;
            this.tableOverview.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableOverview.Controls.Add(this.lblOverviewDescription, 0, 1);
            this.tableOverview.Controls.Add(this.lblOverview, 0, 0);
            this.tableOverview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableOverview.Location = new System.Drawing.Point(6, 0);
            this.tableOverview.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.tableOverview.Name = "tableOverview";
            this.tableOverview.RowCount = 2;
            this.tableOverview.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableOverview.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableOverview.Size = new System.Drawing.Size(907, 70);
            this.tableOverview.TabIndex = 1;
            // 
            // lblOverviewDescription
            // 
            this.lblOverviewDescription.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblOverviewDescription.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblOverviewDescription.Location = new System.Drawing.Point(0, 45);
            this.lblOverviewDescription.Margin = new System.Windows.Forms.Padding(0);
            this.lblOverviewDescription.Name = "lblOverviewDescription";
            this.lblOverviewDescription.Size = new System.Drawing.Size(336, 20);
            this.lblOverviewDescription.TabIndex = 1;
            this.lblOverviewDescription.Values.Text = "Monitor your lending operations and financial performance.";
            // 
            // lblOverview
            // 
            this.lblOverview.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblOverview.LabelStyle = Krypton.Toolkit.LabelStyle.TitlePanel;
            this.lblOverview.Location = new System.Drawing.Point(0, 5);
            this.lblOverview.Margin = new System.Windows.Forms.Padding(0);
            this.lblOverview.Name = "lblOverview";
            this.lblOverview.Size = new System.Drawing.Size(94, 29);
            this.lblOverview.TabIndex = 0;
            this.lblOverview.Values.Text = "Overview";
            // 
            // panelRequiresAttention
            // 
            this.panelRequiresAttention.Controls.Add(this.tableRequiresAttention);
            this.panelRequiresAttention.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRequiresAttention.Location = new System.Drawing.Point(6, 316);
            this.panelRequiresAttention.Margin = new System.Windows.Forms.Padding(6);
            this.panelRequiresAttention.Name = "panelRequiresAttention";
            this.panelRequiresAttention.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.panelRequiresAttention.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.panelRequiresAttention.Size = new System.Drawing.Size(907, 288);
            this.panelRequiresAttention.TabIndex = 3;
            // 
            // tableRequiresAttention
            // 
            this.tableRequiresAttention.ColumnCount = 1;
            this.tableRequiresAttention.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableRequiresAttention.Controls.Add(this.tableAttentionOverdueLoans, 0, 5);
            this.tableRequiresAttention.Controls.Add(this.tablePaymentsDueToday, 0, 4);
            this.tableRequiresAttention.Controls.Add(this.tablePendingDisbursement, 0, 3);
            this.tableRequiresAttention.Controls.Add(this.tableAwaitingApproval, 0, 2);
            this.tableRequiresAttention.Controls.Add(this.tablePendingApplications, 0, 1);
            this.tableRequiresAttention.Controls.Add(this.lblRequiresAttention, 0, 0);
            this.tableRequiresAttention.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableRequiresAttention.Location = new System.Drawing.Point(16, 12);
            this.tableRequiresAttention.Margin = new System.Windows.Forms.Padding(0);
            this.tableRequiresAttention.Name = "tableRequiresAttention";
            this.tableRequiresAttention.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.tableRequiresAttention.RowCount = 6;
            this.tableRequiresAttention.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableRequiresAttention.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tableRequiresAttention.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tableRequiresAttention.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tableRequiresAttention.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tableRequiresAttention.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tableRequiresAttention.Size = new System.Drawing.Size(875, 264);
            this.tableRequiresAttention.TabIndex = 0;
            // 
            // tableAttentionOverdueLoans
            // 
            this.tableAttentionOverdueLoans.ColumnCount = 4;
            this.tableAttentionOverdueLoans.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tableAttentionOverdueLoans.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableAttentionOverdueLoans.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 70F));
            this.tableAttentionOverdueLoans.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableAttentionOverdueLoans.Controls.Add(this.lblAttentionOverdueLoansValue, 2, 0);
            this.tableAttentionOverdueLoans.Controls.Add(this.kryptonPictureBox7, 0, 0);
            this.tableAttentionOverdueLoans.Controls.Add(this.lblAttentionOverdueLoans, 1, 0);
            this.tableAttentionOverdueLoans.Controls.Add(this.picOverdueLoansArrow, 3, 0);
            this.tableAttentionOverdueLoans.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableAttentionOverdueLoans.Location = new System.Drawing.Point(0, 216);
            this.tableAttentionOverdueLoans.Margin = new System.Windows.Forms.Padding(0);
            this.tableAttentionOverdueLoans.Name = "tableAttentionOverdueLoans";
            this.tableAttentionOverdueLoans.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.tableAttentionOverdueLoans.RowCount = 1;
            this.tableAttentionOverdueLoans.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableAttentionOverdueLoans.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tableAttentionOverdueLoans.Size = new System.Drawing.Size(875, 48);
            this.tableAttentionOverdueLoans.TabIndex = 8;
            // 
            // lblAttentionOverdueLoansValue
            // 
            this.lblAttentionOverdueLoansValue.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblAttentionOverdueLoansValue.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblAttentionOverdueLoansValue.Location = new System.Drawing.Point(822, 14);
            this.lblAttentionOverdueLoansValue.Margin = new System.Windows.Forms.Padding(0);
            this.lblAttentionOverdueLoansValue.Name = "lblAttentionOverdueLoansValue";
            this.lblAttentionOverdueLoansValue.Size = new System.Drawing.Size(23, 20);
            this.lblAttentionOverdueLoansValue.TabIndex = 2;
            this.lblAttentionOverdueLoansValue.Values.Text = "—";
            // 
            // kryptonPictureBox7
            // 
            this.kryptonPictureBox7.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.kryptonPictureBox7.Image = global::LendingSystem.Properties.Resources.circle_exclamation_point;
            this.kryptonPictureBox7.Location = new System.Drawing.Point(8, 14);
            this.kryptonPictureBox7.Name = "kryptonPictureBox7";
            this.kryptonPictureBox7.Size = new System.Drawing.Size(20, 20);
            this.kryptonPictureBox7.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.kryptonPictureBox7.TabIndex = 0;
            this.kryptonPictureBox7.TabStop = false;
            // 
            // lblAttentionOverdueLoans
            // 
            this.lblAttentionOverdueLoans.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblAttentionOverdueLoans.Location = new System.Drawing.Point(36, 14);
            this.lblAttentionOverdueLoans.Margin = new System.Windows.Forms.Padding(0);
            this.lblAttentionOverdueLoans.Name = "lblAttentionOverdueLoans";
            this.lblAttentionOverdueLoans.Size = new System.Drawing.Size(89, 20);
            this.lblAttentionOverdueLoans.TabIndex = 1;
            this.lblAttentionOverdueLoans.Values.Text = "Overdue loans";
            // 
            // picOverdueLoansArrow
            // 
            this.picOverdueLoansArrow.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.picOverdueLoansArrow.Image = global::LendingSystem.Properties.Resources.chevron_right;
            this.picOverdueLoansArrow.Location = new System.Drawing.Point(850, 14);
            this.picOverdueLoansArrow.Name = "picOverdueLoansArrow";
            this.picOverdueLoansArrow.Size = new System.Drawing.Size(20, 20);
            this.picOverdueLoansArrow.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.picOverdueLoansArrow.TabIndex = 3;
            this.picOverdueLoansArrow.TabStop = false;
            // 
            // tablePaymentsDueToday
            // 
            this.tablePaymentsDueToday.ColumnCount = 4;
            this.tablePaymentsDueToday.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tablePaymentsDueToday.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tablePaymentsDueToday.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 70F));
            this.tablePaymentsDueToday.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tablePaymentsDueToday.Controls.Add(this.lblPaymentsDueTodayValue, 2, 0);
            this.tablePaymentsDueToday.Controls.Add(this.kryptonPictureBox5, 0, 0);
            this.tablePaymentsDueToday.Controls.Add(this.lblPaymentsDueToday, 1, 0);
            this.tablePaymentsDueToday.Controls.Add(this.picPaymentsDueTodayArrow, 3, 0);
            this.tablePaymentsDueToday.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tablePaymentsDueToday.Location = new System.Drawing.Point(0, 172);
            this.tablePaymentsDueToday.Margin = new System.Windows.Forms.Padding(0);
            this.tablePaymentsDueToday.Name = "tablePaymentsDueToday";
            this.tablePaymentsDueToday.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.tablePaymentsDueToday.RowCount = 1;
            this.tablePaymentsDueToday.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tablePaymentsDueToday.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tablePaymentsDueToday.Size = new System.Drawing.Size(875, 44);
            this.tablePaymentsDueToday.TabIndex = 6;
            // 
            // lblPaymentsDueTodayValue
            // 
            this.lblPaymentsDueTodayValue.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblPaymentsDueTodayValue.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblPaymentsDueTodayValue.Location = new System.Drawing.Point(822, 12);
            this.lblPaymentsDueTodayValue.Margin = new System.Windows.Forms.Padding(0);
            this.lblPaymentsDueTodayValue.Name = "lblPaymentsDueTodayValue";
            this.lblPaymentsDueTodayValue.Size = new System.Drawing.Size(23, 20);
            this.lblPaymentsDueTodayValue.TabIndex = 2;
            this.lblPaymentsDueTodayValue.Values.Text = "—";
            // 
            // kryptonPictureBox5
            // 
            this.kryptonPictureBox5.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.kryptonPictureBox5.Image = global::LendingSystem.Properties.Resources.calendar_clock;
            this.kryptonPictureBox5.Location = new System.Drawing.Point(8, 12);
            this.kryptonPictureBox5.Name = "kryptonPictureBox5";
            this.kryptonPictureBox5.Size = new System.Drawing.Size(20, 20);
            this.kryptonPictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.kryptonPictureBox5.TabIndex = 0;
            this.kryptonPictureBox5.TabStop = false;
            // 
            // lblPaymentsDueToday
            // 
            this.lblPaymentsDueToday.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblPaymentsDueToday.Location = new System.Drawing.Point(36, 12);
            this.lblPaymentsDueToday.Margin = new System.Windows.Forms.Padding(0);
            this.lblPaymentsDueToday.Name = "lblPaymentsDueToday";
            this.lblPaymentsDueToday.Size = new System.Drawing.Size(122, 20);
            this.lblPaymentsDueToday.TabIndex = 1;
            this.lblPaymentsDueToday.Values.Text = "Payments due today";
            // 
            // picPaymentsDueTodayArrow
            // 
            this.picPaymentsDueTodayArrow.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.picPaymentsDueTodayArrow.Image = global::LendingSystem.Properties.Resources.chevron_right;
            this.picPaymentsDueTodayArrow.Location = new System.Drawing.Point(850, 12);
            this.picPaymentsDueTodayArrow.Name = "picPaymentsDueTodayArrow";
            this.picPaymentsDueTodayArrow.Size = new System.Drawing.Size(20, 20);
            this.picPaymentsDueTodayArrow.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.picPaymentsDueTodayArrow.TabIndex = 3;
            this.picPaymentsDueTodayArrow.TabStop = false;
            // 
            // tablePendingDisbursement
            // 
            this.tablePendingDisbursement.ColumnCount = 4;
            this.tablePendingDisbursement.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tablePendingDisbursement.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tablePendingDisbursement.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 70F));
            this.tablePendingDisbursement.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tablePendingDisbursement.Controls.Add(this.lblPendingDisbursementValue, 2, 0);
            this.tablePendingDisbursement.Controls.Add(this.kryptonPictureBox3, 0, 0);
            this.tablePendingDisbursement.Controls.Add(this.lblPendingDisbursement, 1, 0);
            this.tablePendingDisbursement.Controls.Add(this.picPendingDisbursementArrow, 3, 0);
            this.tablePendingDisbursement.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tablePendingDisbursement.Location = new System.Drawing.Point(0, 128);
            this.tablePendingDisbursement.Margin = new System.Windows.Forms.Padding(0);
            this.tablePendingDisbursement.Name = "tablePendingDisbursement";
            this.tablePendingDisbursement.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.tablePendingDisbursement.RowCount = 1;
            this.tablePendingDisbursement.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tablePendingDisbursement.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tablePendingDisbursement.Size = new System.Drawing.Size(875, 44);
            this.tablePendingDisbursement.TabIndex = 4;
            // 
            // lblPendingDisbursementValue
            // 
            this.lblPendingDisbursementValue.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblPendingDisbursementValue.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblPendingDisbursementValue.Location = new System.Drawing.Point(822, 12);
            this.lblPendingDisbursementValue.Margin = new System.Windows.Forms.Padding(0);
            this.lblPendingDisbursementValue.Name = "lblPendingDisbursementValue";
            this.lblPendingDisbursementValue.Size = new System.Drawing.Size(23, 20);
            this.lblPendingDisbursementValue.TabIndex = 2;
            this.lblPendingDisbursementValue.Values.Text = "—";
            // 
            // kryptonPictureBox3
            // 
            this.kryptonPictureBox3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.kryptonPictureBox3.Image = global::LendingSystem.Properties.Resources.banknote;
            this.kryptonPictureBox3.Location = new System.Drawing.Point(8, 12);
            this.kryptonPictureBox3.Name = "kryptonPictureBox3";
            this.kryptonPictureBox3.Size = new System.Drawing.Size(20, 20);
            this.kryptonPictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.kryptonPictureBox3.TabIndex = 0;
            this.kryptonPictureBox3.TabStop = false;
            // 
            // lblPendingDisbursement
            // 
            this.lblPendingDisbursement.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblPendingDisbursement.Location = new System.Drawing.Point(36, 12);
            this.lblPendingDisbursement.Margin = new System.Windows.Forms.Padding(0);
            this.lblPendingDisbursement.Name = "lblPendingDisbursement";
            this.lblPendingDisbursement.Size = new System.Drawing.Size(133, 20);
            this.lblPendingDisbursement.TabIndex = 1;
            this.lblPendingDisbursement.Values.Text = "Pending disbursement";
            // 
            // picPendingDisbursementArrow
            // 
            this.picPendingDisbursementArrow.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.picPendingDisbursementArrow.Image = global::LendingSystem.Properties.Resources.chevron_right;
            this.picPendingDisbursementArrow.Location = new System.Drawing.Point(850, 12);
            this.picPendingDisbursementArrow.Name = "picPendingDisbursementArrow";
            this.picPendingDisbursementArrow.Size = new System.Drawing.Size(20, 20);
            this.picPendingDisbursementArrow.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.picPendingDisbursementArrow.TabIndex = 3;
            this.picPendingDisbursementArrow.TabStop = false;
            // 
            // tableAwaitingApproval
            // 
            this.tableAwaitingApproval.ColumnCount = 4;
            this.tableAwaitingApproval.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tableAwaitingApproval.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableAwaitingApproval.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 70F));
            this.tableAwaitingApproval.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableAwaitingApproval.Controls.Add(this.lblAwaitingApprovalValue, 2, 0);
            this.tableAwaitingApproval.Controls.Add(this.kryptonPictureBox1, 0, 0);
            this.tableAwaitingApproval.Controls.Add(this.lblAwaitingApproval, 1, 0);
            this.tableAwaitingApproval.Controls.Add(this.picWaitingApprovalArrow, 3, 0);
            this.tableAwaitingApproval.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableAwaitingApproval.Location = new System.Drawing.Point(0, 84);
            this.tableAwaitingApproval.Margin = new System.Windows.Forms.Padding(0);
            this.tableAwaitingApproval.Name = "tableAwaitingApproval";
            this.tableAwaitingApproval.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.tableAwaitingApproval.RowCount = 1;
            this.tableAwaitingApproval.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableAwaitingApproval.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tableAwaitingApproval.Size = new System.Drawing.Size(875, 44);
            this.tableAwaitingApproval.TabIndex = 2;
            // 
            // lblAwaitingApprovalValue
            // 
            this.lblAwaitingApprovalValue.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblAwaitingApprovalValue.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblAwaitingApprovalValue.Location = new System.Drawing.Point(822, 12);
            this.lblAwaitingApprovalValue.Margin = new System.Windows.Forms.Padding(0);
            this.lblAwaitingApprovalValue.Name = "lblAwaitingApprovalValue";
            this.lblAwaitingApprovalValue.Size = new System.Drawing.Size(23, 20);
            this.lblAwaitingApprovalValue.TabIndex = 2;
            this.lblAwaitingApprovalValue.Values.Text = "—";
            // 
            // kryptonPictureBox1
            // 
            this.kryptonPictureBox1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.kryptonPictureBox1.Image = global::LendingSystem.Properties.Resources.clipboard_check;
            this.kryptonPictureBox1.Location = new System.Drawing.Point(8, 12);
            this.kryptonPictureBox1.Name = "kryptonPictureBox1";
            this.kryptonPictureBox1.Size = new System.Drawing.Size(20, 20);
            this.kryptonPictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.kryptonPictureBox1.TabIndex = 0;
            this.kryptonPictureBox1.TabStop = false;
            // 
            // lblAwaitingApproval
            // 
            this.lblAwaitingApproval.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblAwaitingApproval.Location = new System.Drawing.Point(36, 12);
            this.lblAwaitingApproval.Margin = new System.Windows.Forms.Padding(0);
            this.lblAwaitingApproval.Name = "lblAwaitingApproval";
            this.lblAwaitingApproval.Size = new System.Drawing.Size(109, 20);
            this.lblAwaitingApproval.TabIndex = 1;
            this.lblAwaitingApproval.Values.Text = "Awaiting approval";
            // 
            // picWaitingApprovalArrow
            // 
            this.picWaitingApprovalArrow.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.picWaitingApprovalArrow.Image = global::LendingSystem.Properties.Resources.chevron_right;
            this.picWaitingApprovalArrow.Location = new System.Drawing.Point(850, 12);
            this.picWaitingApprovalArrow.Name = "picWaitingApprovalArrow";
            this.picWaitingApprovalArrow.Size = new System.Drawing.Size(20, 20);
            this.picWaitingApprovalArrow.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.picWaitingApprovalArrow.TabIndex = 3;
            this.picWaitingApprovalArrow.TabStop = false;
            // 
            // tablePendingApplications
            // 
            this.tablePendingApplications.ColumnCount = 4;
            this.tablePendingApplications.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tablePendingApplications.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tablePendingApplications.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 70F));
            this.tablePendingApplications.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tablePendingApplications.Controls.Add(this.lblPendingApplicationsValue, 2, 0);
            this.tablePendingApplications.Controls.Add(this.picPendingApplications, 0, 0);
            this.tablePendingApplications.Controls.Add(this.lblPendingApplications, 1, 0);
            this.tablePendingApplications.Controls.Add(this.picPendingApplicationsArrow, 3, 0);
            this.tablePendingApplications.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tablePendingApplications.Location = new System.Drawing.Point(0, 40);
            this.tablePendingApplications.Margin = new System.Windows.Forms.Padding(0);
            this.tablePendingApplications.Name = "tablePendingApplications";
            this.tablePendingApplications.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.tablePendingApplications.RowCount = 1;
            this.tablePendingApplications.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tablePendingApplications.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tablePendingApplications.Size = new System.Drawing.Size(875, 44);
            this.tablePendingApplications.TabIndex = 0;
            // 
            // lblPendingApplicationsValue
            // 
            this.lblPendingApplicationsValue.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblPendingApplicationsValue.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblPendingApplicationsValue.Location = new System.Drawing.Point(822, 12);
            this.lblPendingApplicationsValue.Margin = new System.Windows.Forms.Padding(0);
            this.lblPendingApplicationsValue.Name = "lblPendingApplicationsValue";
            this.lblPendingApplicationsValue.Size = new System.Drawing.Size(23, 20);
            this.lblPendingApplicationsValue.TabIndex = 2;
            this.lblPendingApplicationsValue.Values.Text = "—";
            // 
            // picPendingApplications
            // 
            this.picPendingApplications.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.picPendingApplications.Image = global::LendingSystem.Properties.Resources.file_clock;
            this.picPendingApplications.Location = new System.Drawing.Point(8, 12);
            this.picPendingApplications.Name = "picPendingApplications";
            this.picPendingApplications.Size = new System.Drawing.Size(20, 20);
            this.picPendingApplications.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.picPendingApplications.TabIndex = 0;
            this.picPendingApplications.TabStop = false;
            // 
            // lblPendingApplications
            // 
            this.lblPendingApplications.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblPendingApplications.Location = new System.Drawing.Point(36, 12);
            this.lblPendingApplications.Margin = new System.Windows.Forms.Padding(0);
            this.lblPendingApplications.Name = "lblPendingApplications";
            this.lblPendingApplications.Size = new System.Drawing.Size(124, 20);
            this.lblPendingApplications.TabIndex = 1;
            this.lblPendingApplications.Values.Text = "Pending applications";
            // 
            // picPendingApplicationsArrow
            // 
            this.picPendingApplicationsArrow.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.picPendingApplicationsArrow.Image = global::LendingSystem.Properties.Resources.chevron_right;
            this.picPendingApplicationsArrow.Location = new System.Drawing.Point(850, 12);
            this.picPendingApplicationsArrow.Name = "picPendingApplicationsArrow";
            this.picPendingApplicationsArrow.Size = new System.Drawing.Size(20, 20);
            this.picPendingApplicationsArrow.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.picPendingApplicationsArrow.TabIndex = 3;
            this.picPendingApplicationsArrow.TabStop = false;
            // 
            // lblRequiresAttention
            // 
            this.lblRequiresAttention.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblRequiresAttention.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblRequiresAttention.Location = new System.Drawing.Point(0, 10);
            this.lblRequiresAttention.Margin = new System.Windows.Forms.Padding(0);
            this.lblRequiresAttention.Name = "lblRequiresAttention";
            this.lblRequiresAttention.Size = new System.Drawing.Size(112, 20);
            this.lblRequiresAttention.TabIndex = 9;
            this.lblRequiresAttention.Values.Text = "Requires Attention";
            // 
            // tableFinancialCharts
            // 
            this.tableFinancialCharts.ColumnCount = 2;
            this.tableFinancialCharts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableFinancialCharts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableFinancialCharts.Controls.Add(this.panelFinancialPerformance, 0, 0);
            this.tableFinancialCharts.Controls.Add(this.panelPortfolioStatus, 1, 0);
            this.tableFinancialCharts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableFinancialCharts.Location = new System.Drawing.Point(0, 610);
            this.tableFinancialCharts.Margin = new System.Windows.Forms.Padding(0);
            this.tableFinancialCharts.Name = "tableFinancialCharts";
            this.tableFinancialCharts.RowCount = 1;
            this.tableFinancialCharts.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableFinancialCharts.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableFinancialCharts.Size = new System.Drawing.Size(919, 350);
            this.tableFinancialCharts.TabIndex = 6;
            // 
            // panelFinancialPerformance
            // 
            this.panelFinancialPerformance.Controls.Add(this.chartFinancialPerformance);
            this.panelFinancialPerformance.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelFinancialPerformance.Location = new System.Drawing.Point(6, 6);
            this.panelFinancialPerformance.Margin = new System.Windows.Forms.Padding(6);
            this.panelFinancialPerformance.Name = "panelFinancialPerformance";
            this.panelFinancialPerformance.Padding = new System.Windows.Forms.Padding(12);
            this.panelFinancialPerformance.Size = new System.Drawing.Size(447, 338);
            this.panelFinancialPerformance.TabIndex = 0;
            // 
            // chartFinancialPerformance
            // 
            chartArea1.Name = "ChartArea1";
            this.chartFinancialPerformance.ChartAreas.Add(chartArea1);
            this.chartFinancialPerformance.Dock = System.Windows.Forms.DockStyle.Fill;
            legend1.Name = "Legend1";
            this.chartFinancialPerformance.Legends.Add(legend1);
            this.chartFinancialPerformance.Location = new System.Drawing.Point(12, 12);
            this.chartFinancialPerformance.Name = "chartFinancialPerformance";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Disbursements";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Collections";
            this.chartFinancialPerformance.Series.Add(series1);
            this.chartFinancialPerformance.Series.Add(series2);
            this.chartFinancialPerformance.Size = new System.Drawing.Size(423, 314);
            this.chartFinancialPerformance.TabIndex = 0;
            this.chartFinancialPerformance.Text = "chart1";
            title1.Alignment = System.Drawing.ContentAlignment.MiddleLeft;
            title1.Name = "titleFinancialPerformance";
            title1.Text = "Disbursements vs. Collections";
            this.chartFinancialPerformance.Titles.Add(title1);
            // 
            // panelPortfolioStatus
            // 
            this.panelPortfolioStatus.Controls.Add(this.chartPortfolioStatus);
            this.panelPortfolioStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelPortfolioStatus.Location = new System.Drawing.Point(465, 6);
            this.panelPortfolioStatus.Margin = new System.Windows.Forms.Padding(6);
            this.panelPortfolioStatus.Name = "panelPortfolioStatus";
            this.panelPortfolioStatus.Padding = new System.Windows.Forms.Padding(12);
            this.panelPortfolioStatus.Size = new System.Drawing.Size(448, 338);
            this.panelPortfolioStatus.TabIndex = 1;
            // 
            // chartPortfolioStatus
            // 
            chartArea2.Name = "ChartArea1";
            this.chartPortfolioStatus.ChartAreas.Add(chartArea2);
            this.chartPortfolioStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            legend2.Name = "Legend1";
            this.chartPortfolioStatus.Legends.Add(legend2);
            this.chartPortfolioStatus.Location = new System.Drawing.Point(12, 12);
            this.chartPortfolioStatus.Name = "chartPortfolioStatus";
            series3.ChartArea = "ChartArea1";
            series3.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Doughnut;
            series3.Legend = "Legend1";
            series3.Name = "Portfolio";
            this.chartPortfolioStatus.Series.Add(series3);
            this.chartPortfolioStatus.Size = new System.Drawing.Size(424, 314);
            this.chartPortfolioStatus.TabIndex = 1;
            this.chartPortfolioStatus.Text = "chart1";
            title2.Alignment = System.Drawing.ContentAlignment.MiddleLeft;
            title2.Name = "titlePortfolioStatus";
            title2.Text = "Loan Portfolio Status";
            this.chartPortfolioStatus.Titles.Add(title2);
            // 
            // panelOverdueLoansList
            // 
            this.panelOverdueLoansList.Controls.Add(this.tableOverdueLoansList);
            this.panelOverdueLoansList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelOverdueLoansList.Location = new System.Drawing.Point(6, 966);
            this.panelOverdueLoansList.Margin = new System.Windows.Forms.Padding(6);
            this.panelOverdueLoansList.Name = "panelOverdueLoansList";
            this.panelOverdueLoansList.Padding = new System.Windows.Forms.Padding(12);
            this.panelOverdueLoansList.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.panelOverdueLoansList.Size = new System.Drawing.Size(907, 248);
            this.panelOverdueLoansList.TabIndex = 8;
            // 
            // tableOverdueLoansList
            // 
            this.tableOverdueLoansList.ColumnCount = 1;
            this.tableOverdueLoansList.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableOverdueLoansList.Controls.Add(this.tableOverdueHeader, 0, 0);
            this.tableOverdueLoansList.Controls.Add(this.dgvOverdueLoans, 0, 1);
            this.tableOverdueLoansList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableOverdueLoansList.Location = new System.Drawing.Point(12, 12);
            this.tableOverdueLoansList.Margin = new System.Windows.Forms.Padding(0);
            this.tableOverdueLoansList.Name = "tableOverdueLoansList";
            this.tableOverdueLoansList.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.tableOverdueLoansList.RowCount = 2;
            this.tableOverdueLoansList.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableOverdueLoansList.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableOverdueLoansList.Size = new System.Drawing.Size(883, 224);
            this.tableOverdueLoansList.TabIndex = 0;
            // 
            // tableOverdueHeader
            // 
            this.tableOverdueHeader.ColumnCount = 2;
            this.tableOverdueHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableOverdueHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tableOverdueHeader.Controls.Add(this.lblOverdueLoansTitle, 0, 0);
            this.tableOverdueHeader.Controls.Add(this.btnViewAllOverdue, 1, 0);
            this.tableOverdueHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableOverdueHeader.Location = new System.Drawing.Point(0, 0);
            this.tableOverdueHeader.Margin = new System.Windows.Forms.Padding(0);
            this.tableOverdueHeader.Name = "tableOverdueHeader";
            this.tableOverdueHeader.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.tableOverdueHeader.RowCount = 1;
            this.tableOverdueHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableOverdueHeader.Size = new System.Drawing.Size(883, 40);
            this.tableOverdueHeader.TabIndex = 0;
            // 
            // lblOverdueLoansTitle
            // 
            this.lblOverdueLoansTitle.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblOverdueLoansTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblOverdueLoansTitle.Location = new System.Drawing.Point(3, 10);
            this.lblOverdueLoansTitle.Name = "lblOverdueLoansTitle";
            this.lblOverdueLoansTitle.Size = new System.Drawing.Size(92, 20);
            this.lblOverdueLoansTitle.TabIndex = 0;
            this.lblOverdueLoansTitle.Values.Text = "Overdue Loans";
            // 
            // btnViewAllOverdue
            // 
            this.btnViewAllOverdue.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnViewAllOverdue.ButtonStyle = Krypton.Toolkit.ButtonStyle.Alternate;
            this.btnViewAllOverdue.Location = new System.Drawing.Point(790, 7);
            this.btnViewAllOverdue.Name = "btnViewAllOverdue";
            this.btnViewAllOverdue.Size = new System.Drawing.Size(90, 25);
            this.btnViewAllOverdue.TabIndex = 1;
            this.btnViewAllOverdue.Values.Text = "View All";
            // 
            // dgvOverdueLoans
            // 
            this.dgvOverdueLoans.AllowUserToAddRows = false;
            this.dgvOverdueLoans.AllowUserToDeleteRows = false;
            this.dgvOverdueLoans.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOverdueLoans.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvOverdueLoans.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOverdueLoans.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colBorrower,
            this.colOverdueAmount,
            this.colDaysLate});
            this.dgvOverdueLoans.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOverdueLoans.Location = new System.Drawing.Point(0, 40);
            this.dgvOverdueLoans.Margin = new System.Windows.Forms.Padding(0);
            this.dgvOverdueLoans.MultiSelect = false;
            this.dgvOverdueLoans.Name = "dgvOverdueLoans";
            this.dgvOverdueLoans.ReadOnly = true;
            this.dgvOverdueLoans.RowHeadersVisible = false;
            this.dgvOverdueLoans.RowTemplate.Height = 36;
            this.dgvOverdueLoans.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOverdueLoans.Size = new System.Drawing.Size(883, 184);
            this.dgvOverdueLoans.TabIndex = 2;
            // 
            // colBorrower
            // 
            this.colBorrower.FillWeight = 45F;
            this.colBorrower.HeaderText = "Borrower";
            this.colBorrower.Name = "colBorrower";
            this.colBorrower.ReadOnly = true;
            // 
            // colOverdueAmount
            // 
            this.colOverdueAmount.FillWeight = 35F;
            this.colOverdueAmount.HeaderText = "Overdue Amount";
            this.colOverdueAmount.Name = "colOverdueAmount";
            this.colOverdueAmount.ReadOnly = true;
            // 
            // colDaysLate
            // 
            this.colDaysLate.FillWeight = 20F;
            this.colDaysLate.HeaderText = "Days Late";
            this.colDaysLate.Name = "colDaysLate";
            this.colDaysLate.ReadOnly = true;
            // 
            // DashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 661);
            this.Controls.Add(this.panelDashboard);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "DashboardForm";
            this.Text = "DashboardForm";
            ((System.ComponentModel.ISupportInitialize)(this.panelDashboard)).EndInit();
            this.panelDashboard.ResumeLayout(false);
            this.tableDashboard.ResumeLayout(false);
            this.tableSummaryCards.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelOutstandingPrincipal)).EndInit();
            this.panelOutstandingPrincipal.ResumeLayout(false);
            this.tableOutstandingPrincipal.ResumeLayout(false);
            this.tableOutstandingPrincipal.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picOutstandingPrincipal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelTotalCollected)).EndInit();
            this.panelTotalCollected.ResumeLayout(false);
            this.tableTotalCollected.ResumeLayout(false);
            this.tableTotalCollected.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picTotalCollected)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelTotalDisbursed)).EndInit();
            this.panelTotalDisbursed.ResumeLayout(false);
            this.tableTotalDisbursed.ResumeLayout(false);
            this.tableTotalDisbursed.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picTotalDisbursed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelOverdueLoans)).EndInit();
            this.panelOverdueLoans.ResumeLayout(false);
            this.tableOverdueLoans.ResumeLayout(false);
            this.tableOverdueLoans.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picOverdueLoans)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelActiveLoans)).EndInit();
            this.panelActiveLoans.ResumeLayout(false);
            this.tableActiveLoans.ResumeLayout(false);
            this.tableActiveLoans.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picActiveLoans)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelTotalCustomers)).EndInit();
            this.panelTotalCustomers.ResumeLayout(false);
            this.tableTotalCustomers.ResumeLayout(false);
            this.tableTotalCustomers.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picTotalCustomers)).EndInit();
            this.tableOverview.ResumeLayout(false);
            this.tableOverview.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelRequiresAttention)).EndInit();
            this.panelRequiresAttention.ResumeLayout(false);
            this.tableRequiresAttention.ResumeLayout(false);
            this.tableRequiresAttention.PerformLayout();
            this.tableAttentionOverdueLoans.ResumeLayout(false);
            this.tableAttentionOverdueLoans.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPictureBox7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picOverdueLoansArrow)).EndInit();
            this.tablePaymentsDueToday.ResumeLayout(false);
            this.tablePaymentsDueToday.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPictureBox5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPaymentsDueTodayArrow)).EndInit();
            this.tablePendingDisbursement.ResumeLayout(false);
            this.tablePendingDisbursement.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPendingDisbursementArrow)).EndInit();
            this.tableAwaitingApproval.ResumeLayout(false);
            this.tableAwaitingApproval.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picWaitingApprovalArrow)).EndInit();
            this.tablePendingApplications.ResumeLayout(false);
            this.tablePendingApplications.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPendingApplications)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPendingApplicationsArrow)).EndInit();
            this.tableFinancialCharts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelFinancialPerformance)).EndInit();
            this.panelFinancialPerformance.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartFinancialPerformance)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelPortfolioStatus)).EndInit();
            this.panelPortfolioStatus.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartPortfolioStatus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelOverdueLoansList)).EndInit();
            this.panelOverdueLoansList.ResumeLayout(false);
            this.tableOverdueLoansList.ResumeLayout(false);
            this.tableOverdueHeader.ResumeLayout(false);
            this.tableOverdueHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOverdueLoans)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Krypton.Toolkit.KryptonPanel panelDashboard;
        private Krypton.Toolkit.KryptonTableLayoutPanel tableDashboard;
        private Krypton.Toolkit.KryptonTableLayoutPanel tableSummaryCards;
        private Krypton.Toolkit.KryptonPanel panelOutstandingPrincipal;
        private Krypton.Toolkit.KryptonPanel panelTotalCollected;
        private Krypton.Toolkit.KryptonPanel panelTotalDisbursed;
        private Krypton.Toolkit.KryptonPanel panelOverdueLoans;
        private Krypton.Toolkit.KryptonPanel panelActiveLoans;
        private Krypton.Toolkit.KryptonPanel panelTotalCustomers;
        private Krypton.Toolkit.KryptonTableLayoutPanel tableTotalCustomers;
        private Krypton.Toolkit.KryptonPictureBox picTotalCustomers;
        private Krypton.Toolkit.KryptonTableLayoutPanel tableOutstandingPrincipal;
        private Krypton.Toolkit.KryptonLabel lblOutstandingPrincipalValue;
        private Krypton.Toolkit.KryptonPictureBox picOutstandingPrincipal;
        private Krypton.Toolkit.KryptonLabel lblOutstandingPrincipal;
        private Krypton.Toolkit.KryptonTableLayoutPanel tableTotalCollected;
        private Krypton.Toolkit.KryptonLabel lblTotalCollectedValue;
        private Krypton.Toolkit.KryptonPictureBox picTotalCollected;
        private Krypton.Toolkit.KryptonLabel lblTotalCollected;
        private Krypton.Toolkit.KryptonTableLayoutPanel tableTotalDisbursed;
        private Krypton.Toolkit.KryptonLabel lblTotalDisbursedValue;
        private Krypton.Toolkit.KryptonPictureBox picTotalDisbursed;
        private Krypton.Toolkit.KryptonLabel lblTotalDisbursed;
        private Krypton.Toolkit.KryptonTableLayoutPanel tableOverdueLoans;
        private Krypton.Toolkit.KryptonLabel lblOverdueLoansValue;
        private Krypton.Toolkit.KryptonPictureBox picOverdueLoans;
        private Krypton.Toolkit.KryptonLabel lblOverdueLoans;
        private Krypton.Toolkit.KryptonTableLayoutPanel tableActiveLoans;
        private Krypton.Toolkit.KryptonLabel lblActiveLoansValue;
        private Krypton.Toolkit.KryptonPictureBox picActiveLoans;
        private Krypton.Toolkit.KryptonLabel lblActiveLoans;
        private Krypton.Toolkit.KryptonLabel lblTotalCustomersValue;
        private Krypton.Toolkit.KryptonLabel lblTotalCustomers;
        private Krypton.Toolkit.KryptonTableLayoutPanel tableOverview;
        private Krypton.Toolkit.KryptonLabel lblOverviewDescription;
        private Krypton.Toolkit.KryptonLabel lblOverview;
        private Krypton.Toolkit.KryptonPanel panelRequiresAttention;
        private Krypton.Toolkit.KryptonTableLayoutPanel tableRequiresAttention;
        private Krypton.Toolkit.KryptonTableLayoutPanel tablePendingApplications;
        private Krypton.Toolkit.KryptonLabel lblPendingApplicationsValue;
        private Krypton.Toolkit.KryptonPictureBox picPendingApplications;
        private Krypton.Toolkit.KryptonLabel lblPendingApplications;
        private Krypton.Toolkit.KryptonPictureBox picPendingApplicationsArrow;
        private Krypton.Toolkit.KryptonTableLayoutPanel tableAwaitingApproval;
        private Krypton.Toolkit.KryptonLabel lblAwaitingApprovalValue;
        private Krypton.Toolkit.KryptonPictureBox kryptonPictureBox1;
        private Krypton.Toolkit.KryptonLabel lblAwaitingApproval;
        private Krypton.Toolkit.KryptonPictureBox picWaitingApprovalArrow;
        private Krypton.Toolkit.KryptonTableLayoutPanel tableAttentionOverdueLoans;
        private Krypton.Toolkit.KryptonLabel lblAttentionOverdueLoansValue;
        private Krypton.Toolkit.KryptonPictureBox kryptonPictureBox7;
        private Krypton.Toolkit.KryptonLabel lblAttentionOverdueLoans;
        private Krypton.Toolkit.KryptonPictureBox picOverdueLoansArrow;
        private Krypton.Toolkit.KryptonTableLayoutPanel tablePaymentsDueToday;
        private Krypton.Toolkit.KryptonLabel lblPaymentsDueTodayValue;
        private Krypton.Toolkit.KryptonPictureBox kryptonPictureBox5;
        private Krypton.Toolkit.KryptonLabel lblPaymentsDueToday;
        private Krypton.Toolkit.KryptonPictureBox picPaymentsDueTodayArrow;
        private Krypton.Toolkit.KryptonTableLayoutPanel tablePendingDisbursement;
        private Krypton.Toolkit.KryptonLabel lblPendingDisbursementValue;
        private Krypton.Toolkit.KryptonPictureBox kryptonPictureBox3;
        private Krypton.Toolkit.KryptonLabel lblPendingDisbursement;
        private Krypton.Toolkit.KryptonPictureBox picPendingDisbursementArrow;
        private Krypton.Toolkit.KryptonLabel lblRequiresAttention;
        private Krypton.Toolkit.KryptonTableLayoutPanel tableFinancialCharts;
        private Krypton.Toolkit.KryptonPanel panelFinancialPerformance;
        private Krypton.Toolkit.KryptonPanel panelPortfolioStatus;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFinancialPerformance;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartPortfolioStatus;
        private Krypton.Toolkit.KryptonPanel panelOverdueLoansList;
        private Krypton.Toolkit.KryptonTableLayoutPanel tableOverdueLoansList;
        private Krypton.Toolkit.KryptonTableLayoutPanel tableOverdueHeader;
        private Krypton.Toolkit.KryptonLabel lblOverdueLoansTitle;
        private Krypton.Toolkit.KryptonButton btnViewAllOverdue;
        private Krypton.Toolkit.KryptonDataGridView dgvOverdueLoans;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBorrower;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOverdueAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDaysLate;
    }
}
namespace LendingSystem.Forms.Shell
{
    partial class NewMainForm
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NewMainForm));
            this.checkSetNavigation = new Krypton.Toolkit.KryptonCheckSet(this.components);
            this.btnDashboard = new Krypton.Toolkit.KryptonCheckButton();
            this.btnCustomers = new Krypton.Toolkit.KryptonCheckButton();
            this.btnLoanApplications = new Krypton.Toolkit.KryptonCheckButton();
            this.btnLoanApprovals = new Krypton.Toolkit.KryptonCheckButton();
            this.btnLoanDisbursement = new Krypton.Toolkit.KryptonCheckButton();
            this.btnLoanAccounts = new Krypton.Toolkit.KryptonCheckButton();
            this.btnPaymentProcessing = new Krypton.Toolkit.KryptonCheckButton();
            this.btnCashierTransactions = new Krypton.Toolkit.KryptonCheckButton();
            this.btnReports = new Krypton.Toolkit.KryptonCheckButton();
            this.btnLoanProducts = new Krypton.Toolkit.KryptonCheckButton();
            this.btnUsers = new Krypton.Toolkit.KryptonCheckButton();
            this.btnAuditLogs = new Krypton.Toolkit.KryptonCheckButton();
            this.tableMain = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.panelContent = new Krypton.Toolkit.KryptonPanel();
            this.panelSidebar = new Krypton.Toolkit.KryptonPanel();
            this.tableSidebar = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.tableSidebarBranding = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.lblSystemName = new Krypton.Toolkit.KryptonLabel();
            this.kryptonPictureBox1 = new Krypton.Toolkit.KryptonPictureBox();
            this.flowNavigation = new Krypton.Toolkit.KryptonFlowLayoutPanel();
            this.lblOrigination = new Krypton.Toolkit.KryptonLabel();
            this.lblServicing = new Krypton.Toolkit.KryptonLabel();
            this.lblMonitoring = new Krypton.Toolkit.KryptonLabel();
            this.lblAdministration = new Krypton.Toolkit.KryptonLabel();
            this.panelHeader = new Krypton.Toolkit.KryptonPanel();
            this.tableHeader = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.lblHeaderTitle = new Krypton.Toolkit.KryptonLabel();
            this.btnAccount = new LendingSystem.Controls.AccountMenuButton();
            ((System.ComponentModel.ISupportInitialize)(this.checkSetNavigation)).BeginInit();
            this.tableMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelContent)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelSidebar)).BeginInit();
            this.panelSidebar.SuspendLayout();
            this.tableSidebar.SuspendLayout();
            this.tableSidebarBranding.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPictureBox1)).BeginInit();
            this.flowNavigation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelHeader)).BeginInit();
            this.panelHeader.SuspendLayout();
            this.tableHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // checkSetNavigation
            // 
            this.checkSetNavigation.CheckButtons.Add(this.btnDashboard);
            this.checkSetNavigation.CheckButtons.Add(this.btnCustomers);
            this.checkSetNavigation.CheckButtons.Add(this.btnLoanApplications);
            this.checkSetNavigation.CheckButtons.Add(this.btnLoanApprovals);
            this.checkSetNavigation.CheckButtons.Add(this.btnLoanDisbursement);
            this.checkSetNavigation.CheckButtons.Add(this.btnLoanAccounts);
            this.checkSetNavigation.CheckButtons.Add(this.btnPaymentProcessing);
            this.checkSetNavigation.CheckButtons.Add(this.btnCashierTransactions);
            this.checkSetNavigation.CheckButtons.Add(this.btnReports);
            this.checkSetNavigation.CheckButtons.Add(this.btnLoanProducts);
            this.checkSetNavigation.CheckButtons.Add(this.btnUsers);
            this.checkSetNavigation.CheckButtons.Add(this.btnAuditLogs);
            this.checkSetNavigation.CheckedButton = this.btnDashboard;
            // 
            // btnDashboard
            // 
            this.btnDashboard.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom2;
            this.btnDashboard.Checked = true;
            this.btnDashboard.Location = new System.Drawing.Point(0, 0);
            this.btnDashboard.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Size = new System.Drawing.Size(210, 40);
            this.btnDashboard.TabIndex = 0;
            this.btnDashboard.Values.Image = ((System.Drawing.Image)(resources.GetObject("btnDashboard.Values.Image")));
            this.btnDashboard.Values.ImageTransparentColor = System.Drawing.Color.Transparent;
            this.btnDashboard.Values.Text = "Dashboard";
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            // 
            // btnCustomers
            // 
            this.btnCustomers.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom2;
            this.btnCustomers.Location = new System.Drawing.Point(0, 78);
            this.btnCustomers.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.btnCustomers.Name = "btnCustomers";
            this.btnCustomers.Size = new System.Drawing.Size(210, 40);
            this.btnCustomers.TabIndex = 1;
            this.btnCustomers.Values.Image = ((System.Drawing.Image)(resources.GetObject("btnCustomers.Values.Image")));
            this.btnCustomers.Values.ImageTransparentColor = System.Drawing.Color.Transparent;
            this.btnCustomers.Values.Text = "Customers";
            this.btnCustomers.Click += new System.EventHandler(this.btnCustomers_Click);
            // 
            // btnLoanApplications
            // 
            this.btnLoanApplications.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom2;
            this.btnLoanApplications.Location = new System.Drawing.Point(0, 122);
            this.btnLoanApplications.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.btnLoanApplications.Name = "btnLoanApplications";
            this.btnLoanApplications.Size = new System.Drawing.Size(210, 40);
            this.btnLoanApplications.TabIndex = 2;
            this.btnLoanApplications.Values.Image = ((System.Drawing.Image)(resources.GetObject("btnLoanApplications.Values.Image")));
            this.btnLoanApplications.Values.ImageTransparentColor = System.Drawing.Color.Transparent;
            this.btnLoanApplications.Values.Text = "Loan Applications";
            this.btnLoanApplications.Click += new System.EventHandler(this.btnLoanApplications_Click);
            // 
            // btnLoanApprovals
            // 
            this.btnLoanApprovals.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom2;
            this.btnLoanApprovals.Location = new System.Drawing.Point(0, 166);
            this.btnLoanApprovals.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.btnLoanApprovals.Name = "btnLoanApprovals";
            this.btnLoanApprovals.Size = new System.Drawing.Size(210, 40);
            this.btnLoanApprovals.TabIndex = 3;
            this.btnLoanApprovals.Values.Image = ((System.Drawing.Image)(resources.GetObject("btnLoanApprovals.Values.Image")));
            this.btnLoanApprovals.Values.ImageTransparentColor = System.Drawing.Color.Transparent;
            this.btnLoanApprovals.Values.Text = "Loan Approvals";
            this.btnLoanApprovals.Click += new System.EventHandler(this.btnLoanApprovals_Click);
            // 
            // btnLoanDisbursement
            // 
            this.btnLoanDisbursement.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom2;
            this.btnLoanDisbursement.Location = new System.Drawing.Point(0, 244);
            this.btnLoanDisbursement.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.btnLoanDisbursement.Name = "btnLoanDisbursement";
            this.btnLoanDisbursement.Size = new System.Drawing.Size(210, 40);
            this.btnLoanDisbursement.TabIndex = 4;
            this.btnLoanDisbursement.Values.Image = ((System.Drawing.Image)(resources.GetObject("btnLoanDisbursement.Values.Image")));
            this.btnLoanDisbursement.Values.ImageTransparentColor = System.Drawing.Color.Transparent;
            this.btnLoanDisbursement.Values.Text = "Loan Disbursement";
            this.btnLoanDisbursement.Click += new System.EventHandler(this.btnLoanDisbursement_Click);
            // 
            // btnLoanAccounts
            // 
            this.btnLoanAccounts.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom2;
            this.btnLoanAccounts.Location = new System.Drawing.Point(0, 288);
            this.btnLoanAccounts.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.btnLoanAccounts.Name = "btnLoanAccounts";
            this.btnLoanAccounts.Size = new System.Drawing.Size(210, 40);
            this.btnLoanAccounts.TabIndex = 5;
            this.btnLoanAccounts.Values.Image = ((System.Drawing.Image)(resources.GetObject("btnLoanAccounts.Values.Image")));
            this.btnLoanAccounts.Values.ImageTransparentColor = System.Drawing.Color.Transparent;
            this.btnLoanAccounts.Values.Text = "Loan Accounts";
            // 
            // btnPaymentProcessing
            // 
            this.btnPaymentProcessing.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom2;
            this.btnPaymentProcessing.Location = new System.Drawing.Point(0, 332);
            this.btnPaymentProcessing.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.btnPaymentProcessing.Name = "btnPaymentProcessing";
            this.btnPaymentProcessing.Size = new System.Drawing.Size(210, 40);
            this.btnPaymentProcessing.TabIndex = 6;
            this.btnPaymentProcessing.Values.Image = ((System.Drawing.Image)(resources.GetObject("btnPaymentProcessing.Values.Image")));
            this.btnPaymentProcessing.Values.ImageTransparentColor = System.Drawing.Color.Transparent;
            this.btnPaymentProcessing.Values.Text = "Payment Processing";
            this.btnPaymentProcessing.Click += new System.EventHandler(this.btnPaymentProcessing_Click);
            // 
            // btnCashierTransactions
            // 
            this.btnCashierTransactions.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom2;
            this.btnCashierTransactions.Location = new System.Drawing.Point(0, 376);
            this.btnCashierTransactions.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.btnCashierTransactions.Name = "btnCashierTransactions";
            this.btnCashierTransactions.Size = new System.Drawing.Size(210, 40);
            this.btnCashierTransactions.TabIndex = 7;
            this.btnCashierTransactions.Values.Image = ((System.Drawing.Image)(resources.GetObject("btnCashierTransactions.Values.Image")));
            this.btnCashierTransactions.Values.ImageTransparentColor = System.Drawing.Color.Transparent;
            this.btnCashierTransactions.Values.Text = "Transactions";
            this.btnCashierTransactions.Click += new System.EventHandler(this.OpenCashierTransactions);
            // 
            // btnReports
            // 
            this.btnReports.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom2;
            this.btnReports.Location = new System.Drawing.Point(0, 454);
            this.btnReports.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.btnReports.Name = "btnReports";
            this.btnReports.Size = new System.Drawing.Size(210, 40);
            this.btnReports.TabIndex = 8;
            this.btnReports.Values.Image = ((System.Drawing.Image)(resources.GetObject("btnReports.Values.Image")));
            this.btnReports.Values.ImageTransparentColor = System.Drawing.Color.Transparent;
            this.btnReports.Values.Text = "Reports";
            // 
            // btnLoanProducts
            // 
            this.btnLoanProducts.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom2;
            this.btnLoanProducts.Location = new System.Drawing.Point(0, 532);
            this.btnLoanProducts.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.btnLoanProducts.Name = "btnLoanProducts";
            this.btnLoanProducts.Size = new System.Drawing.Size(210, 40);
            this.btnLoanProducts.TabIndex = 9;
            this.btnLoanProducts.Values.Image = ((System.Drawing.Image)(resources.GetObject("btnLoanProducts.Values.Image")));
            this.btnLoanProducts.Values.ImageTransparentColor = System.Drawing.Color.Transparent;
            this.btnLoanProducts.Values.Text = "Loan Products";
            this.btnLoanProducts.Click += new System.EventHandler(this.btnLoanProducts_Click);
            // 
            // btnUsers
            // 
            this.btnUsers.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom2;
            this.btnUsers.Location = new System.Drawing.Point(0, 576);
            this.btnUsers.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.btnUsers.Name = "btnUsers";
            this.btnUsers.Size = new System.Drawing.Size(210, 40);
            this.btnUsers.TabIndex = 10;
            this.btnUsers.Values.Image = ((System.Drawing.Image)(resources.GetObject("btnUsers.Values.Image")));
            this.btnUsers.Values.ImageTransparentColor = System.Drawing.Color.Transparent;
            this.btnUsers.Values.Text = "User Management";
            this.btnUsers.Click += new System.EventHandler(this.btnUsers_Click);
            // 
            // btnAuditLogs
            // 
            this.btnAuditLogs.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom2;
            this.btnAuditLogs.Location = new System.Drawing.Point(0, 620);
            this.btnAuditLogs.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.btnAuditLogs.Name = "btnAuditLogs";
            this.btnAuditLogs.Size = new System.Drawing.Size(210, 40);
            this.btnAuditLogs.TabIndex = 11;
            this.btnAuditLogs.Values.Image = ((System.Drawing.Image)(resources.GetObject("btnAuditLogs.Values.Image")));
            this.btnAuditLogs.Values.ImageTransparentColor = System.Drawing.Color.Transparent;
            this.btnAuditLogs.Values.Text = "Audit Logs";
            // 
            // tableMain
            // 
            this.tableMain.ColumnCount = 2;
            this.tableMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 260F));
            this.tableMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableMain.Controls.Add(this.panelContent, 1, 1);
            this.tableMain.Controls.Add(this.panelSidebar, 0, 0);
            this.tableMain.Controls.Add(this.panelHeader, 1, 0);
            this.tableMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableMain.Location = new System.Drawing.Point(0, 0);
            this.tableMain.Margin = new System.Windows.Forms.Padding(0);
            this.tableMain.Name = "tableMain";
            this.tableMain.RowCount = 2;
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 70F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableMain.Size = new System.Drawing.Size(1344, 749);
            this.tableMain.TabIndex = 0;
            // 
            // panelContent
            // 
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(260, 70);
            this.panelContent.Margin = new System.Windows.Forms.Padding(0);
            this.panelContent.Name = "panelContent";
            this.panelContent.Size = new System.Drawing.Size(1084, 679);
            this.panelContent.TabIndex = 1;
            // 
            // panelSidebar
            // 
            this.panelSidebar.Controls.Add(this.tableSidebar);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelSidebar.Location = new System.Drawing.Point(0, 0);
            this.panelSidebar.Margin = new System.Windows.Forms.Padding(0);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelCustom1;
            this.tableMain.SetRowSpan(this.panelSidebar, 2);
            this.panelSidebar.Size = new System.Drawing.Size(260, 749);
            this.panelSidebar.TabIndex = 0;
            // 
            // tableSidebar
            // 
            this.tableSidebar.ColumnCount = 1;
            this.tableSidebar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableSidebar.Controls.Add(this.tableSidebarBranding, 0, 0);
            this.tableSidebar.Controls.Add(this.flowNavigation, 0, 1);
            this.tableSidebar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableSidebar.Location = new System.Drawing.Point(0, 0);
            this.tableSidebar.Margin = new System.Windows.Forms.Padding(0);
            this.tableSidebar.Name = "tableSidebar";
            this.tableSidebar.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.tableSidebar.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelCustom1;
            this.tableSidebar.RowCount = 2;
            this.tableSidebar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.tableSidebar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableSidebar.Size = new System.Drawing.Size(260, 749);
            this.tableSidebar.TabIndex = 0;
            // 
            // tableSidebarBranding
            // 
            this.tableSidebarBranding.ColumnCount = 2;
            this.tableSidebarBranding.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tableSidebarBranding.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableSidebarBranding.Controls.Add(this.lblSystemName, 1, 0);
            this.tableSidebarBranding.Controls.Add(this.kryptonPictureBox1, 0, 0);
            this.tableSidebarBranding.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableSidebarBranding.Location = new System.Drawing.Point(12, 0);
            this.tableSidebarBranding.Margin = new System.Windows.Forms.Padding(0);
            this.tableSidebarBranding.Name = "tableSidebarBranding";
            this.tableSidebarBranding.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelCustom1;
            this.tableSidebarBranding.RowCount = 1;
            this.tableSidebarBranding.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableSidebarBranding.Size = new System.Drawing.Size(236, 90);
            this.tableSidebarBranding.TabIndex = 0;
            // 
            // lblSystemName
            // 
            this.lblSystemName.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblSystemName.LabelStyle = Krypton.Toolkit.LabelStyle.Custom3;
            this.lblSystemName.Location = new System.Drawing.Point(51, 35);
            this.lblSystemName.Name = "lblSystemName";
            this.lblSystemName.Size = new System.Drawing.Size(97, 20);
            this.lblSystemName.TabIndex = 0;
            this.lblSystemName.Values.Text = "Lending System";
            // 
            // kryptonPictureBox1
            // 
            this.kryptonPictureBox1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.kryptonPictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("kryptonPictureBox1.Image")));
            this.kryptonPictureBox1.Location = new System.Drawing.Point(4, 25);
            this.kryptonPictureBox1.Name = "kryptonPictureBox1";
            this.kryptonPictureBox1.Size = new System.Drawing.Size(40, 40);
            this.kryptonPictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.kryptonPictureBox1.TabIndex = 0;
            this.kryptonPictureBox1.TabStop = false;
            // 
            // flowNavigation
            // 
            this.flowNavigation.AutoScroll = true;
            this.flowNavigation.Controls.Add(this.btnDashboard);
            this.flowNavigation.Controls.Add(this.lblOrigination);
            this.flowNavigation.Controls.Add(this.btnCustomers);
            this.flowNavigation.Controls.Add(this.btnLoanApplications);
            this.flowNavigation.Controls.Add(this.btnLoanApprovals);
            this.flowNavigation.Controls.Add(this.lblServicing);
            this.flowNavigation.Controls.Add(this.btnLoanDisbursement);
            this.flowNavigation.Controls.Add(this.btnLoanAccounts);
            this.flowNavigation.Controls.Add(this.btnPaymentProcessing);
            this.flowNavigation.Controls.Add(this.btnCashierTransactions);
            this.flowNavigation.Controls.Add(this.lblMonitoring);
            this.flowNavigation.Controls.Add(this.btnReports);
            this.flowNavigation.Controls.Add(this.lblAdministration);
            this.flowNavigation.Controls.Add(this.btnLoanProducts);
            this.flowNavigation.Controls.Add(this.btnUsers);
            this.flowNavigation.Controls.Add(this.btnAuditLogs);
            this.flowNavigation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowNavigation.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowNavigation.Location = new System.Drawing.Point(12, 90);
            this.flowNavigation.Margin = new System.Windows.Forms.Padding(0);
            this.flowNavigation.Name = "flowNavigation";
            this.flowNavigation.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelCustom1;
            this.flowNavigation.Size = new System.Drawing.Size(236, 659);
            this.flowNavigation.TabIndex = 3;
            this.flowNavigation.WrapContents = false;
            // 
            // lblOrigination
            // 
            this.lblOrigination.LabelStyle = Krypton.Toolkit.LabelStyle.Custom3;
            this.lblOrigination.Location = new System.Drawing.Point(0, 54);
            this.lblOrigination.Margin = new System.Windows.Forms.Padding(0, 10, 0, 4);
            this.lblOrigination.Name = "lblOrigination";
            this.lblOrigination.Size = new System.Drawing.Size(88, 20);
            this.lblOrigination.TabIndex = 6;
            this.lblOrigination.Values.Text = "ORIGINATION";
            // 
            // lblServicing
            // 
            this.lblServicing.LabelStyle = Krypton.Toolkit.LabelStyle.Custom3;
            this.lblServicing.Location = new System.Drawing.Point(0, 220);
            this.lblServicing.Margin = new System.Windows.Forms.Padding(0, 10, 0, 4);
            this.lblServicing.Name = "lblServicing";
            this.lblServicing.Size = new System.Drawing.Size(70, 20);
            this.lblServicing.TabIndex = 11;
            this.lblServicing.Values.Text = "SERVICING";
            // 
            // lblMonitoring
            // 
            this.lblMonitoring.LabelStyle = Krypton.Toolkit.LabelStyle.Custom3;
            this.lblMonitoring.Location = new System.Drawing.Point(0, 430);
            this.lblMonitoring.Margin = new System.Windows.Forms.Padding(0, 10, 0, 4);
            this.lblMonitoring.Name = "lblMonitoring";
            this.lblMonitoring.Size = new System.Drawing.Size(88, 20);
            this.lblMonitoring.TabIndex = 12;
            this.lblMonitoring.Values.Text = "MONITORING";
            // 
            // lblAdministration
            // 
            this.lblAdministration.LabelStyle = Krypton.Toolkit.LabelStyle.Custom3;
            this.lblAdministration.Location = new System.Drawing.Point(0, 508);
            this.lblAdministration.Margin = new System.Windows.Forms.Padding(0, 10, 0, 4);
            this.lblAdministration.Name = "lblAdministration";
            this.lblAdministration.Size = new System.Drawing.Size(111, 20);
            this.lblAdministration.TabIndex = 13;
            this.lblAdministration.Values.Text = "ADMINISTRATION";
            // 
            // panelHeader
            // 
            this.panelHeader.Controls.Add(this.tableHeader);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelHeader.Location = new System.Drawing.Point(260, 0);
            this.panelHeader.Margin = new System.Windows.Forms.Padding(0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.panelHeader.Size = new System.Drawing.Size(1084, 70);
            this.panelHeader.TabIndex = 1;
            // 
            // tableHeader
            // 
            this.tableHeader.ColumnCount = 2;
            this.tableHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 280F));
            this.tableHeader.Controls.Add(this.lblHeaderTitle, 0, 0);
            this.tableHeader.Controls.Add(this.btnAccount, 1, 0);
            this.tableHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableHeader.Location = new System.Drawing.Point(0, 0);
            this.tableHeader.Margin = new System.Windows.Forms.Padding(0);
            this.tableHeader.Name = "tableHeader";
            this.tableHeader.Padding = new System.Windows.Forms.Padding(24, 0, 24, 0);
            this.tableHeader.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.tableHeader.RowCount = 1;
            this.tableHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableHeader.Size = new System.Drawing.Size(1084, 70);
            this.tableHeader.TabIndex = 0;
            // 
            // lblHeaderTitle
            // 
            this.lblHeaderTitle.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblHeaderTitle.LabelStyle = Krypton.Toolkit.LabelStyle.TitlePanel;
            this.lblHeaderTitle.Location = new System.Drawing.Point(27, 20);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(107, 29);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Values.Text = "Dashboard";
            // 
            // btnAccount
            // 
            this.btnAccount.AccessibleName = "Account menu";
            this.btnAccount.AccessibleRole = System.Windows.Forms.AccessibleRole.ButtonMenu;
            this.btnAccount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnAccount.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAccount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAccount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAccount.Location = new System.Drawing.Point(780, 6);
            this.btnAccount.Margin = new System.Windows.Forms.Padding(0, 6, 0, 6);
            this.btnAccount.Name = "btnAccount";
            this.btnAccount.Size = new System.Drawing.Size(280, 58);
            this.btnAccount.TabIndex = 1;
            this.btnAccount.UseVisualStyleBackColor = false;
            this.btnAccount.ChangePasswordRequested += new System.EventHandler(this.ChangePassword);
            this.btnAccount.SignOutRequested += new System.EventHandler(this.SignOut);
            // 
            // NewMainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1344, 749);
            this.Controls.Add(this.tableMain);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MinimumSize = new System.Drawing.Size(1100, 700);
            this.Name = "NewMainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Lending System — Workspace";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)(this.checkSetNavigation)).EndInit();
            this.tableMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelContent)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelSidebar)).EndInit();
            this.panelSidebar.ResumeLayout(false);
            this.tableSidebar.ResumeLayout(false);
            this.tableSidebarBranding.ResumeLayout(false);
            this.tableSidebarBranding.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPictureBox1)).EndInit();
            this.flowNavigation.ResumeLayout(false);
            this.flowNavigation.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelHeader)).EndInit();
            this.panelHeader.ResumeLayout(false);
            this.tableHeader.ResumeLayout(false);
            this.tableHeader.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Krypton.Toolkit.KryptonTableLayoutPanel tableMain;
        private Krypton.Toolkit.KryptonPanel panelContent;
        private Krypton.Toolkit.KryptonPanel panelSidebar;
        private Krypton.Toolkit.KryptonPanel panelHeader;
        private Krypton.Toolkit.KryptonTableLayoutPanel tableSidebar;
        private Krypton.Toolkit.KryptonTableLayoutPanel tableSidebarBranding;
        private Krypton.Toolkit.KryptonLabel lblSystemName;
        private Krypton.Toolkit.KryptonPictureBox kryptonPictureBox1;
        private Krypton.Toolkit.KryptonFlowLayoutPanel flowNavigation;
        private Krypton.Toolkit.KryptonCheckButton btnDashboard;
        private Krypton.Toolkit.KryptonCheckButton btnCustomers;
        private Krypton.Toolkit.KryptonCheckButton btnLoanApplications;
        private Krypton.Toolkit.KryptonCheckButton btnLoanApprovals;
        private Krypton.Toolkit.KryptonCheckButton btnLoanDisbursement;
        private Krypton.Toolkit.KryptonCheckButton btnLoanAccounts;
        private Krypton.Toolkit.KryptonCheckButton btnPaymentProcessing;
        private Krypton.Toolkit.KryptonCheckButton btnCashierTransactions;
        private Krypton.Toolkit.KryptonCheckButton btnReports;
        private Krypton.Toolkit.KryptonCheckButton btnLoanProducts;
        private Krypton.Toolkit.KryptonCheckButton btnUsers;
        private Krypton.Toolkit.KryptonCheckButton btnAuditLogs;
        private Krypton.Toolkit.KryptonLabel lblOrigination;
        private Krypton.Toolkit.KryptonLabel lblServicing;
        private Krypton.Toolkit.KryptonLabel lblMonitoring;
        private Krypton.Toolkit.KryptonLabel lblAdministration;
        private Krypton.Toolkit.KryptonCheckSet checkSetNavigation;
        private Krypton.Toolkit.KryptonTableLayoutPanel tableHeader;
        private Krypton.Toolkit.KryptonLabel lblHeaderTitle;
        private LendingSystem.Controls.AccountMenuButton btnAccount;
    }
}

namespace LendingSystem.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private Krypton.Toolkit.KryptonPanel panelSidebar;
        private Krypton.Toolkit.KryptonPanel panelHeader;
        private Krypton.Toolkit.KryptonPanel panelContent;
        private Krypton.Toolkit.KryptonPanel panelUserBadge;
        private Krypton.Toolkit.KryptonPanel panelOriginationCard;
        private Krypton.Toolkit.KryptonPanel panelServicingCard;
        private Krypton.Toolkit.KryptonPanel panelAdministrationCard;
        private Krypton.Toolkit.KryptonPanel panelWorkspaceNote;
        private Krypton.Toolkit.KryptonPanel panelKpiPendingApplications;
        private Krypton.Toolkit.KryptonPanel panelKpiAwaitingApproval;
        private Krypton.Toolkit.KryptonPanel panelKpiActiveLoans;
        private Krypton.Toolkit.KryptonPanel panelKpiPendingDisbursements;

        private System.Windows.Forms.FlowLayoutPanel flowNavigation;
        private System.Windows.Forms.TableLayoutPanel tableDashboard;
        private System.Windows.Forms.TableLayoutPanel tableDashboardCards;
        private System.Windows.Forms.TableLayoutPanel tableKpis;
        private System.Windows.Forms.FlowLayoutPanel flowOriginationActions;
        private System.Windows.Forms.FlowLayoutPanel flowServicingActions;
        private System.Windows.Forms.FlowLayoutPanel flowAdministrationActions;

        private System.Windows.Forms.Label lblSystemName;
        private System.Windows.Forms.Label lblSystemCaption;
        private System.Windows.Forms.Label lblNavigationSection;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Label lblDashboardTitle;
        private System.Windows.Forms.Label lblDashboardDescription;
        private System.Windows.Forms.Label lblOriginationTitle;
        private System.Windows.Forms.Label lblOriginationDescription;
        private System.Windows.Forms.Label lblServicingTitle;
        private System.Windows.Forms.Label lblServicingDescription;
        private System.Windows.Forms.Label lblAdministrationTitle;
        private System.Windows.Forms.Label lblAdministrationDescription;
        private System.Windows.Forms.Label lblWorkspaceNoteTitle;
        private System.Windows.Forms.Label lblWorkspaceNoteDescription;
        private System.Windows.Forms.Label lblOriginationNavHeader;
        private System.Windows.Forms.Label lblServicingNavHeader;
        private System.Windows.Forms.Label lblAdministrationNavHeader;
        private System.Windows.Forms.Label lblKpiPendingApplicationsTitle;
        private System.Windows.Forms.Label lblKpiPendingApplicationsValue;
        private System.Windows.Forms.Label lblKpiAwaitingApprovalTitle;
        private System.Windows.Forms.Label lblKpiAwaitingApprovalValue;
        private System.Windows.Forms.Label lblKpiActiveLoansTitle;
        private System.Windows.Forms.Label lblKpiActiveLoansValue;
        private System.Windows.Forms.Label lblKpiPendingDisbursementsTitle;
        private System.Windows.Forms.Label lblKpiPendingDisbursementsValue;
        private System.Windows.Forms.LinkLabel linkCustomers;
        private System.Windows.Forms.LinkLabel linkLoanApplications;
        private System.Windows.Forms.LinkLabel linkApplicationDocuments;
        private System.Windows.Forms.LinkLabel linkLoanApprovals;
        private System.Windows.Forms.LinkLabel linkLoanDisbursement;
        private System.Windows.Forms.LinkLabel linkPaymentProcessing;
        private System.Windows.Forms.LinkLabel linkLoanProducts;
        private System.Windows.Forms.LinkLabel linkProductDocuments;
        private System.Windows.Forms.LinkLabel linkUsers;

        private Krypton.Toolkit.KryptonButton btnDashboard;
        private Krypton.Toolkit.KryptonButton btnCustomers;
        private Krypton.Toolkit.KryptonButton btnLoanProducts;
        private Krypton.Toolkit.KryptonButton btnLoanApplications;
        private Krypton.Toolkit.KryptonButton btnApplicationDocuments;
        private Krypton.Toolkit.KryptonButton btnProductDocuments;
        private Krypton.Toolkit.KryptonButton btnLogout;
        private Krypton.Toolkit.KryptonButton btnUsers;
        private Krypton.Toolkit.KryptonButton btnLoanApprovals;
        private Krypton.Toolkit.KryptonButton btnLoanDisbursement;
        private Krypton.Toolkit.KryptonButton btnPaymentProcessing;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelSidebar = new Krypton.Toolkit.KryptonPanel();
            this.panelHeader = new Krypton.Toolkit.KryptonPanel();
            this.panelContent = new Krypton.Toolkit.KryptonPanel();
            this.panelUserBadge = new Krypton.Toolkit.KryptonPanel();
            this.panelOriginationCard = new Krypton.Toolkit.KryptonPanel();
            this.panelServicingCard = new Krypton.Toolkit.KryptonPanel();
            this.panelAdministrationCard = new Krypton.Toolkit.KryptonPanel();
            this.panelWorkspaceNote = new Krypton.Toolkit.KryptonPanel();
            this.panelKpiPendingApplications = new Krypton.Toolkit.KryptonPanel();
            this.panelKpiAwaitingApproval = new Krypton.Toolkit.KryptonPanel();
            this.panelKpiActiveLoans = new Krypton.Toolkit.KryptonPanel();
            this.panelKpiPendingDisbursements = new Krypton.Toolkit.KryptonPanel();
            this.flowNavigation = new System.Windows.Forms.FlowLayoutPanel();
            this.tableDashboard = new System.Windows.Forms.TableLayoutPanel();
            this.tableDashboardCards = new System.Windows.Forms.TableLayoutPanel();
            this.tableKpis = new System.Windows.Forms.TableLayoutPanel();
            this.flowOriginationActions = new System.Windows.Forms.FlowLayoutPanel();
            this.flowServicingActions = new System.Windows.Forms.FlowLayoutPanel();
            this.flowAdministrationActions = new System.Windows.Forms.FlowLayoutPanel();
            this.lblSystemName = new System.Windows.Forms.Label();
            this.lblSystemCaption = new System.Windows.Forms.Label();
            this.lblNavigationSection = new System.Windows.Forms.Label();
            this.lblHeaderTitle = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblRole = new System.Windows.Forms.Label();
            this.lblDashboardTitle = new System.Windows.Forms.Label();
            this.lblDashboardDescription = new System.Windows.Forms.Label();
            this.lblOriginationTitle = new System.Windows.Forms.Label();
            this.lblOriginationDescription = new System.Windows.Forms.Label();
            this.lblServicingTitle = new System.Windows.Forms.Label();
            this.lblServicingDescription = new System.Windows.Forms.Label();
            this.lblAdministrationTitle = new System.Windows.Forms.Label();
            this.lblAdministrationDescription = new System.Windows.Forms.Label();
            this.lblWorkspaceNoteTitle = new System.Windows.Forms.Label();
            this.lblWorkspaceNoteDescription = new System.Windows.Forms.Label();
            this.lblOriginationNavHeader = new System.Windows.Forms.Label();
            this.lblServicingNavHeader = new System.Windows.Forms.Label();
            this.lblAdministrationNavHeader = new System.Windows.Forms.Label();
            this.lblKpiPendingApplicationsTitle = new System.Windows.Forms.Label();
            this.lblKpiPendingApplicationsValue = new System.Windows.Forms.Label();
            this.lblKpiAwaitingApprovalTitle = new System.Windows.Forms.Label();
            this.lblKpiAwaitingApprovalValue = new System.Windows.Forms.Label();
            this.lblKpiActiveLoansTitle = new System.Windows.Forms.Label();
            this.lblKpiActiveLoansValue = new System.Windows.Forms.Label();
            this.lblKpiPendingDisbursementsTitle = new System.Windows.Forms.Label();
            this.lblKpiPendingDisbursementsValue = new System.Windows.Forms.Label();
            this.linkCustomers = new System.Windows.Forms.LinkLabel();
            this.linkLoanApplications = new System.Windows.Forms.LinkLabel();
            this.linkApplicationDocuments = new System.Windows.Forms.LinkLabel();
            this.linkLoanApprovals = new System.Windows.Forms.LinkLabel();
            this.linkLoanDisbursement = new System.Windows.Forms.LinkLabel();
            this.linkPaymentProcessing = new System.Windows.Forms.LinkLabel();
            this.linkLoanProducts = new System.Windows.Forms.LinkLabel();
            this.linkProductDocuments = new System.Windows.Forms.LinkLabel();
            this.linkUsers = new System.Windows.Forms.LinkLabel();
            this.btnDashboard = new Krypton.Toolkit.KryptonButton();
            this.btnCustomers = new Krypton.Toolkit.KryptonButton();
            this.btnLoanProducts = new Krypton.Toolkit.KryptonButton();
            this.btnLoanApplications = new Krypton.Toolkit.KryptonButton();
            this.btnApplicationDocuments = new Krypton.Toolkit.KryptonButton();
            this.btnProductDocuments = new Krypton.Toolkit.KryptonButton();
            this.btnLogout = new Krypton.Toolkit.KryptonButton();
            this.btnUsers = new Krypton.Toolkit.KryptonButton();
            this.btnLoanApprovals = new Krypton.Toolkit.KryptonButton();
            this.btnLoanDisbursement = new Krypton.Toolkit.KryptonButton();
            this.btnPaymentProcessing = new Krypton.Toolkit.KryptonButton();
            ((System.ComponentModel.ISupportInitialize)(this.panelSidebar)).BeginInit();
            this.panelSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelHeader)).BeginInit();
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelContent)).BeginInit();
            this.panelContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelUserBadge)).BeginInit();
            this.panelUserBadge.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelOriginationCard)).BeginInit();
            this.panelOriginationCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelServicingCard)).BeginInit();
            this.panelServicingCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelAdministrationCard)).BeginInit();
            this.panelAdministrationCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelWorkspaceNote)).BeginInit();
            this.panelWorkspaceNote.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelKpiPendingApplications)).BeginInit();
            this.panelKpiPendingApplications.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelKpiAwaitingApproval)).BeginInit();
            this.panelKpiAwaitingApproval.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelKpiActiveLoans)).BeginInit();
            this.panelKpiActiveLoans.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelKpiPendingDisbursements)).BeginInit();
            this.panelKpiPendingDisbursements.SuspendLayout();
            this.flowNavigation.SuspendLayout();
            this.tableDashboard.SuspendLayout();
            this.tableDashboardCards.SuspendLayout();
            this.tableKpis.SuspendLayout();
            this.flowOriginationActions.SuspendLayout();
            this.flowServicingActions.SuspendLayout();
            this.flowAdministrationActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelSidebar
            // 
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidebar.Location = new System.Drawing.Point(0, 0);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(264, 820);
            this.panelSidebar.StateCommon.Color1 = System.Drawing.Color.FromArgb(13, 20, 34);
            this.panelSidebar.StateCommon.Color2 = System.Drawing.Color.FromArgb(13, 20, 34);
            this.panelSidebar.TabIndex = 0;
            this.panelSidebar.Controls.Add(this.flowNavigation);
            this.panelSidebar.Controls.Add(this.btnLogout);
            this.panelSidebar.Controls.Add(this.lblSystemCaption);
            this.panelSidebar.Controls.Add(this.lblSystemName);
            // 
            // lblSystemName
            // 
            this.lblSystemName.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSystemName.Font = new System.Drawing.Font("Segoe UI Semibold", 15F, System.Drawing.FontStyle.Bold);
            this.lblSystemName.ForeColor = System.Drawing.Color.White;
            this.lblSystemName.Location = new System.Drawing.Point(0, 0);
            this.lblSystemName.Name = "lblSystemName";
            this.lblSystemName.Padding = new System.Windows.Forms.Padding(24, 28, 0, 0);
            this.lblSystemName.Size = new System.Drawing.Size(264, 78);
            this.lblSystemName.TabIndex = 0;
            this.lblSystemName.Text = "LENDING SYSTEM";
            // 
            // lblSystemCaption
            // 
            this.lblSystemCaption.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSystemCaption.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSystemCaption.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblSystemCaption.Location = new System.Drawing.Point(0, 78);
            this.lblSystemCaption.Name = "lblSystemCaption";
            this.lblSystemCaption.Padding = new System.Windows.Forms.Padding(25, 0, 0, 8);
            this.lblSystemCaption.Size = new System.Drawing.Size(264, 32);
            this.lblSystemCaption.TabIndex = 1;
            this.lblSystemCaption.Text = "LENDING OPERATIONS";
            this.lblSystemCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // flowNavigation
            // 
            this.flowNavigation.AutoScroll = true;
            this.flowNavigation.BackColor = System.Drawing.Color.FromArgb(13, 20, 34);
            this.flowNavigation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowNavigation.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowNavigation.Location = new System.Drawing.Point(0, 110);
            this.flowNavigation.Name = "flowNavigation";
            this.flowNavigation.Padding = new System.Windows.Forms.Padding(18, 10, 18, 12);
            this.flowNavigation.Size = new System.Drawing.Size(264, 642);
            this.flowNavigation.TabIndex = 2;
            this.flowNavigation.WrapContents = false;
            this.flowNavigation.Controls.Add(this.btnDashboard);
            this.flowNavigation.Controls.Add(this.lblOriginationNavHeader);
            this.flowNavigation.Controls.Add(this.btnCustomers);
            this.flowNavigation.Controls.Add(this.btnLoanApplications);
            this.flowNavigation.Controls.Add(this.btnApplicationDocuments);
            this.flowNavigation.Controls.Add(this.btnLoanApprovals);
            this.flowNavigation.Controls.Add(this.lblServicingNavHeader);
            this.flowNavigation.Controls.Add(this.btnLoanDisbursement);
            this.flowNavigation.Controls.Add(this.btnPaymentProcessing);
            this.flowNavigation.Controls.Add(this.lblAdministrationNavHeader);
            this.flowNavigation.Controls.Add(this.btnLoanProducts);
            this.flowNavigation.Controls.Add(this.btnProductDocuments);
            this.flowNavigation.Controls.Add(this.btnUsers);
            // 
            // Navigation buttons
            // 
            this.btnDashboard.Values.Text = "Dashboard";
            this.btnDashboard.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnDashboard.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnDashboard.StateNormal.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnDashboard.StateNormal.Back.Color1 = System.Drawing.Color.FromArgb(30, 64, 140);
            this.btnDashboard.StateNormal.Back.Color2 = System.Drawing.Color.FromArgb(30, 64, 140);
            this.btnCustomers.Values.Text = "Customers";
            this.btnCustomers.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnCustomers.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnCustomers.StateNormal.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnCustomers.StateNormal.Back.Color1 = System.Drawing.Color.FromArgb(13, 20, 34);
            this.btnCustomers.StateNormal.Back.Color2 = System.Drawing.Color.FromArgb(13, 20, 34);
            this.btnLoanProducts.Values.Text = "Loan Products";
            this.btnLoanProducts.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnLoanProducts.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnLoanProducts.StateNormal.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnLoanProducts.StateNormal.Back.Color1 = System.Drawing.Color.FromArgb(13, 20, 34);
            this.btnLoanProducts.StateNormal.Back.Color2 = System.Drawing.Color.FromArgb(13, 20, 34);
            this.btnLoanApplications.Values.Text = "Loan Applications";
            this.btnLoanApplications.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnLoanApplications.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnLoanApplications.StateNormal.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnLoanApplications.StateNormal.Back.Color1 = System.Drawing.Color.FromArgb(13, 20, 34);
            this.btnLoanApplications.StateNormal.Back.Color2 = System.Drawing.Color.FromArgb(13, 20, 34);
            this.btnApplicationDocuments.Values.Text = "Application Documents";
            this.btnApplicationDocuments.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnApplicationDocuments.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnApplicationDocuments.StateNormal.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnApplicationDocuments.StateNormal.Back.Color1 = System.Drawing.Color.FromArgb(13, 20, 34);
            this.btnApplicationDocuments.StateNormal.Back.Color2 = System.Drawing.Color.FromArgb(13, 20, 34);
            this.btnProductDocuments.Values.Text = "Product Documents";
            this.btnProductDocuments.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnProductDocuments.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnProductDocuments.StateNormal.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnProductDocuments.StateNormal.Back.Color1 = System.Drawing.Color.FromArgb(13, 20, 34);
            this.btnProductDocuments.StateNormal.Back.Color2 = System.Drawing.Color.FromArgb(13, 20, 34);
            this.btnUsers.Values.Text = "User Management";
            this.btnUsers.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnUsers.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnUsers.StateNormal.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnUsers.StateNormal.Back.Color1 = System.Drawing.Color.FromArgb(13, 20, 34);
            this.btnUsers.StateNormal.Back.Color2 = System.Drawing.Color.FromArgb(13, 20, 34);
            this.btnLoanApprovals.Values.Text = "Loan Approvals";
            this.btnLoanApprovals.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnLoanApprovals.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnLoanApprovals.StateNormal.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnLoanApprovals.StateNormal.Back.Color1 = System.Drawing.Color.FromArgb(13, 20, 34);
            this.btnLoanApprovals.StateNormal.Back.Color2 = System.Drawing.Color.FromArgb(13, 20, 34);
            this.btnLoanDisbursement.Values.Text = "Loan Disbursement";
            this.btnLoanDisbursement.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnLoanDisbursement.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnLoanDisbursement.StateNormal.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnLoanDisbursement.StateNormal.Back.Color1 = System.Drawing.Color.FromArgb(13, 20, 34);
            this.btnLoanDisbursement.StateNormal.Back.Color2 = System.Drawing.Color.FromArgb(13, 20, 34);
            this.btnPaymentProcessing.Values.Text = "Payment Processing";
            this.btnPaymentProcessing.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnPaymentProcessing.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnPaymentProcessing.StateNormal.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnPaymentProcessing.StateNormal.Back.Color1 = System.Drawing.Color.FromArgb(13, 20, 34);
            this.btnPaymentProcessing.StateNormal.Back.Color2 = System.Drawing.Color.FromArgb(13, 20, 34);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.TabIndex = 0;
            // 
            this.btnCustomers.Name = "btnCustomers";
            this.btnCustomers.TabIndex = 1;
            this.btnCustomers.Visible = false;
            this.btnCustomers.Click += new System.EventHandler(this.btnCustomers_Click);
            // 
            this.btnLoanProducts.Name = "btnLoanProducts";
            this.btnLoanProducts.TabIndex = 2;
            this.btnLoanProducts.Visible = false;
            this.btnLoanProducts.Click += new System.EventHandler(this.btnLoanProducts_Click);
            // 
            this.btnLoanApplications.Name = "btnLoanApplications";
            this.btnLoanApplications.TabIndex = 3;
            this.btnLoanApplications.Visible = false;
            this.btnLoanApplications.Click += new System.EventHandler(this.btnLoanApplications_Click);
            // 
            this.btnApplicationDocuments.Name = "btnApplicationDocuments";
            this.btnApplicationDocuments.TabIndex = 4;
            this.btnApplicationDocuments.Visible = false;
            this.btnApplicationDocuments.Click += new System.EventHandler(this.btnApplicationDocuments_Click);
            // 
            this.btnProductDocuments.Name = "btnProductDocuments";
            this.btnProductDocuments.TabIndex = 5;
            this.btnProductDocuments.Visible = false;
            this.btnProductDocuments.Click += new System.EventHandler(this.btnProductDocuments_Click);
            // 
            this.btnUsers.Name = "btnUsers";
            this.btnUsers.TabIndex = 6;
            this.btnUsers.Visible = false;
            this.btnUsers.Click += new System.EventHandler(this.btnUsers_Click);
            // 
            this.btnLoanApprovals.Name = "btnLoanApprovals";
            this.btnLoanApprovals.TabIndex = 7;
            this.btnLoanApprovals.Visible = false;
            this.btnLoanApprovals.Click += new System.EventHandler(this.btnLoanApprovals_Click);
            // 
            this.btnLoanDisbursement.Name = "btnLoanDisbursement";
            this.btnLoanDisbursement.TabIndex = 8;
            this.btnLoanDisbursement.Visible = false;
            this.btnLoanDisbursement.Click += new System.EventHandler(this.btnLoanDisbursement_Click);
            // 
            this.btnPaymentProcessing.Name = "btnPaymentProcessing";
            this.btnPaymentProcessing.TabIndex = 9;
            this.btnPaymentProcessing.Visible = false;
            this.btnPaymentProcessing.Click += new System.EventHandler(this.btnPaymentProcessing_Click);
            //
            // Navigation group headings
            //
            this.lblOriginationNavHeader.AutoSize = false;
            this.lblOriginationNavHeader.BackColor = System.Drawing.Color.Transparent;
            this.lblOriginationNavHeader.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblOriginationNavHeader.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblOriginationNavHeader.Margin = new System.Windows.Forms.Padding(0, 10, 0, 3);
            this.lblOriginationNavHeader.Name = "lblOriginationNavHeader";
            this.lblOriginationNavHeader.Size = new System.Drawing.Size(228, 20);
            this.lblOriginationNavHeader.TabIndex = 10;
            this.lblOriginationNavHeader.Text = "ORIGINATION";
            this.lblOriginationNavHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblServicingNavHeader.AutoSize = false;
            this.lblServicingNavHeader.BackColor = System.Drawing.Color.Transparent;
            this.lblServicingNavHeader.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblServicingNavHeader.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblServicingNavHeader.Margin = new System.Windows.Forms.Padding(0, 10, 0, 3);
            this.lblServicingNavHeader.Name = "lblServicingNavHeader";
            this.lblServicingNavHeader.Size = new System.Drawing.Size(228, 20);
            this.lblServicingNavHeader.TabIndex = 11;
            this.lblServicingNavHeader.Text = "SERVICING";
            this.lblServicingNavHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblAdministrationNavHeader.AutoSize = false;
            this.lblAdministrationNavHeader.BackColor = System.Drawing.Color.Transparent;
            this.lblAdministrationNavHeader.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblAdministrationNavHeader.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblAdministrationNavHeader.Margin = new System.Windows.Forms.Padding(0, 10, 0, 3);
            this.lblAdministrationNavHeader.Name = "lblAdministrationNavHeader";
            this.lblAdministrationNavHeader.Size = new System.Drawing.Size(228, 20);
            this.lblAdministrationNavHeader.TabIndex = 12;
            this.lblAdministrationNavHeader.Text = "ADMINISTRATION";
            this.lblAdministrationNavHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.btnDashboard.Size = new System.Drawing.Size(228, 42);
            this.btnCustomers.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.btnCustomers.Size = new System.Drawing.Size(228, 42);
            this.btnLoanProducts.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.btnLoanProducts.Size = new System.Drawing.Size(228, 42);
            this.btnLoanApplications.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.btnLoanApplications.Size = new System.Drawing.Size(228, 42);
            this.btnApplicationDocuments.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.btnApplicationDocuments.Size = new System.Drawing.Size(228, 42);
            this.btnProductDocuments.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.btnProductDocuments.Size = new System.Drawing.Size(228, 42);
            this.btnUsers.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.btnUsers.Size = new System.Drawing.Size(228, 42);
            this.btnLoanApprovals.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.btnLoanApprovals.Size = new System.Drawing.Size(228, 42);
            this.btnLoanDisbursement.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.btnLoanDisbursement.Size = new System.Drawing.Size(228, 42);
            this.btnPaymentProcessing.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.btnPaymentProcessing.Size = new System.Drawing.Size(228, 42);
            // 
            // btnLogout
            // 
            this.btnLogout.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnLogout.Location = new System.Drawing.Point(18, 752);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(228, 56);
            this.btnLogout.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(127, 29, 29);
            this.btnLogout.StateCommon.Back.Color2 = System.Drawing.Color.FromArgb(127, 29, 29);
            this.btnLogout.StateCommon.Border.Rounding = 8;
            this.btnLogout.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnLogout.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogout.StateTracking.Back.Color1 = System.Drawing.Color.FromArgb(153, 27, 27);
            this.btnLogout.StateTracking.Back.Color2 = System.Drawing.Color.FromArgb(153, 27, 27);
            this.btnLogout.TabIndex = 10;
            this.btnLogout.Values.Text = "Sign out";
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // panelHeader
            // 
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(264, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1096, 96);
            this.panelHeader.StateCommon.Color1 = System.Drawing.Color.FromArgb(17, 25, 40);
            this.panelHeader.StateCommon.Color2 = System.Drawing.Color.FromArgb(17, 25, 40);
            this.panelHeader.TabIndex = 1;
            this.panelHeader.Controls.Add(this.panelUserBadge);
            this.panelHeader.Controls.Add(this.lblHeaderTitle);
            // 
            // lblHeaderTitle
            // 
            this.lblHeaderTitle.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 20F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblHeaderTitle.Location = new System.Drawing.Point(0, 0);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Padding = new System.Windows.Forms.Padding(34, 0, 0, 0);
            this.lblHeaderTitle.Size = new System.Drawing.Size(420, 96);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "Dashboard";
            this.lblHeaderTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelUserBadge
            // 
            this.panelUserBadge.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.panelUserBadge.Location = new System.Drawing.Point(752, 20);
            this.panelUserBadge.Name = "panelUserBadge";
            this.panelUserBadge.Size = new System.Drawing.Size(310, 58);
            this.panelUserBadge.StateCommon.Color1 = System.Drawing.Color.FromArgb(30, 41, 59);
            this.panelUserBadge.StateCommon.Color2 = System.Drawing.Color.FromArgb(30, 41, 59);
            this.panelUserBadge.TabIndex = 1;
            this.panelUserBadge.Controls.Add(this.lblWelcome);
            this.panelUserBadge.Controls.Add(this.lblRole);
            // 
            // lblWelcome
            // 
            this.lblWelcome.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.ForeColor = System.Drawing.Color.White;
            this.lblWelcome.Location = new System.Drawing.Point(14, 8);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(282, 21);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Welcome";
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblRole
            // 
            this.lblRole.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lblRole.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblRole.ForeColor = System.Drawing.Color.FromArgb(147, 197, 253);
            this.lblRole.Location = new System.Drawing.Point(14, 30);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(282, 18);
            this.lblRole.TabIndex = 1;
            this.lblRole.Text = "User Role";
            this.lblRole.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panelContent
            // 
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(264, 96);
            this.panelContent.Name = "panelContent";
            this.panelContent.Padding = new System.Windows.Forms.Padding(30);
            this.panelContent.Size = new System.Drawing.Size(1096, 724);
            this.panelContent.StateCommon.Color1 = System.Drawing.Color.FromArgb(15, 23, 42);
            this.panelContent.StateCommon.Color2 = System.Drawing.Color.FromArgb(15, 23, 42);
            this.panelContent.TabIndex = 2;
            this.panelContent.Controls.Add(this.tableDashboard);
            // 
            // tableDashboard
            // 
            this.tableDashboard.ColumnCount = 1;
            this.tableDashboard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableDashboard.Controls.Add(this.lblDashboardTitle, 0, 0);
            this.tableDashboard.Controls.Add(this.lblDashboardDescription, 0, 1);
            this.tableDashboard.Controls.Add(this.tableKpis, 0, 2);
            this.tableDashboard.Controls.Add(this.tableDashboardCards, 0, 3);
            this.tableDashboard.Controls.Add(this.panelWorkspaceNote, 0, 4);
            this.tableDashboard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableDashboard.Location = new System.Drawing.Point(30, 30);
            this.tableDashboard.Name = "tableDashboard";
            this.tableDashboard.RowCount = 5;
            this.tableDashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.tableDashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tableDashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 104F));
            this.tableDashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 212F));
            this.tableDashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableDashboard.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.tableDashboard.Size = new System.Drawing.Size(1036, 664);
            this.tableDashboard.TabIndex = 0;
            // 
            // lblDashboardTitle
            // 
            this.lblDashboardTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDashboardTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 22F, System.Drawing.FontStyle.Bold);
            this.lblDashboardTitle.ForeColor = System.Drawing.Color.White;
            this.lblDashboardTitle.Location = new System.Drawing.Point(3, 0);
            this.lblDashboardTitle.Name = "lblDashboardTitle";
            this.lblDashboardTitle.Size = new System.Drawing.Size(1030, 62);
            this.lblDashboardTitle.TabIndex = 0;
            this.lblDashboardTitle.Text = "Your lending workspace";
            this.lblDashboardTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDashboardDescription
            // 
            this.lblDashboardDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDashboardDescription.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDashboardDescription.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblDashboardDescription.Location = new System.Drawing.Point(3, 62);
            this.lblDashboardDescription.Name = "lblDashboardDescription";
            this.lblDashboardDescription.Size = new System.Drawing.Size(1030, 42);
            this.lblDashboardDescription.TabIndex = 1;
            this.lblDashboardDescription.Text = "Choose a workflow below or use the sidebar to manage lending operations.";
            this.lblDashboardDescription.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            //
            // tableKpis
            //
            this.tableKpis.ColumnCount = 4;
            this.tableKpis.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableKpis.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableKpis.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableKpis.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableKpis.Controls.Add(this.panelKpiPendingApplications, 0, 0);
            this.tableKpis.Controls.Add(this.panelKpiAwaitingApproval, 1, 0);
            this.tableKpis.Controls.Add(this.panelKpiActiveLoans, 2, 0);
            this.tableKpis.Controls.Add(this.panelKpiPendingDisbursements, 3, 0);
            this.tableKpis.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableKpis.Margin = new System.Windows.Forms.Padding(0, 3, 0, 4);
            this.tableKpis.Name = "tableKpis";
            this.tableKpis.RowCount = 1;
            this.tableKpis.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableKpis.Size = new System.Drawing.Size(1030, 97);
            this.tableKpis.TabIndex = 4;
            this.tableKpis.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            // 
            // tableDashboardCards
            // 
            this.tableDashboardCards.ColumnCount = 3;
            this.tableDashboardCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableDashboardCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableDashboardCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableDashboardCards.Controls.Add(this.panelOriginationCard, 0, 0);
            this.tableDashboardCards.Controls.Add(this.panelServicingCard, 1, 0);
            this.tableDashboardCards.Controls.Add(this.panelAdministrationCard, 2, 0);
            this.tableDashboardCards.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableDashboardCards.Location = new System.Drawing.Point(3, 120);
            this.tableDashboardCards.Name = "tableDashboardCards";
            this.tableDashboardCards.RowCount = 1;
            this.tableDashboardCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableDashboardCards.Size = new System.Drawing.Size(1030, 184);
            this.tableDashboardCards.TabIndex = 2;
            this.tableDashboardCards.Padding = new System.Windows.Forms.Padding(0, 8, 0, 8);
            this.tableDashboardCards.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            //
            // KPI cards
            //
            this.panelKpiPendingApplications.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelKpiPendingApplications.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.panelKpiPendingApplications.Name = "panelKpiPendingApplications";
            this.panelKpiPendingApplications.Padding = new System.Windows.Forms.Padding(12);
            this.panelKpiPendingApplications.StateCommon.Color1 = System.Drawing.Color.FromArgb(30, 41, 59);
            this.panelKpiPendingApplications.StateCommon.Color2 = System.Drawing.Color.FromArgb(30, 41, 59);
            this.panelKpiPendingApplications.Controls.Add(this.lblKpiPendingApplicationsValue);
            this.panelKpiPendingApplications.Controls.Add(this.lblKpiPendingApplicationsTitle);
            this.panelKpiPendingApplications.TabIndex = 0;
            this.panelKpiAwaitingApproval.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelKpiAwaitingApproval.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.panelKpiAwaitingApproval.Name = "panelKpiAwaitingApproval";
            this.panelKpiAwaitingApproval.Padding = new System.Windows.Forms.Padding(12);
            this.panelKpiAwaitingApproval.StateCommon.Color1 = System.Drawing.Color.FromArgb(30, 41, 59);
            this.panelKpiAwaitingApproval.StateCommon.Color2 = System.Drawing.Color.FromArgb(30, 41, 59);
            this.panelKpiAwaitingApproval.Controls.Add(this.lblKpiAwaitingApprovalValue);
            this.panelKpiAwaitingApproval.Controls.Add(this.lblKpiAwaitingApprovalTitle);
            this.panelKpiAwaitingApproval.TabIndex = 1;
            this.panelKpiActiveLoans.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelKpiActiveLoans.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.panelKpiActiveLoans.Name = "panelKpiActiveLoans";
            this.panelKpiActiveLoans.Padding = new System.Windows.Forms.Padding(12);
            this.panelKpiActiveLoans.StateCommon.Color1 = System.Drawing.Color.FromArgb(30, 41, 59);
            this.panelKpiActiveLoans.StateCommon.Color2 = System.Drawing.Color.FromArgb(30, 41, 59);
            this.panelKpiActiveLoans.Controls.Add(this.lblKpiActiveLoansValue);
            this.panelKpiActiveLoans.Controls.Add(this.lblKpiActiveLoansTitle);
            this.panelKpiActiveLoans.TabIndex = 2;
            this.panelKpiPendingDisbursements.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelKpiPendingDisbursements.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.panelKpiPendingDisbursements.Name = "panelKpiPendingDisbursements";
            this.panelKpiPendingDisbursements.Padding = new System.Windows.Forms.Padding(12);
            this.panelKpiPendingDisbursements.StateCommon.Color1 = System.Drawing.Color.FromArgb(30, 41, 59);
            this.panelKpiPendingDisbursements.StateCommon.Color2 = System.Drawing.Color.FromArgb(30, 41, 59);
            this.panelKpiPendingDisbursements.Controls.Add(this.lblKpiPendingDisbursementsValue);
            this.panelKpiPendingDisbursements.Controls.Add(this.lblKpiPendingDisbursementsTitle);
            this.panelKpiPendingDisbursements.TabIndex = 3;
            this.lblKpiPendingApplicationsTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblKpiPendingApplicationsTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblKpiPendingApplicationsTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblKpiPendingApplicationsTitle.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.lblKpiPendingApplicationsTitle.Name = "lblKpiPendingApplicationsTitle";
            this.lblKpiPendingApplicationsTitle.Size = new System.Drawing.Size(200, 32);
            this.lblKpiPendingApplicationsTitle.Text = "Pending applications";
            this.lblKpiPendingApplicationsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblKpiPendingApplicationsValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKpiPendingApplicationsValue.BackColor = System.Drawing.Color.Transparent;
            this.lblKpiPendingApplicationsValue.Font = new System.Drawing.Font("Segoe UI Semibold", 20F, System.Drawing.FontStyle.Bold);
            this.lblKpiPendingApplicationsValue.ForeColor = System.Drawing.Color.FromArgb(59, 130, 246);
            this.lblKpiPendingApplicationsValue.Name = "lblKpiPendingApplicationsValue";
            this.lblKpiPendingApplicationsValue.Text = "—";
            this.lblKpiPendingApplicationsValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblKpiAwaitingApprovalTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblKpiAwaitingApprovalTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblKpiAwaitingApprovalTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblKpiAwaitingApprovalTitle.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.lblKpiAwaitingApprovalTitle.Name = "lblKpiAwaitingApprovalTitle";
            this.lblKpiAwaitingApprovalTitle.Size = new System.Drawing.Size(200, 32);
            this.lblKpiAwaitingApprovalTitle.Text = "Awaiting approval";
            this.lblKpiAwaitingApprovalTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblKpiAwaitingApprovalValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKpiAwaitingApprovalValue.BackColor = System.Drawing.Color.Transparent;
            this.lblKpiAwaitingApprovalValue.Font = new System.Drawing.Font("Segoe UI Semibold", 20F, System.Drawing.FontStyle.Bold);
            this.lblKpiAwaitingApprovalValue.ForeColor = System.Drawing.Color.FromArgb(168, 85, 247);
            this.lblKpiAwaitingApprovalValue.Name = "lblKpiAwaitingApprovalValue";
            this.lblKpiAwaitingApprovalValue.Text = "—";
            this.lblKpiAwaitingApprovalValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblKpiActiveLoansTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblKpiActiveLoansTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblKpiActiveLoansTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblKpiActiveLoansTitle.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.lblKpiActiveLoansTitle.Name = "lblKpiActiveLoansTitle";
            this.lblKpiActiveLoansTitle.Size = new System.Drawing.Size(200, 32);
            this.lblKpiActiveLoansTitle.Text = "Active loans";
            this.lblKpiActiveLoansTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblKpiActiveLoansValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKpiActiveLoansValue.BackColor = System.Drawing.Color.Transparent;
            this.lblKpiActiveLoansValue.Font = new System.Drawing.Font("Segoe UI Semibold", 20F, System.Drawing.FontStyle.Bold);
            this.lblKpiActiveLoansValue.ForeColor = System.Drawing.Color.FromArgb(34, 197, 94);
            this.lblKpiActiveLoansValue.Name = "lblKpiActiveLoansValue";
            this.lblKpiActiveLoansValue.Text = "—";
            this.lblKpiActiveLoansValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblKpiPendingDisbursementsTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblKpiPendingDisbursementsTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblKpiPendingDisbursementsTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblKpiPendingDisbursementsTitle.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.lblKpiPendingDisbursementsTitle.Name = "lblKpiPendingDisbursementsTitle";
            this.lblKpiPendingDisbursementsTitle.Size = new System.Drawing.Size(200, 32);
            this.lblKpiPendingDisbursementsTitle.Text = "Pending disbursements";
            this.lblKpiPendingDisbursementsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblKpiPendingDisbursementsValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKpiPendingDisbursementsValue.BackColor = System.Drawing.Color.Transparent;
            this.lblKpiPendingDisbursementsValue.Font = new System.Drawing.Font("Segoe UI Semibold", 20F, System.Drawing.FontStyle.Bold);
            this.lblKpiPendingDisbursementsValue.ForeColor = System.Drawing.Color.FromArgb(245, 158, 11);
            this.lblKpiPendingDisbursementsValue.Name = "lblKpiPendingDisbursementsValue";
            this.lblKpiPendingDisbursementsValue.Text = "—";
            this.lblKpiPendingDisbursementsValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Summary cards
            // 
            this.panelOriginationCard.Name = "panelOriginationCard";
            this.panelOriginationCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelOriginationCard.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.panelOriginationCard.StateCommon.Color1 = System.Drawing.Color.FromArgb(30, 41, 59);
            this.panelOriginationCard.StateCommon.Color2 = System.Drawing.Color.FromArgb(30, 41, 59);
            this.panelOriginationCard.Padding = new System.Windows.Forms.Padding(16);
            this.panelOriginationCard.Controls.Add(this.flowOriginationActions);
            this.panelOriginationCard.Controls.Add(this.lblOriginationDescription);
            this.panelOriginationCard.Controls.Add(this.lblOriginationTitle);
            this.panelServicingCard.Name = "panelServicingCard";
            this.panelServicingCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelServicingCard.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.panelServicingCard.StateCommon.Color1 = System.Drawing.Color.FromArgb(30, 41, 59);
            this.panelServicingCard.StateCommon.Color2 = System.Drawing.Color.FromArgb(30, 41, 59);
            this.panelServicingCard.Padding = new System.Windows.Forms.Padding(16);
            this.panelServicingCard.Controls.Add(this.flowServicingActions);
            this.panelServicingCard.Controls.Add(this.lblServicingDescription);
            this.panelServicingCard.Controls.Add(this.lblServicingTitle);
            this.panelAdministrationCard.Name = "panelAdministrationCard";
            this.panelAdministrationCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelAdministrationCard.Margin = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.panelAdministrationCard.StateCommon.Color1 = System.Drawing.Color.FromArgb(30, 41, 59);
            this.panelAdministrationCard.StateCommon.Color2 = System.Drawing.Color.FromArgb(30, 41, 59);
            this.panelAdministrationCard.Padding = new System.Windows.Forms.Padding(16);
            this.panelAdministrationCard.Controls.Add(this.flowAdministrationActions);
            this.panelAdministrationCard.Controls.Add(this.lblAdministrationDescription);
            this.panelAdministrationCard.Controls.Add(this.lblAdministrationTitle);
            // 
            // Card labels
            // 
            this.lblOriginationTitle.Name = "lblOriginationTitle";
            this.lblOriginationTitle.TabIndex = 0;
            this.lblOriginationTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblOriginationTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblOriginationTitle.ForeColor = System.Drawing.Color.White;
            this.lblOriginationTitle.Text = "Loan origination";
            this.lblOriginationTitle.Height = 30;
            this.lblOriginationDescription.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblOriginationDescription.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblOriginationDescription.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblOriginationDescription.Height = 34;
            this.lblOriginationDescription.Text = "Customers, applications, documents, and review.";
            this.lblOriginationDescription.Name = "lblOriginationDescription";
            this.lblOriginationDescription.TabIndex = 1;
            this.lblServicingTitle.Name = "lblServicingTitle";
            this.lblServicingTitle.TabIndex = 0;
            this.lblServicingTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblServicingTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblServicingTitle.ForeColor = System.Drawing.Color.White;
            this.lblServicingTitle.Text = "Loan servicing";
            this.lblServicingTitle.Height = 30;
            this.lblServicingDescription.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblServicingDescription.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblServicingDescription.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblServicingDescription.Height = 34;
            this.lblServicingDescription.Text = "Disburse approved loans and process borrower payments.";
            this.lblServicingDescription.Name = "lblServicingDescription";
            this.lblServicingDescription.TabIndex = 1;
            this.lblAdministrationTitle.Name = "lblAdministrationTitle";
            this.lblAdministrationTitle.TabIndex = 0;
            this.lblAdministrationTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblAdministrationTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblAdministrationTitle.ForeColor = System.Drawing.Color.White;
            this.lblAdministrationTitle.Text = "Administration";
            this.lblAdministrationTitle.Height = 30;
            this.lblAdministrationDescription.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblAdministrationDescription.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblAdministrationDescription.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblAdministrationDescription.Height = 34;
            this.lblAdministrationDescription.Text = "Maintain products, product documents, and user access.";
            this.lblAdministrationDescription.Name = "lblAdministrationDescription";
            this.lblAdministrationDescription.TabIndex = 1;
            //
            // Workflow card links
            //
            this.flowOriginationActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowOriginationActions.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowOriginationActions.WrapContents = false;
            this.flowOriginationActions.AutoScroll = true;
            this.flowOriginationActions.BackColor = System.Drawing.Color.Transparent;
            this.flowOriginationActions.Name = "flowOriginationActions";
            this.flowOriginationActions.Controls.Add(this.linkCustomers);
            this.flowOriginationActions.Controls.Add(this.linkLoanApplications);
            this.flowOriginationActions.Controls.Add(this.linkApplicationDocuments);
            this.flowOriginationActions.Controls.Add(this.linkLoanApprovals);
            this.flowServicingActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowServicingActions.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowServicingActions.WrapContents = false;
            this.flowServicingActions.AutoScroll = true;
            this.flowServicingActions.BackColor = System.Drawing.Color.Transparent;
            this.flowServicingActions.Name = "flowServicingActions";
            this.flowServicingActions.Controls.Add(this.linkLoanDisbursement);
            this.flowServicingActions.Controls.Add(this.linkPaymentProcessing);
            this.flowAdministrationActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowAdministrationActions.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowAdministrationActions.WrapContents = false;
            this.flowAdministrationActions.AutoScroll = true;
            this.flowAdministrationActions.BackColor = System.Drawing.Color.Transparent;
            this.flowAdministrationActions.Name = "flowAdministrationActions";
            this.flowAdministrationActions.Controls.Add(this.linkLoanProducts);
            this.flowAdministrationActions.Controls.Add(this.linkProductDocuments);
            this.flowAdministrationActions.Controls.Add(this.linkUsers);
            this.linkCustomers.AutoSize = true;
            this.linkCustomers.BackColor = System.Drawing.Color.Transparent;
            this.linkCustomers.LinkColor = System.Drawing.Color.FromArgb(147, 197, 253);
            this.linkCustomers.ActiveLinkColor = System.Drawing.Color.White;
            this.linkCustomers.VisitedLinkColor = System.Drawing.Color.FromArgb(147, 197, 253);
            this.linkCustomers.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.linkCustomers.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.linkCustomers.Margin = new System.Windows.Forms.Padding(0, 1, 0, 3);
            this.linkCustomers.Name = "linkCustomers";
            this.linkCustomers.Text = "Customers";
            this.linkCustomers.Click += new System.EventHandler(this.btnCustomers_Click);
            this.linkLoanApplications.AutoSize = true;
            this.linkLoanApplications.BackColor = System.Drawing.Color.Transparent;
            this.linkLoanApplications.LinkColor = System.Drawing.Color.FromArgb(147, 197, 253);
            this.linkLoanApplications.ActiveLinkColor = System.Drawing.Color.White;
            this.linkLoanApplications.VisitedLinkColor = System.Drawing.Color.FromArgb(147, 197, 253);
            this.linkLoanApplications.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.linkLoanApplications.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.linkLoanApplications.Margin = new System.Windows.Forms.Padding(0, 1, 0, 3);
            this.linkLoanApplications.Name = "linkLoanApplications";
            this.linkLoanApplications.Text = "Loan Applications";
            this.linkLoanApplications.Click += new System.EventHandler(this.btnLoanApplications_Click);
            this.linkApplicationDocuments.AutoSize = true;
            this.linkApplicationDocuments.BackColor = System.Drawing.Color.Transparent;
            this.linkApplicationDocuments.LinkColor = System.Drawing.Color.FromArgb(147, 197, 253);
            this.linkApplicationDocuments.ActiveLinkColor = System.Drawing.Color.White;
            this.linkApplicationDocuments.VisitedLinkColor = System.Drawing.Color.FromArgb(147, 197, 253);
            this.linkApplicationDocuments.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.linkApplicationDocuments.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.linkApplicationDocuments.Margin = new System.Windows.Forms.Padding(0, 1, 0, 3);
            this.linkApplicationDocuments.Name = "linkApplicationDocuments";
            this.linkApplicationDocuments.Text = "Application Documents";
            this.linkApplicationDocuments.Click += new System.EventHandler(this.btnApplicationDocuments_Click);
            this.linkLoanApprovals.AutoSize = true;
            this.linkLoanApprovals.BackColor = System.Drawing.Color.Transparent;
            this.linkLoanApprovals.LinkColor = System.Drawing.Color.FromArgb(147, 197, 253);
            this.linkLoanApprovals.ActiveLinkColor = System.Drawing.Color.White;
            this.linkLoanApprovals.VisitedLinkColor = System.Drawing.Color.FromArgb(147, 197, 253);
            this.linkLoanApprovals.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.linkLoanApprovals.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.linkLoanApprovals.Margin = new System.Windows.Forms.Padding(0, 1, 0, 3);
            this.linkLoanApprovals.Name = "linkLoanApprovals";
            this.linkLoanApprovals.Text = "Loan Approvals";
            this.linkLoanApprovals.Click += new System.EventHandler(this.btnLoanApprovals_Click);
            this.linkLoanDisbursement.AutoSize = true;
            this.linkLoanDisbursement.BackColor = System.Drawing.Color.Transparent;
            this.linkLoanDisbursement.LinkColor = System.Drawing.Color.FromArgb(147, 197, 253);
            this.linkLoanDisbursement.ActiveLinkColor = System.Drawing.Color.White;
            this.linkLoanDisbursement.VisitedLinkColor = System.Drawing.Color.FromArgb(147, 197, 253);
            this.linkLoanDisbursement.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.linkLoanDisbursement.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.linkLoanDisbursement.Margin = new System.Windows.Forms.Padding(0, 1, 0, 3);
            this.linkLoanDisbursement.Name = "linkLoanDisbursement";
            this.linkLoanDisbursement.Text = "Loan Disbursement";
            this.linkLoanDisbursement.Click += new System.EventHandler(this.btnLoanDisbursement_Click);
            this.linkPaymentProcessing.AutoSize = true;
            this.linkPaymentProcessing.BackColor = System.Drawing.Color.Transparent;
            this.linkPaymentProcessing.LinkColor = System.Drawing.Color.FromArgb(147, 197, 253);
            this.linkPaymentProcessing.ActiveLinkColor = System.Drawing.Color.White;
            this.linkPaymentProcessing.VisitedLinkColor = System.Drawing.Color.FromArgb(147, 197, 253);
            this.linkPaymentProcessing.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.linkPaymentProcessing.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.linkPaymentProcessing.Margin = new System.Windows.Forms.Padding(0, 1, 0, 3);
            this.linkPaymentProcessing.Name = "linkPaymentProcessing";
            this.linkPaymentProcessing.Text = "Payment Processing";
            this.linkPaymentProcessing.Click += new System.EventHandler(this.btnPaymentProcessing_Click);
            this.linkLoanProducts.AutoSize = true;
            this.linkLoanProducts.BackColor = System.Drawing.Color.Transparent;
            this.linkLoanProducts.LinkColor = System.Drawing.Color.FromArgb(147, 197, 253);
            this.linkLoanProducts.ActiveLinkColor = System.Drawing.Color.White;
            this.linkLoanProducts.VisitedLinkColor = System.Drawing.Color.FromArgb(147, 197, 253);
            this.linkLoanProducts.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.linkLoanProducts.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.linkLoanProducts.Margin = new System.Windows.Forms.Padding(0, 1, 0, 3);
            this.linkLoanProducts.Name = "linkLoanProducts";
            this.linkLoanProducts.Text = "Loan Products";
            this.linkLoanProducts.Click += new System.EventHandler(this.btnLoanProducts_Click);
            this.linkProductDocuments.AutoSize = true;
            this.linkProductDocuments.BackColor = System.Drawing.Color.Transparent;
            this.linkProductDocuments.LinkColor = System.Drawing.Color.FromArgb(147, 197, 253);
            this.linkProductDocuments.ActiveLinkColor = System.Drawing.Color.White;
            this.linkProductDocuments.VisitedLinkColor = System.Drawing.Color.FromArgb(147, 197, 253);
            this.linkProductDocuments.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.linkProductDocuments.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.linkProductDocuments.Margin = new System.Windows.Forms.Padding(0, 1, 0, 3);
            this.linkProductDocuments.Name = "linkProductDocuments";
            this.linkProductDocuments.Text = "Product Documents";
            this.linkProductDocuments.Click += new System.EventHandler(this.btnProductDocuments_Click);
            this.linkUsers.AutoSize = true;
            this.linkUsers.BackColor = System.Drawing.Color.Transparent;
            this.linkUsers.LinkColor = System.Drawing.Color.FromArgb(147, 197, 253);
            this.linkUsers.ActiveLinkColor = System.Drawing.Color.White;
            this.linkUsers.VisitedLinkColor = System.Drawing.Color.FromArgb(147, 197, 253);
            this.linkUsers.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.linkUsers.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.linkUsers.Margin = new System.Windows.Forms.Padding(0, 1, 0, 3);
            this.linkUsers.Name = "linkUsers";
            this.linkUsers.Text = "User Management";
            this.linkUsers.Click += new System.EventHandler(this.btnUsers_Click);
            // 
            // panelWorkspaceNote
            // 
            this.panelWorkspaceNote.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelWorkspaceNote.Margin = new System.Windows.Forms.Padding(0, 18, 0, 0);
            this.panelWorkspaceNote.Name = "panelWorkspaceNote";
            this.panelWorkspaceNote.StateCommon.Color1 = System.Drawing.Color.FromArgb(17, 25, 40);
            this.panelWorkspaceNote.StateCommon.Color2 = System.Drawing.Color.FromArgb(17, 25, 40);
            this.panelWorkspaceNote.TabIndex = 3;
            this.panelWorkspaceNote.Controls.Add(this.lblWorkspaceNoteDescription);
            this.panelWorkspaceNote.Controls.Add(this.lblWorkspaceNoteTitle);
            // 
            // lblWorkspaceNoteTitle
            // 
            this.lblWorkspaceNoteTitle.AutoSize = true;
            this.lblWorkspaceNoteTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.lblWorkspaceNoteTitle.ForeColor = System.Drawing.Color.FromArgb(147, 197, 253);
            this.lblWorkspaceNoteTitle.Location = new System.Drawing.Point(24, 22);
            this.lblWorkspaceNoteTitle.Name = "lblWorkspaceNoteTitle";
            this.lblWorkspaceNoteTitle.Size = new System.Drawing.Size(119, 21);
            this.lblWorkspaceNoteTitle.TabIndex = 0;
            this.lblWorkspaceNoteTitle.Text = "Role-aware access";
            // 
            // lblWorkspaceNoteDescription
            // 
            this.lblWorkspaceNoteDescription.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lblWorkspaceNoteDescription.AutoSize = true;
            this.lblWorkspaceNoteDescription.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblWorkspaceNoteDescription.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.lblWorkspaceNoteDescription.Location = new System.Drawing.Point(24, 58);
            this.lblWorkspaceNoteDescription.MaximumSize = new System.Drawing.Size(970, 0);
            this.lblWorkspaceNoteDescription.Name = "lblWorkspaceNoteDescription";
            this.lblWorkspaceNoteDescription.TabIndex = 1;
            this.lblWorkspaceNoteDescription.Text = "The navigation shows the tools available to your authenticated role. Use the sidebar to open a workflow; existing access restrictions remain in effect.";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.ClientSize = new System.Drawing.Size(1360, 820);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.panelSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1100, 700);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Lending System | Workspace";
            ((System.ComponentModel.ISupportInitialize)(this.panelSidebar)).EndInit();
            this.panelSidebar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelHeader)).EndInit();
            this.panelHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelContent)).EndInit();
            this.panelContent.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelUserBadge)).EndInit();
            this.panelUserBadge.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelOriginationCard)).EndInit();
            this.panelOriginationCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelServicingCard)).EndInit();
            this.panelServicingCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelAdministrationCard)).EndInit();
            this.panelAdministrationCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelWorkspaceNote)).EndInit();
            this.panelWorkspaceNote.ResumeLayout(false);
            this.panelWorkspaceNote.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelKpiPendingApplications)).EndInit();
            this.panelKpiPendingApplications.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelKpiAwaitingApproval)).EndInit();
            this.panelKpiAwaitingApproval.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelKpiActiveLoans)).EndInit();
            this.panelKpiActiveLoans.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelKpiPendingDisbursements)).EndInit();
            this.panelKpiPendingDisbursements.ResumeLayout(false);
            this.flowNavigation.ResumeLayout(false);
            this.tableDashboard.ResumeLayout(false);
            this.tableDashboardCards.ResumeLayout(false);
            this.tableKpis.ResumeLayout(false);
            this.flowOriginationActions.ResumeLayout(false);
            this.flowOriginationActions.PerformLayout();
            this.flowServicingActions.ResumeLayout(false);
            this.flowServicingActions.PerformLayout();
            this.flowAdministrationActions.ResumeLayout(false);
            this.flowAdministrationActions.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion
    }
}

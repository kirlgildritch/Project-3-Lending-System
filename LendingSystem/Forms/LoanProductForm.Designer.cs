namespace LendingSystem.Forms
{
    partial class LoanProductForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelBackground = new Krypton.Toolkit.KryptonPanel();
            this.tableMain = new System.Windows.Forms.TableLayoutPanel();
            this.tableHeader = new System.Windows.Forms.TableLayoutPanel();
            this.panelHeading = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.btnAddProduct = new Krypton.Toolkit.KryptonButton();
            this.tableToolbar = new System.Windows.Forms.TableLayoutPanel();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new Krypton.Toolkit.KryptonTextBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new Krypton.Toolkit.KryptonComboBox();
            this.btnRefresh = new Krypton.Toolkit.KryptonButton();
            this.panelCardsHost = new System.Windows.Forms.Panel();
            this.flowProductCards = new System.Windows.Forms.FlowLayoutPanel();
            this.lblEmptyState = new System.Windows.Forms.Label();
            this.tableActions = new System.Windows.Forms.TableLayoutPanel();
            this.lblSelection = new System.Windows.Forms.Label();
            this.flowActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnManageTerm = new Krypton.Toolkit.KryptonButton();
            this.btnActivate = new Krypton.Toolkit.KryptonButton();
            this.btnDeactivate = new Krypton.Toolkit.KryptonButton();
            this.btnEditProduct = new Krypton.Toolkit.KryptonButton();
            this.panelDetails = new Krypton.Toolkit.KryptonPanel();
            this.tableDetails = new System.Windows.Forms.TableLayoutPanel();
            this.panelDetailHeading = new System.Windows.Forms.Panel();
            this.lblDetailsHeading = new System.Windows.Forms.Label();
            this.lblDetailsDescription = new System.Windows.Forms.Label();
            this.panelFieldsHost = new System.Windows.Forms.Panel();
            this.tableFields = new System.Windows.Forms.TableLayoutPanel();
            this.lblBasicGroup = new System.Windows.Forms.Label();
            this.lblProductName = new System.Windows.Forms.Label();
            this.lblInterestRate = new System.Windows.Forms.Label();
            this.txtProductName = new Krypton.Toolkit.KryptonTextBox();
            this.txtInterestRate = new Krypton.Toolkit.KryptonTextBox();
            this.lblInterestType = new System.Windows.Forms.Label();
            this.lblInterestMethod = new System.Windows.Forms.Label();
            this.cmbInterestType = new Krypton.Toolkit.KryptonComboBox();
            this.cmbInterestMethod = new Krypton.Toolkit.KryptonComboBox();
            this.lblLimitsGroup = new System.Windows.Forms.Label();
            this.lblMinimumAmount = new System.Windows.Forms.Label();
            this.lblMaximumAmount = new System.Windows.Forms.Label();
            this.txtMinimumAmount = new Krypton.Toolkit.KryptonTextBox();
            this.txtMaximumAmount = new Krypton.Toolkit.KryptonTextBox();
            this.lblServiceCharge = new System.Windows.Forms.Label();
            this.txtServiceCharge = new Krypton.Toolkit.KryptonTextBox();
            this.lblPenaltyGroup = new System.Windows.Forms.Label();
            this.lblGracePeriod = new System.Windows.Forms.Label();
            this.lblPenaltyRate = new System.Windows.Forms.Label();
            this.txtGracePeriodDays = new Krypton.Toolkit.KryptonTextBox();
            this.txtPenaltyRate = new Krypton.Toolkit.KryptonTextBox();
            this.lblCollateralGroup = new System.Windows.Forms.Label();
            this.chkRequiresCollateral = new System.Windows.Forms.CheckBox();
            this.lblCollateralDescription = new System.Windows.Forms.Label();
            this.txtCollateralDescription = new Krypton.Toolkit.KryptonTextBox();
            this.flowDetailActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnClear = new Krypton.Toolkit.KryptonButton();
            this.btnSave = new Krypton.Toolkit.KryptonButton();
            this.btnUpdate = new Krypton.Toolkit.KryptonButton();
            ((System.ComponentModel.ISupportInitialize)(this.panelBackground)).BeginInit();
            this.panelBackground.SuspendLayout();
            this.tableMain.SuspendLayout();
            this.tableHeader.SuspendLayout();
            this.panelHeading.SuspendLayout();
            this.tableToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbStatus)).BeginInit();
            this.panelCardsHost.SuspendLayout();
            this.tableActions.SuspendLayout();
            this.flowActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelDetails)).BeginInit();
            this.panelDetails.SuspendLayout();
            this.tableDetails.SuspendLayout();
            this.panelDetailHeading.SuspendLayout();
            this.panelFieldsHost.SuspendLayout();
            this.tableFields.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbInterestType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbInterestMethod)).BeginInit();
            this.flowDetailActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelBackground
            // 
            this.panelBackground.Controls.Add(this.tableMain);
            this.panelBackground.Controls.Add(this.panelDetails);
            this.panelBackground.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBackground.Location = new System.Drawing.Point(0, 0);
            this.panelBackground.Name = "panelBackground";
            this.panelBackground.Padding = new System.Windows.Forms.Padding(28, 24, 28, 24);
            this.panelBackground.Size = new System.Drawing.Size(1200, 749);
            this.panelBackground.StateCommon.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.panelBackground.StateCommon.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.panelBackground.TabIndex = 0;
            // 
            // tableMain
            // 
            this.tableMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.tableMain.ColumnCount = 1;
            this.tableMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableMain.Controls.Add(this.tableHeader, 0, 0);
            this.tableMain.Controls.Add(this.tableToolbar, 0, 1);
            this.tableMain.Controls.Add(this.panelCardsHost, 0, 2);
            this.tableMain.Controls.Add(this.tableActions, 0, 3);
            this.tableMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableMain.Location = new System.Drawing.Point(28, 24);
            this.tableMain.Name = "tableMain";
            this.tableMain.RowCount = 4;
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 78F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.tableMain.Size = new System.Drawing.Size(1144, 701);
            this.tableMain.TabIndex = 0;
            // 
            // tableHeader
            // 
            this.tableHeader.ColumnCount = 2;
            this.tableHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 170F));
            this.tableHeader.Controls.Add(this.panelHeading, 0, 0);
            this.tableHeader.Controls.Add(this.btnAddProduct, 1, 0);
            this.tableHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableHeader.Location = new System.Drawing.Point(3, 3);
            this.tableHeader.Name = "tableHeader";
            this.tableHeader.RowCount = 1;
            this.tableHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableHeader.Size = new System.Drawing.Size(1138, 72);
            this.tableHeader.TabIndex = 0;
            // 
            // panelHeading
            // 
            this.panelHeading.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.panelHeading.Controls.Add(this.lblTitle);
            this.panelHeading.Controls.Add(this.lblDescription);
            this.panelHeading.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelHeading.Location = new System.Drawing.Point(3, 3);
            this.panelHeading.Name = "panelHeading";
            this.panelHeading.Size = new System.Drawing.Size(962, 66);
            this.panelHeading.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 22F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(393, 41);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Loan Product Management";
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblDescription.Location = new System.Drawing.Point(3, 46);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(336, 17);
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Text = "Search and manage loan products, terms, and eligibility.";
            // 
            // btnAddProduct
            // 
            this.btnAddProduct.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAddProduct.Location = new System.Drawing.Point(976, 12);
            this.btnAddProduct.Margin = new System.Windows.Forms.Padding(8, 12, 0, 12);
            this.btnAddProduct.Name = "btnAddProduct";
            this.btnAddProduct.Size = new System.Drawing.Size(162, 48);
            this.btnAddProduct.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnAddProduct.StateCommon.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnAddProduct.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnAddProduct.StateCommon.Border.Rounding = 7F;
            this.btnAddProduct.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnAddProduct.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAddProduct.TabIndex = 1;
            this.btnAddProduct.Values.Text = "+  Add Product";
            this.btnAddProduct.Click += new System.EventHandler(this.btnAddProduct_Click);
            // 
            // tableToolbar
            // 
            this.tableToolbar.ColumnCount = 5;
            this.tableToolbar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 72F));
            this.tableToolbar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableToolbar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 64F));
            this.tableToolbar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 145F));
            this.tableToolbar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tableToolbar.Controls.Add(this.lblSearch, 0, 0);
            this.tableToolbar.Controls.Add(this.txtSearch, 1, 0);
            this.tableToolbar.Controls.Add(this.lblStatus, 2, 0);
            this.tableToolbar.Controls.Add(this.cmbStatus, 3, 0);
            this.tableToolbar.Controls.Add(this.btnRefresh, 4, 0);
            this.tableToolbar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableToolbar.Location = new System.Drawing.Point(3, 81);
            this.tableToolbar.Name = "tableToolbar";
            this.tableToolbar.Size = new System.Drawing.Size(1138, 56);
            this.tableToolbar.TabIndex = 1;
            // 
            // lblSearch
            // 
            this.lblSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblSearch.Location = new System.Drawing.Point(3, 0);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(66, 56);
            this.lblSearch.TabIndex = 0;
            this.lblSearch.Text = "Search";
            this.lblSearch.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtSearch
            // 
            this.txtSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSearch.Location = new System.Drawing.Point(72, 13);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(0, 13, 8, 13);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(749, 27);
            this.txtSearch.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtSearch.StateCommon.Border.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.txtSearch.StateCommon.Border.Rounding = 5F;
            this.txtSearch.StateCommon.Content.Color1 = System.Drawing.Color.White;
            this.txtSearch.TabIndex = 1;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // lblStatus
            // 
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblStatus.Location = new System.Drawing.Point(832, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(58, 56);
            this.lblStatus.TabIndex = 2;
            this.lblStatus.Text = "Status";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbStatus
            // 
            this.cmbStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Location = new System.Drawing.Point(893, 14);
            this.cmbStatus.Margin = new System.Windows.Forms.Padding(0, 14, 8, 14);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(137, 28);
            this.cmbStatus.StateCommon.ComboBox.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.cmbStatus.StateCommon.ComboBox.Content.Color1 = System.Drawing.Color.White;
            this.cmbStatus.TabIndex = 3;
            this.cmbStatus.SelectedIndexChanged += new System.EventHandler(this.cmbStatus_SelectedIndexChanged);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnRefresh.Location = new System.Drawing.Point(1038, 12);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(0, 12, 0, 12);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 32);
            this.btnRefresh.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnRefresh.StateCommon.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnRefresh.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnRefresh.StateCommon.Border.Rounding = 6F;
            this.btnRefresh.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnRefresh.TabIndex = 4;
            this.btnRefresh.Values.Text = "Refresh";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // panelCardsHost
            // 
            this.panelCardsHost.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.panelCardsHost.Controls.Add(this.flowProductCards);
            this.panelCardsHost.Controls.Add(this.lblEmptyState);
            this.panelCardsHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCardsHost.Location = new System.Drawing.Point(3, 143);
            this.panelCardsHost.Name = "panelCardsHost";
            this.panelCardsHost.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.panelCardsHost.Size = new System.Drawing.Size(1138, 499);
            this.panelCardsHost.TabIndex = 2;
            // 
            // flowProductCards
            // 
            this.flowProductCards.AutoScroll = true;
            this.flowProductCards.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.flowProductCards.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowProductCards.Location = new System.Drawing.Point(0, 4);
            this.flowProductCards.Name = "flowProductCards";
            this.flowProductCards.Padding = new System.Windows.Forms.Padding(2);
            this.flowProductCards.Size = new System.Drawing.Size(1138, 491);
            this.flowProductCards.TabIndex = 0;
            // 
            // lblEmptyState
            // 
            this.lblEmptyState.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblEmptyState.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEmptyState.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblEmptyState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblEmptyState.Location = new System.Drawing.Point(0, 4);
            this.lblEmptyState.Name = "lblEmptyState";
            this.lblEmptyState.Size = new System.Drawing.Size(1138, 491);
            this.lblEmptyState.TabIndex = 1;
            this.lblEmptyState.Text = "No products to display.";
            this.lblEmptyState.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tableActions
            // 
            this.tableActions.ColumnCount = 2;
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 516F));
            this.tableActions.Controls.Add(this.lblSelection, 0, 0);
            this.tableActions.Controls.Add(this.flowActions, 1, 0);
            this.tableActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableActions.Location = new System.Drawing.Point(3, 648);
            this.tableActions.Name = "tableActions";
            this.tableActions.RowCount = 1;
            this.tableActions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableActions.Size = new System.Drawing.Size(1138, 50);
            this.tableActions.TabIndex = 3;
            // 
            // lblSelection
            // 
            this.lblSelection.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSelection.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSelection.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblSelection.Location = new System.Drawing.Point(3, 0);
            this.lblSelection.Name = "lblSelection";
            this.lblSelection.Size = new System.Drawing.Size(616, 50);
            this.lblSelection.TabIndex = 0;
            this.lblSelection.Text = "Select a product card to manage it.";
            this.lblSelection.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // flowActions
            // 
            this.flowActions.Controls.Add(this.btnManageTerm);
            this.flowActions.Controls.Add(this.btnActivate);
            this.flowActions.Controls.Add(this.btnDeactivate);
            this.flowActions.Controls.Add(this.btnEditProduct);
            this.flowActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowActions.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flowActions.Location = new System.Drawing.Point(625, 3);
            this.flowActions.Name = "flowActions";
            this.flowActions.Size = new System.Drawing.Size(510, 44);
            this.flowActions.TabIndex = 1;
            this.flowActions.WrapContents = false;
            // 
            // btnManageTerm
            // 
            this.btnManageTerm.Location = new System.Drawing.Point(398, 9);
            this.btnManageTerm.Margin = new System.Windows.Forms.Padding(6, 9, 0, 0);
            this.btnManageTerm.Name = "btnManageTerm";
            this.btnManageTerm.Size = new System.Drawing.Size(112, 38);
            this.btnManageTerm.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnManageTerm.StateCommon.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnManageTerm.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnManageTerm.StateCommon.Border.Rounding = 6F;
            this.btnManageTerm.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnManageTerm.TabIndex = 0;
            this.btnManageTerm.Values.Text = "Manage Terms";
            this.btnManageTerm.Click += new System.EventHandler(this.btnManageTerm_Click);
            // 
            // btnActivate
            // 
            this.btnActivate.Location = new System.Drawing.Point(280, 9);
            this.btnActivate.Margin = new System.Windows.Forms.Padding(6, 9, 0, 0);
            this.btnActivate.Name = "btnActivate";
            this.btnActivate.Size = new System.Drawing.Size(112, 38);
            this.btnActivate.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.btnActivate.StateCommon.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.btnActivate.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnActivate.StateCommon.Border.Rounding = 6F;
            this.btnActivate.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnActivate.TabIndex = 1;
            this.btnActivate.Values.Text = "Activate";
            this.btnActivate.Click += new System.EventHandler(this.btnActivate_Click);
            // 
            // btnDeactivate
            // 
            this.btnDeactivate.Location = new System.Drawing.Point(162, 9);
            this.btnDeactivate.Margin = new System.Windows.Forms.Padding(6, 9, 0, 0);
            this.btnDeactivate.Name = "btnDeactivate";
            this.btnDeactivate.Size = new System.Drawing.Size(112, 38);
            this.btnDeactivate.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(29)))), ((int)(((byte)(29)))));
            this.btnDeactivate.StateCommon.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(29)))), ((int)(((byte)(29)))));
            this.btnDeactivate.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnDeactivate.StateCommon.Border.Rounding = 6F;
            this.btnDeactivate.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnDeactivate.TabIndex = 2;
            this.btnDeactivate.Values.Text = "Deactivate";
            this.btnDeactivate.Click += new System.EventHandler(this.btnDeactivate_Click);
            // 
            // btnEditProduct
            // 
            this.btnEditProduct.Location = new System.Drawing.Point(44, 9);
            this.btnEditProduct.Margin = new System.Windows.Forms.Padding(6, 9, 0, 0);
            this.btnEditProduct.Name = "btnEditProduct";
            this.btnEditProduct.Size = new System.Drawing.Size(112, 38);
            this.btnEditProduct.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnEditProduct.StateCommon.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnEditProduct.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnEditProduct.StateCommon.Border.Rounding = 6F;
            this.btnEditProduct.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnEditProduct.TabIndex = 3;
            this.btnEditProduct.Values.Text = "Edit";
            this.btnEditProduct.Click += new System.EventHandler(this.btnEditProduct_Click);
            // 
            // panelDetails
            // 
            this.panelDetails.Controls.Add(this.tableDetails);
            this.panelDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDetails.Location = new System.Drawing.Point(28, 24);
            this.panelDetails.Name = "panelDetails";
            this.panelDetails.Padding = new System.Windows.Forms.Padding(28, 24, 28, 24);
            this.panelDetails.Size = new System.Drawing.Size(1144, 701);
            this.panelDetails.StateCommon.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.panelDetails.StateCommon.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.panelDetails.TabIndex = 1;
            this.panelDetails.Visible = false;
            // 
            // tableDetails
            // 
            this.tableDetails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.tableDetails.ColumnCount = 1;
            this.tableDetails.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableDetails.Controls.Add(this.panelDetailHeading, 0, 0);
            this.tableDetails.Controls.Add(this.panelFieldsHost, 0, 1);
            this.tableDetails.Controls.Add(this.flowDetailActions, 0, 2);
            this.tableDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableDetails.Location = new System.Drawing.Point(28, 24);
            this.tableDetails.Name = "tableDetails";
            this.tableDetails.RowCount = 3;
            this.tableDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 78F));
            this.tableDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.tableDetails.Size = new System.Drawing.Size(1088, 653);
            this.tableDetails.TabIndex = 0;
            // 
            // panelDetailHeading
            // 
            this.panelDetailHeading.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.panelDetailHeading.Controls.Add(this.lblDetailsHeading);
            this.panelDetailHeading.Controls.Add(this.lblDetailsDescription);
            this.panelDetailHeading.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDetailHeading.Location = new System.Drawing.Point(3, 3);
            this.panelDetailHeading.Name = "panelDetailHeading";
            this.panelDetailHeading.Size = new System.Drawing.Size(1082, 72);
            this.panelDetailHeading.TabIndex = 0;
            // 
            // lblDetailsHeading
            // 
            this.lblDetailsHeading.AutoSize = true;
            this.lblDetailsHeading.Font = new System.Drawing.Font("Segoe UI Semibold", 22F, System.Drawing.FontStyle.Bold);
            this.lblDetailsHeading.ForeColor = System.Drawing.Color.White;
            this.lblDetailsHeading.Location = new System.Drawing.Point(0, 0);
            this.lblDetailsHeading.Name = "lblDetailsHeading";
            this.lblDetailsHeading.Size = new System.Drawing.Size(264, 41);
            this.lblDetailsHeading.TabIndex = 0;
            this.lblDetailsHeading.Text = "New loan product";
            // 
            // lblDetailsDescription
            // 
            this.lblDetailsDescription.AutoSize = true;
            this.lblDetailsDescription.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDetailsDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblDetailsDescription.Location = new System.Drawing.Point(3, 46);
            this.lblDetailsDescription.Name = "lblDetailsDescription";
            this.lblDetailsDescription.Size = new System.Drawing.Size(377, 17);
            this.lblDetailsDescription.TabIndex = 1;
            this.lblDetailsDescription.Text = "Enter the product rates, loan limits, and servicing requirements.";
            // 
            // panelFieldsHost
            // 
            this.panelFieldsHost.AutoScroll = true;
            this.panelFieldsHost.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.panelFieldsHost.Controls.Add(this.tableFields);
            this.panelFieldsHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelFieldsHost.Location = new System.Drawing.Point(3, 81);
            this.panelFieldsHost.Name = "panelFieldsHost";
            this.panelFieldsHost.Size = new System.Drawing.Size(1082, 513);
            this.panelFieldsHost.TabIndex = 1;
            // 
            // tableFields
            // 
            this.tableFields.ColumnCount = 2;
            this.tableFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableFields.Controls.Add(this.lblBasicGroup, 0, 0);
            this.tableFields.Controls.Add(this.lblProductName, 0, 1);
            this.tableFields.Controls.Add(this.lblInterestRate, 1, 1);
            this.tableFields.Controls.Add(this.txtProductName, 0, 2);
            this.tableFields.Controls.Add(this.txtInterestRate, 1, 2);
            this.tableFields.Controls.Add(this.lblInterestType, 0, 3);
            this.tableFields.Controls.Add(this.lblInterestMethod, 1, 3);
            this.tableFields.Controls.Add(this.cmbInterestType, 0, 4);
            this.tableFields.Controls.Add(this.cmbInterestMethod, 1, 4);
            this.tableFields.Controls.Add(this.lblLimitsGroup, 0, 5);
            this.tableFields.Controls.Add(this.lblMinimumAmount, 0, 6);
            this.tableFields.Controls.Add(this.lblMaximumAmount, 1, 6);
            this.tableFields.Controls.Add(this.txtMinimumAmount, 0, 7);
            this.tableFields.Controls.Add(this.txtMaximumAmount, 1, 7);
            this.tableFields.Controls.Add(this.lblServiceCharge, 0, 8);
            this.tableFields.Controls.Add(this.txtServiceCharge, 0, 9);
            this.tableFields.Controls.Add(this.lblPenaltyGroup, 0, 10);
            this.tableFields.Controls.Add(this.lblGracePeriod, 0, 11);
            this.tableFields.Controls.Add(this.lblPenaltyRate, 1, 11);
            this.tableFields.Controls.Add(this.txtGracePeriodDays, 0, 12);
            this.tableFields.Controls.Add(this.txtPenaltyRate, 1, 12);
            this.tableFields.Controls.Add(this.lblCollateralGroup, 0, 13);
            this.tableFields.Controls.Add(this.chkRequiresCollateral, 0, 14);
            this.tableFields.Controls.Add(this.lblCollateralDescription, 0, 15);
            this.tableFields.Controls.Add(this.txtCollateralDescription, 0, 16);
            this.tableFields.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableFields.Location = new System.Drawing.Point(0, 0);
            this.tableFields.Name = "tableFields";
            this.tableFields.RowCount = 17;
            this.tableFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tableFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tableFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tableFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tableFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tableFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tableFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tableFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tableFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tableFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tableFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tableFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.tableFields.Size = new System.Drawing.Size(1082, 502);
            this.tableFields.TabIndex = 0;
            // 
            // lblBasicGroup
            // 
            this.tableFields.SetColumnSpan(this.lblBasicGroup, 2);
            this.lblBasicGroup.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblBasicGroup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(165)))), ((int)(((byte)(250)))));
            this.lblBasicGroup.Location = new System.Drawing.Point(3, 0);
            this.lblBasicGroup.Name = "lblBasicGroup";
            this.lblBasicGroup.Size = new System.Drawing.Size(100, 23);
            this.lblBasicGroup.TabIndex = 0;
            this.lblBasicGroup.Text = "BASIC INFORMATION";
            // 
            // lblProductName
            // 
            this.lblProductName.Location = new System.Drawing.Point(3, 26);
            this.lblProductName.Name = "lblProductName";
            this.lblProductName.Size = new System.Drawing.Size(100, 22);
            this.lblProductName.TabIndex = 1;
            this.lblProductName.Text = "Product name";
            // 
            // lblInterestRate
            // 
            this.lblInterestRate.Location = new System.Drawing.Point(544, 26);
            this.lblInterestRate.Name = "lblInterestRate";
            this.lblInterestRate.Size = new System.Drawing.Size(100, 22);
            this.lblInterestRate.TabIndex = 2;
            this.lblInterestRate.Text = "Annual interest rate (%)";
            // 
            // txtProductName
            // 
            this.txtProductName.Location = new System.Drawing.Point(3, 51);
            this.txtProductName.MaxLength = 100;
            this.txtProductName.Name = "txtProductName";
            this.txtProductName.Size = new System.Drawing.Size(100, 23);
            this.txtProductName.TabIndex = 3;
            // 
            // txtInterestRate
            // 
            this.txtInterestRate.Location = new System.Drawing.Point(544, 51);
            this.txtInterestRate.MaxLength = 10;
            this.txtInterestRate.Name = "txtInterestRate";
            this.txtInterestRate.Size = new System.Drawing.Size(100, 23);
            this.txtInterestRate.TabIndex = 4;
            // 
            // lblInterestType
            // 
            this.lblInterestType.Location = new System.Drawing.Point(3, 80);
            this.lblInterestType.Name = "lblInterestType";
            this.lblInterestType.Size = new System.Drawing.Size(100, 22);
            this.lblInterestType.TabIndex = 5;
            this.lblInterestType.Text = "Interest type";
            // 
            // lblInterestMethod
            // 
            this.lblInterestMethod.Location = new System.Drawing.Point(544, 80);
            this.lblInterestMethod.Name = "lblInterestMethod";
            this.lblInterestMethod.Size = new System.Drawing.Size(100, 22);
            this.lblInterestMethod.TabIndex = 6;
            this.lblInterestMethod.Text = "Interest method";
            // 
            // cmbInterestType
            // 
            this.cmbInterestType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbInterestType.Location = new System.Drawing.Point(3, 105);
            this.cmbInterestType.Name = "cmbInterestType";
            this.cmbInterestType.Size = new System.Drawing.Size(121, 22);
            this.cmbInterestType.TabIndex = 7;
            // 
            // cmbInterestMethod
            // 
            this.cmbInterestMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbInterestMethod.Location = new System.Drawing.Point(544, 105);
            this.cmbInterestMethod.Name = "cmbInterestMethod";
            this.cmbInterestMethod.Size = new System.Drawing.Size(121, 22);
            this.cmbInterestMethod.TabIndex = 8;
            // 
            // lblLimitsGroup
            // 
            this.tableFields.SetColumnSpan(this.lblLimitsGroup, 2);
            this.lblLimitsGroup.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblLimitsGroup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(165)))), ((int)(((byte)(250)))));
            this.lblLimitsGroup.Location = new System.Drawing.Point(3, 134);
            this.lblLimitsGroup.Name = "lblLimitsGroup";
            this.lblLimitsGroup.Size = new System.Drawing.Size(100, 23);
            this.lblLimitsGroup.TabIndex = 9;
            this.lblLimitsGroup.Text = "LOAN LIMITS";
            // 
            // lblMinimumAmount
            // 
            this.lblMinimumAmount.Location = new System.Drawing.Point(3, 160);
            this.lblMinimumAmount.Name = "lblMinimumAmount";
            this.lblMinimumAmount.Size = new System.Drawing.Size(100, 22);
            this.lblMinimumAmount.TabIndex = 10;
            this.lblMinimumAmount.Text = "Minimum amount";
            // 
            // lblMaximumAmount
            // 
            this.lblMaximumAmount.Location = new System.Drawing.Point(544, 160);
            this.lblMaximumAmount.Name = "lblMaximumAmount";
            this.lblMaximumAmount.Size = new System.Drawing.Size(100, 22);
            this.lblMaximumAmount.TabIndex = 11;
            this.lblMaximumAmount.Text = "Maximum amount";
            // 
            // txtMinimumAmount
            // 
            this.txtMinimumAmount.Location = new System.Drawing.Point(3, 185);
            this.txtMinimumAmount.MaxLength = 20;
            this.txtMinimumAmount.Name = "txtMinimumAmount";
            this.txtMinimumAmount.Size = new System.Drawing.Size(100, 23);
            this.txtMinimumAmount.TabIndex = 12;
            // 
            // txtMaximumAmount
            // 
            this.txtMaximumAmount.Location = new System.Drawing.Point(544, 185);
            this.txtMaximumAmount.MaxLength = 20;
            this.txtMaximumAmount.Name = "txtMaximumAmount";
            this.txtMaximumAmount.Size = new System.Drawing.Size(100, 23);
            this.txtMaximumAmount.TabIndex = 13;
            // 
            // lblServiceCharge
            // 
            this.tableFields.SetColumnSpan(this.lblServiceCharge, 2);
            this.lblServiceCharge.Location = new System.Drawing.Point(3, 214);
            this.lblServiceCharge.Name = "lblServiceCharge";
            this.lblServiceCharge.Size = new System.Drawing.Size(100, 22);
            this.lblServiceCharge.TabIndex = 14;
            this.lblServiceCharge.Text = "Service charge";
            // 
            // txtServiceCharge
            // 
            this.tableFields.SetColumnSpan(this.txtServiceCharge, 2);
            this.txtServiceCharge.Location = new System.Drawing.Point(3, 239);
            this.txtServiceCharge.MaxLength = 20;
            this.txtServiceCharge.Name = "txtServiceCharge";
            this.txtServiceCharge.Size = new System.Drawing.Size(100, 23);
            this.txtServiceCharge.TabIndex = 15;
            // 
            // lblPenaltyGroup
            // 
            this.tableFields.SetColumnSpan(this.lblPenaltyGroup, 2);
            this.lblPenaltyGroup.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPenaltyGroup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(165)))), ((int)(((byte)(250)))));
            this.lblPenaltyGroup.Location = new System.Drawing.Point(3, 268);
            this.lblPenaltyGroup.Name = "lblPenaltyGroup";
            this.lblPenaltyGroup.Size = new System.Drawing.Size(100, 23);
            this.lblPenaltyGroup.TabIndex = 16;
            this.lblPenaltyGroup.Text = "PENALTY SETTINGS";
            // 
            // lblGracePeriod
            // 
            this.lblGracePeriod.Location = new System.Drawing.Point(3, 294);
            this.lblGracePeriod.Name = "lblGracePeriod";
            this.lblGracePeriod.Size = new System.Drawing.Size(100, 22);
            this.lblGracePeriod.TabIndex = 17;
            this.lblGracePeriod.Text = "Grace period (days)";
            // 
            // lblPenaltyRate
            // 
            this.lblPenaltyRate.Location = new System.Drawing.Point(544, 294);
            this.lblPenaltyRate.Name = "lblPenaltyRate";
            this.lblPenaltyRate.Size = new System.Drawing.Size(100, 22);
            this.lblPenaltyRate.TabIndex = 18;
            this.lblPenaltyRate.Text = "Monthly penalty rate (%)";
            // 
            // txtGracePeriodDays
            // 
            this.txtGracePeriodDays.Location = new System.Drawing.Point(3, 319);
            this.txtGracePeriodDays.MaxLength = 10;
            this.txtGracePeriodDays.Name = "txtGracePeriodDays";
            this.txtGracePeriodDays.Size = new System.Drawing.Size(100, 23);
            this.txtGracePeriodDays.TabIndex = 19;
            // 
            // txtPenaltyRate
            // 
            this.txtPenaltyRate.Location = new System.Drawing.Point(544, 319);
            this.txtPenaltyRate.MaxLength = 10;
            this.txtPenaltyRate.Name = "txtPenaltyRate";
            this.txtPenaltyRate.Size = new System.Drawing.Size(100, 23);
            this.txtPenaltyRate.TabIndex = 20;
            // 
            // lblCollateralGroup
            // 
            this.tableFields.SetColumnSpan(this.lblCollateralGroup, 2);
            this.lblCollateralGroup.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCollateralGroup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(165)))), ((int)(((byte)(250)))));
            this.lblCollateralGroup.Location = new System.Drawing.Point(3, 348);
            this.lblCollateralGroup.Name = "lblCollateralGroup";
            this.lblCollateralGroup.Size = new System.Drawing.Size(100, 23);
            this.lblCollateralGroup.TabIndex = 21;
            this.lblCollateralGroup.Text = "COLLATERAL";
            // 
            // chkRequiresCollateral
            // 
            this.chkRequiresCollateral.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.tableFields.SetColumnSpan(this.chkRequiresCollateral, 2);
            this.chkRequiresCollateral.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.chkRequiresCollateral.Location = new System.Drawing.Point(3, 377);
            this.chkRequiresCollateral.Name = "chkRequiresCollateral";
            this.chkRequiresCollateral.Size = new System.Drawing.Size(104, 20);
            this.chkRequiresCollateral.TabIndex = 22;
            this.chkRequiresCollateral.Text = "Requires collateral";
            this.chkRequiresCollateral.UseVisualStyleBackColor = false;
            // 
            // lblCollateralDescription
            // 
            this.tableFields.SetColumnSpan(this.lblCollateralDescription, 2);
            this.lblCollateralDescription.Location = new System.Drawing.Point(3, 400);
            this.lblCollateralDescription.Name = "lblCollateralDescription";
            this.lblCollateralDescription.Size = new System.Drawing.Size(100, 22);
            this.lblCollateralDescription.TabIndex = 23;
            this.lblCollateralDescription.Text = "Collateral description";
            // 
            // txtCollateralDescription
            // 
            this.tableFields.SetColumnSpan(this.txtCollateralDescription, 2);
            this.txtCollateralDescription.Location = new System.Drawing.Point(3, 425);
            this.txtCollateralDescription.MaxLength = 255;
            this.txtCollateralDescription.Multiline = true;
            this.txtCollateralDescription.Name = "txtCollateralDescription";
            this.txtCollateralDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtCollateralDescription.Size = new System.Drawing.Size(100, 20);
            this.txtCollateralDescription.TabIndex = 24;
            // 
            // flowDetailActions
            // 
            this.flowDetailActions.Controls.Add(this.btnClear);
            this.flowDetailActions.Controls.Add(this.btnSave);
            this.flowDetailActions.Controls.Add(this.btnUpdate);
            this.flowDetailActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowDetailActions.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flowDetailActions.Location = new System.Drawing.Point(3, 600);
            this.flowDetailActions.Name = "flowDetailActions";
            this.flowDetailActions.Size = new System.Drawing.Size(1082, 50);
            this.flowDetailActions.TabIndex = 2;
            this.flowDetailActions.WrapContents = false;
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(950, 9);
            this.btnClear.Margin = new System.Windows.Forms.Padding(6, 9, 0, 0);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(132, 38);
            this.btnClear.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnClear.StateCommon.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnClear.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnClear.StateCommon.Border.Rounding = 6F;
            this.btnClear.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnClear.TabIndex = 0;
            this.btnClear.Values.Text = "Cancel";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(812, 9);
            this.btnSave.Margin = new System.Windows.Forms.Padding(6, 9, 0, 0);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(132, 38);
            this.btnSave.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnSave.StateCommon.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnSave.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnSave.StateCommon.Border.Rounding = 6F;
            this.btnSave.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnSave.TabIndex = 1;
            this.btnSave.Values.Text = "Save";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(674, 9);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(6, 9, 0, 0);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(132, 38);
            this.btnUpdate.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnUpdate.StateCommon.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnUpdate.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnUpdate.StateCommon.Border.Rounding = 6F;
            this.btnUpdate.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnUpdate.TabIndex = 2;
            this.btnUpdate.Values.Text = "Save Changes";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // LoanProductForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.ClientSize = new System.Drawing.Size(1200, 749);
            this.Controls.Add(this.panelBackground);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1000, 650);
            this.Name = "LoanProductForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Loan Product Management";
            this.Load += new System.EventHandler(this.LoanProductForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.panelBackground)).EndInit();
            this.panelBackground.ResumeLayout(false);
            this.tableMain.ResumeLayout(false);
            this.tableHeader.ResumeLayout(false);
            this.panelHeading.ResumeLayout(false);
            this.panelHeading.PerformLayout();
            this.tableToolbar.ResumeLayout(false);
            this.tableToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbStatus)).EndInit();
            this.panelCardsHost.ResumeLayout(false);
            this.tableActions.ResumeLayout(false);
            this.flowActions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelDetails)).EndInit();
            this.panelDetails.ResumeLayout(false);
            this.tableDetails.ResumeLayout(false);
            this.panelDetailHeading.ResumeLayout(false);
            this.panelDetailHeading.PerformLayout();
            this.panelFieldsHost.ResumeLayout(false);
            this.tableFields.ResumeLayout(false);
            this.tableFields.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbInterestType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbInterestMethod)).EndInit();
            this.flowDetailActions.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Krypton.Toolkit.KryptonPanel panelBackground, panelDetails;
        private System.Windows.Forms.TableLayoutPanel tableMain, tableHeader, tableToolbar, tableActions, tableDetails, tableFields;
        private System.Windows.Forms.Panel panelHeading, panelCardsHost, panelDetailHeading, panelFieldsHost;
        private System.Windows.Forms.Label lblTitle, lblDescription, lblSearch, lblStatus, lblEmptyState, lblSelection;
        private System.Windows.Forms.Label lblDetailsHeading, lblDetailsDescription;
        private System.Windows.Forms.Label lblBasicGroup, lblProductName, lblInterestRate, lblInterestType, lblInterestMethod;
        private System.Windows.Forms.Label lblLimitsGroup, lblMinimumAmount, lblMaximumAmount, lblServiceCharge;
        private System.Windows.Forms.Label lblPenaltyGroup, lblGracePeriod, lblPenaltyRate, lblCollateralGroup, lblCollateralDescription;
        private Krypton.Toolkit.KryptonButton btnAddProduct, btnRefresh, btnManageTerm, btnActivate, btnDeactivate, btnEditProduct;
        private Krypton.Toolkit.KryptonButton btnClear, btnSave, btnUpdate;
        private Krypton.Toolkit.KryptonTextBox txtSearch, txtProductName, txtInterestRate, txtMinimumAmount, txtMaximumAmount;
        private Krypton.Toolkit.KryptonTextBox txtServiceCharge, txtGracePeriodDays, txtPenaltyRate, txtCollateralDescription;
        private Krypton.Toolkit.KryptonComboBox cmbStatus, cmbInterestType, cmbInterestMethod;
        private System.Windows.Forms.CheckBox chkRequiresCollateral;
        private System.Windows.Forms.FlowLayoutPanel flowProductCards, flowActions, flowDetailActions;
    }
}

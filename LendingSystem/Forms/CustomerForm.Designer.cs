namespace LendingSystem.Forms
{
    partial class CustomerForm
    {
        private System.ComponentModel.IContainer components = null;
        private Krypton.Toolkit.KryptonPanel panelBackground;
        private System.Windows.Forms.TableLayoutPanel tableMain;
        private System.Windows.Forms.TableLayoutPanel tableHeader;
        private System.Windows.Forms.Panel panelHeading;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TableLayoutPanel tableFilters;
        private System.Windows.Forms.Label label1;
        private Krypton.Toolkit.KryptonTextBox txtSearchCustomer;
        private System.Windows.Forms.Label lblFilter;
        private Krypton.Toolkit.KryptonComboBox cmbCustomerFilter;
        private Krypton.Toolkit.KryptonButton btnRefresh;
        private System.Windows.Forms.Panel panelCardsHost;
        private System.Windows.Forms.FlowLayoutPanel flowCustomerCards;
        private System.Windows.Forms.Label lblEmptyState;
        private System.Windows.Forms.TableLayoutPanel tableActions;
        private System.Windows.Forms.Label lblSelection;
        private System.Windows.Forms.FlowLayoutPanel flowActions;
        private Krypton.Toolkit.KryptonButton btnSaveCustomer;
        private Krypton.Toolkit.KryptonButton btnUpdate;
        private Krypton.Toolkit.KryptonButton btnDelete;
        private Krypton.Toolkit.KryptonButton btnActiveCustomer;
        private Krypton.Toolkit.KryptonButton btnClear;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelBackground = new Krypton.Toolkit.KryptonPanel();
            this.tableMain = new System.Windows.Forms.TableLayoutPanel();
            this.tableHeader = new System.Windows.Forms.TableLayoutPanel();
            this.panelHeading = new System.Windows.Forms.Panel();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnSaveCustomer = new Krypton.Toolkit.KryptonButton();
            this.tableFilters = new System.Windows.Forms.TableLayoutPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.txtSearchCustomer = new Krypton.Toolkit.KryptonTextBox();
            this.lblFilter = new System.Windows.Forms.Label();
            this.cmbCustomerFilter = new Krypton.Toolkit.KryptonComboBox();
            this.btnRefresh = new Krypton.Toolkit.KryptonButton();
            this.panelCardsHost = new System.Windows.Forms.Panel();
            this.flowCustomerCards = new System.Windows.Forms.FlowLayoutPanel();
            this.lblEmptyState = new System.Windows.Forms.Label();
            this.tableActions = new System.Windows.Forms.TableLayoutPanel();
            this.lblSelection = new System.Windows.Forms.Label();
            this.flowActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnClear = new Krypton.Toolkit.KryptonButton();
            this.btnActiveCustomer = new Krypton.Toolkit.KryptonButton();
            this.btnDelete = new Krypton.Toolkit.KryptonButton();
            this.btnUpdate = new Krypton.Toolkit.KryptonButton();
            ((System.ComponentModel.ISupportInitialize)(this.panelBackground)).BeginInit();
            this.panelBackground.SuspendLayout();
            this.tableMain.SuspendLayout();
            this.tableHeader.SuspendLayout();
            this.panelHeading.SuspendLayout();
            this.tableFilters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbCustomerFilter)).BeginInit();
            this.panelCardsHost.SuspendLayout();
            this.tableActions.SuspendLayout();
            this.flowActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelBackground
            // 
            this.panelBackground.Controls.Add(this.tableMain);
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
            this.tableMain.Controls.Add(this.tableFilters, 0, 1);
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
            this.tableHeader.Controls.Add(this.btnSaveCustomer, 1, 0);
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
            this.panelHeading.Controls.Add(this.lblDescription);
            this.panelHeading.Controls.Add(this.lblTitle);
            this.panelHeading.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelHeading.Location = new System.Drawing.Point(3, 3);
            this.panelHeading.Name = "panelHeading";
            this.panelHeading.Size = new System.Drawing.Size(962, 66);
            this.panelHeading.TabIndex = 0;
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblDescription.Location = new System.Drawing.Point(3, 46);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(347, 17);
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Text = "Search and manage customer records and account status.";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 22F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(343, 41);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Customer Management";
            // 
            // btnSaveCustomer
            // 
            this.btnSaveCustomer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSaveCustomer.Location = new System.Drawing.Point(976, 12);
            this.btnSaveCustomer.Margin = new System.Windows.Forms.Padding(8, 12, 0, 12);
            this.btnSaveCustomer.Name = "btnSaveCustomer";
            this.btnSaveCustomer.OverrideDefault.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnSaveCustomer.OverrideDefault.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnSaveCustomer.OverrideDefault.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnSaveCustomer.OverrideDefault.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnSaveCustomer.Size = new System.Drawing.Size(162, 48);
            this.btnSaveCustomer.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnSaveCustomer.StateCommon.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnSaveCustomer.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnSaveCustomer.StateCommon.Border.Rounding = 7F;
            this.btnSaveCustomer.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnSaveCustomer.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSaveCustomer.StateNormal.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnSaveCustomer.StateNormal.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnSaveCustomer.StateNormal.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnSaveCustomer.StateNormal.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnSaveCustomer.StatePressed.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(64)))), ((int)(((byte)(175)))));
            this.btnSaveCustomer.StatePressed.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(64)))), ((int)(((byte)(175)))));
            this.btnSaveCustomer.StatePressed.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnSaveCustomer.StatePressed.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnSaveCustomer.StateTracking.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.btnSaveCustomer.StateTracking.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.btnSaveCustomer.StateTracking.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnSaveCustomer.StateTracking.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnSaveCustomer.TabIndex = 0;
            this.btnSaveCustomer.Values.Text = "+  Add Customer";
            this.btnSaveCustomer.Click += new System.EventHandler(this.btnSaveCustomer_Click);
            // 
            // tableFilters
            // 
            this.tableFilters.ColumnCount = 5;
            this.tableFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 72F));
            this.tableFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 64F));
            this.tableFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 145F));
            this.tableFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tableFilters.Controls.Add(this.label1, 0, 0);
            this.tableFilters.Controls.Add(this.txtSearchCustomer, 1, 0);
            this.tableFilters.Controls.Add(this.lblFilter, 2, 0);
            this.tableFilters.Controls.Add(this.cmbCustomerFilter, 3, 0);
            this.tableFilters.Controls.Add(this.btnRefresh, 4, 0);
            this.tableFilters.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableFilters.Location = new System.Drawing.Point(3, 81);
            this.tableFilters.Name = "tableFilters";
            this.tableFilters.RowCount = 1;
            this.tableFilters.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableFilters.Size = new System.Drawing.Size(1138, 56);
            this.tableFilters.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.label1.Location = new System.Drawing.Point(3, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(66, 56);
            this.label1.TabIndex = 0;
            this.label1.Text = "Search";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtSearchCustomer
            // 
            this.txtSearchCustomer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSearchCustomer.Location = new System.Drawing.Point(72, 13);
            this.txtSearchCustomer.Margin = new System.Windows.Forms.Padding(0, 13, 8, 13);
            this.txtSearchCustomer.Name = "txtSearchCustomer";
            this.txtSearchCustomer.Size = new System.Drawing.Size(749, 27);
            this.txtSearchCustomer.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtSearchCustomer.StateCommon.Border.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.txtSearchCustomer.StateCommon.Border.Rounding = 5F;
            this.txtSearchCustomer.StateCommon.Content.Color1 = System.Drawing.Color.White;
            this.txtSearchCustomer.TabIndex = 1;
            this.txtSearchCustomer.TextChanged += new System.EventHandler(this.txtSearchCustomer_TextChanged);
            // 
            // lblFilter
            // 
            this.lblFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFilter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblFilter.Location = new System.Drawing.Point(832, 0);
            this.lblFilter.Name = "lblFilter";
            this.lblFilter.Size = new System.Drawing.Size(58, 56);
            this.lblFilter.TabIndex = 3;
            this.lblFilter.Text = "Status";
            this.lblFilter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbCustomerFilter
            // 
            this.cmbCustomerFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbCustomerFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCustomerFilter.Location = new System.Drawing.Point(893, 14);
            this.cmbCustomerFilter.Margin = new System.Windows.Forms.Padding(0, 14, 8, 14);
            this.cmbCustomerFilter.Name = "cmbCustomerFilter";
            this.cmbCustomerFilter.Size = new System.Drawing.Size(137, 28);
            this.cmbCustomerFilter.StateCommon.ComboBox.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.cmbCustomerFilter.StateCommon.ComboBox.Content.Color1 = System.Drawing.Color.White;
            this.cmbCustomerFilter.TabIndex = 4;
            this.cmbCustomerFilter.SelectedIndexChanged += new System.EventHandler(this.cmbCustomerFilter_SelectedIndexChanged);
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
            this.btnRefresh.TabIndex = 5;
            this.btnRefresh.Values.Text = "Refresh";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // panelCardsHost
            // 
            this.panelCardsHost.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.panelCardsHost.Controls.Add(this.flowCustomerCards);
            this.panelCardsHost.Controls.Add(this.lblEmptyState);
            this.panelCardsHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCardsHost.Location = new System.Drawing.Point(3, 143);
            this.panelCardsHost.Name = "panelCardsHost";
            this.panelCardsHost.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.panelCardsHost.Size = new System.Drawing.Size(1138, 499);
            this.panelCardsHost.TabIndex = 2;
            // 
            // flowCustomerCards
            // 
            this.flowCustomerCards.AutoScroll = true;
            this.flowCustomerCards.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.flowCustomerCards.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowCustomerCards.Location = new System.Drawing.Point(0, 4);
            this.flowCustomerCards.Name = "flowCustomerCards";
            this.flowCustomerCards.Padding = new System.Windows.Forms.Padding(2);
            this.flowCustomerCards.Size = new System.Drawing.Size(1138, 491);
            this.flowCustomerCards.TabIndex = 0;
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
            this.lblEmptyState.Text = "No customers to display.";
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
            this.lblSelection.Text = "Select a customer card to manage it.";
            this.lblSelection.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // flowActions
            // 
            this.flowActions.Controls.Add(this.btnClear);
            this.flowActions.Controls.Add(this.btnActiveCustomer);
            this.flowActions.Controls.Add(this.btnDelete);
            this.flowActions.Controls.Add(this.btnUpdate);
            this.flowActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowActions.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flowActions.Location = new System.Drawing.Point(625, 3);
            this.flowActions.Name = "flowActions";
            this.flowActions.Size = new System.Drawing.Size(510, 44);
            this.flowActions.TabIndex = 1;
            this.flowActions.WrapContents = false;
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(398, 9);
            this.btnClear.Margin = new System.Windows.Forms.Padding(6, 9, 0, 0);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(112, 38);
            this.btnClear.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnClear.StateCommon.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnClear.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnClear.StateCommon.Border.Rounding = 6F;
            this.btnClear.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnClear.TabIndex = 0;
            this.btnClear.Values.Text = "Clear Selection";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnActiveCustomer
            // 
            this.btnActiveCustomer.Location = new System.Drawing.Point(280, 9);
            this.btnActiveCustomer.Margin = new System.Windows.Forms.Padding(6, 9, 0, 0);
            this.btnActiveCustomer.Name = "btnActiveCustomer";
            this.btnActiveCustomer.Size = new System.Drawing.Size(112, 38);
            this.btnActiveCustomer.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.btnActiveCustomer.StateCommon.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.btnActiveCustomer.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnActiveCustomer.StateCommon.Border.Rounding = 6F;
            this.btnActiveCustomer.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnActiveCustomer.TabIndex = 1;
            this.btnActiveCustomer.Values.Text = "Activate";
            this.btnActiveCustomer.Click += new System.EventHandler(this.btnActiveCustomer_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(162, 9);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(6, 9, 0, 0);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(112, 38);
            this.btnDelete.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(29)))), ((int)(((byte)(29)))));
            this.btnDelete.StateCommon.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(29)))), ((int)(((byte)(29)))));
            this.btnDelete.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnDelete.StateCommon.Border.Rounding = 6F;
            this.btnDelete.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnDelete.TabIndex = 2;
            this.btnDelete.Values.Text = "Deactivate";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(44, 9);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(6, 9, 0, 0);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(112, 38);
            this.btnUpdate.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnUpdate.StateCommon.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnUpdate.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnUpdate.StateCommon.Border.Rounding = 6F;
            this.btnUpdate.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnUpdate.TabIndex = 3;
            this.btnUpdate.Values.Text = "Edit";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // CustomerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.ClientSize = new System.Drawing.Size(1200, 749);
            this.Controls.Add(this.panelBackground);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1000, 650);
            this.Name = "CustomerForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Customer Management";
            this.Load += new System.EventHandler(this.CustomerForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.panelBackground)).EndInit();
            this.panelBackground.ResumeLayout(false);
            this.tableMain.ResumeLayout(false);
            this.tableHeader.ResumeLayout(false);
            this.panelHeading.ResumeLayout(false);
            this.panelHeading.PerformLayout();
            this.tableFilters.ResumeLayout(false);
            this.tableFilters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbCustomerFilter)).EndInit();
            this.panelCardsHost.ResumeLayout(false);
            this.tableActions.ResumeLayout(false);
            this.flowActions.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}

namespace LendingSystem.Forms
{
    partial class LoanApplicationForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelBackground = new Krypton.Toolkit.KryptonPanel();
            this.tableMain = new System.Windows.Forms.TableLayoutPanel();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelDetailsViewport = new System.Windows.Forms.Panel();
            this.panelApplicationDetails = new Krypton.Toolkit.KryptonPanel();
            this.tableApplicationDetails = new System.Windows.Forms.TableLayoutPanel();
            this.tableDetailsHeader = new System.Windows.Forms.TableLayoutPanel();
            this.lblDetailsTitle = new System.Windows.Forms.Label();
            this.btnSave = new Krypton.Toolkit.KryptonButton();
            this.btnClear = new Krypton.Toolkit.KryptonButton();
            this.tableGeneralFields = new System.Windows.Forms.TableLayoutPanel();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.cmbCustomer = new Krypton.Toolkit.KryptonComboBox();
            this.lblLoanProduct = new System.Windows.Forms.Label();
            this.cmbLoanProduct = new Krypton.Toolkit.KryptonComboBox();
            this.lblLoanProductTerm = new System.Windows.Forms.Label();
            this.cmbLoanProductTerm = new Krypton.Toolkit.KryptonComboBox();
            this.lblCoMaker = new System.Windows.Forms.Label();
            this.cmbCoMaker = new Krypton.Toolkit.KryptonComboBox();
            this.lblRequestedAmount = new System.Windows.Forms.Label();
            this.txtRequestedAmount = new Krypton.Toolkit.KryptonTextBox();
            this.lblLoanPurpose = new System.Windows.Forms.Label();
            this.txtLoanPurpose = new Krypton.Toolkit.KryptonTextBox();
            this.lblDesiredReleaseDate = new System.Windows.Forms.Label();
            this.dtpDesiredReleaseDate = new Krypton.Toolkit.KryptonDateTimePicker();
            this.lblCollateralSection = new System.Windows.Forms.Label();
            this.tableCollateralFields = new System.Windows.Forms.TableLayoutPanel();
            this.lblCollateralDescription = new System.Windows.Forms.Label();
            this.txtCollateralDescription = new Krypton.Toolkit.KryptonTextBox();
            this.lblCollateralEstimatedValue = new System.Windows.Forms.Label();
            this.txtCollateralEstimatedValue = new Krypton.Toolkit.KryptonTextBox();
            this.lblCollateralOwner = new System.Windows.Forms.Label();
            this.txtCollateralOwner = new Krypton.Toolkit.KryptonTextBox();
            this.panelRecords = new Krypton.Toolkit.KryptonPanel();
            this.tableRecords = new System.Windows.Forms.TableLayoutPanel();
            this.lblRecordsTitle = new System.Windows.Forms.Label();
            this.tableRecordToolbar = new System.Windows.Forms.TableLayoutPanel();
            this.lblStatusFilter = new System.Windows.Forms.Label();
            this.cmbStatusFilter = new Krypton.Toolkit.KryptonComboBox();
            this.btnRefresh = new Krypton.Toolkit.KryptonButton();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new Krypton.Toolkit.KryptonTextBox();
            this.btnSearch = new Krypton.Toolkit.KryptonButton();
            this.dgvLoanApplications = new System.Windows.Forms.DataGridView();
            this.tableRecordActions = new System.Windows.Forms.TableLayoutPanel();
            this.lblSelectedStatus = new System.Windows.Forms.Label();
            this.btnUpdate = new Krypton.Toolkit.KryptonButton();
            this.btnEvaluateApplication = new Krypton.Toolkit.KryptonButton();
            this.btnCreateLoan = new Krypton.Toolkit.KryptonButton();
            ((System.ComponentModel.ISupportInitialize)(this.panelBackground)).BeginInit();
            this.panelBackground.SuspendLayout();
            this.tableMain.SuspendLayout();
            this.panelHeader.SuspendLayout();
            this.panelDetailsViewport.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelApplicationDetails)).BeginInit();
            this.panelApplicationDetails.SuspendLayout();
            this.tableApplicationDetails.SuspendLayout();
            this.tableDetailsHeader.SuspendLayout();
            this.tableGeneralFields.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbCustomer)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbLoanProduct)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbLoanProductTerm)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbCoMaker)).BeginInit();
            this.tableCollateralFields.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelRecords)).BeginInit();
            this.panelRecords.SuspendLayout();
            this.tableRecords.SuspendLayout();
            this.tableRecordToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbStatusFilter)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoanApplications)).BeginInit();
            this.tableRecordActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelBackground
            // 
            this.panelBackground.Controls.Add(this.tableMain);
            this.panelBackground.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBackground.Location = new System.Drawing.Point(0, 0);
            this.panelBackground.Name = "panelBackground";
            this.panelBackground.Padding = new System.Windows.Forms.Padding(24, 18, 24, 22);
            this.panelBackground.Size = new System.Drawing.Size(1220, 749);
            this.panelBackground.TabIndex = 0;
            // 
            // tableMain
            // 
            this.tableMain.ColumnCount = 1;
            this.tableMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableMain.Controls.Add(this.panelHeader, 0, 0);
            this.tableMain.Controls.Add(this.panelDetailsViewport, 0, 1);
            this.tableMain.Controls.Add(this.panelRecords, 0, 2);
            this.tableMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableMain.Location = new System.Drawing.Point(24, 18);
            this.tableMain.Name = "tableMain";
            this.tableMain.RowCount = 3;
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 66F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 310F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableMain.Size = new System.Drawing.Size(1172, 709);
            this.tableMain.TabIndex = 0;
            // 
            // panelHeader
            // 
            this.panelHeader.Controls.Add(this.lblDescription);
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelHeader.Location = new System.Drawing.Point(3, 3);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1166, 60);
            this.panelHeader.TabIndex = 0;
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDescription.Location = new System.Drawing.Point(2, 44);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(456, 15);
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Text = "Create, review, search, and manage loan applications through the approval workflo" +
    "w.";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 22F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(442, 41);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Loan Application Management";
            // 
            // panelDetailsViewport
            // 
            this.panelDetailsViewport.AutoScroll = true;
            this.panelDetailsViewport.Controls.Add(this.panelApplicationDetails);
            this.panelDetailsViewport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDetailsViewport.Location = new System.Drawing.Point(3, 69);
            this.panelDetailsViewport.Name = "panelDetailsViewport";
            this.panelDetailsViewport.Size = new System.Drawing.Size(1166, 304);
            this.panelDetailsViewport.TabIndex = 1;
            // 
            // panelApplicationDetails
            // 
            this.panelApplicationDetails.Controls.Add(this.tableApplicationDetails);
            this.panelApplicationDetails.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelApplicationDetails.Location = new System.Drawing.Point(0, 0);
            this.panelApplicationDetails.Name = "panelApplicationDetails";
            this.panelApplicationDetails.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.panelApplicationDetails.Size = new System.Drawing.Size(1166, 296);
            this.panelApplicationDetails.TabIndex = 0;
            // 
            // tableApplicationDetails
            // 
            this.tableApplicationDetails.ColumnCount = 1;
            this.tableApplicationDetails.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableApplicationDetails.Controls.Add(this.tableDetailsHeader, 0, 0);
            this.tableApplicationDetails.Controls.Add(this.tableGeneralFields, 0, 1);
            this.tableApplicationDetails.Controls.Add(this.lblCollateralSection, 0, 2);
            this.tableApplicationDetails.Controls.Add(this.tableCollateralFields, 0, 3);
            this.tableApplicationDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableApplicationDetails.Location = new System.Drawing.Point(16, 12);
            this.tableApplicationDetails.Name = "tableApplicationDetails";
            this.tableApplicationDetails.RowCount = 4;
            this.tableApplicationDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tableApplicationDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 152F));
            this.tableApplicationDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableApplicationDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.tableApplicationDetails.Size = new System.Drawing.Size(1134, 272);
            this.tableApplicationDetails.TabIndex = 0;
            // 
            // tableDetailsHeader
            // 
            this.tableDetailsHeader.ColumnCount = 3;
            this.tableDetailsHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableDetailsHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 156F));
            this.tableDetailsHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 92F));
            this.tableDetailsHeader.Controls.Add(this.lblDetailsTitle, 0, 0);
            this.tableDetailsHeader.Controls.Add(this.btnSave, 1, 0);
            this.tableDetailsHeader.Controls.Add(this.btnClear, 2, 0);
            this.tableDetailsHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableDetailsHeader.Location = new System.Drawing.Point(3, 3);
            this.tableDetailsHeader.Name = "tableDetailsHeader";
            this.tableDetailsHeader.RowCount = 1;
            this.tableDetailsHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableDetailsHeader.Size = new System.Drawing.Size(1128, 32);
            this.tableDetailsHeader.TabIndex = 0;
            // 
            // lblDetailsTitle
            // 
            this.lblDetailsTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDetailsTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.lblDetailsTitle.Location = new System.Drawing.Point(3, 0);
            this.lblDetailsTitle.Name = "lblDetailsTitle";
            this.lblDetailsTitle.Size = new System.Drawing.Size(874, 32);
            this.lblDetailsTitle.TabIndex = 0;
            this.lblDetailsTitle.Text = "Application Details";
            this.lblDetailsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnSave
            // 
            this.btnSave.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSave.Location = new System.Drawing.Point(883, 2);
            this.btnSave.Margin = new System.Windows.Forms.Padding(3, 2, 4, 2);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(149, 28);
            this.btnSave.TabIndex = 1;
            this.btnSave.Values.Text = "Save Application";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnClear
            // 
            this.btnClear.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnClear.Location = new System.Drawing.Point(1039, 2);
            this.btnClear.Margin = new System.Windows.Forms.Padding(3, 2, 0, 2);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(89, 28);
            this.btnClear.TabIndex = 2;
            this.btnClear.Values.Text = "Clear";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // tableGeneralFields
            // 
            this.tableGeneralFields.ColumnCount = 4;
            this.tableGeneralFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 116F));
            this.tableGeneralFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableGeneralFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 126F));
            this.tableGeneralFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableGeneralFields.Controls.Add(this.lblCustomer, 0, 0);
            this.tableGeneralFields.Controls.Add(this.cmbCustomer, 1, 0);
            this.tableGeneralFields.Controls.Add(this.lblLoanProduct, 2, 0);
            this.tableGeneralFields.Controls.Add(this.cmbLoanProduct, 3, 0);
            this.tableGeneralFields.Controls.Add(this.lblLoanProductTerm, 0, 1);
            this.tableGeneralFields.Controls.Add(this.cmbLoanProductTerm, 1, 1);
            this.tableGeneralFields.Controls.Add(this.lblCoMaker, 2, 1);
            this.tableGeneralFields.Controls.Add(this.cmbCoMaker, 3, 1);
            this.tableGeneralFields.Controls.Add(this.lblRequestedAmount, 0, 2);
            this.tableGeneralFields.Controls.Add(this.txtRequestedAmount, 1, 2);
            this.tableGeneralFields.Controls.Add(this.lblLoanPurpose, 2, 2);
            this.tableGeneralFields.Controls.Add(this.txtLoanPurpose, 3, 2);
            this.tableGeneralFields.Controls.Add(this.lblDesiredReleaseDate, 0, 3);
            this.tableGeneralFields.Controls.Add(this.dtpDesiredReleaseDate, 1, 3);
            this.tableGeneralFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableGeneralFields.Location = new System.Drawing.Point(3, 41);
            this.tableGeneralFields.Name = "tableGeneralFields";
            this.tableGeneralFields.RowCount = 4;
            this.tableGeneralFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tableGeneralFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tableGeneralFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tableGeneralFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tableGeneralFields.Size = new System.Drawing.Size(1128, 146);
            this.tableGeneralFields.TabIndex = 1;
            // 
            // lblCustomer
            // 
            this.lblCustomer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCustomer.Location = new System.Drawing.Point(3, 0);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(110, 38);
            this.lblCustomer.TabIndex = 0;
            this.lblCustomer.Text = "Customer";
            this.lblCustomer.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbCustomer
            // 
            this.cmbCustomer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCustomer.Location = new System.Drawing.Point(119, 5);
            this.cmbCustomer.Margin = new System.Windows.Forms.Padding(3, 5, 9, 5);
            this.cmbCustomer.Name = "cmbCustomer";
            this.cmbCustomer.Size = new System.Drawing.Size(431, 28);
            this.cmbCustomer.TabIndex = 1;
            // 
            // lblLoanProduct
            // 
            this.lblLoanProduct.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLoanProduct.Location = new System.Drawing.Point(562, 0);
            this.lblLoanProduct.Name = "lblLoanProduct";
            this.lblLoanProduct.Size = new System.Drawing.Size(120, 38);
            this.lblLoanProduct.TabIndex = 2;
            this.lblLoanProduct.Text = "Loan product";
            this.lblLoanProduct.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbLoanProduct
            // 
            this.cmbLoanProduct.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbLoanProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLoanProduct.Location = new System.Drawing.Point(688, 5);
            this.cmbLoanProduct.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.cmbLoanProduct.Name = "cmbLoanProduct";
            this.cmbLoanProduct.Size = new System.Drawing.Size(437, 28);
            this.cmbLoanProduct.TabIndex = 3;
            this.cmbLoanProduct.SelectedIndexChanged += new System.EventHandler(this.cmbLoanProduct_SelectedIndexChanged);
            // 
            // lblLoanProductTerm
            // 
            this.lblLoanProductTerm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLoanProductTerm.Location = new System.Drawing.Point(3, 38);
            this.lblLoanProductTerm.Name = "lblLoanProductTerm";
            this.lblLoanProductTerm.Size = new System.Drawing.Size(110, 38);
            this.lblLoanProductTerm.TabIndex = 4;
            this.lblLoanProductTerm.Text = "Loan term";
            this.lblLoanProductTerm.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbLoanProductTerm
            // 
            this.cmbLoanProductTerm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbLoanProductTerm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLoanProductTerm.Location = new System.Drawing.Point(119, 43);
            this.cmbLoanProductTerm.Margin = new System.Windows.Forms.Padding(3, 5, 9, 5);
            this.cmbLoanProductTerm.Name = "cmbLoanProductTerm";
            this.cmbLoanProductTerm.Size = new System.Drawing.Size(431, 28);
            this.cmbLoanProductTerm.TabIndex = 5;
            // 
            // lblCoMaker
            // 
            this.lblCoMaker.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCoMaker.Location = new System.Drawing.Point(562, 38);
            this.lblCoMaker.Name = "lblCoMaker";
            this.lblCoMaker.Size = new System.Drawing.Size(120, 38);
            this.lblCoMaker.TabIndex = 6;
            this.lblCoMaker.Text = "Co-maker (optional)";
            this.lblCoMaker.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbCoMaker
            // 
            this.cmbCoMaker.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbCoMaker.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCoMaker.Location = new System.Drawing.Point(688, 43);
            this.cmbCoMaker.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.cmbCoMaker.Name = "cmbCoMaker";
            this.cmbCoMaker.Size = new System.Drawing.Size(437, 28);
            this.cmbCoMaker.TabIndex = 7;
            // 
            // lblRequestedAmount
            // 
            this.lblRequestedAmount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRequestedAmount.Location = new System.Drawing.Point(3, 76);
            this.lblRequestedAmount.Name = "lblRequestedAmount";
            this.lblRequestedAmount.Size = new System.Drawing.Size(110, 38);
            this.lblRequestedAmount.TabIndex = 8;
            this.lblRequestedAmount.Text = "Requested amount";
            this.lblRequestedAmount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtRequestedAmount
            // 
            this.txtRequestedAmount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtRequestedAmount.Location = new System.Drawing.Point(119, 81);
            this.txtRequestedAmount.Margin = new System.Windows.Forms.Padding(3, 5, 9, 5);
            this.txtRequestedAmount.Name = "txtRequestedAmount";
            this.txtRequestedAmount.Size = new System.Drawing.Size(431, 23);
            this.txtRequestedAmount.TabIndex = 9;
            // 
            // lblLoanPurpose
            // 
            this.lblLoanPurpose.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLoanPurpose.Location = new System.Drawing.Point(562, 76);
            this.lblLoanPurpose.Name = "lblLoanPurpose";
            this.lblLoanPurpose.Size = new System.Drawing.Size(120, 38);
            this.lblLoanPurpose.TabIndex = 10;
            this.lblLoanPurpose.Text = "Loan purpose";
            this.lblLoanPurpose.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtLoanPurpose
            // 
            this.txtLoanPurpose.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLoanPurpose.Location = new System.Drawing.Point(688, 81);
            this.txtLoanPurpose.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.txtLoanPurpose.Name = "txtLoanPurpose";
            this.txtLoanPurpose.Size = new System.Drawing.Size(437, 23);
            this.txtLoanPurpose.TabIndex = 11;
            // 
            // lblDesiredReleaseDate
            // 
            this.lblDesiredReleaseDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDesiredReleaseDate.Location = new System.Drawing.Point(3, 114);
            this.lblDesiredReleaseDate.Name = "lblDesiredReleaseDate";
            this.lblDesiredReleaseDate.Size = new System.Drawing.Size(110, 38);
            this.lblDesiredReleaseDate.TabIndex = 12;
            this.lblDesiredReleaseDate.Text = "Desired release date";
            this.lblDesiredReleaseDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpDesiredReleaseDate
            // 
            this.tableGeneralFields.SetColumnSpan(this.dtpDesiredReleaseDate, 3);
            this.dtpDesiredReleaseDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpDesiredReleaseDate.Location = new System.Drawing.Point(119, 119);
            this.dtpDesiredReleaseDate.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.dtpDesiredReleaseDate.Name = "dtpDesiredReleaseDate";
            this.dtpDesiredReleaseDate.ShowCheckBox = true;
            this.dtpDesiredReleaseDate.Size = new System.Drawing.Size(1006, 28);
            this.dtpDesiredReleaseDate.TabIndex = 13;
            // 
            // lblCollateralSection
            // 
            this.lblCollateralSection.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCollateralSection.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblCollateralSection.Location = new System.Drawing.Point(3, 190);
            this.lblCollateralSection.Name = "lblCollateralSection";
            this.lblCollateralSection.Size = new System.Drawing.Size(1128, 24);
            this.lblCollateralSection.TabIndex = 2;
            this.lblCollateralSection.Text = "Optional Collateral Information";
            this.lblCollateralSection.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tableCollateralFields
            // 
            this.tableCollateralFields.ColumnCount = 3;
            this.tableCollateralFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tableCollateralFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableCollateralFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableCollateralFields.Controls.Add(this.lblCollateralDescription, 0, 0);
            this.tableCollateralFields.Controls.Add(this.txtCollateralDescription, 0, 1);
            this.tableCollateralFields.Controls.Add(this.lblCollateralEstimatedValue, 1, 0);
            this.tableCollateralFields.Controls.Add(this.txtCollateralEstimatedValue, 1, 1);
            this.tableCollateralFields.Controls.Add(this.lblCollateralOwner, 2, 0);
            this.tableCollateralFields.Controls.Add(this.txtCollateralOwner, 2, 1);
            this.tableCollateralFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableCollateralFields.Location = new System.Drawing.Point(3, 217);
            this.tableCollateralFields.Name = "tableCollateralFields";
            this.tableCollateralFields.RowCount = 2;
            this.tableCollateralFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 21F));
            this.tableCollateralFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.tableCollateralFields.Size = new System.Drawing.Size(1128, 52);
            this.tableCollateralFields.TabIndex = 3;
            // 
            // lblCollateralDescription
            // 
            this.lblCollateralDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCollateralDescription.Location = new System.Drawing.Point(3, 0);
            this.lblCollateralDescription.Name = "lblCollateralDescription";
            this.lblCollateralDescription.Size = new System.Drawing.Size(501, 21);
            this.lblCollateralDescription.TabIndex = 0;
            this.lblCollateralDescription.Text = "Collateral description";
            this.lblCollateralDescription.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtCollateralDescription
            // 
            this.txtCollateralDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCollateralDescription.Location = new System.Drawing.Point(3, 24);
            this.txtCollateralDescription.Margin = new System.Windows.Forms.Padding(3, 3, 9, 3);
            this.txtCollateralDescription.Name = "txtCollateralDescription";
            this.txtCollateralDescription.Size = new System.Drawing.Size(495, 23);
            this.txtCollateralDescription.TabIndex = 14;
            // 
            // lblCollateralEstimatedValue
            // 
            this.lblCollateralEstimatedValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCollateralEstimatedValue.Location = new System.Drawing.Point(510, 0);
            this.lblCollateralEstimatedValue.Name = "lblCollateralEstimatedValue";
            this.lblCollateralEstimatedValue.Size = new System.Drawing.Size(276, 21);
            this.lblCollateralEstimatedValue.TabIndex = 1;
            this.lblCollateralEstimatedValue.Text = "Estimated value";
            this.lblCollateralEstimatedValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtCollateralEstimatedValue
            // 
            this.txtCollateralEstimatedValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCollateralEstimatedValue.Location = new System.Drawing.Point(510, 24);
            this.txtCollateralEstimatedValue.Margin = new System.Windows.Forms.Padding(3, 3, 9, 3);
            this.txtCollateralEstimatedValue.Name = "txtCollateralEstimatedValue";
            this.txtCollateralEstimatedValue.Size = new System.Drawing.Size(270, 23);
            this.txtCollateralEstimatedValue.TabIndex = 15;
            // 
            // lblCollateralOwner
            // 
            this.lblCollateralOwner.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCollateralOwner.Location = new System.Drawing.Point(792, 0);
            this.lblCollateralOwner.Name = "lblCollateralOwner";
            this.lblCollateralOwner.Size = new System.Drawing.Size(333, 21);
            this.lblCollateralOwner.TabIndex = 2;
            this.lblCollateralOwner.Text = "Collateral owner";
            this.lblCollateralOwner.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtCollateralOwner
            // 
            this.txtCollateralOwner.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCollateralOwner.Location = new System.Drawing.Point(792, 24);
            this.txtCollateralOwner.Name = "txtCollateralOwner";
            this.txtCollateralOwner.Size = new System.Drawing.Size(333, 23);
            this.txtCollateralOwner.TabIndex = 16;
            // 
            // panelRecords
            // 
            this.panelRecords.Controls.Add(this.tableRecords);
            this.panelRecords.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRecords.Location = new System.Drawing.Point(3, 379);
            this.panelRecords.Name = "panelRecords";
            this.panelRecords.Padding = new System.Windows.Forms.Padding(14, 10, 14, 12);
            this.panelRecords.Size = new System.Drawing.Size(1166, 327);
            this.panelRecords.TabIndex = 2;
            // 
            // tableRecords
            // 
            this.tableRecords.ColumnCount = 1;
            this.tableRecords.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableRecords.Controls.Add(this.lblRecordsTitle, 0, 0);
            this.tableRecords.Controls.Add(this.tableRecordToolbar, 0, 1);
            this.tableRecords.Controls.Add(this.dgvLoanApplications, 0, 2);
            this.tableRecords.Controls.Add(this.tableRecordActions, 0, 3);
            this.tableRecords.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableRecords.Location = new System.Drawing.Point(14, 10);
            this.tableRecords.Name = "tableRecords";
            this.tableRecords.RowCount = 4;
            this.tableRecords.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tableRecords.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tableRecords.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableRecords.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableRecords.Size = new System.Drawing.Size(1138, 305);
            this.tableRecords.TabIndex = 0;
            // 
            // lblRecordsTitle
            // 
            this.lblRecordsTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRecordsTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.lblRecordsTitle.Location = new System.Drawing.Point(3, 0);
            this.lblRecordsTitle.Name = "lblRecordsTitle";
            this.lblRecordsTitle.Size = new System.Drawing.Size(1132, 36);
            this.lblRecordsTitle.TabIndex = 0;
            this.lblRecordsTitle.Text = "Application Records";
            this.lblRecordsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tableRecordToolbar
            // 
            this.tableRecordToolbar.ColumnCount = 6;
            this.tableRecordToolbar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 86F));
            this.tableRecordToolbar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 164F));
            this.tableRecordToolbar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 94F));
            this.tableRecordToolbar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.tableRecordToolbar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableRecordToolbar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 96F));
            this.tableRecordToolbar.Controls.Add(this.lblStatusFilter, 0, 0);
            this.tableRecordToolbar.Controls.Add(this.cmbStatusFilter, 1, 0);
            this.tableRecordToolbar.Controls.Add(this.btnRefresh, 2, 0);
            this.tableRecordToolbar.Controls.Add(this.lblSearch, 3, 0);
            this.tableRecordToolbar.Controls.Add(this.txtSearch, 4, 0);
            this.tableRecordToolbar.Controls.Add(this.btnSearch, 5, 0);
            this.tableRecordToolbar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableRecordToolbar.Location = new System.Drawing.Point(3, 39);
            this.tableRecordToolbar.Name = "tableRecordToolbar";
            this.tableRecordToolbar.RowCount = 1;
            this.tableRecordToolbar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableRecordToolbar.Size = new System.Drawing.Size(1132, 42);
            this.tableRecordToolbar.TabIndex = 1;
            // 
            // lblStatusFilter
            // 
            this.lblStatusFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatusFilter.Location = new System.Drawing.Point(3, 0);
            this.lblStatusFilter.Name = "lblStatusFilter";
            this.lblStatusFilter.Size = new System.Drawing.Size(80, 42);
            this.lblStatusFilter.TabIndex = 0;
            this.lblStatusFilter.Text = "Status";
            this.lblStatusFilter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbStatusFilter
            // 
            this.cmbStatusFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatusFilter.Location = new System.Drawing.Point(89, 6);
            this.cmbStatusFilter.Margin = new System.Windows.Forms.Padding(3, 6, 7, 6);
            this.cmbStatusFilter.Name = "cmbStatusFilter";
            this.cmbStatusFilter.Size = new System.Drawing.Size(154, 30);
            this.cmbStatusFilter.TabIndex = 1;
            this.cmbStatusFilter.SelectedIndexChanged += new System.EventHandler(this.cmbStatusFilter_SelectedIndexChanged);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnRefresh.Location = new System.Drawing.Point(253, 4);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(3, 4, 5, 4);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(86, 34);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Values.Text = "Refresh";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // lblSearch
            // 
            this.lblSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSearch.Location = new System.Drawing.Point(347, 0);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(56, 42);
            this.lblSearch.TabIndex = 3;
            this.lblSearch.Text = "Search";
            this.lblSearch.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtSearch
            // 
            this.txtSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSearch.Location = new System.Drawing.Point(409, 6);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(3, 6, 7, 6);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(620, 23);
            this.txtSearch.TabIndex = 4;
            // 
            // btnSearch
            // 
            this.btnSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSearch.Location = new System.Drawing.Point(1039, 4);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(3, 4, 0, 4);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(93, 34);
            this.btnSearch.TabIndex = 5;
            this.btnSearch.Values.Text = "Search";
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // dgvLoanApplications
            // 
            this.dgvLoanApplications.AllowUserToAddRows = false;
            this.dgvLoanApplications.AllowUserToDeleteRows = false;
            this.dgvLoanApplications.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.dgvLoanApplications.ColumnHeadersHeight = 34;
            this.dgvLoanApplications.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvLoanApplications.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLoanApplications.Location = new System.Drawing.Point(3, 87);
            this.dgvLoanApplications.MultiSelect = false;
            this.dgvLoanApplications.Name = "dgvLoanApplications";
            this.dgvLoanApplications.ReadOnly = true;
            this.dgvLoanApplications.RowHeadersVisible = false;
            this.dgvLoanApplications.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLoanApplications.Size = new System.Drawing.Size(1132, 165);
            this.dgvLoanApplications.TabIndex = 2;
            this.dgvLoanApplications.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLoanApplications_CellClick);
            this.dgvLoanApplications.SelectionChanged += new System.EventHandler(this.dgvLoanApplications_SelectionChanged);
            // 
            // tableRecordActions
            // 
            this.tableRecordActions.ColumnCount = 4;
            this.tableRecordActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableRecordActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 112F));
            this.tableRecordActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 158F));
            this.tableRecordActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tableRecordActions.Controls.Add(this.lblSelectedStatus, 0, 0);
            this.tableRecordActions.Controls.Add(this.btnUpdate, 1, 0);
            this.tableRecordActions.Controls.Add(this.btnEvaluateApplication, 2, 0);
            this.tableRecordActions.Controls.Add(this.btnCreateLoan, 3, 0);
            this.tableRecordActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableRecordActions.Location = new System.Drawing.Point(3, 258);
            this.tableRecordActions.Name = "tableRecordActions";
            this.tableRecordActions.RowCount = 1;
            this.tableRecordActions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableRecordActions.Size = new System.Drawing.Size(1132, 44);
            this.tableRecordActions.TabIndex = 3;
            // 
            // lblSelectedStatus
            // 
            this.lblSelectedStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSelectedStatus.Location = new System.Drawing.Point(3, 0);
            this.lblSelectedStatus.Name = "lblSelectedStatus";
            this.lblSelectedStatus.Size = new System.Drawing.Size(706, 44);
            this.lblSelectedStatus.TabIndex = 0;
            this.lblSelectedStatus.Text = "Select an application to see its status and available actions.";
            this.lblSelectedStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnUpdate
            // 
            this.btnUpdate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnUpdate.Location = new System.Drawing.Point(715, 6);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(3, 6, 6, 6);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(103, 32);
            this.btnUpdate.TabIndex = 1;
            this.btnUpdate.Values.Text = "Update";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnEvaluateApplication
            // 
            this.btnEvaluateApplication.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnEvaluateApplication.Enabled = false;
            this.btnEvaluateApplication.Location = new System.Drawing.Point(827, 6);
            this.btnEvaluateApplication.Margin = new System.Windows.Forms.Padding(3, 6, 6, 6);
            this.btnEvaluateApplication.Name = "btnEvaluateApplication";
            this.btnEvaluateApplication.Size = new System.Drawing.Size(149, 32);
            this.btnEvaluateApplication.TabIndex = 2;
            this.btnEvaluateApplication.Values.Text = "Evaluate Application";
            this.btnEvaluateApplication.Click += new System.EventHandler(this.btnEvaluateApplication_Click);
            // 
            // btnCreateLoan
            // 
            this.btnCreateLoan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCreateLoan.Enabled = false;
            this.btnCreateLoan.Location = new System.Drawing.Point(985, 6);
            this.btnCreateLoan.Margin = new System.Windows.Forms.Padding(3, 6, 0, 6);
            this.btnCreateLoan.Name = "btnCreateLoan";
            this.btnCreateLoan.Size = new System.Drawing.Size(147, 32);
            this.btnCreateLoan.TabIndex = 3;
            this.btnCreateLoan.Values.Text = "Create Loan";
            this.btnCreateLoan.Click += new System.EventHandler(this.btnCreateLoan_Click);
            // 
            // LoanApplicationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1220, 749);
            this.Controls.Add(this.panelBackground);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(980, 700);
            this.Name = "LoanApplicationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Loan Application Management";
            this.Load += new System.EventHandler(this.LoanApplicationForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.panelBackground)).EndInit();
            this.panelBackground.ResumeLayout(false);
            this.tableMain.ResumeLayout(false);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelDetailsViewport.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelApplicationDetails)).EndInit();
            this.panelApplicationDetails.ResumeLayout(false);
            this.tableApplicationDetails.ResumeLayout(false);
            this.tableDetailsHeader.ResumeLayout(false);
            this.tableGeneralFields.ResumeLayout(false);
            this.tableGeneralFields.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbCustomer)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbLoanProduct)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbLoanProductTerm)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbCoMaker)).EndInit();
            this.tableCollateralFields.ResumeLayout(false);
            this.tableCollateralFields.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelRecords)).EndInit();
            this.panelRecords.ResumeLayout(false);
            this.tableRecords.ResumeLayout(false);
            this.tableRecordToolbar.ResumeLayout(false);
            this.tableRecordToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbStatusFilter)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoanApplications)).EndInit();
            this.tableRecordActions.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Krypton.Toolkit.KryptonPanel panelBackground;
        private Krypton.Toolkit.KryptonPanel panelApplicationDetails;
        private Krypton.Toolkit.KryptonPanel panelRecords;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Panel panelDetailsViewport;
        private System.Windows.Forms.TableLayoutPanel tableMain;
        private System.Windows.Forms.TableLayoutPanel tableApplicationDetails;
        private System.Windows.Forms.TableLayoutPanel tableDetailsHeader;
        private System.Windows.Forms.TableLayoutPanel tableGeneralFields;
        private System.Windows.Forms.TableLayoutPanel tableCollateralFields;
        private System.Windows.Forms.TableLayoutPanel tableRecords;
        private System.Windows.Forms.TableLayoutPanel tableRecordToolbar;
        private System.Windows.Forms.TableLayoutPanel tableRecordActions;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblDetailsTitle;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.Label lblCoMaker;
        private System.Windows.Forms.Label lblLoanProduct;
        private System.Windows.Forms.Label lblLoanProductTerm;
        private System.Windows.Forms.Label lblRequestedAmount;
        private System.Windows.Forms.Label lblLoanPurpose;
        private System.Windows.Forms.Label lblDesiredReleaseDate;
        private System.Windows.Forms.Label lblCollateralSection;
        private System.Windows.Forms.Label lblCollateralDescription;
        private System.Windows.Forms.Label lblCollateralEstimatedValue;
        private System.Windows.Forms.Label lblCollateralOwner;
        private System.Windows.Forms.Label lblRecordsTitle;
        private System.Windows.Forms.Label lblStatusFilter;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.Label lblSelectedStatus;
        private Krypton.Toolkit.KryptonComboBox cmbCustomer;
        private Krypton.Toolkit.KryptonComboBox cmbCoMaker;
        private Krypton.Toolkit.KryptonComboBox cmbLoanProduct;
        private Krypton.Toolkit.KryptonComboBox cmbLoanProductTerm;
        private Krypton.Toolkit.KryptonComboBox cmbStatusFilter;
        private Krypton.Toolkit.KryptonTextBox txtRequestedAmount;
        private Krypton.Toolkit.KryptonTextBox txtLoanPurpose;
        private Krypton.Toolkit.KryptonTextBox txtCollateralDescription;
        private Krypton.Toolkit.KryptonTextBox txtCollateralEstimatedValue;
        private Krypton.Toolkit.KryptonTextBox txtCollateralOwner;
        private Krypton.Toolkit.KryptonTextBox txtSearch;
        private Krypton.Toolkit.KryptonDateTimePicker dtpDesiredReleaseDate;
        private Krypton.Toolkit.KryptonButton btnSave;
        private Krypton.Toolkit.KryptonButton btnUpdate;
        private Krypton.Toolkit.KryptonButton btnClear;
        private Krypton.Toolkit.KryptonButton btnRefresh;
        private Krypton.Toolkit.KryptonButton btnSearch;
        private Krypton.Toolkit.KryptonButton btnEvaluateApplication;
        private Krypton.Toolkit.KryptonButton btnCreateLoan;
        private System.Windows.Forms.DataGridView dgvLoanApplications;
    }
}

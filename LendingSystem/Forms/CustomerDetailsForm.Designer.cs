namespace LendingSystem.Forms
{
    partial class CustomerDetailsForm
    {
        private System.ComponentModel.IContainer components = null;
        private Krypton.Toolkit.KryptonPanel panelBackground;
        private Krypton.Toolkit.KryptonPanel panelCard;
        private System.Windows.Forms.TableLayoutPanel tableCenter;
        private System.Windows.Forms.TableLayoutPanel tableCard;
        private System.Windows.Forms.TableLayoutPanel tableLeftFields;
        private System.Windows.Forms.TableLayoutPanel tableRightFields;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.Label lblIdentificationType;
        private System.Windows.Forms.Label lblEmployerName;
        private System.Windows.Forms.Label lblMonthlyIncome;
        private System.Windows.Forms.Label lblContactNumber;
        private System.Windows.Forms.Label lblIdentificationNumber;
        private System.Windows.Forms.Label lblOccupation;
        private System.Windows.Forms.Label lblEmploymentStatus;
        private System.Windows.Forms.Label lblEmploymentStartDate;
        private System.Windows.Forms.Label lblCustomerClassification;
        private Krypton.Toolkit.KryptonTextBox txtFullName;
        private Krypton.Toolkit.KryptonTextBox txtAddress;
        private Krypton.Toolkit.KryptonTextBox txtIdentificationType;
        private Krypton.Toolkit.KryptonTextBox txtEmployerName;
        private Krypton.Toolkit.KryptonTextBox txtMonthlyIncome;
        private Krypton.Toolkit.KryptonTextBox txtContactNumber;
        private Krypton.Toolkit.KryptonTextBox txtIdentificationNumber;
        private Krypton.Toolkit.KryptonTextBox txtOccupation;
        private Krypton.Toolkit.KryptonComboBox cmbEmploymentStatus;
        private Krypton.Toolkit.KryptonComboBox cmbCustomerClassification;
        private Krypton.Toolkit.KryptonDateTimePicker dtpEmploymentStartDate;
        private Krypton.Toolkit.KryptonButton btnSave;
        private Krypton.Toolkit.KryptonButton btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelBackground = new Krypton.Toolkit.KryptonPanel();
            this.tableCenter = new System.Windows.Forms.TableLayoutPanel();
            this.panelCard = new Krypton.Toolkit.KryptonPanel();
            this.tableCard = new System.Windows.Forms.TableLayoutPanel();
            this.lblBrand = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.tableLeftFields = new System.Windows.Forms.TableLayoutPanel();
            this.lblFullName = new System.Windows.Forms.Label();
            this.txtFullName = new Krypton.Toolkit.KryptonTextBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtAddress = new Krypton.Toolkit.KryptonTextBox();
            this.lblIdentificationType = new System.Windows.Forms.Label();
            this.txtIdentificationType = new Krypton.Toolkit.KryptonTextBox();
            this.lblEmployerName = new System.Windows.Forms.Label();
            this.txtEmployerName = new Krypton.Toolkit.KryptonTextBox();
            this.lblMonthlyIncome = new System.Windows.Forms.Label();
            this.txtMonthlyIncome = new Krypton.Toolkit.KryptonTextBox();
            this.tableRightFields = new System.Windows.Forms.TableLayoutPanel();
            this.lblContactNumber = new System.Windows.Forms.Label();
            this.txtContactNumber = new Krypton.Toolkit.KryptonTextBox();
            this.lblIdentificationNumber = new System.Windows.Forms.Label();
            this.txtIdentificationNumber = new Krypton.Toolkit.KryptonTextBox();
            this.lblOccupation = new System.Windows.Forms.Label();
            this.txtOccupation = new Krypton.Toolkit.KryptonTextBox();
            this.lblEmploymentStatus = new System.Windows.Forms.Label();
            this.cmbEmploymentStatus = new Krypton.Toolkit.KryptonComboBox();
            this.lblEmploymentStartDate = new System.Windows.Forms.Label();
            this.dtpEmploymentStartDate = new Krypton.Toolkit.KryptonDateTimePicker();
            this.lblCustomerClassification = new System.Windows.Forms.Label();
            this.cmbCustomerClassification = new Krypton.Toolkit.KryptonComboBox();
            this.btnSave = new Krypton.Toolkit.KryptonButton();
            this.btnCancel = new Krypton.Toolkit.KryptonButton();
            ((System.ComponentModel.ISupportInitialize)(this.panelBackground)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbEmploymentStatus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbCustomerClassification)).BeginInit();
            this.panelBackground.SuspendLayout();
            this.tableCenter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelCard)).BeginInit();
            this.panelCard.SuspendLayout();
            this.tableCard.SuspendLayout();
            this.tableLeftFields.SuspendLayout();
            this.tableRightFields.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelBackground
            // 
            this.panelBackground.Controls.Add(this.tableCenter);
            this.panelBackground.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBackground.Location = new System.Drawing.Point(0, 0);
            this.panelBackground.Name = "panelBackground";
            this.panelBackground.Size = new System.Drawing.Size(823, 659);
            this.panelBackground.StateCommon.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.panelBackground.StateCommon.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.panelBackground.TabIndex = 0;
            // 
            // tableCenter
            // 
            this.tableCenter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.tableCenter.ColumnCount = 3;
            this.tableCenter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableCenter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 686F));
            this.tableCenter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableCenter.Controls.Add(this.panelCard, 1, 1);
            this.tableCenter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableCenter.Location = new System.Drawing.Point(0, 0);
            this.tableCenter.Name = "tableCenter";
            this.tableCenter.RowCount = 3;
            this.tableCenter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableCenter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 563F));
            this.tableCenter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableCenter.Size = new System.Drawing.Size(823, 659);
            this.tableCenter.TabIndex = 0;
            // 
            // panelCard
            // 
            this.panelCard.Controls.Add(this.tableCard);
            this.panelCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCard.Location = new System.Drawing.Point(71, 51);
            this.panelCard.Name = "panelCard";
            this.panelCard.Padding = new System.Windows.Forms.Padding(29, 23, 29, 23);
            this.panelCard.Size = new System.Drawing.Size(680, 557);
            this.panelCard.StateCommon.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.panelCard.StateCommon.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.panelCard.TabIndex = 0;
            // 
            // tableCard
            // 
            this.tableCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.tableCard.ColumnCount = 2;
            this.tableCard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableCard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableCard.Controls.Add(this.lblBrand, 0, 0);
            this.tableCard.Controls.Add(this.lblTitle, 0, 1);
            this.tableCard.Controls.Add(this.lblSubtitle, 0, 2);
            this.tableCard.Controls.Add(this.tableLeftFields, 0, 3);
            this.tableCard.Controls.Add(this.tableRightFields, 1, 3);
            this.tableCard.Controls.Add(this.btnSave, 0, 4);
            this.tableCard.Controls.Add(this.btnCancel, 1, 4);
            this.tableCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableCard.Location = new System.Drawing.Point(29, 23);
            this.tableCard.Name = "tableCard";
            this.tableCard.RowCount = 5;
            this.tableCard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableCard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tableCard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tableCard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableCard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableCard.Size = new System.Drawing.Size(622, 511);
            this.tableCard.TabIndex = 0;
            // 
            // lblBrand
            // 
            this.lblBrand.BackColor = System.Drawing.Color.Transparent;
            this.tableCard.SetColumnSpan(this.lblBrand, 2);
            this.lblBrand.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(165)))), ((int)(((byte)(250)))));
            this.lblBrand.Location = new System.Drawing.Point(3, 0);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(616, 28);
            this.lblBrand.TabIndex = 0;
            this.lblBrand.Text = "LS  |  LENDING SYSTEM";
            this.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.tableCard.SetColumnSpan(this.lblTitle, 2);
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 19F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(3, 28);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(616, 36);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Customer Details";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.tableCard.SetColumnSpan(this.lblSubtitle, 2);
            this.lblSubtitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblSubtitle.Location = new System.Drawing.Point(3, 64);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(616, 26);
            this.lblSubtitle.TabIndex = 2;
            this.lblSubtitle.Text = "Enter the customer\'s contact, identification, employment, and classification information.";
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tableLeftFields
            // 
            this.tableLeftFields.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.tableLeftFields.ColumnCount = 1;
            this.tableLeftFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLeftFields.Controls.Add(this.lblFullName, 0, 0);
            this.tableLeftFields.Controls.Add(this.txtFullName, 0, 1);
            this.tableLeftFields.Controls.Add(this.lblAddress, 0, 2);
            this.tableLeftFields.Controls.Add(this.txtAddress, 0, 3);
            this.tableLeftFields.Controls.Add(this.lblIdentificationType, 0, 4);
            this.tableLeftFields.Controls.Add(this.txtIdentificationType, 0, 5);
            this.tableLeftFields.Controls.Add(this.lblEmployerName, 0, 6);
            this.tableLeftFields.Controls.Add(this.txtEmployerName, 0, 7);
            this.tableLeftFields.Controls.Add(this.lblMonthlyIncome, 0, 8);
            this.tableLeftFields.Controls.Add(this.txtMonthlyIncome, 0, 9);
            this.tableLeftFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLeftFields.Location = new System.Drawing.Point(3, 93);
            this.tableLeftFields.Name = "tableLeftFields";
            this.tableLeftFields.RowCount = 10;
            this.tableLeftFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLeftFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tableLeftFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLeftFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.tableLeftFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLeftFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tableLeftFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLeftFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tableLeftFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLeftFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tableLeftFields.Size = new System.Drawing.Size(305, 365);
            this.tableLeftFields.TabIndex = 3;
            // 
            // lblFullName
            // 
            this.lblFullName.BackColor = System.Drawing.Color.Transparent;
            this.lblFullName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFullName.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblFullName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.lblFullName.Location = new System.Drawing.Point(3, 0);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(299, 20);
            this.lblFullName.TabIndex = 0;
            this.lblFullName.Text = "Full Name";
            // 
            // txtFullName
            // 
            this.txtFullName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtFullName.Location = new System.Drawing.Point(0, 21);
            this.txtFullName.Margin = new System.Windows.Forms.Padding(0, 1, 0, 6);
            this.txtFullName.MaxLength = 150;
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(305, 27);
            this.txtFullName.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtFullName.StateCommon.Border.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.txtFullName.StateCommon.Border.Rounding = 5F;
            this.txtFullName.StateCommon.Content.Color1 = System.Drawing.Color.White;
            this.txtFullName.TabIndex = 1;
            // 
            // lblAddress
            // 
            this.lblAddress.BackColor = System.Drawing.Color.Transparent;
            this.lblAddress.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAddress.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.lblAddress.Location = new System.Drawing.Point(3, 55);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(299, 20);
            this.lblAddress.TabIndex = 2;
            this.lblAddress.Text = "Address";
            // 
            // txtAddress
            // 
            this.txtAddress.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtAddress.Location = new System.Drawing.Point(0, 76);
            this.txtAddress.Margin = new System.Windows.Forms.Padding(0, 1, 0, 6);
            this.txtAddress.MaxLength = 150;
            this.txtAddress.Multiline = true;
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(305, 51);
            this.txtAddress.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtAddress.StateCommon.Border.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.txtAddress.StateCommon.Border.Rounding = 5F;
            this.txtAddress.StateCommon.Content.Color1 = System.Drawing.Color.White;
            this.txtAddress.TabIndex = 3;
            // 
            // lblIdentificationType
            // 
            this.lblIdentificationType.BackColor = System.Drawing.Color.Transparent;
            this.lblIdentificationType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblIdentificationType.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblIdentificationType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.lblIdentificationType.Location = new System.Drawing.Point(3, 133);
            this.lblIdentificationType.Name = "lblIdentificationType";
            this.lblIdentificationType.Size = new System.Drawing.Size(299, 20);
            this.lblIdentificationType.TabIndex = 4;
            this.lblIdentificationType.Text = "Identification Type";
            // 
            // txtIdentificationType
            // 
            this.txtIdentificationType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtIdentificationType.Location = new System.Drawing.Point(0, 154);
            this.txtIdentificationType.Margin = new System.Windows.Forms.Padding(0, 1, 0, 6);
            this.txtIdentificationType.MaxLength = 50;
            this.txtIdentificationType.Name = "txtIdentificationType";
            this.txtIdentificationType.Size = new System.Drawing.Size(305, 27);
            this.txtIdentificationType.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtIdentificationType.StateCommon.Border.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.txtIdentificationType.StateCommon.Border.Rounding = 5F;
            this.txtIdentificationType.StateCommon.Content.Color1 = System.Drawing.Color.White;
            this.txtIdentificationType.TabIndex = 5;
            // 
            // lblEmployerName
            // 
            this.lblEmployerName.BackColor = System.Drawing.Color.Transparent;
            this.lblEmployerName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEmployerName.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblEmployerName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.lblEmployerName.Location = new System.Drawing.Point(3, 188);
            this.lblEmployerName.Name = "lblEmployerName";
            this.lblEmployerName.Size = new System.Drawing.Size(299, 20);
            this.lblEmployerName.TabIndex = 6;
            this.lblEmployerName.Text = "Employer Name";
            // 
            // txtEmployerName
            // 
            this.txtEmployerName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtEmployerName.Location = new System.Drawing.Point(0, 209);
            this.txtEmployerName.Margin = new System.Windows.Forms.Padding(0, 1, 0, 6);
            this.txtEmployerName.MaxLength = 150;
            this.txtEmployerName.Name = "txtEmployerName";
            this.txtEmployerName.Size = new System.Drawing.Size(305, 27);
            this.txtEmployerName.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtEmployerName.StateCommon.Border.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.txtEmployerName.StateCommon.Border.Rounding = 5F;
            this.txtEmployerName.StateCommon.Content.Color1 = System.Drawing.Color.White;
            this.txtEmployerName.TabIndex = 7;
            // 
            // lblMonthlyIncome
            // 
            this.lblMonthlyIncome.BackColor = System.Drawing.Color.Transparent;
            this.lblMonthlyIncome.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMonthlyIncome.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblMonthlyIncome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.lblMonthlyIncome.Location = new System.Drawing.Point(3, 243);
            this.lblMonthlyIncome.Name = "lblMonthlyIncome";
            this.lblMonthlyIncome.Size = new System.Drawing.Size(299, 20);
            this.lblMonthlyIncome.TabIndex = 8;
            this.lblMonthlyIncome.Text = "Monthly Income";
            // 
            // txtMonthlyIncome
            // 
            this.txtMonthlyIncome.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMonthlyIncome.Location = new System.Drawing.Point(0, 264);
            this.txtMonthlyIncome.Margin = new System.Windows.Forms.Padding(0, 1, 0, 6);
            this.txtMonthlyIncome.MaxLength = 32;
            this.txtMonthlyIncome.Name = "txtMonthlyIncome";
            this.txtMonthlyIncome.Size = new System.Drawing.Size(305, 27);
            this.txtMonthlyIncome.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtMonthlyIncome.StateCommon.Border.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.txtMonthlyIncome.StateCommon.Border.Rounding = 5F;
            this.txtMonthlyIncome.StateCommon.Content.Color1 = System.Drawing.Color.White;
            this.txtMonthlyIncome.TabIndex = 9;
            // 
            // tableRightFields
            // 
            this.tableRightFields.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.tableRightFields.ColumnCount = 1;
            this.tableRightFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableRightFields.Controls.Add(this.lblContactNumber, 0, 0);
            this.tableRightFields.Controls.Add(this.txtContactNumber, 0, 1);
            this.tableRightFields.Controls.Add(this.lblIdentificationNumber, 0, 2);
            this.tableRightFields.Controls.Add(this.txtIdentificationNumber, 0, 3);
            this.tableRightFields.Controls.Add(this.lblOccupation, 0, 4);
            this.tableRightFields.Controls.Add(this.txtOccupation, 0, 5);
            this.tableRightFields.Controls.Add(this.lblEmploymentStatus, 0, 6);
            this.tableRightFields.Controls.Add(this.cmbEmploymentStatus, 0, 7);
            this.tableRightFields.Controls.Add(this.lblEmploymentStartDate, 0, 8);
            this.tableRightFields.Controls.Add(this.dtpEmploymentStartDate, 0, 9);
            this.tableRightFields.Controls.Add(this.lblCustomerClassification, 0, 10);
            this.tableRightFields.Controls.Add(this.cmbCustomerClassification, 0, 11);
            this.tableRightFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableRightFields.Location = new System.Drawing.Point(314, 93);
            this.tableRightFields.Name = "tableRightFields";
            this.tableRightFields.RowCount = 12;
            this.tableRightFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableRightFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tableRightFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableRightFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tableRightFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableRightFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tableRightFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableRightFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tableRightFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableRightFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tableRightFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableRightFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tableRightFields.Size = new System.Drawing.Size(305, 365);
            this.tableRightFields.TabIndex = 4;
            // 
            // lblContactNumber
            // 
            this.lblContactNumber.BackColor = System.Drawing.Color.Transparent;
            this.lblContactNumber.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblContactNumber.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblContactNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.lblContactNumber.Location = new System.Drawing.Point(3, 0);
            this.lblContactNumber.Name = "lblContactNumber";
            this.lblContactNumber.Size = new System.Drawing.Size(299, 20);
            this.lblContactNumber.TabIndex = 0;
            this.lblContactNumber.Text = "Contact Number";
            // 
            // txtContactNumber
            // 
            this.txtContactNumber.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtContactNumber.Location = new System.Drawing.Point(0, 21);
            this.txtContactNumber.Margin = new System.Windows.Forms.Padding(0, 1, 0, 6);
            this.txtContactNumber.MaxLength = 20;
            this.txtContactNumber.Name = "txtContactNumber";
            this.txtContactNumber.Size = new System.Drawing.Size(305, 27);
            this.txtContactNumber.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtContactNumber.StateCommon.Border.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.txtContactNumber.StateCommon.Border.Rounding = 5F;
            this.txtContactNumber.StateCommon.Content.Color1 = System.Drawing.Color.White;
            this.txtContactNumber.TabIndex = 1;
            // 
            // lblIdentificationNumber
            // 
            this.lblIdentificationNumber.BackColor = System.Drawing.Color.Transparent;
            this.lblIdentificationNumber.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblIdentificationNumber.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblIdentificationNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.lblIdentificationNumber.Location = new System.Drawing.Point(3, 55);
            this.lblIdentificationNumber.Name = "lblIdentificationNumber";
            this.lblIdentificationNumber.Size = new System.Drawing.Size(299, 20);
            this.lblIdentificationNumber.TabIndex = 2;
            this.lblIdentificationNumber.Text = "Identification Number";
            // 
            // txtIdentificationNumber
            // 
            this.txtIdentificationNumber.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtIdentificationNumber.Location = new System.Drawing.Point(0, 76);
            this.txtIdentificationNumber.Margin = new System.Windows.Forms.Padding(0, 1, 0, 6);
            this.txtIdentificationNumber.MaxLength = 100;
            this.txtIdentificationNumber.Name = "txtIdentificationNumber";
            this.txtIdentificationNumber.Size = new System.Drawing.Size(305, 27);
            this.txtIdentificationNumber.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtIdentificationNumber.StateCommon.Border.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.txtIdentificationNumber.StateCommon.Border.Rounding = 5F;
            this.txtIdentificationNumber.StateCommon.Content.Color1 = System.Drawing.Color.White;
            this.txtIdentificationNumber.TabIndex = 3;
            // 
            // lblOccupation
            // 
            this.lblOccupation.BackColor = System.Drawing.Color.Transparent;
            this.lblOccupation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblOccupation.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblOccupation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.lblOccupation.Location = new System.Drawing.Point(3, 110);
            this.lblOccupation.Name = "lblOccupation";
            this.lblOccupation.Size = new System.Drawing.Size(299, 20);
            this.lblOccupation.TabIndex = 4;
            this.lblOccupation.Text = "Occupation";
            // 
            // txtOccupation
            // 
            this.txtOccupation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtOccupation.Location = new System.Drawing.Point(0, 131);
            this.txtOccupation.Margin = new System.Windows.Forms.Padding(0, 1, 0, 6);
            this.txtOccupation.MaxLength = 100;
            this.txtOccupation.Name = "txtOccupation";
            this.txtOccupation.Size = new System.Drawing.Size(305, 27);
            this.txtOccupation.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtOccupation.StateCommon.Border.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.txtOccupation.StateCommon.Border.Rounding = 5F;
            this.txtOccupation.StateCommon.Content.Color1 = System.Drawing.Color.White;
            this.txtOccupation.TabIndex = 5;
            // 
            // lblEmploymentStatus
            // 
            this.lblEmploymentStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblEmploymentStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEmploymentStatus.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblEmploymentStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.lblEmploymentStatus.Location = new System.Drawing.Point(3, 165);
            this.lblEmploymentStatus.Name = "lblEmploymentStatus";
            this.lblEmploymentStatus.Size = new System.Drawing.Size(299, 20);
            this.lblEmploymentStatus.TabIndex = 6;
            this.lblEmploymentStatus.Text = "Employment Status";
            // 
            // cmbEmploymentStatus
            // 
            this.cmbEmploymentStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbEmploymentStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEmploymentStatus.Location = new System.Drawing.Point(3, 188);
            this.cmbEmploymentStatus.Name = "cmbEmploymentStatus";
            this.cmbEmploymentStatus.Size = new System.Drawing.Size(299, 21);
            this.cmbEmploymentStatus.TabIndex = 7;
            // 
            // lblEmploymentStartDate
            // 
            this.lblEmploymentStartDate.BackColor = System.Drawing.Color.Transparent;
            this.lblEmploymentStartDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEmploymentStartDate.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblEmploymentStartDate.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.lblEmploymentStartDate.Name = "lblEmploymentStartDate";
            this.lblEmploymentStartDate.TabIndex = 8;
            this.lblEmploymentStartDate.Text = "Employment Start Date (optional)";
            // 
            // dtpEmploymentStartDate
            // 
            this.dtpEmploymentStartDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpEmploymentStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpEmploymentStartDate.CustomFormat = "yyyy-MM-dd";
            this.dtpEmploymentStartDate.ShowCheckBox = true;
            this.dtpEmploymentStartDate.Margin = new System.Windows.Forms.Padding(0, 1, 0, 6);
            this.dtpEmploymentStartDate.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(15, 23, 42);
            this.dtpEmploymentStartDate.StateCommon.Border.Color1 = System.Drawing.Color.FromArgb(71, 85, 105);
            this.dtpEmploymentStartDate.StateCommon.Border.Rounding = 5F;
            this.dtpEmploymentStartDate.StateCommon.Content.Color1 = System.Drawing.Color.White;
            this.dtpEmploymentStartDate.Name = "dtpEmploymentStartDate";
            this.dtpEmploymentStartDate.TabIndex = 9;
            // 
            // lblCustomerClassification
            // 
            this.lblCustomerClassification.BackColor = System.Drawing.Color.Transparent;
            this.lblCustomerClassification.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCustomerClassification.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblCustomerClassification.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.lblCustomerClassification.Name = "lblCustomerClassification";
            this.lblCustomerClassification.TabIndex = 10;
            this.lblCustomerClassification.Text = "Customer Classification";
            // 
            // cmbCustomerClassification
            // 
            this.cmbCustomerClassification.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbCustomerClassification.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCustomerClassification.Name = "cmbCustomerClassification";
            this.cmbCustomerClassification.TabIndex = 11;
            // 
            // btnSave
            // 
            this.btnSave.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSave.Location = new System.Drawing.Point(0, 471);
            this.btnSave.Margin = new System.Windows.Forms.Padding(0, 10, 7, 0);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(304, 40);
            this.btnSave.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnSave.StateCommon.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnSave.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnSave.StateCommon.Border.Rounding = 7F;
            this.btnSave.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnSave.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnSave.StateNormal.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnSave.StateNormal.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnSave.StateNormal.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnSave.StateNormal.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnSave.StateTracking.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.btnSave.StateTracking.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.btnSave.StateTracking.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnSave.TabIndex = 5;
            this.btnSave.Values.Text = "Save Customer";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCancel.Location = new System.Drawing.Point(318, 471);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(7, 10, 0, 0);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(304, 40);
            this.btnCancel.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnCancel.StateCommon.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnCancel.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnCancel.StateCommon.Border.Rounding = 7F;
            this.btnCancel.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnCancel.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnCancel.StateNormal.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnCancel.StateNormal.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnCancel.StateNormal.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnCancel.StateNormal.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnCancel.TabIndex = 6;
            this.btnCancel.Values.Text = "Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // CustomerDetailsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.AcceptButton = this.btnSave;
            this.CancelButton = this.btnCancel;
            this.Controls.Add(this.panelBackground);
            this.ClientSize = new System.Drawing.Size(823, 659);
            this.MinimumSize = new System.Drawing.Size(705, 612);
            this.Name = "CustomerDetailsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Customer Details";
            ((System.ComponentModel.ISupportInitialize)(this.cmbEmploymentStatus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbCustomerClassification)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelBackground)).EndInit();
            this.panelBackground.ResumeLayout(false);
            this.tableCenter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelCard)).EndInit();
            this.panelCard.ResumeLayout(false);
            this.tableCard.ResumeLayout(false);
            this.tableLeftFields.ResumeLayout(false);
            this.tableLeftFields.PerformLayout();
            this.tableRightFields.ResumeLayout(false);
            this.tableRightFields.PerformLayout();
            this.ResumeLayout(false);

        }

    }
}

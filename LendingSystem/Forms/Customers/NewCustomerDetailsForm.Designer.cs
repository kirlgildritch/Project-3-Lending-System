using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;
using LendingSystem.Controls;

namespace LendingSystem.Forms.Customers
{
    partial class NewCustomerDetailsForm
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
            this.panelBackground = new Krypton.Toolkit.KryptonPanel();
            this.tableMain = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.panelContent = new Krypton.Toolkit.KryptonPanel();
            this.tableSections = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.tableHeader = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.lblTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblDescription = new Krypton.Toolkit.KryptonLabel();
            this.btnBack = new Krypton.Toolkit.KryptonButton();
            this.tablePersonal = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.lblPersonalInformation = new Krypton.Toolkit.KryptonLabel();
            this.lblFirstName = new Krypton.Toolkit.KryptonLabel();
            this.lblMiddleName = new Krypton.Toolkit.KryptonLabel();
            this.lblLastName = new Krypton.Toolkit.KryptonLabel();
            this.lblContactNumber = new Krypton.Toolkit.KryptonLabel();
            this.txtFirstName = new LendingSystem.Controls.AppTextBox();
            this.txtMiddleName = new LendingSystem.Controls.AppTextBox();
            this.txtLastName = new LendingSystem.Controls.AppTextBox();
            this.txtContactNumber = new LendingSystem.Controls.AppTextBox();
            this.lblIdentificationType = new Krypton.Toolkit.KryptonLabel();
            this.lblIdentificationNumber = new Krypton.Toolkit.KryptonLabel();
            this.cmbIdentificationType = new LendingSystem.Controls.AppComboBox();
            this.txtIdentificationNumber = new LendingSystem.Controls.AppTextBox();
            this.lblOtherIdentificationType = new Krypton.Toolkit.KryptonLabel();
            this.txtOtherIdentificationType = new LendingSystem.Controls.AppTextBox();
            this.lblAddress = new Krypton.Toolkit.KryptonLabel();
            this.lblCustomerClassification = new Krypton.Toolkit.KryptonLabel();
            this.txtAddress = new LendingSystem.Controls.AppTextBox();
            this.cmbCustomerClassification = new LendingSystem.Controls.AppComboBox();
            this.tableEmployment = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.lblEmploymentInformation = new Krypton.Toolkit.KryptonLabel();
            this.lblEmploymentStatus = new Krypton.Toolkit.KryptonLabel();
            this.lblEmployerName = new Krypton.Toolkit.KryptonLabel();
            this.cmbEmploymentStatus = new LendingSystem.Controls.AppComboBox();
            this.txtEmployerName = new LendingSystem.Controls.AppTextBox();
            this.lblOccupation = new Krypton.Toolkit.KryptonLabel();
            this.lblMonthlyIncome = new Krypton.Toolkit.KryptonLabel();
            this.txtOccupation = new LendingSystem.Controls.AppTextBox();
            this.txtMonthlyIncome = new LendingSystem.Controls.AppTextBox();
            this.lblEmploymentStartDate = new Krypton.Toolkit.KryptonLabel();
            this.dtpEmploymentStartDate = new LendingSystem.Controls.AppDateTimePicker();
            this.tableActions = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.lblRequiredFields = new Krypton.Toolkit.KryptonLabel();
            this.btnCancel = new Krypton.Toolkit.KryptonButton();
            this.btnSave = new Krypton.Toolkit.KryptonButton();
            ((System.ComponentModel.ISupportInitialize)(this.panelBackground)).BeginInit();
            this.panelBackground.SuspendLayout();
            this.tableMain.SuspendLayout();
            this.panelContent.SuspendLayout();
            this.tableSections.SuspendLayout();
            this.tableHeader.SuspendLayout();
            this.tablePersonal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbIdentificationType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbCustomerClassification)).BeginInit();
            this.tableEmployment.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbEmploymentStatus)).BeginInit();
            this.tableActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelBackground
            // 
            this.panelBackground.Controls.Add(this.tableMain);
            this.panelBackground.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBackground.Location = new System.Drawing.Point(0, 0);
            this.panelBackground.Name = "panelBackground";
            this.panelBackground.Size = new System.Drawing.Size(1148, 749);
            this.panelBackground.TabIndex = 0;
            // 
            // tableMain
            // 
            this.tableMain.ColumnCount = 1;
            this.tableMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableMain.Controls.Add(this.tableHeader, 0, 0);
            this.tableMain.Controls.Add(this.panelContent, 0, 1);
            this.tableMain.Controls.Add(this.tableActions, 0, 2);
            this.tableMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableMain.Location = new System.Drawing.Point(0, 0);
            this.tableMain.Name = "tableMain";
            this.tableMain.RowCount = 3;
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 68F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.tableMain.Size = new System.Drawing.Size(1148, 749);
            this.tableMain.TabIndex = 0;
            // 
            // panelContent
            // 
            this.panelContent.AutoScroll = true;
            this.panelContent.Controls.Add(this.tableSections);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(0, 68);
            this.panelContent.Name = "panelContent";
            this.panelContent.Size = new System.Drawing.Size(1148, 629);
            this.panelContent.TabIndex = 1;
            // 
            // tableSections
            // 
            this.tableSections.ColumnCount = 1;
            this.tableSections.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableSections.Controls.Add(this.tablePersonal, 0, 0);
            this.tableSections.Controls.Add(this.tableEmployment, 0, 1);
            this.tableSections.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableSections.Location = new System.Drawing.Point(0, 0);
            this.tableSections.Name = "tableSections";
            this.tableSections.RowCount = 2;
            this.tableSections.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 344F));
            this.tableSections.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 252F));
            this.tableSections.Size = new System.Drawing.Size(1148, 596);
            this.tableSections.TabIndex = 0;
            // 
            // tableHeader
            // 
            this.tableHeader.ColumnCount = 2;
            this.tableHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tableHeader.Controls.Add(this.lblTitle, 0, 0);
            this.tableHeader.Controls.Add(this.lblDescription, 0, 1);
            this.tableHeader.Controls.Add(this.btnBack, 1, 0);
            this.tableHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableHeader.Location = new System.Drawing.Point(0, 0);
            this.tableHeader.Margin = new System.Windows.Forms.Padding(0);
            this.tableHeader.Name = "tableHeader";
            this.tableHeader.RowCount = 2;
            this.tableHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableHeader.Size = new System.Drawing.Size(1148, 68);
            this.tableHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTitle.LabelStyle = Krypton.Toolkit.LabelStyle.TitlePanel;
            this.lblTitle.Location = new System.Drawing.Point(3, 5);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(137, 29);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Values.Text = "Add Customer";
            // 
            // lblDescription
            // 
            this.lblDescription.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblDescription.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblDescription.Location = new System.Drawing.Point(3, 44);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(267, 20);
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Values.Text = "Register a new customer in the lending system.";
            // 
            // btnBack
            // 
            this.btnBack.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBack.ButtonStyle = Krypton.Toolkit.ButtonStyle.Alternate;
            this.btnBack.Location = new System.Drawing.Point(1051, 16);
            this.btnBack.Name = "btnBack";
            this.tableHeader.SetRowSpan(this.btnBack, 2);
            this.btnBack.Size = new System.Drawing.Size(94, 36);
            this.btnBack.TabIndex = 2;
            this.btnBack.Values.Text = "Back";
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // tablePersonal
            // 
            this.tablePersonal.ColumnCount = 2;
            this.tablePersonal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tablePersonal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tablePersonal.Controls.Add(this.lblPersonalInformation, 0, 0);
            this.tablePersonal.Controls.Add(this.lblFirstName, 0, 1);
            this.tablePersonal.Controls.Add(this.lblMiddleName, 1, 1);
            this.tablePersonal.Controls.Add(this.txtFirstName, 0, 2);
            this.tablePersonal.Controls.Add(this.txtMiddleName, 1, 2);
            this.tablePersonal.Controls.Add(this.lblLastName, 0, 3);
            this.tablePersonal.Controls.Add(this.lblContactNumber, 1, 3);
            this.tablePersonal.Controls.Add(this.txtLastName, 0, 4);
            this.tablePersonal.Controls.Add(this.txtContactNumber, 1, 4);
            this.tablePersonal.Controls.Add(this.lblIdentificationType, 0, 5);
            this.tablePersonal.Controls.Add(this.lblIdentificationNumber, 1, 5);
            this.tablePersonal.Controls.Add(this.cmbIdentificationType, 0, 6);
            this.tablePersonal.Controls.Add(this.txtIdentificationNumber, 1, 6);
            this.tablePersonal.Controls.Add(this.lblOtherIdentificationType, 0, 7);
            this.tablePersonal.Controls.Add(this.txtOtherIdentificationType, 1, 7);
            this.tablePersonal.Controls.Add(this.lblAddress, 0, 8);
            this.tablePersonal.Controls.Add(this.lblCustomerClassification, 1, 8);
            this.tablePersonal.Controls.Add(this.txtAddress, 0, 9);
            this.tablePersonal.Controls.Add(this.cmbCustomerClassification, 1, 9);
            this.tablePersonal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tablePersonal.Location = new System.Drawing.Point(0, 68);
            this.tablePersonal.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.tablePersonal.Name = "tablePersonal";
            this.tablePersonal.Padding = new System.Windows.Forms.Padding(16, 8, 16, 8);
            this.tablePersonal.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.tablePersonal.RowCount = 10;
            this.tablePersonal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tablePersonal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 23F));
            this.tablePersonal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tablePersonal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 23F));
            this.tablePersonal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tablePersonal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 23F));
            this.tablePersonal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tablePersonal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 0F));
            this.tablePersonal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 23F));
            this.tablePersonal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tablePersonal.Size = new System.Drawing.Size(1148, 244);
            this.tablePersonal.TabIndex = 1;
            // 
            // lblPersonalInformation
            // 
            this.lblPersonalInformation.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.tablePersonal.SetColumnSpan(this.lblPersonalInformation, 2);
            this.lblPersonalInformation.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblPersonalInformation.Location = new System.Drawing.Point(19, 12);
            this.lblPersonalInformation.Name = "lblPersonalInformation";
            this.lblPersonalInformation.Size = new System.Drawing.Size(124, 20);
            this.lblPersonalInformation.TabIndex = 0;
            this.lblPersonalInformation.Values.Text = "Personal Information";
            // 
            // lblFirstName
            // 
            this.lblFirstName.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblFirstName.Location = new System.Drawing.Point(19, 39);
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.Size = new System.Drawing.Size(84, 20);
            this.lblFirstName.TabIndex = 1;
            this.lblFirstName.Values.Text = "First Name *";
            // 
            // lblMiddleName
            // 
            this.lblMiddleName.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblMiddleName.Location = new System.Drawing.Point(577, 39);
            this.lblMiddleName.Name = "lblMiddleName";
            this.lblMiddleName.Size = new System.Drawing.Size(110, 20);
            this.lblMiddleName.TabIndex = 2;
            this.lblMiddleName.Values.Text = "Middle Name (optional)";
            // 
            // lblLastName
            // 
            this.lblLastName.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblLastName.Location = new System.Drawing.Point(19, 102);
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.Size = new System.Drawing.Size(80, 20);
            this.lblLastName.TabIndex = 3;
            this.lblLastName.Values.Text = "Last Name *";
            // 
            // lblContactNumber
            // 
            this.lblContactNumber.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblContactNumber.Location = new System.Drawing.Point(577, 39);
            this.lblContactNumber.Name = "lblContactNumber";
            this.lblContactNumber.Size = new System.Drawing.Size(110, 20);
            this.lblContactNumber.TabIndex = 2;
            this.lblContactNumber.Values.Text = "Contact Number *";
            // 
            // txtFirstName
            // 
            this.txtFirstName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtFirstName.Location = new System.Drawing.Point(19, 62);
            this.txtFirstName.MaxLength = 75;
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(552, 34);
            this.txtFirstName.TabIndex = 0;
            // 
            // txtMiddleName
            // 
            this.txtMiddleName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMiddleName.Location = new System.Drawing.Point(577, 62);
            this.txtMiddleName.MaxLength = 75;
            this.txtMiddleName.Name = "txtMiddleName";
            this.txtMiddleName.Size = new System.Drawing.Size(552, 34);
            this.txtMiddleName.TabIndex = 1;
            // 
            // txtLastName
            // 
            this.txtLastName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtLastName.Location = new System.Drawing.Point(19, 125);
            this.txtLastName.MaxLength = 75;
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(552, 34);
            this.txtLastName.TabIndex = 2;
            // 
            // txtContactNumber
            // 
            this.txtContactNumber.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtContactNumber.Location = new System.Drawing.Point(577, 62);
            this.txtContactNumber.MaxLength = 20;
            this.txtContactNumber.Name = "txtContactNumber";
            this.txtContactNumber.Size = new System.Drawing.Size(552, 34);
            this.txtContactNumber.TabIndex = 3;
            // 
            // lblIdentificationType
            // 
            this.lblIdentificationType.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblIdentificationType.Location = new System.Drawing.Point(19, 102);
            this.lblIdentificationType.Name = "lblIdentificationType";
            this.lblIdentificationType.Size = new System.Drawing.Size(112, 20);
            this.lblIdentificationType.TabIndex = 3;
            this.lblIdentificationType.Values.Text = "Identification Type";
            // 
            // lblIdentificationNumber
            // 
            this.lblIdentificationNumber.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblIdentificationNumber.Location = new System.Drawing.Point(577, 102);
            this.lblIdentificationNumber.Name = "lblIdentificationNumber";
            this.lblIdentificationNumber.Size = new System.Drawing.Size(130, 20);
            this.lblIdentificationNumber.TabIndex = 4;
            this.lblIdentificationNumber.Values.Text = "Identification Number";
            // 
            // cmbIdentificationType
            // 
            this.cmbIdentificationType.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbIdentificationType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbIdentificationType.Items.AddRange(new object[] {
            "",
            "National ID",
            "Driver\'s License",
            "Passport",
            "UMID",
            "SSS ID",
            "PhilHealth ID",
            "Postal ID",
            "Voter\'s ID",
            "PRC ID",
            "TIN ID",
            "Other"});
            this.cmbIdentificationType.Location = new System.Drawing.Point(19, 131);
            this.cmbIdentificationType.Name = "cmbIdentificationType";
            this.cmbIdentificationType.Size = new System.Drawing.Size(552, 22);
            this.cmbIdentificationType.TabIndex = 2;
            // 
            // txtIdentificationNumber
            // 
            this.txtIdentificationNumber.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtIdentificationNumber.Location = new System.Drawing.Point(577, 125);
            this.txtIdentificationNumber.MaxLength = 100;
            this.txtIdentificationNumber.Name = "txtIdentificationNumber";
            this.txtIdentificationNumber.Size = new System.Drawing.Size(552, 34);
            this.txtIdentificationNumber.TabIndex = 4;
            // 
            // lblOtherIdentificationType
            // 
            this.lblOtherIdentificationType.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblOtherIdentificationType.Location = new System.Drawing.Point(19, 165);
            this.lblOtherIdentificationType.Name = "lblOtherIdentificationType";
            this.lblOtherIdentificationType.Size = new System.Drawing.Size(152, 20);
            this.lblOtherIdentificationType.TabIndex = 7;
            this.lblOtherIdentificationType.Values.Text = "Other identification type *";
            this.lblOtherIdentificationType.Visible = false;
            // 
            // txtOtherIdentificationType
            // 
            this.txtOtherIdentificationType.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtOtherIdentificationType.Enabled = false;
            this.txtOtherIdentificationType.Location = new System.Drawing.Point(577, 165);
            this.txtOtherIdentificationType.MaxLength = 50;
            this.txtOtherIdentificationType.Name = "txtOtherIdentificationType";
            this.txtOtherIdentificationType.Size = new System.Drawing.Size(552, 1);
            this.txtOtherIdentificationType.TabIndex = 3;
            this.txtOtherIdentificationType.Visible = false;
            // 
            // lblAddress
            // 
            this.lblAddress.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblAddress.Location = new System.Drawing.Point(19, 165);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(63, 20);
            this.lblAddress.TabIndex = 5;
            this.lblAddress.Values.Text = "Address *";
            // 
            // lblCustomerClassification
            // 
            this.lblCustomerClassification.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblCustomerClassification.Location = new System.Drawing.Point(577, 165);
            this.lblCustomerClassification.Name = "lblCustomerClassification";
            this.lblCustomerClassification.Size = new System.Drawing.Size(137, 20);
            this.lblCustomerClassification.TabIndex = 6;
            this.lblCustomerClassification.Values.Text = "Customer Classification";
            // 
            // txtAddress
            // 
            this.txtAddress.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtAddress.Location = new System.Drawing.Point(19, 188);
            this.txtAddress.MaxLength = 150;
            this.txtAddress.Multiline = true;
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(552, 45);
            this.txtAddress.TabIndex = 5;
            // 
            // cmbCustomerClassification
            // 
            this.cmbCustomerClassification.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbCustomerClassification.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCustomerClassification.Items.AddRange(new object[] {
            "Regular",
            "VIP",
            "Blacklisted"});
            this.cmbCustomerClassification.Location = new System.Drawing.Point(577, 188);
            this.cmbCustomerClassification.Name = "cmbCustomerClassification";
            this.cmbCustomerClassification.Size = new System.Drawing.Size(552, 22);
            this.cmbCustomerClassification.TabIndex = 6;
            // 
            // tableEmployment
            // 
            this.tableEmployment.ColumnCount = 2;
            this.tableEmployment.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableEmployment.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableEmployment.Controls.Add(this.lblEmploymentInformation, 0, 0);
            this.tableEmployment.Controls.Add(this.lblEmploymentStatus, 0, 1);
            this.tableEmployment.Controls.Add(this.lblEmployerName, 1, 1);
            this.tableEmployment.Controls.Add(this.cmbEmploymentStatus, 0, 2);
            this.tableEmployment.Controls.Add(this.txtEmployerName, 1, 2);
            this.tableEmployment.Controls.Add(this.lblOccupation, 0, 3);
            this.tableEmployment.Controls.Add(this.lblMonthlyIncome, 1, 3);
            this.tableEmployment.Controls.Add(this.txtOccupation, 0, 4);
            this.tableEmployment.Controls.Add(this.txtMonthlyIncome, 1, 4);
            this.tableEmployment.Controls.Add(this.lblEmploymentStartDate, 0, 5);
            this.tableEmployment.Controls.Add(this.dtpEmploymentStartDate, 0, 6);
            this.tableEmployment.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableEmployment.Location = new System.Drawing.Point(0, 320);
            this.tableEmployment.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.tableEmployment.Name = "tableEmployment";
            this.tableEmployment.Padding = new System.Windows.Forms.Padding(16, 8, 16, 8);
            this.tableEmployment.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.tableEmployment.RowCount = 7;
            this.tableEmployment.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableEmployment.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 23F));
            this.tableEmployment.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableEmployment.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 23F));
            this.tableEmployment.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableEmployment.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 23F));
            this.tableEmployment.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableEmployment.Size = new System.Drawing.Size(1148, 244);
            this.tableEmployment.TabIndex = 2;
            // 
            // lblEmploymentInformation
            // 
            this.lblEmploymentInformation.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.tableEmployment.SetColumnSpan(this.lblEmploymentInformation, 2);
            this.lblEmploymentInformation.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblEmploymentInformation.Location = new System.Drawing.Point(19, 12);
            this.lblEmploymentInformation.Name = "lblEmploymentInformation";
            this.lblEmploymentInformation.Size = new System.Drawing.Size(136, 20);
            this.lblEmploymentInformation.TabIndex = 0;
            this.lblEmploymentInformation.Values.Text = "Employment && Income";
            // 
            // lblEmploymentStatus
            // 
            this.lblEmploymentStatus.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblEmploymentStatus.Location = new System.Drawing.Point(19, 39);
            this.lblEmploymentStatus.Name = "lblEmploymentStatus";
            this.lblEmploymentStatus.Size = new System.Drawing.Size(125, 20);
            this.lblEmploymentStatus.TabIndex = 1;
            this.lblEmploymentStatus.Values.Text = "Employment Status *";
            // 
            // lblEmployerName
            // 
            this.lblEmployerName.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblEmployerName.Location = new System.Drawing.Point(577, 39);
            this.lblEmployerName.Name = "lblEmployerName";
            this.lblEmployerName.Size = new System.Drawing.Size(98, 20);
            this.lblEmployerName.TabIndex = 2;
            this.lblEmployerName.Values.Text = "Employer Name";
            // 
            // cmbEmploymentStatus
            // 
            this.cmbEmploymentStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbEmploymentStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEmploymentStatus.Items.AddRange(new object[] {
            "Employed",
            "Self-Employed",
            "Unemployed",
            "Retired"});
            this.cmbEmploymentStatus.Location = new System.Drawing.Point(19, 68);
            this.cmbEmploymentStatus.Name = "cmbEmploymentStatus";
            this.cmbEmploymentStatus.Size = new System.Drawing.Size(552, 22);
            this.cmbEmploymentStatus.TabIndex = 6;
            // 
            // txtEmployerName
            // 
            this.txtEmployerName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtEmployerName.Location = new System.Drawing.Point(577, 62);
            this.txtEmployerName.MaxLength = 150;
            this.txtEmployerName.Name = "txtEmployerName";
            this.txtEmployerName.Size = new System.Drawing.Size(552, 34);
            this.txtEmployerName.TabIndex = 7;
            // 
            // lblOccupation
            // 
            this.lblOccupation.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblOccupation.Location = new System.Drawing.Point(19, 102);
            this.lblOccupation.Name = "lblOccupation";
            this.lblOccupation.Size = new System.Drawing.Size(73, 20);
            this.lblOccupation.TabIndex = 8;
            this.lblOccupation.Values.Text = "Occupation";
            // 
            // lblMonthlyIncome
            // 
            this.lblMonthlyIncome.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblMonthlyIncome.Location = new System.Drawing.Point(577, 102);
            this.lblMonthlyIncome.Name = "lblMonthlyIncome";
            this.lblMonthlyIncome.Size = new System.Drawing.Size(118, 20);
            this.lblMonthlyIncome.TabIndex = 9;
            this.lblMonthlyIncome.Values.Text = "Monthly Income (₱)";
            // 
            // txtOccupation
            // 
            this.txtOccupation.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtOccupation.Location = new System.Drawing.Point(19, 125);
            this.txtOccupation.MaxLength = 100;
            this.txtOccupation.Name = "txtOccupation";
            this.txtOccupation.Size = new System.Drawing.Size(552, 34);
            this.txtOccupation.TabIndex = 8;
            // 
            // txtMonthlyIncome
            // 
            this.txtMonthlyIncome.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMonthlyIncome.Location = new System.Drawing.Point(577, 125);
            this.txtMonthlyIncome.MaxLength = 32;
            this.txtMonthlyIncome.Name = "txtMonthlyIncome";
            this.txtMonthlyIncome.Size = new System.Drawing.Size(552, 34);
            this.txtMonthlyIncome.TabIndex = 9;
            // 
            // lblEmploymentStartDate
            // 
            this.lblEmploymentStartDate.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblEmploymentStartDate.Location = new System.Drawing.Point(19, 165);
            this.lblEmploymentStartDate.Name = "lblEmploymentStartDate";
            this.lblEmploymentStartDate.Size = new System.Drawing.Size(195, 20);
            this.lblEmploymentStartDate.TabIndex = 10;
            this.lblEmploymentStartDate.Values.Text = "Employment Start Date (Optional)";
            // 
            // dtpEmploymentStartDate
            // 
            this.dtpEmploymentStartDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpEmploymentStartDate.Checked = false;
            this.dtpEmploymentStartDate.CustomFormat = "yyyy-MM-dd";
            this.dtpEmploymentStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpEmploymentStartDate.Location = new System.Drawing.Point(19, 200);
            this.dtpEmploymentStartDate.Name = "dtpEmploymentStartDate";
            this.dtpEmploymentStartDate.PaletteMode = Krypton.Toolkit.PaletteMode.Microsoft365Silver;
            this.dtpEmploymentStartDate.ShowCheckBox = true;
            this.dtpEmploymentStartDate.Size = new System.Drawing.Size(552, 21);
            this.dtpEmploymentStartDate.TabIndex = 10;
            // 
            // tableActions
            // 
            this.tableActions.ColumnCount = 3;
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tableActions.Controls.Add(this.lblRequiredFields, 0, 0);
            this.tableActions.Controls.Add(this.btnCancel, 1, 0);
            this.tableActions.Controls.Add(this.btnSave, 2, 0);
            this.tableActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableActions.Location = new System.Drawing.Point(0, 697);
            this.tableActions.Margin = new System.Windows.Forms.Padding(0);
            this.tableActions.Name = "tableActions";
            this.tableActions.RowCount = 1;
            this.tableActions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableActions.Size = new System.Drawing.Size(1148, 52);
            this.tableActions.TabIndex = 3;
            // 
            // lblRequiredFields
            // 
            this.lblRequiredFields.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblRequiredFields.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblRequiredFields.Location = new System.Drawing.Point(3, 16);
            this.lblRequiredFields.Name = "lblRequiredFields";
            this.lblRequiredFields.Size = new System.Drawing.Size(100, 20);
            this.lblRequiredFields.TabIndex = 0;
            this.lblRequiredFields.Values.Text = "* Required fields";
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.ButtonStyle = Krypton.Toolkit.ButtonStyle.Alternate;
            this.btnCancel.Location = new System.Drawing.Point(871, 6);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(114, 40);
            this.btnCancel.TabIndex = 11;
            this.btnCancel.Values.Text = "Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.Location = new System.Drawing.Point(991, 6);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(154, 40);
            this.btnSave.TabIndex = 12;
            this.btnSave.Values.Text = "Save Customer";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // NewCustomerDetailsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1148, 749);
            this.Controls.Add(this.panelBackground);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "NewCustomerDetailsForm";
            this.Text = "Customer Details";
            ((System.ComponentModel.ISupportInitialize)(this.panelBackground)).EndInit();
            this.panelBackground.ResumeLayout(false);
            this.tableMain.ResumeLayout(false);
            this.panelContent.ResumeLayout(false);
            this.panelContent.PerformLayout();
            this.tableSections.ResumeLayout(false);
            this.tableHeader.ResumeLayout(false);
            this.tableHeader.PerformLayout();
            this.tablePersonal.ResumeLayout(false);
            this.tablePersonal.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbIdentificationType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbCustomerClassification)).EndInit();
            this.tableEmployment.ResumeLayout(false);
            this.tableEmployment.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbEmploymentStatus)).EndInit();
            this.tableActions.ResumeLayout(false);
            this.tableActions.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private KryptonPanel panelBackground;
        private KryptonTableLayoutPanel tableMain;
        private KryptonPanel panelContent;
        private KryptonTableLayoutPanel tableSections;
        private KryptonTableLayoutPanel tableHeader;

        private KryptonLabel lblTitle;
        private KryptonLabel lblDescription;
        private KryptonButton btnBack;

        private KryptonTableLayoutPanel tablePersonal;
        private KryptonLabel lblPersonalInformation;

        private KryptonLabel lblFirstName;
        private KryptonLabel lblMiddleName;
        private KryptonLabel lblLastName;
        private KryptonLabel lblContactNumber;
        private KryptonLabel lblIdentificationType;
        private KryptonLabel lblIdentificationNumber;
        private KryptonLabel lblOtherIdentificationType;
        private KryptonLabel lblAddress;
        private KryptonLabel lblCustomerClassification;

        private AppTextBox txtFirstName;
        private AppTextBox txtMiddleName;
        private AppTextBox txtLastName;
        private AppTextBox txtContactNumber;
        private AppComboBox cmbIdentificationType;
        private AppTextBox txtOtherIdentificationType;
        private AppTextBox txtIdentificationNumber;
        private AppTextBox txtAddress;
        private AppComboBox cmbCustomerClassification;

        private KryptonTableLayoutPanel tableEmployment;
        private KryptonLabel lblEmploymentInformation;

        private KryptonLabel lblEmploymentStatus;
        private KryptonLabel lblEmployerName;
        private KryptonLabel lblOccupation;
        private KryptonLabel lblMonthlyIncome;
        private KryptonLabel lblEmploymentStartDate;

        private AppComboBox cmbEmploymentStatus;
        private AppTextBox txtEmployerName;
        private AppTextBox txtOccupation;
        private AppTextBox txtMonthlyIncome;
        private LendingSystem.Controls.AppDateTimePicker dtpEmploymentStartDate;

        private KryptonTableLayoutPanel tableActions;
        private KryptonLabel lblRequiredFields;
        private KryptonButton btnCancel;
        private KryptonButton btnSave;
    }
}

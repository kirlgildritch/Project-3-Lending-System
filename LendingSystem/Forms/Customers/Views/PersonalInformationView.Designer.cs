using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;
using LendingSystem.Controls;

namespace LendingSystem.Forms.Customers.Views
{
    partial class PersonalInformationView
    {
        private IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.tableMain = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.lblTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblDescription = new Krypton.Toolkit.KryptonLabel();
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
            this.tableActions = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.lblRequiredFields = new Krypton.Toolkit.KryptonLabel();
            this.btnReset = new Krypton.Toolkit.KryptonButton();
            this.btnSave = new Krypton.Toolkit.KryptonButton();
            this.tableMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbIdentificationType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbCustomerClassification)).BeginInit();
            this.tableActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableMain
            // 
            this.tableMain.ColumnCount = 2;
            this.tableMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableMain.Controls.Add(this.lblTitle, 0, 0);
            this.tableMain.Controls.Add(this.lblDescription, 0, 1);
            this.tableMain.Controls.Add(this.lblFirstName, 0, 2);
            this.tableMain.Controls.Add(this.lblMiddleName, 1, 2);
            this.tableMain.Controls.Add(this.txtFirstName, 0, 3);
            this.tableMain.Controls.Add(this.txtMiddleName, 1, 3);
            this.tableMain.Controls.Add(this.lblLastName, 0, 4);
            this.tableMain.Controls.Add(this.lblContactNumber, 1, 4);
            this.tableMain.Controls.Add(this.txtLastName, 0, 5);
            this.tableMain.Controls.Add(this.txtContactNumber, 1, 5);
            this.tableMain.Controls.Add(this.lblIdentificationType, 0, 6);
            this.tableMain.Controls.Add(this.lblIdentificationNumber, 1, 6);
            this.tableMain.Controls.Add(this.cmbIdentificationType, 0, 7);
            this.tableMain.Controls.Add(this.txtIdentificationNumber, 1, 7);
            this.tableMain.Controls.Add(this.lblOtherIdentificationType, 0, 8);
            this.tableMain.Controls.Add(this.txtOtherIdentificationType, 0, 9);
            this.tableMain.Controls.Add(this.lblAddress, 0, 10);
            this.tableMain.Controls.Add(this.lblCustomerClassification, 1, 10);
            this.tableMain.Controls.Add(this.txtAddress, 0, 11);
            this.tableMain.Controls.Add(this.cmbCustomerClassification, 1, 11);
            this.tableMain.Controls.Add(this.tableActions, 0, 12);
            this.tableMain.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableMain.Location = new System.Drawing.Point(0, 0);
            this.tableMain.Margin = new System.Windows.Forms.Padding(0);
            this.tableMain.Name = "tableMain";
            this.tableMain.Padding = new System.Windows.Forms.Padding(20, 16, 20, 16);
            this.tableMain.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.tableMain.RowCount = 13;
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 70F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableMain.Size = new System.Drawing.Size(1050, 506);
            this.tableMain.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.tableMain.SetColumnSpan(this.lblTitle, 2);
            this.lblTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblTitle.Location = new System.Drawing.Point(23, 21);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(124, 20);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Values.Text = "Personal Information";
            // 
            // lblDescription
            // 
            this.lblDescription.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.tableMain.SetColumnSpan(this.lblDescription, 2);
            this.lblDescription.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblDescription.Location = new System.Drawing.Point(23, 49);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(306, 20);
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Values.Text = "View and update the customer\'s personal information.";
            // 
            // Name labels
            // 
            this.lblFirstName.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.TabIndex = 2;
            this.lblFirstName.Values.Text = "First Name *";
            this.lblMiddleName.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblMiddleName.Name = "lblMiddleName";
            this.lblMiddleName.TabIndex = 3;
            this.lblMiddleName.Values.Text = "Middle Name (optional)";
            this.lblLastName.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.TabIndex = 4;
            this.lblLastName.Values.Text = "Last Name *";
            // 
            // lblContactNumber
            // 
            this.lblContactNumber.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblContactNumber.Location = new System.Drawing.Point(528, 74);
            this.lblContactNumber.Name = "lblContactNumber";
            this.lblContactNumber.Size = new System.Drawing.Size(110, 20);
            this.lblContactNumber.TabIndex = 5;
            this.lblContactNumber.Values.Text = "Contact Number *";
            // 
            // Name inputs
            // 
            this.txtFirstName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtFirstName.MaxLength = 75;
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.TabIndex = 0;
            this.txtMiddleName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMiddleName.MaxLength = 75;
            this.txtMiddleName.Name = "txtMiddleName";
            this.txtMiddleName.TabIndex = 1;
            this.txtLastName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtLastName.MaxLength = 75;
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.TabIndex = 2;
            // 
            // txtContactNumber
            // 
            this.txtContactNumber.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtContactNumber.Location = new System.Drawing.Point(528, 98);
            this.txtContactNumber.MaxLength = 20;
            this.txtContactNumber.Name = "txtContactNumber";
            this.txtContactNumber.Size = new System.Drawing.Size(499, 36);
            this.txtContactNumber.TabIndex = 3;
            // 
            // lblIdentificationType
            // 
            this.lblIdentificationType.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblIdentificationType.Location = new System.Drawing.Point(23, 140);
            this.lblIdentificationType.Name = "lblIdentificationType";
            this.lblIdentificationType.Size = new System.Drawing.Size(112, 20);
            this.lblIdentificationType.TabIndex = 4;
            this.lblIdentificationType.Values.Text = "Identification Type";
            // 
            // lblIdentificationNumber
            // 
            this.lblIdentificationNumber.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblIdentificationNumber.Location = new System.Drawing.Point(528, 140);
            this.lblIdentificationNumber.Name = "lblIdentificationNumber";
            this.lblIdentificationNumber.Size = new System.Drawing.Size(130, 20);
            this.lblIdentificationNumber.TabIndex = 5;
            this.lblIdentificationNumber.Values.Text = "Identification Number";
            // 
            // cmbIdentificationType
            // 
            this.cmbIdentificationType.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbIdentificationType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbIdentificationType.Items.AddRange(new object[] {
            "None",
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
            this.cmbIdentificationType.Location = new System.Drawing.Point(23, 171);
            this.cmbIdentificationType.Name = "cmbIdentificationType";
            this.cmbIdentificationType.Size = new System.Drawing.Size(499, 22);
            this.cmbIdentificationType.TabIndex = 2;
            this.cmbIdentificationType.SelectedIndexChanged += new System.EventHandler(this.cmbIdentificationType_SelectedIndexChanged);
            // 
            // txtIdentificationNumber
            // 
            this.txtIdentificationNumber.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtIdentificationNumber.Location = new System.Drawing.Point(528, 164);
            this.txtIdentificationNumber.MaxLength = 100;
            this.txtIdentificationNumber.Name = "txtIdentificationNumber";
            this.txtIdentificationNumber.Size = new System.Drawing.Size(499, 36);
            this.txtIdentificationNumber.TabIndex = 3;
            // 
            // lblOtherIdentificationType
            // 
            this.lblOtherIdentificationType.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblOtherIdentificationType.Location = new System.Drawing.Point(23, 206);
            this.lblOtherIdentificationType.Name = "lblOtherIdentificationType";
            this.lblOtherIdentificationType.Size = new System.Drawing.Size(162, 20);
            this.lblOtherIdentificationType.TabIndex = 6;
            this.lblOtherIdentificationType.Values.Text = "Specify Identification Type *";
            this.lblOtherIdentificationType.Visible = false;
            // 
            // txtOtherIdentificationType
            // 
            this.txtOtherIdentificationType.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtOtherIdentificationType.Location = new System.Drawing.Point(23, 230);
            this.txtOtherIdentificationType.MaxLength = 50;
            this.txtOtherIdentificationType.Name = "txtOtherIdentificationType";
            this.txtOtherIdentificationType.Size = new System.Drawing.Size(499, 36);
            this.txtOtherIdentificationType.TabIndex = 4;
            this.txtOtherIdentificationType.Visible = false;
            // 
            // lblAddress
            // 
            this.lblAddress.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblAddress.Location = new System.Drawing.Point(23, 272);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(63, 20);
            this.lblAddress.TabIndex = 7;
            this.lblAddress.Values.Text = "Address *";
            // 
            // lblCustomerClassification
            // 
            this.lblCustomerClassification.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblCustomerClassification.Location = new System.Drawing.Point(528, 272);
            this.lblCustomerClassification.Name = "lblCustomerClassification";
            this.lblCustomerClassification.Size = new System.Drawing.Size(137, 20);
            this.lblCustomerClassification.TabIndex = 8;
            this.lblCustomerClassification.Values.Text = "Customer Classification";
            // 
            // txtAddress
            // 
            this.txtAddress.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtAddress.Location = new System.Drawing.Point(23, 296);
            this.txtAddress.MaxLength = 150;
            this.txtAddress.Multiline = true;
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(499, 64);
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
            this.cmbCustomerClassification.Location = new System.Drawing.Point(528, 296);
            this.cmbCustomerClassification.Name = "cmbCustomerClassification";
            this.cmbCustomerClassification.Size = new System.Drawing.Size(499, 22);
            this.cmbCustomerClassification.TabIndex = 6;
            // 
            // tableActions
            // 
            this.tableActions.ColumnCount = 3;
            this.tableMain.SetColumnSpan(this.tableActions, 2);
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 145F));
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 145F));
            this.tableActions.Controls.Add(this.lblRequiredFields, 0, 0);
            this.tableActions.Controls.Add(this.btnReset, 1, 0);
            this.tableActions.Controls.Add(this.btnSave, 2, 0);
            this.tableActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableActions.Location = new System.Drawing.Point(20, 363);
            this.tableActions.Margin = new System.Windows.Forms.Padding(0);
            this.tableActions.Name = "tableActions";
            this.tableActions.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.tableActions.RowCount = 1;
            this.tableActions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableActions.Size = new System.Drawing.Size(1010, 61);
            this.tableActions.TabIndex = 9;
            // 
            // lblRequiredFields
            // 
            this.lblRequiredFields.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblRequiredFields.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblRequiredFields.Location = new System.Drawing.Point(3, 20);
            this.lblRequiredFields.Name = "lblRequiredFields";
            this.lblRequiredFields.Size = new System.Drawing.Size(100, 20);
            this.lblRequiredFields.TabIndex = 0;
            this.lblRequiredFields.Values.Text = "* Required fields";
            // 
            // btnReset
            // 
            this.btnReset.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnReset.ButtonStyle = Krypton.Toolkit.ButtonStyle.Alternate;
            this.btnReset.Location = new System.Drawing.Point(723, 11);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(139, 38);
            this.btnReset.TabIndex = 7;
            this.btnReset.Values.Text = "Reset Changes";
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.Location = new System.Drawing.Point(868, 11);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(139, 38);
            this.btnSave.TabIndex = 8;
            this.btnSave.Values.Text = "Save Changes";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // PersonalInformationView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.Controls.Add(this.tableMain);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "PersonalInformationView";
            this.Size = new System.Drawing.Size(1050, 500);
            this.tableMain.ResumeLayout(false);
            this.tableMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbIdentificationType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbCustomerClassification)).EndInit();
            this.tableActions.ResumeLayout(false);
            this.tableActions.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private KryptonTableLayoutPanel tableMain;
        private KryptonTableLayoutPanel tableActions;

        private KryptonLabel lblTitle;
        private KryptonLabel lblDescription;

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
        private AppTextBox txtIdentificationNumber;
        private AppTextBox txtOtherIdentificationType;
        private AppTextBox txtAddress;
        private AppComboBox cmbCustomerClassification;

        private KryptonLabel lblRequiredFields;
        private KryptonButton btnReset;
        private KryptonButton btnSave;
    }
}

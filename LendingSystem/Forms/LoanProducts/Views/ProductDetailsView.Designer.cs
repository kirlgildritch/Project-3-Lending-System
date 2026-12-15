using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;
using LendingSystem.Controls;

namespace LendingSystem.Forms.LoanApplications.Views
{
    partial class ProductDetailsView
    {
        private IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.panelBackground = new Krypton.Toolkit.KryptonPanel();
            this.tableMain = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.panelFields = new Krypton.Toolkit.KryptonPanel();
            this.tableFields = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.lblBasicInformation = new Krypton.Toolkit.KryptonLabel();
            this.lblProductName = new Krypton.Toolkit.KryptonLabel();
            this.txtProductName = new LendingSystem.Controls.AppTextBox();
            this.lblInterestRate = new Krypton.Toolkit.KryptonLabel();
            this.txtInterestRate = new LendingSystem.Controls.AppTextBox();
            this.lblInterestType = new Krypton.Toolkit.KryptonLabel();
            this.cmbInterestType = new LendingSystem.Controls.AppComboBox();
            this.lblInterestMethod = new Krypton.Toolkit.KryptonLabel();
            this.cmbInterestMethod = new LendingSystem.Controls.AppComboBox();
            this.lblLoanLimits = new Krypton.Toolkit.KryptonLabel();
            this.lblMinimumAmount = new Krypton.Toolkit.KryptonLabel();
            this.txtMinimumAmount = new LendingSystem.Controls.AppTextBox();
            this.lblMaximumAmount = new Krypton.Toolkit.KryptonLabel();
            this.txtMaximumAmount = new LendingSystem.Controls.AppTextBox();
            this.lblServiceCharge = new Krypton.Toolkit.KryptonLabel();
            this.txtServiceCharge = new LendingSystem.Controls.AppTextBox();
            this.lblPenaltySettings = new Krypton.Toolkit.KryptonLabel();
            this.lblGracePeriod = new Krypton.Toolkit.KryptonLabel();
            this.txtGracePeriodDays = new LendingSystem.Controls.AppTextBox();
            this.lblPenaltyRate = new Krypton.Toolkit.KryptonLabel();
            this.txtPenaltyRate = new LendingSystem.Controls.AppTextBox();
            this.lblCollateral = new Krypton.Toolkit.KryptonLabel();
            this.chkRequiresCollateral = new Krypton.Toolkit.KryptonCheckBox();
            this.lblCollateralDescription = new Krypton.Toolkit.KryptonLabel();
            this.txtCollateralDescription = new Krypton.Toolkit.KryptonTextBox();
            this.tableActions = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.btnCancel = new Krypton.Toolkit.KryptonButton();
            this.btnSave = new Krypton.Toolkit.KryptonButton();
            ((System.ComponentModel.ISupportInitialize)(this.panelBackground)).BeginInit();
            this.panelBackground.SuspendLayout();
            this.tableMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelFields)).BeginInit();
            this.panelFields.SuspendLayout();
            this.tableFields.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbInterestType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbInterestMethod)).BeginInit();
            this.tableActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelBackground
            // 
            this.panelBackground.Controls.Add(this.tableMain);
            this.panelBackground.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBackground.Location = new System.Drawing.Point(0, 0);
            this.panelBackground.Name = "panelBackground";
            this.panelBackground.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.panelBackground.Size = new System.Drawing.Size(1167, 785);
            this.panelBackground.TabIndex = 0;
            // 
            // tableMain
            // 
            this.tableMain.ColumnCount = 1;
            this.tableMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableMain.Controls.Add(this.panelFields, 0, 0);
            this.tableMain.Controls.Add(this.tableActions, 0, 1);
            this.tableMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableMain.Location = new System.Drawing.Point(0, 0);
            this.tableMain.Margin = new System.Windows.Forms.Padding(0);
            this.tableMain.Name = "tableMain";
            this.tableMain.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.tableMain.RowCount = 2;
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.tableMain.Size = new System.Drawing.Size(1167, 785);
            this.tableMain.TabIndex = 0;
            // 
            // panelFields
            // 
            this.panelFields.AutoScroll = true;
            this.panelFields.Controls.Add(this.tableFields);
            this.panelFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelFields.Location = new System.Drawing.Point(0, 0);
            this.panelFields.Margin = new System.Windows.Forms.Padding(0);
            this.panelFields.Name = "panelFields";
            this.panelFields.Padding = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.panelFields.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.panelFields.Size = new System.Drawing.Size(1167, 727);
            this.panelFields.TabIndex = 0;
            // 
            // tableFields
            // 
            this.tableFields.AutoSize = true;
            this.tableFields.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tableFields.ColumnCount = 2;
            this.tableFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableFields.Controls.Add(this.lblBasicInformation, 0, 0);
            this.tableFields.Controls.Add(this.lblProductName, 0, 1);
            this.tableFields.Controls.Add(this.txtProductName, 0, 2);
            this.tableFields.Controls.Add(this.lblInterestRate, 1, 1);
            this.tableFields.Controls.Add(this.txtInterestRate, 1, 2);
            this.tableFields.Controls.Add(this.lblInterestType, 0, 3);
            this.tableFields.Controls.Add(this.cmbInterestType, 0, 4);
            this.tableFields.Controls.Add(this.lblInterestMethod, 1, 3);
            this.tableFields.Controls.Add(this.cmbInterestMethod, 1, 4);
            this.tableFields.Controls.Add(this.lblLoanLimits, 0, 5);
            this.tableFields.Controls.Add(this.lblMinimumAmount, 0, 6);
            this.tableFields.Controls.Add(this.txtMinimumAmount, 0, 7);
            this.tableFields.Controls.Add(this.lblMaximumAmount, 1, 6);
            this.tableFields.Controls.Add(this.txtMaximumAmount, 1, 7);
            this.tableFields.Controls.Add(this.lblServiceCharge, 0, 8);
            this.tableFields.Controls.Add(this.txtServiceCharge, 0, 9);
            this.tableFields.Controls.Add(this.lblPenaltySettings, 0, 10);
            this.tableFields.Controls.Add(this.lblGracePeriod, 0, 11);
            this.tableFields.Controls.Add(this.txtGracePeriodDays, 0, 12);
            this.tableFields.Controls.Add(this.lblPenaltyRate, 1, 11);
            this.tableFields.Controls.Add(this.txtPenaltyRate, 1, 12);
            this.tableFields.Controls.Add(this.lblCollateral, 0, 13);
            this.tableFields.Controls.Add(this.chkRequiresCollateral, 0, 14);
            this.tableFields.Controls.Add(this.lblCollateralDescription, 0, 15);
            this.tableFields.Controls.Add(this.txtCollateralDescription, 0, 16);
            this.tableFields.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableFields.Location = new System.Drawing.Point(0, 0);
            this.tableFields.Margin = new System.Windows.Forms.Padding(0);
            this.tableFields.Name = "tableFields";
            this.tableFields.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.tableFields.RowCount = 17;
            this.tableFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tableFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tableFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tableFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tableFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tableFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tableFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tableFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tableFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tableFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tableFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tableFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tableFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tableFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tableFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tableFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tableFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.tableFields.Size = new System.Drawing.Size(1159, 654);
            this.tableFields.TabIndex = 0;
            // 
            // lblBasicInformation
            // 
            this.lblBasicInformation.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.tableFields.SetColumnSpan(this.lblBasicInformation, 2);
            this.lblBasicInformation.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblBasicInformation.Location = new System.Drawing.Point(3, 9);
            this.lblBasicInformation.Name = "lblBasicInformation";
            this.lblBasicInformation.Size = new System.Drawing.Size(105, 20);
            this.lblBasicInformation.TabIndex = 0;
            this.lblBasicInformation.Values.Text = "Basic Information";
            // 
            // lblProductName
            // 
            this.lblProductName.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblProductName.Location = new System.Drawing.Point(3, 41);
            this.lblProductName.Name = "lblProductName";
            this.lblProductName.Size = new System.Drawing.Size(87, 20);
            this.lblProductName.TabIndex = 1;
            this.lblProductName.Values.Text = "Product name";
            // 
            // txtProductName
            // 
            this.txtProductName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtProductName.InputControlStyle = Krypton.Toolkit.InputControlStyle.Custom1;
            this.txtProductName.Location = new System.Drawing.Point(3, 68);
            this.txtProductName.Margin = new System.Windows.Forms.Padding(3, 4, 12, 4);
            this.txtProductName.MaxLength = 100;
            this.txtProductName.Name = "txtProductName";
            this.txtProductName.Size = new System.Drawing.Size(564, 36);
            this.txtProductName.TabIndex = 0;
            // 
            // lblInterestRate
            // 
            this.lblInterestRate.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblInterestRate.Location = new System.Drawing.Point(582, 41);
            this.lblInterestRate.Name = "lblInterestRate";
            this.lblInterestRate.Size = new System.Drawing.Size(139, 20);
            this.lblInterestRate.TabIndex = 2;
            this.lblInterestRate.Values.Text = "Annual interest rate (%)";
            // 
            // txtInterestRate
            // 
            this.txtInterestRate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtInterestRate.InputControlStyle = Krypton.Toolkit.InputControlStyle.Custom1;
            this.txtInterestRate.Location = new System.Drawing.Point(591, 68);
            this.txtInterestRate.Margin = new System.Windows.Forms.Padding(12, 4, 3, 4);
            this.txtInterestRate.MaxLength = 10;
            this.txtInterestRate.Name = "txtInterestRate";
            this.txtInterestRate.Size = new System.Drawing.Size(565, 36);
            this.txtInterestRate.TabIndex = 1;
            // 
            // lblInterestType
            // 
            this.lblInterestType.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblInterestType.Location = new System.Drawing.Point(3, 111);
            this.lblInterestType.Name = "lblInterestType";
            this.lblInterestType.Size = new System.Drawing.Size(79, 20);
            this.lblInterestType.TabIndex = 3;
            this.lblInterestType.Values.Text = "Interest type";
            // 
            // cmbInterestType
            // 
            this.cmbInterestType.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbInterestType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbInterestType.InputControlStyle = Krypton.Toolkit.InputControlStyle.Custom1;
            this.cmbInterestType.Items.AddRange(new object[] {
            "Fixed",
            "Variable"});
            this.cmbInterestType.Location = new System.Drawing.Point(3, 145);
            this.cmbInterestType.Margin = new System.Windows.Forms.Padding(3, 4, 12, 4);
            this.cmbInterestType.Name = "cmbInterestType";
            this.cmbInterestType.Size = new System.Drawing.Size(564, 22);
            this.cmbInterestType.TabIndex = 2;
            // 
            // lblInterestMethod
            // 
            this.lblInterestMethod.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblInterestMethod.Location = new System.Drawing.Point(582, 111);
            this.lblInterestMethod.Name = "lblInterestMethod";
            this.lblInterestMethod.Size = new System.Drawing.Size(98, 20);
            this.lblInterestMethod.TabIndex = 4;
            this.lblInterestMethod.Values.Text = "Interest method";
            // 
            // cmbInterestMethod
            // 
            this.cmbInterestMethod.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbInterestMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbInterestMethod.InputControlStyle = Krypton.Toolkit.InputControlStyle.Custom1;
            this.cmbInterestMethod.Items.AddRange(new object[] {
            "Diminishing Balance",
            "Flat Rate",
            "Add-On Rate",
            "Compound Interest"});
            this.cmbInterestMethod.Location = new System.Drawing.Point(591, 145);
            this.cmbInterestMethod.Margin = new System.Windows.Forms.Padding(12, 4, 3, 4);
            this.cmbInterestMethod.Name = "cmbInterestMethod";
            this.cmbInterestMethod.Size = new System.Drawing.Size(565, 22);
            this.cmbInterestMethod.TabIndex = 3;
            // 
            // lblLoanLimits
            // 
            this.lblLoanLimits.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.tableFields.SetColumnSpan(this.lblLoanLimits, 2);
            this.lblLoanLimits.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblLoanLimits.Location = new System.Drawing.Point(3, 187);
            this.lblLoanLimits.Name = "lblLoanLimits";
            this.lblLoanLimits.Size = new System.Drawing.Size(72, 20);
            this.lblLoanLimits.TabIndex = 5;
            this.lblLoanLimits.Values.Text = "Loan Limits";
            // 
            // lblMinimumAmount
            // 
            this.lblMinimumAmount.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblMinimumAmount.Location = new System.Drawing.Point(3, 219);
            this.lblMinimumAmount.Name = "lblMinimumAmount";
            this.lblMinimumAmount.Size = new System.Drawing.Size(127, 20);
            this.lblMinimumAmount.TabIndex = 6;
            this.lblMinimumAmount.Values.Text = "Minimum amount (₱)";
            // 
            // txtMinimumAmount
            // 
            this.txtMinimumAmount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMinimumAmount.InputControlStyle = Krypton.Toolkit.InputControlStyle.Custom1;
            this.txtMinimumAmount.Location = new System.Drawing.Point(3, 246);
            this.txtMinimumAmount.Margin = new System.Windows.Forms.Padding(3, 4, 12, 4);
            this.txtMinimumAmount.MaxLength = 20;
            this.txtMinimumAmount.Name = "txtMinimumAmount";
            this.txtMinimumAmount.Size = new System.Drawing.Size(564, 36);
            this.txtMinimumAmount.TabIndex = 4;
            // 
            // lblMaximumAmount
            // 
            this.lblMaximumAmount.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblMaximumAmount.Location = new System.Drawing.Point(582, 219);
            this.lblMaximumAmount.Name = "lblMaximumAmount";
            this.lblMaximumAmount.Size = new System.Drawing.Size(129, 20);
            this.lblMaximumAmount.TabIndex = 7;
            this.lblMaximumAmount.Values.Text = "Maximum amount (₱)";
            // 
            // txtMaximumAmount
            // 
            this.txtMaximumAmount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMaximumAmount.InputControlStyle = Krypton.Toolkit.InputControlStyle.Custom1;
            this.txtMaximumAmount.Location = new System.Drawing.Point(591, 246);
            this.txtMaximumAmount.Margin = new System.Windows.Forms.Padding(12, 4, 3, 4);
            this.txtMaximumAmount.MaxLength = 20;
            this.txtMaximumAmount.Name = "txtMaximumAmount";
            this.txtMaximumAmount.Size = new System.Drawing.Size(565, 36);
            this.txtMaximumAmount.TabIndex = 5;
            // 
            // lblServiceCharge
            // 
            this.lblServiceCharge.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblServiceCharge.Location = new System.Drawing.Point(3, 289);
            this.lblServiceCharge.Name = "lblServiceCharge";
            this.lblServiceCharge.Size = new System.Drawing.Size(89, 20);
            this.lblServiceCharge.TabIndex = 8;
            this.lblServiceCharge.Values.Text = "Service charge";
            // 
            // txtServiceCharge
            // 
            this.txtServiceCharge.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtServiceCharge.InputControlStyle = Krypton.Toolkit.InputControlStyle.Custom1;
            this.txtServiceCharge.Location = new System.Drawing.Point(3, 316);
            this.txtServiceCharge.Margin = new System.Windows.Forms.Padding(3, 4, 12, 4);
            this.txtServiceCharge.MaxLength = 20;
            this.txtServiceCharge.Name = "txtServiceCharge";
            this.txtServiceCharge.Size = new System.Drawing.Size(564, 36);
            this.txtServiceCharge.TabIndex = 6;
            // 
            // lblPenaltySettings
            // 
            this.lblPenaltySettings.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.tableFields.SetColumnSpan(this.lblPenaltySettings, 2);
            this.lblPenaltySettings.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblPenaltySettings.Location = new System.Drawing.Point(3, 365);
            this.lblPenaltySettings.Name = "lblPenaltySettings";
            this.lblPenaltySettings.Size = new System.Drawing.Size(98, 20);
            this.lblPenaltySettings.TabIndex = 9;
            this.lblPenaltySettings.Values.Text = "Penalty Settings";
            // 
            // lblGracePeriod
            // 
            this.lblGracePeriod.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblGracePeriod.Location = new System.Drawing.Point(3, 397);
            this.lblGracePeriod.Name = "lblGracePeriod";
            this.lblGracePeriod.Size = new System.Drawing.Size(116, 20);
            this.lblGracePeriod.TabIndex = 10;
            this.lblGracePeriod.Values.Text = "Grace period (days)";
            // 
            // txtGracePeriodDays
            // 
            this.txtGracePeriodDays.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtGracePeriodDays.InputControlStyle = Krypton.Toolkit.InputControlStyle.Custom1;
            this.txtGracePeriodDays.Location = new System.Drawing.Point(3, 424);
            this.txtGracePeriodDays.Margin = new System.Windows.Forms.Padding(3, 4, 12, 4);
            this.txtGracePeriodDays.MaxLength = 10;
            this.txtGracePeriodDays.Name = "txtGracePeriodDays";
            this.txtGracePeriodDays.Size = new System.Drawing.Size(564, 36);
            this.txtGracePeriodDays.TabIndex = 7;
            // 
            // lblPenaltyRate
            // 
            this.lblPenaltyRate.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblPenaltyRate.Location = new System.Drawing.Point(582, 397);
            this.lblPenaltyRate.Name = "lblPenaltyRate";
            this.lblPenaltyRate.Size = new System.Drawing.Size(145, 20);
            this.lblPenaltyRate.TabIndex = 11;
            this.lblPenaltyRate.Values.Text = "Monthly penalty rate (%)";
            // 
            // txtPenaltyRate
            // 
            this.txtPenaltyRate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPenaltyRate.InputControlStyle = Krypton.Toolkit.InputControlStyle.Custom1;
            this.txtPenaltyRate.Location = new System.Drawing.Point(591, 424);
            this.txtPenaltyRate.Margin = new System.Windows.Forms.Padding(12, 4, 3, 4);
            this.txtPenaltyRate.MaxLength = 10;
            this.txtPenaltyRate.Name = "txtPenaltyRate";
            this.txtPenaltyRate.Size = new System.Drawing.Size(565, 36);
            this.txtPenaltyRate.TabIndex = 8;
            // 
            // lblCollateral
            // 
            this.lblCollateral.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.tableFields.SetColumnSpan(this.lblCollateral, 2);
            this.lblCollateral.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblCollateral.Location = new System.Drawing.Point(3, 473);
            this.lblCollateral.Name = "lblCollateral";
            this.lblCollateral.Size = new System.Drawing.Size(62, 20);
            this.lblCollateral.TabIndex = 12;
            this.lblCollateral.Values.Text = "Collateral";
            // 
            // chkRequiresCollateral
            // 
            this.chkRequiresCollateral.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.tableFields.SetColumnSpan(this.chkRequiresCollateral, 2);
            this.chkRequiresCollateral.Location = new System.Drawing.Point(3, 510);
            this.chkRequiresCollateral.Name = "chkRequiresCollateral";
            this.chkRequiresCollateral.Size = new System.Drawing.Size(123, 20);
            this.chkRequiresCollateral.TabIndex = 9;
            this.chkRequiresCollateral.Values.Text = "Requires collateral";
            // 
            // lblCollateralDescription
            // 
            this.lblCollateralDescription.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.tableFields.SetColumnSpan(this.lblCollateralDescription, 2);
            this.lblCollateralDescription.Location = new System.Drawing.Point(3, 541);
            this.lblCollateralDescription.Name = "lblCollateralDescription";
            this.lblCollateralDescription.Size = new System.Drawing.Size(126, 20);
            this.lblCollateralDescription.TabIndex = 13;
            this.lblCollateralDescription.Values.Text = "Collateral description";
            // 
            // txtCollateralDescription
            // 
            this.tableFields.SetColumnSpan(this.txtCollateralDescription, 2);
            this.txtCollateralDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCollateralDescription.InputControlStyle = Krypton.Toolkit.InputControlStyle.Custom1;
            this.txtCollateralDescription.Location = new System.Drawing.Point(3, 568);
            this.txtCollateralDescription.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtCollateralDescription.MaxLength = 255;
            this.txtCollateralDescription.Multiline = true;
            this.txtCollateralDescription.Name = "txtCollateralDescription";
            this.txtCollateralDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtCollateralDescription.Size = new System.Drawing.Size(1153, 82);
            this.txtCollateralDescription.TabIndex = 10;
            // 
            // tableActions
            // 
            this.tableActions.ColumnCount = 3;
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tableActions.Controls.Add(this.btnCancel, 1, 0);
            this.tableActions.Controls.Add(this.btnSave, 2, 0);
            this.tableActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableActions.Location = new System.Drawing.Point(0, 727);
            this.tableActions.Margin = new System.Windows.Forms.Padding(0);
            this.tableActions.Name = "tableActions";
            this.tableActions.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.tableActions.RowCount = 1;
            this.tableActions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableActions.Size = new System.Drawing.Size(1167, 58);
            this.tableActions.TabIndex = 1;
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.ButtonStyle = Krypton.Toolkit.ButtonStyle.Alternate;
            this.btnCancel.Location = new System.Drawing.Point(900, 10);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(114, 38);
            this.btnCancel.TabIndex = 11;
            this.btnCancel.Values.Text = "Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.Location = new System.Drawing.Point(1020, 10);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(144, 38);
            this.btnSave.TabIndex = 12;
            this.btnSave.Values.Text = "Save Product";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // ProductDetailsView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.Controls.Add(this.panelBackground);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "ProductDetailsView";
            this.Size = new System.Drawing.Size(1167, 785);
            ((System.ComponentModel.ISupportInitialize)(this.panelBackground)).EndInit();
            this.panelBackground.ResumeLayout(false);
            this.tableMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelFields)).EndInit();
            this.panelFields.ResumeLayout(false);
            this.panelFields.PerformLayout();
            this.tableFields.ResumeLayout(false);
            this.tableFields.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbInterestType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbInterestMethod)).EndInit();
            this.tableActions.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private KryptonPanel panelBackground;
        private KryptonTableLayoutPanel tableMain;
        private KryptonPanel panelFields;
        private KryptonTableLayoutPanel tableFields;

        private KryptonLabel lblBasicInformation;
        private KryptonLabel lblProductName;
        private KryptonLabel lblInterestRate;
        private KryptonLabel lblInterestType;
        private KryptonLabel lblInterestMethod;

        private AppTextBox txtProductName;
        private AppTextBox txtInterestRate;
        private AppComboBox cmbInterestType;
        private AppComboBox cmbInterestMethod;

        private KryptonLabel lblLoanLimits;
        private KryptonLabel lblMinimumAmount;
        private KryptonLabel lblMaximumAmount;
        private KryptonLabel lblServiceCharge;

        private AppTextBox txtMinimumAmount;
        private AppTextBox txtMaximumAmount;
        private AppTextBox txtServiceCharge;

        private KryptonLabel lblPenaltySettings;
        private KryptonLabel lblGracePeriod;
        private KryptonLabel lblPenaltyRate;

        private AppTextBox txtGracePeriodDays;
        private AppTextBox txtPenaltyRate;

        private KryptonLabel lblCollateral;
        private KryptonCheckBox chkRequiresCollateral;
        private KryptonLabel lblCollateralDescription;
        private KryptonTextBox txtCollateralDescription;

        private KryptonTableLayoutPanel tableActions;
        private KryptonButton btnCancel;
        private KryptonButton btnSave;
    }
}
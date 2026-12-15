
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;
using LendingSystem.Controls;
using LendingSystem.Theme;

namespace LendingSystem.Forms.LoanApplications.Views
{
    partial class LoanApplicationEntryView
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
            this.panelBackground = new Krypton.Toolkit.KryptonPanel();
            this.tableMain = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.panelScroll = new System.Windows.Forms.Panel();
            this.tableContent = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.panelBorrower = new Krypton.Toolkit.KryptonPanel();
            this.tableBorrower = new System.Windows.Forms.TableLayoutPanel();
            this.lblBorrowerSection = new Krypton.Toolkit.KryptonLabel();
            this.lblCustomer = new Krypton.Toolkit.KryptonLabel();
            this.cmbCustomer = new LendingSystem.Controls.AppComboBox();
            this.lblCoMaker = new Krypton.Toolkit.KryptonLabel();
            this.cmbCoMaker = new LendingSystem.Controls.AppComboBox();
            this.panelApplication = new Krypton.Toolkit.KryptonPanel();
            this.tableApplication = new System.Windows.Forms.TableLayoutPanel();
            this.lblApplicationSection = new Krypton.Toolkit.KryptonLabel();
            this.lblProduct = new Krypton.Toolkit.KryptonLabel();
            this.cmbLoanProduct = new LendingSystem.Controls.AppComboBox();
            this.lblTerm = new Krypton.Toolkit.KryptonLabel();
            this.cmbLoanProductTerm = new LendingSystem.Controls.AppComboBox();
            this.lblProductLimits = new Krypton.Toolkit.KryptonLabel();
            this.lblAmount = new Krypton.Toolkit.KryptonLabel();
            this.txtRequestedAmount = new LendingSystem.Controls.AppTextBox();
            this.lblReleaseDate = new Krypton.Toolkit.KryptonLabel();
            this.dtpDesiredReleaseDate = new LendingSystem.Controls.AppDateTimePicker();
            this.lblPurpose = new Krypton.Toolkit.KryptonLabel();
            this.txtLoanPurpose = new LendingSystem.Controls.AppTextBox();
            this.panelCollateral = new Krypton.Toolkit.KryptonPanel();
            this.tableCollateral = new System.Windows.Forms.TableLayoutPanel();
            this.lblCollateralSection = new Krypton.Toolkit.KryptonLabel();
            this.lblCollateralDescription = new Krypton.Toolkit.KryptonLabel();
            this.txtCollateralDescription = new LendingSystem.Controls.AppTextBox();
            this.lblCollateralValue = new Krypton.Toolkit.KryptonLabel();
            this.txtCollateralEstimatedValue = new LendingSystem.Controls.AppTextBox();
            this.lblCollateralOwner = new Krypton.Toolkit.KryptonLabel();
            this.txtCollateralOwner = new LendingSystem.Controls.AppTextBox();
            this.tableActions = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.btnClear = new Krypton.Toolkit.KryptonButton();
            this.lblSaveHint = new Krypton.Toolkit.KryptonLabel();
            this.btnCancel = new Krypton.Toolkit.KryptonButton();
            this.btnSave = new Krypton.Toolkit.KryptonButton();
            ((System.ComponentModel.ISupportInitialize)(this.panelBackground)).BeginInit();
            this.panelBackground.SuspendLayout();
            this.tableMain.SuspendLayout();
            this.panelScroll.SuspendLayout();
            this.tableContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelBorrower)).BeginInit();
            this.panelBorrower.SuspendLayout();
            this.tableBorrower.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbCustomer)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbCoMaker)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelApplication)).BeginInit();
            this.panelApplication.SuspendLayout();
            this.tableApplication.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbLoanProduct)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbLoanProductTerm)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelCollateral)).BeginInit();
            this.panelCollateral.SuspendLayout();
            this.tableCollateral.SuspendLayout();
            this.tableActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelBackground
            // 
            this.panelBackground.Controls.Add(this.tableMain);
            this.panelBackground.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBackground.Location = new System.Drawing.Point(0, 0);
            this.panelBackground.Name = "panelBackground";
            this.panelBackground.Padding = new System.Windows.Forms.Padding(8);
            this.panelBackground.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.panelBackground.Size = new System.Drawing.Size(924, 481);
            this.panelBackground.TabIndex = 0;
            // 
            // tableMain
            // 
            this.tableMain.ColumnCount = 1;
            this.tableMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableMain.Controls.Add(this.panelScroll, 0, 0);
            this.tableMain.Controls.Add(this.tableActions, 0, 1);
            this.tableMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableMain.Location = new System.Drawing.Point(8, 8);
            this.tableMain.Margin = new System.Windows.Forms.Padding(0);
            this.tableMain.Name = "tableMain";
            this.tableMain.RowCount = 2;
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.tableMain.Size = new System.Drawing.Size(908, 465);
            this.tableMain.TabIndex = 0;
            // 
            // panelScroll
            // 
            this.panelScroll.AutoScroll = true;
            this.panelScroll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(247)))), ((int)(((byte)(244)))));
            this.panelScroll.Controls.Add(this.tableContent);
            this.panelScroll.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelScroll.Location = new System.Drawing.Point(0, 0);
            this.panelScroll.Margin = new System.Windows.Forms.Padding(0);
            this.panelScroll.Name = "panelScroll";
            this.panelScroll.Size = new System.Drawing.Size(908, 413);
            this.panelScroll.TabIndex = 0;
            // 
            // tableContent
            // 
            this.tableContent.ColumnCount = 1;
            this.tableContent.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableContent.Controls.Add(this.panelBorrower, 0, 0);
            this.tableContent.Controls.Add(this.panelApplication, 0, 1);
            this.tableContent.Controls.Add(this.panelCollateral, 0, 2);
            this.tableContent.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableContent.Location = new System.Drawing.Point(0, 0);
            this.tableContent.Margin = new System.Windows.Forms.Padding(0);
            this.tableContent.Name = "tableContent";
            this.tableContent.RowCount = 3;
            this.tableContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tableContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 236F));
            this.tableContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 116F));
            this.tableContent.Size = new System.Drawing.Size(891, 452);
            this.tableContent.TabIndex = 0;
            // 
            // panelBorrower
            // 
            this.panelBorrower.Controls.Add(this.tableBorrower);
            this.panelBorrower.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBorrower.Location = new System.Drawing.Point(0, 0);
            this.panelBorrower.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.panelBorrower.Name = "panelBorrower";
            this.panelBorrower.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.panelBorrower.Size = new System.Drawing.Size(891, 92);
            this.panelBorrower.TabIndex = 0;
            // 
            // tableBorrower
            // 
            this.tableBorrower.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.tableBorrower.ColumnCount = 2;
            this.tableBorrower.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableBorrower.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableBorrower.Controls.Add(this.lblBorrowerSection, 0, 0);
            this.tableBorrower.Controls.Add(this.lblCustomer, 0, 1);
            this.tableBorrower.Controls.Add(this.cmbCustomer, 0, 2);
            this.tableBorrower.Controls.Add(this.lblCoMaker, 1, 1);
            this.tableBorrower.Controls.Add(this.cmbCoMaker, 1, 2);
            this.tableBorrower.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableBorrower.Location = new System.Drawing.Point(0, 0);
            this.tableBorrower.Margin = new System.Windows.Forms.Padding(0);
            this.tableBorrower.Name = "tableBorrower";
            this.tableBorrower.RowCount = 3;
            this.tableBorrower.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tableBorrower.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableBorrower.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tableBorrower.Size = new System.Drawing.Size(891, 92);
            this.tableBorrower.TabIndex = 0;
            // 
            // lblBorrowerSection
            // 
            this.lblBorrowerSection.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.tableBorrower.SetColumnSpan(this.lblBorrowerSection, 2);
            this.lblBorrowerSection.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblBorrowerSection.Location = new System.Drawing.Point(3, 3);
            this.lblBorrowerSection.Name = "lblBorrowerSection";
            this.lblBorrowerSection.Size = new System.Drawing.Size(127, 20);
            this.lblBorrowerSection.TabIndex = 0;
            this.lblBorrowerSection.Values.Text = "Borrower information";
            // 
            // lblCustomer
            // 
            this.lblCustomer.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblCustomer.Location = new System.Drawing.Point(3, 25);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(72, 20);
            this.lblCustomer.TabIndex = 1;
            this.lblCustomer.Values.Text = "Customer *";
            // 
            // cmbCustomer
            // 
            this.cmbCustomer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCustomer.InputControlStyle = Krypton.Toolkit.InputControlStyle.Custom1;
            this.cmbCustomer.Location = new System.Drawing.Point(3, 44);
            this.cmbCustomer.Margin = new System.Windows.Forms.Padding(3, 2, 10, 2);
            this.cmbCustomer.Name = "cmbCustomer";
            this.cmbCustomer.Size = new System.Drawing.Size(432, 46);
            this.cmbCustomer.TabIndex = 0;
            // 
            // lblCoMaker
            // 
            this.lblCoMaker.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblCoMaker.Location = new System.Drawing.Point(448, 25);
            this.lblCoMaker.Name = "lblCoMaker";
            this.lblCoMaker.Size = new System.Drawing.Size(120, 20);
            this.lblCoMaker.TabIndex = 2;
            this.lblCoMaker.Values.Text = "Co-maker (optional)";
            // 
            // cmbCoMaker
            // 
            this.cmbCoMaker.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbCoMaker.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCoMaker.InputControlStyle = Krypton.Toolkit.InputControlStyle.Custom1;
            this.cmbCoMaker.Location = new System.Drawing.Point(448, 44);
            this.cmbCoMaker.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbCoMaker.Name = "cmbCoMaker";
            this.cmbCoMaker.Size = new System.Drawing.Size(440, 46);
            this.cmbCoMaker.TabIndex = 1;
            // 
            // panelApplication
            // 
            this.panelApplication.Controls.Add(this.tableApplication);
            this.panelApplication.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelApplication.Location = new System.Drawing.Point(0, 100);
            this.panelApplication.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.panelApplication.Name = "panelApplication";
            this.panelApplication.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.panelApplication.Size = new System.Drawing.Size(891, 228);
            this.panelApplication.TabIndex = 1;
            // 
            // tableApplication
            // 
            this.tableApplication.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.tableApplication.ColumnCount = 2;
            this.tableApplication.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableApplication.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableApplication.Controls.Add(this.lblApplicationSection, 0, 0);
            this.tableApplication.Controls.Add(this.lblProduct, 0, 1);
            this.tableApplication.Controls.Add(this.cmbLoanProduct, 0, 2);
            this.tableApplication.Controls.Add(this.lblTerm, 1, 1);
            this.tableApplication.Controls.Add(this.cmbLoanProductTerm, 1, 2);
            this.tableApplication.Controls.Add(this.lblProductLimits, 0, 3);
            this.tableApplication.Controls.Add(this.lblAmount, 0, 4);
            this.tableApplication.Controls.Add(this.txtRequestedAmount, 0, 5);
            this.tableApplication.Controls.Add(this.lblReleaseDate, 1, 4);
            this.tableApplication.Controls.Add(this.dtpDesiredReleaseDate, 1, 5);
            this.tableApplication.Controls.Add(this.lblPurpose, 0, 6);
            this.tableApplication.Controls.Add(this.txtLoanPurpose, 0, 7);
            this.tableApplication.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableApplication.Location = new System.Drawing.Point(0, 0);
            this.tableApplication.Margin = new System.Windows.Forms.Padding(0);
            this.tableApplication.Name = "tableApplication";
            this.tableApplication.RowCount = 8;
            this.tableApplication.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tableApplication.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableApplication.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tableApplication.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tableApplication.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableApplication.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tableApplication.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableApplication.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableApplication.Size = new System.Drawing.Size(891, 228);
            this.tableApplication.TabIndex = 0;
            // 
            // lblApplicationSection
            // 
            this.lblApplicationSection.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.tableApplication.SetColumnSpan(this.lblApplicationSection, 2);
            this.lblApplicationSection.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblApplicationSection.Location = new System.Drawing.Point(3, 3);
            this.lblApplicationSection.Name = "lblApplicationSection";
            this.lblApplicationSection.Size = new System.Drawing.Size(76, 20);
            this.lblApplicationSection.TabIndex = 0;
            this.lblApplicationSection.Values.Text = "Loan details";
            // 
            // lblProduct
            // 
            this.lblProduct.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblProduct.Location = new System.Drawing.Point(3, 25);
            this.lblProduct.Name = "lblProduct";
            this.lblProduct.Size = new System.Drawing.Size(92, 20);
            this.lblProduct.TabIndex = 1;
            this.lblProduct.Values.Text = "Loan product *";
            // 
            // cmbLoanProduct
            // 
            this.cmbLoanProduct.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbLoanProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLoanProduct.InputControlStyle = Krypton.Toolkit.InputControlStyle.Custom1;
            this.cmbLoanProduct.Location = new System.Drawing.Point(3, 44);
            this.cmbLoanProduct.Margin = new System.Windows.Forms.Padding(3, 2, 10, 2);
            this.cmbLoanProduct.Name = "cmbLoanProduct";
            this.cmbLoanProduct.Size = new System.Drawing.Size(432, 30);
            this.cmbLoanProduct.TabIndex = 2;
            this.cmbLoanProduct.SelectedIndexChanged += new System.EventHandler(this.cmbLoanProduct_SelectedIndexChanged);
            // 
            // lblTerm
            // 
            this.lblTerm.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTerm.Location = new System.Drawing.Point(448, 25);
            this.lblTerm.Name = "lblTerm";
            this.lblTerm.Size = new System.Drawing.Size(74, 20);
            this.lblTerm.TabIndex = 3;
            this.lblTerm.Values.Text = "Loan term *";
            // 
            // cmbLoanProductTerm
            // 
            this.cmbLoanProductTerm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbLoanProductTerm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLoanProductTerm.InputControlStyle = Krypton.Toolkit.InputControlStyle.Custom1;
            this.cmbLoanProductTerm.Location = new System.Drawing.Point(448, 44);
            this.cmbLoanProductTerm.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbLoanProductTerm.Name = "cmbLoanProductTerm";
            this.cmbLoanProductTerm.Size = new System.Drawing.Size(440, 30);
            this.cmbLoanProductTerm.TabIndex = 3;
            // 
            // lblProductLimits
            // 
            this.lblProductLimits.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.tableApplication.SetColumnSpan(this.lblProductLimits, 2);
            this.lblProductLimits.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblProductLimits.Location = new System.Drawing.Point(3, 79);
            this.lblProductLimits.Name = "lblProductLimits";
            this.lblProductLimits.Size = new System.Drawing.Size(265, 20);
            this.lblProductLimits.TabIndex = 4;
            this.lblProductLimits.Values.Text = "Select a loan product to view its amount limits.";
            // 
            // lblAmount
            // 
            this.lblAmount.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblAmount.Location = new System.Drawing.Point(3, 101);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.Size = new System.Drawing.Size(141, 20);
            this.lblAmount.TabIndex = 5;
            this.lblAmount.Values.Text = "Requested amount (₱) *";
            // 
            // txtRequestedAmount
            // 
            this.txtRequestedAmount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtRequestedAmount.InputControlStyle = Krypton.Toolkit.InputControlStyle.Custom1;
            this.txtRequestedAmount.Location = new System.Drawing.Point(3, 120);
            this.txtRequestedAmount.Margin = new System.Windows.Forms.Padding(3, 2, 10, 2);
            this.txtRequestedAmount.Name = "txtRequestedAmount";
            this.txtRequestedAmount.Size = new System.Drawing.Size(432, 30);
            this.txtRequestedAmount.TabIndex = 4;
            // 
            // lblReleaseDate
            // 
            this.lblReleaseDate.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblReleaseDate.Location = new System.Drawing.Point(448, 101);
            this.lblReleaseDate.Name = "lblReleaseDate";
            this.lblReleaseDate.Size = new System.Drawing.Size(177, 20);
            this.lblReleaseDate.TabIndex = 6;
            this.lblReleaseDate.Values.Text = "Desired release date (optional)";
            // 
            // dtpDesiredReleaseDate
            // 
            this.dtpDesiredReleaseDate.Checked = false;
            this.dtpDesiredReleaseDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpDesiredReleaseDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDesiredReleaseDate.Location = new System.Drawing.Point(448, 120);
            this.dtpDesiredReleaseDate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtpDesiredReleaseDate.Name = "dtpDesiredReleaseDate";
            this.dtpDesiredReleaseDate.ShowCheckBox = true;
            this.dtpDesiredReleaseDate.Size = new System.Drawing.Size(440, 30);
            this.dtpDesiredReleaseDate.TabIndex = 5;
            // 
            // lblPurpose
            // 
            this.lblPurpose.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.tableApplication.SetColumnSpan(this.lblPurpose, 2);
            this.lblPurpose.Location = new System.Drawing.Point(3, 155);
            this.lblPurpose.Name = "lblPurpose";
            this.lblPurpose.Size = new System.Drawing.Size(85, 20);
            this.lblPurpose.TabIndex = 7;
            this.lblPurpose.Values.Text = "Loan purpose";
            // 
            // txtLoanPurpose
            // 
            this.tableApplication.SetColumnSpan(this.txtLoanPurpose, 2);
            this.txtLoanPurpose.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLoanPurpose.Location = new System.Drawing.Point(3, 174);
            this.txtLoanPurpose.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtLoanPurpose.Multiline = true;
            this.txtLoanPurpose.Name = "txtLoanPurpose";
            this.txtLoanPurpose.Size = new System.Drawing.Size(885, 52);
            this.txtLoanPurpose.TabIndex = 6;
            // 
            // panelCollateral
            // 
            this.panelCollateral.Controls.Add(this.tableCollateral);
            this.panelCollateral.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCollateral.Location = new System.Drawing.Point(0, 336);
            this.panelCollateral.Margin = new System.Windows.Forms.Padding(0);
            this.panelCollateral.Name = "panelCollateral";
            this.panelCollateral.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.panelCollateral.Size = new System.Drawing.Size(891, 116);
            this.panelCollateral.TabIndex = 2;
            this.panelCollateral.Paint += new System.Windows.Forms.PaintEventHandler(this.panelCollateral_Paint);
            // 
            // tableCollateral
            // 
            this.tableCollateral.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.tableCollateral.ColumnCount = 3;
            this.tableCollateral.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tableCollateral.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableCollateral.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableCollateral.Controls.Add(this.lblCollateralSection, 0, 0);
            this.tableCollateral.Controls.Add(this.lblCollateralDescription, 0, 1);
            this.tableCollateral.Controls.Add(this.txtCollateralDescription, 0, 2);
            this.tableCollateral.Controls.Add(this.lblCollateralValue, 1, 1);
            this.tableCollateral.Controls.Add(this.txtCollateralEstimatedValue, 1, 2);
            this.tableCollateral.Controls.Add(this.lblCollateralOwner, 2, 1);
            this.tableCollateral.Controls.Add(this.txtCollateralOwner, 2, 2);
            this.tableCollateral.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableCollateral.Location = new System.Drawing.Point(0, 0);
            this.tableCollateral.Margin = new System.Windows.Forms.Padding(0);
            this.tableCollateral.Name = "tableCollateral";
            this.tableCollateral.RowCount = 3;
            this.tableCollateral.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableCollateral.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableCollateral.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableCollateral.Size = new System.Drawing.Size(891, 116);
            this.tableCollateral.TabIndex = 0;
            // 
            // lblCollateralSection
            // 
            this.lblCollateralSection.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.tableCollateral.SetColumnSpan(this.lblCollateralSection, 3);
            this.lblCollateralSection.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblCollateralSection.Location = new System.Drawing.Point(3, 3);
            this.lblCollateralSection.Name = "lblCollateralSection";
            this.lblCollateralSection.Size = new System.Drawing.Size(185, 20);
            this.lblCollateralSection.TabIndex = 0;
            this.lblCollateralSection.Values.Text = "Collateral information (optional)";
            // 
            // lblCollateralDescription
            // 
            this.lblCollateralDescription.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblCollateralDescription.Location = new System.Drawing.Point(3, 27);
            this.lblCollateralDescription.Name = "lblCollateralDescription";
            this.lblCollateralDescription.Size = new System.Drawing.Size(126, 20);
            this.lblCollateralDescription.TabIndex = 1;
            this.lblCollateralDescription.Values.Text = "Collateral description";
            // 
            // txtCollateralDescription
            // 
            this.txtCollateralDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCollateralDescription.Location = new System.Drawing.Point(3, 46);
            this.txtCollateralDescription.Margin = new System.Windows.Forms.Padding(3, 2, 10, 2);
            this.txtCollateralDescription.Multiline = true;
            this.txtCollateralDescription.Name = "txtCollateralDescription";
            this.txtCollateralDescription.Size = new System.Drawing.Size(387, 68);
            this.txtCollateralDescription.TabIndex = 7;
            // 
            // lblCollateralValue
            // 
            this.lblCollateralValue.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblCollateralValue.Location = new System.Drawing.Point(403, 27);
            this.lblCollateralValue.Name = "lblCollateralValue";
            this.lblCollateralValue.Size = new System.Drawing.Size(114, 20);
            this.lblCollateralValue.TabIndex = 8;
            this.lblCollateralValue.Values.Text = "Estimated value (₱)";
            // 
            // txtCollateralEstimatedValue
            // 
            this.txtCollateralEstimatedValue.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCollateralEstimatedValue.InputControlStyle = Krypton.Toolkit.InputControlStyle.Custom1;
            this.txtCollateralEstimatedValue.Location = new System.Drawing.Point(403, 46);
            this.txtCollateralEstimatedValue.Margin = new System.Windows.Forms.Padding(3, 2, 10, 2);
            this.txtCollateralEstimatedValue.Name = "txtCollateralEstimatedValue";
            this.txtCollateralEstimatedValue.Size = new System.Drawing.Size(209, 34);
            this.txtCollateralEstimatedValue.TabIndex = 8;
            // 
            // lblCollateralOwner
            // 
            this.lblCollateralOwner.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblCollateralOwner.Location = new System.Drawing.Point(625, 27);
            this.lblCollateralOwner.Name = "lblCollateralOwner";
            this.lblCollateralOwner.Size = new System.Drawing.Size(99, 20);
            this.lblCollateralOwner.TabIndex = 9;
            this.lblCollateralOwner.Values.Text = "Collateral owner";
            // 
            // txtCollateralOwner
            // 
            this.txtCollateralOwner.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCollateralOwner.InputControlStyle = Krypton.Toolkit.InputControlStyle.Custom1;
            this.txtCollateralOwner.Location = new System.Drawing.Point(625, 46);
            this.txtCollateralOwner.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtCollateralOwner.Name = "txtCollateralOwner";
            this.txtCollateralOwner.Size = new System.Drawing.Size(263, 34);
            this.txtCollateralOwner.TabIndex = 9;
            // 
            // tableActions
            // 
            this.tableActions.ColumnCount = 4;
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 112F));
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 170F));
            this.tableActions.Controls.Add(this.btnClear, 0, 0);
            this.tableActions.Controls.Add(this.lblSaveHint, 1, 0);
            this.tableActions.Controls.Add(this.btnCancel, 2, 0);
            this.tableActions.Controls.Add(this.btnSave, 3, 0);
            this.tableActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableActions.Location = new System.Drawing.Point(0, 419);
            this.tableActions.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.tableActions.Name = "tableActions";
            this.tableActions.RowCount = 1;
            this.tableActions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableActions.Size = new System.Drawing.Size(908, 46);
            this.tableActions.TabIndex = 1;
            // 
            // btnClear
            // 
            this.btnClear.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClear.ButtonStyle = Krypton.Toolkit.ButtonStyle.Alternate;
            this.btnClear.Location = new System.Drawing.Point(3, 5);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(106, 36);
            this.btnClear.TabIndex = 10;
            this.btnClear.Values.Text = "Clear";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // lblSaveHint
            // 
            this.lblSaveHint.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblSaveHint.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblSaveHint.Location = new System.Drawing.Point(115, 13);
            this.lblSaveHint.Name = "lblSaveHint";
            this.lblSaveHint.Size = new System.Drawing.Size(225, 20);
            this.lblSaveHint.TabIndex = 11;
            this.lblSaveHint.Values.Text = "New applications are saved as Pending.";
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.ButtonStyle = Krypton.Toolkit.ButtonStyle.Alternate;
            this.btnCancel.Location = new System.Drawing.Point(621, 5);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(114, 36);
            this.btnCancel.TabIndex = 11;
            this.btnCancel.Values.Text = "Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.Location = new System.Drawing.Point(741, 5);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(164, 36);
            this.btnSave.TabIndex = 12;
            this.btnSave.Values.Text = "Save Application";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // LoanApplicationEntryView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(247)))), ((int)(((byte)(244)))));
            this.Controls.Add(this.panelBackground);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "LoanApplicationEntryView";
            this.Size = new System.Drawing.Size(924, 481);
            ((System.ComponentModel.ISupportInitialize)(this.panelBackground)).EndInit();
            this.panelBackground.ResumeLayout(false);
            this.tableMain.ResumeLayout(false);
            this.panelScroll.ResumeLayout(false);
            this.tableContent.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelBorrower)).EndInit();
            this.panelBorrower.ResumeLayout(false);
            this.tableBorrower.ResumeLayout(false);
            this.tableBorrower.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbCustomer)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbCoMaker)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelApplication)).EndInit();
            this.panelApplication.ResumeLayout(false);
            this.tableApplication.ResumeLayout(false);
            this.tableApplication.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbLoanProduct)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbLoanProductTerm)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelCollateral)).EndInit();
            this.panelCollateral.ResumeLayout(false);
            this.tableCollateral.ResumeLayout(false);
            this.tableCollateral.PerformLayout();
            this.tableActions.ResumeLayout(false);
            this.tableActions.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        // Main layout
        private KryptonPanel panelBackground;
        private KryptonTableLayoutPanel tableMain;
        private Panel panelScroll;
        private KryptonTableLayoutPanel tableContent;

        // Borrower information
        private KryptonPanel panelBorrower;
        private TableLayoutPanel tableBorrower;
        private KryptonLabel lblBorrowerSection;
        private KryptonLabel lblCustomer;
        private AppComboBox cmbCustomer;
        private KryptonLabel lblCoMaker;
        private AppComboBox cmbCoMaker;

        // Loan details
        private KryptonPanel panelApplication;
        private TableLayoutPanel tableApplication;
        private KryptonLabel lblApplicationSection;
        private KryptonLabel lblProduct;
        private AppComboBox cmbLoanProduct;
        private KryptonLabel lblTerm;
        private AppComboBox cmbLoanProductTerm;
        private KryptonLabel lblProductLimits;
        private KryptonLabel lblAmount;
        private AppTextBox txtRequestedAmount;
        private KryptonLabel lblReleaseDate;
        private LendingSystem.Controls.AppDateTimePicker dtpDesiredReleaseDate;
        private KryptonLabel lblPurpose;
        private AppTextBox txtLoanPurpose;

        // Collateral information
        private KryptonPanel panelCollateral;
        private TableLayoutPanel tableCollateral;
        private KryptonLabel lblCollateralSection;
        private KryptonLabel lblCollateralDescription;
        private AppTextBox txtCollateralDescription;
        private KryptonLabel lblCollateralValue;
        private AppTextBox txtCollateralEstimatedValue;
        private KryptonLabel lblCollateralOwner;
        private AppTextBox txtCollateralOwner;

        // Actions
        private KryptonTableLayoutPanel tableActions;
        private KryptonLabel lblSaveHint;
        private KryptonButton btnClear;
        private KryptonButton btnCancel;
        private KryptonButton btnSave;
    }
}

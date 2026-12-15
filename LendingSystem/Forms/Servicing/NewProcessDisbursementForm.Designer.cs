
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;
using LendingSystem.Controls;
using LendingSystem.Theme;

namespace LendingSystem.Forms
{
    partial class NewProcessDisbursementForm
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
            this.panelBackground = new Panel();
            this.tableMain = new TableLayoutPanel();

            // Header
            this.tableHeader = new TableLayoutPanel();
            this.btnBack = new KryptonButton();
            this.lblTitle = new KryptonLabel();
            this.lblLoanDescription = new KryptonLabel();
            this.lblLoanStatus = new KryptonLabel();

            // Summary cards
            this.tableSummary = new TableLayoutPanel();

            this.cardPrincipal = new KryptonPanel();
            this.cardTotalPayable = new KryptonPanel();
            this.cardNetRelease = new KryptonPanel();

            this.lblPrincipalTitle = new KryptonLabel();
            this.lblTotalPayableTitle = new KryptonLabel();
            this.lblNetReleaseTitle = new KryptonLabel();

            this.lblPrincipal = new KryptonLabel();
            this.lblTotalPayable = new KryptonLabel();
            this.lblNetRelease = new KryptonLabel();

            // Borrower information
            this.tableBorrower = new TableLayoutPanel();
            this.lblBorrowerTitle = new KryptonLabel();

            this.lblCustomerFullName = new KryptonLabel();
            this.lblCustomerContactNumber = new KryptonLabel();

            this.txtCustomerFullName = new AppTextBox();
            this.txtCustomerContactNumber = new AppTextBox();

            // Loan terms
            this.tableLoanTerms = new TableLayoutPanel();
            this.lblLoanTermsTitle = new KryptonLabel();

            this.lblLoanProduct = new KryptonLabel();
            this.lblTermMonths = new KryptonLabel();
            this.lblInterestRate = new KryptonLabel();
            this.lblInterestType = new KryptonLabel();
            this.lblInterestMethod = new KryptonLabel();
            this.lblRepaymentFrequency = new KryptonLabel();

            this.txtLoanProduct = new AppTextBox();
            this.txtTermMonths = new AppTextBox();
            this.txtInterestRate = new AppTextBox();
            this.txtInterestType = new AppTextBox();
            this.txtInterestMethod = new AppTextBox();
            this.txtRepaymentFrequency = new AppTextBox();

            // Financial breakdown
            this.tableFinancial = new TableLayoutPanel();
            this.lblFinancialTitle = new KryptonLabel();

            this.lblLoanAmount = new KryptonLabel();
            this.lblTotalInterest = new KryptonLabel();
            this.lblServiceCharge = new KryptonLabel();
            this.lblTotalPayableField = new KryptonLabel();

            this.txtLoanAmount = new AppTextBox();
            this.txtTotalInterest = new AppTextBox();
            this.txtServiceCharge = new AppTextBox();
            this.txtTotalPayable = new AppTextBox();

            // Disbursement details
            this.tableDisbursement = new TableLayoutPanel();
            this.lblDisbursementTitle = new KryptonLabel();

            this.lblDisbursementDate = new KryptonLabel();
            this.lblReleaseMethod = new KryptonLabel();
            this.lblTransactionReference = new KryptonLabel();
            this.lblReleasedBy = new KryptonLabel();
            this.lblRemarks = new KryptonLabel();

            this.dtpDisbursementDate = new LendingSystem.Controls.AppDateTimePicker();
            this.cmbReleaseMethod = new AppComboBox();
            this.txtTransactionReference = new AppTextBox();
            this.txtReleasedBy = new AppTextBox();
            this.txtRemarks = new AppTextBox();

            // Repayment information
            this.tableRepayment = new TableLayoutPanel();
            this.lblRepaymentTitle = new KryptonLabel();

            this.lblMonthlyAmortization = new KryptonLabel();
            this.lblFirstPaymentDate = new KryptonLabel();

            this.txtMonthlyAmortization = new AppTextBox();
            this.txtFirstPaymentDate = new AppTextBox();

            this.btnPreviewSchedule = new KryptonButton();

            // Verification
            this.tableVerification = new TableLayoutPanel();

            this.lblVerificationTitle = new KryptonLabel();
            this.lblApprovalCheck = new KryptonLabel();
            this.lblDocumentsCheck = new KryptonLabel();
            this.lblConditionsCheck = new KryptonLabel();
            this.lblDisbursementCheck = new KryptonLabel();

            // Footer actions
            this.tableActions = new TableLayoutPanel();

            this.btnCancel = new KryptonButton();
            this.btnConfirmDisbursement = new KryptonButton();

            ((ISupportInitialize)this.cmbReleaseMethod).BeginInit();

            this.panelBackground.SuspendLayout();
            this.tableMain.SuspendLayout();
            this.tableHeader.SuspendLayout();
            this.tableSummary.SuspendLayout();

            this.cardPrincipal.SuspendLayout();
            this.cardTotalPayable.SuspendLayout();
            this.cardNetRelease.SuspendLayout();

            this.tableBorrower.SuspendLayout();
            this.tableLoanTerms.SuspendLayout();
            this.tableFinancial.SuspendLayout();
            this.tableDisbursement.SuspendLayout();
            this.tableRepayment.SuspendLayout();
            this.tableVerification.SuspendLayout();
            this.tableActions.SuspendLayout();

            this.SuspendLayout();

            //
            // panelBackground
            //
            this.panelBackground.AutoScroll = true;
            this.panelBackground.BackColor = ThemeColors.Background;
            this.panelBackground.Dock = DockStyle.Fill;
            this.panelBackground.Padding = new Padding(24);
            this.panelBackground.Name = "panelBackground";
            this.panelBackground.Controls.Add(this.tableMain);

            //
            // tableMain
            //
            this.tableMain.ColumnCount = 1;

            this.tableMain.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.tableMain.RowCount = 9;

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 108F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 112F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 140F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 280F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 280F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 334F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 190F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 186F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 58F));

            this.tableMain.Dock = DockStyle.Top;
            this.tableMain.Height = 1688;
            this.tableMain.Margin = new Padding(0);
            this.tableMain.Name = "tableMain";

            this.tableMain.Controls.Add(this.tableHeader, 0, 0);
            this.tableMain.Controls.Add(this.tableSummary, 0, 1);
            this.tableMain.Controls.Add(this.tableBorrower, 0, 2);
            this.tableMain.Controls.Add(this.tableLoanTerms, 0, 3);
            this.tableMain.Controls.Add(this.tableFinancial, 0, 4);
            this.tableMain.Controls.Add(this.tableDisbursement, 0, 5);
            this.tableMain.Controls.Add(this.tableRepayment, 0, 6);
            this.tableMain.Controls.Add(this.tableVerification, 0, 7);
            this.tableMain.Controls.Add(this.tableActions, 0, 8);

            //
            // tableHeader
            //
            this.tableHeader.ColumnCount = 2;

            this.tableHeader.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 70F));

            this.tableHeader.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 30F));

            this.tableHeader.RowCount = 3;

            this.tableHeader.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 34F));

            this.tableHeader.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 42F));

            this.tableHeader.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableHeader.Dock = DockStyle.Fill;
            this.tableHeader.Margin = new Padding(0, 0, 0, 8);
            this.tableHeader.Name = "tableHeader";

            //
            // btnBack
            //
            this.btnBack.Anchor = AnchorStyles.Left;
            this.btnBack.ButtonStyle = ButtonStyle.LowProfile;
            this.btnBack.Size = new Size(230, 28);
            this.btnBack.Margin = new Padding(0);
            this.btnBack.Name = "btnBack";
            this.btnBack.Values.Text = "← Back to Loan Disbursement";
            this.btnBack.TabIndex = 0;

            //
            // lblTitle
            //
            this.lblTitle.LabelStyle = LabelStyle.TitlePanel;
            this.lblTitle.Dock = DockStyle.Fill;
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Values.Text = "Process Disbursement";

            //
            // lblLoanDescription
            //
            this.lblLoanDescription.LabelStyle = LabelStyle.Custom2;
            this.lblLoanDescription.Dock = DockStyle.Fill;
            this.lblLoanDescription.Name = "lblLoanDescription";
            this.lblLoanDescription.Values.Text =
                "Loan #— · Borrower name";

            //
            // lblLoanStatus
            //
            this.lblLoanStatus.LabelStyle = LabelStyle.Custom1;
            this.lblLoanStatus.Anchor = AnchorStyles.Right;

            this.lblLoanStatus.StateCommon.ShortText.Color1 =
                ThemeColors.TextSecondary;

            this.lblLoanStatus.Name = "lblLoanStatus";
            this.lblLoanStatus.Values.Text = "Status not loaded";

            this.tableHeader.Controls.Add(this.btnBack, 0, 0);
            this.tableHeader.SetColumnSpan(this.btnBack, 2);

            this.tableHeader.Controls.Add(this.lblTitle, 0, 1);
            this.tableHeader.Controls.Add(this.lblLoanDescription, 0, 2);

            this.tableHeader.Controls.Add(this.lblLoanStatus, 1, 1);
            this.tableHeader.SetRowSpan(this.lblLoanStatus, 2);

            //
            // tableSummary
            //
            this.tableSummary.ColumnCount = 3;

            this.tableSummary.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 33.33F));

            this.tableSummary.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 33.33F));

            this.tableSummary.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 33.34F));

            this.tableSummary.RowCount = 1;

            this.tableSummary.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableSummary.Dock = DockStyle.Fill;
            this.tableSummary.Margin = new Padding(0, 0, 0, 12);
            this.tableSummary.Name = "tableSummary";

            //
            // cardPrincipal
            //
            this.cardPrincipal.Dock = DockStyle.Fill;

            this.cardPrincipal.PanelBackStyle =
                PaletteBackStyle.PanelAlternate;

            this.cardPrincipal.Margin = new Padding(0, 0, 8, 0);
            this.cardPrincipal.Name = "cardPrincipal";

            this.lblPrincipalTitle.LabelStyle = LabelStyle.Custom2;
            this.lblPrincipalTitle.Location = new Point(16, 14);
            this.lblPrincipalTitle.Name = "lblPrincipalTitle";
            this.lblPrincipalTitle.Values.Text = "Loan principal";

            this.lblPrincipal.LabelStyle = LabelStyle.BoldPanel;
            this.lblPrincipal.Location = new Point(16, 40);
            this.lblPrincipal.Name = "lblPrincipal";
            this.lblPrincipal.Values.Text = "—";

            this.cardPrincipal.Controls.Add(this.lblPrincipalTitle);
            this.cardPrincipal.Controls.Add(this.lblPrincipal);

            //
            // cardTotalPayable
            //
            this.cardTotalPayable.Dock = DockStyle.Fill;

            this.cardTotalPayable.PanelBackStyle =
                PaletteBackStyle.PanelAlternate;

            this.cardTotalPayable.Margin = new Padding(4, 0, 4, 0);
            this.cardTotalPayable.Name = "cardTotalPayable";

            this.lblTotalPayableTitle.LabelStyle = LabelStyle.Custom2;
            this.lblTotalPayableTitle.Location = new Point(16, 14);
            this.lblTotalPayableTitle.Name = "lblTotalPayableTitle";
            this.lblTotalPayableTitle.Values.Text = "Total payable";

            this.lblTotalPayable.LabelStyle = LabelStyle.BoldPanel;
            this.lblTotalPayable.Location = new Point(16, 40);
            this.lblTotalPayable.Name = "lblTotalPayable";
            this.lblTotalPayable.Values.Text = "—";

            this.cardTotalPayable.Controls.Add(this.lblTotalPayableTitle);
            this.cardTotalPayable.Controls.Add(this.lblTotalPayable);

            //
            // cardNetRelease
            //
            this.cardNetRelease.Dock = DockStyle.Fill;

            this.cardNetRelease.PanelBackStyle =
                PaletteBackStyle.PanelAlternate;

            this.cardNetRelease.Margin = new Padding(8, 0, 0, 0);
            this.cardNetRelease.Name = "cardNetRelease";

            this.lblNetReleaseTitle.LabelStyle = LabelStyle.Custom2;
            this.lblNetReleaseTitle.Location = new Point(16, 14);
            this.lblNetReleaseTitle.Name = "lblNetReleaseTitle";
            this.lblNetReleaseTitle.Values.Text = "Net amount to release";

            this.lblNetRelease.LabelStyle = LabelStyle.BoldPanel;
            this.lblNetRelease.Location = new Point(16, 40);
            this.lblNetRelease.Name = "lblNetRelease";
            this.lblNetRelease.Values.Text = "—";

            this.lblNetRelease.StateCommon.ShortText.Color1 =
                ThemeColors.Primary;

            this.cardNetRelease.Controls.Add(this.lblNetReleaseTitle);
            this.cardNetRelease.Controls.Add(this.lblNetRelease);

            this.tableSummary.Controls.Add(this.cardPrincipal, 0, 0);
            this.tableSummary.Controls.Add(this.cardTotalPayable, 1, 0);
            this.tableSummary.Controls.Add(this.cardNetRelease, 2, 0);

            //
            // tableBorrower
            //
            this.tableBorrower.BackColor = ThemeColors.Surface;
            this.tableBorrower.ColumnCount = 2;

            this.tableBorrower.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            this.tableBorrower.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            this.tableBorrower.RowCount = 3;

            this.tableBorrower.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 36F));

            this.tableBorrower.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F));

            this.tableBorrower.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableBorrower.Dock = DockStyle.Fill;
            this.tableBorrower.Padding = new Padding(16, 12, 16, 12);
            this.tableBorrower.Margin = new Padding(0, 0, 0, 12);
            this.tableBorrower.Name = "tableBorrower";

            //
            // Borrower heading
            //
            this.lblBorrowerTitle.LabelStyle = LabelStyle.Custom1;
            this.lblBorrowerTitle.Dock = DockStyle.Fill;
            this.lblBorrowerTitle.Name = "lblBorrowerTitle";
            this.lblBorrowerTitle.Values.Text = "Borrower information";

            //
            // Customer full name
            //
            this.lblCustomerFullName.LabelStyle = LabelStyle.Custom2;
            this.lblCustomerFullName.Dock = DockStyle.Fill;
            this.lblCustomerFullName.Name = "lblCustomerFullName";
            this.lblCustomerFullName.Values.Text = "Customer name";

            this.txtCustomerFullName.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.txtCustomerFullName.InputControlStyle =
                InputControlStyle.Custom1;

            this.txtCustomerFullName.ReadOnly = true;
            this.txtCustomerFullName.Name = "txtCustomerFullName";

            //
            // Customer contact number
            //
            this.lblCustomerContactNumber.LabelStyle = LabelStyle.Custom2;
            this.lblCustomerContactNumber.Dock = DockStyle.Fill;

            this.lblCustomerContactNumber.Name =
                "lblCustomerContactNumber";

            this.lblCustomerContactNumber.Values.Text =
                "Contact number";

            this.txtCustomerContactNumber.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.txtCustomerContactNumber.InputControlStyle =
                InputControlStyle.Custom1;

            this.txtCustomerContactNumber.ReadOnly = true;
            this.txtCustomerContactNumber.Name = "txtCustomerContactNumber";

            this.tableBorrower.Controls.Add(this.lblBorrowerTitle, 0, 0);
            this.tableBorrower.SetColumnSpan(this.lblBorrowerTitle, 2);

            this.tableBorrower.Controls.Add(this.lblCustomerFullName, 0, 1);
            this.tableBorrower.Controls.Add(this.txtCustomerFullName, 0, 2);

            this.tableBorrower.Controls.Add(this.lblCustomerContactNumber, 1, 1);
            this.tableBorrower.Controls.Add(this.txtCustomerContactNumber, 1, 2);

            //
            // tableLoanTerms
            //
            this.tableLoanTerms.BackColor = ThemeColors.Surface;
            this.tableLoanTerms.ColumnCount = 2;

            this.tableLoanTerms.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            this.tableLoanTerms.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            this.tableLoanTerms.RowCount = 7;

            this.tableLoanTerms.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 36F));

            this.tableLoanTerms.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F));

            this.tableLoanTerms.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 44F));

            this.tableLoanTerms.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F));

            this.tableLoanTerms.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 44F));

            this.tableLoanTerms.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F));

            this.tableLoanTerms.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableLoanTerms.Dock = DockStyle.Fill;
            this.tableLoanTerms.Padding = new Padding(16, 12, 16, 12);
            this.tableLoanTerms.Margin = new Padding(0, 0, 0, 12);
            this.tableLoanTerms.Name = "tableLoanTerms";

            //
            // Loan terms heading
            //
            this.lblLoanTermsTitle.LabelStyle = LabelStyle.Custom1;
            this.lblLoanTermsTitle.Dock = DockStyle.Fill;
            this.lblLoanTermsTitle.Name = "lblLoanTermsTitle";
            this.lblLoanTermsTitle.Values.Text = "Loan terms";

            //
            // Loan product
            //
            this.lblLoanProduct.LabelStyle = LabelStyle.Custom2;
            this.lblLoanProduct.Dock = DockStyle.Fill;
            this.lblLoanProduct.Name = "lblLoanProduct";
            this.lblLoanProduct.Values.Text = "Loan product";

            this.txtLoanProduct.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.txtLoanProduct.InputControlStyle =
                InputControlStyle.Custom1;

            this.txtLoanProduct.ReadOnly = true;
            this.txtLoanProduct.Name = "txtLoanProduct";

            //
            // Loan term
            //
            this.lblTermMonths.LabelStyle = LabelStyle.Custom2;
            this.lblTermMonths.Dock = DockStyle.Fill;
            this.lblTermMonths.Name = "lblTermMonths";
            this.lblTermMonths.Values.Text = "Loan term";

            this.txtTermMonths.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.txtTermMonths.InputControlStyle =
                InputControlStyle.Custom1;

            this.txtTermMonths.ReadOnly = true;
            this.txtTermMonths.Name = "txtTermMonths";

            //
            // Interest rate
            //
            this.lblInterestRate.LabelStyle = LabelStyle.Custom2;
            this.lblInterestRate.Dock = DockStyle.Fill;
            this.lblInterestRate.Name = "lblInterestRate";
            this.lblInterestRate.Values.Text = "Interest rate";

            this.txtInterestRate.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.txtInterestRate.InputControlStyle =
                InputControlStyle.Custom1;

            this.txtInterestRate.ReadOnly = true;
            this.txtInterestRate.Name = "txtInterestRate";

            //
            // Interest type
            //
            this.lblInterestType.LabelStyle = LabelStyle.Custom2;
            this.lblInterestType.Dock = DockStyle.Fill;
            this.lblInterestType.Name = "lblInterestType";
            this.lblInterestType.Values.Text = "Interest type";

            this.txtInterestType.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.txtInterestType.InputControlStyle =
                InputControlStyle.Custom1;

            this.txtInterestType.ReadOnly = true;
            this.txtInterestType.Name = "txtInterestType";

            //
            // Interest method
            //
            this.lblInterestMethod.LabelStyle = LabelStyle.Custom2;
            this.lblInterestMethod.Dock = DockStyle.Fill;
            this.lblInterestMethod.Name = "lblInterestMethod";
            this.lblInterestMethod.Values.Text = "Interest method";

            this.txtInterestMethod.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.txtInterestMethod.InputControlStyle =
                InputControlStyle.Custom1;

            this.txtInterestMethod.ReadOnly = true;
            this.txtInterestMethod.Name = "txtInterestMethod";

            //
            // Repayment frequency
            //
            this.lblRepaymentFrequency.LabelStyle = LabelStyle.Custom2;
            this.lblRepaymentFrequency.Dock = DockStyle.Fill;
            this.lblRepaymentFrequency.Name = "lblRepaymentFrequency";
            this.lblRepaymentFrequency.Values.Text = "Repayment frequency";

            this.txtRepaymentFrequency.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.txtRepaymentFrequency.InputControlStyle =
                InputControlStyle.Custom1;

            this.txtRepaymentFrequency.ReadOnly = true;
            this.txtRepaymentFrequency.Name = "txtRepaymentFrequency";

            this.tableLoanTerms.Controls.Add(this.lblLoanTermsTitle, 0, 0);
            this.tableLoanTerms.SetColumnSpan(this.lblLoanTermsTitle, 2);

            this.tableLoanTerms.Controls.Add(this.lblLoanProduct, 0, 1);
            this.tableLoanTerms.Controls.Add(this.txtLoanProduct, 0, 2);

            this.tableLoanTerms.Controls.Add(this.lblTermMonths, 1, 1);
            this.tableLoanTerms.Controls.Add(this.txtTermMonths, 1, 2);

            this.tableLoanTerms.Controls.Add(this.lblInterestRate, 0, 3);
            this.tableLoanTerms.Controls.Add(this.txtInterestRate, 0, 4);

            this.tableLoanTerms.Controls.Add(this.lblInterestType, 1, 3);
            this.tableLoanTerms.Controls.Add(this.txtInterestType, 1, 4);

            this.tableLoanTerms.Controls.Add(this.lblInterestMethod, 0, 5);
            this.tableLoanTerms.Controls.Add(this.txtInterestMethod, 0, 6);

            this.tableLoanTerms.Controls.Add(this.lblRepaymentFrequency, 1, 5);
            this.tableLoanTerms.Controls.Add(this.txtRepaymentFrequency, 1, 6);

            //
            // tableFinancial
            //
            this.tableFinancial.BackColor = ThemeColors.Surface;
            this.tableFinancial.ColumnCount = 2;

            this.tableFinancial.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 60F));

            this.tableFinancial.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 40F));

            this.tableFinancial.RowCount = 5;

            this.tableFinancial.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 36F));

            this.tableFinancial.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 40F));

            this.tableFinancial.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 40F));

            this.tableFinancial.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 40F));

            this.tableFinancial.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableFinancial.Dock = DockStyle.Fill;
            this.tableFinancial.Padding = new Padding(16, 12, 16, 12);
            this.tableFinancial.Margin = new Padding(0, 0, 0, 12);
            this.tableFinancial.Name = "tableFinancial";

            //
            // Financial heading
            //
            this.lblFinancialTitle.LabelStyle = LabelStyle.Custom1;
            this.lblFinancialTitle.Dock = DockStyle.Fill;
            this.lblFinancialTitle.Name = "lblFinancialTitle";
            this.lblFinancialTitle.Values.Text = "Financial breakdown";

            //
            // Loan amount
            //
            this.lblLoanAmount.Anchor = AnchorStyles.Left;
            this.lblLoanAmount.Name = "lblLoanAmount";
            this.lblLoanAmount.Values.Text = "Loan amount";

            this.txtLoanAmount.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.txtLoanAmount.InputControlStyle =
                InputControlStyle.Custom1;

            this.txtLoanAmount.ReadOnly = true;
            this.txtLoanAmount.TextAlign = HorizontalAlignment.Right;
            this.txtLoanAmount.Name = "txtLoanAmount";

            //
            // Total interest
            //
            this.lblTotalInterest.Anchor = AnchorStyles.Left;
            this.lblTotalInterest.Name = "lblTotalInterest";
            this.lblTotalInterest.Values.Text = "Total interest";

            this.txtTotalInterest.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.txtTotalInterest.InputControlStyle =
                InputControlStyle.Custom1;

            this.txtTotalInterest.ReadOnly = true;
            this.txtTotalInterest.TextAlign = HorizontalAlignment.Right;
            this.txtTotalInterest.Name = "txtTotalInterest";

            //
            // Service charge
            //
            this.lblServiceCharge.Anchor = AnchorStyles.Left;
            this.lblServiceCharge.Name = "lblServiceCharge";
            this.lblServiceCharge.Values.Text = "Service charge";

            this.txtServiceCharge.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.txtServiceCharge.InputControlStyle =
                InputControlStyle.Custom1;

            this.txtServiceCharge.ReadOnly = true;
            this.txtServiceCharge.TextAlign = HorizontalAlignment.Right;
            this.txtServiceCharge.Name = "txtServiceCharge";

            //
            // Total payable
            //
            this.lblTotalPayableField.Anchor = AnchorStyles.Left;
            this.lblTotalPayableField.LabelStyle = LabelStyle.Custom1;
            this.lblTotalPayableField.Name = "lblTotalPayableField";
            this.lblTotalPayableField.Values.Text = "Total payable";

            this.txtTotalPayable.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.txtTotalPayable.InputControlStyle =
                InputControlStyle.Custom1;

            this.txtTotalPayable.ReadOnly = true;
            this.txtTotalPayable.TextAlign = HorizontalAlignment.Right;
            this.txtTotalPayable.Name = "txtTotalPayable";

            this.tableFinancial.Controls.Add(this.lblFinancialTitle, 0, 0);
            this.tableFinancial.SetColumnSpan(this.lblFinancialTitle, 2);

            this.tableFinancial.Controls.Add(this.lblLoanAmount, 0, 1);
            this.tableFinancial.Controls.Add(this.txtLoanAmount, 1, 1);

            this.tableFinancial.Controls.Add(this.lblTotalInterest, 0, 2);
            this.tableFinancial.Controls.Add(this.txtTotalInterest, 1, 2);

            this.tableFinancial.Controls.Add(this.lblServiceCharge, 0, 3);
            this.tableFinancial.Controls.Add(this.txtServiceCharge, 1, 3);

            this.tableFinancial.Controls.Add(this.lblTotalPayableField, 0, 4);
            this.tableFinancial.Controls.Add(this.txtTotalPayable, 1, 4);

            //
            // tableDisbursement
            //
            this.tableDisbursement.BackColor = ThemeColors.Surface;
            this.tableDisbursement.ColumnCount = 2;

            this.tableDisbursement.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            this.tableDisbursement.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            this.tableDisbursement.RowCount = 7;

            this.tableDisbursement.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 36F));

            this.tableDisbursement.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F));

            this.tableDisbursement.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 44F));

            this.tableDisbursement.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F));

            this.tableDisbursement.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 44F));

            this.tableDisbursement.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 28F));

            this.tableDisbursement.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableDisbursement.Dock = DockStyle.Fill;
            this.tableDisbursement.Padding = new Padding(16, 12, 16, 12);
            this.tableDisbursement.Margin = new Padding(0, 0, 0, 12);
            this.tableDisbursement.Name = "tableDisbursement";

            //
            // Disbursement heading
            //
            this.lblDisbursementTitle.LabelStyle = LabelStyle.Custom1;
            this.lblDisbursementTitle.Dock = DockStyle.Fill;
            this.lblDisbursementTitle.Name = "lblDisbursementTitle";
            this.lblDisbursementTitle.Values.Text = "Disbursement details";

            //
            // Disbursement date
            //
            this.lblDisbursementDate.LabelStyle = LabelStyle.Custom2;
            this.lblDisbursementDate.Dock = DockStyle.Fill;
            this.lblDisbursementDate.Name = "lblDisbursementDate";
            this.lblDisbursementDate.Values.Text = "Disbursement date";

            this.dtpDisbursementDate.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.dtpDisbursementDate.Format =
                DateTimePickerFormat.Custom;

            this.dtpDisbursementDate.CustomFormat = "MMM dd, yyyy";
            this.dtpDisbursementDate.ShowCheckBox = true;
            this.dtpDisbursementDate.Checked = false;
            this.dtpDisbursementDate.Enabled = false;
            this.dtpDisbursementDate.Name = "dtpDisbursementDate";
            this.dtpDisbursementDate.TabIndex = 1;

            //
            // Release method
            //
            this.lblReleaseMethod.LabelStyle = LabelStyle.Custom2;
            this.lblReleaseMethod.Dock = DockStyle.Fill;
            this.lblReleaseMethod.Name = "lblReleaseMethod";
            this.lblReleaseMethod.Values.Text = "Release method";

            this.cmbReleaseMethod.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.cmbReleaseMethod.InputControlStyle =
                InputControlStyle.Custom1;

            this.cmbReleaseMethod.DropDownStyle =
                ComboBoxStyle.DropDownList;

            this.cmbReleaseMethod.Enabled = true;
            this.cmbReleaseMethod.Name = "cmbReleaseMethod";
            this.cmbReleaseMethod.TabIndex = 2;

            //
            // Transaction reference
            //
            this.lblTransactionReference.LabelStyle = LabelStyle.Custom2;
            this.lblTransactionReference.Dock = DockStyle.Fill;
            this.lblTransactionReference.Name = "lblTransactionReference";
            this.lblTransactionReference.Values.Text = "Transaction reference (optional)";

            this.txtTransactionReference.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.txtTransactionReference.InputControlStyle =
                InputControlStyle.Custom1;

            this.txtTransactionReference.MaxLength = 100;
            this.txtTransactionReference.Name = "txtTransactionReference";
            this.txtTransactionReference.TabIndex = 3;

            //
            // Released by
            //
            this.lblReleasedBy.LabelStyle = LabelStyle.Custom2;
            this.lblReleasedBy.Dock = DockStyle.Fill;
            this.lblReleasedBy.Name = "lblReleasedBy";
            this.lblReleasedBy.Values.Text = "Released by";

            this.txtReleasedBy.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.txtReleasedBy.InputControlStyle =
                InputControlStyle.Custom1;

            this.txtReleasedBy.ReadOnly = true;
            this.txtReleasedBy.Name = "txtReleasedBy";

            //
            // Remarks
            //
            this.lblRemarks.LabelStyle = LabelStyle.Custom2;
            this.lblRemarks.Dock = DockStyle.Fill;
            this.lblRemarks.Name = "lblRemarks";
            this.lblRemarks.Values.Text = "Disbursement remarks (optional)";

            this.txtRemarks.Dock = DockStyle.Fill;
            this.txtRemarks.Multiline = true;
            this.txtRemarks.WordWrap = true;
            this.txtRemarks.ScrollBars = ScrollBars.Vertical;

            this.txtRemarks.InputControlStyle =
                InputControlStyle.Custom1;

            this.txtRemarks.MaxLength = 500;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.TabIndex = 4;

            this.tableDisbursement.Controls.Add(this.lblDisbursementTitle, 0, 0);
            this.tableDisbursement.SetColumnSpan(this.lblDisbursementTitle, 2);

            this.tableDisbursement.Controls.Add(this.lblDisbursementDate, 0, 1);
            this.tableDisbursement.Controls.Add(this.dtpDisbursementDate, 0, 2);

            this.tableDisbursement.Controls.Add(this.lblReleaseMethod, 1, 1);
            this.tableDisbursement.Controls.Add(this.cmbReleaseMethod, 1, 2);

            this.tableDisbursement.Controls.Add(this.lblTransactionReference, 0, 3);
            this.tableDisbursement.Controls.Add(this.txtTransactionReference, 0, 4);

            this.tableDisbursement.Controls.Add(this.lblReleasedBy, 1, 3);
            this.tableDisbursement.Controls.Add(this.txtReleasedBy, 1, 4);

            this.tableDisbursement.Controls.Add(this.lblRemarks, 0, 5);
            this.tableDisbursement.SetColumnSpan(this.lblRemarks, 2);

            this.tableDisbursement.Controls.Add(this.txtRemarks, 0, 6);
            this.tableDisbursement.SetColumnSpan(this.txtRemarks, 2);

            //
            // tableRepayment
            //
            this.tableRepayment.BackColor = ThemeColors.Surface;
            this.tableRepayment.ColumnCount = 2;

            this.tableRepayment.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            this.tableRepayment.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            this.tableRepayment.RowCount = 4;

            this.tableRepayment.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 36F));

            this.tableRepayment.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F));

            this.tableRepayment.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 44F));

            this.tableRepayment.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableRepayment.Dock = DockStyle.Fill;
            this.tableRepayment.Padding = new Padding(16, 12, 16, 12);
            this.tableRepayment.Margin = new Padding(0, 0, 0, 12);
            this.tableRepayment.Name = "tableRepayment";

            //
            // Repayment heading
            //
            this.lblRepaymentTitle.LabelStyle = LabelStyle.Custom1;
            this.lblRepaymentTitle.Dock = DockStyle.Fill;
            this.lblRepaymentTitle.Name = "lblRepaymentTitle";
            this.lblRepaymentTitle.Values.Text = "Repayment information";

            //
            // Monthly amortization
            //
            this.lblMonthlyAmortization.LabelStyle = LabelStyle.Custom2;
            this.lblMonthlyAmortization.Dock = DockStyle.Fill;
            this.lblMonthlyAmortization.Name = "lblMonthlyAmortization";

            this.lblMonthlyAmortization.Values.Text =
                "Estimated monthly amortization";

            this.txtMonthlyAmortization.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.txtMonthlyAmortization.InputControlStyle =
                InputControlStyle.Custom1;

            this.txtMonthlyAmortization.ReadOnly = true;
            this.txtMonthlyAmortization.Name = "txtMonthlyAmortization";

            //
            // First payment date
            //
            this.lblFirstPaymentDate.LabelStyle = LabelStyle.Custom2;
            this.lblFirstPaymentDate.Dock = DockStyle.Fill;
            this.lblFirstPaymentDate.Name = "lblFirstPaymentDate";
            this.lblFirstPaymentDate.Values.Text = "First payment date";

            this.txtFirstPaymentDate.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.txtFirstPaymentDate.InputControlStyle =
                InputControlStyle.Custom1;

            this.txtFirstPaymentDate.ReadOnly = true;
            this.txtFirstPaymentDate.Name = "txtFirstPaymentDate";

            //
            // Preview schedule
            //
            this.btnPreviewSchedule.Anchor = AnchorStyles.Right;
            this.btnPreviewSchedule.ButtonStyle = ButtonStyle.Alternate;
            this.btnPreviewSchedule.Size = new Size(250, 36);
            this.btnPreviewSchedule.Name = "btnPreviewSchedule";

            this.btnPreviewSchedule.Values.Text =
                "Preview Repayment Schedule";

            this.btnPreviewSchedule.Enabled = false;
            this.btnPreviewSchedule.TabIndex = 5;

            this.tableRepayment.Controls.Add(this.lblRepaymentTitle, 0, 0);
            this.tableRepayment.SetColumnSpan(this.lblRepaymentTitle, 2);

            this.tableRepayment.Controls.Add(this.lblMonthlyAmortization, 0, 1);
            this.tableRepayment.Controls.Add(this.txtMonthlyAmortization, 0, 2);

            this.tableRepayment.Controls.Add(this.lblFirstPaymentDate, 1, 1);
            this.tableRepayment.Controls.Add(this.txtFirstPaymentDate, 1, 2);

            this.tableRepayment.Controls.Add(this.btnPreviewSchedule, 0, 3);
            this.tableRepayment.SetColumnSpan(this.btnPreviewSchedule, 2);

            //
            // tableVerification
            //
            this.tableVerification.BackColor = ThemeColors.Surface;
            this.tableVerification.ColumnCount = 1;

            this.tableVerification.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.tableVerification.RowCount = 5;

            this.tableVerification.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 36F));

            this.tableVerification.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 28F));

            this.tableVerification.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 28F));

            this.tableVerification.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 28F));

            this.tableVerification.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableVerification.Dock = DockStyle.Fill;
            this.tableVerification.Padding = new Padding(16, 12, 16, 12);
            this.tableVerification.Margin = new Padding(0, 0, 0, 12);
            this.tableVerification.Name = "tableVerification";

            //
            // Verification heading
            //
            this.lblVerificationTitle.LabelStyle = LabelStyle.Custom1;
            this.lblVerificationTitle.Dock = DockStyle.Fill;
            this.lblVerificationTitle.Name = "lblVerificationTitle";
            this.lblVerificationTitle.Values.Text = "Release verification";

            //
            // Approval check
            //
            this.lblApprovalCheck.LabelStyle = LabelStyle.Custom2;
            this.lblApprovalCheck.Dock = DockStyle.Fill;
            this.lblApprovalCheck.Name = "lblApprovalCheck";

            this.lblApprovalCheck.Values.Text =
                "○ Application approval — Not verified";

            //
            // Document check
            //
            this.lblDocumentsCheck.LabelStyle = LabelStyle.Custom2;
            this.lblDocumentsCheck.Dock = DockStyle.Fill;
            this.lblDocumentsCheck.Name = "lblDocumentsCheck";

            this.lblDocumentsCheck.Values.Text =
                "○ Required documents — Not verified";

            //
            // Approval conditions check
            //
            this.lblConditionsCheck.LabelStyle = LabelStyle.Custom2;
            this.lblConditionsCheck.Dock = DockStyle.Fill;
            this.lblConditionsCheck.Name = "lblConditionsCheck";

            this.lblConditionsCheck.Values.Text =
                "○ Approval conditions — Not verified";

            //
            // Previous disbursement check
            //
            this.lblDisbursementCheck.LabelStyle = LabelStyle.Custom2;
            this.lblDisbursementCheck.Dock = DockStyle.Fill;
            this.lblDisbursementCheck.Name = "lblDisbursementCheck";

            this.lblDisbursementCheck.Values.Text =
                "○ Previous disbursement — Not verified";

            this.tableVerification.Controls.Add(this.lblVerificationTitle, 0, 0);
            this.tableVerification.Controls.Add(this.lblApprovalCheck, 0, 1);
            this.tableVerification.Controls.Add(this.lblDocumentsCheck, 0, 2);
            this.tableVerification.Controls.Add(this.lblConditionsCheck, 0, 3);
            this.tableVerification.Controls.Add(this.lblDisbursementCheck, 0, 4);

            //
            // tableActions
            //
            this.tableActions.ColumnCount = 3;

            this.tableActions.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.tableActions.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 120F));

            this.tableActions.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 230F));

            this.tableActions.RowCount = 1;

            this.tableActions.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableActions.Dock = DockStyle.Fill;
            this.tableActions.Margin = new Padding(0);
            this.tableActions.Name = "tableActions";

            //
            // btnCancel
            //
            this.btnCancel.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.btnCancel.ButtonStyle = ButtonStyle.Alternate;
            this.btnCancel.Height = 40;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Values.Text = "Cancel";
            this.btnCancel.TabIndex = 6;

            //
            // btnConfirmDisbursement
            //
            this.btnConfirmDisbursement.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.btnConfirmDisbursement.ButtonStyle =
                ButtonStyle.Standalone;

            this.btnConfirmDisbursement.Height = 40;
            this.btnConfirmDisbursement.Name = "btnConfirmDisbursement";

            this.btnConfirmDisbursement.Values.Text =
                "Confirm Disbursement";

            this.btnConfirmDisbursement.Enabled = false;
            this.btnConfirmDisbursement.TabIndex = 7;

            this.tableActions.Controls.Add(this.btnCancel, 1, 0);
            this.tableActions.Controls.Add(this.btnConfirmDisbursement, 2, 0);

            //
            // NewProcessDisbursementForm
            //
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = ThemeColors.Background;
            this.ClientSize = new Size(1148, 749);
            this.Font = new Font("Segoe UI", 9.75F);

            this.FormBorderStyle = FormBorderStyle.None;

            this.Controls.Add(this.panelBackground);

            this.Name = "NewProcessDisbursementForm";
            this.Text = "Process Disbursement";

            ((ISupportInitialize)this.cmbReleaseMethod).EndInit();

            this.cardPrincipal.ResumeLayout(false);
            this.cardPrincipal.PerformLayout();

            this.cardTotalPayable.ResumeLayout(false);
            this.cardTotalPayable.PerformLayout();

            this.cardNetRelease.ResumeLayout(false);
            this.cardNetRelease.PerformLayout();

            this.tableHeader.ResumeLayout(false);
            this.tableHeader.PerformLayout();

            this.tableSummary.ResumeLayout(false);

            this.tableBorrower.ResumeLayout(false);
            this.tableBorrower.PerformLayout();

            this.tableLoanTerms.ResumeLayout(false);
            this.tableLoanTerms.PerformLayout();

            this.tableFinancial.ResumeLayout(false);
            this.tableFinancial.PerformLayout();

            this.tableDisbursement.ResumeLayout(false);
            this.tableDisbursement.PerformLayout();

            this.tableRepayment.ResumeLayout(false);
            this.tableRepayment.PerformLayout();

            this.tableVerification.ResumeLayout(false);
            this.tableVerification.PerformLayout();

            this.tableActions.ResumeLayout(false);

            this.tableMain.ResumeLayout(false);
            this.panelBackground.ResumeLayout(false);

            this.ResumeLayout(false);
        }

        #endregion

        private Panel panelBackground;
        private TableLayoutPanel tableMain;

        // Header
        private TableLayoutPanel tableHeader;
        private KryptonButton btnBack;
        private KryptonLabel lblTitle;
        private KryptonLabel lblLoanDescription;
        private KryptonLabel lblLoanStatus;

        // Summary cards
        private TableLayoutPanel tableSummary;

        private KryptonPanel cardPrincipal;
        private KryptonPanel cardTotalPayable;
        private KryptonPanel cardNetRelease;

        private KryptonLabel lblPrincipalTitle;
        private KryptonLabel lblTotalPayableTitle;
        private KryptonLabel lblNetReleaseTitle;

        private KryptonLabel lblPrincipal;
        private KryptonLabel lblTotalPayable;
        private KryptonLabel lblNetRelease;

        // Borrower information
        private TableLayoutPanel tableBorrower;
        private KryptonLabel lblBorrowerTitle;

        private KryptonLabel lblCustomerFullName;
        private KryptonLabel lblCustomerContactNumber;

        private AppTextBox txtCustomerFullName;
        private AppTextBox txtCustomerContactNumber;

        // Loan terms
        private TableLayoutPanel tableLoanTerms;
        private KryptonLabel lblLoanTermsTitle;

        private KryptonLabel lblLoanProduct;
        private KryptonLabel lblTermMonths;
        private KryptonLabel lblInterestRate;
        private KryptonLabel lblInterestType;
        private KryptonLabel lblInterestMethod;
        private KryptonLabel lblRepaymentFrequency;

        private AppTextBox txtLoanProduct;
        private AppTextBox txtTermMonths;
        private AppTextBox txtInterestRate;
        private AppTextBox txtInterestType;
        private AppTextBox txtInterestMethod;
        private AppTextBox txtRepaymentFrequency;

        // Financial breakdown
        private TableLayoutPanel tableFinancial;
        private KryptonLabel lblFinancialTitle;

        private KryptonLabel lblLoanAmount;
        private KryptonLabel lblTotalInterest;
        private KryptonLabel lblServiceCharge;
        private KryptonLabel lblTotalPayableField;

        private AppTextBox txtLoanAmount;
        private AppTextBox txtTotalInterest;
        private AppTextBox txtServiceCharge;
        private AppTextBox txtTotalPayable;

        // Disbursement details
        private TableLayoutPanel tableDisbursement;
        private KryptonLabel lblDisbursementTitle;

        private KryptonLabel lblDisbursementDate;
        private KryptonLabel lblReleaseMethod;
        private KryptonLabel lblTransactionReference;
        private KryptonLabel lblReleasedBy;
        private KryptonLabel lblRemarks;

        private LendingSystem.Controls.AppDateTimePicker dtpDisbursementDate;
        private AppComboBox cmbReleaseMethod;
        private AppTextBox txtTransactionReference;
        private AppTextBox txtReleasedBy;
        private AppTextBox txtRemarks;

        // Repayment information
        private TableLayoutPanel tableRepayment;
        private KryptonLabel lblRepaymentTitle;

        private KryptonLabel lblMonthlyAmortization;
        private KryptonLabel lblFirstPaymentDate;

        private AppTextBox txtMonthlyAmortization;
        private AppTextBox txtFirstPaymentDate;

        private KryptonButton btnPreviewSchedule;

        // Release verification
        private TableLayoutPanel tableVerification;

        private KryptonLabel lblVerificationTitle;
        private KryptonLabel lblApprovalCheck;
        private KryptonLabel lblDocumentsCheck;
        private KryptonLabel lblConditionsCheck;
        private KryptonLabel lblDisbursementCheck;

        // Footer actions
        private TableLayoutPanel tableActions;

        private KryptonButton btnCancel;
        private KryptonButton btnConfirmDisbursement;
    }
}

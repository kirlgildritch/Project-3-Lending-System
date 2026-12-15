
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;
using LendingSystem.Controls;
using LendingSystem.Theme;

namespace LendingSystem.Forms
{
    partial class NewDisbursementDetailsForm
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
            this.lblTransactionStatus = new KryptonLabel();

            // Summary cards
            this.tableSummary = new TableLayoutPanel();

            this.cardPrincipal = new KryptonPanel();
            this.cardNetReleased = new KryptonPanel();
            this.cardTotalPayable = new KryptonPanel();

            this.lblPrincipalTitle = new KryptonLabel();
            this.lblNetReleasedTitle = new KryptonLabel();
            this.lblTotalPayableTitle = new KryptonLabel();

            this.lblPrincipal = new KryptonLabel();
            this.lblNetReleased = new KryptonLabel();
            this.lblTotalPayable = new KryptonLabel();

            // Transaction information
            this.tableTransaction = new TableLayoutPanel();
            this.lblTransactionTitle = new KryptonLabel();

            this.lblTransactionIdTitle = new KryptonLabel();
            this.lblReferenceNumberTitle = new KryptonLabel();
            this.lblDisbursementDateTitle = new KryptonLabel();
            this.lblReleaseMethodTitle = new KryptonLabel();
            this.lblReleasedByTitle = new KryptonLabel();
            this.lblTransactionStateTitle = new KryptonLabel();

            this.lblTransactionId = new KryptonLabel();
            this.lblReferenceNumber = new KryptonLabel();
            this.lblDisbursementDate = new KryptonLabel();
            this.lblReleaseMethod = new KryptonLabel();
            this.lblReleasedBy = new KryptonLabel();
            this.lblTransactionState = new KryptonLabel();

            this.lblRemarksTitle = new KryptonLabel();
            this.txtRemarks = new AppTextBox();

            // Borrower and loan information
            this.tableLoanInformation = new TableLayoutPanel();
            this.lblLoanInformationTitle = new KryptonLabel();

            this.lblCustomerNameTitle = new KryptonLabel();
            this.lblContactNumberTitle = new KryptonLabel();
            this.lblLoanProductTitle = new KryptonLabel();
            this.lblLoanTermTitle = new KryptonLabel();
            this.lblApplicationIdTitle = new KryptonLabel();
            this.lblLoanStatusTitle = new KryptonLabel();

            this.lblCustomerName = new KryptonLabel();
            this.lblContactNumber = new KryptonLabel();
            this.lblLoanProduct = new KryptonLabel();
            this.lblLoanTerm = new KryptonLabel();
            this.lblApplicationId = new KryptonLabel();
            this.lblLoanStatus = new KryptonLabel();

            // Financial breakdown
            this.tableFinancial = new TableLayoutPanel();
            this.lblFinancialTitle = new KryptonLabel();

            this.lblLoanAmountTitle = new KryptonLabel();
            this.lblTotalInterestTitle = new KryptonLabel();
            this.lblServiceChargeTitle = new KryptonLabel();
            this.lblNetAmountTitle = new KryptonLabel();
            this.lblTotalAmountTitle = new KryptonLabel();

            this.lblLoanAmount = new KryptonLabel();
            this.lblTotalInterest = new KryptonLabel();
            this.lblServiceCharge = new KryptonLabel();
            this.lblNetAmount = new KryptonLabel();
            this.lblTotalAmount = new KryptonLabel();

            // Repayment information
            this.tableRepayment = new TableLayoutPanel();
            this.lblRepaymentTitle = new KryptonLabel();

            this.lblFirstPaymentDateTitle = new KryptonLabel();
            this.lblMaturityDateTitle = new KryptonLabel();
            this.lblMonthlyAmortizationTitle = new KryptonLabel();
            this.lblRepaymentFrequencyTitle = new KryptonLabel();

            this.lblFirstPaymentDate = new KryptonLabel();
            this.lblMaturityDate = new KryptonLabel();
            this.lblMonthlyAmortization = new KryptonLabel();
            this.lblRepaymentFrequency = new KryptonLabel();

            // Footer
            this.lblReadOnlyNotice = new KryptonLabel();
            this.tableActions = new TableLayoutPanel();

            this.btnClose = new KryptonButton();
            this.btnViewLoan = new KryptonButton();
            this.btnViewSchedule = new KryptonButton();
            this.btnPrintVoucher = new KryptonButton();

            this.panelBackground.SuspendLayout();
            this.tableMain.SuspendLayout();
            this.tableHeader.SuspendLayout();
            this.tableSummary.SuspendLayout();

            this.cardPrincipal.SuspendLayout();
            this.cardNetReleased.SuspendLayout();
            this.cardTotalPayable.SuspendLayout();

            this.tableTransaction.SuspendLayout();
            this.tableLoanInformation.SuspendLayout();
            this.tableFinancial.SuspendLayout();
            this.tableRepayment.SuspendLayout();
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

            this.tableMain.RowCount = 8;

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 108F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 112F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 344F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 270F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 324F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 210F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 34F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 64F));

            this.tableMain.Dock = DockStyle.Top;
            this.tableMain.Height = 1466;
            this.tableMain.Margin = new Padding(0);
            this.tableMain.Name = "tableMain";

            this.tableMain.Controls.Add(this.tableHeader, 0, 0);
            this.tableMain.Controls.Add(this.tableSummary, 0, 1);
            this.tableMain.Controls.Add(this.tableTransaction, 0, 2);
            this.tableMain.Controls.Add(this.tableLoanInformation, 0, 3);
            this.tableMain.Controls.Add(this.tableFinancial, 0, 4);
            this.tableMain.Controls.Add(this.tableRepayment, 0, 5);
            this.tableMain.Controls.Add(this.lblReadOnlyNotice, 0, 6);
            this.tableMain.Controls.Add(this.tableActions, 0, 7);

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
            this.lblTitle.Values.Text = "Disbursement Details";

            //
            // lblLoanDescription
            //
            this.lblLoanDescription.LabelStyle = LabelStyle.Custom2;
            this.lblLoanDescription.Dock = DockStyle.Fill;
            this.lblLoanDescription.Name = "lblLoanDescription";
            this.lblLoanDescription.Values.Text = "Loan #— · Borrower name";

            //
            // lblTransactionStatus
            //
            this.lblTransactionStatus.LabelStyle = LabelStyle.Custom1;
            this.lblTransactionStatus.Anchor = AnchorStyles.Right;

            this.lblTransactionStatus.StateCommon.ShortText.Color1 =
                ThemeColors.TextSecondary;

            this.lblTransactionStatus.Name = "lblTransactionStatus";
            this.lblTransactionStatus.Values.Text = "Status not loaded";

            this.tableHeader.Controls.Add(this.btnBack, 0, 0);
            this.tableHeader.SetColumnSpan(this.btnBack, 2);

            this.tableHeader.Controls.Add(this.lblTitle, 0, 1);
            this.tableHeader.Controls.Add(this.lblLoanDescription, 0, 2);

            this.tableHeader.Controls.Add(this.lblTransactionStatus, 1, 1);
            this.tableHeader.SetRowSpan(this.lblTransactionStatus, 2);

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
            // cardNetReleased
            //
            this.cardNetReleased.Dock = DockStyle.Fill;

            this.cardNetReleased.PanelBackStyle =
                PaletteBackStyle.PanelAlternate;

            this.cardNetReleased.Margin = new Padding(4, 0, 4, 0);
            this.cardNetReleased.Name = "cardNetReleased";

            this.lblNetReleasedTitle.LabelStyle = LabelStyle.Custom2;
            this.lblNetReleasedTitle.Location = new Point(16, 14);
            this.lblNetReleasedTitle.Name = "lblNetReleasedTitle";
            this.lblNetReleasedTitle.Values.Text = "Net amount released";

            this.lblNetReleased.LabelStyle = LabelStyle.BoldPanel;
            this.lblNetReleased.Location = new Point(16, 40);
            this.lblNetReleased.Name = "lblNetReleased";
            this.lblNetReleased.Values.Text = "—";

            this.lblNetReleased.StateCommon.ShortText.Color1 =
                ThemeColors.Primary;

            this.cardNetReleased.Controls.Add(this.lblNetReleasedTitle);
            this.cardNetReleased.Controls.Add(this.lblNetReleased);

            //
            // cardTotalPayable
            //
            this.cardTotalPayable.Dock = DockStyle.Fill;

            this.cardTotalPayable.PanelBackStyle =
                PaletteBackStyle.PanelAlternate;

            this.cardTotalPayable.Margin = new Padding(8, 0, 0, 0);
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

            this.tableSummary.Controls.Add(this.cardPrincipal, 0, 0);
            this.tableSummary.Controls.Add(this.cardNetReleased, 1, 0);
            this.tableSummary.Controls.Add(this.cardTotalPayable, 2, 0);

            //
            // tableTransaction
            //
            this.tableTransaction.BackColor = ThemeColors.Surface;
            this.tableTransaction.ColumnCount = 2;

            this.tableTransaction.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            this.tableTransaction.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            this.tableTransaction.RowCount = 9;

            this.tableTransaction.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 36F));

            this.tableTransaction.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F));

            this.tableTransaction.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 34F));

            this.tableTransaction.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F));

            this.tableTransaction.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 34F));

            this.tableTransaction.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F));

            this.tableTransaction.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 34F));

            this.tableTransaction.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 28F));

            this.tableTransaction.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableTransaction.Dock = DockStyle.Fill;
            this.tableTransaction.Padding = new Padding(16, 12, 16, 12);
            this.tableTransaction.Margin = new Padding(0, 0, 0, 12);
            this.tableTransaction.Name = "tableTransaction";

            //
            // Transaction heading
            //
            this.lblTransactionTitle.LabelStyle = LabelStyle.Custom1;
            this.lblTransactionTitle.Dock = DockStyle.Fill;
            this.lblTransactionTitle.Name = "lblTransactionTitle";
            this.lblTransactionTitle.Values.Text = "Transaction information";

            //
            // Transaction ID
            //
            this.lblTransactionIdTitle.LabelStyle = LabelStyle.Custom2;
            this.lblTransactionIdTitle.Dock = DockStyle.Fill;
            this.lblTransactionIdTitle.Name = "lblTransactionIdTitle";
            this.lblTransactionIdTitle.Values.Text = "Transaction ID";

            this.lblTransactionId.Dock = DockStyle.Fill;
            this.lblTransactionId.Name = "lblTransactionId";
            this.lblTransactionId.Values.Text = "—";

            //
            // Reference number
            //
            this.lblReferenceNumberTitle.LabelStyle = LabelStyle.Custom2;
            this.lblReferenceNumberTitle.Dock = DockStyle.Fill;
            this.lblReferenceNumberTitle.Name = "lblReferenceNumberTitle";
            this.lblReferenceNumberTitle.Values.Text = "Reference number";

            this.lblReferenceNumber.Dock = DockStyle.Fill;
            this.lblReferenceNumber.Name = "lblReferenceNumber";
            this.lblReferenceNumber.Values.Text = "—";

            //
            // Disbursement date
            //
            this.lblDisbursementDateTitle.LabelStyle = LabelStyle.Custom2;
            this.lblDisbursementDateTitle.Dock = DockStyle.Fill;
            this.lblDisbursementDateTitle.Name = "lblDisbursementDateTitle";
            this.lblDisbursementDateTitle.Values.Text = "Disbursement date";

            this.lblDisbursementDate.Dock = DockStyle.Fill;
            this.lblDisbursementDate.Name = "lblDisbursementDate";
            this.lblDisbursementDate.Values.Text = "—";

            //
            // Release method
            //
            this.lblReleaseMethodTitle.LabelStyle = LabelStyle.Custom2;
            this.lblReleaseMethodTitle.Dock = DockStyle.Fill;
            this.lblReleaseMethodTitle.Name = "lblReleaseMethodTitle";
            this.lblReleaseMethodTitle.Values.Text = "Release method";

            this.lblReleaseMethod.Dock = DockStyle.Fill;
            this.lblReleaseMethod.Name = "lblReleaseMethod";
            this.lblReleaseMethod.Values.Text = "—";

            //
            // Released by
            //
            this.lblReleasedByTitle.LabelStyle = LabelStyle.Custom2;
            this.lblReleasedByTitle.Dock = DockStyle.Fill;
            this.lblReleasedByTitle.Name = "lblReleasedByTitle";
            this.lblReleasedByTitle.Values.Text = "Released by";

            this.lblReleasedBy.Dock = DockStyle.Fill;
            this.lblReleasedBy.Name = "lblReleasedBy";
            this.lblReleasedBy.Values.Text = "—";

            //
            // Transaction state
            //
            this.lblTransactionStateTitle.LabelStyle = LabelStyle.Custom2;
            this.lblTransactionStateTitle.Dock = DockStyle.Fill;
            this.lblTransactionStateTitle.Name = "lblTransactionStateTitle";
            this.lblTransactionStateTitle.Values.Text = "Transaction status";

            this.lblTransactionState.Dock = DockStyle.Fill;
            this.lblTransactionState.Name = "lblTransactionState";
            this.lblTransactionState.Values.Text = "—";

            //
            // Remarks
            //
            this.lblRemarksTitle.LabelStyle = LabelStyle.Custom2;
            this.lblRemarksTitle.Dock = DockStyle.Fill;
            this.lblRemarksTitle.Name = "lblRemarksTitle";
            this.lblRemarksTitle.Values.Text = "Remarks";

            this.txtRemarks.Dock = DockStyle.Fill;
            this.txtRemarks.Multiline = true;
            this.txtRemarks.ReadOnly = true;
            this.txtRemarks.WordWrap = true;
            this.txtRemarks.ScrollBars = ScrollBars.Vertical;

            this.txtRemarks.InputControlStyle =
                InputControlStyle.Custom1;

            this.txtRemarks.Margin = new Padding(3);
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.TabStop = false;

            //
            // Add transaction controls
            //
            this.tableTransaction.Controls.Add(this.lblTransactionTitle, 0, 0);
            this.tableTransaction.SetColumnSpan(this.lblTransactionTitle, 2);

            this.tableTransaction.Controls.Add(this.lblTransactionIdTitle, 0, 1);
            this.tableTransaction.Controls.Add(this.lblTransactionId, 0, 2);

            this.tableTransaction.Controls.Add(this.lblReferenceNumberTitle, 1, 1);
            this.tableTransaction.Controls.Add(this.lblReferenceNumber, 1, 2);

            this.tableTransaction.Controls.Add(this.lblDisbursementDateTitle, 0, 3);
            this.tableTransaction.Controls.Add(this.lblDisbursementDate, 0, 4);

            this.tableTransaction.Controls.Add(this.lblReleaseMethodTitle, 1, 3);
            this.tableTransaction.Controls.Add(this.lblReleaseMethod, 1, 4);

            this.tableTransaction.Controls.Add(this.lblReleasedByTitle, 0, 5);
            this.tableTransaction.Controls.Add(this.lblReleasedBy, 0, 6);

            this.tableTransaction.Controls.Add(this.lblTransactionStateTitle, 1, 5);
            this.tableTransaction.Controls.Add(this.lblTransactionState, 1, 6);

            this.tableTransaction.Controls.Add(this.lblRemarksTitle, 0, 7);
            this.tableTransaction.SetColumnSpan(this.lblRemarksTitle, 2);

            this.tableTransaction.Controls.Add(this.txtRemarks, 0, 8);
            this.tableTransaction.SetColumnSpan(this.txtRemarks, 2);

            //
            // tableLoanInformation
            //
            this.tableLoanInformation.BackColor = ThemeColors.Surface;
            this.tableLoanInformation.ColumnCount = 2;

            this.tableLoanInformation.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            this.tableLoanInformation.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            this.tableLoanInformation.RowCount = 7;

            this.tableLoanInformation.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 36F));

            this.tableLoanInformation.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F));

            this.tableLoanInformation.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 34F));

            this.tableLoanInformation.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F));

            this.tableLoanInformation.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 34F));

            this.tableLoanInformation.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F));

            this.tableLoanInformation.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableLoanInformation.Dock = DockStyle.Fill;
            this.tableLoanInformation.Padding = new Padding(16, 12, 16, 12);
            this.tableLoanInformation.Margin = new Padding(0, 0, 0, 12);
            this.tableLoanInformation.Name = "tableLoanInformation";

            //
            // Loan information heading
            //
            this.lblLoanInformationTitle.LabelStyle = LabelStyle.Custom1;
            this.lblLoanInformationTitle.Dock = DockStyle.Fill;
            this.lblLoanInformationTitle.Name = "lblLoanInformationTitle";

            this.lblLoanInformationTitle.Values.Text =
                "Borrower and loan information";

            //
            // Customer name
            //
            this.lblCustomerNameTitle.LabelStyle = LabelStyle.Custom2;
            this.lblCustomerNameTitle.Dock = DockStyle.Fill;
            this.lblCustomerNameTitle.Name = "lblCustomerNameTitle";
            this.lblCustomerNameTitle.Values.Text = "Borrower";

            this.lblCustomerName.Dock = DockStyle.Fill;
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.Values.Text = "—";

            //
            // Contact number
            //
            this.lblContactNumberTitle.LabelStyle = LabelStyle.Custom2;
            this.lblContactNumberTitle.Dock = DockStyle.Fill;
            this.lblContactNumberTitle.Name = "lblContactNumberTitle";
            this.lblContactNumberTitle.Values.Text = "Contact number";

            this.lblContactNumber.Dock = DockStyle.Fill;
            this.lblContactNumber.Name = "lblContactNumber";
            this.lblContactNumber.Values.Text = "—";

            //
            // Loan product
            //
            this.lblLoanProductTitle.LabelStyle = LabelStyle.Custom2;
            this.lblLoanProductTitle.Dock = DockStyle.Fill;
            this.lblLoanProductTitle.Name = "lblLoanProductTitle";
            this.lblLoanProductTitle.Values.Text = "Loan product";

            this.lblLoanProduct.Dock = DockStyle.Fill;
            this.lblLoanProduct.Name = "lblLoanProduct";
            this.lblLoanProduct.Values.Text = "—";

            //
            // Loan term
            //
            this.lblLoanTermTitle.LabelStyle = LabelStyle.Custom2;
            this.lblLoanTermTitle.Dock = DockStyle.Fill;
            this.lblLoanTermTitle.Name = "lblLoanTermTitle";
            this.lblLoanTermTitle.Values.Text = "Loan term";

            this.lblLoanTerm.Dock = DockStyle.Fill;
            this.lblLoanTerm.Name = "lblLoanTerm";
            this.lblLoanTerm.Values.Text = "—";

            //
            // Application ID
            //
            this.lblApplicationIdTitle.LabelStyle = LabelStyle.Custom2;
            this.lblApplicationIdTitle.Dock = DockStyle.Fill;
            this.lblApplicationIdTitle.Name = "lblApplicationIdTitle";
            this.lblApplicationIdTitle.Values.Text = "Application ID";

            this.lblApplicationId.Dock = DockStyle.Fill;
            this.lblApplicationId.Name = "lblApplicationId";
            this.lblApplicationId.Values.Text = "—";

            //
            // Current loan status
            //
            this.lblLoanStatusTitle.LabelStyle = LabelStyle.Custom2;
            this.lblLoanStatusTitle.Dock = DockStyle.Fill;
            this.lblLoanStatusTitle.Name = "lblLoanStatusTitle";
            this.lblLoanStatusTitle.Values.Text = "Current loan status";

            this.lblLoanStatus.Dock = DockStyle.Fill;
            this.lblLoanStatus.Name = "lblLoanStatus";
            this.lblLoanStatus.Values.Text = "—";

            //
            // Add loan information controls
            //
            this.tableLoanInformation.Controls.Add(
                this.lblLoanInformationTitle, 0, 0);

            this.tableLoanInformation.SetColumnSpan(
                this.lblLoanInformationTitle, 2);

            this.tableLoanInformation.Controls.Add(this.lblCustomerNameTitle, 0, 1);
            this.tableLoanInformation.Controls.Add(this.lblCustomerName, 0, 2);

            this.tableLoanInformation.Controls.Add(this.lblContactNumberTitle, 1, 1);
            this.tableLoanInformation.Controls.Add(this.lblContactNumber, 1, 2);

            this.tableLoanInformation.Controls.Add(this.lblLoanProductTitle, 0, 3);
            this.tableLoanInformation.Controls.Add(this.lblLoanProduct, 0, 4);

            this.tableLoanInformation.Controls.Add(this.lblLoanTermTitle, 1, 3);
            this.tableLoanInformation.Controls.Add(this.lblLoanTerm, 1, 4);

            this.tableLoanInformation.Controls.Add(this.lblApplicationIdTitle, 0, 5);
            this.tableLoanInformation.Controls.Add(this.lblApplicationId, 0, 6);

            this.tableLoanInformation.Controls.Add(this.lblLoanStatusTitle, 1, 5);
            this.tableLoanInformation.Controls.Add(this.lblLoanStatus, 1, 6);

            //
            // tableFinancial
            //
            this.tableFinancial.BackColor = ThemeColors.Surface;
            this.tableFinancial.ColumnCount = 2;

            this.tableFinancial.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 60F));

            this.tableFinancial.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 40F));

            this.tableFinancial.RowCount = 6;

            this.tableFinancial.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 36F));

            this.tableFinancial.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 38F));

            this.tableFinancial.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 38F));

            this.tableFinancial.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 38F));

            this.tableFinancial.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 50F));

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
            this.lblLoanAmountTitle.Anchor = AnchorStyles.Left;
            this.lblLoanAmountTitle.Name = "lblLoanAmountTitle";
            this.lblLoanAmountTitle.Values.Text = "Loan principal";

            this.lblLoanAmount.Anchor = AnchorStyles.Right;
            this.lblLoanAmount.Name = "lblLoanAmount";
            this.lblLoanAmount.Values.Text = "—";

            //
            // Total interest
            //
            this.lblTotalInterestTitle.Anchor = AnchorStyles.Left;
            this.lblTotalInterestTitle.Name = "lblTotalInterestTitle";
            this.lblTotalInterestTitle.Values.Text = "Total interest";

            this.lblTotalInterest.Anchor = AnchorStyles.Right;
            this.lblTotalInterest.Name = "lblTotalInterest";
            this.lblTotalInterest.Values.Text = "—";

            //
            // Service charge
            //
            this.lblServiceChargeTitle.Anchor = AnchorStyles.Left;
            this.lblServiceChargeTitle.Name = "lblServiceChargeTitle";
            this.lblServiceChargeTitle.Values.Text = "Service charge";

            this.lblServiceCharge.Anchor = AnchorStyles.Right;
            this.lblServiceCharge.Name = "lblServiceCharge";
            this.lblServiceCharge.Values.Text = "—";

            //
            // Net amount released
            //
            this.lblNetAmountTitle.LabelStyle = LabelStyle.Custom1;
            this.lblNetAmountTitle.Anchor = AnchorStyles.Left;
            this.lblNetAmountTitle.Name = "lblNetAmountTitle";
            this.lblNetAmountTitle.Values.Text = "Net amount released";

            this.lblNetAmount.LabelStyle = LabelStyle.BoldPanel;
            this.lblNetAmount.Anchor = AnchorStyles.Right;
            this.lblNetAmount.Name = "lblNetAmount";
            this.lblNetAmount.Values.Text = "—";

            this.lblNetAmount.StateCommon.ShortText.Color1 =
                ThemeColors.Primary;

            //
            // Total payable
            //
            this.lblTotalAmountTitle.LabelStyle = LabelStyle.Custom1;
            this.lblTotalAmountTitle.Anchor = AnchorStyles.Left;
            this.lblTotalAmountTitle.Name = "lblTotalAmountTitle";
            this.lblTotalAmountTitle.Values.Text = "Total payable at release";

            this.lblTotalAmount.LabelStyle = LabelStyle.Custom1;
            this.lblTotalAmount.Anchor = AnchorStyles.Right;
            this.lblTotalAmount.Name = "lblTotalAmount";
            this.lblTotalAmount.Values.Text = "—";

            //
            // Add financial controls
            //
            this.tableFinancial.Controls.Add(this.lblFinancialTitle, 0, 0);
            this.tableFinancial.SetColumnSpan(this.lblFinancialTitle, 2);

            this.tableFinancial.Controls.Add(this.lblLoanAmountTitle, 0, 1);
            this.tableFinancial.Controls.Add(this.lblLoanAmount, 1, 1);

            this.tableFinancial.Controls.Add(this.lblTotalInterestTitle, 0, 2);
            this.tableFinancial.Controls.Add(this.lblTotalInterest, 1, 2);

            this.tableFinancial.Controls.Add(this.lblServiceChargeTitle, 0, 3);
            this.tableFinancial.Controls.Add(this.lblServiceCharge, 1, 3);

            this.tableFinancial.Controls.Add(this.lblNetAmountTitle, 0, 4);
            this.tableFinancial.Controls.Add(this.lblNetAmount, 1, 4);

            this.tableFinancial.Controls.Add(this.lblTotalAmountTitle, 0, 5);
            this.tableFinancial.Controls.Add(this.lblTotalAmount, 1, 5);

            //
            // tableRepayment
            //
            this.tableRepayment.BackColor = ThemeColors.Surface;
            this.tableRepayment.ColumnCount = 2;

            this.tableRepayment.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            this.tableRepayment.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            this.tableRepayment.RowCount = 5;

            this.tableRepayment.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 36F));

            this.tableRepayment.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F));

            this.tableRepayment.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 34F));

            this.tableRepayment.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F));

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
            // First payment date
            //
            this.lblFirstPaymentDateTitle.LabelStyle = LabelStyle.Custom2;
            this.lblFirstPaymentDateTitle.Dock = DockStyle.Fill;
            this.lblFirstPaymentDateTitle.Name = "lblFirstPaymentDateTitle";
            this.lblFirstPaymentDateTitle.Values.Text = "First payment date";

            this.lblFirstPaymentDate.Dock = DockStyle.Fill;
            this.lblFirstPaymentDate.Name = "lblFirstPaymentDate";
            this.lblFirstPaymentDate.Values.Text = "—";

            //
            // Maturity date
            //
            this.lblMaturityDateTitle.LabelStyle = LabelStyle.Custom2;
            this.lblMaturityDateTitle.Dock = DockStyle.Fill;
            this.lblMaturityDateTitle.Name = "lblMaturityDateTitle";
            this.lblMaturityDateTitle.Values.Text = "Maturity date";

            this.lblMaturityDate.Dock = DockStyle.Fill;
            this.lblMaturityDate.Name = "lblMaturityDate";
            this.lblMaturityDate.Values.Text = "—";

            //
            // Monthly amortization
            //
            this.lblMonthlyAmortizationTitle.LabelStyle = LabelStyle.Custom2;
            this.lblMonthlyAmortizationTitle.Dock = DockStyle.Fill;
            this.lblMonthlyAmortizationTitle.Name = "lblMonthlyAmortizationTitle";

            this.lblMonthlyAmortizationTitle.Values.Text =
                "Monthly amortization";

            this.lblMonthlyAmortization.LabelStyle = LabelStyle.Custom1;
            this.lblMonthlyAmortization.Dock = DockStyle.Fill;
            this.lblMonthlyAmortization.Name = "lblMonthlyAmortization";
            this.lblMonthlyAmortization.Values.Text = "—";

            //
            // Repayment frequency
            //
            this.lblRepaymentFrequencyTitle.LabelStyle = LabelStyle.Custom2;
            this.lblRepaymentFrequencyTitle.Dock = DockStyle.Fill;
            this.lblRepaymentFrequencyTitle.Name = "lblRepaymentFrequencyTitle";

            this.lblRepaymentFrequencyTitle.Values.Text =
                "Repayment frequency";

            this.lblRepaymentFrequency.Dock = DockStyle.Fill;
            this.lblRepaymentFrequency.Name = "lblRepaymentFrequency";
            this.lblRepaymentFrequency.Values.Text = "—";

            //
            // Add repayment controls
            //
            this.tableRepayment.Controls.Add(this.lblRepaymentTitle, 0, 0);
            this.tableRepayment.SetColumnSpan(this.lblRepaymentTitle, 2);

            this.tableRepayment.Controls.Add(this.lblFirstPaymentDateTitle, 0, 1);
            this.tableRepayment.Controls.Add(this.lblFirstPaymentDate, 0, 2);

            this.tableRepayment.Controls.Add(this.lblMaturityDateTitle, 1, 1);
            this.tableRepayment.Controls.Add(this.lblMaturityDate, 1, 2);

            this.tableRepayment.Controls.Add(this.lblMonthlyAmortizationTitle, 0, 3);
            this.tableRepayment.Controls.Add(this.lblMonthlyAmortization, 0, 4);

            this.tableRepayment.Controls.Add(this.lblRepaymentFrequencyTitle, 1, 3);
            this.tableRepayment.Controls.Add(this.lblRepaymentFrequency, 1, 4);

            //
            // lblReadOnlyNotice
            //
            this.lblReadOnlyNotice.LabelStyle = LabelStyle.Custom2;
            this.lblReadOnlyNotice.Dock = DockStyle.Fill;
            this.lblReadOnlyNotice.Name = "lblReadOnlyNotice";

            this.lblReadOnlyNotice.Values.Text =
                "Disbursement transaction records are read-only.";

            //
            // tableActions
            //
            this.tableActions.ColumnCount = 5;

            this.tableActions.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.tableActions.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 100F));

            this.tableActions.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 185F));

            this.tableActions.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 165F));

            this.tableActions.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 155F));

            this.tableActions.RowCount = 1;

            this.tableActions.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableActions.Dock = DockStyle.Fill;
            this.tableActions.Margin = new Padding(0);
            this.tableActions.Name = "tableActions";

            //
            // btnClose
            //
            this.btnClose.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.btnClose.ButtonStyle = ButtonStyle.Alternate;
            this.btnClose.Height = 38;
            this.btnClose.Name = "btnClose";
            this.btnClose.Values.Text = "Back";
            this.btnClose.TabIndex = 1;

            //
            // btnViewLoan
            //
            this.btnViewLoan.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.btnViewLoan.ButtonStyle = ButtonStyle.Alternate;
            this.btnViewLoan.Height = 38;
            this.btnViewLoan.Name = "btnViewLoan";
            this.btnViewLoan.Values.Text = "View Loan Account";
            this.btnViewLoan.Enabled = false;
            this.btnViewLoan.TabIndex = 2;

            //
            // btnViewSchedule
            //
            this.btnViewSchedule.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.btnViewSchedule.ButtonStyle = ButtonStyle.Alternate;
            this.btnViewSchedule.Height = 38;
            this.btnViewSchedule.Name = "btnViewSchedule";
            this.btnViewSchedule.Values.Text = "View Schedule";
            this.btnViewSchedule.Enabled = false;
            this.btnViewSchedule.TabIndex = 3;

            //
            // btnPrintVoucher
            //
            this.btnPrintVoucher.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.btnPrintVoucher.ButtonStyle = ButtonStyle.Standalone;
            this.btnPrintVoucher.Height = 38;
            this.btnPrintVoucher.Name = "btnPrintVoucher";
            this.btnPrintVoucher.Values.Text = "Print Voucher";
            this.btnPrintVoucher.Enabled = false;
            this.btnPrintVoucher.TabIndex = 4;

            //
            // Add footer buttons
            //
            this.tableActions.Controls.Add(this.btnClose, 1, 0);
            this.tableActions.Controls.Add(this.btnViewLoan, 2, 0);
            this.tableActions.Controls.Add(this.btnViewSchedule, 3, 0);
            this.tableActions.Controls.Add(this.btnPrintVoucher, 4, 0);

            //
            // NewDisbursementDetailsForm
            //
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;

            this.BackColor = ThemeColors.Background;
            this.ClientSize = new Size(1148, 749);
            this.Font = new Font("Segoe UI", 9.75F);

            this.FormBorderStyle = FormBorderStyle.None;

            this.Controls.Add(this.panelBackground);

            this.Name = "NewDisbursementDetailsForm";
            this.Text = "Disbursement Details";

            this.cardPrincipal.ResumeLayout(false);
            this.cardPrincipal.PerformLayout();

            this.cardNetReleased.ResumeLayout(false);
            this.cardNetReleased.PerformLayout();

            this.cardTotalPayable.ResumeLayout(false);
            this.cardTotalPayable.PerformLayout();

            this.tableHeader.ResumeLayout(false);
            this.tableHeader.PerformLayout();

            this.tableSummary.ResumeLayout(false);

            this.tableTransaction.ResumeLayout(false);
            this.tableTransaction.PerformLayout();

            this.tableLoanInformation.ResumeLayout(false);
            this.tableLoanInformation.PerformLayout();

            this.tableFinancial.ResumeLayout(false);
            this.tableFinancial.PerformLayout();

            this.tableRepayment.ResumeLayout(false);
            this.tableRepayment.PerformLayout();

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
        private KryptonLabel lblTransactionStatus;

        // Summary cards
        private TableLayoutPanel tableSummary;

        private KryptonPanel cardPrincipal;
        private KryptonPanel cardNetReleased;
        private KryptonPanel cardTotalPayable;

        private KryptonLabel lblPrincipalTitle;
        private KryptonLabel lblNetReleasedTitle;
        private KryptonLabel lblTotalPayableTitle;

        private KryptonLabel lblPrincipal;
        private KryptonLabel lblNetReleased;
        private KryptonLabel lblTotalPayable;

        // Transaction information
        private TableLayoutPanel tableTransaction;
        private KryptonLabel lblTransactionTitle;

        private KryptonLabel lblTransactionIdTitle;
        private KryptonLabel lblReferenceNumberTitle;
        private KryptonLabel lblDisbursementDateTitle;
        private KryptonLabel lblReleaseMethodTitle;
        private KryptonLabel lblReleasedByTitle;
        private KryptonLabel lblTransactionStateTitle;

        private KryptonLabel lblTransactionId;
        private KryptonLabel lblReferenceNumber;
        private KryptonLabel lblDisbursementDate;
        private KryptonLabel lblReleaseMethod;
        private KryptonLabel lblReleasedBy;
        private KryptonLabel lblTransactionState;

        private KryptonLabel lblRemarksTitle;
        private AppTextBox txtRemarks;

        // Borrower and loan information
        private TableLayoutPanel tableLoanInformation;
        private KryptonLabel lblLoanInformationTitle;

        private KryptonLabel lblCustomerNameTitle;
        private KryptonLabel lblContactNumberTitle;
        private KryptonLabel lblLoanProductTitle;
        private KryptonLabel lblLoanTermTitle;
        private KryptonLabel lblApplicationIdTitle;
        private KryptonLabel lblLoanStatusTitle;

        private KryptonLabel lblCustomerName;
        private KryptonLabel lblContactNumber;
        private KryptonLabel lblLoanProduct;
        private KryptonLabel lblLoanTerm;
        private KryptonLabel lblApplicationId;
        private KryptonLabel lblLoanStatus;

        // Financial breakdown
        private TableLayoutPanel tableFinancial;
        private KryptonLabel lblFinancialTitle;

        private KryptonLabel lblLoanAmountTitle;
        private KryptonLabel lblTotalInterestTitle;
        private KryptonLabel lblServiceChargeTitle;
        private KryptonLabel lblNetAmountTitle;
        private KryptonLabel lblTotalAmountTitle;

        private KryptonLabel lblLoanAmount;
        private KryptonLabel lblTotalInterest;
        private KryptonLabel lblServiceCharge;
        private KryptonLabel lblNetAmount;
        private KryptonLabel lblTotalAmount;

        // Repayment information
        private TableLayoutPanel tableRepayment;
        private KryptonLabel lblRepaymentTitle;

        private KryptonLabel lblFirstPaymentDateTitle;
        private KryptonLabel lblMaturityDateTitle;
        private KryptonLabel lblMonthlyAmortizationTitle;
        private KryptonLabel lblRepaymentFrequencyTitle;

        private KryptonLabel lblFirstPaymentDate;
        private KryptonLabel lblMaturityDate;
        private KryptonLabel lblMonthlyAmortization;
        private KryptonLabel lblRepaymentFrequency;

        // Footer
        private KryptonLabel lblReadOnlyNotice;
        private TableLayoutPanel tableActions;

        private KryptonButton btnClose;
        private KryptonButton btnViewLoan;
        private KryptonButton btnViewSchedule;
        private KryptonButton btnPrintVoucher;
    }
}

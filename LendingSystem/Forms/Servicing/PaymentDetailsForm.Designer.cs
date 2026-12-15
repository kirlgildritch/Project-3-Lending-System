
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;
using LendingSystem.Controls;
using LendingSystem.Theme;

namespace LendingSystem.Forms
{
    partial class PaymentDetailsForm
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
            this.lblPaymentStatus = new KryptonLabel();

            // Payment summary
            this.panelPaymentAmount = new KryptonPanel();
            this.tablePaymentAmount = new TableLayoutPanel();

            this.lblPaymentAmountTitle = new KryptonLabel();
            this.lblPaymentAmount = new KryptonLabel();
            this.lblPaymentDateSummary = new KryptonLabel();

            // Payment breakdown
            this.tableSummary = new TableLayoutPanel();

            this.cardPrincipalPaid = new KryptonPanel();
            this.cardInterestPaid = new KryptonPanel();
            this.cardChargesPaid = new KryptonPanel();
            this.cardPenaltyPaid = new KryptonPanel();

            this.lblPrincipalPaidTitle = new KryptonLabel();
            this.lblInterestPaidTitle = new KryptonLabel();
            this.lblChargesPaidTitle = new KryptonLabel();
            this.lblPenaltyPaidTitle = new KryptonLabel();

            this.lblPrincipalPaid = new KryptonLabel();
            this.lblInterestPaid = new KryptonLabel();
            this.lblChargesPaid = new KryptonLabel();
            this.lblPenaltyPaid = new KryptonLabel();

            // Transaction information
            this.tableTransaction = new TableLayoutPanel();
            this.lblTransactionTitle = new KryptonLabel();

            this.lblPaymentIdTitle = new KryptonLabel();
            this.lblLoanIdTitle = new KryptonLabel();
            this.lblCustomerNameTitle = new KryptonLabel();
            this.lblPaymentMethodTitle = new KryptonLabel();
            this.lblReferenceNumberTitle = new KryptonLabel();
            this.lblProcessedByTitle = new KryptonLabel();

            this.lblPaymentId = new KryptonLabel();
            this.lblLoanId = new KryptonLabel();
            this.lblCustomerName = new KryptonLabel();
            this.lblPaymentMethod = new KryptonLabel();
            this.lblReferenceNumber = new KryptonLabel();
            this.lblProcessedBy = new KryptonLabel();

            this.lblRemarksTitle = new KryptonLabel();
            this.txtRemarks = new AppTextBox();

            // Payment allocation details
            this.tableAllocation = new TableLayoutPanel();

            this.lblAllocationTitle = new KryptonLabel();
            this.lblAllocationDescription = new KryptonLabel();
            this.dgvPaymentAllocationDetails = new KryptonDataGridView();

            this.lblAllocationCount = new KryptonLabel();
            this.lblTotalAllocated = new KryptonLabel();

            // Footer
            this.lblReadOnlyNotice = new KryptonLabel();
            this.tableActions = new TableLayoutPanel();

            this.btnClose = new KryptonButton();
            this.btnViewLoan = new KryptonButton();
            this.btnPrintReceipt = new KryptonButton();

            ((ISupportInitialize)this.dgvPaymentAllocationDetails).BeginInit();

            this.panelBackground.SuspendLayout();
            this.tableMain.SuspendLayout();
            this.tableHeader.SuspendLayout();

            this.panelPaymentAmount.SuspendLayout();
            this.tablePaymentAmount.SuspendLayout();
            this.tableSummary.SuspendLayout();

            this.cardPrincipalPaid.SuspendLayout();
            this.cardInterestPaid.SuspendLayout();
            this.cardChargesPaid.SuspendLayout();
            this.cardPenaltyPaid.SuspendLayout();

            this.tableTransaction.SuspendLayout();
            this.tableAllocation.SuspendLayout();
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

            this.tableMain.RowCount = 7;

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 108F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 140F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 210F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 344F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 340F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 34F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 60F));

            this.tableMain.Dock = DockStyle.Top;
            this.tableMain.Height = 1236;
            this.tableMain.Margin = new Padding(0);
            this.tableMain.Name = "tableMain";

            this.tableMain.Controls.Add(this.tableHeader, 0, 0);
            this.tableMain.Controls.Add(this.panelPaymentAmount, 0, 1);
            this.tableMain.Controls.Add(this.tableSummary, 0, 2);
            this.tableMain.Controls.Add(this.tableTransaction, 0, 3);
            this.tableMain.Controls.Add(this.tableAllocation, 0, 4);
            this.tableMain.Controls.Add(this.lblReadOnlyNotice, 0, 5);
            this.tableMain.Controls.Add(this.tableActions, 0, 6);

            //
            // tableHeader
            //
            this.tableHeader.ColumnCount = 2;

            this.tableHeader.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 75F));

            this.tableHeader.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 25F));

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

            this.btnBack.Values.Text =
                "← Back to Payment Processing";

            this.btnBack.TabIndex = 0;

            //
            // lblTitle
            //
            this.lblTitle.LabelStyle = LabelStyle.TitlePanel;
            this.lblTitle.Dock = DockStyle.Fill;
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Values.Text = "Payment Details #—";

            //
            // lblLoanDescription
            //
            this.lblLoanDescription.LabelStyle = LabelStyle.Custom2;
            this.lblLoanDescription.Dock = DockStyle.Fill;
            this.lblLoanDescription.Name = "lblLoanDescription";

            this.lblLoanDescription.Values.Text =
                "Loan #— · Borrower name";

            //
            // lblPaymentStatus
            //
            this.lblPaymentStatus.LabelStyle = LabelStyle.Custom1;
            this.lblPaymentStatus.Anchor = AnchorStyles.Right;

            this.lblPaymentStatus.StateCommon.ShortText.Color1 =
                ThemeColors.TextSecondary;

            this.lblPaymentStatus.Name = "lblPaymentStatus";
            this.lblPaymentStatus.Values.Text = "Not loaded";

            this.tableHeader.Controls.Add(this.btnBack, 0, 0);
            this.tableHeader.SetColumnSpan(this.btnBack, 2);

            this.tableHeader.Controls.Add(this.lblTitle, 0, 1);
            this.tableHeader.Controls.Add(this.lblLoanDescription, 0, 2);

            this.tableHeader.Controls.Add(this.lblPaymentStatus, 1, 1);
            this.tableHeader.SetRowSpan(this.lblPaymentStatus, 2);

            //
            // panelPaymentAmount
            //
            this.panelPaymentAmount.Dock = DockStyle.Fill;

            this.panelPaymentAmount.PanelBackStyle =
                PaletteBackStyle.PanelAlternate;

            this.panelPaymentAmount.Padding =
                new Padding(16, 12, 16, 12);

            this.panelPaymentAmount.Margin =
                new Padding(0, 0, 0, 12);

            this.panelPaymentAmount.Name = "panelPaymentAmount";

            this.panelPaymentAmount.Controls.Add(
                this.tablePaymentAmount);

            //
            // tablePaymentAmount
            //
            this.tablePaymentAmount.ColumnCount = 1;

            this.tablePaymentAmount.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.tablePaymentAmount.RowCount = 3;

            this.tablePaymentAmount.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F));

            this.tablePaymentAmount.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 50F));

            this.tablePaymentAmount.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tablePaymentAmount.Dock = DockStyle.Fill;
            this.tablePaymentAmount.Margin = new Padding(0);
            this.tablePaymentAmount.Name = "tablePaymentAmount";

            //
            // lblPaymentAmountTitle
            //
            this.lblPaymentAmountTitle.LabelStyle = LabelStyle.Custom2;
            this.lblPaymentAmountTitle.Anchor = AnchorStyles.None;
            this.lblPaymentAmountTitle.Name = "lblPaymentAmountTitle";

            this.lblPaymentAmountTitle.Values.Text =
                "Total payment received";

            //
            // lblPaymentAmount
            //
            this.lblPaymentAmount.LabelStyle = LabelStyle.BoldPanel;
            this.lblPaymentAmount.Anchor = AnchorStyles.None;

            this.lblPaymentAmount.StateCommon.ShortText.Color1 =
                ThemeColors.Primary;

            this.lblPaymentAmount.StateCommon.ShortText.Font =
                new Font("Segoe UI", 28F, FontStyle.Bold);

            this.lblPaymentAmount.Name = "lblPaymentAmount";
            this.lblPaymentAmount.Values.Text = "—";

            //
            // lblPaymentDateSummary
            //
            this.lblPaymentDateSummary.LabelStyle = LabelStyle.Custom2;
            this.lblPaymentDateSummary.Anchor = AnchorStyles.None;
            this.lblPaymentDateSummary.Name = "lblPaymentDateSummary";
            this.lblPaymentDateSummary.Values.Text = "Payment date: —";

            this.tablePaymentAmount.Controls.Add(
                this.lblPaymentAmountTitle, 0, 0);

            this.tablePaymentAmount.Controls.Add(
                this.lblPaymentAmount, 0, 1);

            this.tablePaymentAmount.Controls.Add(
                this.lblPaymentDateSummary, 0, 2);

            //
            // tableSummary
            //
            this.tableSummary.ColumnCount = 2;

            this.tableSummary.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            this.tableSummary.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            this.tableSummary.RowCount = 2;

            this.tableSummary.RowStyles.Add(
                new RowStyle(SizeType.Percent, 50F));

            this.tableSummary.RowStyles.Add(
                new RowStyle(SizeType.Percent, 50F));

            this.tableSummary.Dock = DockStyle.Fill;
            this.tableSummary.Margin = new Padding(0, 0, 0, 12);
            this.tableSummary.Name = "tableSummary";

            //
            // cardPrincipalPaid
            //
            this.cardPrincipalPaid.Dock = DockStyle.Fill;

            this.cardPrincipalPaid.PanelBackStyle =
                PaletteBackStyle.PanelAlternate;

            this.cardPrincipalPaid.Margin =
                new Padding(0, 0, 6, 6);

            this.cardPrincipalPaid.Name = "cardPrincipalPaid";

            this.lblPrincipalPaidTitle.LabelStyle = LabelStyle.Custom2;
            this.lblPrincipalPaidTitle.Location = new Point(16, 12);
            this.lblPrincipalPaidTitle.Name = "lblPrincipalPaidTitle";
            this.lblPrincipalPaidTitle.Values.Text = "Principal paid";

            this.lblPrincipalPaid.LabelStyle = LabelStyle.BoldPanel;
            this.lblPrincipalPaid.Location = new Point(16, 36);
            this.lblPrincipalPaid.Name = "lblPrincipalPaid";
            this.lblPrincipalPaid.Values.Text = "—";

            this.cardPrincipalPaid.Controls.Add(this.lblPrincipalPaidTitle);
            this.cardPrincipalPaid.Controls.Add(this.lblPrincipalPaid);

            //
            // cardInterestPaid
            //
            this.cardInterestPaid.Dock = DockStyle.Fill;

            this.cardInterestPaid.PanelBackStyle =
                PaletteBackStyle.PanelAlternate;

            this.cardInterestPaid.Margin =
                new Padding(6, 0, 0, 6);

            this.cardInterestPaid.Name = "cardInterestPaid";

            this.lblInterestPaidTitle.LabelStyle = LabelStyle.Custom2;
            this.lblInterestPaidTitle.Location = new Point(16, 12);
            this.lblInterestPaidTitle.Name = "lblInterestPaidTitle";
            this.lblInterestPaidTitle.Values.Text = "Interest paid";

            this.lblInterestPaid.LabelStyle = LabelStyle.BoldPanel;
            this.lblInterestPaid.Location = new Point(16, 36);
            this.lblInterestPaid.Name = "lblInterestPaid";
            this.lblInterestPaid.Values.Text = "—";

            this.cardInterestPaid.Controls.Add(this.lblInterestPaidTitle);
            this.cardInterestPaid.Controls.Add(this.lblInterestPaid);

            //
            // cardChargesPaid
            //
            this.cardChargesPaid.Dock = DockStyle.Fill;

            this.cardChargesPaid.PanelBackStyle =
                PaletteBackStyle.PanelAlternate;

            this.cardChargesPaid.Margin =
                new Padding(0, 6, 6, 0);

            this.cardChargesPaid.Name = "cardChargesPaid";

            this.lblChargesPaidTitle.LabelStyle = LabelStyle.Custom2;
            this.lblChargesPaidTitle.Location = new Point(16, 12);
            this.lblChargesPaidTitle.Name = "lblChargesPaidTitle";
            this.lblChargesPaidTitle.Values.Text = "Charges paid";

            this.lblChargesPaid.LabelStyle = LabelStyle.BoldPanel;
            this.lblChargesPaid.Location = new Point(16, 36);
            this.lblChargesPaid.Name = "lblChargesPaid";
            this.lblChargesPaid.Values.Text = "—";

            this.cardChargesPaid.Controls.Add(this.lblChargesPaidTitle);
            this.cardChargesPaid.Controls.Add(this.lblChargesPaid);

            //
            // cardPenaltyPaid
            //
            this.cardPenaltyPaid.Dock = DockStyle.Fill;

            this.cardPenaltyPaid.PanelBackStyle =
                PaletteBackStyle.PanelAlternate;

            this.cardPenaltyPaid.Margin =
                new Padding(6, 6, 0, 0);

            this.cardPenaltyPaid.Name = "cardPenaltyPaid";

            this.lblPenaltyPaidTitle.LabelStyle = LabelStyle.Custom2;
            this.lblPenaltyPaidTitle.Location = new Point(16, 12);
            this.lblPenaltyPaidTitle.Name = "lblPenaltyPaidTitle";
            this.lblPenaltyPaidTitle.Values.Text = "Penalty paid";

            this.lblPenaltyPaid.LabelStyle = LabelStyle.BoldPanel;
            this.lblPenaltyPaid.Location = new Point(16, 36);
            this.lblPenaltyPaid.Name = "lblPenaltyPaid";
            this.lblPenaltyPaid.Values.Text = "—";

            this.cardPenaltyPaid.StateCommon.Color1 =
                ThemeColors.Surface;

            this.cardPenaltyPaid.Controls.Add(this.lblPenaltyPaidTitle);
            this.cardPenaltyPaid.Controls.Add(this.lblPenaltyPaid);

            //
            // Add summary cards
            //
            this.tableSummary.Controls.Add(this.cardPrincipalPaid, 0, 0);
            this.tableSummary.Controls.Add(this.cardInterestPaid, 1, 0);
            this.tableSummary.Controls.Add(this.cardChargesPaid, 0, 1);
            this.tableSummary.Controls.Add(this.cardPenaltyPaid, 1, 1);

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
            // lblTransactionTitle
            //
            this.lblTransactionTitle.LabelStyle = LabelStyle.Custom1;
            this.lblTransactionTitle.Dock = DockStyle.Fill;
            this.lblTransactionTitle.Name = "lblTransactionTitle";

            this.lblTransactionTitle.Values.Text =
                "Transaction information";

            //
            // Payment ID
            //
            this.lblPaymentIdTitle.LabelStyle = LabelStyle.Custom2;
            this.lblPaymentIdTitle.Dock = DockStyle.Fill;
            this.lblPaymentIdTitle.Name = "lblPaymentIdTitle";
            this.lblPaymentIdTitle.Values.Text = "Payment ID";

            this.lblPaymentId.Dock = DockStyle.Fill;
            this.lblPaymentId.Name = "lblPaymentId";
            this.lblPaymentId.Values.Text = "—";

            //
            // Loan ID
            //
            this.lblLoanIdTitle.LabelStyle = LabelStyle.Custom2;
            this.lblLoanIdTitle.Dock = DockStyle.Fill;
            this.lblLoanIdTitle.Name = "lblLoanIdTitle";
            this.lblLoanIdTitle.Values.Text = "Loan ID";

            this.lblLoanId.Dock = DockStyle.Fill;
            this.lblLoanId.Name = "lblLoanId";
            this.lblLoanId.Values.Text = "—";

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
            // Payment method
            //
            this.lblPaymentMethodTitle.LabelStyle = LabelStyle.Custom2;
            this.lblPaymentMethodTitle.Dock = DockStyle.Fill;
            this.lblPaymentMethodTitle.Name = "lblPaymentMethodTitle";
            this.lblPaymentMethodTitle.Values.Text = "Payment method";

            this.lblPaymentMethod.Dock = DockStyle.Fill;
            this.lblPaymentMethod.Name = "lblPaymentMethod";
            this.lblPaymentMethod.Values.Text = "—";

            //
            // Reference number
            //
            this.lblReferenceNumberTitle.LabelStyle = LabelStyle.Custom2;
            this.lblReferenceNumberTitle.Dock = DockStyle.Fill;

            this.lblReferenceNumberTitle.Name =
                "lblReferenceNumberTitle";

            this.lblReferenceNumberTitle.Values.Text =
                "Reference number";

            this.lblReferenceNumber.Dock = DockStyle.Fill;
            this.lblReferenceNumber.Name = "lblReferenceNumber";
            this.lblReferenceNumber.Values.Text = "—";

            //
            // Processed by
            //
            this.lblProcessedByTitle.LabelStyle = LabelStyle.Custom2;
            this.lblProcessedByTitle.Dock = DockStyle.Fill;
            this.lblProcessedByTitle.Name = "lblProcessedByTitle";
            this.lblProcessedByTitle.Values.Text = "Processed by";

            this.lblProcessedBy.Dock = DockStyle.Fill;
            this.lblProcessedBy.Name = "lblProcessedBy";
            this.lblProcessedBy.Values.Text = "—";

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
            this.tableTransaction.Controls.Add(
                this.lblTransactionTitle, 0, 0);

            this.tableTransaction.SetColumnSpan(
                this.lblTransactionTitle, 2);

            this.tableTransaction.Controls.Add(this.lblPaymentIdTitle, 0, 1);
            this.tableTransaction.Controls.Add(this.lblPaymentId, 0, 2);

            this.tableTransaction.Controls.Add(this.lblLoanIdTitle, 1, 1);
            this.tableTransaction.Controls.Add(this.lblLoanId, 1, 2);

            this.tableTransaction.Controls.Add(this.lblCustomerNameTitle, 0, 3);
            this.tableTransaction.Controls.Add(this.lblCustomerName, 0, 4);

            this.tableTransaction.Controls.Add(this.lblPaymentMethodTitle, 1, 3);
            this.tableTransaction.Controls.Add(this.lblPaymentMethod, 1, 4);

            this.tableTransaction.Controls.Add(
                this.lblReferenceNumberTitle, 0, 5);

            this.tableTransaction.Controls.Add(
                this.lblReferenceNumber, 0, 6);

            this.tableTransaction.Controls.Add(this.lblProcessedByTitle, 1, 5);
            this.tableTransaction.Controls.Add(this.lblProcessedBy, 1, 6);

            this.tableTransaction.Controls.Add(this.lblRemarksTitle, 0, 7);
            this.tableTransaction.SetColumnSpan(this.lblRemarksTitle, 2);

            this.tableTransaction.Controls.Add(this.txtRemarks, 0, 8);
            this.tableTransaction.SetColumnSpan(this.txtRemarks, 2);

            //
            // tableAllocation
            //
            this.tableAllocation.BackColor = ThemeColors.Surface;
            this.tableAllocation.ColumnCount = 1;

            this.tableAllocation.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.tableAllocation.RowCount = 5;

            this.tableAllocation.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 36F));

            this.tableAllocation.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 28F));

            this.tableAllocation.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableAllocation.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 28F));

            this.tableAllocation.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 46F));

            this.tableAllocation.Dock = DockStyle.Fill;
            this.tableAllocation.Padding = new Padding(16, 12, 16, 12);
            this.tableAllocation.Margin = new Padding(0, 0, 0, 12);
            this.tableAllocation.Name = "tableAllocation";

            //
            // lblAllocationTitle
            //
            this.lblAllocationTitle.LabelStyle = LabelStyle.Custom1;
            this.lblAllocationTitle.Dock = DockStyle.Fill;
            this.lblAllocationTitle.Name = "lblAllocationTitle";

            this.lblAllocationTitle.Values.Text =
                "Payment allocation details";

            //
            // lblAllocationDescription
            //
            this.lblAllocationDescription.LabelStyle = LabelStyle.Custom2;
            this.lblAllocationDescription.Dock = DockStyle.Fill;
            this.lblAllocationDescription.Name = "lblAllocationDescription";

            this.lblAllocationDescription.Values.Text =
                "Recorded distribution of payment across loan installments.";

            //
            // dgvPaymentAllocationDetails
            //
            this.dgvPaymentAllocationDetails.AllowUserToAddRows = false;
            this.dgvPaymentAllocationDetails.AllowUserToDeleteRows = false;
            this.dgvPaymentAllocationDetails.AllowUserToResizeRows = false;

            this.dgvPaymentAllocationDetails.AutoGenerateColumns = false;

            this.dgvPaymentAllocationDetails.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            this.dgvPaymentAllocationDetails.BorderStyle =
                BorderStyle.None;

            this.dgvPaymentAllocationDetails.Dock = DockStyle.Fill;
            this.dgvPaymentAllocationDetails.MultiSelect = false;
            this.dgvPaymentAllocationDetails.ReadOnly = true;
            this.dgvPaymentAllocationDetails.RowHeadersVisible = false;

            this.dgvPaymentAllocationDetails.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            this.dgvPaymentAllocationDetails.RowTemplate.Height = 36;

            this.dgvPaymentAllocationDetails.ColumnHeadersHeight = 38;

            this.dgvPaymentAllocationDetails.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            this.dgvPaymentAllocationDetails.Margin =
                new Padding(3, 8, 3, 3);

            this.dgvPaymentAllocationDetails.Name =
                "dgvPaymentAllocationDetails";

            this.dgvPaymentAllocationDetails.TabIndex = 1;

            this.dgvPaymentAllocationDetails.Columns.AddRange(
                new DataGridViewColumn[]
                {
                    new KryptonDataGridViewTextBoxColumn
                    {
                        Name = "InstallmentNumber",
                        DataPropertyName = "InstallmentNumber",
                        HeaderText = "Installment",
                        MinimumWidth = 85,
                        FillWeight = 12F,
                        ReadOnly = true,
                        SortMode = DataGridViewColumnSortMode.NotSortable
                    },
                    new KryptonDataGridViewTextBoxColumn
                    {
                        Name = "DueDate",
                        DataPropertyName = "DueDate",
                        HeaderText = "Due date",
                        MinimumWidth = 100,
                        FillWeight = 16F,
                        DefaultCellStyle = new DataGridViewCellStyle
                        {
                            Format = "MMM dd, yyyy"
                        },
                        ReadOnly = true
                    },
                    new KryptonDataGridViewTextBoxColumn
                    {
                        Name = "ServiceChargePaid",
                        DataPropertyName = "ServiceChargePaid",
                        HeaderText = "Service charge",
                        MinimumWidth = 110,
                        FillWeight = 18F,
                        DefaultCellStyle = new DataGridViewCellStyle
                        {
                            Format = "\"₱\"#,##0.00",
                            Alignment =
                                DataGridViewContentAlignment.MiddleRight
                        },
                        ReadOnly = true
                    },
                    new KryptonDataGridViewTextBoxColumn
                    {
                        Name = "InterestPaid",
                        DataPropertyName = "InterestPaid",
                        HeaderText = "Interest paid",
                        MinimumWidth = 100,
                        FillWeight = 16F,
                        DefaultCellStyle = new DataGridViewCellStyle
                        {
                            Format = "\"₱\"#,##0.00",
                            Alignment =
                                DataGridViewContentAlignment.MiddleRight
                        },
                        ReadOnly = true
                    },
                    new KryptonDataGridViewTextBoxColumn
                    {
                        Name = "PrincipalPaid",
                        DataPropertyName = "PrincipalPaid",
                        HeaderText = "Principal paid",
                        MinimumWidth = 110,
                        FillWeight = 18F,
                        DefaultCellStyle = new DataGridViewCellStyle
                        {
                            Format = "\"₱\"#,##0.00",
                            Alignment =
                                DataGridViewContentAlignment.MiddleRight
                        },
                        ReadOnly = true
                    },
                    new KryptonDataGridViewTextBoxColumn
                    {
                        Name = "AllocationAmount",
                        DataPropertyName = "AllocationAmount",
                        HeaderText = "Allocated amount",
                        MinimumWidth = 130,
                        FillWeight = 20F,
                        DefaultCellStyle = new DataGridViewCellStyle
                        {
                            Format = "\"₱\"#,##0.00",
                            Alignment =
                                DataGridViewContentAlignment.MiddleRight
                        },
                        ReadOnly = true
                    }
                });

            //
            // lblAllocationCount
            //
            this.lblAllocationCount.LabelStyle = LabelStyle.Custom2;
            this.lblAllocationCount.Anchor = AnchorStyles.Left;
            this.lblAllocationCount.Name = "lblAllocationCount";

            this.lblAllocationCount.Values.Text =
                "Allocation details not loaded.";

            //
            // lblTotalAllocated
            //
            this.lblTotalAllocated.LabelStyle = LabelStyle.BoldPanel;
            this.lblTotalAllocated.Anchor = AnchorStyles.Right;

            this.lblTotalAllocated.StateCommon.ShortText.Color1 =
                ThemeColors.Primary;

            this.lblTotalAllocated.Name = "lblTotalAllocated";
            this.lblTotalAllocated.Values.Text = "Total allocated: —";

            //
            // Add allocation controls
            //
            this.tableAllocation.Controls.Add(
                this.lblAllocationTitle, 0, 0);

            this.tableAllocation.Controls.Add(
                this.lblAllocationDescription, 0, 1);

            this.tableAllocation.Controls.Add(
                this.dgvPaymentAllocationDetails, 0, 2);

            this.tableAllocation.Controls.Add(
                this.lblAllocationCount, 0, 3);

            this.tableAllocation.Controls.Add(
                this.lblTotalAllocated, 0, 4);

            //
            // lblReadOnlyNotice
            //
            this.lblReadOnlyNotice.LabelStyle = LabelStyle.Custom2;
            this.lblReadOnlyNotice.Dock = DockStyle.Fill;
            this.lblReadOnlyNotice.Name = "lblReadOnlyNotice";

            this.lblReadOnlyNotice.Values.Text =
                "Recorded payment transactions are read-only.";

            //
            // tableActions
            //
            this.tableActions.ColumnCount = 4;

            this.tableActions.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.tableActions.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 110F));

            this.tableActions.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 185F));

            this.tableActions.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 160F));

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
            this.btnClose.TabIndex = 2;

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
            this.btnViewLoan.TabIndex = 3;

            //
            // btnPrintReceipt
            //
            this.btnPrintReceipt.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.btnPrintReceipt.ButtonStyle = ButtonStyle.Standalone;
            this.btnPrintReceipt.Height = 38;
            this.btnPrintReceipt.Name = "btnPrintReceipt";
            this.btnPrintReceipt.Values.Text = "Print Receipt";
            this.btnPrintReceipt.Enabled = false;
            this.btnPrintReceipt.TabIndex = 4;

            //
            // Add footer actions
            //
            this.tableActions.Controls.Add(this.btnClose, 1, 0);
            this.tableActions.Controls.Add(this.btnViewLoan, 2, 0);
            this.tableActions.Controls.Add(this.btnPrintReceipt, 3, 0);

            //
            // PaymentDetailsForm
            //
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;

            this.BackColor = ThemeColors.Background;
            this.ClientSize = new Size(1148, 749);
            this.Font = new Font("Segoe UI", 9.75F);

            this.FormBorderStyle = FormBorderStyle.None;

            this.Controls.Add(this.panelBackground);

            this.Name = "PaymentDetailsForm";
            this.Text = "Payment Details";

            ((ISupportInitialize)this.dgvPaymentAllocationDetails).EndInit();

            this.tableHeader.ResumeLayout(false);
            this.tableHeader.PerformLayout();

            this.tablePaymentAmount.ResumeLayout(false);
            this.tablePaymentAmount.PerformLayout();

            this.panelPaymentAmount.ResumeLayout(false);

            this.cardPrincipalPaid.ResumeLayout(false);
            this.cardPrincipalPaid.PerformLayout();

            this.cardInterestPaid.ResumeLayout(false);
            this.cardInterestPaid.PerformLayout();

            this.cardChargesPaid.ResumeLayout(false);
            this.cardChargesPaid.PerformLayout();

            this.cardPenaltyPaid.ResumeLayout(false);
            this.cardPenaltyPaid.PerformLayout();

            this.tableSummary.ResumeLayout(false);

            this.tableTransaction.ResumeLayout(false);
            this.tableTransaction.PerformLayout();

            this.tableAllocation.ResumeLayout(false);
            this.tableAllocation.PerformLayout();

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
        private KryptonLabel lblPaymentStatus;

        // Payment summary
        private KryptonPanel panelPaymentAmount;
        private TableLayoutPanel tablePaymentAmount;

        private KryptonLabel lblPaymentAmountTitle;
        private KryptonLabel lblPaymentAmount;
        private KryptonLabel lblPaymentDateSummary;

        // Payment breakdown
        private TableLayoutPanel tableSummary;

        private KryptonPanel cardPrincipalPaid;
        private KryptonPanel cardInterestPaid;
        private KryptonPanel cardChargesPaid;
        private KryptonPanel cardPenaltyPaid;

        private KryptonLabel lblPrincipalPaidTitle;
        private KryptonLabel lblInterestPaidTitle;
        private KryptonLabel lblChargesPaidTitle;
        private KryptonLabel lblPenaltyPaidTitle;

        private KryptonLabel lblPrincipalPaid;
        private KryptonLabel lblInterestPaid;
        private KryptonLabel lblChargesPaid;
        private KryptonLabel lblPenaltyPaid;

        // Transaction information
        private TableLayoutPanel tableTransaction;
        private KryptonLabel lblTransactionTitle;

        private KryptonLabel lblPaymentIdTitle;
        private KryptonLabel lblLoanIdTitle;
        private KryptonLabel lblCustomerNameTitle;
        private KryptonLabel lblPaymentMethodTitle;
        private KryptonLabel lblReferenceNumberTitle;
        private KryptonLabel lblProcessedByTitle;

        private KryptonLabel lblPaymentId;
        private KryptonLabel lblLoanId;
        private KryptonLabel lblCustomerName;
        private KryptonLabel lblPaymentMethod;
        private KryptonLabel lblReferenceNumber;
        private KryptonLabel lblProcessedBy;

        private KryptonLabel lblRemarksTitle;
        private AppTextBox txtRemarks;

        // Payment allocation details
        private TableLayoutPanel tableAllocation;

        private KryptonLabel lblAllocationTitle;
        private KryptonLabel lblAllocationDescription;

        private KryptonDataGridView dgvPaymentAllocationDetails;

        private KryptonLabel lblAllocationCount;
        private KryptonLabel lblTotalAllocated;

        // Footer
        private KryptonLabel lblReadOnlyNotice;
        private TableLayoutPanel tableActions;

        private KryptonButton btnClose;
        private KryptonButton btnViewLoan;
        private KryptonButton btnPrintReceipt;
    }
}

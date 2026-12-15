
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;
using LendingSystem.Controls;
using LendingSystem.Theme;

namespace LendingSystem.Forms.LoanApplications
{
    partial class ReviewOnlineSubmissionForm
    {
        private IContainer components = null;

        private Panel panelBackground;
        private TableLayoutPanel tableMain;
        private TableLayoutPanel tableHeader;
        private KryptonLabel lblTitle;
        private KryptonButton btnViewHistory;
        private Label lblReference;
        private KryptonLabel lblStatus;
        private TableLayoutPanel tableSummary;
        private TableLayoutPanel cardRequestedAmount;
        private KryptonLabel lblRequestedAmountTitle;
        private KryptonLabel lblRequestedAmount;
        private TableLayoutPanel cardLoanTerm;
        private KryptonLabel lblLoanTermTitle;
        private KryptonLabel lblLoanTerm;
        private TableLayoutPanel cardIncome;
        private KryptonLabel lblIncomeTitle;
        private KryptonLabel lblIncome;
        private TableLayoutPanel tableBorrower;
        private KryptonLabel lblBorrowerTitle;
        private KryptonLabel lblBorrowerNameTitle;
        private Label lblBorrowerName;
        private KryptonLabel lblContactTitle;
        private Label lblContact;
        private KryptonLabel lblEmailTitle;
        private Label lblEmail;
        private KryptonLabel lblAddressTitle;
        private Label lblAddress;
        private KryptonLabel lblEmploymentTitle;
        private Label lblEmployment;
        private KryptonLabel lblOccupationTitle;
        private Label lblOccupation;
        private KryptonLabel lblEmployerTitle;
        private Label lblEmployer;
        private KryptonLabel lblEmploymentDateTitle;
        private Label lblEmploymentDate;
        private TableLayoutPanel tableLoan;
        private KryptonLabel lblLoanTitle;
        private KryptonLabel lblProductTitle;
        private Label lblProduct;
        private KryptonLabel lblPurposeTitle;
        private Label lblPurpose;
        private KryptonLabel lblReleaseTitle;
        private Label lblRelease;
        private KryptonLabel lblSubmittedTitle;
        private Label lblSubmitted;
        private KryptonLabel lblExpensesTitle;
        private Label lblExpenses;
        private KryptonLabel lblAfterExpensesTitle;
        private Label lblAfterExpenses;
        private TableLayoutPanel tableCollateral;
        private KryptonLabel lblCollateralTitle;
        private KryptonLabel lblCollateralDescriptionTitle;
        private Label lblCollateralDescription;
        private KryptonLabel lblEstimatedValueTitle;
        private Label lblEstimatedValue;
        private KryptonLabel lblOwnerTitle;
        private Label lblOwner;
        private TableLayoutPanel tableVerification;
        private KryptonLabel lblVerification;
        private Label lblLinkedCustomer;
        private KryptonDataGridView dgvComparison;
        private DataGridViewTextBoxColumn colField;
        private DataGridViewTextBoxColumn colPortal;
        private DataGridViewTextBoxColumn colCustomer;
        private DataGridViewTextBoxColumn colComparison;
        private AppComboBox cmbCustomer;
        private KryptonButton btnFindCustomer;
        private KryptonButton btnCreateCustomer;
        private KryptonCheckBox chkIdentityVerified;
        private TableLayoutPanel tableRemarks;
        private KryptonLabel lblRemarks;
        private KryptonTextBox txtRemarks;
        private TableLayoutPanel tableActions;
        private KryptonButton btnClose;
        private KryptonButton btnReject;
        private KryptonButton btnNeedsRevision;
        private KryptonButton btnConvert;
        private KryptonButton btnStartReview;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelBackground = new Panel();
            this.tableMain = new TableLayoutPanel();
            this.tableHeader = new TableLayoutPanel();
            this.lblTitle = new KryptonLabel();
            this.btnViewHistory = new KryptonButton();
            this.lblReference = new Label();
            this.lblStatus = new KryptonLabel();
            this.tableSummary = new TableLayoutPanel();
            this.cardRequestedAmount = new TableLayoutPanel();
            this.lblRequestedAmountTitle = new KryptonLabel();
            this.lblRequestedAmount = new KryptonLabel();
            this.cardLoanTerm = new TableLayoutPanel();
            this.lblLoanTermTitle = new KryptonLabel();
            this.lblLoanTerm = new KryptonLabel();
            this.cardIncome = new TableLayoutPanel();
            this.lblIncomeTitle = new KryptonLabel();
            this.lblIncome = new KryptonLabel();
            this.tableBorrower = new TableLayoutPanel();
            this.lblBorrowerTitle = new KryptonLabel();
            this.lblBorrowerNameTitle = new KryptonLabel();
            this.lblBorrowerName = new Label();
            this.lblContactTitle = new KryptonLabel();
            this.lblContact = new Label();
            this.lblEmailTitle = new KryptonLabel();
            this.lblEmail = new Label();
            this.lblAddressTitle = new KryptonLabel();
            this.lblAddress = new Label();
            this.lblEmploymentTitle = new KryptonLabel();
            this.lblEmployment = new Label();
            this.lblOccupationTitle = new KryptonLabel();
            this.lblOccupation = new Label();
            this.lblEmployerTitle = new KryptonLabel();
            this.lblEmployer = new Label();
            this.lblEmploymentDateTitle = new KryptonLabel();
            this.lblEmploymentDate = new Label();
            this.tableLoan = new TableLayoutPanel();
            this.lblLoanTitle = new KryptonLabel();
            this.lblProductTitle = new KryptonLabel();
            this.lblProduct = new Label();
            this.lblPurposeTitle = new KryptonLabel();
            this.lblPurpose = new Label();
            this.lblReleaseTitle = new KryptonLabel();
            this.lblRelease = new Label();
            this.lblSubmittedTitle = new KryptonLabel();
            this.lblSubmitted = new Label();
            this.lblExpensesTitle = new KryptonLabel();
            this.lblExpenses = new Label();
            this.lblAfterExpensesTitle = new KryptonLabel();
            this.lblAfterExpenses = new Label();
            this.tableCollateral = new TableLayoutPanel();
            this.lblCollateralTitle = new KryptonLabel();
            this.lblCollateralDescriptionTitle = new KryptonLabel();
            this.lblCollateralDescription = new Label();
            this.lblEstimatedValueTitle = new KryptonLabel();
            this.lblEstimatedValue = new Label();
            this.lblOwnerTitle = new KryptonLabel();
            this.lblOwner = new Label();
            this.tableVerification = new TableLayoutPanel();
            this.lblVerification = new KryptonLabel();
            this.lblLinkedCustomer = new Label();
            this.dgvComparison = new KryptonDataGridView();
            this.colField = new DataGridViewTextBoxColumn();
            this.colPortal = new DataGridViewTextBoxColumn();
            this.colCustomer = new DataGridViewTextBoxColumn();
            this.colComparison = new DataGridViewTextBoxColumn();
            this.cmbCustomer = new AppComboBox();
            this.btnFindCustomer = new KryptonButton();
            this.btnCreateCustomer = new KryptonButton();
            this.chkIdentityVerified = new KryptonCheckBox();
            this.tableRemarks = new TableLayoutPanel();
            this.lblRemarks = new KryptonLabel();
            this.txtRemarks = new KryptonTextBox();
            this.tableActions = new TableLayoutPanel();
            this.btnClose = new KryptonButton();
            this.btnReject = new KryptonButton();
            this.btnNeedsRevision = new KryptonButton();
            this.btnConvert = new KryptonButton();
            this.btnStartReview = new KryptonButton();
            this.panelBackground.SuspendLayout();
            this.tableMain.SuspendLayout();
            this.tableHeader.SuspendLayout();
            this.tableSummary.SuspendLayout();
            this.cardRequestedAmount.SuspendLayout();
            this.cardLoanTerm.SuspendLayout();
            this.cardIncome.SuspendLayout();
            this.tableBorrower.SuspendLayout();
            this.tableLoan.SuspendLayout();
            this.tableCollateral.SuspendLayout();
            this.tableVerification.SuspendLayout();
            this.tableRemarks.SuspendLayout();
            this.tableActions.SuspendLayout();
            this.SuspendLayout();

            // panelBackground
            this.panelBackground.Name = "panelBackground";
            this.panelBackground.Dock = DockStyle.Fill;
            this.panelBackground.AutoScroll = true;
            this.panelBackground.Padding = new Padding(22, 12, 22, 0);

            // tableMain
            this.tableMain.Name = "tableMain";
            this.tableMain.AutoSize = true;
            this.tableMain.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.tableMain.Dock = DockStyle.Top;
            this.tableMain.Margin = new Padding(0);
            this.tableMain.ColumnCount = 1;
            this.tableMain.RowCount = 7;
            this.panelBackground.Controls.Add(this.tableMain);
            this.tableMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tableMain.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.tableMain.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.tableMain.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.tableMain.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.tableMain.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.tableMain.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.tableMain.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // tableHeader
            this.tableHeader.Name = "tableHeader";
            this.tableHeader.AutoSize = true;
            this.tableHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.tableHeader.Dock = DockStyle.Fill;
            this.tableHeader.Margin = new Padding(0, 0, 0, 8);
            this.tableHeader.ColumnCount = 2;
            this.tableHeader.RowCount = 2;
            this.tableMain.Controls.Add(this.tableHeader, 0, 0);
            this.tableHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tableHeader.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            this.tableHeader.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.tableHeader.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // lblTitle
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.LabelStyle = LabelStyle.TitlePanel;
            this.lblTitle.Anchor = AnchorStyles.Left;
            this.lblTitle.Values.Text = "Review Online Submission";
            this.tableHeader.Controls.Add(this.lblTitle, 0, 0);

            // btnViewHistory
            this.btnViewHistory.Name = "btnViewHistory";
            this.btnViewHistory.ButtonStyle = ButtonStyle.Alternate;
            this.btnViewHistory.Size = new Size(142, 38);
            this.btnViewHistory.Anchor = AnchorStyles.Right;
            this.btnViewHistory.Values.Text = "View History";
            this.tableHeader.Controls.Add(this.btnViewHistory, 1, 0);

            // lblReference
            this.lblReference.Name = "lblReference";
            this.lblReference.AutoSize = true;
            this.lblReference.Dock = DockStyle.Fill;
            this.lblReference.ForeColor = ThemeColors.TextPrimary;
            this.lblReference.UseMnemonic = false;
            this.lblReference.Margin = new Padding(6, 0, 12, 8);
            this.lblReference.Text = "—";
            this.tableHeader.Controls.Add(this.lblReference, 0, 1);

            // lblStatus
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.LabelStyle = LabelStyle.Custom1;
            this.lblStatus.Anchor = AnchorStyles.Left;
            this.lblStatus.Values.Text = "Status";
            this.tableHeader.Controls.Add(this.lblStatus, 1, 1);

            // tableSummary
            this.tableSummary.Name = "tableSummary";
            this.tableSummary.AutoSize = true;
            this.tableSummary.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.tableSummary.Dock = DockStyle.Fill;
            this.tableSummary.Margin = new Padding(0);
            this.tableSummary.ColumnCount = 3;
            this.tableSummary.RowCount = 1;
            this.tableMain.Controls.Add(this.tableSummary, 0, 1);
            this.tableSummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            this.tableSummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            this.tableSummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            this.tableSummary.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // cardRequestedAmount
            this.cardRequestedAmount.Name = "cardRequestedAmount";
            this.cardRequestedAmount.AutoSize = true;
            this.cardRequestedAmount.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.cardRequestedAmount.Dock = DockStyle.Fill;
            this.cardRequestedAmount.Margin = new Padding(0, 0, 5, 10);
            this.cardRequestedAmount.ColumnCount = 1;
            this.cardRequestedAmount.RowCount = 2;
            this.cardRequestedAmount.BackColor = ThemeColors.Surface;
            this.cardRequestedAmount.Padding = new Padding(12, 8, 12, 8);
            this.tableSummary.Controls.Add(this.cardRequestedAmount, 0, 0);
            this.cardRequestedAmount.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.cardRequestedAmount.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.cardRequestedAmount.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // lblRequestedAmountTitle
            this.lblRequestedAmountTitle.Name = "lblRequestedAmountTitle";
            this.lblRequestedAmountTitle.LabelStyle = LabelStyle.Custom2;
            this.lblRequestedAmountTitle.Anchor = AnchorStyles.Left;
            this.lblRequestedAmountTitle.Values.Text = "Requested amount";
            this.cardRequestedAmount.Controls.Add(this.lblRequestedAmountTitle, 0, 0);

            // lblRequestedAmount
            this.lblRequestedAmount.Name = "lblRequestedAmount";
            this.lblRequestedAmount.LabelStyle = LabelStyle.BoldPanel;
            this.lblRequestedAmount.Anchor = AnchorStyles.Left;
            this.lblRequestedAmount.Values.Text = "—";
            this.cardRequestedAmount.Controls.Add(this.lblRequestedAmount, 0, 1);

            // cardLoanTerm
            this.cardLoanTerm.Name = "cardLoanTerm";
            this.cardLoanTerm.AutoSize = true;
            this.cardLoanTerm.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.cardLoanTerm.Dock = DockStyle.Fill;
            this.cardLoanTerm.Margin = new Padding(5, 0, 5, 10);
            this.cardLoanTerm.ColumnCount = 1;
            this.cardLoanTerm.RowCount = 2;
            this.cardLoanTerm.BackColor = ThemeColors.Surface;
            this.cardLoanTerm.Padding = new Padding(12, 8, 12, 8);
            this.tableSummary.Controls.Add(this.cardLoanTerm, 1, 0);
            this.cardLoanTerm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.cardLoanTerm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.cardLoanTerm.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // lblLoanTermTitle
            this.lblLoanTermTitle.Name = "lblLoanTermTitle";
            this.lblLoanTermTitle.LabelStyle = LabelStyle.Custom2;
            this.lblLoanTermTitle.Anchor = AnchorStyles.Left;
            this.lblLoanTermTitle.Values.Text = "Loan term";
            this.cardLoanTerm.Controls.Add(this.lblLoanTermTitle, 0, 0);

            // lblLoanTerm
            this.lblLoanTerm.Name = "lblLoanTerm";
            this.lblLoanTerm.LabelStyle = LabelStyle.BoldPanel;
            this.lblLoanTerm.Anchor = AnchorStyles.Left;
            this.lblLoanTerm.Values.Text = "—";
            this.cardLoanTerm.Controls.Add(this.lblLoanTerm, 0, 1);

            // cardIncome
            this.cardIncome.Name = "cardIncome";
            this.cardIncome.AutoSize = true;
            this.cardIncome.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.cardIncome.Dock = DockStyle.Fill;
            this.cardIncome.Margin = new Padding(5, 0, 0, 10);
            this.cardIncome.ColumnCount = 1;
            this.cardIncome.RowCount = 2;
            this.cardIncome.BackColor = ThemeColors.Surface;
            this.cardIncome.Padding = new Padding(12, 8, 12, 8);
            this.tableSummary.Controls.Add(this.cardIncome, 2, 0);
            this.cardIncome.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.cardIncome.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.cardIncome.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // lblIncomeTitle
            this.lblIncomeTitle.Name = "lblIncomeTitle";
            this.lblIncomeTitle.LabelStyle = LabelStyle.Custom2;
            this.lblIncomeTitle.Anchor = AnchorStyles.Left;
            this.lblIncomeTitle.Values.Text = "Monthly income";
            this.cardIncome.Controls.Add(this.lblIncomeTitle, 0, 0);

            // lblIncome
            this.lblIncome.Name = "lblIncome";
            this.lblIncome.LabelStyle = LabelStyle.BoldPanel;
            this.lblIncome.Anchor = AnchorStyles.Left;
            this.lblIncome.Values.Text = "—";
            this.cardIncome.Controls.Add(this.lblIncome, 0, 1);

            // tableBorrower
            this.tableBorrower.Name = "tableBorrower";
            this.tableBorrower.AutoSize = true;
            this.tableBorrower.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.tableBorrower.Dock = DockStyle.Fill;
            this.tableBorrower.Margin = new Padding(0, 0, 0, 10);
            this.tableBorrower.ColumnCount = 2;
            this.tableBorrower.RowCount = 9;
            this.tableBorrower.BackColor = ThemeColors.Surface;
            this.tableBorrower.Padding = new Padding(12, 8, 12, 8);
            this.tableMain.Controls.Add(this.tableBorrower, 0, 2);
            this.tableBorrower.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.tableBorrower.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.tableBorrower.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.tableBorrower.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.tableBorrower.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.tableBorrower.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.tableBorrower.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.tableBorrower.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.tableBorrower.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.tableBorrower.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.tableBorrower.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // lblBorrowerTitle
            this.lblBorrowerTitle.Name = "lblBorrowerTitle";
            this.lblBorrowerTitle.LabelStyle = LabelStyle.Custom1;
            this.lblBorrowerTitle.Anchor = AnchorStyles.Left;
            this.lblBorrowerTitle.Values.Text = "Borrower information";
            this.tableBorrower.Controls.Add(this.lblBorrowerTitle, 0, 0);
            this.tableBorrower.SetColumnSpan(this.lblBorrowerTitle, 2);

            // lblBorrowerNameTitle
            this.lblBorrowerNameTitle.Name = "lblBorrowerNameTitle";
            this.lblBorrowerNameTitle.LabelStyle = LabelStyle.Custom2;
            this.lblBorrowerNameTitle.Anchor = AnchorStyles.Left;
            this.lblBorrowerNameTitle.Values.Text = "Full name";
            this.tableBorrower.Controls.Add(this.lblBorrowerNameTitle, 0, 1);

            // lblBorrowerName
            this.lblBorrowerName.Name = "lblBorrowerName";
            this.lblBorrowerName.AutoSize = true;
            this.lblBorrowerName.Dock = DockStyle.Fill;
            this.lblBorrowerName.ForeColor = ThemeColors.TextPrimary;
            this.lblBorrowerName.UseMnemonic = false;
            this.lblBorrowerName.Margin = new Padding(6, 0, 12, 8);
            this.lblBorrowerName.Text = "—";
            this.tableBorrower.Controls.Add(this.lblBorrowerName, 0, 2);

            // lblContactTitle
            this.lblContactTitle.Name = "lblContactTitle";
            this.lblContactTitle.LabelStyle = LabelStyle.Custom2;
            this.lblContactTitle.Anchor = AnchorStyles.Left;
            this.lblContactTitle.Values.Text = "Contact number";
            this.tableBorrower.Controls.Add(this.lblContactTitle, 1, 1);

            // lblContact
            this.lblContact.Name = "lblContact";
            this.lblContact.AutoSize = true;
            this.lblContact.Dock = DockStyle.Fill;
            this.lblContact.ForeColor = ThemeColors.TextPrimary;
            this.lblContact.UseMnemonic = false;
            this.lblContact.Margin = new Padding(6, 0, 12, 8);
            this.lblContact.Text = "—";
            this.tableBorrower.Controls.Add(this.lblContact, 1, 2);

            // lblEmailTitle
            this.lblEmailTitle.Name = "lblEmailTitle";
            this.lblEmailTitle.LabelStyle = LabelStyle.Custom2;
            this.lblEmailTitle.Anchor = AnchorStyles.Left;
            this.lblEmailTitle.Values.Text = "Email";
            this.tableBorrower.Controls.Add(this.lblEmailTitle, 0, 3);

            // lblEmail
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.AutoSize = true;
            this.lblEmail.Dock = DockStyle.Fill;
            this.lblEmail.ForeColor = ThemeColors.TextPrimary;
            this.lblEmail.UseMnemonic = false;
            this.lblEmail.Margin = new Padding(6, 0, 12, 8);
            this.lblEmail.Text = "—";
            this.tableBorrower.Controls.Add(this.lblEmail, 0, 4);

            // lblAddressTitle
            this.lblAddressTitle.Name = "lblAddressTitle";
            this.lblAddressTitle.LabelStyle = LabelStyle.Custom2;
            this.lblAddressTitle.Anchor = AnchorStyles.Left;
            this.lblAddressTitle.Values.Text = "Residential address";
            this.tableBorrower.Controls.Add(this.lblAddressTitle, 1, 3);

            // lblAddress
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.AutoSize = true;
            this.lblAddress.Dock = DockStyle.Fill;
            this.lblAddress.ForeColor = ThemeColors.TextPrimary;
            this.lblAddress.UseMnemonic = false;
            this.lblAddress.Margin = new Padding(6, 0, 12, 8);
            this.lblAddress.Text = "—";
            this.tableBorrower.Controls.Add(this.lblAddress, 1, 4);

            // lblEmploymentTitle
            this.lblEmploymentTitle.Name = "lblEmploymentTitle";
            this.lblEmploymentTitle.LabelStyle = LabelStyle.Custom2;
            this.lblEmploymentTitle.Anchor = AnchorStyles.Left;
            this.lblEmploymentTitle.Values.Text = "Employment status";
            this.tableBorrower.Controls.Add(this.lblEmploymentTitle, 0, 5);

            // lblEmployment
            this.lblEmployment.Name = "lblEmployment";
            this.lblEmployment.AutoSize = true;
            this.lblEmployment.Dock = DockStyle.Fill;
            this.lblEmployment.ForeColor = ThemeColors.TextPrimary;
            this.lblEmployment.UseMnemonic = false;
            this.lblEmployment.Margin = new Padding(6, 0, 12, 8);
            this.lblEmployment.Text = "—";
            this.tableBorrower.Controls.Add(this.lblEmployment, 0, 6);

            // lblOccupationTitle
            this.lblOccupationTitle.Name = "lblOccupationTitle";
            this.lblOccupationTitle.LabelStyle = LabelStyle.Custom2;
            this.lblOccupationTitle.Anchor = AnchorStyles.Left;
            this.lblOccupationTitle.Values.Text = "Occupation";
            this.tableBorrower.Controls.Add(this.lblOccupationTitle, 1, 5);

            // lblOccupation
            this.lblOccupation.Name = "lblOccupation";
            this.lblOccupation.AutoSize = true;
            this.lblOccupation.Dock = DockStyle.Fill;
            this.lblOccupation.ForeColor = ThemeColors.TextPrimary;
            this.lblOccupation.UseMnemonic = false;
            this.lblOccupation.Margin = new Padding(6, 0, 12, 8);
            this.lblOccupation.Text = "—";
            this.tableBorrower.Controls.Add(this.lblOccupation, 1, 6);

            // lblEmployerTitle
            this.lblEmployerTitle.Name = "lblEmployerTitle";
            this.lblEmployerTitle.LabelStyle = LabelStyle.Custom2;
            this.lblEmployerTitle.Anchor = AnchorStyles.Left;
            this.lblEmployerTitle.Values.Text = "Employer";
            this.tableBorrower.Controls.Add(this.lblEmployerTitle, 0, 7);

            // lblEmployer
            this.lblEmployer.Name = "lblEmployer";
            this.lblEmployer.AutoSize = true;
            this.lblEmployer.Dock = DockStyle.Fill;
            this.lblEmployer.ForeColor = ThemeColors.TextPrimary;
            this.lblEmployer.UseMnemonic = false;
            this.lblEmployer.Margin = new Padding(6, 0, 12, 8);
            this.lblEmployer.Text = "—";
            this.tableBorrower.Controls.Add(this.lblEmployer, 0, 8);

            // lblEmploymentDateTitle
            this.lblEmploymentDateTitle.Name = "lblEmploymentDateTitle";
            this.lblEmploymentDateTitle.LabelStyle = LabelStyle.Custom2;
            this.lblEmploymentDateTitle.Anchor = AnchorStyles.Left;
            this.lblEmploymentDateTitle.Values.Text = "Employment start date";
            this.tableBorrower.Controls.Add(this.lblEmploymentDateTitle, 1, 7);

            // lblEmploymentDate
            this.lblEmploymentDate.Name = "lblEmploymentDate";
            this.lblEmploymentDate.AutoSize = true;
            this.lblEmploymentDate.Dock = DockStyle.Fill;
            this.lblEmploymentDate.ForeColor = ThemeColors.TextPrimary;
            this.lblEmploymentDate.UseMnemonic = false;
            this.lblEmploymentDate.Margin = new Padding(6, 0, 12, 8);
            this.lblEmploymentDate.Text = "—";
            this.tableBorrower.Controls.Add(this.lblEmploymentDate, 1, 8);

            // tableLoan
            this.tableLoan.Name = "tableLoan";
            this.tableLoan.AutoSize = true;
            this.tableLoan.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.tableLoan.Dock = DockStyle.Fill;
            this.tableLoan.Margin = new Padding(0, 0, 0, 10);
            this.tableLoan.ColumnCount = 2;
            this.tableLoan.RowCount = 7;
            this.tableLoan.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.tableLoan.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.tableLoan.BackColor = ThemeColors.Surface;
            this.tableLoan.Padding = new Padding(12, 8, 12, 8);
            this.tableMain.Controls.Add(this.tableLoan, 0, 3);
            this.tableLoan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.tableLoan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.tableLoan.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.tableLoan.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.tableLoan.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.tableLoan.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.tableLoan.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // lblLoanTitle
            this.lblLoanTitle.Name = "lblLoanTitle";
            this.lblLoanTitle.LabelStyle = LabelStyle.Custom1;
            this.lblLoanTitle.Anchor = AnchorStyles.Left;
            this.lblLoanTitle.Values.Text = "Loan information";
            this.tableLoan.Controls.Add(this.lblLoanTitle, 0, 0);
            this.tableLoan.SetColumnSpan(this.lblLoanTitle, 2);

            // lblProductTitle
            this.lblProductTitle.Name = "lblProductTitle";
            this.lblProductTitle.LabelStyle = LabelStyle.Custom2;
            this.lblProductTitle.Anchor = AnchorStyles.Left;
            this.lblProductTitle.Values.Text = "Loan product";
            this.tableLoan.Controls.Add(this.lblProductTitle, 0, 1);

            // lblProduct
            this.lblProduct.Name = "lblProduct";
            this.lblProduct.AutoSize = true;
            this.lblProduct.Dock = DockStyle.Fill;
            this.lblProduct.ForeColor = ThemeColors.TextPrimary;
            this.lblProduct.UseMnemonic = false;
            this.lblProduct.Margin = new Padding(6, 0, 12, 8);
            this.lblProduct.Text = "—";
            this.tableLoan.Controls.Add(this.lblProduct, 0, 2);

            // lblPurposeTitle
            this.lblPurposeTitle.Name = "lblPurposeTitle";
            this.lblPurposeTitle.LabelStyle = LabelStyle.Custom2;
            this.lblPurposeTitle.Anchor = AnchorStyles.Left;
            this.lblPurposeTitle.Values.Text = "Loan purpose";
            this.tableLoan.Controls.Add(this.lblPurposeTitle, 1, 1);

            // lblPurpose
            this.lblPurpose.Name = "lblPurpose";
            this.lblPurpose.AutoSize = true;
            this.lblPurpose.Dock = DockStyle.Fill;
            this.lblPurpose.ForeColor = ThemeColors.TextPrimary;
            this.lblPurpose.UseMnemonic = false;
            this.lblPurpose.Margin = new Padding(6, 0, 12, 8);
            this.lblPurpose.Text = "—";
            this.tableLoan.Controls.Add(this.lblPurpose, 1, 2);

            // lblReleaseTitle
            this.lblReleaseTitle.Name = "lblReleaseTitle";
            this.lblReleaseTitle.LabelStyle = LabelStyle.Custom2;
            this.lblReleaseTitle.Anchor = AnchorStyles.Left;
            this.lblReleaseTitle.Values.Text = "Desired release date";
            this.tableLoan.Controls.Add(this.lblReleaseTitle, 0, 3);

            // lblRelease
            this.lblRelease.Name = "lblRelease";
            this.lblRelease.AutoSize = true;
            this.lblRelease.Dock = DockStyle.Fill;
            this.lblRelease.ForeColor = ThemeColors.TextPrimary;
            this.lblRelease.UseMnemonic = false;
            this.lblRelease.Margin = new Padding(6, 0, 12, 8);
            this.lblRelease.Text = "—";
            this.tableLoan.Controls.Add(this.lblRelease, 0, 4);

            // lblSubmittedTitle
            this.lblSubmittedTitle.Name = "lblSubmittedTitle";
            this.lblSubmittedTitle.LabelStyle = LabelStyle.Custom2;
            this.lblSubmittedTitle.Anchor = AnchorStyles.Left;
            this.lblSubmittedTitle.Values.Text = "Submission date";
            this.tableLoan.Controls.Add(this.lblSubmittedTitle, 1, 3);

            // lblSubmitted
            this.lblSubmitted.Name = "lblSubmitted";
            this.lblSubmitted.AutoSize = true;
            this.lblSubmitted.Dock = DockStyle.Fill;
            this.lblSubmitted.ForeColor = ThemeColors.TextPrimary;
            this.lblSubmitted.UseMnemonic = false;
            this.lblSubmitted.Margin = new Padding(6, 0, 12, 8);
            this.lblSubmitted.Text = "—";
            this.tableLoan.Controls.Add(this.lblSubmitted, 1, 4);
            // lblExpensesTitle
            this.lblExpensesTitle.Name = "lblExpensesTitle";
            this.lblExpensesTitle.LabelStyle = LabelStyle.Custom2;
            this.lblExpensesTitle.Anchor = AnchorStyles.Left;
            this.lblExpensesTitle.Values.Text = "Declared monthly expenses";
            this.tableLoan.Controls.Add(this.lblExpensesTitle, 0, 5);

            // lblExpenses
            this.lblExpenses.Name = "lblExpenses";
            this.lblExpenses.AutoSize = true;
            this.lblExpenses.Dock = DockStyle.Fill;
            this.lblExpenses.ForeColor = ThemeColors.TextPrimary;
            this.lblExpenses.UseMnemonic = false;
            this.lblExpenses.Margin = new Padding(6, 0, 12, 8);
            this.lblExpenses.Text = "—";
            this.tableLoan.Controls.Add(this.lblExpenses, 0, 6);
            // lblAfterExpensesTitle
            this.lblAfterExpensesTitle.Name = "lblAfterExpensesTitle";
            this.lblAfterExpensesTitle.LabelStyle = LabelStyle.Custom2;
            this.lblAfterExpensesTitle.Anchor = AnchorStyles.Left;
            this.lblAfterExpensesTitle.Values.Text = "Income after living expenses";
            this.tableLoan.Controls.Add(this.lblAfterExpensesTitle, 1, 5);

            // lblAfterExpenses
            this.lblAfterExpenses.Name = "lblAfterExpenses";
            this.lblAfterExpenses.AutoSize = true;
            this.lblAfterExpenses.Dock = DockStyle.Fill;
            this.lblAfterExpenses.ForeColor = ThemeColors.TextPrimary;
            this.lblAfterExpenses.UseMnemonic = false;
            this.lblAfterExpenses.Margin = new Padding(6, 0, 12, 8);
            this.lblAfterExpenses.Text = "—";
            this.tableLoan.Controls.Add(this.lblAfterExpenses, 1, 6);

            // tableCollateral
            this.tableCollateral.Name = "tableCollateral";
            this.tableCollateral.AutoSize = true;
            this.tableCollateral.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.tableCollateral.Dock = DockStyle.Fill;
            this.tableCollateral.Margin = new Padding(0, 0, 0, 10);
            this.tableCollateral.ColumnCount = 3;
            this.tableCollateral.RowCount = 3;
            this.tableCollateral.BackColor = ThemeColors.Surface;
            this.tableCollateral.Padding = new Padding(12, 8, 12, 8);
            this.tableMain.Controls.Add(this.tableCollateral, 0, 4);
            this.tableCollateral.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            this.tableCollateral.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            this.tableCollateral.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            this.tableCollateral.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.tableCollateral.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.tableCollateral.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // lblCollateralTitle
            this.lblCollateralTitle.Name = "lblCollateralTitle";
            this.lblCollateralTitle.LabelStyle = LabelStyle.Custom1;
            this.lblCollateralTitle.Anchor = AnchorStyles.Left;
            this.lblCollateralTitle.Values.Text = "Collateral information";
            this.tableCollateral.Controls.Add(this.lblCollateralTitle, 0, 0);
            this.tableCollateral.SetColumnSpan(this.lblCollateralTitle, 3);

            // lblCollateralDescriptionTitle
            this.lblCollateralDescriptionTitle.Name = "lblCollateralDescriptionTitle";
            this.lblCollateralDescriptionTitle.LabelStyle = LabelStyle.Custom2;
            this.lblCollateralDescriptionTitle.Anchor = AnchorStyles.Left;
            this.lblCollateralDescriptionTitle.Values.Text = "Description";
            this.tableCollateral.Controls.Add(this.lblCollateralDescriptionTitle, 0, 1);

            // lblCollateralDescription
            this.lblCollateralDescription.Name = "lblCollateralDescription";
            this.lblCollateralDescription.AutoSize = true;
            this.lblCollateralDescription.Dock = DockStyle.Fill;
            this.lblCollateralDescription.ForeColor = ThemeColors.TextPrimary;
            this.lblCollateralDescription.UseMnemonic = false;
            this.lblCollateralDescription.Margin = new Padding(6, 0, 12, 8);
            this.lblCollateralDescription.Text = "—";
            this.tableCollateral.Controls.Add(this.lblCollateralDescription, 0, 2);

            // lblEstimatedValueTitle
            this.lblEstimatedValueTitle.Name = "lblEstimatedValueTitle";
            this.lblEstimatedValueTitle.LabelStyle = LabelStyle.Custom2;
            this.lblEstimatedValueTitle.Anchor = AnchorStyles.Left;
            this.lblEstimatedValueTitle.Values.Text = "Estimated value";
            this.tableCollateral.Controls.Add(this.lblEstimatedValueTitle, 1, 1);

            // lblEstimatedValue
            this.lblEstimatedValue.Name = "lblEstimatedValue";
            this.lblEstimatedValue.AutoSize = true;
            this.lblEstimatedValue.Dock = DockStyle.Fill;
            this.lblEstimatedValue.ForeColor = ThemeColors.TextPrimary;
            this.lblEstimatedValue.UseMnemonic = false;
            this.lblEstimatedValue.Margin = new Padding(6, 0, 12, 8);
            this.lblEstimatedValue.Text = "—";
            this.tableCollateral.Controls.Add(this.lblEstimatedValue, 1, 2);

            // lblOwnerTitle
            this.lblOwnerTitle.Name = "lblOwnerTitle";
            this.lblOwnerTitle.LabelStyle = LabelStyle.Custom2;
            this.lblOwnerTitle.Anchor = AnchorStyles.Left;
            this.lblOwnerTitle.Values.Text = "Owner";
            this.tableCollateral.Controls.Add(this.lblOwnerTitle, 2, 1);

            // lblOwner
            this.lblOwner.Name = "lblOwner";
            this.lblOwner.AutoSize = true;
            this.lblOwner.Dock = DockStyle.Fill;
            this.lblOwner.ForeColor = ThemeColors.TextPrimary;
            this.lblOwner.UseMnemonic = false;
            this.lblOwner.Margin = new Padding(6, 0, 12, 8);
            this.lblOwner.Text = "—";
            this.tableCollateral.Controls.Add(this.lblOwner, 2, 2);

            // tableVerification
            this.tableVerification.Name = "tableVerification";
            this.tableVerification.AutoSize = true;
            this.tableVerification.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.tableVerification.Dock = DockStyle.Fill;
            this.tableVerification.Margin = new Padding(0, 0, 0, 10);
            this.tableVerification.ColumnCount = 3;
            this.tableVerification.RowCount = 5;
            this.tableVerification.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.tableVerification.BackColor = ThemeColors.Surface;
            this.tableVerification.Padding = new Padding(12, 8, 12, 8);
            this.tableMain.Controls.Add(this.tableVerification, 0, 5);
            this.tableVerification.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tableVerification.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            this.tableVerification.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            this.tableVerification.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.tableVerification.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.tableVerification.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.tableVerification.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // lblVerification
            this.lblVerification.Name = "lblVerification";
            this.lblVerification.LabelStyle = LabelStyle.Custom1;
            this.lblVerification.Anchor = AnchorStyles.Left;
            this.lblVerification.Values.Text = "Customer verification";
            this.tableVerification.Controls.Add(this.lblVerification, 0, 0);
            this.tableVerification.SetColumnSpan(this.lblVerification, 3);

            // lblLinkedCustomer
            this.lblLinkedCustomer.Name = "lblLinkedCustomer";
            this.lblLinkedCustomer.AutoSize = true;
            this.lblLinkedCustomer.Dock = DockStyle.Fill;
            this.lblLinkedCustomer.ForeColor = ThemeColors.TextPrimary;
            this.lblLinkedCustomer.UseMnemonic = false;
            this.lblLinkedCustomer.Margin = new Padding(6, 0, 12, 8);
            this.lblLinkedCustomer.Text = "—";
            this.tableVerification.Controls.Add(this.lblLinkedCustomer, 0, 1);
            this.tableVerification.SetColumnSpan(this.lblLinkedCustomer, 3);

            // cmbCustomer
            this.cmbCustomer.Name = "cmbCustomer";
            this.cmbCustomer.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.cmbCustomer.DropDownStyle = ComboBoxStyle.DropDown;
            this.cmbCustomer.MaxLength = 150;
            this.cmbCustomer.Enabled = false;
            this.tableVerification.Controls.Add(this.cmbCustomer, 0, 2);

            // btnFindCustomer
            this.btnFindCustomer.Name = "btnFindCustomer";
            this.btnFindCustomer.ButtonStyle = ButtonStyle.Alternate;
            this.btnFindCustomer.Size = new Size(194, 38);
            this.btnFindCustomer.Anchor = AnchorStyles.Right;
            this.btnFindCustomer.Values.Text = "Find Existing Customer";
            this.btnFindCustomer.Enabled = false;
            this.tableVerification.Controls.Add(this.btnFindCustomer, 1, 2);

            // btnCreateCustomer
            this.btnCreateCustomer.Name = "btnCreateCustomer";
            this.btnCreateCustomer.ButtonStyle = ButtonStyle.Alternate;
            this.btnCreateCustomer.Size = new Size(150, 38);
            this.btnCreateCustomer.Anchor = AnchorStyles.Right;
            this.btnCreateCustomer.Values.Text = "Create Customer";
            this.btnCreateCustomer.Enabled = false;
            this.tableVerification.Controls.Add(this.btnCreateCustomer, 2, 2);

            // chkIdentityVerified
            this.chkIdentityVerified.Name = "chkIdentityVerified";
            this.chkIdentityVerified.Values.Text = "Borrower identity has been verified.";
            this.chkIdentityVerified.Enabled = false;
            // dgvComparison
            this.dgvComparison.Name = "dgvComparison";
            this.dgvComparison.Visible = false;
            this.dgvComparison.ReadOnly = true;
            this.dgvComparison.AllowUserToAddRows = false;
            this.dgvComparison.AllowUserToDeleteRows = false;
            this.dgvComparison.AllowUserToResizeRows = false;
            this.dgvComparison.RowHeadersVisible = false;
            this.dgvComparison.MultiSelect = false;
            this.dgvComparison.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvComparison.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvComparison.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            this.dgvComparison.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.dgvComparison.Height = 310;
            this.dgvComparison.ColumnHeadersHeight = 36;
            this.dgvComparison.RowTemplate.MinimumHeight = 32;
            this.dgvComparison.Margin = new Padding(4, 10, 4, 8);
            this.colField.Name = "colField";
            this.colField.MinimumWidth = 145;
            this.colField.HeaderText = "Field";
            this.colField.FillWeight = 21F;
            this.colField.SortMode = DataGridViewColumnSortMode.NotSortable;
            this.colPortal.Name = "colPortal";
            this.colPortal.MinimumWidth = 170;
            this.colPortal.HeaderText = "Borrower portal";
            this.colPortal.FillWeight = 30F;
            this.colPortal.SortMode = DataGridViewColumnSortMode.NotSortable;
            this.colCustomer.Name = "colCustomer";
            this.colCustomer.MinimumWidth = 170;
            this.colCustomer.HeaderText = "Customer record";
            this.colCustomer.FillWeight = 30F;
            this.colCustomer.SortMode = DataGridViewColumnSortMode.NotSortable;
            this.colComparison.Name = "colComparison";
            this.colComparison.MinimumWidth = 128;
            this.colComparison.HeaderText = "Comparison";
            this.colComparison.FillWeight = 19F;
            this.colComparison.SortMode = DataGridViewColumnSortMode.NotSortable;
            this.dgvComparison.Columns.AddRange(new DataGridViewColumn[] {
                this.colField, this.colPortal, this.colCustomer, this.colComparison });
            this.dgvComparison.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.tableVerification.Controls.Add(this.dgvComparison, 0, 3);
            this.tableVerification.SetColumnSpan(this.dgvComparison, 3);

            this.tableVerification.Controls.Add(this.chkIdentityVerified, 0, 4);
            this.tableVerification.SetColumnSpan(this.chkIdentityVerified, 3);

            // tableRemarks
            this.tableRemarks.Name = "tableRemarks";
            this.tableRemarks.AutoSize = true;
            this.tableRemarks.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.tableRemarks.Dock = DockStyle.Fill;
            this.tableRemarks.Margin = new Padding(0, 0, 0, 10);
            this.tableRemarks.ColumnCount = 1;
            this.tableRemarks.RowCount = 2;
            this.tableRemarks.BackColor = ThemeColors.Surface;
            this.tableRemarks.Padding = new Padding(12, 8, 12, 8);
            this.tableMain.Controls.Add(this.tableRemarks, 0, 6);
            this.tableRemarks.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tableRemarks.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.tableRemarks.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));

            // lblRemarks
            this.lblRemarks.Name = "lblRemarks";
            this.lblRemarks.LabelStyle = LabelStyle.Custom1;
            this.lblRemarks.Anchor = AnchorStyles.Left;
            this.lblRemarks.Values.Text = "Review remarks";
            this.tableRemarks.Controls.Add(this.lblRemarks, 0, 0);

            // txtRemarks
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.InputControlStyle = InputControlStyle.Custom1;
            this.txtRemarks.Multiline = true;
            this.txtRemarks.ScrollBars = ScrollBars.Vertical;
            this.txtRemarks.MaxLength = 500;
            this.txtRemarks.Enabled = false;
            this.txtRemarks.Dock = DockStyle.Fill;
            this.tableRemarks.Controls.Add(this.txtRemarks, 0, 1);

            // tableActions
            this.tableActions.Name = "tableActions";
            this.tableActions.AutoSize = true;
            this.tableActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.tableActions.Dock = DockStyle.Bottom;
            this.tableActions.Margin = new Padding(0);
            this.tableActions.ColumnCount = 5;
            this.tableActions.RowCount = 1;
            this.tableActions.Padding = new Padding(19, 6, 19, 10);
            this.tableActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tableActions.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            this.tableActions.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            this.tableActions.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            this.tableActions.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            this.tableActions.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // btnClose
            this.btnClose.Name = "btnClose";
            this.btnClose.ButtonStyle = ButtonStyle.Alternate;
            this.btnClose.Size = new Size(94, 38);
            this.btnClose.Anchor = AnchorStyles.Left;
            this.btnClose.Values.Text = "Close";
            this.btnClose.DialogResult = DialogResult.Cancel;
            this.tableActions.Controls.Add(this.btnClose, 0, 0);

            // btnReject
            this.btnReject.Name = "btnReject";
            this.btnReject.ButtonStyle = ButtonStyle.Custom1;
            this.btnReject.Size = new Size(98, 38);
            this.btnReject.Anchor = AnchorStyles.Right;
            this.btnReject.Values.Text = "Reject";
            this.btnReject.Enabled = false;
            this.tableActions.Controls.Add(this.btnReject, 1, 0);

            // btnNeedsRevision
            this.btnNeedsRevision.Name = "btnNeedsRevision";
            this.btnNeedsRevision.ButtonStyle = ButtonStyle.Alternate;
            this.btnNeedsRevision.Size = new Size(150, 38);
            this.btnNeedsRevision.Anchor = AnchorStyles.Right;
            this.btnNeedsRevision.Values.Text = "Needs Revision";
            this.btnNeedsRevision.Enabled = false;
            this.tableActions.Controls.Add(this.btnNeedsRevision, 2, 0);

            // btnConvert
            this.btnConvert.Name = "btnConvert";
            this.btnConvert.ButtonStyle = ButtonStyle.Standalone;
            this.btnConvert.Size = new Size(186, 38);
            this.btnConvert.Anchor = AnchorStyles.Right;
            this.btnConvert.Values.Text = "Convert Application";
            this.btnConvert.Enabled = false;
            this.tableActions.Controls.Add(this.btnConvert, 3, 0);

            // btnStartReview
            this.btnStartReview.Name = "btnStartReview";
            this.btnStartReview.ButtonStyle = ButtonStyle.Standalone;
            this.btnStartReview.Size = new Size(150, 38);
            this.btnStartReview.Anchor = AnchorStyles.Right;
            this.btnStartReview.Values.Text = "Start Review";
            this.btnStartReview.Enabled = false;
            this.tableActions.Controls.Add(this.btnStartReview, 4, 0);

            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = ThemeColors.Background;
            this.Font = new Font("Segoe UI", 9.75F);
            this.ClientSize = new Size(960, 660);
            this.MinimumSize = new Size(780, 500);
            this.Controls.Add(this.panelBackground);
            this.Controls.Add(this.tableActions);
            this.ShowInTaskbar = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.CancelButton = this.btnClose;
            this.Name = "ReviewOnlineSubmissionForm";
            this.Text = "Review Online Submission";
            this.tableActions.ResumeLayout(false);
            this.tableActions.PerformLayout();
            this.tableRemarks.ResumeLayout(false);
            this.tableRemarks.PerformLayout();
            this.tableVerification.ResumeLayout(false);
            this.tableVerification.PerformLayout();
            this.tableCollateral.ResumeLayout(false);
            this.tableCollateral.PerformLayout();
            this.tableLoan.ResumeLayout(false);
            this.tableLoan.PerformLayout();
            this.tableBorrower.ResumeLayout(false);
            this.tableBorrower.PerformLayout();
            this.cardIncome.ResumeLayout(false);
            this.cardIncome.PerformLayout();
            this.cardLoanTerm.ResumeLayout(false);
            this.cardLoanTerm.PerformLayout();
            this.cardRequestedAmount.ResumeLayout(false);
            this.cardRequestedAmount.PerformLayout();
            this.tableSummary.ResumeLayout(false);
            this.tableSummary.PerformLayout();
            this.tableHeader.ResumeLayout(false);
            this.tableHeader.PerformLayout();
            this.tableMain.ResumeLayout(false);
            this.tableMain.PerformLayout();
            this.panelBackground.ResumeLayout(false);
            this.panelBackground.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

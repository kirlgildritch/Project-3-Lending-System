
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;
using LendingSystem.Controls;
using LendingSystem.Theme;

namespace LendingSystem.Forms
{
    partial class ReviewLoanApplicationForm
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
            this.panelBackground = new System.Windows.Forms.Panel();
            this.tableMain = new System.Windows.Forms.TableLayoutPanel();
            this.tableHeader = new System.Windows.Forms.TableLayoutPanel();
            this.btnBack = new Krypton.Toolkit.KryptonButton();
            this.lblApplicationId = new Krypton.Toolkit.KryptonLabel();
            this.lblApplicationDescription = new Krypton.Toolkit.KryptonLabel();
            this.lblApplicationStatus = new Krypton.Toolkit.KryptonLabel();
            this.tableSummary = new System.Windows.Forms.TableLayoutPanel();
            this.cardRequestedAmount = new Krypton.Toolkit.KryptonPanel();
            this.lblRequestedAmountTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblRequestedAmount = new Krypton.Toolkit.KryptonLabel();
            this.cardLoanTerm = new Krypton.Toolkit.KryptonPanel();
            this.lblLoanTermTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblLoanTerm = new Krypton.Toolkit.KryptonLabel();
            this.cardCreditScore = new Krypton.Toolkit.KryptonPanel();
            this.lblCreditScoreTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblCreditScore = new Krypton.Toolkit.KryptonLabel();
            this.tableAssessment = new System.Windows.Forms.TableLayoutPanel();
            this.lblAssessmentTitle = new Krypton.Toolkit.KryptonLabel();
            this.btnViewFullApplication = new Krypton.Toolkit.KryptonButton();
            this.lblMonthlyIncomeTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblMonthlyIncome = new Krypton.Toolkit.KryptonLabel();
            this.lblExistingLoansTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblExistingLoans = new Krypton.Toolkit.KryptonLabel();
            this.lblAvailableIncomeTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblAvailableIncome = new Krypton.Toolkit.KryptonLabel();
            this.lblDocumentsTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblDocuments = new Krypton.Toolkit.KryptonLabel();
            this.lblEvaluationResultTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblEvaluationResult = new Krypton.Toolkit.KryptonLabel();
            this.lblEvaluatedBy = new Krypton.Toolkit.KryptonLabel();
            this.tableAuthority = new System.Windows.Forms.TableLayoutPanel();
            this.lblAuthorityTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblCurrentLevelTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblCurrentLevel = new Krypton.Toolkit.KryptonLabel();
            this.lblRequiredLevelTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblRequiredLevel = new Krypton.Toolkit.KryptonLabel();
            this.lblCurrentApproverTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblCurrentApprover = new Krypton.Toolkit.KryptonLabel();
            this.lblApprovalLimitTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblApprovalLimit = new Krypton.Toolkit.KryptonLabel();
            this.lblAuthorityResult = new Krypton.Toolkit.KryptonLabel();
            this.tableDecision = new System.Windows.Forms.TableLayoutPanel();
            this.lblDecisionTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblApprovedAmountTitle = new Krypton.Toolkit.KryptonLabel();
            this.txtApprovedAmount = new LendingSystem.Controls.AppTextBox();
            this.lblRemarks = new Krypton.Toolkit.KryptonLabel();
            this.txtRemarks = new LendingSystem.Controls.AppTextBox();
            this.tableActions = new System.Windows.Forms.TableLayoutPanel();
            this.btnReject = new Krypton.Toolkit.KryptonButton();
            this.btnRecommend = new Krypton.Toolkit.KryptonButton();
            this.btnConditionalApprove = new Krypton.Toolkit.KryptonButton();
            this.btnApprove = new Krypton.Toolkit.KryptonButton();
            this.panelBackground.SuspendLayout();
            this.tableMain.SuspendLayout();
            this.tableHeader.SuspendLayout();
            this.tableSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cardRequestedAmount)).BeginInit();
            this.cardRequestedAmount.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cardLoanTerm)).BeginInit();
            this.cardLoanTerm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cardCreditScore)).BeginInit();
            this.cardCreditScore.SuspendLayout();
            this.tableAssessment.SuspendLayout();
            this.tableAuthority.SuspendLayout();
            this.tableDecision.SuspendLayout();
            this.tableActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelBackground
            // 
            this.panelBackground.AutoScroll = true;
            this.panelBackground.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(247)))), ((int)(((byte)(244)))));
            this.panelBackground.Controls.Add(this.tableMain);
            this.panelBackground.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBackground.Location = new System.Drawing.Point(0, 0);
            this.panelBackground.Name = "panelBackground";
            this.panelBackground.Padding = new System.Windows.Forms.Padding(24);
            this.panelBackground.Size = new System.Drawing.Size(1148, 749);
            this.panelBackground.TabIndex = 0;
            // 
            // tableMain
            // 
            this.tableMain.ColumnCount = 1;
            this.tableMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableMain.Controls.Add(this.tableHeader, 0, 0);
            this.tableMain.Controls.Add(this.tableSummary, 0, 1);
            this.tableMain.Controls.Add(this.tableAssessment, 0, 2);
            this.tableMain.Controls.Add(this.tableAuthority, 0, 3);
            this.tableMain.Controls.Add(this.tableDecision, 0, 4);
            this.tableMain.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableMain.Location = new System.Drawing.Point(24, 24);
            this.tableMain.Margin = new System.Windows.Forms.Padding(0);
            this.tableMain.Name = "tableMain";
            this.tableMain.RowCount = 5;
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 108F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 112F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 300F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 230F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 310F));
            this.tableMain.Size = new System.Drawing.Size(1083, 1060);
            this.tableMain.TabIndex = 0;
            // 
            // tableHeader
            // 
            this.tableHeader.ColumnCount = 2;
            this.tableHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 70F));
            this.tableHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableHeader.Controls.Add(this.btnBack, 0, 0);
            this.tableHeader.Controls.Add(this.lblApplicationId, 0, 1);
            this.tableHeader.Controls.Add(this.lblApplicationDescription, 0, 2);
            this.tableHeader.Controls.Add(this.lblApplicationStatus, 1, 1);
            this.tableHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableHeader.Location = new System.Drawing.Point(0, 0);
            this.tableHeader.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.tableHeader.Name = "tableHeader";
            this.tableHeader.RowCount = 3;
            this.tableHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tableHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tableHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableHeader.Size = new System.Drawing.Size(1083, 100);
            this.tableHeader.TabIndex = 0;
            // 
            // btnBack
            // 
            this.btnBack.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.btnBack.ButtonStyle = Krypton.Toolkit.ButtonStyle.LowProfile;
            this.tableHeader.SetColumnSpan(this.btnBack, 2);
            this.btnBack.Location = new System.Drawing.Point(0, 3);
            this.btnBack.Margin = new System.Windows.Forms.Padding(0);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(185, 28);
            this.btnBack.TabIndex = 0;
            this.btnBack.Values.Text = "← Back to Loan Approvals";
            // 
            // lblApplicationId
            // 
            this.lblApplicationId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblApplicationId.LabelStyle = Krypton.Toolkit.LabelStyle.TitlePanel;
            this.lblApplicationId.Location = new System.Drawing.Point(3, 37);
            this.lblApplicationId.Name = "lblApplicationId";
            this.lblApplicationId.Size = new System.Drawing.Size(752, 36);
            this.lblApplicationId.TabIndex = 1;
            this.lblApplicationId.Values.Text = "Application #—";
            // 
            // lblApplicationDescription
            // 
            this.lblApplicationDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblApplicationDescription.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblApplicationDescription.Location = new System.Drawing.Point(3, 79);
            this.lblApplicationDescription.Name = "lblApplicationDescription";
            this.lblApplicationDescription.Size = new System.Drawing.Size(752, 18);
            this.lblApplicationDescription.TabIndex = 2;
            this.lblApplicationDescription.Values.Text = "Borrower · Loan product";
            // 
            // lblApplicationStatus
            // 
            this.lblApplicationStatus.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblApplicationStatus.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblApplicationStatus.Location = new System.Drawing.Point(973, 57);
            this.lblApplicationStatus.Name = "lblApplicationStatus";
            this.tableHeader.SetRowSpan(this.lblApplicationStatus, 2);
            this.lblApplicationStatus.Size = new System.Drawing.Size(107, 20);
            this.lblApplicationStatus.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(115)))), ((int)(((byte)(107)))));
            this.lblApplicationStatus.TabIndex = 3;
            this.lblApplicationStatus.Values.Text = "Status not loaded";
            // 
            // tableSummary
            // 
            this.tableSummary.ColumnCount = 3;
            this.tableSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tableSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tableSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
            this.tableSummary.Controls.Add(this.cardRequestedAmount, 0, 0);
            this.tableSummary.Controls.Add(this.cardLoanTerm, 1, 0);
            this.tableSummary.Controls.Add(this.cardCreditScore, 2, 0);
            this.tableSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableSummary.Location = new System.Drawing.Point(0, 108);
            this.tableSummary.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.tableSummary.Name = "tableSummary";
            this.tableSummary.RowCount = 1;
            this.tableSummary.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableSummary.Size = new System.Drawing.Size(1083, 100);
            this.tableSummary.TabIndex = 1;
            // 
            // cardRequestedAmount
            // 
            this.cardRequestedAmount.Controls.Add(this.lblRequestedAmountTitle);
            this.cardRequestedAmount.Controls.Add(this.lblRequestedAmount);
            this.cardRequestedAmount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardRequestedAmount.Location = new System.Drawing.Point(0, 0);
            this.cardRequestedAmount.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.cardRequestedAmount.Name = "cardRequestedAmount";
            this.cardRequestedAmount.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.cardRequestedAmount.Size = new System.Drawing.Size(352, 100);
            this.cardRequestedAmount.TabIndex = 0;
            // 
            // lblRequestedAmountTitle
            // 
            this.lblRequestedAmountTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblRequestedAmountTitle.Location = new System.Drawing.Point(16, 14);
            this.lblRequestedAmountTitle.Name = "lblRequestedAmountTitle";
            this.lblRequestedAmountTitle.Size = new System.Drawing.Size(114, 20);
            this.lblRequestedAmountTitle.TabIndex = 0;
            this.lblRequestedAmountTitle.Values.Text = "Requested amount";
            // 
            // lblRequestedAmount
            // 
            this.lblRequestedAmount.LabelStyle = Krypton.Toolkit.LabelStyle.BoldPanel;
            this.lblRequestedAmount.Location = new System.Drawing.Point(16, 40);
            this.lblRequestedAmount.Name = "lblRequestedAmount";
            this.lblRequestedAmount.Size = new System.Drawing.Size(23, 20);
            this.lblRequestedAmount.TabIndex = 1;
            this.lblRequestedAmount.Values.Text = "—";
            // 
            // cardLoanTerm
            // 
            this.cardLoanTerm.Controls.Add(this.lblLoanTermTitle);
            this.cardLoanTerm.Controls.Add(this.lblLoanTerm);
            this.cardLoanTerm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardLoanTerm.Location = new System.Drawing.Point(364, 0);
            this.cardLoanTerm.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.cardLoanTerm.Name = "cardLoanTerm";
            this.cardLoanTerm.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.cardLoanTerm.Size = new System.Drawing.Size(352, 100);
            this.cardLoanTerm.TabIndex = 1;
            // 
            // lblLoanTermTitle
            // 
            this.lblLoanTermTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblLoanTermTitle.Location = new System.Drawing.Point(16, 14);
            this.lblLoanTermTitle.Name = "lblLoanTermTitle";
            this.lblLoanTermTitle.Size = new System.Drawing.Size(66, 20);
            this.lblLoanTermTitle.TabIndex = 0;
            this.lblLoanTermTitle.Values.Text = "Loan term";
            // 
            // lblLoanTerm
            // 
            this.lblLoanTerm.LabelStyle = Krypton.Toolkit.LabelStyle.BoldPanel;
            this.lblLoanTerm.Location = new System.Drawing.Point(16, 40);
            this.lblLoanTerm.Name = "lblLoanTerm";
            this.lblLoanTerm.Size = new System.Drawing.Size(23, 20);
            this.lblLoanTerm.TabIndex = 1;
            this.lblLoanTerm.Values.Text = "—";
            // 
            // cardCreditScore
            // 
            this.cardCreditScore.Controls.Add(this.lblCreditScoreTitle);
            this.cardCreditScore.Controls.Add(this.lblCreditScore);
            this.cardCreditScore.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardCreditScore.Location = new System.Drawing.Point(728, 0);
            this.cardCreditScore.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.cardCreditScore.Name = "cardCreditScore";
            this.cardCreditScore.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.cardCreditScore.Size = new System.Drawing.Size(355, 100);
            this.cardCreditScore.TabIndex = 2;
            // 
            // lblCreditScoreTitle
            // 
            this.lblCreditScoreTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblCreditScoreTitle.Location = new System.Drawing.Point(16, 14);
            this.lblCreditScoreTitle.Name = "lblCreditScoreTitle";
            this.lblCreditScoreTitle.Size = new System.Drawing.Size(76, 20);
            this.lblCreditScoreTitle.TabIndex = 0;
            this.lblCreditScoreTitle.Values.Text = "Credit score";
            // 
            // lblCreditScore
            // 
            this.lblCreditScore.LabelStyle = Krypton.Toolkit.LabelStyle.BoldPanel;
            this.lblCreditScore.Location = new System.Drawing.Point(16, 40);
            this.lblCreditScore.Name = "lblCreditScore";
            this.lblCreditScore.Size = new System.Drawing.Size(23, 20);
            this.lblCreditScore.TabIndex = 1;
            this.lblCreditScore.Values.Text = "—";
            // 
            // tableAssessment
            // 
            this.tableAssessment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.tableAssessment.ColumnCount = 2;
            this.tableAssessment.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableAssessment.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableAssessment.Controls.Add(this.lblAssessmentTitle, 0, 0);
            this.tableAssessment.Controls.Add(this.btnViewFullApplication, 1, 0);
            this.tableAssessment.Controls.Add(this.lblMonthlyIncomeTitle, 0, 1);
            this.tableAssessment.Controls.Add(this.lblMonthlyIncome, 0, 2);
            this.tableAssessment.Controls.Add(this.lblExistingLoansTitle, 1, 1);
            this.tableAssessment.Controls.Add(this.lblExistingLoans, 1, 2);
            this.tableAssessment.Controls.Add(this.lblAvailableIncomeTitle, 0, 3);
            this.tableAssessment.Controls.Add(this.lblAvailableIncome, 0, 4);
            this.tableAssessment.Controls.Add(this.lblDocumentsTitle, 1, 3);
            this.tableAssessment.Controls.Add(this.lblDocuments, 1, 4);
            this.tableAssessment.Controls.Add(this.lblEvaluationResultTitle, 0, 5);
            this.tableAssessment.Controls.Add(this.lblEvaluationResult, 0, 6);
            this.tableAssessment.Controls.Add(this.lblEvaluatedBy, 0, 7);
            this.tableAssessment.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableAssessment.Location = new System.Drawing.Point(0, 220);
            this.tableAssessment.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.tableAssessment.Name = "tableAssessment";
            this.tableAssessment.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.tableAssessment.RowCount = 8;
            this.tableAssessment.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tableAssessment.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableAssessment.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tableAssessment.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableAssessment.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tableAssessment.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableAssessment.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tableAssessment.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableAssessment.Size = new System.Drawing.Size(1083, 288);
            this.tableAssessment.TabIndex = 2;
            // 
            // lblAssessmentTitle
            // 
            this.lblAssessmentTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAssessmentTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblAssessmentTitle.Location = new System.Drawing.Point(19, 15);
            this.lblAssessmentTitle.Name = "lblAssessmentTitle";
            this.lblAssessmentTitle.Size = new System.Drawing.Size(519, 38);
            this.lblAssessmentTitle.TabIndex = 0;
            this.lblAssessmentTitle.Values.Text = "Application assessment";
            // 
            // btnViewFullApplication
            // 
            this.btnViewFullApplication.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnViewFullApplication.ButtonStyle = Krypton.Toolkit.ButtonStyle.Alternate;
            this.btnViewFullApplication.Location = new System.Drawing.Point(874, 16);
            this.btnViewFullApplication.Name = "btnViewFullApplication";
            this.btnViewFullApplication.Size = new System.Drawing.Size(190, 36);
            this.btnViewFullApplication.TabIndex = 1;
            this.btnViewFullApplication.Values.Text = "View Full Application";
            // 
            // lblMonthlyIncomeTitle
            // 
            this.lblMonthlyIncomeTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMonthlyIncomeTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblMonthlyIncomeTitle.Location = new System.Drawing.Point(19, 59);
            this.lblMonthlyIncomeTitle.Name = "lblMonthlyIncomeTitle";
            this.lblMonthlyIncomeTitle.Size = new System.Drawing.Size(519, 18);
            this.lblMonthlyIncomeTitle.TabIndex = 2;
            this.lblMonthlyIncomeTitle.Values.Text = "Monthly income";
            // 
            // lblMonthlyIncome
            // 
            this.lblMonthlyIncome.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMonthlyIncome.Location = new System.Drawing.Point(19, 83);
            this.lblMonthlyIncome.Name = "lblMonthlyIncome";
            this.lblMonthlyIncome.Size = new System.Drawing.Size(519, 28);
            this.lblMonthlyIncome.TabIndex = 3;
            this.lblMonthlyIncome.Values.Text = "—";
            // 
            // lblExistingLoansTitle
            // 
            this.lblExistingLoansTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblExistingLoansTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblExistingLoansTitle.Location = new System.Drawing.Point(544, 59);
            this.lblExistingLoansTitle.Name = "lblExistingLoansTitle";
            this.lblExistingLoansTitle.Size = new System.Drawing.Size(520, 18);
            this.lblExistingLoansTitle.TabIndex = 4;
            this.lblExistingLoansTitle.Values.Text = "Existing loans";
            // 
            // lblExistingLoans
            // 
            this.lblExistingLoans.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblExistingLoans.Location = new System.Drawing.Point(544, 83);
            this.lblExistingLoans.Name = "lblExistingLoans";
            this.lblExistingLoans.Size = new System.Drawing.Size(520, 28);
            this.lblExistingLoans.TabIndex = 5;
            this.lblExistingLoans.Values.Text = "—";
            // 
            // lblAvailableIncomeTitle
            // 
            this.lblAvailableIncomeTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAvailableIncomeTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblAvailableIncomeTitle.Location = new System.Drawing.Point(19, 117);
            this.lblAvailableIncomeTitle.Name = "lblAvailableIncomeTitle";
            this.lblAvailableIncomeTitle.Size = new System.Drawing.Size(519, 18);
            this.lblAvailableIncomeTitle.TabIndex = 6;
            this.lblAvailableIncomeTitle.Values.Text = "Available monthly income";
            // 
            // lblAvailableIncome
            // 
            this.lblAvailableIncome.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAvailableIncome.Location = new System.Drawing.Point(19, 141);
            this.lblAvailableIncome.Name = "lblAvailableIncome";
            this.lblAvailableIncome.Size = new System.Drawing.Size(519, 28);
            this.lblAvailableIncome.TabIndex = 7;
            this.lblAvailableIncome.Values.Text = "—";
            // 
            // lblDocumentsTitle
            // 
            this.lblDocumentsTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDocumentsTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblDocumentsTitle.Location = new System.Drawing.Point(544, 117);
            this.lblDocumentsTitle.Name = "lblDocumentsTitle";
            this.lblDocumentsTitle.Size = new System.Drawing.Size(520, 18);
            this.lblDocumentsTitle.TabIndex = 8;
            this.lblDocumentsTitle.Values.Text = "Required documents";
            // 
            // lblDocuments
            // 
            this.lblDocuments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDocuments.Location = new System.Drawing.Point(544, 141);
            this.lblDocuments.Name = "lblDocuments";
            this.lblDocuments.Size = new System.Drawing.Size(520, 28);
            this.lblDocuments.TabIndex = 9;
            this.lblDocuments.Values.Text = "—";
            // 
            // lblEvaluationResultTitle
            // 
            this.tableAssessment.SetColumnSpan(this.lblEvaluationResultTitle, 2);
            this.lblEvaluationResultTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEvaluationResultTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblEvaluationResultTitle.Location = new System.Drawing.Point(19, 175);
            this.lblEvaluationResultTitle.Name = "lblEvaluationResultTitle";
            this.lblEvaluationResultTitle.Size = new System.Drawing.Size(1045, 18);
            this.lblEvaluationResultTitle.TabIndex = 10;
            this.lblEvaluationResultTitle.Values.Text = "System evaluation result";
            // 
            // lblEvaluationResult
            // 
            this.tableAssessment.SetColumnSpan(this.lblEvaluationResult, 2);
            this.lblEvaluationResult.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEvaluationResult.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblEvaluationResult.Location = new System.Drawing.Point(19, 199);
            this.lblEvaluationResult.Name = "lblEvaluationResult";
            this.lblEvaluationResult.Size = new System.Drawing.Size(1045, 30);
            this.lblEvaluationResult.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(115)))), ((int)(((byte)(107)))));
            this.lblEvaluationResult.TabIndex = 11;
            this.lblEvaluationResult.Values.Text = "Not assessed";
            // 
            // lblEvaluatedBy
            // 
            this.tableAssessment.SetColumnSpan(this.lblEvaluatedBy, 2);
            this.lblEvaluatedBy.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEvaluatedBy.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblEvaluatedBy.Location = new System.Drawing.Point(19, 235);
            this.lblEvaluatedBy.Name = "lblEvaluatedBy";
            this.lblEvaluatedBy.Size = new System.Drawing.Size(1045, 38);
            this.lblEvaluatedBy.TabIndex = 12;
            this.lblEvaluatedBy.Values.Text = "Evaluated by: —";
            // 
            // tableAuthority
            // 
            this.tableAuthority.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.tableAuthority.ColumnCount = 2;
            this.tableAuthority.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableAuthority.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableAuthority.Controls.Add(this.lblAuthorityTitle, 0, 0);
            this.tableAuthority.Controls.Add(this.lblCurrentLevelTitle, 0, 1);
            this.tableAuthority.Controls.Add(this.lblCurrentLevel, 0, 2);
            this.tableAuthority.Controls.Add(this.lblRequiredLevelTitle, 1, 1);
            this.tableAuthority.Controls.Add(this.lblRequiredLevel, 1, 2);
            this.tableAuthority.Controls.Add(this.lblCurrentApproverTitle, 0, 3);
            this.tableAuthority.Controls.Add(this.lblCurrentApprover, 0, 4);
            this.tableAuthority.Controls.Add(this.lblApprovalLimitTitle, 1, 3);
            this.tableAuthority.Controls.Add(this.lblApprovalLimit, 1, 4);
            this.tableAuthority.Controls.Add(this.lblAuthorityResult, 0, 5);
            this.tableAuthority.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableAuthority.Location = new System.Drawing.Point(0, 520);
            this.tableAuthority.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.tableAuthority.Name = "tableAuthority";
            this.tableAuthority.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.tableAuthority.RowCount = 6;
            this.tableAuthority.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tableAuthority.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableAuthority.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tableAuthority.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableAuthority.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tableAuthority.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableAuthority.Size = new System.Drawing.Size(1083, 218);
            this.tableAuthority.TabIndex = 3;
            // 
            // lblAuthorityTitle
            // 
            this.tableAuthority.SetColumnSpan(this.lblAuthorityTitle, 2);
            this.lblAuthorityTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAuthorityTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblAuthorityTitle.Location = new System.Drawing.Point(19, 15);
            this.lblAuthorityTitle.Name = "lblAuthorityTitle";
            this.lblAuthorityTitle.Size = new System.Drawing.Size(1045, 30);
            this.lblAuthorityTitle.TabIndex = 0;
            this.lblAuthorityTitle.Values.Text = "Approval authority";
            // 
            // lblCurrentLevelTitle
            // 
            this.lblCurrentLevelTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCurrentLevelTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblCurrentLevelTitle.Location = new System.Drawing.Point(19, 51);
            this.lblCurrentLevelTitle.Name = "lblCurrentLevelTitle";
            this.lblCurrentLevelTitle.Size = new System.Drawing.Size(519, 18);
            this.lblCurrentLevelTitle.TabIndex = 1;
            this.lblCurrentLevelTitle.Values.Text = "Current approval level";
            // 
            // lblCurrentLevel
            // 
            this.lblCurrentLevel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCurrentLevel.Location = new System.Drawing.Point(19, 75);
            this.lblCurrentLevel.Name = "lblCurrentLevel";
            this.lblCurrentLevel.Size = new System.Drawing.Size(519, 28);
            this.lblCurrentLevel.TabIndex = 2;
            this.lblCurrentLevel.Values.Text = "—";
            // 
            // lblRequiredLevelTitle
            // 
            this.lblRequiredLevelTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRequiredLevelTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblRequiredLevelTitle.Location = new System.Drawing.Point(544, 51);
            this.lblRequiredLevelTitle.Name = "lblRequiredLevelTitle";
            this.lblRequiredLevelTitle.Size = new System.Drawing.Size(520, 18);
            this.lblRequiredLevelTitle.TabIndex = 3;
            this.lblRequiredLevelTitle.Values.Text = "Required approval level";
            // 
            // lblRequiredLevel
            // 
            this.lblRequiredLevel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRequiredLevel.Location = new System.Drawing.Point(544, 75);
            this.lblRequiredLevel.Name = "lblRequiredLevel";
            this.lblRequiredLevel.Size = new System.Drawing.Size(520, 28);
            this.lblRequiredLevel.TabIndex = 4;
            this.lblRequiredLevel.Values.Text = "—";
            // 
            // lblCurrentApproverTitle
            // 
            this.lblCurrentApproverTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCurrentApproverTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblCurrentApproverTitle.Location = new System.Drawing.Point(19, 109);
            this.lblCurrentApproverTitle.Name = "lblCurrentApproverTitle";
            this.lblCurrentApproverTitle.Size = new System.Drawing.Size(519, 18);
            this.lblCurrentApproverTitle.TabIndex = 5;
            this.lblCurrentApproverTitle.Values.Text = "Current approver";
            // 
            // lblCurrentApprover
            // 
            this.lblCurrentApprover.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCurrentApprover.Location = new System.Drawing.Point(19, 133);
            this.lblCurrentApprover.Name = "lblCurrentApprover";
            this.lblCurrentApprover.Size = new System.Drawing.Size(519, 28);
            this.lblCurrentApprover.TabIndex = 6;
            this.lblCurrentApprover.Values.Text = "—";
            // 
            // lblApprovalLimitTitle
            // 
            this.lblApprovalLimitTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblApprovalLimitTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblApprovalLimitTitle.Location = new System.Drawing.Point(544, 109);
            this.lblApprovalLimitTitle.Name = "lblApprovalLimitTitle";
            this.lblApprovalLimitTitle.Size = new System.Drawing.Size(520, 18);
            this.lblApprovalLimitTitle.TabIndex = 7;
            this.lblApprovalLimitTitle.Values.Text = "Approval limit";
            // 
            // lblApprovalLimit
            // 
            this.lblApprovalLimit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblApprovalLimit.Location = new System.Drawing.Point(544, 133);
            this.lblApprovalLimit.Name = "lblApprovalLimit";
            this.lblApprovalLimit.Size = new System.Drawing.Size(520, 28);
            this.lblApprovalLimit.TabIndex = 8;
            this.lblApprovalLimit.Values.Text = "—";
            // 
            // lblAuthorityResult
            // 
            this.tableAuthority.SetColumnSpan(this.lblAuthorityResult, 2);
            this.lblAuthorityResult.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAuthorityResult.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblAuthorityResult.Location = new System.Drawing.Point(19, 167);
            this.lblAuthorityResult.Name = "lblAuthorityResult";
            this.lblAuthorityResult.Size = new System.Drawing.Size(1045, 36);
            this.lblAuthorityResult.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(115)))), ((int)(((byte)(107)))));
            this.lblAuthorityResult.TabIndex = 9;
            this.lblAuthorityResult.Values.Text = "Approval authority not verified.";
            // 
            // tableDecision
            // 
            this.tableDecision.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.tableDecision.ColumnCount = 1;
            this.tableDecision.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableDecision.Controls.Add(this.lblDecisionTitle, 0, 0);
            this.tableDecision.Controls.Add(this.lblApprovedAmountTitle, 0, 1);
            this.tableDecision.Controls.Add(this.txtApprovedAmount, 0, 2);
            this.tableDecision.Controls.Add(this.lblRemarks, 0, 3);
            this.tableDecision.Controls.Add(this.txtRemarks, 0, 4);
            this.tableDecision.Controls.Add(this.tableActions, 0, 5);
            this.tableDecision.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableDecision.Location = new System.Drawing.Point(0, 750);
            this.tableDecision.Margin = new System.Windows.Forms.Padding(0);
            this.tableDecision.Name = "tableDecision";
            this.tableDecision.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.tableDecision.RowCount = 6;
            this.tableDecision.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tableDecision.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableDecision.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tableDecision.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableDecision.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableDecision.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.tableDecision.Size = new System.Drawing.Size(1083, 310);
            this.tableDecision.TabIndex = 4;
            // 
            // lblDecisionTitle
            // 
            this.lblDecisionTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDecisionTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblDecisionTitle.Location = new System.Drawing.Point(19, 15);
            this.lblDecisionTitle.Name = "lblDecisionTitle";
            this.lblDecisionTitle.Size = new System.Drawing.Size(1045, 30);
            this.lblDecisionTitle.TabIndex = 0;
            this.lblDecisionTitle.Values.Text = "Approval decision";
            // 
            // lblApprovedAmountTitle
            // 
            this.lblApprovedAmountTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblApprovedAmountTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblApprovedAmountTitle.Location = new System.Drawing.Point(19, 51);
            this.lblApprovedAmountTitle.Name = "lblApprovedAmountTitle";
            this.lblApprovedAmountTitle.Size = new System.Drawing.Size(1045, 18);
            this.lblApprovedAmountTitle.TabIndex = 1;
            this.lblApprovedAmountTitle.Values.Text = "Proposed approved amount (₱)";
            // 
            // txtApprovedAmount
            // 
            this.txtApprovedAmount.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.txtApprovedAmount.InputControlStyle = Krypton.Toolkit.InputControlStyle.Custom1;
            this.txtApprovedAmount.Location = new System.Drawing.Point(19, 76);
            this.txtApprovedAmount.Name = "txtApprovedAmount";
            this.txtApprovedAmount.Size = new System.Drawing.Size(300, 36);
            this.txtApprovedAmount.TabIndex = 2;
            // 
            // lblRemarks
            // 
            this.lblRemarks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRemarks.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblRemarks.Location = new System.Drawing.Point(19, 119);
            this.lblRemarks.Name = "lblRemarks";
            this.lblRemarks.Size = new System.Drawing.Size(1045, 22);
            this.lblRemarks.TabIndex = 3;
            this.lblRemarks.Values.Text = "Decision remarks / rejection reason";
            // 
            // txtRemarks
            // 
            this.txtRemarks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtRemarks.InputControlStyle = Krypton.Toolkit.InputControlStyle.Custom1;
            this.txtRemarks.Location = new System.Drawing.Point(19, 147);
            this.txtRemarks.Multiline = true;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRemarks.Size = new System.Drawing.Size(1045, 96);
            this.txtRemarks.TabIndex = 3;
            // 
            // tableActions
            // 
            this.tableActions.ColumnCount = 5;
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 105F));
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 135F));
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 190F));
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 125F));
            this.tableActions.Controls.Add(this.btnReject, 1, 0);
            this.tableActions.Controls.Add(this.btnRecommend, 2, 0);
            this.tableActions.Controls.Add(this.btnConditionalApprove, 3, 0);
            this.tableActions.Controls.Add(this.btnApprove, 4, 0);
            this.tableActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableActions.Location = new System.Drawing.Point(16, 252);
            this.tableActions.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.tableActions.Name = "tableActions";
            this.tableActions.RowCount = 1;
            this.tableActions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableActions.Size = new System.Drawing.Size(1051, 46);
            this.tableActions.TabIndex = 4;
            // 
            // btnReject
            // 
            this.btnReject.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnReject.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom1;
            this.btnReject.Location = new System.Drawing.Point(499, 4);
            this.btnReject.Name = "btnReject";
            this.btnReject.Size = new System.Drawing.Size(99, 38);
            this.btnReject.TabIndex = 4;
            this.btnReject.Values.Text = "Reject";
            // 
            // btnRecommend
            // 
            this.btnRecommend.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRecommend.ButtonStyle = Krypton.Toolkit.ButtonStyle.Alternate;
            this.btnRecommend.Location = new System.Drawing.Point(604, 4);
            this.btnRecommend.Name = "btnRecommend";
            this.btnRecommend.Size = new System.Drawing.Size(129, 38);
            this.btnRecommend.TabIndex = 5;
            this.btnRecommend.Values.Text = "Recommend";
            // 
            // btnConditionalApprove
            // 
            this.btnConditionalApprove.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnConditionalApprove.ButtonStyle = Krypton.Toolkit.ButtonStyle.Alternate;
            this.btnConditionalApprove.Location = new System.Drawing.Point(739, 4);
            this.btnConditionalApprove.Name = "btnConditionalApprove";
            this.btnConditionalApprove.Size = new System.Drawing.Size(184, 38);
            this.btnConditionalApprove.TabIndex = 6;
            this.btnConditionalApprove.Values.Text = "Conditional Approval";
            // 
            // btnApprove
            // 
            this.btnApprove.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnApprove.Location = new System.Drawing.Point(929, 4);
            this.btnApprove.Name = "btnApprove";
            this.btnApprove.Size = new System.Drawing.Size(119, 38);
            this.btnApprove.TabIndex = 7;
            this.btnApprove.Values.Text = "Approve";
            // 
            // ReviewLoanApplicationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(247)))), ((int)(((byte)(244)))));
            this.ClientSize = new System.Drawing.Size(1148, 749);
            this.Controls.Add(this.panelBackground);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "ReviewLoanApplicationForm";
            this.Text = "Review Loan Application";
            this.panelBackground.ResumeLayout(false);
            this.tableMain.ResumeLayout(false);
            this.tableHeader.ResumeLayout(false);
            this.tableHeader.PerformLayout();
            this.tableSummary.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.cardRequestedAmount)).EndInit();
            this.cardRequestedAmount.ResumeLayout(false);
            this.cardRequestedAmount.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cardLoanTerm)).EndInit();
            this.cardLoanTerm.ResumeLayout(false);
            this.cardLoanTerm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cardCreditScore)).EndInit();
            this.cardCreditScore.ResumeLayout(false);
            this.cardCreditScore.PerformLayout();
            this.tableAssessment.ResumeLayout(false);
            this.tableAssessment.PerformLayout();
            this.tableAuthority.ResumeLayout(false);
            this.tableAuthority.PerformLayout();
            this.tableDecision.ResumeLayout(false);
            this.tableDecision.PerformLayout();
            this.tableActions.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Panel panelBackground;
        private TableLayoutPanel tableMain;

        // Header
        private TableLayoutPanel tableHeader;

        private KryptonButton btnBack;
        private KryptonLabel lblApplicationId;
        private KryptonLabel lblApplicationDescription;
        private KryptonLabel lblApplicationStatus;

        // Summary cards
        private TableLayoutPanel tableSummary;

        private KryptonPanel cardRequestedAmount;
        private KryptonPanel cardLoanTerm;
        private KryptonPanel cardCreditScore;

        private KryptonLabel lblRequestedAmountTitle;
        private KryptonLabel lblLoanTermTitle;
        private KryptonLabel lblCreditScoreTitle;

        private KryptonLabel lblRequestedAmount;
        private KryptonLabel lblLoanTerm;
        private KryptonLabel lblCreditScore;

        // Application assessment
        private TableLayoutPanel tableAssessment;

        private KryptonLabel lblAssessmentTitle;
        private KryptonButton btnViewFullApplication;

        private KryptonLabel lblMonthlyIncomeTitle;
        private KryptonLabel lblExistingLoansTitle;
        private KryptonLabel lblAvailableIncomeTitle;
        private KryptonLabel lblDocumentsTitle;

        private KryptonLabel lblMonthlyIncome;
        private KryptonLabel lblExistingLoans;
        private KryptonLabel lblAvailableIncome;
        private KryptonLabel lblDocuments;

        private KryptonLabel lblEvaluationResultTitle;
        private KryptonLabel lblEvaluationResult;
        private KryptonLabel lblEvaluatedBy;

        // Approval authority
        private TableLayoutPanel tableAuthority;

        private KryptonLabel lblAuthorityTitle;

        private KryptonLabel lblCurrentLevelTitle;
        private KryptonLabel lblRequiredLevelTitle;
        private KryptonLabel lblCurrentApproverTitle;
        private KryptonLabel lblApprovalLimitTitle;

        private KryptonLabel lblCurrentLevel;
        private KryptonLabel lblRequiredLevel;
        private KryptonLabel lblCurrentApprover;
        private KryptonLabel lblApprovalLimit;

        private KryptonLabel lblAuthorityResult;

        // Approval decision
        private TableLayoutPanel tableDecision;

        private KryptonLabel lblDecisionTitle;
        private KryptonLabel lblApprovedAmountTitle;
        private AppTextBox txtApprovedAmount;

        private KryptonLabel lblRemarks;
        private AppTextBox txtRemarks;

        private TableLayoutPanel tableActions;

        private KryptonButton btnReject;
        private KryptonButton btnRecommend;
        private KryptonButton btnConditionalApprove;
        private KryptonButton btnApprove;
    }
}


using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;
using LendingSystem.Controls;
using LendingSystem.Theme;

namespace LendingSystem.Forms.LoanApplications.Views
{
    partial class LoanApplicationEvaluationView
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
            this.panelBackground = new Panel();
            this.tableMain = new KryptonTableLayoutPanel();

            // Summary cards
            this.tableSummary = new KryptonTableLayoutPanel();

            this.cardCreditScore = new KryptonPanel();
            this.cardExistingLoans = new KryptonPanel();
            this.cardRequestedAmount = new KryptonPanel();

            this.lblCreditScoreTitle = new KryptonLabel();
            this.lblExistingLoansTitle = new KryptonLabel();
            this.lblRequestedAmountTitle = new KryptonLabel();

            this.lblCreditScore = new KryptonLabel();
            this.lblExistingLoans = new KryptonLabel();
            this.lblRequestedAmount = new KryptonLabel();

            // Financial assessment
            this.tableFinancial = new TableLayoutPanel();

            this.lblFinancialTitle = new KryptonLabel();

            this.lblMonthlyIncomeTitle = new KryptonLabel();
            this.lblMonthlyExpensesTitle = new KryptonLabel();
            this.lblMonthlyObligationsTitle = new KryptonLabel();
            this.lblAvailableIncomeTitle = new KryptonLabel();
            this.lblProposedPaymentTitle = new KryptonLabel();
            this.lblDebtToIncomeTitle = new KryptonLabel();

            this.lblMonthlyIncome = new KryptonLabel();
            this.txtMonthlyExpenses = new AppTextBox();
            this.lblMonthlyObligations = new KryptonLabel();
            this.lblAvailableIncome = new KryptonLabel();
            this.lblProposedPayment = new KryptonLabel();
            this.lblDebtToIncome = new KryptonLabel();

            // Evaluation result
            this.tableEvaluation = new TableLayoutPanel();

            this.lblEvaluationTitle = new KryptonLabel();
            this.lblEvaluationResult = new KryptonLabel();

            this.lblDocumentCheck = new KryptonLabel();
            this.lblCreditCheck = new KryptonLabel();
            this.lblRepaymentCheck = new KryptonLabel();

            this.lblEvaluatedByTitle = new KryptonLabel();
            this.lblEvaluationDateTitle = new KryptonLabel();

            this.lblEvaluatedBy = new KryptonLabel();
            this.lblEvaluationDate = new KryptonLabel();

            this.btnEvaluateApplication = new KryptonButton();


            ((ISupportInitialize)(this.cardCreditScore)).BeginInit();
            ((ISupportInitialize)(this.cardExistingLoans)).BeginInit();
            ((ISupportInitialize)(this.cardRequestedAmount)).BeginInit();

            this.panelBackground.SuspendLayout();
            this.tableMain.SuspendLayout();
            this.tableSummary.SuspendLayout();

            this.cardCreditScore.SuspendLayout();
            this.cardExistingLoans.SuspendLayout();
            this.cardRequestedAmount.SuspendLayout();

            this.tableFinancial.SuspendLayout();
            this.tableEvaluation.SuspendLayout();

            this.SuspendLayout();

            //
            // panelBackground
            //
            this.panelBackground.AutoScroll = true;
            this.panelBackground.BackColor =
                ThemeColors.Background;

            this.panelBackground.Dock = DockStyle.Fill;
            this.panelBackground.Padding =
                new Padding(4, 12, 4, 12);

            this.panelBackground.Name = "panelBackground";

            this.panelBackground.Controls.Add(this.tableMain);

            //
            // tableMain
            //
            this.tableMain.ColumnCount = 1;

            this.tableMain.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.tableMain.RowCount = 3;

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 108F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 260F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 300F));


            this.tableMain.Dock = DockStyle.Top;
            this.tableMain.Height = 668;
            this.tableMain.Margin = new Padding(0);
            this.tableMain.Name = "tableMain";

            this.tableMain.Controls.Add(
                this.tableSummary, 0, 0);

            this.tableMain.Controls.Add(
                this.tableFinancial, 0, 1);

            this.tableMain.Controls.Add(
                this.tableEvaluation, 0, 2);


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
            this.tableSummary.Margin =
                new Padding(0, 0, 0, 12);

            this.tableSummary.Name = "tableSummary";

            this.tableSummary.Controls.Add(
                this.cardCreditScore, 0, 0);

            this.tableSummary.Controls.Add(
                this.cardExistingLoans, 1, 0);

            this.tableSummary.Controls.Add(
                this.cardRequestedAmount, 2, 0);

            //
            // cardCreditScore
            //
            this.cardCreditScore.Dock = DockStyle.Fill;

            this.cardCreditScore.PanelBackStyle =
                PaletteBackStyle.PanelAlternate;

            this.cardCreditScore.Margin =
                new Padding(0, 0, 8, 0);

            this.cardCreditScore.Name = "cardCreditScore";

            this.cardCreditScore.Controls.Add(
                this.lblCreditScoreTitle);

            this.cardCreditScore.Controls.Add(
                this.lblCreditScore);

            //
            // lblCreditScoreTitle
            //
            this.lblCreditScoreTitle.LabelStyle =
                LabelStyle.Custom2;

            this.lblCreditScoreTitle.Location =
                new Point(16, 14);

            this.lblCreditScoreTitle.Name =
                "lblCreditScoreTitle";

            this.lblCreditScoreTitle.Values.Text =
                "Credit score";

            //
            // lblCreditScore
            //
            this.lblCreditScore.LabelStyle =
                LabelStyle.BoldPanel;

            this.lblCreditScore.Location =
                new Point(16, 39);

            this.lblCreditScore.Name = "lblCreditScore";
            this.lblCreditScore.Values.Text = "—";

            //
            // cardExistingLoans
            //
            this.cardExistingLoans.Dock = DockStyle.Fill;

            this.cardExistingLoans.PanelBackStyle =
                PaletteBackStyle.PanelAlternate;

            this.cardExistingLoans.Margin =
                new Padding(4, 0, 4, 0);

            this.cardExistingLoans.Name = "cardExistingLoans";

            this.cardExistingLoans.Controls.Add(
                this.lblExistingLoansTitle);

            this.cardExistingLoans.Controls.Add(
                this.lblExistingLoans);

            //
            // lblExistingLoansTitle
            //
            this.lblExistingLoansTitle.LabelStyle =
                LabelStyle.Custom2;

            this.lblExistingLoansTitle.Location =
                new Point(16, 14);

            this.lblExistingLoansTitle.Name =
                "lblExistingLoansTitle";

            this.lblExistingLoansTitle.Values.Text =
                "Existing loans";

            //
            // lblExistingLoans
            //
            this.lblExistingLoans.LabelStyle =
                LabelStyle.BoldPanel;

            this.lblExistingLoans.Location =
                new Point(16, 39);

            this.lblExistingLoans.Name = "lblExistingLoans";
            this.lblExistingLoans.Values.Text = "—";

            //
            // cardRequestedAmount
            //
            this.cardRequestedAmount.Dock = DockStyle.Fill;

            this.cardRequestedAmount.PanelBackStyle =
                PaletteBackStyle.PanelAlternate;

            this.cardRequestedAmount.Margin =
                new Padding(8, 0, 0, 0);

            this.cardRequestedAmount.Name =
                "cardRequestedAmount";

            this.cardRequestedAmount.Controls.Add(
                this.lblRequestedAmountTitle);

            this.cardRequestedAmount.Controls.Add(
                this.lblRequestedAmount);

            //
            // lblRequestedAmountTitle
            //
            this.lblRequestedAmountTitle.LabelStyle =
                LabelStyle.Custom2;

            this.lblRequestedAmountTitle.Location =
                new Point(16, 14);

            this.lblRequestedAmountTitle.Name =
                "lblRequestedAmountTitle";

            this.lblRequestedAmountTitle.Values.Text =
                "Requested amount";

            //
            // lblRequestedAmount
            //
            this.lblRequestedAmount.LabelStyle =
                LabelStyle.BoldPanel;

            this.lblRequestedAmount.Location =
                new Point(16, 39);

            this.lblRequestedAmount.Name =
                "lblRequestedAmount";

            this.lblRequestedAmount.Values.Text = "—";

            //
            // tableFinancial
            //
            this.tableFinancial.BackColor =
                ThemeColors.Surface;

            this.tableFinancial.ColumnCount = 2;

            this.tableFinancial.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            this.tableFinancial.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            this.tableFinancial.RowCount = 7;

            this.tableFinancial.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 36F));

            this.tableFinancial.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F));

            this.tableFinancial.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 36F));

            this.tableFinancial.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F));

            this.tableFinancial.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 36F));

            this.tableFinancial.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F));

            this.tableFinancial.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableFinancial.Dock = DockStyle.Fill;

            this.tableFinancial.Padding =
                new Padding(16, 12, 16, 12);

            this.tableFinancial.Margin =
                new Padding(0, 0, 0, 12);

            this.tableFinancial.Name = "tableFinancial";

            //
            // lblFinancialTitle
            //
            this.lblFinancialTitle.LabelStyle =
                LabelStyle.Custom1;

            this.lblFinancialTitle.Dock = DockStyle.Fill;
            this.lblFinancialTitle.Name = "lblFinancialTitle";

            this.lblFinancialTitle.Values.Text =
                "Financial assessment";

            //
            // Monthly income
            //
            this.lblMonthlyIncomeTitle.LabelStyle =
                LabelStyle.Custom2;

            this.lblMonthlyIncomeTitle.Dock = DockStyle.Fill;
            this.lblMonthlyIncomeTitle.Name =
                "lblMonthlyIncomeTitle";

            this.lblMonthlyIncomeTitle.Values.Text =
                "Monthly income";

            this.lblMonthlyIncome.Dock = DockStyle.Fill;
            this.lblMonthlyIncome.Name = "lblMonthlyIncome";
            this.lblMonthlyIncome.Values.Text = "—";

            //
            // Monthly expenses
            //
            this.lblMonthlyExpensesTitle.LabelStyle =
                LabelStyle.Custom2;

            this.lblMonthlyExpensesTitle.Dock = DockStyle.Fill;
            this.lblMonthlyExpensesTitle.Name =
                "lblMonthlyExpensesTitle";

            this.lblMonthlyExpensesTitle.Values.Text =
                "Monthly expenses (₱) *";

            this.txtMonthlyExpenses.Dock = DockStyle.Fill;
            this.txtMonthlyExpenses.InputControlStyle = InputControlStyle.Custom1;
            this.txtMonthlyExpenses.MaxLength = 24;
            this.txtMonthlyExpenses.Name = "txtMonthlyExpenses";

            //
            // Existing monthly loan obligations
            //
            this.lblMonthlyObligationsTitle.LabelStyle =
                LabelStyle.Custom2;

            this.lblMonthlyObligationsTitle.Dock =
                DockStyle.Fill;

            this.lblMonthlyObligationsTitle.Name =
                "lblMonthlyObligationsTitle";

            this.lblMonthlyObligationsTitle.Values.Text =
                "Existing monthly loan obligations";

            this.lblMonthlyObligations.Dock = DockStyle.Fill;
            this.lblMonthlyObligations.Name =
                "lblMonthlyObligations";

            this.lblMonthlyObligations.Values.Text = "—";

            //
            // Available monthly income
            //
            this.lblAvailableIncomeTitle.LabelStyle =
                LabelStyle.Custom2;

            this.lblAvailableIncomeTitle.Dock = DockStyle.Fill;
            this.lblAvailableIncomeTitle.Name =
                "lblAvailableIncomeTitle";

            this.lblAvailableIncomeTitle.Values.Text =
                "Remaining monthly income";

            this.lblAvailableIncome.Dock = DockStyle.Fill;
            this.lblAvailableIncome.Name = "lblAvailableIncome";
            this.lblAvailableIncome.Values.Text = "—";

            //
            // Proposed monthly payment
            //
            this.lblProposedPaymentTitle.LabelStyle =
                LabelStyle.Custom2;

            this.lblProposedPaymentTitle.Dock = DockStyle.Fill;

            this.lblProposedPaymentTitle.Name =
                "lblProposedPaymentTitle";

            this.lblProposedPaymentTitle.Values.Text =
                "Proposed monthly payment";

            this.lblProposedPayment.Dock = DockStyle.Fill;
            this.lblProposedPayment.Name =
                "lblProposedPayment";

            this.lblProposedPayment.Values.Text = "—";

            //
            // Projected debt-to-income ratio
            //
            this.lblDebtToIncomeTitle.LabelStyle =
                LabelStyle.Custom2;

            this.lblDebtToIncomeTitle.Dock = DockStyle.Fill;
            this.lblDebtToIncomeTitle.Name =
                "lblDebtToIncomeTitle";

            this.lblDebtToIncomeTitle.Values.Text =
                "Projected debt-to-income ratio";

            this.lblDebtToIncome.Dock = DockStyle.Fill;
            this.lblDebtToIncome.Name = "lblDebtToIncome";
            this.lblDebtToIncome.Values.Text = "—";

            //
            // Add financial assessment controls
            //
            this.tableFinancial.Controls.Add(
                this.lblFinancialTitle, 0, 0);

            this.tableFinancial.SetColumnSpan(
                this.lblFinancialTitle, 2);

            this.tableFinancial.Controls.Add(
                this.lblMonthlyIncomeTitle, 0, 1);

            this.tableFinancial.Controls.Add(
                this.lblMonthlyIncome, 0, 2);

            this.tableFinancial.Controls.Add(
                this.lblMonthlyExpensesTitle, 1, 1);

            this.tableFinancial.Controls.Add(
                this.txtMonthlyExpenses, 1, 2);

            this.tableFinancial.Controls.Add(
                this.lblMonthlyObligationsTitle, 0, 3);

            this.tableFinancial.Controls.Add(
                this.lblMonthlyObligations, 0, 4);

            this.tableFinancial.Controls.Add(
                this.lblAvailableIncomeTitle, 1, 3);

            this.tableFinancial.Controls.Add(
                this.lblAvailableIncome, 1, 4);

            this.tableFinancial.Controls.Add(
                this.lblProposedPaymentTitle, 0, 5);

            this.tableFinancial.Controls.Add(
                this.lblProposedPayment, 0, 6);

            this.tableFinancial.Controls.Add(
                this.lblDebtToIncomeTitle, 1, 5);

            this.tableFinancial.Controls.Add(
                this.lblDebtToIncome, 1, 6);

            //
            // tableEvaluation
            //
            this.tableEvaluation.BackColor =
                ThemeColors.Surface;

            this.tableEvaluation.ColumnCount = 2;

            this.tableEvaluation.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            this.tableEvaluation.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            this.tableEvaluation.RowCount = 8;

            this.tableEvaluation.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 36F));

            this.tableEvaluation.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 36F));

            this.tableEvaluation.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 26F));

            this.tableEvaluation.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 26F));

            this.tableEvaluation.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 26F));

            this.tableEvaluation.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F));

            this.tableEvaluation.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableEvaluation.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 46F));

            this.tableEvaluation.Dock = DockStyle.Fill;

            this.tableEvaluation.Padding =
                new Padding(16, 12, 16, 12);

            this.tableEvaluation.Margin =
                new Padding(0, 0, 0, 12);

            this.tableEvaluation.Name = "tableEvaluation";

            //
            // lblEvaluationTitle
            //
            this.lblEvaluationTitle.LabelStyle =
                LabelStyle.Custom1;

            this.lblEvaluationTitle.Dock = DockStyle.Fill;

            this.lblEvaluationTitle.Name =
                "lblEvaluationTitle";

            this.lblEvaluationTitle.Values.Text =
                "Automated screening result";

            //
            // lblEvaluationResult
            //
            this.lblEvaluationResult.LabelStyle =
                LabelStyle.Custom1;

            this.lblEvaluationResult.StateCommon.ShortText.Color1 =
                ThemeColors.TextSecondary;

            this.lblEvaluationResult.Dock = DockStyle.Fill;
            this.lblEvaluationResult.Name =
                "lblEvaluationResult";

            this.lblEvaluationResult.Values.Text =
                "Not yet evaluated";

            //
            // lblDocumentCheck
            //
            this.lblDocumentCheck.LabelStyle =
                LabelStyle.Custom2;

            this.lblDocumentCheck.Dock = DockStyle.Fill;
            this.lblDocumentCheck.Name = "lblDocumentCheck";

            this.lblDocumentCheck.Values.Text =
                "○ Document completeness — Not assessed";

            //
            // lblCreditCheck
            //
            this.lblCreditCheck.LabelStyle =
                LabelStyle.Custom2;

            this.lblCreditCheck.Dock = DockStyle.Fill;
            this.lblCreditCheck.Name = "lblCreditCheck";

            this.lblCreditCheck.Values.Text =
                "○ Creditworthiness — Not assessed";

            //
            // lblRepaymentCheck
            //
            this.lblRepaymentCheck.LabelStyle =
                LabelStyle.Custom2;

            this.lblRepaymentCheck.Dock = DockStyle.Fill;
            this.lblRepaymentCheck.Name = "lblRepaymentCheck";

            this.lblRepaymentCheck.Values.Text =
                "○ Repayment capacity — Not assessed";

            //
            // Evaluated by
            //
            this.lblEvaluatedByTitle.LabelStyle =
                LabelStyle.Custom2;

            this.lblEvaluatedByTitle.Dock = DockStyle.Fill;
            this.lblEvaluatedByTitle.Name =
                "lblEvaluatedByTitle";

            this.lblEvaluatedByTitle.Values.Text =
                "Evaluated by";

            this.lblEvaluatedBy.Dock = DockStyle.Fill;
            this.lblEvaluatedBy.Name = "lblEvaluatedBy";
            this.lblEvaluatedBy.Values.Text = "—";

            //
            // Evaluation date
            //
            this.lblEvaluationDateTitle.LabelStyle =
                LabelStyle.Custom2;

            this.lblEvaluationDateTitle.Dock = DockStyle.Fill;
            this.lblEvaluationDateTitle.Name =
                "lblEvaluationDateTitle";

            this.lblEvaluationDateTitle.Values.Text =
                "Evaluation date";

            this.lblEvaluationDate.Dock = DockStyle.Fill;
            this.lblEvaluationDate.Name = "lblEvaluationDate";
            this.lblEvaluationDate.Values.Text = "—";

            //
            // btnEvaluateApplication
            //
            this.btnEvaluateApplication.Anchor =
                AnchorStyles.Right;

            this.btnEvaluateApplication.ButtonStyle =
                ButtonStyle.Alternate;

            this.btnEvaluateApplication.Size =
                new Size(210, 38);

            this.btnEvaluateApplication.Name =
                "btnEvaluateApplication";

            this.btnEvaluateApplication.Values.Text =
                "Evaluate Application";

            this.btnEvaluateApplication.Enabled = false;
            this.btnEvaluateApplication.TabIndex = 0;

            //
            // Add evaluation result controls
            //
            this.tableEvaluation.Controls.Add(
                this.lblEvaluationTitle, 0, 0);

            this.tableEvaluation.SetColumnSpan(
                this.lblEvaluationTitle, 2);

            this.tableEvaluation.Controls.Add(
                this.lblEvaluationResult, 0, 1);

            this.tableEvaluation.SetColumnSpan(
                this.lblEvaluationResult, 2);

            this.tableEvaluation.Controls.Add(
                this.lblDocumentCheck, 0, 2);

            this.tableEvaluation.SetColumnSpan(
                this.lblDocumentCheck, 2);

            this.tableEvaluation.Controls.Add(
                this.lblCreditCheck, 0, 3);

            this.tableEvaluation.SetColumnSpan(
                this.lblCreditCheck, 2);

            this.tableEvaluation.Controls.Add(
                this.lblRepaymentCheck, 0, 4);

            this.tableEvaluation.SetColumnSpan(
                this.lblRepaymentCheck, 2);

            this.tableEvaluation.Controls.Add(
                this.lblEvaluatedByTitle, 0, 5);

            this.tableEvaluation.Controls.Add(
                this.lblEvaluatedBy, 0, 6);

            this.tableEvaluation.Controls.Add(
                this.lblEvaluationDateTitle, 1, 5);

            this.tableEvaluation.Controls.Add(
                this.lblEvaluationDate, 1, 6);

            this.tableEvaluation.Controls.Add(
                this.btnEvaluateApplication, 0, 7);

            this.tableEvaluation.SetColumnSpan(
                this.btnEvaluateApplication, 2);

            //
            // LoanApplicationEvaluationView
            //
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;

            this.BackColor = ThemeColors.Background;
            this.Font = new Font("Segoe UI", 9.75F);

            this.Controls.Add(this.panelBackground);

            this.Name = "LoanApplicationEvaluationView";
            this.Size = new Size(1050, 640);

            ((ISupportInitialize)(this.cardCreditScore)).EndInit();
            ((ISupportInitialize)(this.cardExistingLoans)).EndInit();
            ((ISupportInitialize)(this.cardRequestedAmount)).EndInit();

            this.cardCreditScore.ResumeLayout(false);
            this.cardCreditScore.PerformLayout();

            this.cardExistingLoans.ResumeLayout(false);
            this.cardExistingLoans.PerformLayout();

            this.cardRequestedAmount.ResumeLayout(false);
            this.cardRequestedAmount.PerformLayout();

            this.tableFinancial.ResumeLayout(false);
            this.tableFinancial.PerformLayout();

            this.tableEvaluation.ResumeLayout(false);
            this.tableEvaluation.PerformLayout();

            this.tableSummary.ResumeLayout(false);
            this.tableMain.ResumeLayout(false);
            this.panelBackground.ResumeLayout(false);

            this.ResumeLayout(false);
        }

        #endregion

        private Panel panelBackground;
        private KryptonTableLayoutPanel tableMain;

        // Summary cards
        private KryptonTableLayoutPanel tableSummary;

        private KryptonPanel cardCreditScore;
        private KryptonPanel cardExistingLoans;
        private KryptonPanel cardRequestedAmount;

        private KryptonLabel lblCreditScoreTitle;
        private KryptonLabel lblExistingLoansTitle;
        private KryptonLabel lblRequestedAmountTitle;

        private KryptonLabel lblCreditScore;
        private KryptonLabel lblExistingLoans;
        private KryptonLabel lblRequestedAmount;

        // Financial assessment
        private TableLayoutPanel tableFinancial;

        private KryptonLabel lblFinancialTitle;

        private KryptonLabel lblMonthlyIncomeTitle;
        private KryptonLabel lblMonthlyExpensesTitle;
        private KryptonLabel lblMonthlyObligationsTitle;
        private KryptonLabel lblAvailableIncomeTitle;
        private KryptonLabel lblProposedPaymentTitle;
        private KryptonLabel lblDebtToIncomeTitle;

        private KryptonLabel lblMonthlyIncome;
        private AppTextBox txtMonthlyExpenses;
        private KryptonLabel lblMonthlyObligations;
        private KryptonLabel lblAvailableIncome;
        private KryptonLabel lblProposedPayment;
        private KryptonLabel lblDebtToIncome;

        // Evaluation result
        private TableLayoutPanel tableEvaluation;

        private KryptonLabel lblEvaluationTitle;
        private KryptonLabel lblEvaluationResult;

        private KryptonLabel lblDocumentCheck;
        private KryptonLabel lblCreditCheck;
        private KryptonLabel lblRepaymentCheck;

        private KryptonLabel lblEvaluatedByTitle;
        private KryptonLabel lblEvaluationDateTitle;

        private KryptonLabel lblEvaluatedBy;
        private KryptonLabel lblEvaluationDate;

        private KryptonButton btnEvaluateApplication;

    }
}

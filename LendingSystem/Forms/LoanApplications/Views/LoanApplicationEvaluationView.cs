using Krypton.Toolkit;
using LendingSystem.Controls;
using LendingSystem.Models;
using LendingSystem.Managers;
using LendingSystem.Theme;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace LendingSystem.Forms.LoanApplications.Views
{
    public partial class LoanApplicationEvaluationView : UserControl
    {
        private static readonly CultureInfo PesoCulture =
            CultureInfo.GetCultureInfo("en-PH");

        private bool _canEvaluate;
        private bool _hasEvaluation;
        private bool _isEvaluationInProgress;

        public LoanApplicationEvaluationView()
        {
            InitializeComponent();
            btnEvaluateApplication.Click += (sender, args) => EvaluateRequested?.Invoke(this, EventArgs.Empty);
        }

        public event EventHandler EvaluateRequested;

        public bool IsEvaluationInProgress => _isEvaluationInProgress;

        public void SetEvaluationInProgress(bool isInProgress)
        {
            _isEvaluationInProgress = isInProgress;
            UpdateEvaluationButton();
        }

        public void Display(
            LoanApplication application,
            Customer borrower,
            decimal? monthlyObligations,
            bool obligationsAvailable,
            IEnumerable<LoanApplicationDocument> documents,
            bool documentsAvailable,
            string evaluatorName,
            LoanEvaluation evaluation)
        {
            if (application == null)
                throw new ArgumentNullException(nameof(application));

            lblCreditScore.Values.Text = application.CreditScore.HasValue
                ? application.CreditScore.Value.ToString(CultureInfo.InvariantCulture)
                : "Not assessed";
            lblExistingLoans.Values.Text = application.ExistingLoanCount.HasValue
                ? application.ExistingLoanCount.Value.ToString(CultureInfo.InvariantCulture)
                : "Not assessed";
            lblRequestedAmount.Values.Text = FormatAmount(application.RequestedAmount);

            decimal? income = evaluation == null
                ? LoanEvaluationProcessor.ResolveMonthlyIncome(application, borrower)
                : evaluation.MonthlyIncome;
            bool hasOnlineIncome = evaluation == null &&
                (application.DeclaredMonthlyIncome.HasValue ||
                (!(borrower?.MonthlyIncome > 0m) && application.PortalProfileIncome.HasValue));
            lblMonthlyIncomeTitle.Values.Text = application.DeclaredMonthlyIncome.HasValue
                ? "Monthly income (declared online)"
                : hasOnlineIncome ? "Monthly income (portal profile)" : "Monthly income";
            lblMonthlyIncome.Values.Text = income.HasValue
                ? FormatAmount(income.Value)
                : evaluation != null ? "Not recorded for this evaluation"
                : borrower == null ? "Unavailable" : "Not recorded";
            if (hasOnlineIncome && !LoanEvaluationProcessor.IsValidPortalIncome(income))
                lblMonthlyIncome.Values.Text += " — Verify amount before evaluation";

            decimal? expenses = evaluation == null ? application.DeclaredMonthlyExpenses : evaluation.MonthlyExpenses;
            lblMonthlyExpensesTitle.Values.Text = evaluation == null && expenses.HasValue
                ? "Monthly expenses (₱) * · Verify online amount" : "Monthly expenses (₱) *";
            txtMonthlyExpenses.Text = expenses?.ToString("N2", PesoCulture) ?? string.Empty;

            lblMonthlyObligations.Values.Text = evaluation?.ExistingMonthlyObligations.HasValue == true
                ? FormatAmount(evaluation.ExistingMonthlyObligations.Value)
                : evaluation != null
                    ? "Not recorded for this evaluation"
                    : obligationsAvailable && monthlyObligations.HasValue
                        ? FormatAmount(monthlyObligations.Value)
                        : "Unavailable";
            lblAvailableIncome.Values.Text = evaluation?.RemainingMonthlyIncome.HasValue == true
                ? FormatAmount(evaluation.RemainingMonthlyIncome.Value)
                : "Calculated when the application is evaluated";
            lblProposedPayment.Values.Text = evaluation?.ProposedMonthlyPayment.HasValue == true
                ? FormatAmount(evaluation.ProposedMonthlyPayment.Value)
                : "Calculated when the application is evaluated";
            lblDebtToIncome.Values.Text = evaluation?.DebtToIncomeRatio.HasValue == true
                ? evaluation.DebtToIncomeRatio.Value.ToString("N2", CultureInfo.InvariantCulture) + "%"
                : "Calculated when the application is evaluated";

            lblEvaluationResult.Values.Text = string.IsNullOrWhiteSpace(application.EvaluationResult)
                ? "Not yet evaluated"
                : application.EvaluationResult;
            lblEvaluationResult.StateCommon.ShortText.Color1 = GetEvaluationColor(
                application.EvaluationResult);

            DisplayDocumentCheck(documents, documentsAvailable);
            DisplayCreditCheck(application.CreditScore);
            DisplayRepaymentCapacityCheck(
                evaluation,
                borrower,
                obligationsAvailable);

            lblEvaluatedBy.Values.Text = application.EvaluatedBy.HasValue
                ? (string.IsNullOrWhiteSpace(evaluatorName) ? "Unavailable" : evaluatorName)
                : "Not recorded";
            lblEvaluationDate.Values.Text = application.EvaluatedAt.HasValue
                ? application.EvaluatedAt.Value.ToString("MMM d, yyyy", CultureInfo.InvariantCulture)
                : "Not evaluated";

            SetEvaluationEligibility(application);
        }

        public bool TryGetMonthlyExpenses(out decimal monthlyExpenses)
        {
            monthlyExpenses = 0m;
            string input = txtMonthlyExpenses.Text.Trim();

            if (!decimal.TryParse(
                    input,
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out monthlyExpenses) ||
                monthlyExpenses < 0m ||
                decimal.Round(monthlyExpenses, 2, MidpointRounding.AwayFromZero) != monthlyExpenses)
            {
                MessageBox.Show(
                    "Enter monthly expenses as a non-negative amount with no more than two decimal places.",
                    "Repayment Capacity",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtMonthlyExpenses.Focus();
                txtMonthlyExpenses.SelectAll();
                return false;
            }

            return true;
        }

        private void DisplayDocumentCheck(
            IEnumerable<LoanApplicationDocument> documents,
            bool documentsAvailable)
        {
            if (!documentsAvailable || documents == null)
            {
                SetCheck(lblDocumentCheck, "○ Required document status is unavailable", ThemeColors.Warning);
                return;
            }

            List<LoanApplicationDocument> allDocuments = documents.ToList();
            int unknownRequirements = allDocuments.Count(document => !document.IsRequired.HasValue);
            List<LoanApplicationDocument> required = allDocuments
                .Where(document => document.IsRequired == true)
                .ToList();
            int accepted = required.Count(document => string.Equals(
                document.ReviewStatus,
                LoanApplicationDocumentReviewStatuses.Accepted,
                StringComparison.Ordinal));

            if (unknownRequirements > 0)
            {
                SetCheck(
                    lblDocumentCheck,
                    "○ Required documents: " + accepted + " of " + required.Count +
                    " accepted; requirement history is unknown for " +
                    unknownRequirements + " document(s)",
                    ThemeColors.Warning);
                return;
            }

            if (required.Count == 0)
            {
                SetCheck(lblDocumentCheck, "✓ No required documents are recorded", ThemeColors.TextSecondary);
                return;
            }

            bool complete = accepted == required.Count;
            SetCheck(
                lblDocumentCheck,
                (complete ? "✓ " : "○ ") + "Required documents " +
                (complete ? "completed" : "incomplete") +
                " (" + accepted + " of " + required.Count + " accepted)",
                complete ? ThemeColors.Success : ThemeColors.Warning);
        }

        private void DisplayCreditCheck(int? creditScore)
        {
            if (!creditScore.HasValue)
            {
                SetCheck(lblCreditCheck, "○ Credit score has not been assessed", ThemeColors.Warning);
                return;
            }

            if (creditScore.Value >= 60)
            {
                SetCheck(lblCreditCheck, "✓ Credit score meets the current screening threshold", ThemeColors.Success);
                return;
            }

            if (creditScore.Value >= 40)
            {
                SetCheck(lblCreditCheck, "○ Credit score requires further assessment", ThemeColors.Warning);
                return;
            }

            SetCheck(lblCreditCheck, "× Credit score is below the current screening threshold", ThemeColors.Danger);
        }

        private void DisplayRepaymentCapacityCheck(
            LoanEvaluation evaluation,
            Customer borrower,
            bool obligationsAvailable)
        {
            bool hasCapacitySnapshot = evaluation != null &&
                evaluation.MonthlyIncome.HasValue &&
                evaluation.MonthlyExpenses.HasValue &&
                evaluation.ExistingMonthlyObligations.HasValue &&
                evaluation.ProposedMonthlyPayment.HasValue &&
                evaluation.RemainingMonthlyIncome.HasValue &&
                evaluation.DebtToIncomeRatio.HasValue;

            if (hasCapacitySnapshot)
            {
                SetCheck(
                    lblRepaymentCheck,
                    "Repayment figures calculated; officer review required (no automatic pass/fail threshold).",
                    ThemeColors.Warning);
                return;
            }

            string message;
            if (evaluation != null)
            {
                message = "Repayment figures were not recorded for this historical evaluation.";
            }
            else if (borrower == null || !borrower.MonthlyIncome.HasValue ||
                borrower.MonthlyIncome.Value <= 0m)
            {
                message = "Record a positive monthly income in the customer profile before evaluation.";
            }
            else if (!obligationsAvailable)
            {
                message = "Existing loan obligations are unavailable; repayment cannot be calculated.";
            }
            else
            {
                message = "Enter monthly expenses to calculate repayment figures for officer review.";
            }

            SetCheck(lblRepaymentCheck, "○ " + message, ThemeColors.Warning);
        }

        private void SetEvaluationEligibility(LoanApplication application)
        {
            bool underReview = string.Equals(
                application.ApplicationStatus,
                "Under Review",
                StringComparison.Ordinal);

            _canEvaluate = string.Equals(
                application.ApplicationStatus,
                "Pending",
                StringComparison.Ordinal) || underReview;
            _hasEvaluation = application.EvaluatedAt.HasValue ||
                !string.IsNullOrWhiteSpace(application.EvaluationResult);
            UpdateEvaluationButton();
        }

        private void UpdateEvaluationButton()
        {
            btnEvaluateApplication.Enabled = _canEvaluate && !_hasEvaluation &&
                !_isEvaluationInProgress;
            txtMonthlyExpenses.Enabled = _canEvaluate && !_hasEvaluation &&
                !_isEvaluationInProgress;
        }

        private static void SetCheck(KryptonLabel label, string text, Color color)
        {
            label.Values.Text = text;
            label.StateCommon.ShortText.Color1 = color;
        }

        private static Color GetEvaluationColor(string result)
        {
            if (string.Equals(result, "Eligible for Approval", StringComparison.Ordinal))
                return ThemeColors.Success;
            if (string.Equals(result, "Rejected", StringComparison.Ordinal))
                return ThemeColors.Danger;
            if (string.IsNullOrWhiteSpace(result))
                return ThemeColors.TextSecondary;
            return ThemeColors.Warning;
        }

        private static string FormatAmount(decimal amount)
        {
            return amount.ToString("C2", PesoCulture);
        }
    }
}

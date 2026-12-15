using System;
using System.Globalization;
using System.Windows.Forms;
using Krypton.Toolkit;
using LendingSystem.Models;
using LendingSystem.Theme;

namespace LendingSystem.Forms.LoanApplications.Views
{
    public partial class LoanApplicationOverviewView : UserControl
    {
        private static readonly CultureInfo PesoCulture =
            CultureInfo.GetCultureInfo("en-PH");

        public LoanApplicationOverviewView()
        {
            InitializeComponent();
        }

        public void Display(
            LoanApplication application,
            Loan associatedLoan,
            bool loanLookupSucceeded)
        {
            if (application == null)
                throw new ArgumentNullException(nameof(application));

            lblRequestedAmount.Values.Text = FormatAmount(application.RequestedAmount);
            lblApprovedAmount.Values.Text = application.ApprovedAmount.HasValue
                ? FormatAmount(application.ApprovedAmount.Value)
                : "—";
            lblLoanTerm.Values.Text = application.TermMonths +
                (application.TermMonths == 1 ? " month" : " months");

            lblApplicationId.Values.Text = "#" + application.ApplicationId.ToString("D3");
            lblApplicationDate.Values.Text = application.ApplicationDate == default(DateTime)
                ? "—"
                : application.ApplicationDate.ToString("MMM d, yyyy", CultureInfo.InvariantCulture);
            lblBorrower.Values.Text = DisplayValue(application.CustomerName);
            lblLoanProduct.Values.Text = DisplayValue(application.LoanProductName);
            lblLoanPurpose.Values.Text = DisplayValue(application.LoanPurpose);
            lblReleaseDate.Values.Text = application.DesiredReleaseDate.HasValue
                ? application.DesiredReleaseDate.Value.ToString("MMM d, yyyy", CultureInfo.InvariantCulture)
                : "—";

            lblCollateralDescription.Values.Text = DisplayValue(application.CollateralDescription);
            lblCollateralValue.Values.Text = application.CollateralEstimatedValue.HasValue
                ? FormatAmount(application.CollateralEstimatedValue.Value)
                : "—";
            lblCollateralOwner.Values.Text = DisplayValue(application.CollateralOwner);

            bool approved = application.ApprovedAt.HasValue ||
                string.Equals(application.ApplicationStatus, "Approved", StringComparison.Ordinal) ||
                string.Equals(application.ApplicationStatus, "Released", StringComparison.Ordinal);
            bool evaluated = application.EvaluatedAt.HasValue ||
                application.CreditScore.HasValue ||
                !string.IsNullOrWhiteSpace(application.EvaluationResult);

            SetProgress(lblProgressSubmitted, "Submitted",
                application.ApplicationId > 0 && application.ApplicationDate != default(DateTime));
            SetProgress(lblProgressEvaluated, "Evaluated", evaluated);
            SetProgress(lblProgressApproved, "Approved", approved);
            SetProgress(lblProgressLoanCreated, "Loan created",
                loanLookupSucceeded ? (bool?)(associatedLoan != null) : null);
            SetProgress(lblProgressReleased, "Released",
                loanLookupSucceeded
                    ? (bool?)(associatedLoan != null && associatedLoan.DisbursementDate.HasValue)
                    : null);
        }

        private static string FormatAmount(decimal amount)
        {
            return amount.ToString("C2", PesoCulture);
        }

        private static string DisplayValue(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? "—" : value.Trim();
        }

        private static void SetProgress(KryptonLabel label, string title, bool? completed)
        {
            if (!completed.HasValue)
            {
                label.Values.Text = "?\n" + title;
                label.StateCommon.ShortText.Color1 = ThemeColors.Warning;
                return;
            }

            label.Values.Text = (completed.Value ? "✓" : "●") + "\n" + title;
            label.StateCommon.ShortText.Color1 = completed.Value
                ? ThemeColors.Success
                : ThemeColors.TextSecondary;
        }
    }
}

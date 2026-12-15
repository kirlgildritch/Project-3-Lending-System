using System;
using System.Globalization;
using System.Windows.Forms;
using Krypton.Toolkit;
using LendingSystem.Models;
using LendingSystem.Theme;

namespace LendingSystem.Forms.LoanApplications.Views
{
    public partial class LoanApplicationBorrowerView : UserControl
    {
        private static readonly CultureInfo PesoCulture =
            CultureInfo.GetCultureInfo("en-PH");

        private Customer _borrowerProfile;
        private Customer _coMakerProfile;

        public LoanApplicationBorrowerView()
        {
            InitializeComponent();
            btnViewBorrowerProfile.Click += btnViewBorrowerProfile_Click;
            btnViewCoMakerProfile.Click += btnViewCoMakerProfile_Click;
        }

        public event Action<Customer> ViewCustomerProfileRequested;

        public void Display(
            LoanApplication application,
            Customer borrower,
            Customer coMaker,
            decimal? monthlyObligations,
            bool obligationsAvailable)
        {
            if (application == null)
                throw new ArgumentNullException(nameof(application));

            _borrowerProfile = borrower;
            _coMakerProfile = coMaker;

            bool borrowerAvailable = borrower != null;
            bool coMakerWasProvided = application.CoMakerCustomerId.HasValue;

            lblBorrowerName.Values.Text = borrowerAvailable
                ? DisplayValue(borrower.Fullname)
                : DisplayValue(application.CustomerName, "Borrower unavailable");
            lblBorrowerDescription.Values.Text = borrowerAvailable
                ? "Primary borrower · " + DisplayValue(
                    borrower.CustomerClassification, "Classification not recorded") + " customer"
                : "Primary borrower · Customer record unavailable";

            lblContactNumber.Values.Text = borrowerAvailable
                ? DisplayValue(borrower.ContactNumber)
                : "Unavailable";
            lblCustomerStatus.Values.Text = borrowerAvailable
                ? (borrower.IsActive ? "Active" : "Inactive")
                : "Unavailable";
            lblAddress.Values.Text = borrowerAvailable
                ? DisplayValue(borrower.Address)
                : "Unavailable";
            lblClassification.Values.Text = borrowerAvailable
                ? DisplayValue(borrower.CustomerClassification)
                : "Unavailable";
            btnViewBorrowerProfile.Enabled = borrowerAvailable;

            lblEmploymentStatus.Values.Text = borrowerAvailable
                ? DisplayValue(borrower.EmploymentStatus)
                : "Unavailable";
            lblEmployer.Values.Text = borrowerAvailable
                ? DisplayValue(borrower.EmployerName)
                : "Unavailable";
            lblOccupation.Values.Text = borrowerAvailable
                ? DisplayValue(borrower.Occupation)
                : "Unavailable";
            decimal? monthlyIncome = application.DeclaredMonthlyIncome ??
                (borrower?.MonthlyIncome > 0m
                    ? borrower.MonthlyIncome
                    : application.PortalProfileIncome);
            bool incomeFromApplication = application.DeclaredMonthlyIncome.HasValue;
            bool incomeFromPortalProfile = !incomeFromApplication &&
                !(borrower?.MonthlyIncome > 0m) && application.PortalProfileIncome.HasValue;

            lblMonthlyIncomeTitle.Values.Text = incomeFromApplication
                ? "Declared monthly income"
                : incomeFromPortalProfile
                    ? "Portal profile monthly income"
                    : "Monthly income";
            lblMonthlyIncome.Values.Text = borrowerAvailable
                ? monthlyIncome.HasValue ? FormatAmount(monthlyIncome.Value) : "Not recorded"
                : "Unavailable";

            lblMonthlyExpensesTitle.Values.Text = "Monthly expenses declared online";
            lblMonthlyExpenses.Values.Text = borrowerAvailable
                ? application.DeclaredMonthlyExpenses.HasValue
                    ? FormatAmount(application.DeclaredMonthlyExpenses.Value)
                    : "Not declared"
                : "Unavailable";
            lblMonthlyObligations.Values.Text = obligationsAvailable && monthlyObligations.HasValue
                ? FormatAmount(monthlyObligations.Value)
                : "Unavailable";

            // A remaining-income figure needs both expenses and loan obligations.
            lblRemainingIncome.Values.Text = borrowerAvailable && obligationsAvailable
                ? "Unavailable — expenses not recorded"
                : "Unavailable";

            lblCoMakerName.Values.Text = !coMakerWasProvided
                ? "Not provided"
                : coMaker != null ? DisplayValue(coMaker.Fullname) : "Unavailable";
            lblCoMakerRelationship.Values.Text = coMakerWasProvided
                ? "Not recorded"
                : "—";
            lblCoMakerContact.Values.Text = !coMakerWasProvided
                ? "—"
                : coMaker != null ? DisplayValue(coMaker.ContactNumber) : "Unavailable";
            lblCoMakerAddress.Values.Text = !coMakerWasProvided
                ? "—"
                : coMaker != null ? DisplayValue(coMaker.Address) : "Unavailable";
            btnViewCoMakerProfile.Enabled = coMaker != null;
        }

        private void btnViewBorrowerProfile_Click(object sender, EventArgs e)
        {
            if (_borrowerProfile != null)
                ViewCustomerProfileRequested?.Invoke(_borrowerProfile);
        }

        private void btnViewCoMakerProfile_Click(object sender, EventArgs e)
        {
            if (_coMakerProfile != null)
                ViewCustomerProfileRequested?.Invoke(_coMakerProfile);
        }

        private static string FormatAmount(decimal amount)
        {
            return amount.ToString("C2", PesoCulture);
        }

        private static string DisplayValue(string value, string fallback = "—")
        {
            return string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();
        }
    }
}

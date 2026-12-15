using LendingSystem.Models;
using System;
using System.Windows.Forms;

namespace LendingSystem.Forms.Customers
{
    public partial class CustomerLoanDetailsForm : LendingSystem.Forms.Base.AppForm
    {
        public CustomerLoanDetailsForm()
        {
            InitializeComponent();
        }
        public CustomerLoanDetailsForm(Loan loan) : this()
        {
            if (loan == null)
                throw new ArgumentNullException(nameof(loan));

            LoadLoanDetails(loan);
        }

        private void LoadLoanDetails(Loan loan)
        {
            lblTitle.Text = $"Loan Details #{loan.LoanId}";
            lblLoanStatus.Text = $"Status: {loan.LoanStatus}";

            lblLoanAmountValue.Text = $"₱{loan.LoanAmount:N2}";
            lblLoanTermValue.Text = $"{loan.TermMonths} months";

            lblInterestRateValue.Text = $"{loan.InterestRate:0.####}% per annum";

            lblInterestTypeValue.Text = loan.InterestType ?? "—";
            lblInterestMethodValue.Text = loan.InterestMethod ?? "—";

            lblServiceChargeValue.Text = loan.ServiceCharge.HasValue
                ? $"₱{loan.ServiceCharge.Value:N2}" : "—";

            lblReleaseDateValue.Text =
                loan.ReleaseDate?.ToString("MMM dd, yyyy") ?? "—";

            lblMaturityDateValue.Text =
                loan.MaturityDate?.ToString("MMM dd, yyyy") ?? "—";

            lblTotalInterestValue.Text = $"₱{loan.TotalInterest:N2}";
            lblTotalPayableValue.Text = $"₱{loan.TotalPayable:N2}";
            lblMonthlyAmortizationValue.Text = $"₱{loan.MonthlyAmortization:N2}";
            lblOutstandingBalanceValue.Text = $"₱{loan.OutstandingBalance:N2}";
        }


    }
}

using LendingSystem.Managers;
using LendingSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace LendingSystem.Forms.Customers.Views
{
    public partial class LoanHistoryView : UserControl
    {
        private int? _selectedLoanId;
        private readonly LoanManager _loanManager =
    new LoanManager(new CustomerManager());

        private int _customerId;
        private List<Loan> _loans = new List<Loan>();
        public LoanHistoryView()
        {
            InitializeComponent();

            dgvLoans.AutoGenerateColumns = false;
            cmbLoanStatus.SelectedIndex = 0;
        }

        public LoanHistoryView(Customer customer) : this()
        {
            _customerId = customer.CustomerId;

            LoadLoanHistory();
        }
        private void LoadLoanHistory()
        {
            try
            {
                _loans = _loanManager.GetLoansByCustomerId(_customerId);

                ApplyLoanFilter();

                lblTotalLoansValue.Text = _loans.Count.ToString();

                lblActiveLoansValue.Text = _loans
                    .Count(l => l.LoanStatus == "Active")
                    .ToString();

                decimal outstandingBalance = _loans
                    .Where(l => l.DisbursementDate.HasValue &&
                        (l.LoanStatus == "Active" ||
                         l.LoanStatus == "Overdue" ||
                         l.LoanStatus == "Defaulted"))
                    .Sum(l => l.OutstandingBalance);

                lblOutstandingBalanceValue.Text =
                    $"₱{outstandingBalance:N2}";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.GetType().Name);

                _loans.Clear();

                dgvLoans.DataSource = null;
                lblRecordCount.Text = "Unable to load loan records.";
                lblTotalLoansValue.Text = "—";
                lblActiveLoansValue.Text = "—";
                lblOutstandingBalanceValue.Text = "—";

                MessageBox.Show("Unable to load loan history.",
                    "Loading Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void ApplyLoanFilter()
        {
            string status = cmbLoanStatus.SelectedItem as string;

            List<Loan> filteredLoans = _loans;

            if (!string.IsNullOrEmpty(status) &&
                status != "All Statuses")
            {
                filteredLoans = _loans
                    .Where(l => l.LoanStatus == status)
                    .ToList();
            }

            dgvLoans.DataSource = null;
            dgvLoans.DataSource = filteredLoans;
            dgvLoans.CurrentCell = null;
            dgvLoans.ClearSelection();

            lblRecordCount.Text =
                $"Showing {filteredLoans.Count} of {_loans.Count} loan records";
        }

        private void cmbLoanStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_customerId > 0)
                ApplyLoanFilter();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            if (_customerId > 0)
                LoadLoanHistory();
        }

        private void dgvLoans_SelectionChanged(object sender, EventArgs e)
        {
            Loan selectedLoan = dgvLoans.SelectedRows.Count > 0
    ? dgvLoans.SelectedRows[0].DataBoundItem as Loan
    : null;

            _selectedLoanId = selectedLoan?.LoanId;

            btnViewDetails.Enabled = _selectedLoanId.HasValue;
        }

        private void btnViewDetails_Click(object sender, EventArgs e)
        {
            if (!_selectedLoanId.HasValue)
                return;

            Loan loan = _loans.FirstOrDefault(
                l => l.LoanId == _selectedLoanId.Value);

            if (loan == null)
                return;

            using (var form = new CustomerLoanDetailsForm(loan))
            {
                form.ShowDialog(this);
            }
        }
    }
}

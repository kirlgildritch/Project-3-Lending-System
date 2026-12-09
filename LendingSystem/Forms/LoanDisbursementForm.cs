using LendingSystem.Data;
using LendingSystem.Managers;
using LendingSystem.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;

namespace LendingSystem.Forms
{
    public partial class LoanDisbursementForm : Form
    {
        private readonly CustomerManager _customerManager;
        private readonly LoanManager _loanManager;
        private readonly Dictionary<int, Loan> _pendingLoansById = new Dictionary<int, Loan>();
        private readonly Dictionary<int, Customer> _customersByLoanId = new Dictionary<int, Customer>();
        private bool _isDisbursementRunning;

        public LoanDisbursementForm()
        {
            InitializeComponent();

            _customerManager = new CustomerManager();
            _loanManager = new LoanManager(new LoanRepository(), _customerManager);
            btnDisburseLoan.Enabled = false;
        }

        private void LoanDisbursementForm_Load(object sender, EventArgs e)
        {
            LoadPendingLoans();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadPendingLoans();
        }

        private void btnDisburseLoan_Click(object sender, EventArgs e)
        {
            if (_isDisbursementRunning)
            {
                return;
            }

            if (dgvPendingLoans.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select a pending loan first.",
                    "No Loan Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            LoanGridRow selectedRow = dgvPendingLoans.SelectedRows[0].DataBoundItem as LoanGridRow;
            Loan loan;
            Customer customer;

            if (selectedRow == null ||
                !_pendingLoansById.TryGetValue(selectedRow.LoanId, out loan) ||
                loan.LoanId <= 0 ||
                loan.LoanStatus != "Pending" ||
                loan.TotalPayable <= 0m ||
                !_customersByLoanId.TryGetValue(loan.LoanId, out customer))
            {
                MessageBox.Show(
                    "Select a valid pending loan with an existing customer record and a positive total payable amount.",
                    "Invalid Loan Selection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                btnDisburseLoan.Enabled = false;
                return;
            }

            string customerName = customer.Fullname ?? selectedRow.CustomerName;
            DialogResult confirmation = MessageBox.Show(
                "Disburse Loan ID: " + loan.LoanId + "\n" +
                "Customer: " + customerName + "\n" +
                "Total Payable: " + FormatMoney(loan.TotalPayable) +
                "\n\nDo you want to proceed?",
                "Confirm Loan Disbursement",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmation != DialogResult.Yes)
            {
                return;
            }

            _isDisbursementRunning = true;
            btnDisburseLoan.Enabled = false;

            try
            {
                _loanManager.DisburseLoan(loan.LoanId);

                MessageBox.Show(
                    "Loan ID " + loan.LoanId + " was disbursed successfully.",
                    "Disbursement Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadPendingLoans();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to disburse Loan ID " + loan.LoanId + ".\n\n" + ex.Message,
                    "Disbursement Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                _isDisbursementRunning = false;
                dgvPendingLoans_SelectionChanged(dgvPendingLoans, EventArgs.Empty);
            }
        }

        private void LoadPendingLoans()
        {
            btnDisburseLoan.Enabled = false;
            ClearLoanDetails();
            _pendingLoansById.Clear();
            _customersByLoanId.Clear();
            dgvPendingLoans.DataSource = null;

            try
            {
                List<Loan> pendingLoans = _loanManager.GetPendingLoans();
                List<LoanGridRow> rows = new List<LoanGridRow>();
                int missingCustomerCount = 0;

                if (pendingLoans != null)
                {
                    foreach (Loan loan in pendingLoans)
                    {
                        if (loan == null)
                        {
                            continue;
                        }

                        Customer customer = loan.CustomerId > 0
                            ? _customerManager.GetCustomerById(loan.CustomerId)
                            : null;
                        string customerName;

                        if (customer == null)
                        {
                            missingCustomerCount++;
                            customerName = "Customer record not found";
                        }
                        else
                        {
                            _customersByLoanId[loan.LoanId] = customer;
                            customerName = customer.Fullname ?? string.Empty;
                        }

                        _pendingLoansById[loan.LoanId] = loan;
                        rows.Add(new LoanGridRow
                        {
                            LoanId = loan.LoanId,
                            CustomerName = customerName,
                            LoanAmount = loan.LoanAmount,
                            TotalPayable = loan.TotalPayable,
                            LoanStatus = loan.LoanStatus
                        });
                    }
                }

                dgvPendingLoans.DataSource = rows;
                dgvPendingLoans.ClearSelection();
                dgvPendingLoans.CurrentCell = null;
                ClearLoanDetails();

                if (rows.Count == 0)
                {
                    MessageBox.Show(
                        "No pending loans were found.",
                        "Pending Loans",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else if (missingCustomerCount > 0)
                {
                    MessageBox.Show(
                        missingCustomerCount + " pending loan(s) have no matching customer record. " +
                        "Disbursement will remain disabled for those loans.",
                        "Customer Record Missing",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                dgvPendingLoans.DataSource = null;
                _pendingLoansById.Clear();
                _customersByLoanId.Clear();
                ClearLoanDetails();

                MessageBox.Show(
                    "Unable to load pending loans.\n\n" + ex.Message,
                    "Load Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void dgvPendingLoans_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPendingLoans.SelectedRows.Count == 0)
            {
                ClearLoanDetails();
                return;
            }

            LoanGridRow selectedRow = dgvPendingLoans.SelectedRows[0].DataBoundItem as LoanGridRow;
            Loan loan;

            if (selectedRow == null || !_pendingLoansById.TryGetValue(selectedRow.LoanId, out loan))
            {
                ClearLoanDetails();
                return;
            }

            Customer customer;
            bool customerExists = _customersByLoanId.TryGetValue(loan.LoanId, out customer);
            DisplayLoanDetails(loan, customer);
            btnDisburseLoan.Enabled = loan.LoanId > 0 &&
                                      loan.LoanStatus == "Pending" &&
                                      loan.LoanAmount > 0m &&
                                      loan.TotalPayable > 0m &&
                                      customerExists;
        }

        private void DisplayLoanDetails(Loan loan, Customer customer)
        {
            txtCustomerFullName.Text = customer == null
                ? "Customer record not found"
                : customer.Fullname ?? string.Empty;
            txtCustomerContactNumber.Text = customer == null
                ? "N/A"
                : customer.ContactNumber ?? string.Empty;
            txtLoanAmount.Text = FormatMoney(loan.LoanAmount);
            txtInterestRate.Text = loan.InterestRate.ToString("0.####", CultureInfo.CurrentCulture) + "%";
            txtInterestType.Text = loan.InterestType ?? string.Empty;
            txtInterestMethod.Text = loan.InterestMethod ?? string.Empty;
            txtTermMonths.Text = loan.TermMonths.ToString(CultureInfo.CurrentCulture);
            txtTotalInterest.Text = FormatMoney(loan.TotalInterest);
            txtServiceCharge.Text = loan.ServiceCharge.HasValue
                ? FormatMoney(loan.ServiceCharge.Value)
                : "N/A";
            txtTotalPayable.Text = FormatMoney(loan.TotalPayable);
            txtMonthlyAmortization.Text = FormatMoney(loan.MonthlyAmortization);
        }

        private void ClearLoanDetails()
        {
            txtCustomerFullName.Clear();
            txtCustomerContactNumber.Clear();
            txtLoanAmount.Clear();
            txtInterestRate.Clear();
            txtInterestType.Clear();
            txtInterestMethod.Clear();
            txtTermMonths.Clear();
            txtTotalInterest.Clear();
            txtServiceCharge.Clear();
            txtTotalPayable.Clear();
            txtMonthlyAmortization.Clear();
            btnDisburseLoan.Enabled = false;
        }

        private static string FormatMoney(decimal amount)
        {
            return amount.ToString("N2", CultureInfo.CurrentCulture);
        }

        private sealed class LoanGridRow
        {
            public int LoanId { get; set; }
            public string CustomerName { get; set; }
            public decimal LoanAmount { get; set; }
            public decimal TotalPayable { get; set; }
            public string LoanStatus { get; set; }
        }
    }
}

using LendingSystem.Managers;
using LendingSystem.Models;
using LendingSystem.Calculators;
using LendingSystem.Data;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;

namespace LendingSystem.Forms
{
    public partial class PaymentProcessingForm : LendingSystem.Forms.Base.AppForm
    {
        private readonly CustomerManager _customerManager;
        private readonly LoanManager _loanManager;
        private readonly PaymentScheduleManager _paymentScheduleManager;
        private readonly PaymentAllocationManager _paymentAllocationManager;
        private readonly PaymentAllocationCalculator _paymentAllocationCalculator;
        private readonly PaymentManager _paymentManager;
        private readonly UserManager _userManager;
        private bool _isLoadingActiveLoans;
        private bool _isLoadingPaymentHistory;
        private bool _isProcessingPayment;
        private readonly Dictionary<int, Loan> _activeLoansById =
            new Dictionary<int, Loan>();
        private readonly Dictionary<int, Customer> _customersByLoanId =
            new Dictionary<int, Customer>();
        private readonly Dictionary<int, Payment> _paymentsById =
            new Dictionary<int, Payment>();
        private readonly Dictionary<int, PaymentSchedule> _currentSchedulesById =
            new Dictionary<int, PaymentSchedule>();

        public PaymentProcessingForm()
        {
            InitializeComponent();

            _customerManager = new CustomerManager();
            _loanManager = new LoanManager(_customerManager);
            _paymentScheduleManager = new PaymentScheduleManager();
            _paymentAllocationManager = new PaymentAllocationManager();
            _paymentAllocationCalculator = new PaymentAllocationCalculator();
            _paymentManager = new PaymentManager();
            _userManager = new UserManager(new UserRepository());
            dtpPaymentDate.Value = DateTime.Now;
        }

        private void PaymentProcessingForm_Load(object sender, EventArgs e)
        {
            LoadActiveLoans();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadActiveLoans();
        }

        private bool LoadActiveLoans()
        {
            _isLoadingActiveLoans = true;
            try
            {
                ClearLoanDetails();
                ClearPaymentSchedules();
                ClearPaymentHistory();
                ClearAllocationPreview();
                btnPreviewAllocation.Enabled = false;
                btnProcessPayment.Enabled = false;
                _activeLoansById.Clear();
                _customersByLoanId.Clear();
                _currentSchedulesById.Clear();
                dgvActiveLoans.DataSource = null;

                List<Loan> activeLoans = _loanManager.GetActiveLoans();
                List<ActiveLoanGridRow> rows = new List<ActiveLoanGridRow>();
                int missingCustomerCount = 0;

                if (activeLoans != null)
                {
                    foreach (Loan loan in activeLoans)
                    {
                        if (loan == null)
                            continue;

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

                        _activeLoansById[loan.LoanId] = loan;
                        rows.Add(new ActiveLoanGridRow
                        {
                            LoanId = loan.LoanId,
                            CustomerId = loan.CustomerId,
                            CustomerName = customerName,
                            LoanAmount = loan.LoanAmount,
                            OutstandingBalance = loan.OutstandingBalance,
                            LoanStatus = loan.LoanStatus
                        });
                    }
                }

                dgvActiveLoans.DataSource = rows;
                dgvActiveLoans.ClearSelection();
                dgvActiveLoans.CurrentCell = null;
                ClearLoanDetails();

                if (rows.Count == 0)
                {
                    MessageBox.Show(
                        "No active loans were found.",
                        "Active Loans",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else if (missingCustomerCount > 0)
                {
                    MessageBox.Show(
                        missingCustomerCount + " active loan(s) have no matching customer record.",
                        "Customer Record Missing",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }

                return true;
            }
            catch (Exception ex)
            {
                dgvActiveLoans.DataSource = null;
                _activeLoansById.Clear();
                _customersByLoanId.Clear();
                ClearLoanDetails();

                MessageBox.Show(
                    "Unable to load active loans.\n\n" + ex.Message,
                    "Load Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
            finally
            {
                _isLoadingActiveLoans = false;
            }
        }

        private void dgvActiveLoans_SelectionChanged(object sender, EventArgs e)
        {
            if (_isLoadingActiveLoans)
                return;

            ClearAllocationPreview();
            ClearPaymentHistory();

            if (dgvActiveLoans.SelectedRows.Count == 0)
            {
                btnPreviewAllocation.Enabled = false;
                btnProcessPayment.Enabled = false;
                ClearLoanDetails();
                ClearPaymentSchedules();
                return;
            }

            ActiveLoanGridRow selectedRow =
                dgvActiveLoans.SelectedRows[0].DataBoundItem as ActiveLoanGridRow;
            Loan loan;

            if (selectedRow == null ||
                !_activeLoansById.TryGetValue(selectedRow.LoanId, out loan))
            {
                btnPreviewAllocation.Enabled = false;
                btnProcessPayment.Enabled = false;
                ClearLoanDetails();
                ClearPaymentSchedules();
                return;
            }

            DisplaySelectedLoan(loan);
        }

        private bool DisplaySelectedLoan(Loan loan, int? committedPaymentId = null)
        {
            btnPreviewAllocation.Enabled = true;
            btnProcessPayment.Enabled = !_isProcessingPayment;

            Customer customer;
            _customersByLoanId.TryGetValue(loan.LoanId, out customer);
            DisplayLoanDetails(loan, customer);
            bool schedulesLoaded = LoadPaymentSchedules(loan.LoanId, committedPaymentId);
            bool historyLoaded = LoadPaymentHistory(loan.LoanId, committedPaymentId);
            return schedulesLoaded && historyLoaded;
        }

        private void btnProcessPayment_Click(object sender, EventArgs e)
        {
            if (_isProcessingPayment)
                return;

            if (dgvActiveLoans.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Select an active loan before processing a payment.",
                    "Process Payment",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            ActiveLoanGridRow selectedRow =
                dgvActiveLoans.SelectedRows[0].DataBoundItem as ActiveLoanGridRow;
            Loan loan;
            if (selectedRow == null ||
                !_activeLoansById.TryGetValue(selectedRow.LoanId, out loan))
            {
                MessageBox.Show(
                    "The selected loan could not be identified. Refresh the loan list and try again.",
                    "Process Payment",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            decimal paymentAmount = numPaymentAmount.Value;
            if (paymentAmount <= 0m)
            {
                MessageBox.Show(
                    "Enter a payment amount greater than zero.",
                    "Process Payment",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string paymentMethod = cmbPaymentMethod.SelectedItem as string;
            if (string.IsNullOrWhiteSpace(paymentMethod))
            {
                MessageBox.Show(
                    "Select a payment method.",
                    "Process Payment",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirmation = MessageBox.Show(
                "Process a payment for Loan ID " + loan.LoanId + "?\n\n" +
                "Payment Amount: " + FormatPeso(paymentAmount) + "\n" +
                "Payment Method: " + paymentMethod,
                "Confirm Payment",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (confirmation != DialogResult.Yes)
                return;

            _isProcessingPayment = true;
            btnProcessPayment.Enabled = false;

            try
            {
                int paymentId;
                try
                {
                    Payment payment = new Payment
                    {
                        LoanId = loan.LoanId,
                        PaymentAmount = paymentAmount,
                        PaymentMethod = paymentMethod,
                        PaymentDate = dtpPaymentDate.Value,
                        ReferenceNumber = txtReferenceNumber.Text,
                        Remarks = txtRemarks.Text
                    };

                    paymentId = _paymentManager.ProcessPayment(payment);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Unable to process the payment.\n\n" + ex.Message,
                        "Payment Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                try
                {
                    ClearAllocationPreview();
                    numPaymentAmount.Value = 0m;
                    cmbPaymentMethod.SelectedIndex = 0;
                    dtpPaymentDate.Value = DateTime.Now;
                    txtReferenceNumber.Clear();
                    txtRemarks.Clear();

                    bool loansRefreshed = LoadActiveLoans();
                    if (!loansRefreshed)
                    {
                        MessageBox.Show(
                            "Payment was saved successfully. Payment ID: " + paymentId +
                            ". The active-loan list could not be refreshed. Do not submit this payment again.",
                            "Payment Saved; Refresh Issue",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    Loan refreshedLoan;
                    if (!_activeLoansById.TryGetValue(loan.LoanId, out refreshedLoan))
                    {
                        MessageBox.Show(
                            "Payment processed successfully. Payment ID: " + paymentId +
                            ". Loan ID " + loan.LoanId +
                            " is no longer Active, so its selection was cleared.",
                            "Payment Processed",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                        return;
                    }

                    if (RestoreLoanSelection(refreshedLoan, paymentId))
                    {
                        MessageBox.Show(
                            "Payment processed successfully. Payment ID: " + paymentId + ".",
                            "Payment Processed",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Payment was saved successfully. Payment ID: " + paymentId +
                        ". The form could not complete its post-payment refresh. Do not submit this payment again.\n\n" +
                        ex.Message,
                        "Payment Saved; Refresh Issue",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            finally
            {
                _isProcessingPayment = false;
                UpdateProcessPaymentButtonState();
            }
        }

        private bool RestoreLoanSelection(Loan loan, int paymentId)
        {
            DataGridViewRow loanRow = null;
            foreach (DataGridViewRow row in dgvActiveLoans.Rows)
            {
                ActiveLoanGridRow rowData = row.DataBoundItem as ActiveLoanGridRow;
                if (rowData != null && rowData.LoanId == loan.LoanId)
                {
                    loanRow = row;
                    break;
                }
            }

            if (loanRow == null || loanRow.Cells.Count == 0)
            {
                throw new InvalidOperationException(
                    "The refreshed active-loan row could not be selected.");
            }

            _isLoadingActiveLoans = true;
            try
            {
                dgvActiveLoans.ClearSelection();
                dgvActiveLoans.CurrentCell = loanRow.Cells[0];
                loanRow.Selected = true;
            }
            finally
            {
                _isLoadingActiveLoans = false;
            }

            return DisplaySelectedLoan(loan, paymentId);
        }

        private void UpdateProcessPaymentButtonState()
        {
            bool hasSelectedLoan = false;
            if (dgvActiveLoans.SelectedRows.Count > 0)
            {
                ActiveLoanGridRow selectedRow =
                    dgvActiveLoans.SelectedRows[0].DataBoundItem as ActiveLoanGridRow;
                Loan loan;
                hasSelectedLoan = selectedRow != null &&
                    _activeLoansById.TryGetValue(selectedRow.LoanId, out loan);
            }

            btnProcessPayment.Enabled = hasSelectedLoan && !_isProcessingPayment;
        }

        private void btnPreviewAllocation_Click(object sender, EventArgs e)
        {
            ClearAllocationPreview();

            if (dgvActiveLoans.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Select an active loan before previewing an allocation.",
                    "Allocation Preview",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            ActiveLoanGridRow selectedRow =
                dgvActiveLoans.SelectedRows[0].DataBoundItem as ActiveLoanGridRow;
            Loan loan;
            if (selectedRow == null ||
                !_activeLoansById.TryGetValue(selectedRow.LoanId, out loan))
            {
                MessageBox.Show(
                    "The selected loan could not be identified. Refresh the loan list and try again.",
                    "Allocation Preview",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            decimal paymentAmount = numPaymentAmount.Value;
            if (paymentAmount <= 0m)
            {
                MessageBox.Show(
                    "Enter a payment amount greater than zero.",
                    "Allocation Preview",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            int decimalScale = (decimal.GetBits(paymentAmount)[3] >> 16) & 0xFF;
            if (decimalScale > 2)
            {
                MessageBox.Show(
                    "Payment amount cannot have more than two decimal places.",
                    "Allocation Preview",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DateTime paymentDate = dtpPaymentDate.Value;
            if (paymentDate > DateTime.Now)
            {
                MessageBox.Show(
                    "Payment date cannot be in the future.",
                    "Allocation Preview",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                List<PaymentSchedule> schedules =
                    _paymentScheduleManager.GetByLoanId(loan.LoanId);
                List<PaymentAllocation> existingAllocations =
                    _paymentAllocationManager.GetByLoanId(loan.LoanId);

                PaymentAllocationCalculator.AllocationResult result =
                    _paymentAllocationCalculator.Calculate(
                        paymentAmount,
                        paymentDate,
                        schedules,
                        existingAllocations);

                Dictionary<int, PaymentSchedule> schedulesById =
                    new Dictionary<int, PaymentSchedule>();
                foreach (PaymentSchedule schedule in schedules)
                    schedulesById.Add(schedule.ScheduleId, schedule);

                List<AllocationPreviewGridRow> previewRows =
                    new List<AllocationPreviewGridRow>();
                foreach (PaymentAllocation allocation in result.Allocations)
                {
                    PaymentSchedule schedule;
                    if (!schedulesById.TryGetValue(allocation.ScheduleId, out schedule))
                    {
                        throw new InvalidOperationException(
                            "An allocation refers to a schedule that was not loaded for the selected loan.");
                    }

                    previewRows.Add(new AllocationPreviewGridRow
                    {
                        InstallmentNumber = schedule.InstallmentNumber,
                        DueDate = schedule.DueDate,
                        ServiceChargePaid = allocation.ServiceChargePaid,
                        InterestPaid = allocation.InterestPaid,
                        PrincipalPaid = allocation.PrincipalPaid,
                        AllocationAmount = allocation.AllocationAmount
                    });
                }

                dgvAllocationPreview.DataSource = previewRows;
                dgvAllocationPreview.ClearSelection();
                dgvAllocationPreview.CurrentCell = null;
                lblTotalAllocated.Text = "Total Allocated: " +
                    FormatPeso(result.TotalAllocatedAmount);
            }
            catch (Exception ex)
            {
                ClearAllocationPreview();
                MessageBox.Show(
                    "Unable to preview the allocation.\n\n" + ex.Message,
                    "Allocation Preview",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void PaymentPreviewInput_ValueChanged(object sender, EventArgs e)
        {
            ClearAllocationPreview();
        }

        private void ClearAllocationPreview()
        {
            dgvAllocationPreview.DataSource = null;
            dgvAllocationPreview.ClearSelection();
            dgvAllocationPreview.CurrentCell = null;
            lblTotalAllocated.Text = "Total Allocated: ₱0.00";
        }

        private bool LoadPaymentSchedules(int loanId, int? committedPaymentId = null)
        {
            ClearPaymentSchedules();
            _currentSchedulesById.Clear();

            try
            {
                List<PaymentSchedule> schedules =
                    _paymentScheduleManager.GetByLoanId(loanId);
                List<PaymentScheduleGridRow> rows =
                    new List<PaymentScheduleGridRow>();
                List<string> inconsistentInstallments = new List<string>();
                int invalidScheduleCount = 0;

                if (schedules != null)
                {
                    foreach (PaymentSchedule schedule in schedules)
                    {
                        if (schedule == null)
                        {
                            invalidScheduleCount++;
                            continue;
                        }

                        _currentSchedulesById.Add(schedule.ScheduleId, schedule);

                        bool invalidAmounts =
                            schedule.LoanId != loanId ||
                            schedule.PrincipalDue < 0m ||
                            schedule.InterestDue < 0m ||
                            schedule.ServiceChargeDue < 0m ||
                            schedule.TotalDue < 0m ||
                            schedule.AmountPaid < 0m ||
                            schedule.AmountPaid > schedule.TotalDue ||
                            schedule.TotalDue != schedule.PrincipalDue +
                                                  schedule.InterestDue +
                                                  schedule.ServiceChargeDue;

                        string remainingAmountDisplay;
                        if (invalidAmounts)
                        {
                            invalidScheduleCount++;
                            inconsistentInstallments.Add(
                                schedule.InstallmentNumber.ToString(CultureInfo.CurrentCulture));
                            remainingAmountDisplay = "INVALID";
                        }
                        else
                        {
                            decimal remainingAmount = schedule.TotalDue - schedule.AmountPaid;
                            remainingAmountDisplay = FormatPeso(remainingAmount);
                        }

                        rows.Add(new PaymentScheduleGridRow
                        {
                            InstallmentNumber = schedule.InstallmentNumber,
                            DueDate = schedule.DueDate,
                            PrincipalDue = schedule.PrincipalDue,
                            InterestDue = schedule.InterestDue,
                            ServiceChargeDue = schedule.ServiceChargeDue,
                            TotalDue = schedule.TotalDue,
                            AmountPaid = schedule.AmountPaid,
                            RemainingAmountDisplay = remainingAmountDisplay,
                            PaymentStatus = schedule.PaymentStatus ?? string.Empty
                        });
                    }
                }

                dgvPaymentSchedules.DataSource = rows;
                dgvPaymentSchedules.ClearSelection();
                dgvPaymentSchedules.CurrentCell = null;

                if (rows.Count == 0 && invalidScheduleCount == 0)
                {
                    MessageBox.Show(
                        "No payment schedules were found for this loan.",
                        "Payment Schedules",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else if (invalidScheduleCount > 0)
                {
                    string installmentDetails = inconsistentInstallments.Count == 0
                        ? string.Empty
                        : " Installment number(s): " +
                          string.Join(", ", inconsistentInstallments) + ".";

                    MessageBox.Show(
                        invalidScheduleCount +
                        " payment schedule record(s) contain inconsistent data. " +
                        "Their Remaining Amount is marked INVALID." + installmentDetails,
                        "Schedule Data Warning",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }

                return true;
            }
            catch (Exception ex)
            {
                ClearPaymentSchedules();
                _currentSchedulesById.Clear();
                string errorMessage = committedPaymentId.HasValue
                    ? "Payment was saved successfully. Payment ID: " +
                      committedPaymentId.Value +
                      ". The updated payment schedules could not be loaded. Do not submit this payment again.\n\n" +
                      ex.Message
                    : "Unable to load payment schedules.\n\n" + ex.Message;

                MessageBox.Show(
                    errorMessage,
                    "Schedule Load Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
        }

        private bool LoadPaymentHistory(int loanId, int? committedPaymentId = null)
        {
            bool loadSucceeded = false;
            _isLoadingPaymentHistory = true;
            try
            {
                ClearPaymentHistory();
                _paymentsById.Clear();

                List<Payment> payments = _paymentManager.GetByLoanId(loanId);
                List<PaymentHistoryGridRow> rows =
                    new List<PaymentHistoryGridRow>();
                Dictionary<int, string> processedByNames =
                    new Dictionary<int, string>();

                if (payments != null)
                {
                    foreach (Payment payment in payments)
                    {
                        if (payment == null)
                            continue;

                        string processedByName = "Unavailable";
                        if (payment.ProcessedBy.HasValue && payment.ProcessedBy.Value > 0)
                        {
                            if (!processedByNames.TryGetValue(
                                    payment.ProcessedBy.Value,
                                    out processedByName))
                            {
                                User processedBy = _userManager.GetById(
                                    payment.ProcessedBy.Value);
                                processedByName = processedBy == null ||
                                    string.IsNullOrWhiteSpace(processedBy.FullName)
                                    ? "Unavailable"
                                    : processedBy.FullName;
                                processedByNames.Add(
                                    payment.ProcessedBy.Value,
                                    processedByName);
                            }
                        }

                        _paymentsById[payment.PaymentId] = payment;
                        rows.Add(new PaymentHistoryGridRow
                        {
                            PaymentId = payment.PaymentId,
                            PaymentDate = payment.PaymentDate,
                            PaymentAmount = payment.PaymentAmount,
                            PaymentMethod = payment.PaymentMethod ?? string.Empty,
                            ReferenceNumber = payment.ReferenceNumber ?? string.Empty,
                            Remarks = payment.Remarks ?? string.Empty,
                            PrincipalPaid = payment.PrincipalPaid,
                            InterestPaid = payment.InterestPaid,
                            PenaltyPaid = payment.PenaltyPaid,
                            ChargesPaid = payment.ChargesPaid,
                            ProcessedBy = processedByName
                        });
                    }
                }

                dgvPaymentHistory.DataSource = rows;
                dgvPaymentHistory.ClearSelection();
                dgvPaymentHistory.CurrentCell = null;

                if (rows.Count == 0)
                {
                    MessageBox.Show(
                        "No payment history was found for this loan.",
                        "Payment History",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }

                loadSucceeded = true;
            }
            catch (Exception ex)
            {
                ClearPaymentHistory();
                string message = committedPaymentId.HasValue
                    ? "Payment was saved successfully. Payment ID: " +
                      committedPaymentId.Value +
                      ". Payment history could not be refreshed. Do not submit this payment again.\n\n" +
                      ex.Message
                    : "Unable to load payment history.\n\n" + ex.Message;
                MessageBox.Show(
                    message,
                    "Payment History Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                _isLoadingPaymentHistory = false;
            }

            if (loadSucceeded && committedPaymentId.HasValue)
                SelectPaymentHistoryRow(committedPaymentId.Value);

            return loadSucceeded;
        }

        private void SelectPaymentHistoryRow(int paymentId)
        {
            DataGridViewRow matchingRow = null;
            foreach (DataGridViewRow row in dgvPaymentHistory.Rows)
            {
                PaymentHistoryGridRow rowData =
                    row.DataBoundItem as PaymentHistoryGridRow;
                if (rowData != null && rowData.PaymentId == paymentId)
                {
                    matchingRow = row;
                    break;
                }
            }

            _isLoadingPaymentHistory = true;
            try
            {
                dgvPaymentHistory.ClearSelection();
                dgvPaymentHistory.CurrentCell = matchingRow == null ||
                    matchingRow.Cells.Count == 0
                    ? null
                    : matchingRow.Cells[0];

                if (matchingRow != null && matchingRow.Cells.Count > 0)
                    matchingRow.Selected = true;
            }
            finally
            {
                _isLoadingPaymentHistory = false;
            }

            if (matchingRow == null || matchingRow.Cells.Count == 0)
            {
                ClearAllocationDetails();
                return;
            }

            dgvPaymentHistory_SelectionChanged(
                dgvPaymentHistory,
                EventArgs.Empty);
        }

        private void dgvPaymentHistory_SelectionChanged(object sender, EventArgs e)
        {
            if (_isLoadingPaymentHistory)
                return;

            ClearAllocationDetails();
            if (dgvPaymentHistory.SelectedRows.Count == 0)
                return;

            PaymentHistoryGridRow selectedRow =
                dgvPaymentHistory.SelectedRows[0].DataBoundItem as PaymentHistoryGridRow;
            Payment payment;
            if (selectedRow == null ||
                !_paymentsById.TryGetValue(selectedRow.PaymentId, out payment))
            {
                return;
            }

            LoadPaymentAllocations(payment);
        }

        private void LoadPaymentAllocations(Payment payment)
        {
            ClearAllocationDetails();
            try
            {
                List<PaymentAllocation> allocations =
                    _paymentAllocationManager.GetByPaymentId(payment.PaymentId);
                List<PaymentAllocationDetailGridRow> rows =
                    new List<PaymentAllocationDetailGridRow>();
                int missingScheduleCount = 0;

                if (allocations != null)
                {
                    foreach (PaymentAllocation allocation in allocations)
                    {
                        if (allocation == null)
                            continue;

                        PaymentSchedule schedule;
                        bool scheduleFound = _currentSchedulesById.TryGetValue(
                            allocation.ScheduleId,
                            out schedule);
                        if (!scheduleFound)
                            missingScheduleCount++;

                        rows.Add(new PaymentAllocationDetailGridRow
                        {
                            InstallmentNumber = scheduleFound
                                ? (int?)schedule.InstallmentNumber
                                : null,
                            DueDate = scheduleFound
                                ? (DateTime?)schedule.DueDate
                                : null,
                            ServiceChargePaid = allocation.ServiceChargePaid,
                            InterestPaid = allocation.InterestPaid,
                            PrincipalPaid = allocation.PrincipalPaid,
                            AllocationAmount = allocation.AllocationAmount
                        });
                    }
                }

                dgvPaymentAllocationDetails.DataSource = rows;
                dgvPaymentAllocationDetails.ClearSelection();
                dgvPaymentAllocationDetails.CurrentCell = null;

                if (rows.Count == 0)
                {
                    MessageBox.Show(
                        "No allocation details were found for this payment.",
                        "Payment Allocations",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else if (missingScheduleCount > 0)
                {
                    MessageBox.Show(
                        missingScheduleCount +
                        " allocation(s) refer to a schedule that is unavailable for this loan. " +
                        "Installment number and due date are blank for those rows.",
                        "Payment Allocation Warning",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                ClearAllocationDetails();
                MessageBox.Show(
                    "Unable to load payment allocation details.\n\n" + ex.Message,
                    "Payment Allocations Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ClearPaymentHistory()
        {
            dgvPaymentHistory.DataSource = null;
            dgvPaymentHistory.ClearSelection();
            dgvPaymentHistory.CurrentCell = null;
            _paymentsById.Clear();
            ClearAllocationDetails();
        }

        private void ClearAllocationDetails()
        {
            dgvPaymentAllocationDetails.DataSource = null;
            dgvPaymentAllocationDetails.ClearSelection();
            dgvPaymentAllocationDetails.CurrentCell = null;
        }

        private void DisplayLoanDetails(Loan loan, Customer customer)
        {
            txtLoanId.Text = loan.LoanId.ToString(CultureInfo.CurrentCulture);
            txtCustomerName.Text = customer == null
                ? "Customer record not found"
                : customer.Fullname ?? string.Empty;
            txtCustomerContactNumber.Text = customer == null
                ? "N/A"
                : customer.ContactNumber ?? string.Empty;
            txtLoanAmount.Text = FormatMoney(loan.LoanAmount);
            txtOutstandingBalance.Text = FormatMoney(loan.OutstandingBalance);
            txtLoanStatus.Text = loan.LoanStatus ?? string.Empty;
        }

        private void ClearLoanDetails()
        {
            txtLoanId.Clear();
            txtCustomerName.Clear();
            txtCustomerContactNumber.Clear();
            txtLoanAmount.Clear();
            txtOutstandingBalance.Clear();
            txtLoanStatus.Clear();
        }

        private void ClearPaymentSchedules()
        {
            dgvPaymentSchedules.DataSource = null;
            dgvPaymentSchedules.ClearSelection();
            dgvPaymentSchedules.CurrentCell = null;
            _currentSchedulesById.Clear();
        }

        private static string FormatMoney(decimal amount)
        {
            return amount.ToString("N2", CultureInfo.CurrentCulture);
        }

        private static string FormatPeso(decimal amount)
        {
            return "₱" + amount.ToString("N2", CultureInfo.CurrentCulture);
        }

        private sealed class ActiveLoanGridRow
        {
            public int LoanId { get; set; }
            public int CustomerId { get; set; }
            public string CustomerName { get; set; }
            public decimal LoanAmount { get; set; }
            public decimal OutstandingBalance { get; set; }
            public string LoanStatus { get; set; }
        }

        private sealed class PaymentScheduleGridRow
        {
            public int InstallmentNumber { get; set; }
            public DateTime DueDate { get; set; }
            public decimal PrincipalDue { get; set; }
            public decimal InterestDue { get; set; }
            public decimal ServiceChargeDue { get; set; }
            public decimal TotalDue { get; set; }
            public decimal AmountPaid { get; set; }
            public string RemainingAmountDisplay { get; set; }
            public string PaymentStatus { get; set; }
        }

        private sealed class AllocationPreviewGridRow
        {
            public int InstallmentNumber { get; set; }
            public DateTime DueDate { get; set; }
            public decimal ServiceChargePaid { get; set; }
            public decimal InterestPaid { get; set; }
            public decimal PrincipalPaid { get; set; }
            public decimal AllocationAmount { get; set; }
        }

        private sealed class PaymentHistoryGridRow
        {
            public int PaymentId { get; set; }
            public DateTime PaymentDate { get; set; }
            public decimal PaymentAmount { get; set; }
            public string PaymentMethod { get; set; }
            public string ReferenceNumber { get; set; }
            public string Remarks { get; set; }
            public decimal PrincipalPaid { get; set; }
            public decimal InterestPaid { get; set; }
            public decimal PenaltyPaid { get; set; }
            public decimal ChargesPaid { get; set; }
            public string ProcessedBy { get; set; }
        }

        private sealed class PaymentAllocationDetailGridRow
        {
            public int? InstallmentNumber { get; set; }
            public DateTime? DueDate { get; set; }
            public decimal ServiceChargePaid { get; set; }
            public decimal InterestPaid { get; set; }
            public decimal PrincipalPaid { get; set; }
            public decimal AllocationAmount { get; set; }
        }
    }
}

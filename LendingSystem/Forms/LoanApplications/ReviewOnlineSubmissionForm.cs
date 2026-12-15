
using LendingSystem.Forms.Customers;
using LendingSystem.Theme;
using LendingSystem.Managers;
using System.Collections.Generic;
using LendingSystem.Models;
using System;
using System.Windows.Forms;

namespace LendingSystem.Forms.LoanApplications
{
    public partial class ReviewOnlineSubmissionForm : LendingSystem.Forms.Base.AppForm
    {
        private readonly OnlineLoanSubmission submission;
        private readonly OnlineLoanSubmissionManager manager;

        private int? selectedCustomerId;
        private List<Customer> matches = new List<Customer>();

        public ReviewOnlineSubmissionForm()
        {
            InitializeComponent();
        }

        public ReviewOnlineSubmissionForm(
            OnlineLoanSubmission submission,
            OnlineLoanSubmissionManager manager) : this()
        {
            this.submission = submission
                ?? throw new ArgumentNullException(nameof(submission));

            this.manager = manager
                ?? throw new ArgumentNullException(nameof(manager));

            LoadSubmissionDetails();

            btnStartReview.Click += btnStartReview_Click;
            btnFindCustomer.Click += btnFindCustomer_Click;
            btnCreateCustomer.Click += btnCreateCustomer_Click;
            btnReject.Click += btnReject_Click;
            btnNeedsRevision.Click += btnNeedsRevision_Click;
            cmbCustomer.TextChanged += (s, e) => ResetCustomerSelection();
            cmbCustomer.SelectedIndexChanged += (s, e) => ResetCustomerSelection();
            cmbCustomer.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter && !cmbCustomer.DroppedDown)
                {
                    e.SuppressKeyPress = true;
                    btnFindCustomer.PerformClick();
                }
            };
            LoadCustomerSuggestions();

            btnConvert.Click += btnConvert_Click;

            chkIdentityVerified.CheckedChanged +=
                (s, e) => UpdateVerificationControls();

            UpdateVerificationControls();

            btnViewHistory.Click += btnViewHistory_Click;
        }

        private static string Display(string value) =>
            string.IsNullOrWhiteSpace(value) ? "—" : value;

        private void LoadSubmissionDetails()
        {
            lblTitle.Values.Text = $"Submission {submission.ReferenceNumber}";
            lblReference.Text = $"{submission.BorrowerName} · {submission.ProductName}";
            lblStatus.Values.Text = submission.SubmissionStatus;
            lblRequestedAmount.Values.Text = $"₱{submission.RequestedAmount:N2}";
            lblLoanTerm.Values.Text = submission.TermMonths == 1 ? "1 month" : $"{submission.TermMonths} months";
            decimal? income = submission.DeclaredMonthlyIncome ?? submission.MonthlyIncome;
            lblIncomeTitle.Values.Text = submission.DeclaredMonthlyIncome.HasValue
                ? "Declared monthly income" : "Portal profile income";
            lblIncome.Values.Text = income.HasValue ? $"₱{income:N2}" : "Not specified";
            lblExpenses.Text = submission.DeclaredMonthlyExpenses.HasValue
                ? $"₱{submission.DeclaredMonthlyExpenses:N2}" : "Not declared";
            lblAfterExpenses.Text = income.HasValue && submission.DeclaredMonthlyExpenses.HasValue
                ? $"₱{income - submission.DeclaredMonthlyExpenses:N2}" : "—";

            lblBorrowerName.Text = Display(submission.BorrowerName);
            lblContact.Text = Display(submission.ContactNumber);
            lblEmail.Text = Display(submission.Email);
            lblAddress.Text = Display(submission.Address);
            lblEmployment.Text = Display(submission.EmploymentStatus);
            lblEmployer.Text = Display(submission.EmployerName);
            lblOccupation.Text = Display(submission.Occupation);
            lblEmploymentDate.Text = submission.EmploymentStartDate?.ToString("MMM dd, yyyy") ?? "Not specified";

            lblProduct.Text = Display(submission.ProductName);
            lblPurpose.Text = Display(submission.LoanPurpose);
            lblRelease.Text = submission.DesiredReleaseDate?.ToString("MMM dd, yyyy") ?? "Not specified";
            lblSubmitted.Text = submission.SubmittedAt.ToString("MMM dd, yyyy");
            tableCollateral.Visible = !string.IsNullOrWhiteSpace(submission.CollateralDescription)
                || submission.CollateralEstimatedValue.HasValue || !string.IsNullOrWhiteSpace(submission.CollateralOwner);
            lblCollateralDescription.Text = Display(submission.CollateralDescription);
            lblEstimatedValue.Text = submission.CollateralEstimatedValue.HasValue
                ? $"₱{submission.CollateralEstimatedValue:N2}" : "—";
            lblOwner.Text = Display(submission.CollateralOwner);

            lblLinkedCustomer.Text =
                submission.CustomerId.HasValue
                    ? $"Linked Customer ID: {submission.CustomerId.Value}"
                    : "Customer: Not linked";

            txtRemarks.Text =
                submission.ReviewRemarks ?? string.Empty;
        }

        private void UpdateVerificationControls()
        {
            bool underReview =
                submission.SubmissionStatus == "Under Review";
            bool needsCustomerSelection =
                underReview && !submission.CustomerId.HasValue;

            btnStartReview.Visible = btnStartReview.Enabled = submission.SubmissionStatus == "Submitted";
            btnReject.Visible = btnNeedsRevision.Visible = btnConvert.Visible = underReview;
            btnFindCustomer.Visible = needsCustomerSelection;
            chkIdentityVerified.Visible = underReview;
            cmbCustomer.Visible = btnCreateCustomer.Visible = needsCustomerSelection;
            tableRemarks.Visible = underReview || !string.IsNullOrWhiteSpace(txtRemarks.Text);

            cmbCustomer.Enabled = needsCustomerSelection;
            btnFindCustomer.Enabled = needsCustomerSelection;

            btnCreateCustomer.Enabled =
                needsCustomerSelection && !selectedCustomerId.HasValue;

            chkIdentityVerified.Text = submission.CustomerId.HasValue
                ? "I verified the linked customer's identity against the portal records."
                : "Borrower identity has been verified.";

            txtRemarks.Enabled = underReview;

            chkIdentityVerified.Enabled =
                underReview && selectedCustomerId.HasValue;

            btnConvert.Enabled =
                underReview && selectedCustomerId.HasValue && chkIdentityVerified.Checked;

            btnReject.Enabled = underReview;

            btnNeedsRevision.Enabled = underReview;
        }

        private void btnConvert_Click(
            object sender, EventArgs e)
        {
            if (submission.SubmissionStatus != "Under Review" ||
                !selectedCustomerId.HasValue ||
                !chkIdentityVerified.Checked)
            {
                return;
            }

            string remarks = txtRemarks.Text.Trim();

            if (string.IsNullOrWhiteSpace(remarks))
            {
                MessageBox.Show(
                    "Please provide identity verification remarks.");

                return;
            }

            DialogResult result = MessageBox.Show(
                $"Convert {submission.ReferenceNumber} into an official loan application?" +
                $"\r\n\r\nCustomer ID: {selectedCustomerId.Value}" +
                (submission.CustomerId == selectedCustomerId
                    ? "\r\n\r\nThe portal account is already linked to this customer; the existing link will be retained."
                    : "\r\n\r\nThe borrower account will be linked to this customer during conversion.") +
                "\r\nThe loan application will still require evaluation and approval.",
                "Confirm Conversion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                btnConvert.Enabled = false;

                int applicationId = manager.ConvertToApplication(
                    submission.SubmissionId,
                    selectedCustomerId.Value,
                    chkIdentityVerified.Checked,
                    remarks);

                submission.SubmissionStatus = "Converted";
                submission.ApplicationId = applicationId;
                submission.CustomerId = selectedCustomerId.Value;

                MessageBox.Show(
                    "Application converted successfully." +
                    $"\r\nOfficial Application ID: {applicationId}",
                    "Conversion Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex is InvalidOperationException ||
                    ex is ArgumentException ||
                    ex is UnauthorizedAccessException
                        ? ex.Message
                        : "Unable to convert the application.",
                    "Conversion Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                UpdateVerificationControls();
            }
        }


        private void btnStartReview_Click(
            object sender, EventArgs e)
        {
            try
            {
                manager.StartReview(submission.SubmissionId);

                submission.SubmissionStatus = "Under Review";

                lblStatus.Values.Text = submission.SubmissionStatus;
                LoadCustomerSuggestions();

                UpdateVerificationControls();

                MessageBox.Show(
                    "Application is now under review.",
                    "Review Submission",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex is InvalidOperationException ||
                    ex is UnauthorizedAccessException
                        ? ex.Message
                        : "Unable to start review.",
                    "Review Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ResetCustomerSelection()
        {
            selectedCustomerId = null;
            dgvComparison.Visible = false;
            dgvComparison.Rows.Clear();
            chkIdentityVerified.Checked = false;
            lblLinkedCustomer.Text = submission.CustomerId.HasValue
                ? $"Linked Customer ID: {submission.CustomerId}"
                : "Search by ID, name or contact number, or choose a suggestion and click Find Existing Customer.";
            UpdateVerificationControls();
        }

        private void LoadCustomerSuggestions()
        {
            if (submission.SubmissionStatus != "Under Review")
                return;

            if (submission.CustomerId.HasValue)
            {
                SelectCustomer(submission.CustomerId.Value, false);
                return;
            }

            SearchCustomers(string.Empty, false);
        }

        private void SearchCustomers(string search, bool showResults)
        {
            try
            {
                var results = manager.FindCustomers(submission.SubmissionId, search);
                cmbCustomer.Items.Clear();
                matches = results;
                foreach (var customer in matches)
                    cmbCustomer.Items.Add($"#{customer.CustomerId} · {customer.Fullname} · {customer.ContactNumber}");

                cmbCustomer.SelectedIndex = -1;
                cmbCustomer.Text = search;
                ResetCustomerSelection();
                if (matches.Count == 0)
                    lblLinkedCustomer.Text = "No eligible matches. Search by ID, name or contact number before creating a customer.";
                else if (showResults && matches.Count == 1)
                    SelectCustomer(matches[0].CustomerId, true);
                else
                {
                    lblLinkedCustomer.Text = $"{matches.Count} possible matches shown. Choose one and click Find Existing Customer, or search by ID, name or phone.";
                    cmbCustomer.DroppedDown = showResults;
                }
            }
            catch (Exception)
            {
                lblLinkedCustomer.Text = "Customer lookup unavailable. Click Find Existing Customer to retry.";
            }
        }

        private void btnFindCustomer_Click(object sender, EventArgs e)
        {
            string search = cmbCustomer.Text.Trim();
            if (submission.CustomerId.HasValue)
                SelectCustomer(submission.CustomerId.Value, true);
            else if (cmbCustomer.SelectedIndex >= 0)
                SelectCustomer(matches[cmbCustomer.SelectedIndex].CustomerId, true);
            else if (!search.StartsWith("0") && int.TryParse(search, out int id) && id > 0)
                SelectCustomer(id, true);
            else
                SearchCustomers(search, true);
        }

        private void SelectCustomer(int customerId, bool confirm)
        {
            ResetCustomerSelection();
            CustomerComparison comparison;
            try
            {
                comparison = manager.FindCustomer(submission.SubmissionId, customerId);
            }
            catch (InvalidOperationException)
            {
                lblLinkedCustomer.Text = "Cannot link this customer. Verify that both the full name and mobile number match.";
                return;
            }
            catch (Exception)
            {
                lblLinkedCustomer.Text = $"Unable to verify customer #{customerId}. Refresh the submission and try again.";
                return;
            }

            if (comparison == null)
            {
                lblLinkedCustomer.Text = $"Customer #{customerId} is unavailable for linking. Refresh the submission.";
                return;
            }

            var customer = comparison.Record;
            var portal = comparison.Portal;
            string details = $"Customer ID: {customerId}\r\nFull Name: {customer.Fullname}\r\n" +
                $"Contact Number: {customer.ContactNumber}\r\nAddress: {customer.Address}\r\n" +
                $"Identification: {customer.IdentificationType}";

            if (comparison.LinkedMismatch)
                details = "The linked customer's name or mobile differs from the portal account. Verify both records before continuing.\r\n\r\n" +
                    $"Portal name: {portal.Fullname}\r\nPortal mobile: {portal.ContactNumber}\r\n\r\n" + details;

            if (!submission.CustomerId.HasValue && (confirm || comparison.LinkedMismatch) && MessageBox.Show(this,
                details + "\r\n\r\nSelect this customer for identity verification?",
                "Confirm Customer", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            cmbCustomer.Text = customerId.ToString();
            selectedCustomerId = customerId;
            string label = submission.CustomerId.HasValue ? "Linked" : "Selected";
            lblLinkedCustomer.Text = $"{label} customer #{customerId} · {customer.Fullname} — " +
                (comparison.LinkedMismatch ? "Portal identity differs. Verify both records before conversion."
                    : submission.CustomerId.HasValue ? "Review the details before verifying identity."
                    : "The account will be linked upon conversion.");
            if (submission.DeclaredMonthlyIncome.HasValue)
                portal.MonthlyIncome = submission.DeclaredMonthlyIncome;
            ShowComparison(portal, customer);
            UpdateVerificationControls();
        }

        private void ShowComparison(Customer portal, Customer customer)
        {
            AddComparison("First name", portal.FirstName, customer.FirstName);
            AddComparison("Middle name", portal.MiddleName, customer.MiddleName);
            AddComparison("Last name", portal.LastName, customer.LastName);
            AddComparison("Contact number", portal.ContactNumber, customer.ContactNumber,
                OnlineLoanSubmissionManager.MatchesMobile(portal.ContactNumber, customer.ContactNumber));
            AddComparison("Address", portal.Address, customer.Address);
            AddComparison("Employment status", portal.EmploymentStatus, customer.EmploymentStatus);
            AddComparison("Employer", portal.EmployerName, customer.EmployerName);
            AddComparison("Occupation", portal.Occupation, customer.Occupation);
            AddComparison(submission.DeclaredMonthlyIncome.HasValue
                    ? "Declared monthly income" : "Portal profile income",
                portal.MonthlyIncome?.ToString("₱#,##0.00"),
                customer.MonthlyIncome?.ToString("₱#,##0.00"), portal.MonthlyIncome == customer.MonthlyIncome);
            AddComparison("Employment start", portal.EmploymentStartDate?.ToString("MMM dd, yyyy"),
                customer.EmploymentStartDate?.ToString("MMM dd, yyyy"));
            dgvComparison.Visible = true;
            dgvComparison.ClearSelection();
        }

        private void AddComparison(string field, string portal, string customer, bool? match = null)
        {
            string left = CustomerManager.NormalizeWhitespace(portal);
            string right = CustomerManager.NormalizeWhitespace(customer);
            bool equal = match ?? string.Equals(left, right, StringComparison.OrdinalIgnoreCase);
            string result = left == null && right == null ? "Not recorded"
                : left == null || right == null ? "Missing value"
                : equal ? "Matches" : "Different";

            int row = dgvComparison.Rows.Add(field, Display(portal), Display(customer), result);
            AppTheme.ApplyComparisonStyle(dgvComparison.Rows[row].Cells[colComparison.Index],
                left == null && right == null ? (bool?)null : equal);
        }

        private void btnCreateCustomer_Click(object sender, EventArgs e)
        {
            if (submission.SubmissionStatus != "Under Review" ||
                submission.CustomerId.HasValue || selectedCustomerId.HasValue)
                return;

            var initialValues = new Customer
            {
                FirstName = submission.BorrowerFirstName,
                MiddleName = submission.BorrowerMiddleName,
                LastName = submission.BorrowerLastName,
                ContactNumber = submission.ContactNumber,
                Address = submission.Address,
                EmploymentStatus = submission.EmploymentStatus,
                EmployerName = submission.EmployerName,
                Occupation = submission.Occupation,
                MonthlyIncome = submission.MonthlyIncome,
                EmploymentStartDate = submission.EmploymentStartDate
            };

            using (var registration = new NewCustomerDetailsForm(initialValues))
            {
                registration.ShowDialog(this);
                if (registration.RegisteredCustomerId.HasValue)
                    SelectCustomer(registration.RegisteredCustomerId.Value, false);
            }
        }

        private void btnReject_Click(object sender, EventArgs e)
        {
            string remarks = txtRemarks.Text.Trim();

            if (string.IsNullOrWhiteSpace(remarks))
            {
                MessageBox.Show("Please enter a rejection reason.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to reject this submission?",
                "Confirm Rejection",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                manager.RejectSubmission(
                    submission.SubmissionId,
                    remarks);

                submission.SubmissionStatus = "Rejected";

                MessageBox.Show(
                    "Submission rejected successfully.");

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex is ArgumentException ||
                    ex is InvalidOperationException ||
                    ex is UnauthorizedAccessException
                        ? ex.Message
                        : "Unable to reject submission.");
            }
        }


        private void btnNeedsRevision_Click(
            object sender, EventArgs e)
        {
            string remarks = txtRemarks.Text.Trim();

            if (string.IsNullOrWhiteSpace(remarks))
            {
                MessageBox.Show(
                    "Please specify what the borrower needs to correct.");

                return;
            }

            DialogResult result = MessageBox.Show(
                "Return this submission for revision?\r\n\r\n" +
"The revision instructions will be visible to the borrower.",
                "Confirm Revision",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                manager.RequestRevision(
                    submission.SubmissionId,
                    remarks);

                submission.SubmissionStatus = "Needs Revision";

                MessageBox.Show(
                    "Revision requested successfully.");

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex is ArgumentException ||
                    ex is InvalidOperationException ||
                    ex is UnauthorizedAccessException
                        ? ex.Message
                        : "Unable to request revision.");
            }
        }

        private void btnViewHistory_Click(object sender, EventArgs e)
        {
            try
            {
                var history = manager.GetHistory(submission.SubmissionId);
                using (var form = new SubmissionHistoryForm(submission.ReferenceNumber, history))
                    form.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex is UnauthorizedAccessException
                        ? ex.Message
                        : "Unable to load submission history.");
            }
        }


    }
}

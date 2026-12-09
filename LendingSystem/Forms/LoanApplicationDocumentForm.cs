using LendingSystem.Data;
using LendingSystem.Managers;
using LendingSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;


namespace LendingSystem.Forms
{
    public partial class LoanApplicationDocumentForm : Form
    {
        private readonly LoanApplicationManager _loanApplicationManager;
        private readonly LoanApplicationDocumentManager _loanApplicationDocumentManager;
        private readonly CustomerManager _customerManager;

        private int _selectedLoanApplicationDocumentId = 0;
        private List<LoanApplicationDocument> _applicationDocuments =
            new List<LoanApplicationDocument>();

        public LoanApplicationDocumentForm()
        {
            InitializeComponent();
            _loanApplicationManager = new LoanApplicationManager(
    new LoanApplicationRepository(),
    new UserManager(new UserRepository()),
    new LoanApprovalDecisionRepository(),
    new LoanApprovalConditionManager(new LoanApprovalConditionRepository()),
    new LoanProductRepository());

            _loanApplicationDocumentManager = new LoanApplicationDocumentManager(new LoanApplicationDocumentRepository());
            _customerManager = new CustomerManager();

            cmbDocumentStatus.Items.Clear();
            cmbDocumentStatus.Items.AddRange(new object[]
            {
                LoanApplicationDocumentReviewStatuses.NotSubmitted,
                LoanApplicationDocumentReviewStatuses.Submitted,
                LoanApplicationDocumentReviewStatuses.UnderReview,
                LoanApplicationDocumentReviewStatuses.Accepted,
                LoanApplicationDocumentReviewStatuses.NeedsResubmission
            });
            cmbDocumentStatus.SelectedItem = LoanApplicationDocumentReviewStatuses.NotSubmitted;

            cmbChecklistFilter.Items.AddRange(new object[]
            {
                "All documents",
                "Required outstanding"
            });
            cmbChecklistFilter.SelectedIndex = 0;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedLoanApplicationDocumentId == 0)
            {
                MessageBox.Show(
                    "Please select a document first.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string reviewStatus = cmbDocumentStatus.SelectedItem == null
                    ? null
                    : cmbDocumentStatus.SelectedItem.ToString();

                if (!LoanApplicationDocumentReviewStatuses.IsValid(reviewStatus))
                {
                    MessageBox.Show(
                        "Please select a valid document review status.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                LoanApplicationDocument document = new LoanApplicationDocument
                {
                    LoanApplicationDocumentId = _selectedLoanApplicationDocumentId,
                    ReviewStatus = reviewStatus,
                    IsSubmitted = reviewStatus != LoanApplicationDocumentReviewStatuses.NotSubmitted,
                    SubmittedAt = dtpSubmissionDate.Checked
                        ? dtpSubmissionDate.Value
                        : (DateTime?)null,
                    Remarks = txtRemarks.Text.Trim()
                };

                _loanApplicationDocumentManager.Update(document);

                MessageBox.Show(
                    "Document updated successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                if (cmbApplication.SelectedItem is LoanApplication application)
                {
                    LoadDocuments(application.ApplicationId);
                }

                btnClear_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error updating document: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ResetDocumentEditor();
            dgvDocuments.ClearSelection();
        }

        private void ResetDocumentEditor()
        {
            _selectedLoanApplicationDocumentId = 0;
            cmbDocumentStatus.SelectedItem = LoanApplicationDocumentReviewStatuses.NotSubmitted;
            dtpSubmissionDate.Checked = false;
            txtRemarks.Clear();
        }

        private void LoanApplicationDocumentForm_Load(object sender, EventArgs e)
        {

            LoadApplications();
        }

        private void LoadApplications()
        {
            try
            {
                List<LoanApplication> applications = _loanApplicationManager.GetAll();

                cmbApplication.DataSource = null;
                cmbApplication.DisplayMember = "ApplicationId";
                cmbApplication.ValueMember = "ApplicationId";
                cmbApplication.DataSource = applications;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading loan applications: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void cmbApplication_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbApplication.SelectedItem is LoanApplication application)
            {
                txtApplicationId.Text = application.ApplicationId.ToString();
                txtLoanProductName.Text = application.LoanProductName ?? string.Empty;
                LoadBorrower(application.CustomerId);
                LoadDocuments(application.ApplicationId);
                return;
            }

            txtApplicationId.Clear();
            txtBorrower.Clear();
            txtLoanProductName.Clear();
            _applicationDocuments.Clear();
            RefreshDocumentChecklist();
        }

        private void LoadBorrower(int customerId)
        {
            try
            {
                Customer customer = _customerManager.GetCustomerById(customerId);

                if (customer != null)
                {
                    txtBorrower.Text = customer.Fullname;
                }
                else
                {
                    txtBorrower.Clear();
                }
            }
            catch (Exception ex)
            {
                txtBorrower.Clear();
                MessageBox.Show(
                    "Error loading borrower information: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void LoadDocuments(int applicationId)
        {
            try
            {
                _applicationDocuments =
                    _loanApplicationDocumentManager.GetByApplicationId(applicationId);
                RefreshDocumentChecklist();
            }
            catch (Exception ex)
            {
                _applicationDocuments.Clear();
                RefreshDocumentChecklist();
                MessageBox.Show(
                    "Error loading application documents: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void FormatDocumentGrid()
        {
            if (!dgvDocuments.Columns.Contains("DocumentName") ||
                !dgvDocuments.Columns.Contains("IsRequired") ||
                !dgvDocuments.Columns.Contains("ReviewStatus") ||
                !dgvDocuments.Columns.Contains("SubmittedAt"))
            {
                return;
            }

            ReplaceBooleanColumnWithTextColumn("IsRequired", "Requirement");

            dgvDocuments.Columns["LoanApplicationDocumentId"].Visible = false;
            dgvDocuments.Columns["ApplicationId"].Visible = false;
            dgvDocuments.Columns["LoanProductDocumentId"].Visible = false;
            dgvDocuments.Columns["IsSubmitted"].Visible = false;
            dgvDocuments.Columns["Remarks"].Visible = false;

            dgvDocuments.Columns["DocumentName"].HeaderText = "Document Name";
            dgvDocuments.Columns["DocumentName"].DisplayIndex = 0;
            dgvDocuments.Columns["IsRequired"].DisplayIndex = 1;
            dgvDocuments.Columns["ReviewStatus"].HeaderText = "Review Status";
            dgvDocuments.Columns["ReviewStatus"].DisplayIndex = 2;
            dgvDocuments.Columns["SubmittedAt"].HeaderText = "Submission Date";
            dgvDocuments.Columns["SubmittedAt"].DisplayIndex = 3;
            dgvDocuments.Columns["SubmittedAt"].DefaultCellStyle.Format = "g";
        }

        private void ReplaceBooleanColumnWithTextColumn(string propertyName, string headerText)
        {
            int displayIndex = dgvDocuments.Columns[propertyName].DisplayIndex;
            dgvDocuments.Columns.Remove(propertyName);

            DataGridViewTextBoxColumn textColumn = new DataGridViewTextBoxColumn
            {
                Name = propertyName,
                DataPropertyName = propertyName,
                HeaderText = headerText,
                SortMode = DataGridViewColumnSortMode.Automatic
            };

            dgvDocuments.Columns.Add(textColumn);
            textColumn.DisplayIndex = displayIndex;
        }

        private void dgvDocuments_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            string columnName = dgvDocuments.Columns[e.ColumnIndex].Name;
            if (columnName == "IsRequired")
            {
                e.Value = e.Value == null || e.Value == DBNull.Value
                    ? "Legacy: unknown"
                    : Convert.ToBoolean(e.Value) ? "Required" : "Optional";
                e.FormattingApplied = true;
            }
        }

        private void RefreshDocumentChecklist()
        {
            IEnumerable<LoanApplicationDocument> documents = _applicationDocuments;
            if (cmbChecklistFilter.SelectedIndex == 1)
            {
                documents = documents.Where(document =>
                    document.IsRequired == true &&
                    document.ReviewStatus != LoanApplicationDocumentReviewStatuses.Accepted);
            }

            dgvDocuments.DataSource = null;
            dgvDocuments.DataSource = documents.ToList();
            FormatDocumentGrid();
            dgvDocuments.ClearSelection();
            ResetDocumentEditor();

            if (_applicationDocuments.Count == 0)
            {
                lblChecklistSummary.Text = "No document checklist records are available for this application.";
                return;
            }

            int requiredCount = _applicationDocuments.Count(document => document.IsRequired == true);
            int acceptedRequiredCount = _applicationDocuments.Count(document =>
                document.IsRequired == true &&
                document.ReviewStatus == LoanApplicationDocumentReviewStatuses.Accepted);
            int outstandingRequiredCount = requiredCount - acceptedRequiredCount;
            int optionalCount = _applicationDocuments.Count(document => document.IsRequired == false);
            int legacyRequirementCount = _applicationDocuments.Count(document => !document.IsRequired.HasValue);

            lblChecklistSummary.Text = string.Format(
                "Required accepted: {0}/{1}  |  Outstanding: {2}  |  Optional: {3}  |  Legacy unknown: {4}",
                acceptedRequiredCount,
                requiredCount,
                outstandingRequiredCount,
                optionalCount,
                legacyRequirementCount);
        }

        private void cmbChecklistFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbApplication.SelectedItem is LoanApplication)
            {
                RefreshDocumentChecklist();
            }
        }

        private void dgvDocuments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvDocuments.Rows[e.RowIndex];

            _selectedLoanApplicationDocumentId =
                Convert.ToInt32(row.Cells["LoanApplicationDocumentId"].Value);

            bool isSubmitted =
                Convert.ToBoolean(row.Cells["IsSubmitted"].Value);

            string reviewStatus = Convert.ToString(row.Cells["ReviewStatus"].Value);
            cmbDocumentStatus.SelectedItem = LoanApplicationDocumentReviewStatuses.IsValid(reviewStatus)
                ? reviewStatus
                : isSubmitted
                    ? LoanApplicationDocumentReviewStatuses.Submitted
                    : LoanApplicationDocumentReviewStatuses.NotSubmitted;

            object submittedAtValue = row.Cells["SubmittedAt"].Value;

            if (submittedAtValue != null && submittedAtValue != DBNull.Value)
            {
                dtpSubmissionDate.Value = Convert.ToDateTime(submittedAtValue);
                dtpSubmissionDate.Checked = true;
            }
            else
            {
                dtpSubmissionDate.Checked = false;
            }

            txtRemarks.Text = Convert.ToString(
                row.Cells["Remarks"].Value
            );
        }
    }
}

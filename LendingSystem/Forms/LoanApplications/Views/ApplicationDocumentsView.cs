using LendingSystem.Models;
using LendingSystem.Theme;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace LendingSystem.Forms.LoanApplications.Views
{
    public partial class ApplicationDocumentsView : UserControl
    {
        private List<LoanApplicationDocument> _documents =
            new List<LoanApplicationDocument>();
        private LoanApplicationDocument _selectedDocument;
        private bool _bindingDocuments;

        public ApplicationDocumentsView()
        {
            InitializeComponent();

            cmbReviewStatus.Items.AddRange(new object[]
            {
                LoanApplicationDocumentReviewStatuses.NotSubmitted,
                LoanApplicationDocumentReviewStatuses.Submitted,
                LoanApplicationDocumentReviewStatuses.UnderReview,
                LoanApplicationDocumentReviewStatuses.Accepted,
                LoanApplicationDocumentReviewStatuses.NeedsResubmission
            });
            cmbReviewStatus.SelectedItem = LoanApplicationDocumentReviewStatuses.NotSubmitted;
            cmbDocumentFilter.SelectedIndex = 0;

            cmbDocumentFilter.SelectedIndexChanged += cmbDocumentFilter_SelectedIndexChanged;
            cmbReviewStatus.SelectedIndexChanged += cmbReviewStatus_SelectedIndexChanged;
            dgvDocuments.SelectionChanged += dgvDocuments_SelectionChanged;
            dgvDocuments.CellFormatting += dgvDocuments_CellFormatting;
            btnSaveReview.Click += btnSaveReview_Click;
            btnCancelReview.Click += btnCancelReview_Click;

            SetReviewEditorEnabled(false);
        }

        public event Action<LoanApplicationDocument> UpdateRequested;

        public void DisplayDocuments(IEnumerable<LoanApplicationDocument> documents)
        {
            _documents = (documents ?? Enumerable.Empty<LoanApplicationDocument>())
                .Where(document => document != null)
                .OrderBy(document => document.DocumentName ?? string.Empty,
                    StringComparer.CurrentCultureIgnoreCase)
                .ToList();

            UpdateSummary();
            ApplyFilter();
        }

        public void DisplayUnavailable()
        {
            _documents.Clear();
            lblRequiredCount.Values.Text = "—";
            lblAcceptedCount.Values.Text = "—";
            lblOutstandingCount.Values.Text = "—";
            lblDocumentProgress.Values.Text = "Document checklist unavailable.";
            progressDocuments.Value = 0;

            _bindingDocuments = true;
            try
            {
                dgvDocuments.DataSource = null;
                dgvDocuments.ClearSelection();
            }
            finally
            {
                _bindingDocuments = false;
            }

            ResetReviewEditor();
            lblDocumentSelection.Values.Text =
                "Unable to load this application's document checklist.";
        }

        private void UpdateSummary()
        {
            int requiredCount = _documents.Count(document => document.IsRequired == true);
            int acceptedCount = _documents.Count(document =>
                document.IsRequired == true &&
                GetReviewStatus(document) == LoanApplicationDocumentReviewStatuses.Accepted);
            int outstandingCount = requiredCount - acceptedCount;

            lblRequiredCount.Values.Text = requiredCount.ToString(CultureInfo.InvariantCulture);
            lblAcceptedCount.Values.Text = acceptedCount.ToString(CultureInfo.InvariantCulture);
            lblOutstandingCount.Values.Text = outstandingCount.ToString(CultureInfo.InvariantCulture);

            if (requiredCount == 0)
            {
                lblDocumentProgress.Values.Text =
                    "No required documents are defined for this application.";
                progressDocuments.Value = 0;
                return;
            }

            lblDocumentProgress.Values.Text = string.Format(
                CultureInfo.InvariantCulture,
                "{0} of {1} required documents accepted.",
                acceptedCount,
                requiredCount);
            progressDocuments.Value = acceptedCount * 100 / requiredCount;
        }

        private void ApplyFilter()
        {
            IEnumerable<LoanApplicationDocument> visibleDocuments = _documents;
            if (cmbDocumentFilter.SelectedIndex == 1)
            {
                visibleDocuments = visibleDocuments.Where(document =>
                    document.IsRequired == true &&
                    GetReviewStatus(document) != LoanApplicationDocumentReviewStatuses.Accepted);
            }

            List<LoanApplicationDocument> visible = visibleDocuments.ToList();
            _bindingDocuments = true;
            try
            {
                dgvDocuments.DataSource = null;
                dgvDocuments.DataSource = visible;
                dgvDocuments.CurrentCell = null;
                dgvDocuments.ClearSelection();
            }
            finally
            {
                _bindingDocuments = false;
            }

            ResetReviewEditor();
            lblDocumentSelection.Values.Text = visible.Count == 0
                ? _documents.Count == 0
                    ? "No documents are recorded for this application."
                    : "No required documents match this filter."
                : "Select a document to review its submission status.";
        }

        private void dgvDocuments_SelectionChanged(object sender, EventArgs e)
        {
            if (_bindingDocuments)
                return;

            _selectedDocument = dgvDocuments.SelectedRows.Count == 0
                ? null
                : dgvDocuments.SelectedRows[0].DataBoundItem as LoanApplicationDocument;

            if (_selectedDocument == null)
            {
                ResetReviewEditor();
                lblDocumentSelection.Values.Text = dgvDocuments.Rows.Count == 0
                    ? _documents.Count == 0
                        ? "No documents are recorded for this application."
                        : "No required documents match this filter."
                    : "Select a document to review its submission status.";
                return;
            }

            string requirement = _selectedDocument.IsRequired.HasValue
                ? (_selectedDocument.IsRequired.Value ? "Required" : "Optional")
                : "Requirement unknown";
            lblSelectedDocument.Values.Text =
                (_selectedDocument.DocumentName ?? "Document") + " · " + requirement;
            lblDocumentSelection.Values.Text =
                "Review the selected document's status, date, and remarks below.";

            cmbReviewStatus.SelectedItem = GetReviewStatus(_selectedDocument);
            bool submitted = GetReviewStatus(_selectedDocument) !=
                LoanApplicationDocumentReviewStatuses.NotSubmitted;
            dtpSubmittedDate.Checked = submitted && _selectedDocument.SubmittedAt.HasValue;
            if (dtpSubmittedDate.Checked)
                dtpSubmittedDate.Value = _selectedDocument.SubmittedAt.Value;

            txtRemarks.Text = _selectedDocument.Remarks ?? string.Empty;
            SetReviewEditorEnabled(true);
            UpdateSubmittedDateEnabled();
        }

        private void cmbReviewStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateSubmittedDateEnabled();
        }

        private void UpdateSubmittedDateEnabled()
        {
            bool hasSelection = _selectedDocument != null;
            bool notSubmitted = cmbReviewStatus.SelectedItem != null &&
                cmbReviewStatus.SelectedItem.ToString() ==
                    LoanApplicationDocumentReviewStatuses.NotSubmitted;

            dtpSubmittedDate.Enabled = hasSelection && !notSubmitted;
            if (notSubmitted)
                dtpSubmittedDate.Checked = false;
        }

        private void ResetReviewEditor()
        {
            _selectedDocument = null;
            lblSelectedDocument.Values.Text = "No document selected";
            cmbReviewStatus.SelectedItem = LoanApplicationDocumentReviewStatuses.NotSubmitted;
            dtpSubmittedDate.Checked = false;
            txtRemarks.Clear();
            SetReviewEditorEnabled(false);
        }

        private void SetReviewEditorEnabled(bool enabled)
        {
            cmbReviewStatus.Enabled = enabled;
            dtpSubmittedDate.Enabled = enabled &&
                cmbReviewStatus.SelectedItem?.ToString() !=
                    LoanApplicationDocumentReviewStatuses.NotSubmitted;
            txtRemarks.Enabled = enabled;
            btnSaveReview.Enabled = enabled;
            btnCancelReview.Enabled = enabled;
        }

        private void btnSaveReview_Click(object sender, EventArgs e)
        {
            if (_selectedDocument == null)
                return;

            string status = cmbReviewStatus.SelectedItem?.ToString();
            if (!LoanApplicationDocumentReviewStatuses.IsValid(status))
            {
                MessageBox.Show(
                    "Select a valid document review status.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (txtRemarks.Text.Length > 255)
            {
                MessageBox.Show(
                    "Remarks cannot exceed 255 characters.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtRemarks.Focus();
                return;
            }

            UpdateRequested?.Invoke(new LoanApplicationDocument
            {
                LoanApplicationDocumentId = _selectedDocument.LoanApplicationDocumentId,
                ApplicationId = _selectedDocument.ApplicationId,
                LoanProductDocumentId = _selectedDocument.LoanProductDocumentId,
                DocumentName = _selectedDocument.DocumentName,
                IsRequired = _selectedDocument.IsRequired,
                ReviewStatus = status,
                IsSubmitted = status != LoanApplicationDocumentReviewStatuses.NotSubmitted,
                SubmittedAt = dtpSubmittedDate.Checked
                    ? dtpSubmittedDate.Value
                    : (DateTime?)null,
                Remarks = txtRemarks.Text
            });
        }

        private void btnCancelReview_Click(object sender, EventArgs e)
        {
            dgvDocuments.CurrentCell = null;
            dgvDocuments.ClearSelection();
            ResetReviewEditor();
            lblDocumentSelection.Values.Text = dgvDocuments.Rows.Count == 0
                ? _documents.Count == 0
                    ? "No documents are recorded for this application."
                    : "No required documents match this filter."
                : "Select a document to review its submission status.";
        }

        private void cmbDocumentFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void dgvDocuments_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            LoanApplicationDocument document =
                dgvDocuments.Rows[e.RowIndex].DataBoundItem as LoanApplicationDocument;
            if (document == null)
                return;

            string columnName = dgvDocuments.Columns[e.ColumnIndex].Name;
            if (columnName == "colRequirement")
            {
                e.Value = !document.IsRequired.HasValue
                    ? "Unknown"
                    : document.IsRequired.Value ? "Required" : "Optional";
                e.FormattingApplied = true;
            }
            else if (columnName == "colDocumentStatus")
            {
                string status = GetReviewStatus(document);
                e.Value = status;
                e.FormattingApplied = true;

                if (status == LoanApplicationDocumentReviewStatuses.Accepted)
                    e.CellStyle.ForeColor = ThemeColors.Success;
                else if (status == LoanApplicationDocumentReviewStatuses.NotSubmitted ||
                         status == LoanApplicationDocumentReviewStatuses.NeedsResubmission)
                    e.CellStyle.ForeColor = ThemeColors.Warning;
            }
            else if (columnName == "colSubmittedDate")
            {
                e.Value = document.SubmittedAt.HasValue
                    ? document.SubmittedAt.Value.ToString("MMM d, yyyy", CultureInfo.InvariantCulture)
                    : "—";
                e.FormattingApplied = true;
            }
        }

        private static string GetReviewStatus(LoanApplicationDocument document)
        {
            return LoanApplicationDocumentReviewStatuses.IsValid(document.ReviewStatus)
                ? document.ReviewStatus
                : document.IsSubmitted
                    ? LoanApplicationDocumentReviewStatuses.Submitted
                    : LoanApplicationDocumentReviewStatuses.NotSubmitted;
        }
    }
}


using LendingSystem.Forms.Base;
using LendingSystem.Managers;
using LendingSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
namespace LendingSystem.Forms.LoanApplications
{
    public partial class OnlineLoanSubmissionForm : BufferedForm
    {
        private readonly OnlineLoanSubmissionManager manager;

        private static readonly string[] OpenStatuses = { "Submitted", "Under Review", "Needs Revision" };
        private static readonly string[] HistoryStatuses = { "Converted", "Rejected", "Cancelled" };
        private List<OnlineLoanSubmission> submissions;

        public OnlineLoanSubmissionForm()
        {
            InitializeComponent();
            dgvSubmissions.AutoGenerateColumns = false;

            Load += (sender, e) => LoadSubmissions();
            btnRefresh.Click += (sender, e) => LoadSubmissions();
            btnAllTab.Click += (sender, e) => SelectTab(btnAllTab);
            btnOpenTab.Click += (sender, e) => SelectTab(btnOpenTab);
            btnHistoryTab.Click += (sender, e) => SelectTab(btnHistoryTab);
            txtSearch.TextChanged += (sender, e) => ApplyFilters();
            cmbStatus.SelectedIndexChanged += (sender, e) => ApplyFilters();
            dgvSubmissions.SelectionChanged += (sender, e) => UpdateSelection();
            btnClearSelection.Click += (sender, e) => dgvSubmissions.ClearSelection();
            btnReviewSubmission.Click += btnReviewSubmission_Click;
            SelectTab(btnAllTab);
        }

        public OnlineLoanSubmissionForm(OnlineLoanSubmissionManager manager) : this()
        {
            this.manager = manager ?? throw new ArgumentNullException(nameof(manager));
        }

        private OnlineLoanSubmission SelectedSubmission =>
            dgvSubmissions.SelectedRows.Count == 1
                ? dgvSubmissions.SelectedRows[0].DataBoundItem as OnlineLoanSubmission
                : null;

        private void UpdateSelection()
        {
            var selected = SelectedSubmission;
            btnClearSelection.Enabled = selected != null;
            btnReviewSubmission.Enabled = selected != null;
            lblSelectedSubmission.Values.Text = selected == null
                ? "Select a submission to review."
                : $"{selected.ReferenceNumber} · {selected.BorrowerName}";
        }

        private void btnReviewSubmission_Click(object sender, EventArgs e)
        {
            var submission = SelectedSubmission;
            if (submission == null || manager == null)
                return;

            using (var form = new ReviewOnlineSubmissionForm(submission, manager))
                form.ShowDialog(this);

            LoadSubmissions();
        }

        private void SelectTab(Control tab)
        {
            btnAllTab.Checked = tab == btnAllTab;
            btnOpenTab.Checked = tab == btnOpenTab;
            btnHistoryTab.Checked = tab == btnHistoryTab;

            cmbStatus.Items.Clear();
            cmbStatus.Items.Add("All Statuses");
            if (!btnHistoryTab.Checked)
                cmbStatus.Items.AddRange(OpenStatuses);
            if (!btnOpenTab.Checked)
                cmbStatus.Items.AddRange(HistoryStatuses);
            cmbStatus.SelectedIndex = 0;
        }

        private void LoadSubmissions()
        {
            if (manager == null)
                return;

            try
            {
                submissions = manager.GetAll();

                UpdateSummary();
                ApplyFilters();
            }
            catch (Exception ex)
            {
                submissions = null;
                dgvSubmissions.DataSource = null;
                UpdateSelection();
                lblRecordCount.Values.Text = "Submissions unavailable. Refresh to try again.";
                lblTotalCount.Values.Text = lblSubmittedCount.Values.Text =
                    lblUnderReviewCount.Values.Text = lblConvertedCount.Values.Text = "—";

                MessageBox.Show(
                    ex is UnauthorizedAccessException
                        ? ex.Message
                        : "Unable to load online loan submissions.",
                    "Online Loan Submissions",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void UpdateSummary()
        {
            lblTotalCount.Values.Text =
                submissions.Count.ToString();

            lblSubmittedCount.Values.Text =
                submissions.Count(s =>
                    s.SubmissionStatus == "Submitted").ToString();

            lblUnderReviewCount.Values.Text =
                submissions.Count(s =>
                    s.SubmissionStatus == "Under Review").ToString();

            lblConvertedCount.Values.Text =
                submissions.Count(s =>
                    s.SubmissionStatus == "Converted").ToString();
        }

        private void ApplyFilters()
        {
            if (submissions == null || cmbStatus.SelectedIndex < 0)
                return;

            string search = txtSearch.Text.Trim();
            IEnumerable<OnlineLoanSubmission> filtered = submissions;
            if (cmbStatus.SelectedIndex > 0)
            {
                string status = cmbStatus.SelectedItem.ToString();
                filtered = filtered.Where(s => string.Equals(
                    s.SubmissionStatus, status, StringComparison.OrdinalIgnoreCase));
            }
            else if (!btnAllTab.Checked)
            {
                var statuses = btnOpenTab.Checked ? OpenStatuses : HistoryStatuses;
                filtered = filtered.Where(s => statuses.Contains(
                    s.SubmissionStatus, StringComparer.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                filtered = filtered.Where(s =>
                    ContainsText(s.ReferenceNumber, search) ||
                    ContainsText(s.BorrowerName, search) ||
                    ContainsText(s.ProductName, search) ||
                    ContainsText(s.Email, search) ||
                    ContainsText(s.ContactNumber, search));
            }

            var rows = filtered.ToList();
            dgvSubmissions.DataSource = rows;
            dgvSubmissions.ClearSelection();
            lblRecordCount.Values.Text = rows.Count == 0
                ? "No matching submissions."
                : $"{rows.Count} of {submissions.Count} submissions shown";
        }

        private static bool ContainsText(string value, string search)
        {
            return value != null && value.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}

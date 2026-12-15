using LendingSystem.Data;
using LendingSystem.Forms.Base;
using LendingSystem.Forms.LoanApplications;
using LendingSystem.Managers;
using LendingSystem.Models;
using LendingSystem.Theme;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
namespace LendingSystem.Forms
{
    public partial class LoanApplicationForm : BufferedForm
    {
        private readonly LoanApplicationManager _loanApplicationManager;
        private List<LoanApplication> _allApplications = new List<LoanApplication>();
        private bool _isLoading;
        private LoanApplicationDetailsForm _openDetailsForm;

        public LoanApplicationForm()
        {
            InitializeComponent();

            dgvLoanApplications.AutoGenerateColumns = false;

            var loanProductRepository = new LoanProductRepository();
            _loanApplicationManager = new LoanApplicationManager(
                new LoanApplicationRepository(),
                new UserManager(new UserRepository()),
                new LoanApprovalDecisionRepository(),
                new LoanApprovalConditionManager(new LoanApprovalConditionRepository()),
                loanProductRepository);

            AppTheme.ApplyPesoColumnFormat(colRequestedAmount);
        }

        private void LoanApplicationForm_Load(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            cmbStatusFilter.SelectedIndex = 0;
            LoadApplications();
        }

        private void LoadApplications()
        {
            _isLoading = true;
            try
            {
                _allApplications = _loanApplicationManager.GetAll()
                    ?? new List<LoanApplication>();

                UpdateSummaryCards();
                ApplyFilters();
            }
            catch (Exception ex)
            {
                _allApplications = new List<LoanApplication>();
                dgvLoanApplications.DataSource = null;
                lblEmptyApplications.Values.Text = "Unable to load loan applications.";
                lblEmptyApplications.Visible = true;
                lblPendingCount.Values.Text = "Unavailable";
                lblReviewCount.Values.Text = "Unavailable";
                lblApprovedCount.Values.Text = "Unavailable";
                lblRejectedCount.Values.Text = "Unavailable";
                UpdateSelection(null);

                MessageBox.Show(
                    "Unable to load loan applications: " + ex.Message,
                    "Loading Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                _isLoading = false;
            }
        }

        private void UpdateSummaryCards()
        {
            lblPendingCount.Values.Text = _allApplications
                .Count(application => application.ApplicationStatus == "Pending").ToString();
            lblReviewCount.Values.Text = _allApplications
                .Count(application => application.ApplicationStatus == "Under Review").ToString();
            lblApprovedCount.Values.Text = _allApplications
                .Count(application => application.ApplicationStatus == "Approved").ToString();
            lblRejectedCount.Values.Text = _allApplications
                .Count(application => application.ApplicationStatus == "Rejected").ToString();
        }

        private void ApplyFilters()
        {
            string status = cmbStatusFilter.SelectedItem == null
                ? "All"
                : cmbStatusFilter.SelectedItem.ToString();
            string search = txtSearch.Text.Trim();

            List<LoanApplication> visibleApplications = _allApplications
                .Where(application => status == "All" || application.ApplicationStatus == status)
                .Where(application => string.IsNullOrWhiteSpace(search) ||
                    application.ApplicationId.ToString(CultureInfo.InvariantCulture)
                        .IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (application.CustomerName ?? string.Empty)
                        .IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();

            _isLoading = true;
            try
            {
                dgvLoanApplications.DataSource = null;
                dgvLoanApplications.DataSource = visibleApplications;
                dgvLoanApplications.ClearSelection();
                dgvLoanApplications.CurrentCell = null;

                lblEmptyApplications.Values.Text =
                    "No applications match the current search and status filter.";
                lblEmptyApplications.Visible = visibleApplications.Count == 0;
                UpdateSelection(null);
            }
            finally
            {
                _isLoading = false;
            }
        }

        private void UpdateSelection(LoanApplication application)
        {
            bool hasSelection = application != null;
            btnViewDetails.Enabled = hasSelection;
            lblSelectedStatus.Values.Text = hasSelection
                ? "Application " + application.ApplicationId + "  ·  " +
                    (application.ApplicationStatus ?? "Status unavailable")
                : "Select an application to view its details and available actions.";
        }

        private LoanApplication GetSelectedApplication()
        {
            return dgvLoanApplications.SelectedRows.Count == 0
                ? null
                : dgvLoanApplications.SelectedRows[0].DataBoundItem as LoanApplication;
        }

        private void OpenDetails(int? applicationId)
        {
            if (_openDetailsForm != null)
            {
                _openDetailsForm.BringToFront();
                return;
            }

            var detailsForm = new LoanApplicationDetailsForm(applicationId);
            _openDetailsForm = detailsForm;
            detailsForm.TopLevel = false;
            detailsForm.FormBorderStyle = FormBorderStyle.None;
            detailsForm.Dock = DockStyle.Fill;
            detailsForm.FormClosed += DetailsForm_FormClosed;

            tableMain.Hide();
            panelBackground.Controls.Add(detailsForm);
            detailsForm.Show();
            detailsForm.BringToFront();
        }

        private void DetailsForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            var detailsForm = sender as LoanApplicationDetailsForm;
            if (detailsForm != null)
            {
                panelBackground.Controls.Remove(detailsForm);
                detailsForm.Dispose();
            }

            _openDetailsForm = null;
            tableMain.Show();
            tableMain.BringToFront();
            LoadApplications();
        }

        private void btnNewApplication_Click(object sender, EventArgs e)
        {
            OpenDetails(null);
        }

        private void btnViewDetails_Click(object sender, EventArgs e)
        {
            LoanApplication selectedApplication = GetSelectedApplication();
            if (selectedApplication == null)
            {
                MessageBox.Show(
                    "Please select an application first.",
                    "No Application Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            OpenDetails(selectedApplication.ApplicationId);
        }

        private void dgvLoanApplications_SelectionChanged(object sender, EventArgs e)
        {
            if (!_isLoading)
                UpdateSelection(GetSelectedApplication());
        }

        private void dgvLoanApplications_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                btnViewDetails_Click(sender, EventArgs.Empty);
        }

        private void cmbStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_isLoading && IsHandleCreated)
                ApplyFilters();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (!_isLoading && IsHandleCreated)
                ApplyFilters();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadApplications();
        }
    }
}

using LendingSystem.Data;
using LendingSystem.Managers;
using LendingSystem.Models;
using LendingSystem.Security;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace LendingSystem.Forms
{
    public partial class LoanApprovalForm : Form
    {
        private readonly LoanApplicationManager _loanApplicationManager;
        private readonly LoanApprovalManager _loanApprovalManager;
        private readonly LoanApprovalConditionManager _loanApprovalConditionManager;



        public LoanApprovalForm()
        {
            InitializeComponent();

            UserManager userManager = new UserManager(new UserRepository());

            LoanApprovalConditionRepository conditionRepository =
                new LoanApprovalConditionRepository();

            LoanApprovalDecisionRepository decisionRepository =
                new LoanApprovalDecisionRepository();

            _loanApprovalConditionManager =
                new LoanApprovalConditionManager(conditionRepository);

            _loanApplicationManager = new LoanApplicationManager(
                new LoanApplicationRepository(),
                userManager,
                decisionRepository,
                _loanApprovalConditionManager,
                new LoanProductRepository());

            LoanApprovalDecisionManager decisionManager =
    new LoanApprovalDecisionManager(decisionRepository);

            _loanApprovalManager = new LoanApprovalManager(
                userManager,
                _loanApplicationManager,
                decisionManager,
                _loanApprovalConditionManager);

            LoadApplications();
        }
        private void LoadApplications()
        {
            List<LoanApplication> applications =
                _loanApplicationManager.GetByStatus("Under Review");

            dgvApplications.DataSource = null;
            dgvApplications.DataSource = applications;
        }

        private void LoadConditions(int applicationId)
        {
            List<LoanApprovalCondition> conditions =
                _loanApprovalConditionManager.GetByApplicationId(applicationId);

            dgvConditions.DataSource = null;
            dgvConditions.DataSource = conditions;
        }
        private void dgvApplications_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            LoanApplication application =
                dgvApplications.Rows[e.RowIndex].DataBoundItem as LoanApplication;

            if (application == null)
                return;

            lblApplicationId.Text = "Application ID: " + application.ApplicationId;
            lblCustomer.Text = "Customer: " + application.CustomerName;
            lblLoanProduct.Text = "Loan Product: " + application.LoanProductName;
            lblRequestedAmount.Text = "Requested Amount: " +
                application.RequestedAmount.ToString("N2");
            lblApplicationStatus.Text = "Status: " + application.ApplicationStatus;

            LoadConditions(application.ApplicationId);
        }

        private void btnRefresh_Click(object sender, System.EventArgs e)
        {
            LoadApplications();

            lblApplicationId.Text = "Application ID:";
            lblCustomer.Text = "Customer:";
            lblLoanProduct.Text = "Loan Product:";
            lblRequestedAmount.Text = "Requested Amount:";
            lblApplicationStatus.Text = "Status:";
        }
        private LoanApplication GetSelectedApplication()
        {
            if (dgvApplications.CurrentRow == null)
                return null;

            return dgvApplications.CurrentRow.DataBoundItem as LoanApplication;
        }

        private void ClearApplicationDetails()
        {
            lblApplicationId.Text = "Application ID:";
            lblCustomer.Text = "Customer:";
            lblLoanProduct.Text = "Loan Product:";
            lblRequestedAmount.Text = "Requested Amount:";
            lblApplicationStatus.Text = "Status:";

            txtApprovedAmount.Clear();
            txtRemarks.Clear();
            txtConditions.Clear();
        }

        private void btnApprove_Click(object sender, System.EventArgs e)
        {
            LoanApplication application = GetSelectedApplication();

            if (application == null)
            {
                MessageBox.Show("Please select an application.");
                return;
            }

            if (!decimal.TryParse(txtApprovedAmount.Text, out decimal approvedAmount))
            {
                MessageBox.Show("Please enter a valid approved amount.");
                return;
            }

            try
            {
                _loanApprovalManager.ApproveApplication(
                    application.ApplicationId,
                    UserSession.CurrentUser.UserId,
                    approvedAmount,
                    txtRemarks.Text.Trim());

                MessageBox.Show("Application approved successfully.");

                ClearApplicationDetails();
                LoadApplications();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Approval Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnConditionalApprove_Click(object sender, EventArgs e)
        {
            LoanApplication application = GetSelectedApplication();

            if (application == null)
            {
                MessageBox.Show("Please select an application.");
                return;
            }

            if (!decimal.TryParse(txtApprovedAmount.Text, out decimal approvedAmount))
            {
                MessageBox.Show("Please enter a valid approved amount.");
                return;
            }

            List<string> conditions = new List<string>(
                txtConditions.Lines);

            conditions.RemoveAll(string.IsNullOrWhiteSpace);

            try
            {
                _loanApprovalManager.ConditionallyApproveApplication(
                    application.ApplicationId,
                    UserSession.CurrentUser.UserId,
                    approvedAmount,
                    conditions,
                    txtRemarks.Text.Trim());

                MessageBox.Show("Conditional approval saved successfully.");

                ClearApplicationDetails();
                LoadApplications();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Conditional Approval Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnReject_Click(object sender, EventArgs e)
        {
            LoanApplication application = GetSelectedApplication();

            if (application == null)
            {
                MessageBox.Show("Please select an application.");
                return;
            }

            string rejectionReason = txtRemarks.Text.Trim();

            if (string.IsNullOrWhiteSpace(rejectionReason))
            {
                MessageBox.Show("Please enter a rejection reason in the Remarks field.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to reject this application?",
                "Confirm Rejection",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                _loanApprovalManager.RejectApplication(
                    application.ApplicationId,
                    UserSession.CurrentUser.UserId,
                    rejectionReason);

                MessageBox.Show("Application rejected successfully.");

                ClearApplicationDetails();
                LoadApplications();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Rejection Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnRecommend_Click(object sender, EventArgs e)
        {
            LoanApplication application = GetSelectedApplication();

            if (application == null)
            {
                MessageBox.Show("Please select an application.");
                return;
            }

            string remarks = txtRemarks.Text.Trim();

            if (string.IsNullOrWhiteSpace(remarks))
            {
                MessageBox.Show("Please enter remarks before recommending.");
                return;
            }

            try
            {
                _loanApprovalManager.RecommendForNextLevel(
                    application.ApplicationId,
                    UserSession.CurrentUser.UserId,
                    remarks);

                MessageBox.Show("Application recommended for the next approval level.");

                ClearApplicationDetails();
                LoadApplications();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Recommendation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnMarkSatisfied_Click(object sender, EventArgs e)
        {
            if (dgvConditions.CurrentRow == null)
            {
                MessageBox.Show("Please select a condition first.");
                return;
            }

            LoanApprovalCondition condition =
                dgvConditions.CurrentRow.DataBoundItem as LoanApprovalCondition;

            if (condition == null)
                return;

            condition.IsSatisfied = true;
            condition.SatisfiedAt = DateTime.Now;

            if (_loanApprovalConditionManager.Update(condition))
            {
                MessageBox.Show("Condition marked as satisfied.");

                LoadConditions(condition.ApplicationId);
            }
        }

        private void btnFinalizeConditional_Click(object sender, EventArgs e)
        {
            LoanApplication application = GetSelectedApplication();

            if (application == null)
            {
                MessageBox.Show("Please select an application first.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtRemarks.Text))
            {
                MessageBox.Show("Please enter remarks.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to finalize this conditional approval?",
                "Confirm Finalization",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                _loanApprovalManager.FinalizeConditionalApproval(
                    application.ApplicationId,
                    UserSession.CurrentUser.UserId,
                    txtRemarks.Text.Trim());

                MessageBox.Show("Conditional approval finalized successfully.");

                ClearApplicationDetails();
                LoadApplications();

                dgvConditions.DataSource = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Finalization Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
    }

}

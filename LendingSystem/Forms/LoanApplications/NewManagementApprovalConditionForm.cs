using LendingSystem.Managers;
using LendingSystem.Models;
using LendingSystem.Security;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace LendingSystem.Forms
{
    public partial class NewManagementApprovalConditionForm : LendingSystem.Forms.Base.AppForm
    {
        private LoanApplication _application;
        private readonly LoanApplicationManager _applicationManager;
        private readonly LoanApprovalManager _approvalManager;
        private readonly LoanApprovalConditionManager _conditionManager;
        private readonly LoanApprovalDecisionManager _decisionManager;
        private readonly UserManager _userManager;

        private List<LoanApprovalCondition> _conditions =
            new List<LoanApprovalCondition>();
        private LoanApprovalDecision _conditionalDecision;
        private User _currentApprover;
        private bool _conditionsAvailable;
        private bool _decisionsAvailable;
        private bool _applicationAvailable;
        private bool _isBinding;
        private bool _canFinalize;

        public NewManagementApprovalConditionForm()
        {
            InitializeComponent();
        }

        public NewManagementApprovalConditionForm(
            LoanApplication application,
            LoanApplicationManager applicationManager,
            LoanApprovalManager approvalManager,
            LoanApprovalConditionManager conditionManager,
            LoanApprovalDecisionManager decisionManager,
            UserManager userManager)
        {
            _application = application ??
                throw new ArgumentNullException(nameof(application));
            _applicationManager = applicationManager ??
                throw new ArgumentNullException(nameof(applicationManager));
            _approvalManager = approvalManager ??
                throw new ArgumentNullException(nameof(approvalManager));
            _conditionManager = conditionManager ??
                throw new ArgumentNullException(nameof(conditionManager));
            _decisionManager = decisionManager ??
                throw new ArgumentNullException(nameof(decisionManager));
            _userManager = userManager ??
                throw new ArgumentNullException(nameof(userManager));

            InitializeComponent();
            ConfigureApplicationHeader();
            ConfigureGrid();
            ConfigureCurrentApprover();
            WireEvents();
            LoadWorkspace();
        }

        private void ConfigureApplicationHeader()
        {
            lblApplicationId.Values.Text =
                "Application #" + _application.ApplicationId;
            lblApplicationDescription.Values.Text =
                _application.CustomerName + " · " + _application.LoanProductName;
            lblRequestedAmount.Values.Text = FormatPeso(_application.RequestedAmount);
        }

        private void ConfigureGrid()
        {
            dgvConditions.AutoGenerateColumns = false;
            dgvConditions.AllowUserToAddRows = false;
            dgvConditions.AllowUserToDeleteRows = false;
            dgvConditions.MultiSelect = false;
            dgvConditions.ReadOnly = true;
            dgvConditions.RowHeadersVisible = false;
            dgvConditions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvConditions.Columns["colVerifiedBy"].HeaderText = "Satisfied at";
        }

        private void ConfigureCurrentApprover()
        {
            try
            {
                if (UserSession.CurrentUser == null)
                    return;

                _currentApprover = _userManager.GetActiveApproverById(
                    UserSession.CurrentUser.UserId);
            }
            catch
            {
                _currentApprover = null;
            }
        }

        private void WireEvents()
        {
            btnBack.Click += (sender, args) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };
            btnCancel.Click += (sender, args) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };
            btnRefresh.Click += btnRefresh_Click;
            btnMarkSatisfied.Click += btnMarkSatisfied_Click;
            btnFinalizeConditional.Click += btnFinalizeConditional_Click;
            dgvConditions.SelectionChanged +=
                (sender, args) => UpdateSelectedCondition();
            txtFinalRemarks.TextChanged +=
                (sender, args) => UpdateFinalizationState();
        }

        private void LoadWorkspace(int? selectedConditionId = null)
        {
            if (!selectedConditionId.HasValue)
            {
                LoanApprovalCondition selectedCondition = GetSelectedCondition();
                if (selectedCondition != null)
                    selectedConditionId = selectedCondition.ConditionId;
            }

            _applicationAvailable = LoadCurrentApplication();

            try
            {
                _conditions = _conditionManager.GetByApplicationId(
                    _application.ApplicationId);
                _conditionsAvailable = true;
            }
            catch
            {
                _conditions = new List<LoanApprovalCondition>();
                _conditionsAvailable = false;
            }

            List<LoanApprovalDecision> decisions;
            try
            {
                decisions = _decisionManager.GetByApplicationId(
                    _application.ApplicationId);
                _decisionsAvailable = true;
            }
            catch
            {
                decisions = new List<LoanApprovalDecision>();
                _decisionsAvailable = false;
            }

            LoadConditionalDecision(decisions);
            BindConditions(selectedConditionId);
            UpdateConditionSummary();
            UpdateSelectedCondition();
            UpdateConditionActionAvailability();
            UpdateFinalizationState();
        }

        private bool LoadCurrentApplication()
        {
            try
            {
                LoanApplication currentApplication =
                    _applicationManager.GetById(_application.ApplicationId);
                if (currentApplication == null)
                {
                    lblApplicationStatus.Values.Text = "Application unavailable";
                    _applicationAvailable = false;
                    return false;
                }

                _application = currentApplication;
                _applicationAvailable = true;
                return true;
            }
            catch
            {
                lblApplicationStatus.Values.Text = "Application unavailable";
                _applicationAvailable = false;
                return false;
            }
        }

        private void LoadConditionalDecision(
            List<LoanApprovalDecision> decisions)
        {
            LoanApprovalDecision latestDecision = decisions.LastOrDefault();
            _conditionalDecision = _decisionsAvailable &&
                latestDecision != null &&
                latestDecision.Decision == "Conditional Approval" &&
                latestDecision.ApprovedAmount.HasValue
                    ? latestDecision
                    : null;

            if (!_decisionsAvailable)
            {
                lblApprovedAmount.Values.Text = "Unavailable";
                lblDecisionDate.Values.Text = "Unavailable";
                lblApprovedBy.Values.Text = "Unavailable";
                lblApplicationStatus.Values.Text = "Decision unavailable";
                return;
            }

            if (_conditionalDecision == null)
            {
                lblApprovedAmount.Values.Text = "—";
                lblDecisionDate.Values.Text = "—";
                lblApprovedBy.Values.Text = "—";
                lblApplicationStatus.Values.Text = _application.ApplicationStatus;
                return;
            }

            lblApprovedAmount.Values.Text = FormatPeso(
                _conditionalDecision.ApprovedAmount.Value);
            lblDecisionDate.Values.Text = _conditionalDecision.DecidedAt.ToString(
                "MMM d, yyyy", CultureInfo.CurrentCulture);
            lblApprovedBy.Values.Text = GetApproverName(
                _conditionalDecision.ApproverId);
            lblApplicationStatus.Values.Text = !_applicationAvailable
                ? "Application unavailable"
                : _application.ApplicationStatus == "Under Review"
                    ? "Conditionally Approved"
                    : _application.ApplicationStatus;
        }

        private string GetApproverName(int approverId)
        {
            try
            {
                User approver = _userManager.GetById(approverId);
                return approver == null
                    ? "User #" + approverId
                    : approver.FullName;
            }
            catch
            {
                return "User #" + approverId;
            }
        }

        private void BindConditions(int? selectedConditionId)
        {
            _isBinding = true;
            dgvConditions.Rows.Clear();

            if (_conditionsAvailable)
            {
                foreach (LoanApprovalCondition condition in _conditions)
                {
                    string satisfiedAt = condition.IsSatisfied
                        ? condition.SatisfiedAt.HasValue
                            ? condition.SatisfiedAt.Value.ToString(
                                "MMM d, yyyy", CultureInfo.CurrentCulture)
                            : "Date not recorded"
                        : "—";

                    int rowIndex = dgvConditions.Rows.Add(
                        condition.ConditionDescription,
                        condition.IsSatisfied ? "Satisfied" : "Outstanding",
                        satisfiedAt);

                    dgvConditions.Rows[rowIndex].Tag = condition;
                }
            }

            dgvConditions.ClearSelection();
            dgvConditions.CurrentCell = null;

            int targetIndex = FindConditionRow(selectedConditionId);
            if (targetIndex < 0)
            {
                targetIndex = _conditions.FindIndex(condition =>
                    !condition.IsSatisfied);
            }
            if (targetIndex < 0 && dgvConditions.Rows.Count > 0)
                targetIndex = 0;

            if (targetIndex >= 0)
            {
                dgvConditions.Rows[targetIndex].Selected = true;
                dgvConditions.CurrentCell =
                    dgvConditions.Rows[targetIndex].Cells[0];
            }

            _isBinding = false;
        }

        private int FindConditionRow(int? conditionId)
        {
            if (!conditionId.HasValue)
                return -1;

            for (int index = 0; index < dgvConditions.Rows.Count; index++)
            {
                LoanApprovalCondition condition =
                    dgvConditions.Rows[index].Tag as LoanApprovalCondition;
                if (condition != null && condition.ConditionId == conditionId.Value)
                    return index;
            }

            return -1;
        }

        private void UpdateConditionSummary()
        {
            if (!_conditionsAvailable)
            {
                lblTotalConditions.Values.Text = "Unavailable";
                lblSatisfiedConditions.Values.Text = "Unavailable";
                lblOutstandingConditions.Values.Text = "Unavailable";
                lblConditionsProgress.Values.Text =
                    "Approval conditions could not be loaded.";
                progressConditions.Value = 0;
                return;
            }

            int total = _conditions.Count;
            int satisfied = _conditions.Count(condition => condition.IsSatisfied);
            int outstanding = total - satisfied;

            lblTotalConditions.Values.Text = total.ToString(
                CultureInfo.CurrentCulture);
            lblSatisfiedConditions.Values.Text = satisfied.ToString(
                CultureInfo.CurrentCulture);
            lblOutstandingConditions.Values.Text = outstanding.ToString(
                CultureInfo.CurrentCulture);

            if (total == 0)
            {
                lblConditionsProgress.Values.Text =
                    "No approval conditions are recorded.";
                progressConditions.Value = 0;
                return;
            }

            lblConditionsProgress.Values.Text = satisfied + " of " + total +
                " conditions satisfied";
            progressConditions.Value = (int)Math.Round(
                satisfied * 100d / total,
                MidpointRounding.AwayFromZero);
        }

        private LoanApprovalCondition GetSelectedCondition()
        {
            return dgvConditions.CurrentRow == null
                ? null
                : dgvConditions.CurrentRow.Tag as LoanApprovalCondition;
        }

        private void UpdateSelectedCondition()
        {
            if (_isBinding)
                return;

            LoanApprovalCondition condition = GetSelectedCondition();
            txtSelectedCondition.Text = condition == null
                ? "Select an approval condition to review."
                : condition.ConditionDescription;
            btnMarkSatisfied.Enabled =
                _currentApprover != null &&
                condition != null &&
                !condition.IsSatisfied &&
                _conditionsAvailable &&
                _applicationAvailable &&
                _conditionalDecision != null &&
                _application.ApplicationStatus == "Under Review";
        }

        private void UpdateConditionActionAvailability()
        {
            LoanApprovalCondition condition = GetSelectedCondition();
            bool canManageConditions = _applicationAvailable &&
                _application.ApplicationStatus == "Under Review" &&
                _conditionalDecision != null &&
                _currentApprover != null;

            btnMarkSatisfied.Enabled = canManageConditions &&
                condition != null && !condition.IsSatisfied;
        }

        private void UpdateFinalizationState()
        {
            _canFinalize = false;

            if (!_conditionsAvailable || !_decisionsAvailable)
            {
                lblVerificationResult.Values.Text =
                    "Approval requirements could not be verified.";
                lblVerificationDescription.Values.Text =
                    "Refresh the application data before attempting final approval.";
            }
            else if (!_applicationAvailable)
            {
                lblVerificationResult.Values.Text =
                    "The application could not be reloaded.";
                lblVerificationDescription.Values.Text =
                    "Refresh the application data before attempting final approval.";
            }
            else if (_conditions.Count == 0)
            {
                lblVerificationResult.Values.Text =
                    "No approval conditions are recorded.";
                lblVerificationDescription.Values.Text =
                    "At least one condition must be recorded before final approval.";
            }
            else if (_conditions.Any(condition => !condition.IsSatisfied))
            {
                int outstanding = _conditions.Count(
                    condition => !condition.IsSatisfied);
                lblVerificationResult.Values.Text = outstanding +
                    " approval condition(s) remain outstanding.";
                lblVerificationDescription.Values.Text =
                    "All recorded conditions must be satisfied before final approval.";
            }
            else if (_conditionalDecision == null)
            {
                lblVerificationResult.Values.Text =
                    "The conditional approval decision could not be verified.";
                lblVerificationDescription.Values.Text =
                    "Refresh the application data before attempting final approval.";
            }
            else if (_application.ApplicationStatus != "Under Review")
            {
                lblVerificationResult.Values.Text =
                    "The application is no longer awaiting final approval.";
                lblVerificationDescription.Values.Text =
                    "The application status must remain Under Review.";
            }
            else if (_currentApprover == null)
            {
                lblVerificationResult.Values.Text =
                    "Approval authority could not be verified.";
                lblVerificationDescription.Values.Text =
                    "An active Loan Officer or Admin must complete final approval.";
            }
            else if (_conditionalDecision.ApproverId == _currentApprover.UserId)
            {
                lblVerificationResult.Values.Text =
                    "A different authorized approver must finalize this decision.";
                lblVerificationDescription.Values.Text =
                    "The user who conditionally approved the application cannot finalize it.";
            }
            else if (!HasAuthorityForConditionalDecision())
            {
                lblVerificationResult.Values.Text =
                    "Your approval limit is not sufficient for this amount.";
                lblVerificationDescription.Values.Text =
                    "Final approval requires an authorized approver with a sufficient limit.";
            }
            else if (_currentApprover.Role == "Admin" &&
                string.IsNullOrWhiteSpace(txtFinalRemarks.Text))
            {
                lblVerificationResult.Values.Text =
                    "Final decision remarks are required for Admin approval.";
                lblVerificationDescription.Values.Text =
                    "Enter the reason for the final approval to continue.";
            }
            else
            {
                lblVerificationResult.Values.Text =
                    "All conditions are satisfied and approval authority is verified.";
                lblVerificationDescription.Values.Text =
                    "The conditional approval is ready for final approval.";
                _canFinalize = true;
            }

            btnFinalizeConditional.Enabled = _canFinalize;
        }

        private bool HasAuthorityForConditionalDecision()
        {
            try
            {
                return _userManager.HasApprovalAuthority(
                    _currentApprover.UserId,
                    _conditionalDecision.ApprovedAmount.Value);
            }
            catch
            {
                return false;
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoanApprovalCondition condition = GetSelectedCondition();
            LoadWorkspace(condition == null
                ? (int?)null
                : condition.ConditionId);
        }

        private void btnMarkSatisfied_Click(object sender, EventArgs e)
        {
            LoanApprovalCondition condition = GetSelectedCondition();
            if (condition == null || condition.IsSatisfied)
            {
                return;
            }

            try
            {
                if (UserSession.CurrentUser == null)
                    throw new InvalidOperationException(
                        "Your session has expired. Sign in again to continue.");

                _currentApprover = _userManager.GetActiveApproverById(
                    UserSession.CurrentUser.UserId);
            }
            catch (Exception ex)
            {
                ShowError("Authorization Error", ex);
                ConfigureCurrentApprover();
                UpdateSelectedCondition();
                return;
            }

            LoanApprovalCondition updatedCondition = new LoanApprovalCondition
            {
                ConditionId = condition.ConditionId,
                ApplicationId = condition.ApplicationId,
                ConditionDescription = condition.ConditionDescription,
                IsSatisfied = true,
                SatisfiedAt = DateTime.Now
            };

            try
            {
                if (_conditionManager.Update(updatedCondition))
                {
                    MessageBox.Show(
                        "Condition marked as satisfied.",
                        "Condition Updated",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    LoadWorkspace(condition.ConditionId);
                }
                else
                {
                    LoadWorkspace(condition.ConditionId);
                    MessageBox.Show(
                        "The condition could not be updated.",
                        "Condition Update Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                ShowError("Condition Update Error", ex);
            }
        }

        private void btnFinalizeConditional_Click(object sender, EventArgs e)
        {
            UpdateFinalizationState();
            if (!_canFinalize)
                return;

            if (MessageBox.Show(
                "Finalize this conditional approval?",
                "Confirm Final Approval",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _approvalManager.FinalizeConditionalApproval(
                    _application.ApplicationId,
                    _currentApprover.UserId,
                    txtFinalRemarks.Text.Trim());

                MessageBox.Show(
                    "Conditional approval finalized successfully.",
                    "Application Approved",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                ShowError("Finalization Failed", ex);
                LoadWorkspace();
            }
        }

        private void ShowError(string title, Exception exception)
        {
            MessageBox.Show(
                exception.Message,
                title,
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        private static string FormatPeso(decimal amount)
        {
            return amount.ToString("C2", CultureInfo.GetCultureInfo("en-PH"));
        }
    }
}

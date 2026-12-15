using LendingSystem.Forms.LoanApplications;
using LendingSystem.Managers;
using LendingSystem.Models;
using LendingSystem.Theme;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace LendingSystem.Forms
{
    public partial class ApprovalDecisionDetailsForm : LendingSystem.Forms.Base.AppForm
    {
        private readonly LoanApprovalHistoryItem _historyItem;
        private readonly LoanApplicationManager _applicationManager;
        private readonly LoanApprovalDecisionManager _decisionManager;
        private readonly LoanApprovalConditionManager _conditionManager;
        private LoanApplication _application;

        public ApprovalDecisionDetailsForm()
        {
            InitializeComponent();
        }

        public ApprovalDecisionDetailsForm(
            LoanApprovalHistoryItem historyItem,
            LoanApplicationManager applicationManager,
            LoanApprovalDecisionManager decisionManager,
            LoanApprovalConditionManager conditionManager)
        {
            _historyItem = historyItem ??
                throw new ArgumentNullException(nameof(historyItem));
            _applicationManager = applicationManager ??
                throw new ArgumentNullException(nameof(applicationManager));
            _decisionManager = decisionManager ??
                throw new ArgumentNullException(nameof(decisionManager));
            _conditionManager = conditionManager ??
                throw new ArgumentNullException(nameof(conditionManager));

            InitializeComponent();
            ConfigureDecisionSummary();
            WireEvents();
            LoadDetails();
        }

        private void ConfigureDecisionSummary()
        {
            lblDecisionId.Values.Text = "Approval Decision #" +
                _historyItem.ApprovalDecisionId.ToString("D3", CultureInfo.InvariantCulture);
            lblApplicationDescription.Values.Text = "Application #" +
                _historyItem.ApplicationId.ToString("D3", CultureInfo.InvariantCulture) +
                " · " + _historyItem.CustomerName;
            lblDecisionStatus.Values.Text = _historyItem.Decision;
            lblDecisionStatus.StateCommon.ShortText.Color1 =
                GetDecisionColor(_historyItem.Decision);

            lblRequestedAmount.Values.Text = FormatPeso(_historyItem.RequestedAmount);
            lblApprovedAmount.Values.Text = _historyItem.ApprovedAmount.HasValue
                ? FormatPeso(_historyItem.ApprovedAmount.Value)
                : "—";
            lblApprovalLevel.Values.Text = "Level " + _historyItem.ApprovalLevel;

            lblDecisionType.Values.Text = _historyItem.Decision;
            lblDecisionLevel.Values.Text = "Level " + _historyItem.ApprovalLevel;
            lblDecidedBy.Values.Text = _historyItem.ApproverName;
            lblDecisionDate.Values.Text = _historyItem.DecidedAt.ToString(
                "MMM d, yyyy · h:mm tt", CultureInfo.CurrentCulture);
        }

        private void WireEvents()
        {
            btnBack.Click += CloseDetails;
            btnClose.Click += CloseDetails;
            btnViewFullApplication.Click += btnViewFullApplication_Click;
        }

        private void CloseDetails(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void LoadDetails()
        {
            LoadApplicationInformation();
            LoadDecisionRemarks();
            LoadRelatedConditions();
        }

        private void LoadApplicationInformation()
        {
            lblApplicationId.Values.Text = "#" +
                _historyItem.ApplicationId.ToString("D3", CultureInfo.InvariantCulture);
            lblBorrower.Values.Text = _historyItem.CustomerName;
            lblLoanProduct.Values.Text = _historyItem.LoanProductName;

            try
            {
                _application = _applicationManager.GetById(
                    _historyItem.ApplicationId);

                if (_application == null)
                {
                    SetApplicationInformationUnavailable();
                    return;
                }

                lblApplicationId.Values.Text = "#" +
                    _application.ApplicationId.ToString(
                        "D3", CultureInfo.InvariantCulture);
                lblBorrower.Values.Text = _application.CustomerName;
                lblLoanProduct.Values.Text = _application.LoanProductName;
                lblLoanTerm.Values.Text = _application.TermMonths + " months";
                lblApplicationDate.Values.Text = _application.ApplicationDate.ToString(
                    "MMM d, yyyy", CultureInfo.CurrentCulture);
                lblApplicationStatus.Values.Text =
                    string.IsNullOrWhiteSpace(_application.ApplicationStatus)
                        ? "Unavailable"
                        : _application.ApplicationStatus;
                btnViewFullApplication.Enabled = true;
            }
            catch
            {
                SetApplicationInformationUnavailable();
            }
        }

        private void SetApplicationInformationUnavailable()
        {
            lblLoanTerm.Values.Text = "Unavailable";
            lblApplicationDate.Values.Text = "Unavailable";
            lblApplicationStatus.Values.Text = "Unavailable";
            btnViewFullApplication.Enabled = false;
        }

        private void LoadDecisionRemarks()
        {
            try
            {
                List<LoanApprovalDecision> decisions =
                    _decisionManager.GetByApplicationId(
                        _historyItem.ApplicationId);

                LoanApprovalDecision decision = decisions.FirstOrDefault(item =>
                    item.ApprovalDecisionId == _historyItem.ApprovalDecisionId);

                txtRemarks.Text = decision == null
                    ? "Decision details are unavailable."
                    : string.IsNullOrWhiteSpace(decision.Remarks)
                        ? "No decision remarks recorded."
                        : decision.Remarks;
            }
            catch
            {
                txtRemarks.Text = "Decision details are unavailable.";
            }
        }

        private void LoadRelatedConditions()
        {
            dgvConditions.AutoGenerateColumns = false;
            dgvConditions.AllowUserToAddRows = false;
            dgvConditions.AllowUserToDeleteRows = false;
            dgvConditions.MultiSelect = false;
            dgvConditions.ReadOnly = true;
            dgvConditions.RowHeadersVisible = false;
            dgvConditions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            colVerifiedBy.HeaderText = "Satisfied at";
            lblConditionsDescription.Values.Text =
                "Application-level conditions currently recorded; they are not linked to a specific decision.";

            try
            {
                List<LoanApprovalCondition> conditions =
                    _conditionManager.GetByApplicationId(
                        _historyItem.ApplicationId);

                dgvConditions.Rows.Clear();
                foreach (LoanApprovalCondition condition in conditions)
                {
                    string satisfiedAt = condition.IsSatisfied
                        ? condition.SatisfiedAt.HasValue
                            ? condition.SatisfiedAt.Value.ToString(
                                "MMM d, yyyy", CultureInfo.CurrentCulture)
                            : "Date not recorded"
                        : "—";

                    dgvConditions.Rows.Add(
                        condition.ConditionDescription,
                        condition.IsSatisfied ? "Satisfied" : "Outstanding",
                        satisfiedAt);
                }

                int satisfiedCount = conditions.Count(condition =>
                    condition.IsSatisfied);
                lblConditionCount.Values.Text = conditions.Count == 0
                    ? "No approval conditions are recorded for this application."
                    : satisfiedCount + " of " + conditions.Count +
                      " condition(s) satisfied";
            }
            catch
            {
                dgvConditions.Rows.Clear();
                lblConditionCount.Values.Text =
                    "Approval conditions are unavailable.";
            }
        }

        private void btnViewFullApplication_Click(object sender, EventArgs e)
        {
            if (_application == null)
                return;

            using (LoanApplicationDetailsForm detailsForm =
                new LoanApplicationDetailsForm(_application.ApplicationId))
            {
                detailsForm.ShowDialog(this);
            }
        }

        private static string FormatPeso(decimal amount)
        {
            return amount.ToString("C2", CultureInfo.GetCultureInfo("en-PH"));
        }

        private static Color GetDecisionColor(string decision)
        {
            if (decision == "Approved")
                return ThemeColors.Success;

            if (decision == "Rejected")
                return ThemeColors.Danger;

            if (decision == "Conditional Approval")
                return ThemeColors.Warning;

            return ThemeColors.TextSecondary;
        }
    }
}

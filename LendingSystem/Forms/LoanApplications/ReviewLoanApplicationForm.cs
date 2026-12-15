using LendingSystem.Forms.LoanApplications;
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
    public partial class ReviewLoanApplicationForm : LendingSystem.Forms.Base.AppForm
    {
        private readonly LoanApplication _application;
        private readonly LoanApprovalQueueItem _queueItem;
        private readonly LoanApprovalManager _approvalManager;
        private readonly UserManager _userManager;
        private readonly LoanEvaluationManager _evaluationManager;
        private readonly LoanApplicationDocumentManager _documentManager;

        private User _currentApprover;
        private int _currentApprovalLevel;

        public ReviewLoanApplicationForm()
        {
            InitializeComponent();
        }

        public ReviewLoanApplicationForm(
            LoanApplication application,
            LoanApprovalQueueItem queueItem,
            LoanApprovalManager approvalManager,
            UserManager userManager,
            LoanEvaluationManager evaluationManager,
            LoanApplicationDocumentManager documentManager)
        {
            _application = application ??
                throw new ArgumentNullException(nameof(application));
            _queueItem = queueItem ??
                throw new ArgumentNullException(nameof(queueItem));
            _approvalManager = approvalManager ??
                throw new ArgumentNullException(nameof(approvalManager));
            _userManager = userManager ??
                throw new ArgumentNullException(nameof(userManager));
            _evaluationManager = evaluationManager ??
                throw new ArgumentNullException(nameof(evaluationManager));
            _documentManager = documentManager ??
                throw new ArgumentNullException(nameof(documentManager));

            InitializeComponent();
            ConfigureApplicationHeader();
            LoadAssessment();
            ConfigureApprovalAuthority();
            WireEvents();
        }

        private void ConfigureApplicationHeader()
        {
            lblApplicationId.Values.Text =
                "Application #" + _application.ApplicationId;
            lblApplicationDescription.Values.Text =
                _application.CustomerName + " · " + _application.LoanProductName;
            lblApplicationStatus.Values.Text =
                string.IsNullOrWhiteSpace(_application.ApplicationStatus)
                    ? "Status unavailable"
                    : _application.ApplicationStatus;

            lblRequestedAmount.Values.Text = FormatPeso(_application.RequestedAmount);
            lblLoanTerm.Values.Text = _application.TermMonths + " months";
            txtApprovedAmount.Text = _application.RequestedAmount.ToString(
                "N2", CultureInfo.CurrentCulture);
        }

        private void LoadAssessment()
        {
            LoanEvaluation evaluation;
            try
            {
                evaluation =
                    _evaluationManager.GetByApplicationId(_application.ApplicationId);
            }
            catch
            {
                lblCreditScore.Values.Text = "Unavailable";
                lblMonthlyIncome.Values.Text = "Unavailable";
                lblExistingLoans.Values.Text = "Unavailable";
                lblAvailableIncome.Values.Text = "Unavailable";
                lblEvaluationResult.Values.Text = "Unavailable";
                lblEvaluatedBy.Values.Text = "Evaluated by: Unavailable";
                evaluation = null;
                DisplayRequiredDocumentSummary();
                return;
            }

            int? creditScore = evaluation != null
                ? evaluation.CreditScore
                : _application.CreditScore;

            lblCreditScore.Values.Text = creditScore.HasValue
                ? creditScore.Value.ToString(CultureInfo.CurrentCulture)
                : "Not assessed";

            lblMonthlyIncome.Values.Text = evaluation == null
                ? "Not recorded"
                : FormatOptionalPeso(evaluation.MonthlyIncome);

            lblExistingLoans.Values.Text = evaluation != null
                ? evaluation.ExistingLoanCount.ToString(CultureInfo.CurrentCulture)
                : _application.ExistingLoanCount.HasValue
                    ? _application.ExistingLoanCount.Value.ToString(
                        CultureInfo.CurrentCulture)
                    : "Not assessed";

            lblAvailableIncome.Values.Text = evaluation == null
                ? "Not calculated"
                : FormatOptionalPeso(evaluation.RemainingMonthlyIncome);

            lblEvaluationResult.Values.Text = evaluation != null
                ? evaluation.EvaluationResult
                : string.IsNullOrWhiteSpace(_application.EvaluationResult)
                    ? "Not assessed"
                    : _application.EvaluationResult;

            lblEvaluatedBy.Values.Text = GetEvaluatorDescription(evaluation);
            DisplayRequiredDocumentSummary();
        }

        private string GetEvaluatorDescription(LoanEvaluation evaluation)
        {
            int? evaluatorId = evaluation != null
                ? evaluation.EvaluatedBy
                : _application.EvaluatedBy;

            if (!evaluatorId.HasValue)
                return "Evaluated by: —";

            try
            {
                User evaluator = _userManager.GetById(evaluatorId.Value);
                return "Evaluated by: " +
                    (evaluator == null ? "Unavailable" : evaluator.FullName);
            }
            catch
            {
                return "Evaluated by: Unavailable";
            }
        }

        private void DisplayRequiredDocumentSummary()
        {
            List<LoanApplicationDocument> documents;
            try
            {
                documents =
                    _documentManager.GetByApplicationId(_application.ApplicationId);
            }
            catch
            {
                lblDocuments.Values.Text = "Unavailable";
                return;
            }

            List<LoanApplicationDocument> requiredDocuments = documents
                .Where(document => document.IsRequired == true)
                .ToList();

            if (requiredDocuments.Count == 0)
            {
                lblDocuments.Values.Text = "No required documents recorded";
                return;
            }

            int acceptedCount = requiredDocuments.Count(document =>
                document.ReviewStatus ==
                LoanApplicationDocumentReviewStatuses.Accepted);

            lblDocuments.Values.Text = acceptedCount + " of " +
                requiredDocuments.Count + " accepted";
        }

        private void ConfigureApprovalAuthority()
        {
            User sessionUser = UserSession.CurrentUser;
            if (sessionUser == null)
            {
                throw new InvalidOperationException(
                    "Your session has expired. Sign in again to review applications.");
            }

            _currentApprover = _userManager.GetActiveApproverById(sessionUser.UserId);
            _currentApprovalLevel = _userManager.GetApprovalLevel(sessionUser.UserId);

            lblCurrentApprover.Values.Text = _currentApprover.FullName;
            lblCurrentLevel.Values.Text = "Level " + _currentApprovalLevel;
            lblRequiredLevel.Values.Text =
                "Level " + _queueItem.CurrentApprovalLevel;
            lblApprovalLimit.Values.Text = _currentApprover.Role == "Admin"
                ? "Administrator override"
                : FormatPeso(_currentApprover.MaxApprovalAmount);

            bool isUnderReview = string.Equals(
                _application.ApplicationStatus,
                "Under Review",
                StringComparison.OrdinalIgnoreCase);

            btnApprove.Enabled = isUnderReview;
            btnConditionalApprove.Enabled = isUnderReview;
            btnReject.Enabled = isUnderReview;
            btnRecommend.Enabled = isUnderReview &&
                string.Equals(
                    _currentApprover.Role,
                    "Loan Officer",
                    StringComparison.Ordinal);

            UpdateAuthorityStatus();
        }

        private void WireEvents()
        {
            btnBack.Click += (sender, args) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };
            btnViewFullApplication.Click += btnViewFullApplication_Click;
            btnApprove.Click += btnApprove_Click;
            btnConditionalApprove.Click += btnConditionalApprove_Click;
            btnReject.Click += btnReject_Click;
            btnRecommend.Click += btnRecommend_Click;
            txtApprovedAmount.TextChanged +=
                (sender, args) => UpdateAuthorityStatus();
        }

        private void UpdateAuthorityStatus()
        {
            if (_currentApprover == null)
            {
                lblAuthorityResult.Values.Text =
                    "Approval authority could not be verified.";
                return;
            }

            if (!decimal.TryParse(
                txtApprovedAmount.Text,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out decimal amount))
            {
                lblAuthorityResult.Values.Text =
                    "Enter a valid approved amount to check authority.";
                btnApprove.Enabled = false;
                btnConditionalApprove.Enabled = false;
                return;
            }

            if (amount <= 0m || amount > _application.RequestedAmount)
            {
                lblAuthorityResult.Values.Text =
                    "Approved amount must be greater than zero and cannot exceed the request.";
                btnApprove.Enabled = false;
                btnConditionalApprove.Enabled = false;
                return;
            }

            bool loanOfficerMustEscalate =
                _currentApprover.Role == "Loan Officer" &&
                _currentApprovalLevel == 1 &&
                !_userManager.HasApprovalAuthority(
                    _currentApprover.UserId,
                    _application.RequestedAmount);

            if (loanOfficerMustEscalate)
            {
                lblAuthorityResult.Values.Text =
                    "This application must be recommended to the next approval level.";
                btnApprove.Enabled = false;
                btnConditionalApprove.Enabled = false;
                return;
            }

            bool hasAmountAuthority = _currentApprover.Role == "Admin" ||
                _currentApprover.MaxApprovalAmount >= amount;

            lblAuthorityResult.Values.Text = hasAmountAuthority
                ? "Within your approval authority."
                : "The proposed amount exceeds your approval limit.";

            btnApprove.Enabled =
                _application.ApplicationStatus == "Under Review" &&
                hasAmountAuthority;
            btnConditionalApprove.Enabled = btnApprove.Enabled;
        }

        private void btnViewFullApplication_Click(object sender, EventArgs e)
        {
            using (LoanApplicationDetailsForm detailsForm =
                new LoanApplicationDetailsForm(_application.ApplicationId))
            {
                detailsForm.ShowDialog(this);
            }
        }

        private void btnApprove_Click(object sender, EventArgs e)
        {
            if (!TryGetApprovedAmount(out decimal approvedAmount))
                return;

            try
            {
                _approvalManager.ApproveApplication(
                    _application.ApplicationId,
                    _currentApprover.UserId,
                    approvedAmount,
                    txtRemarks.Text.Trim());

                CompleteDecision(
                    "Application approved successfully.",
                    offerLoanCreation: true);
            }
            catch (Exception ex)
            {
                ShowDecisionError("Approval Error", ex);
            }
        }

        private void btnConditionalApprove_Click(object sender, EventArgs e)
        {
            if (!TryGetApprovedAmount(out decimal approvedAmount))
                return;

            using (ConditionalApprovalForm dialog =
                new ConditionalApprovalForm(
                    _application.ApplicationId,
                    _application.CustomerName,
                    _application.RequestedAmount,
                    approvedAmount,
                    txtRemarks.Text))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    _approvalManager.ConditionallyApproveApplication(
                        _application.ApplicationId,
                        _currentApprover.UserId,
                        approvedAmount,
                        dialog.Conditions,
                        dialog.DecisionRemarks);

                    CompleteDecision(
                        "Conditional approval saved successfully.");
                }
                catch (Exception ex)
                {
                    ShowDecisionError("Conditional Approval Error", ex);
                }
            }
        }

        private void btnReject_Click(object sender, EventArgs e)
        {
            string reason = txtRemarks.Text.Trim();
            if (string.IsNullOrWhiteSpace(reason))
            {
                MessageBox.Show(
                    "Please enter a rejection reason in the remarks field.",
                    "Rejection Reason Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show(
                "Are you sure you want to reject this application?",
                "Confirm Rejection",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _approvalManager.RejectApplication(
                    _application.ApplicationId,
                    _currentApprover.UserId,
                    reason);

                CompleteDecision("Application rejected successfully.");
            }
            catch (Exception ex)
            {
                ShowDecisionError("Rejection Error", ex);
            }
        }

        private void btnRecommend_Click(object sender, EventArgs e)
        {
            string remarks = txtRemarks.Text.Trim();
            if (string.IsNullOrWhiteSpace(remarks))
            {
                MessageBox.Show(
                    "Please enter remarks before recommending.",
                    "Remarks Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _approvalManager.RecommendForNextLevel(
                    _application.ApplicationId,
                    _currentApprover.UserId,
                    remarks);

                CompleteDecision(
                    "Application recommended for the next approval level.");
            }
            catch (Exception ex)
            {
                ShowDecisionError("Recommendation Error", ex);
            }
        }

        private bool TryGetApprovedAmount(out decimal approvedAmount)
        {
            if (!decimal.TryParse(
                txtApprovedAmount.Text,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out approvedAmount))
            {
                MessageBox.Show(
                    "Please enter a valid approved amount.",
                    "Invalid Amount",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            if (approvedAmount <= 0m ||
                approvedAmount > _application.RequestedAmount)
            {
                MessageBox.Show(
                    "Approved amount must be greater than zero and cannot exceed the requested amount.",
                    "Invalid Approved Amount",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void CompleteDecision(
            string message,
            bool offerLoanCreation = false)
        {
            if (offerLoanCreation && CanCurrentUserCreateLoan())
            {
                DialogResult nextStep = MessageBox.Show(
                    message + "\n\nWould you like to open this application's details now? " +
                    "You can create the loan there if the application is still eligible. " +
                    "Choose No to do this later from Loan Applications.",
                    "Application Approved",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information);

                if (nextStep == DialogResult.Yes)
                    OpenApplicationDetails();
            }
            else
            {
                MessageBox.Show(
                    message,
                    "Approval Updated",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private bool CanCurrentUserCreateLoan()
        {
            User currentUser = UserSession.CurrentUser;
            return UserSession.IsAuthenticated && currentUser != null &&
                (currentUser.Role == "Admin" ||
                 currentUser.Role == "Loan Officer");
        }

        private void OpenApplicationDetails()
        {
            try
            {
                using (LoanApplicationDetailsForm detailsForm =
                    new LoanApplicationDetailsForm(_application.ApplicationId))
                {
                    detailsForm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "The application was approved, but its details could not be opened. " +
                    "You can open it later from Loan Applications.\n\n" + ex.Message,
                    "Application Details Unavailable",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void ShowDecisionError(string title, Exception exception)
        {
            MessageBox.Show(
                exception.Message,
                title,
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        private static string FormatOptionalPeso(decimal? amount)
        {
            return amount.HasValue ? FormatPeso(amount.Value) : "Not recorded";
        }

        private static string FormatPeso(decimal amount)
        {
            return amount.ToString("C2", CultureInfo.GetCultureInfo("en-PH"));
        }
    }
}

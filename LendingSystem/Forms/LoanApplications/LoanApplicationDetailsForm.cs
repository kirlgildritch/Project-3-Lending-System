using Krypton.Toolkit;
using LendingSystem.Calculators;
using LendingSystem.Data;
using LendingSystem.Forms.Customers;
using LendingSystem.Forms.LoanApplications.Views;
using LendingSystem.Interfaces;
using LendingSystem.Managers;
using LendingSystem.Models;
using LendingSystem.Security;
using LendingSystem.Theme;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace LendingSystem.Forms.LoanApplications
{
    public partial class LoanApplicationDetailsForm : LendingSystem.Forms.Base.AppForm
    {
        private readonly int? _applicationId;
        private readonly LoanApplicationManager _applicationManager;
        private readonly LoanProductManager _loanProductManager;
        private readonly CustomerManager _customerManager;
        private readonly LoanApplicationDocumentManager _documentManager;
        private readonly LoanApprovalDecisionManager _approvalDecisionManager;
        private readonly UserManager _userManager;
        private readonly LoanEvaluationManager _evaluationManager;
        private readonly ILoanRepository _loanRepository;
        private readonly LoanManager _loanManager;
        private readonly LoanEvaluationProcessor _evaluationProcessor;

        private readonly LoanApplicationOverviewView _overviewView =
            new LoanApplicationOverviewView();
        private readonly LoanApplicationBorrowerView _borrowerView =
            new LoanApplicationBorrowerView();
        private readonly LoanApplicationEvaluationView _evaluationView =
            new LoanApplicationEvaluationView();
        private readonly ApplicationDocumentsView _documentsView = new ApplicationDocumentsView();
        private readonly ApprovalHistoryView _historyView = new ApprovalHistoryView();
        private LoanApplicationEntryView _entryView;
        private LoanApplication _currentApplication;
        private LoanEvaluation _currentEvaluation;
        private Customer _currentBorrower;
        private decimal? _currentMonthlyObligations;
        private bool _currentObligationsAvailable;
        private List<LoanApplicationDocument> _currentDocuments;
        private bool _currentDocumentsAvailable;
        private List<LoanApprovalDecision> _currentApprovalDecisions;
        private bool _currentApprovalHistoryAvailable;
        private bool _isEditing;

        public LoanApplicationDetailsForm(int? applicationId)
        {
            InitializeComponent();
            InitializeWorkspaceViews();
            _applicationId = applicationId;

            ILoanProductRepository loanProductRepository = new LoanProductRepository();
            _loanProductManager = new LoanProductManager(loanProductRepository);
            _userManager = new UserManager(new UserRepository());
            LoanApprovalConditionManager approvalConditionManager =
                new LoanApprovalConditionManager(
                    new LoanApprovalConditionRepository());
            LoanApprovalDecisionRepository decisionRepository =
                new LoanApprovalDecisionRepository();
            _applicationManager = new LoanApplicationManager(
                new LoanApplicationRepository(),
                _userManager,
                decisionRepository,
                approvalConditionManager,
                loanProductRepository);
            _customerManager = new CustomerManager();
            _documentManager = new LoanApplicationDocumentManager(
                new LoanApplicationDocumentRepository());
            _approvalDecisionManager = new LoanApprovalDecisionManager(
                decisionRepository);

            _loanRepository = new LoanRepository();
            _loanManager = new LoanManager(
                _loanRepository,
                _customerManager,
                _applicationManager,
                _loanProductManager);

            var creditScoreManager = new CreditScoreManager(
                new CreditScoreRepository(),
                new CreditScoreCalculator());
            _evaluationManager = new LoanEvaluationManager(
                new LoanEvaluationRepository());
            _evaluationProcessor = new LoanEvaluationProcessor(
                _applicationManager,
                creditScoreManager,
                _loanManager,
                new LoanEvaluator(),
                _evaluationManager,
                _customerManager,
                _loanProductManager,
                new LoanFinancialCalculator(),
                new RepaymentCapacityCalculator());

            _documentsView.UpdateRequested += UpdateDocumentReview;
            _borrowerView.ViewCustomerProfileRequested += OpenCustomerProfile;
            _historyView.RefreshRequested += RefreshApplicationWorkspace;
            _evaluationView.EvaluateRequested += btnEvaluateApplication_Click;
            Load += LoanApplicationDetailsForm_Load;
        }

        private void LoanApplicationDetailsForm_Load(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            if (_applicationId.HasValue)
                LoadApplication();
            else
                BeginNewApplication();
        }

        private void LoadApplication(bool showEvaluation = false)
        {
            try
            {
                if (!ReloadApplicationWorkspace())
                {
                    MessageBox.Show("Loan application not found.", "Application Unavailable",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Close();
                    return;
                }

                if (showEvaluation)
                    ShowWorkspaceView(_evaluationView, btnEvaluation);
                else
                    ShowWorkspaceView(_overviewView, btnOverview);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load application details: " + ex.Message,
                    "Loading Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                Close();
            }
        }

        private bool ReloadApplicationWorkspace()
        {
            LoanApplication application = _applicationManager.GetById(_applicationId.Value);
            if (application == null)
                return false;

            _currentApplication = application;
            _currentEvaluation = _evaluationManager.GetByApplicationId(application.ApplicationId);
            lblApplicationTitle.Values.Text = "Application #" + application.ApplicationId;
            lblApplicationSubtitle.Values.Text = string.Format(
                "{0}  ·  {1}  ·  {2}",
                application.CustomerName ?? "Borrower unavailable",
                application.LoanProductName ?? "Product unavailable",
                application.RequestedAmount.ToString(
                    "C2", CultureInfo.GetCultureInfo("en-PH")));
            lblStatus.Values.Text = application.ApplicationStatus ?? "Status unavailable";
            lblStatus.Visible = true;

            _documentsView.Enabled = true;
            _evaluationView.Enabled = true;

            Loan associatedLoan = null;
            Exception loanLookupError = null;
            try
            {
                associatedLoan = _loanRepository.GetByApplicationId(application.ApplicationId);
            }
            catch (Exception ex)
            {
                loanLookupError = ex;
            }

            BindInformationViews(application, associatedLoan, loanLookupError == null);
            BindBorrowerView(application);
            _currentDocuments = LoadDocuments(application.ApplicationId);
            _currentApprovalDecisions = LoadApprovalHistory(application.ApplicationId);
            BindHistoryView(application);
            UpdateActionEligibility(application, associatedLoan, loanLookupError);
            BindEvaluationView(application);

            lblActionHint.Values.Text =
                "Actions depend on the application status and your role.";
            return true;
        }

        private void BindInformationViews(
            LoanApplication application,
            Loan associatedLoan,
            bool loanLookupSucceeded)
        {
            _overviewView.Display(application, associatedLoan, loanLookupSucceeded);
        }

        private void BindBorrowerView(LoanApplication application)
        {
            Customer borrower = null;
            Customer coMaker = null;
            bool borrowerAvailable = false;
            bool coMakerAvailable = !application.CoMakerCustomerId.HasValue;

            try
            {
                borrower = _customerManager.GetCustomerById(application.CustomerId);
                borrowerAvailable = borrower != null;
            }
            catch
            {
                borrowerAvailable = false;
            }

            if (application.CoMakerCustomerId.HasValue)
            {
                try
                {
                    coMaker = _customerManager.GetCustomerById(application.CoMakerCustomerId.Value);
                    coMakerAvailable = coMaker != null;
                }
                catch
                {
                    coMakerAvailable = false;
                }
            }

            decimal? monthlyObligations = null;
            bool obligationsAvailable = false;
            if (borrowerAvailable)
            {
                try
                {
                    monthlyObligations = _loanManager.GetMonthlyObligations(borrower.CustomerId);
                    obligationsAvailable = true;
                }
                catch
                {
                    obligationsAvailable = false;
                }
            }

            _currentBorrower = borrowerAvailable ? borrower : null;
            _currentMonthlyObligations = monthlyObligations;
            _currentObligationsAvailable = obligationsAvailable;

            _borrowerView.Display(
                application,
                borrowerAvailable ? borrower : null,
                coMakerAvailable ? coMaker : null,
                monthlyObligations,
                obligationsAvailable);
        }

        private void BindEvaluationView(LoanApplication application)
        {
            string evaluatorName = null;
            if (application.EvaluatedBy.HasValue)
            {
                try
                {
                    evaluatorName = _userManager.GetById(application.EvaluatedBy.Value)?.FullName;
                }
                catch
                {
                    evaluatorName = null;
                }
            }

            _evaluationView.Display(
                application,
                _currentBorrower,
                _currentMonthlyObligations,
                _currentObligationsAvailable,
                _currentDocuments,
                _currentDocumentsAvailable,
                evaluatorName,
                _currentEvaluation);
        }

        private void BindHistoryView(LoanApplication application)
        {
            if (application == null)
            {
                _historyView.DisplayUnavailable();
                return;
            }

            IDictionary<int, string> userNames = GetHistoryUserNames(application);
            List<ApplicationHistoryActivity> activities =
                BuildApplicationActivities(application, userNames);

            _historyView.Display(
                activities,
                _currentApprovalDecisions,
                userNames,
                activityAvailable: true,
                approvalHistoryAvailable: _currentApprovalHistoryAvailable);
        }

        private List<ApplicationHistoryActivity> BuildApplicationActivities(
            LoanApplication application,
            IDictionary<int, string> userNames)
        {
            var activities = new List<ApplicationHistoryActivity>
            {
                new ApplicationHistoryActivity
                {
                    Title = "Application submitted",
                    Timestamp = application.ApplicationDate == default(DateTime)
                        ? (DateTime?)null
                        : application.ApplicationDate,
                    PerformedBy = "Submitted by: Not recorded",
                    Icon = "•",
                    AccentColor = ThemeColors.Primary
                }
            };

            if (application.EvaluatedAt.HasValue)
            {
                activities.Add(new ApplicationHistoryActivity
                {
                    Title = "Credit evaluation completed",
                    Timestamp = application.EvaluatedAt,
                    PerformedBy = GetActivityActor("Evaluated by", application.EvaluatedBy, userNames),
                    Icon = "✓",
                    AccentColor = ThemeColors.Success
                });
            }

            List<LoanApprovalDecision> decisions = _currentApprovalDecisions
                ?? new List<LoanApprovalDecision>();

            foreach (LoanApprovalDecision decision in decisions)
            {
                if (decision == null)
                    continue;

                activities.Add(new ApplicationHistoryActivity
                {
                    Title = "Level " + decision.ApprovalLevel + " decision: " +
                        (string.IsNullOrWhiteSpace(decision.Decision)
                            ? "Recorded"
                            : decision.Decision),
                    Timestamp = decision.DecidedAt == default(DateTime)
                        ? (DateTime?)null
                        : decision.DecidedAt,
                    PerformedBy = GetActivityActor(
                        "Decided by", decision.ApproverId, userNames),
                    Icon = GetDecisionActivityIcon(decision.Decision),
                    AccentColor = GetDecisionActivityColor(decision.Decision)
                });
            }

            bool hasRecordedApproval = decisions.Any(decision => decision != null &&
                string.Equals(decision.Decision, "Approved", StringComparison.Ordinal));
            if (application.ApprovedAt.HasValue && !hasRecordedApproval)
            {
                activities.Add(new ApplicationHistoryActivity
                {
                    Title = "Application approved",
                    Timestamp = application.ApprovedAt,
                    PerformedBy = GetActivityActor("Approved by", application.ApprovedBy, userNames),
                    Icon = "✓",
                    AccentColor = ThemeColors.Success
                });
            }

            bool hasRecordedRejection = decisions.Any(decision => decision != null &&
                string.Equals(decision.Decision, "Rejected", StringComparison.Ordinal));
            if (application.RejectedAt.HasValue && !hasRecordedRejection)
            {
                activities.Add(new ApplicationHistoryActivity
                {
                    Title = "Application rejected",
                    Timestamp = application.RejectedAt,
                    PerformedBy = GetActivityActor("Rejected by", application.RejectedBy, userNames),
                    Icon = "×",
                    AccentColor = ThemeColors.Danger
                });
            }

            return activities;
        }

        private static string GetDecisionActivityIcon(string decision)
        {
            if (string.Equals(decision, "Approved", StringComparison.Ordinal))
                return "✓";
            if (string.Equals(decision, "Rejected", StringComparison.Ordinal))
                return "×";
            if (string.Equals(decision, "Conditional Approval", StringComparison.Ordinal))
                return "!";
            return "•";
        }

        private static System.Drawing.Color GetDecisionActivityColor(string decision)
        {
            if (string.Equals(decision, "Approved", StringComparison.Ordinal))
                return ThemeColors.Success;
            if (string.Equals(decision, "Rejected", StringComparison.Ordinal))
                return ThemeColors.Danger;
            if (string.Equals(decision, "Conditional Approval", StringComparison.Ordinal))
                return ThemeColors.Warning;
            return ThemeColors.Primary;
        }

        private IDictionary<int, string> GetHistoryUserNames(LoanApplication application)
        {
            var userIds = new HashSet<int>();
            if (application.EvaluatedBy.HasValue)
                userIds.Add(application.EvaluatedBy.Value);
            if (application.ApprovedBy.HasValue)
                userIds.Add(application.ApprovedBy.Value);
            if (application.RejectedBy.HasValue)
                userIds.Add(application.RejectedBy.Value);

            if (_currentApprovalDecisions != null)
            {
                foreach (LoanApprovalDecision decision in _currentApprovalDecisions)
                    userIds.Add(decision.ApproverId);
            }

            var names = new Dictionary<int, string>();
            foreach (int userId in userIds)
            {
                try
                {
                    User user = _userManager.GetById(userId);
                    names[userId] = user == null || string.IsNullOrWhiteSpace(user.FullName)
                        ? "User unavailable"
                        : user.FullName.Trim();
                }
                catch
                {
                    names[userId] = "Unavailable";
                }
            }

            return names;
        }

        private static string GetActivityActor(
            string label,
            int? userId,
            IDictionary<int, string> userNames)
        {
            if (!userId.HasValue)
                return label + ": Not recorded";

            string userName;
            return label + ": " + (userNames != null && userNames.TryGetValue(userId.Value, out userName)
                ? userName
                : "Unavailable");
        }

        private void OpenCustomerProfile(Customer customer)
        {
            if (customer == null)
                return;

            using (ManageCustomerForm form = new ManageCustomerForm(customer))
            {
                form.ShowDialog(this);
            }

            if (_currentApplication != null)
            {
                BindBorrowerView(_currentApplication);
                BindEvaluationView(_currentApplication);
            }
        }

        private List<LoanApplicationDocument> LoadDocuments(int applicationId)
        {
            try
            {
                List<LoanApplicationDocument> documents =
                    _documentManager.GetByApplicationId(applicationId);
                _currentDocumentsAvailable = true;
                _documentsView.DisplayDocuments(documents);
                return documents;
            }
            catch
            {
                _currentDocumentsAvailable = false;
                _documentsView.DisplayUnavailable();
                return null;
            }
        }

        private List<LoanApprovalDecision> LoadApprovalHistory(int applicationId)
        {
            try
            {
                List<LoanApprovalDecision> decisions =
                    _approvalDecisionManager.GetByApplicationId(applicationId);
                _currentApprovalHistoryAvailable = true;
                return decisions;
            }
            catch
            {
                _currentApprovalHistoryAvailable = false;
                _historyView.DisplayUnavailable();
                return null;
            }
        }

        private void RefreshApplicationWorkspace(object sender, EventArgs e)
        {
            if (_currentApplication == null)
                return;

            try
            {
                if (!ReloadApplicationWorkspace())
                {
                    MessageBox.Show(
                        "This application is no longer available. Returning to the application list.",
                        "Application Unavailable",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    Close();
                    return;
                }
            }
            catch (Exception ex)
            {
                DisableWorkflowActionsAfterRefreshFailure();
                MessageBox.Show(
                    "Unable to refresh application details. The displayed information may be out of date. " +
                    "Retry the refresh before continuing.\n\n" + ex.Message,
                    "Refresh Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void DisableWorkflowActionsAfterRefreshFailure()
        {
            btnUpdateApplication.Enabled = false;
            btnRequestRevision.Enabled = false;
            btnCreateLoan.Enabled = false;
            _documentsView.Enabled = false;
            _evaluationView.Enabled = false;
            lblActionHint.Values.Text =
                "Refresh failed. Retry before editing, reviewing, or deciding this application.";
        }

        private void UpdateActionEligibility(
            LoanApplication application,
            Loan associatedLoan,
            Exception loanLookupError)
        {
            bool isPending = string.Equals(application.ApplicationStatus, "Pending",
                StringComparison.Ordinal);
            btnUpdateApplication.Enabled = isPending;
            bool canReturnForRevision = string.Equals(application.ApplicationStatus, "Pending",
                    StringComparison.Ordinal) ||
                string.Equals(application.ApplicationStatus, "Under Review",
                    StringComparison.Ordinal);

            btnCreateLoan.Enabled = false;
            btnCreateLoan.Values.Text = "Create Loan";

            bool authorized = UserSession.IsAuthenticated && UserSession.CurrentUser != null &&
                (UserSession.CurrentUser.Role == "Admin" ||
                 UserSession.CurrentUser.Role == "Loan Officer");

            btnRequestRevision.Visible = authorized && canReturnForRevision;
            btnRequestRevision.Enabled = btnRequestRevision.Visible &&
                _currentEvaluation == null &&
                (_currentApprovalDecisions == null || _currentApprovalDecisions.Count == 0) &&
                loanLookupError == null && associatedLoan == null;

            if (!authorized || application.ApplicationStatus != "Approved" ||
                !application.ApprovedAmount.HasValue || application.ApprovedAmount.Value <= 0)
                return;

            if (loanLookupError != null)
            {
                MessageBox.Show(
                    "Unable to check whether this application already has a loan. " +
                    "Loan creation has been disabled.\n\n" + loanLookupError.Message,
                    "Loan Check Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (associatedLoan != null)
            {
                btnCreateLoan.Values.Text = "Loan Already Created";
                return;
            }

            btnCreateLoan.Enabled = true;
        }

        private void BeginNewApplication()
        {
            lblApplicationTitle.Values.Text = "New Loan Application";
            lblApplicationSubtitle.Values.Text = "Enter the borrower request and optional collateral information.";
            lblStatus.Visible = false;
            ShowEntryView(isEditing: false);
        }

        private void BeginEditApplication()
        {
            if (_currentApplication == null || _currentApplication.ApplicationStatus != "Pending")
                return;

            ShowEntryView(isEditing: true);
        }

        private void ShowEntryView(bool isEditing)
        {
            _isEditing = isEditing;
            if (_entryView == null)
            {
                _entryView = new LoanApplicationEntryView();
                _entryView.SaveRequested += SaveApplication;
                _entryView.CancelRequested += CancelEntry;
                _entryView.LoanProductChanged += LoadTerms;
            }

            LoadEntryReferenceData();
            _entryView.SetMode(isEditing);
            if (isEditing)
            {
                int productId = FindProductId(
                    _currentApplication.LoanProductTermId,
                    out List<LoanProductTerm> terms);
                _entryView.Populate(_currentApplication, productId, terms);
                lblApplicationTitle.Values.Text = "Edit Application #" + _currentApplication.ApplicationId;
                lblApplicationSubtitle.Values.Text = "Only pending applications can be edited.";
                lblStatus.Visible = false;
            }
            else
            {
                _entryView.ClearFields();
                lblApplicationTitle.Values.Text = "New Loan Application";
                lblApplicationSubtitle.Values.Text = "Enter the borrower request and optional collateral information.";
                lblStatus.Visible = false;
            }

            tableMain.RowStyles[2].Height = 0F;
            tableMain.RowStyles[4].Height = 0F;
            tableTabs.Visible = false;
            tableActions.Visible = false;
            ShowView(_entryView);
        }

        private void LoadEntryReferenceData()
        {
            try
            {
                _entryView.SetCustomers(_customerManager.GetAllCustomers());
                _entryView.SetLoanProducts(_loanProductManager.GetAll());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load application options: " + ex.Message,
                    "Loading Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int FindProductId(int termId, out List<LoanProductTerm> selectedTerms)
        {
            selectedTerms = new List<LoanProductTerm>();
            foreach (LoanProduct product in _loanProductManager.GetAll())
            {
                List<LoanProductTerm> terms = _loanProductManager.GetTermsByProductId(product.LoanProductId);
                if (terms.Any(term => term.LoanProductTermId == termId))
                {
                    selectedTerms = terms;
                    return product.LoanProductId;
                }
            }
            return 0;
        }

        private void LoadTerms(int productId)
        {
            try
            {
                _entryView.SetTerms(_loanProductManager.GetTermsByProductId(productId));
            }
            catch (Exception ex)
            {
                _entryView.ClearTerms();
                MessageBox.Show("Unable to load loan product terms: " + ex.Message,
                    "Loading Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveApplication(object sender, EventArgs e)
        {
            LoanApplication application = _entryView.ApplicationData;
            if (application == null)
                return;

            if (_isEditing)
            {
                if (_currentApplication == null || _currentApplication.ApplicationStatus != "Pending")
                {
                    MessageBox.Show("Only Pending loan applications can be edited.",
                        "Update Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                application.ApplicationId = _currentApplication.ApplicationId;
                try
                {
                    _applicationManager.Update(application);
                    MessageBox.Show("Loan application updated successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _isEditing = false;
                    LoadApplication();
                }
                catch (InvalidOperationException ex)
                {
                    MessageBox.Show(ex.Message, "Update Not Allowed",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating loan application: " + ex.Message,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return;
            }

            try
            {
                int newApplicationId = _applicationManager.Add(application);
                MessageBox.Show(
                    "Loan application saved successfully!\nApplication ID: " + newApplicationId,
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving loan application: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CancelEntry(object sender, EventArgs e)
        {
            if (_isEditing)
            {
                _isEditing = false;
                LoadApplication();
                return;
            }

            Close();
        }

        private void UpdateDocumentReview(LoanApplicationDocument document)
        {
            try
            {
                _documentManager.Update(document);
                MessageBox.Show("Document review updated successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                _currentDocuments = LoadDocuments(_currentApplication.ApplicationId);
                BindEvaluationView(_currentApplication);
                BindHistoryView(_currentApplication);
            }
            catch
            {
                MessageBox.Show("Unable to update this document review. Check the remarks length and try again.",
                    "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEvaluateApplication_Click(object sender, EventArgs e)
        {
            if (_currentApplication == null || _evaluationView.IsEvaluationInProgress ||
                _currentApplication.EvaluatedAt.HasValue ||
                !string.IsNullOrWhiteSpace(_currentApplication.EvaluationResult))
                return;

            if (!_evaluationView.TryGetMonthlyExpenses(out decimal monthlyExpenses))
                return;

            _evaluationView.SetEvaluationInProgress(true);
            try
            {
                int? evaluatorId = UserSession.IsAuthenticated && UserSession.CurrentUser != null
                    ? (int?)UserSession.CurrentUser.UserId
                    : null;
                LoanEvaluation evaluation = _evaluationProcessor.EvaluateApplication(
                    _currentApplication.ApplicationId, evaluatorId, monthlyExpenses);
                MessageBox.Show(
                    "Loan Evaluation Completed!\n\n" +
                    "Application ID: " + evaluation.ApplicationId + "\n" +
                    "Evaluation ID: " + evaluation.EvaluationId + "\n" +
                    "Credit Score: " + (evaluation.CreditScore.HasValue
                        ? evaluation.CreditScore.Value.ToString(CultureInfo.InvariantCulture)
                        : "Not Assessed") + "\n" +
                    "Existing Loan Count: " + evaluation.ExistingLoanCount + "\n" +
                    "Evaluation Result: " + evaluation.EvaluationResult,
                    "Evaluation Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadApplication(showEvaluation: true);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error evaluating loan application: " + ex.Message,
                    "Evaluation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed && !_evaluationView.IsDisposed)
                    _evaluationView.SetEvaluationInProgress(false);
            }
        }

        private void btnCreateLoan_Click(object sender, EventArgs e)
        {
            if (_currentApplication == null)
                return;

            try
            {
                Loan loan = _loanManager.CreateLoanFromApprovedApplication(_currentApplication.ApplicationId);
                if (loan == null)
                {
                    MessageBox.Show(
                        "The loan was created, but its details could not be loaded. Refresh the application list before taking further action.",
                        "Loan Created, Details Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Close();
                    return;
                }

                MessageBox.Show("Loan created successfully.\nLoan ID: " + loan.LoanId,
                    "Loan Created", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (InvalidOperationException ex)
            {
                ShowLoanCreationError(_currentApplication.ApplicationId, ex);
                LoadApplication();
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Access Denied",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LoadApplication();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Invalid Application",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LoadApplication();
            }
            catch (Exception ex)
            {
                ShowLoanCreationError(_currentApplication.ApplicationId, ex);
                LoadApplication();
            }
        }

        private void ShowLoanCreationError(int applicationId, Exception creationError)
        {
            try
            {
                Loan existingLoan = _loanRepository.GetByApplicationId(applicationId);
                if (existingLoan != null)
                {
                    MessageBox.Show(
                        "A loan is associated with this application. Loan ID: " + existingLoan.LoanId +
                        ". Verify the loan before trying again.\n\n" + creationError.Message,
                        "Loan May Already Exist", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show(
                    "Loan creation could not be confirmed. No loan was found in the follow-up check. Refresh and verify the application before trying again.\n\n" +
                    creationError.Message,
                    "Loan Creation Not Confirmed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception verificationError)
            {
                MessageBox.Show(
                    "Loan creation could not be confirmed. A loan may already exist, but its record could not be checked. Verify the application before trying again.\n\n" +
                    "Creation error: " + creationError.Message + "\n\nVerification error: " + verificationError.Message,
                    "Loan Creation Not Confirmed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ShowView(UserControl view)
        {
            panelContent.SuspendLayout();
            try
            {
                if (!panelContent.Controls.Contains(view))
                {
                    view.Dock = DockStyle.Fill;
                    panelContent.Controls.Add(view);
                }

                foreach (Control child in panelContent.Controls)
                    child.Visible = child == view;

                view.BringToFront();
            }
            finally
            {
                panelContent.ResumeLayout(true);
            }
        }

        private void InitializeWorkspaceViews()
        {
            panelContent.SuspendLayout();
            try
            {
                AddWorkspaceView(_overviewView);
                AddWorkspaceView(_borrowerView);
                AddWorkspaceView(_documentsView);
                AddWorkspaceView(_evaluationView);
                AddWorkspaceView(_historyView);
            }
            finally
            {
                panelContent.ResumeLayout(false);
            }
        }

        private void AddWorkspaceView(UserControl view)
        {
            view.Dock = DockStyle.Fill;
            view.Visible = false;
            panelContent.Controls.Add(view);
        }

        private void ShowWorkspaceView(UserControl view, KryptonCheckButton tab)
        {
            tableMain.RowStyles[2].Height = 42F;
            tableMain.RowStyles[4].Height = 58F;
            tableTabs.Visible = true;
            tableActions.Visible = true;
            checkSetTabs.CheckedButton = tab;
            ShowView(view);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnOverview_Click(object sender, EventArgs e)
        {
            ShowWorkspaceView(_overviewView, btnOverview);
        }

        private void btnBorrower_Click(object sender, EventArgs e)
        {
            ShowWorkspaceView(_borrowerView, btnBorrower);
        }

        private void btnDocuments_Click(object sender, EventArgs e)
        {
            ShowWorkspaceView(_documentsView, btnDocuments);
        }

        private void btnEvaluation_Click(object sender, EventArgs e)
        {
            ShowWorkspaceView(_evaluationView, btnEvaluation);
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            ShowWorkspaceView(_historyView, btnHistory);
        }

        private void btnUpdateApplication_Click(object sender, EventArgs e)
        {
            BeginEditApplication();
        }

        private void btnRequestRevision_Click(object sender, EventArgs e)
        {
            if (_currentApplication == null || !btnRequestRevision.Enabled)
                return;

            using (var dialog = new RequestLoanApplicationRevisionForm(
                _currentApplication.ApplicationId))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    _applicationManager.RequestRevision(
                        _currentApplication.ApplicationId,
                        dialog.RevisionRemarks);

                    MessageBox.Show(this,
                        "Revision instructions were sent to the borrower portal.",
                        "Revision Requested",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    LoadApplication();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this,
                        ex is ArgumentException || ex is InvalidOperationException ||
                        ex is UnauthorizedAccessException
                            ? ex.Message
                            : "Unable to request a borrower revision.",
                        "Request Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    LoadApplication();
                }
            }
        }
    }
}

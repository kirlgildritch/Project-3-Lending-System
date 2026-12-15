using LendingSystem.Data;
using LendingSystem.Forms.Base;
using LendingSystem.Managers;
using LendingSystem.Models;
using LendingSystem.Theme;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
namespace LendingSystem.Forms
{
    public partial class LoanApprovalForm : BufferedForm
    {
        private enum ApprovalTab
        {
            AwaitingApproval,
            ConditionalApprovals,
            DecisionHistory
        }

        private readonly LoanApplicationManager _loanApplicationManager;
        private readonly LoanApprovalManager _loanApprovalManager;
        private readonly LoanApprovalConditionManager _conditionManager;
        private readonly LoanApprovalDecisionManager _decisionManager;
        private readonly UserManager _userManager;
        private readonly LoanEvaluationManager _evaluationManager;
        private readonly LoanApplicationDocumentManager _documentManager;

        private List<LoanApprovalQueueItem> _approvalQueue =
            new List<LoanApprovalQueueItem>();
        private List<LoanApprovalHistoryItem> _decisionHistory =
            new List<LoanApprovalHistoryItem>();

        private ApprovalTab _activeTab = ApprovalTab.AwaitingApproval;
        private bool _queueAvailable;
        private bool _historyAvailable;
        private bool _isBinding;

        public LoanApprovalForm()
        {
            InitializeComponent();

            _userManager = new UserManager(new UserRepository());
            LoanApprovalConditionRepository conditionRepository =
                new LoanApprovalConditionRepository();
            LoanApprovalDecisionRepository decisionRepository =
                new LoanApprovalDecisionRepository();

            _conditionManager =
                new LoanApprovalConditionManager(conditionRepository);
            _decisionManager =
                new LoanApprovalDecisionManager(decisionRepository);
            _evaluationManager = new LoanEvaluationManager(
                new LoanEvaluationRepository());
            _documentManager = new LoanApplicationDocumentManager(
                new LoanApplicationDocumentRepository());
            _loanApplicationManager = new LoanApplicationManager(
                new LoanApplicationRepository(),
                _userManager,
                decisionRepository,
                _conditionManager,
                new LoanProductRepository());
            _loanApprovalManager = new LoanApprovalManager(
                _userManager,
                _loanApplicationManager,
                _decisionManager,
                _conditionManager);

            ConfigureGrid();
            WireEvents();
            SelectTab(ApprovalTab.AwaitingApproval);
            Load += LoanApprovalForm_Load;
        }

        private void ConfigureGrid()
        {
            dgvApplications.AutoGenerateColumns = false;
            dgvApplications.AllowUserToAddRows = false;
            dgvApplications.AllowUserToDeleteRows = false;
            dgvApplications.MultiSelect = false;
            dgvApplications.ReadOnly = true;
            dgvApplications.RowHeadersVisible = false;
            dgvApplications.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvApplications.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvApplications.Columns["colRequestedAmount"].DefaultCellStyle.Format =
                "\"₱\"#,##0.00";

            cmbApprovalLevel.SelectedIndex = 0;
            AppTheme.ApplyComboBoxStyle(cmbApprovalLevel);
        }

        private void WireEvents()
        {
            btnAwaitingApprovalTab.Click +=
                (sender, args) => SelectTab(ApprovalTab.AwaitingApproval);
            btnConditionalApprovalsTab.Click +=
                (sender, args) => SelectTab(ApprovalTab.ConditionalApprovals);
            btnDecisionHistoryTab.Click +=
                (sender, args) => SelectTab(ApprovalTab.DecisionHistory);
            btnRefresh.Click += btnRefresh_Click;
            btnClearSelection.Click += btnClearSelection_Click;
            btnReviewApplication.Click += btnReviewApplication_Click;
            txtSearch.TextChanged += (sender, args) => BindCurrentTab();
            cmbApprovalLevel.SelectedIndexChanged +=
                (sender, args) =>
                {
                    if (!_isBinding)
                        BindCurrentTab();
                };
            dgvApplications.SelectionChanged +=
                (sender, args) => UpdateSelectionState();
            dgvApplications.CellDoubleClick +=
                (sender, args) => OpenSelectedApplication();
        }

        private void LoanApprovalForm_Load(object sender, EventArgs e)
        {
            RefreshApprovalData();
        }

        private void RefreshApprovalData()
        {
            bool queryFailed = false;

            try
            {
                _approvalQueue = _loanApplicationManager.GetApprovalQueue();
                _queueAvailable = true;
            }
            catch
            {
                _approvalQueue = new List<LoanApprovalQueueItem>();
                _queueAvailable = false;
                queryFailed = true;
            }

            try
            {
                _decisionHistory = _decisionManager.GetAllHistory();
                _historyAvailable = true;
            }
            catch
            {
                _decisionHistory = new List<LoanApprovalHistoryItem>();
                _historyAvailable = false;
                queryFailed = true;
            }

            try
            {
                int approvedToday =
                    _loanApplicationManager.GetApprovedCountOn(DateTime.Today);
                lblApprovedTodayCount.Values.Text = approvedToday.ToString();
            }
            catch
            {
                lblApprovedTodayCount.Values.Text = "Unavailable";
                queryFailed = true;
            }

            UpdateSummaryCards();
            PopulateApprovalLevels();
            BindCurrentTab();

            if (queryFailed)
            {
                lblRecordCount.Values.Text = _activeTab == ApprovalTab.DecisionHistory
                    ? "Some approval history could not be loaded."
                    : "Some approval information could not be loaded.";
            }
        }

        private void UpdateSummaryCards()
        {
            if (!_queueAvailable)
            {
                lblAwaitingApprovalCount.Values.Text = "Unavailable";
                lblRecommendedCount.Values.Text = "Unavailable";
                lblConditionalCount.Values.Text = "Unavailable";
                return;
            }

            int conditionalCount = _approvalQueue.Count(
                item => item.IsConditionalApproval);
            int recommendedCount = _approvalQueue.Count(
                item => item.LatestDecision == "Recommended for Next Level");

            lblAwaitingApprovalCount.Values.Text =
                (_approvalQueue.Count - conditionalCount).ToString();
            lblRecommendedCount.Values.Text = recommendedCount.ToString();
            lblConditionalCount.Values.Text = conditionalCount.ToString();
        }

        private void PopulateApprovalLevels()
        {
            string previousSelection = cmbApprovalLevel.SelectedItem as string;
            SortedSet<int> levels = new SortedSet<int>();

            foreach (LoanApprovalQueueItem item in _approvalQueue)
                levels.Add(item.CurrentApprovalLevel);

            foreach (LoanApprovalHistoryItem item in _decisionHistory)
                levels.Add(item.ApprovalLevel);

            _isBinding = true;
            cmbApprovalLevel.Items.Clear();
            cmbApprovalLevel.Items.Add("All Levels");
            foreach (int level in levels)
                cmbApprovalLevel.Items.Add(level.ToString());

            int selection = previousSelection == null
                ? -1
                : cmbApprovalLevel.Items.IndexOf(previousSelection);
            cmbApprovalLevel.SelectedIndex = selection >= 0 ? selection : 0;
            _isBinding = false;
        }

        private void SelectTab(ApprovalTab tab)
        {
            _activeTab = tab;
            btnAwaitingApprovalTab.Checked = tab == ApprovalTab.AwaitingApproval;
            btnConditionalApprovalsTab.Checked =
                tab == ApprovalTab.ConditionalApprovals;
            btnDecisionHistoryTab.Checked = tab == ApprovalTab.DecisionHistory;
            btnReviewApplication.Values.Text =
                tab == ApprovalTab.DecisionHistory
                    ? "View Decision Details"
                    : "Review Application";

            btnReviewApplication.Enabled = false;

            BindCurrentTab();
        }

        private void BindCurrentTab()
        {
            if (dgvApplications == null)
                return;

            _isBinding = true;
            dgvApplications.DataSource = null;
            dgvApplications.ClearSelection();
            ConfigureColumnsForCurrentTab();

            if (_activeTab == ApprovalTab.DecisionHistory)
            {
                List<LoanApprovalHistoryItem> filteredHistory =
                    GetFilteredHistory();
                dgvApplications.DataSource = filteredHistory;
                lblRecordCount.Values.Text = !_historyAvailable
                    ? "Decision history is unavailable."
                    : filteredHistory.Count == 0
                        ? "No approval decisions match your search."
                        : filteredHistory.Count + " decision(s) shown";
            }
            else
            {
                List<LoanApprovalQueueItem> filteredQueue = GetFilteredQueue();
                dgvApplications.DataSource = filteredQueue;
                lblRecordCount.Values.Text = !_queueAvailable
                    ? "Approval queue is unavailable."
                    : filteredQueue.Count == 0
                        ? "No applications match your search and filters."
                        : filteredQueue.Count + " application(s) shown";
            }

            dgvApplications.ClearSelection();
            _isBinding = false;
            UpdateSelectionState();
        }

        private void ConfigureColumnsForCurrentTab()
        {
            bool isHistory = _activeTab == ApprovalTab.DecisionHistory;

            colLoanProduct.HeaderText = isHistory ? "Decision" : "Product";
            colLoanProduct.DataPropertyName = isHistory
                ? "Decision"
                : "LoanProductName";

            colEvaluationResult.HeaderText = isHistory ? "Approver" : "Evaluation";
            colEvaluationResult.DataPropertyName = isHistory
                ? "ApproverName"
                : "EvaluationResult";

            colApprovalLevel.DataPropertyName = isHistory
                ? "ApprovalLevel"
                : "CurrentApprovalLevel";

            colApplicationStatus.HeaderText = isHistory ? "Date" : "Approval state";
            colApplicationStatus.DataPropertyName = isHistory
                ? "DecidedAt"
                : "LatestDecision";
            colApplicationStatus.DefaultCellStyle.Format = isHistory
                ? "MMM d, yyyy h:mm tt"
                : string.Empty;
            colApplicationStatus.DefaultCellStyle.NullValue =
                isHistory ? string.Empty : "Awaiting initial review";

            colRequestedAmount.DataPropertyName = isHistory
                ? "Amount"
                : "RequestedAmount";
        }

        private List<LoanApprovalQueueItem> GetFilteredQueue()
        {
            IEnumerable<LoanApprovalQueueItem> items = _approvalQueue;

            if (_activeTab == ApprovalTab.AwaitingApproval)
                items = items.Where(item => !item.IsConditionalApproval);
            else
                items = items.Where(item => item.IsConditionalApproval);

            string levelText = cmbApprovalLevel.SelectedItem as string;
            if (!string.IsNullOrWhiteSpace(levelText) && levelText != "All Levels" &&
                int.TryParse(levelText, out int level))
            {
                items = items.Where(item => item.CurrentApprovalLevel == level);
            }

            string search = txtSearch.Text.Trim();
            if (search.Length > 0)
            {
                items = items.Where(item =>
                    item.ApplicationId.ToString().IndexOf(
                        search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    Contains(item.CustomerName, search) ||
                    Contains(item.LoanProductName, search));
            }

            return items.ToList();
        }

        private List<LoanApprovalHistoryItem> GetFilteredHistory()
        {
            IEnumerable<LoanApprovalHistoryItem> items = _decisionHistory;
            string levelText = cmbApprovalLevel.SelectedItem as string;
            if (!string.IsNullOrWhiteSpace(levelText) && levelText != "All Levels" &&
                int.TryParse(levelText, out int level))
            {
                items = items.Where(item => item.ApprovalLevel == level);
            }

            string search = txtSearch.Text.Trim();
            if (search.Length > 0)
            {
                items = items.Where(item =>
                    item.ApplicationId.ToString().IndexOf(
                        search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    Contains(item.CustomerName, search) ||
                    Contains(item.LoanProductName, search) ||
                    Contains(item.Decision, search) ||
                    Contains(item.ApproverName, search));
            }

            return items.ToList();
        }

        private void UpdateSelectionState()
        {
            if (_isBinding)
                return;

            object selectedItem = dgvApplications.CurrentRow == null
                ? null
                : dgvApplications.CurrentRow.DataBoundItem;

            btnClearSelection.Enabled = selectedItem != null;
            btnReviewApplication.Enabled =
                _activeTab == ApprovalTab.DecisionHistory
                    ? selectedItem is LoanApprovalHistoryItem
                    : selectedItem is LoanApprovalQueueItem;

            LoanApprovalQueueItem queueItem = selectedItem as LoanApprovalQueueItem;
            LoanApprovalHistoryItem historyItem = selectedItem as LoanApprovalHistoryItem;

            if (queueItem != null)
            {
                lblSelectedApplication.Values.Text =
                    "Application #" + queueItem.ApplicationId + " · " +
                    queueItem.CustomerName + " · Under Review";
            }
            else if (historyItem != null)
            {
                lblSelectedApplication.Values.Text =
                    "Application #" + historyItem.ApplicationId + " · " +
                    historyItem.Decision + " · Level " + historyItem.ApprovalLevel;
            }
            else
            {
                lblSelectedApplication.Values.Text =
                    _activeTab == ApprovalTab.DecisionHistory
                        ? "Approval decision history is read-only."
                        : "Select an application to review.";
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshApprovalData();
        }

        private void btnClearSelection_Click(object sender, EventArgs e)
        {
            dgvApplications.ClearSelection();
            dgvApplications.CurrentCell = null;
            UpdateSelectionState();
        }

        private void btnReviewApplication_Click(object sender, EventArgs e)
        {
            OpenSelectedApplication();
        }

        private void OpenSelectedApplication()
        {
            if (_activeTab == ApprovalTab.DecisionHistory)
            {
                LoanApprovalHistoryItem historyItem =
                    dgvApplications.CurrentRow == null
                        ? null
                        : dgvApplications.CurrentRow.DataBoundItem
                            as LoanApprovalHistoryItem;

                if (historyItem == null)
                    return;

                try
                {
                    using (ApprovalDecisionDetailsForm detailsForm =
                        new ApprovalDecisionDetailsForm(
                            historyItem,
                            _loanApplicationManager,
                            _decisionManager,
                            _conditionManager))
                    {
                        IWin32Window owner = FindForm();
                        if (owner == null)
                            detailsForm.ShowDialog();
                        else
                            detailsForm.ShowDialog(owner);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Unable to open the selected decision details: " +
                        ex.Message,
                        "Decision Details Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }

                return;
            }

            LoanApprovalQueueItem item = dgvApplications.CurrentRow == null
                ? null
                : dgvApplications.CurrentRow.DataBoundItem as LoanApprovalQueueItem;

            if (item == null)
                return;

            try
            {
                LoanApplication application =
                    _loanApplicationManager.GetById(item.ApplicationId);

                if (application == null)
                {
                    MessageBox.Show(
                        "The selected loan application could not be found.",
                        "Application Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    RefreshApprovalData();
                    return;
                }

                Form reviewForm = _activeTab == ApprovalTab.ConditionalApprovals
                    ? (Form)new NewManagementApprovalConditionForm(
                        application,
                        _loanApplicationManager,
                        _loanApprovalManager,
                        _conditionManager,
                        _decisionManager,
                        _userManager)
                    : new ReviewLoanApplicationForm(
                        application,
                        item,
                        _loanApprovalManager,
                        _userManager,
                        _evaluationManager,
                        _documentManager);

                using (reviewForm)
                {
                    IWin32Window owner = FindForm();
                    DialogResult result = owner == null
                        ? reviewForm.ShowDialog()
                        : reviewForm.ShowDialog(owner);

                    if (result == DialogResult.OK)
                    {
                        RefreshApprovalData();
                        LoanApprovalQueueItem refreshedItem =
                            _approvalQueue.FirstOrDefault(
                                queued => queued.ApplicationId == item.ApplicationId);
                        SelectTab(refreshedItem != null &&
                                  refreshedItem.IsConditionalApproval
                            ? ApprovalTab.ConditionalApprovals
                            : ApprovalTab.AwaitingApproval);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to open the selected application: " + ex.Message,
                    "Review Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private static bool Contains(string value, string search)
        {
            return !string.IsNullOrEmpty(value) &&
                value.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}

using Krypton.Toolkit;
using LendingSystem.Models;
using LendingSystem.Theme;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace LendingSystem.Forms.LoanApplications.Views
{
    public sealed class ApplicationHistoryActivity
    {
        public string Title { get; set; }
        public DateTime? Timestamp { get; set; }
        public string PerformedBy { get; set; }
        public string Icon { get; set; }
        public Color AccentColor { get; set; }
    }

    public partial class ApprovalHistoryView : UserControl
    {
        private static readonly CultureInfo PesoCulture =
            CultureInfo.GetCultureInfo("en-PH");

        public ApprovalHistoryView()
        {
            InitializeComponent();
            btnRefresh.Enabled = true;
            btnRefresh.Click += (sender, args) => RefreshRequested?.Invoke(this, EventArgs.Empty);
            dgvApprovalHistory.SelectionChanged += dgvApprovalHistory_SelectionChanged;
            flowActivity.SizeChanged += flowActivity_SizeChanged;
        }

        public event EventHandler RefreshRequested;

        public void Display(
            IEnumerable<ApplicationHistoryActivity> activities,
            IEnumerable<LoanApprovalDecision> decisions,
            IDictionary<int, string> approverNames,
            bool activityAvailable,
            bool approvalHistoryAvailable)
        {
            DisplayActivities(activities, activityAvailable);
            DisplayDecisions(decisions, approverNames, approvalHistoryAvailable);
        }

        public void DisplayUnavailable()
        {
            Display(null, null, null, false, false);
        }

        private void DisplayActivities(
            IEnumerable<ApplicationHistoryActivity> activities,
            bool activityAvailable)
        {
            foreach (Control control in flowActivity.Controls.Cast<Control>().ToList())
            {
                if (control != lblNoActivity)
                {
                    flowActivity.Controls.Remove(control);
                    control.Dispose();
                }
            }

            List<ApplicationHistoryActivity> activityList = activities == null
                ? new List<ApplicationHistoryActivity>()
                : activities.Where(activity => activity != null)
                    .OrderByDescending(activity => activity.Timestamp.HasValue)
                    .ThenByDescending(activity => activity.Timestamp)
                    .ToList();

            if (!activityAvailable || activityList.Count == 0)
            {
                lblNoActivity.Values.Text = activityAvailable
                    ? "No application activities are recorded."
                    : "Unable to load application activity.";
                lblNoActivity.Visible = true;
                if (lblNoActivity.Parent != flowActivity)
                    flowActivity.Controls.Add(lblNoActivity);
                return;
            }

            lblNoActivity.Visible = false;
            for (int index = 0; index < activityList.Count; index++)
            {
                flowActivity.Controls.Add(CreateActivityRow(
                    activityList[index], index < activityList.Count - 1));
            }

            ResizeActivityRows();
        }

        private Control CreateActivityRow(
            ApplicationHistoryActivity activity,
            bool hasFollowingActivity)
        {
            Panel row = new Panel
            {
                Height = 72,
                Margin = new Padding(0, 0, 0, 2),
                BackColor = ThemeColors.Surface
            };

            Panel marker = new Panel
            {
                Location = new Point(8, 3),
                Size = new Size(18, 18),
                BackColor = activity.AccentColor
            };

            KryptonLabel icon = new KryptonLabel
            {
                Dock = DockStyle.Fill,
                LabelStyle = LabelStyle.BoldPanel
            };
            icon.StateCommon.ShortText.Color1 = Color.White;
            icon.Values.Text = activity.Icon ?? "•";
            marker.Controls.Add(icon);
            row.Controls.Add(marker);

            if (hasFollowingActivity)
            {
                Panel connector = new Panel
                {
                    Location = new Point(16, 21),
                    Size = new Size(2, 49),
                    BackColor = ThemeColors.Border
                };
                row.Controls.Add(connector);
            }

            KryptonLabel title = new KryptonLabel
            {
                Location = new Point(34, 0),
                Size = new Size(400, 22),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                LabelStyle = LabelStyle.BoldPanel
            };
            title.Values.Text = activity.Title ?? "Activity";

            KryptonLabel date = new KryptonLabel
            {
                Location = new Point(34, 22),
                Size = new Size(400, 20),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                LabelStyle = LabelStyle.Custom2
            };
            date.Values.Text = activity.Timestamp.HasValue
                ? activity.Timestamp.Value.ToString("MMM d, yyyy · h:mm tt", CultureInfo.InvariantCulture)
                : "Date not recorded";

            KryptonLabel performedBy = new KryptonLabel
            {
                Location = new Point(34, 44),
                Size = new Size(400, 20),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                LabelStyle = LabelStyle.Custom2
            };
            performedBy.Values.Text = activity.PerformedBy ?? "Actor not recorded";

            row.Controls.Add(title);
            row.Controls.Add(date);
            row.Controls.Add(performedBy);
            return row;
        }

        private void DisplayDecisions(
            IEnumerable<LoanApprovalDecision> decisions,
            IDictionary<int, string> approverNames,
            bool historyAvailable)
        {
            dgvApprovalHistory.Rows.Clear();
            SetDecisionDetails(null, approverNames);

            if (!historyAvailable)
            {
                lblHistorySelection.Values.Text = "Approval decision history is unavailable.";
                return;
            }

            foreach (LoanApprovalDecision decision in decisions ?? Enumerable.Empty<LoanApprovalDecision>())
            {
                int rowIndex = dgvApprovalHistory.Rows.Add(
                    decision.ApprovalLevel,
                    decision.Decision,
                    decision.ApprovedAmount.HasValue
                        ? (object)decision.ApprovedAmount.Value
                        : null,
                    GetApproverName(approverNames, decision.ApproverId),
                    decision.DecidedAt);
                dgvApprovalHistory.Rows[rowIndex].Tag = decision;
            }

            lblHistorySelection.Values.Text = dgvApprovalHistory.Rows.Count == 0
                ? "No approval decisions are recorded for this application."
                : "Select a decision to view its complete details.";
            dgvApprovalHistory.ClearSelection();
            dgvApprovalHistory.CurrentCell = null;
        }

        private void dgvApprovalHistory_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvApprovalHistory.CurrentRow == null)
                return;

            LoanApprovalDecision decision =
                dgvApprovalHistory.CurrentRow.Tag as LoanApprovalDecision;
            if (decision == null)
                return;

            SetDecisionDetails(decision, _lastApproverNames);
        }

        private IDictionary<int, string> _lastApproverNames;

        private void SetDecisionDetails(
            LoanApprovalDecision decision,
            IDictionary<int, string> approverNames)
        {
            _lastApproverNames = approverNames;
            if (decision == null)
            {
                lblDecision.Values.Text = "—";
                lblDecision.StateCommon.ShortText.Color1 = ThemeColors.TextPrimary;
                lblApprovedAmount.Values.Text = "—";
                lblApprover.Values.Text = "—";
                lblDecisionDate.Values.Text = "—";
                txtDecisionRemarks.Text = "Select a decision to view its remarks.";
                return;
            }

            lblDecision.Values.Text = decision.Decision ?? "—";
            lblDecision.StateCommon.ShortText.Color1 = GetDecisionColor(decision.Decision);
            lblApprovedAmount.Values.Text = decision.ApprovedAmount.HasValue
                ? decision.ApprovedAmount.Value.ToString("C2", PesoCulture)
                : "—";
            lblApprover.Values.Text = GetApproverName(approverNames, decision.ApproverId);
            lblDecisionDate.Values.Text = decision.DecidedAt.ToString(
                "MMM d, yyyy h:mm tt", CultureInfo.InvariantCulture);
            txtDecisionRemarks.Text = string.IsNullOrWhiteSpace(decision.Remarks)
                ? "No remarks recorded."
                : decision.Remarks;
        }

        private static string GetApproverName(
            IDictionary<int, string> approverNames,
            int approverId)
        {
            string name;
            return approverNames != null && approverNames.TryGetValue(approverId, out name)
                ? name
                : "Unavailable";
        }

        private static Color GetDecisionColor(string decision)
        {
            if (string.Equals(decision, "Approved", StringComparison.Ordinal))
                return ThemeColors.Success;
            if (string.Equals(decision, "Rejected", StringComparison.Ordinal))
                return ThemeColors.Danger;
            if (string.Equals(decision, "Conditional Approval", StringComparison.Ordinal))
                return ThemeColors.Warning;
            return ThemeColors.TextPrimary;
        }

        private void flowActivity_SizeChanged(object sender, EventArgs e)
        {
            ResizeActivityRows();
        }

        private void ResizeActivityRows()
        {
            int width = Math.Max(
                200,
                flowActivity.ClientSize.Width - flowActivity.Padding.Horizontal - 8);

            foreach (Control control in flowActivity.Controls)
            {
                if (control != lblNoActivity)
                    control.Width = width;
            }
        }
    }
}

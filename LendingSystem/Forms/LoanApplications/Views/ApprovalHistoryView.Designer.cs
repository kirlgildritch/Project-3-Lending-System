
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;
using LendingSystem.Controls;
using LendingSystem.Theme;

namespace LendingSystem.Forms.LoanApplications.Views
{
    partial class ApprovalHistoryView
    {
        private IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.panelBackground = new Panel();
            this.tableMain = new KryptonTableLayoutPanel();

            // Application activity
            this.tableActivity = new TableLayoutPanel();
            this.tableActivityHeader =
                new TableLayoutPanel();

            this.lblActivityTitle = new KryptonLabel();
            this.lblActivityDescription = new KryptonLabel();
            this.btnRefresh = new KryptonButton();

            this.flowActivity = new FlowLayoutPanel();
            this.lblNoActivity = new KryptonLabel();

            // Approval decision history
            this.tableHistory = new TableLayoutPanel();

            this.lblHistoryTitle = new KryptonLabel();
            this.lblHistoryDescription = new KryptonLabel();

            this.dgvApprovalHistory =
                new KryptonDataGridView();

            this.colApprovalLevel =
                new KryptonDataGridViewTextBoxColumn();

            this.colDecision =
                new KryptonDataGridViewTextBoxColumn();

            this.colApprovedAmount =
                new KryptonDataGridViewTextBoxColumn();

            this.colApprover =
                new KryptonDataGridViewTextBoxColumn();

            this.colDecisionDate =
                new KryptonDataGridViewTextBoxColumn();

            this.lblHistorySelection = new KryptonLabel();

            // Decision details
            this.tableDecisionDetails =
                new TableLayoutPanel();

            this.lblDecisionDetailsTitle =
                new KryptonLabel();

            this.lblDecisionTitle = new KryptonLabel();
            this.lblApprovedAmountTitle = new KryptonLabel();
            this.lblApproverTitle = new KryptonLabel();
            this.lblDecisionDateTitle = new KryptonLabel();

            this.lblDecision = new KryptonLabel();
            this.lblApprovedAmount = new KryptonLabel();
            this.lblApprover = new KryptonLabel();
            this.lblDecisionDate = new KryptonLabel();

            this.lblRemarksTitle = new KryptonLabel();
            this.txtDecisionRemarks = new AppTextBox();

            this.lblReadOnlyNotice = new KryptonLabel();

            ((ISupportInitialize)
                (this.dgvApprovalHistory)).BeginInit();

            this.panelBackground.SuspendLayout();
            this.tableMain.SuspendLayout();
            this.tableActivity.SuspendLayout();
            this.tableActivityHeader.SuspendLayout();
            this.flowActivity.SuspendLayout();
            this.tableHistory.SuspendLayout();
            this.tableDecisionDetails.SuspendLayout();

            this.SuspendLayout();

            //
            // panelBackground
            //
            this.panelBackground.AutoScroll = true;
            this.panelBackground.BackColor =
                ThemeColors.Background;

            this.panelBackground.Dock = DockStyle.Fill;

            this.panelBackground.Padding =
                new Padding(4, 12, 4, 12);

            this.panelBackground.Name = "panelBackground";

            this.panelBackground.Controls.Add(
                this.tableMain);

            //
            // tableMain
            //
            this.tableMain.ColumnCount = 1;

            this.tableMain.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.tableMain.RowCount = 4;

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 340F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 300F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 310F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 32F));

            this.tableMain.Dock = DockStyle.Top;
            this.tableMain.Height = 982;
            this.tableMain.Margin = new Padding(0);
            this.tableMain.Name = "tableMain";

            this.tableMain.Controls.Add(
                this.tableActivity, 0, 0);

            this.tableMain.Controls.Add(
                this.tableHistory, 0, 1);

            this.tableMain.Controls.Add(
                this.tableDecisionDetails, 0, 2);

            this.tableMain.Controls.Add(
                this.lblReadOnlyNotice, 0, 3);

            //
            // tableActivity
            //
            this.tableActivity.BackColor =
                ThemeColors.Surface;

            this.tableActivity.ColumnCount = 1;

            this.tableActivity.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.tableActivity.RowCount = 2;

            this.tableActivity.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 66F));

            this.tableActivity.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableActivity.Dock = DockStyle.Fill;

            this.tableActivity.Padding =
                new Padding(16, 12, 16, 12);

            this.tableActivity.Margin =
                new Padding(0, 0, 0, 12);

            this.tableActivity.Name = "tableActivity";

            this.tableActivity.Controls.Add(
                this.tableActivityHeader, 0, 0);

            this.tableActivity.Controls.Add(
                this.flowActivity, 0, 1);

            //
            // tableActivityHeader
            //
            this.tableActivityHeader.ColumnCount = 2;

            this.tableActivityHeader.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.tableActivityHeader.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 120F));

            this.tableActivityHeader.RowCount = 2;

            this.tableActivityHeader.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 32F));

            this.tableActivityHeader.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableActivityHeader.Dock = DockStyle.Fill;
            this.tableActivityHeader.Margin = new Padding(0);

            this.tableActivityHeader.Name =
                "tableActivityHeader";

            this.tableActivityHeader.Controls.Add(
                this.lblActivityTitle, 0, 0);

            this.tableActivityHeader.Controls.Add(
                this.lblActivityDescription, 0, 1);

            this.tableActivityHeader.Controls.Add(
                this.btnRefresh, 1, 0);

            this.tableActivityHeader.SetRowSpan(
                this.btnRefresh, 2);

            //
            // lblActivityTitle
            //
            this.lblActivityTitle.LabelStyle =
                LabelStyle.Custom1;

            this.lblActivityTitle.Dock = DockStyle.Fill;
            this.lblActivityTitle.Name = "lblActivityTitle";

            this.lblActivityTitle.Values.Text =
                "Application activity";

            //
            // lblActivityDescription
            //
            this.lblActivityDescription.LabelStyle =
                LabelStyle.Custom2;

            this.lblActivityDescription.Dock =
                DockStyle.Fill;

            this.lblActivityDescription.Name =
                "lblActivityDescription";

            this.lblActivityDescription.Values.Text =
                "Recorded application milestones and saved approval decisions.";

            //
            // btnRefresh
            //
            this.btnRefresh.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.btnRefresh.ButtonStyle =
                ButtonStyle.Alternate;

            this.btnRefresh.Size = new Size(114, 36);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Values.Text = "Refresh";
            this.btnRefresh.Enabled = false;
            this.btnRefresh.TabIndex = 0;

            //
            // flowActivity
            //
            this.flowActivity.AutoScroll = true;

            this.flowActivity.BackColor =
                ThemeColors.Surface;

            this.flowActivity.Dock = DockStyle.Fill;

            this.flowActivity.FlowDirection =
                FlowDirection.TopDown;

            this.flowActivity.WrapContents = false;

            this.flowActivity.Padding =
                new Padding(4, 8, 4, 8);

            this.flowActivity.Margin = new Padding(0);
            this.flowActivity.Name = "flowActivity";

            this.flowActivity.Controls.Add(
                this.lblNoActivity);

            //
            // lblNoActivity
            //
            this.lblNoActivity.LabelStyle =
                LabelStyle.Custom2;

            this.lblNoActivity.AutoSize = true;

            this.lblNoActivity.Margin =
                new Padding(8, 12, 8, 12);

            this.lblNoActivity.Name = "lblNoActivity";

            this.lblNoActivity.Values.Text =
                "No application activities loaded.";

            //
            // tableHistory
            //
            this.tableHistory.BackColor =
                ThemeColors.Surface;

            this.tableHistory.ColumnCount = 1;

            this.tableHistory.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.tableHistory.RowCount = 4;

            this.tableHistory.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 34F));

            this.tableHistory.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 28F));

            this.tableHistory.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableHistory.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 28F));

            this.tableHistory.Dock = DockStyle.Fill;

            this.tableHistory.Padding =
                new Padding(16, 12, 16, 12);

            this.tableHistory.Margin =
                new Padding(0, 0, 0, 12);

            this.tableHistory.Name = "tableHistory";

            this.tableHistory.Controls.Add(
                this.lblHistoryTitle, 0, 0);

            this.tableHistory.Controls.Add(
                this.lblHistoryDescription, 0, 1);

            this.tableHistory.Controls.Add(
                this.dgvApprovalHistory, 0, 2);

            this.tableHistory.Controls.Add(
                this.lblHistorySelection, 0, 3);

            //
            // lblHistoryTitle
            //
            this.lblHistoryTitle.LabelStyle =
                LabelStyle.Custom1;

            this.lblHistoryTitle.Dock = DockStyle.Fill;
            this.lblHistoryTitle.Name = "lblHistoryTitle";

            this.lblHistoryTitle.Values.Text =
                "Approval decision history";

            //
            // lblHistoryDescription
            //
            this.lblHistoryDescription.LabelStyle =
                LabelStyle.Custom2;

            this.lblHistoryDescription.Dock =
                DockStyle.Fill;

            this.lblHistoryDescription.Name =
                "lblHistoryDescription";

            this.lblHistoryDescription.Values.Text =
                "Review decisions made at each approval level.";

            //
            // dgvApprovalHistory
            //
            this.dgvApprovalHistory.AllowUserToAddRows =
                false;

            this.dgvApprovalHistory.AllowUserToDeleteRows =
                false;

            this.dgvApprovalHistory.AllowUserToResizeRows =
                false;

            this.dgvApprovalHistory.AllowUserToResizeColumns =
                false;

            this.dgvApprovalHistory.AutoGenerateColumns =
                false;

            this.dgvApprovalHistory.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            this.dgvApprovalHistory.BorderStyle =
                BorderStyle.None;

            this.dgvApprovalHistory.Dock = DockStyle.Fill;
            this.dgvApprovalHistory.MultiSelect = false;
            this.dgvApprovalHistory.ReadOnly = true;

            this.dgvApprovalHistory.RowHeadersVisible =
                false;

            this.dgvApprovalHistory.RowTemplate.Height =
                36;

            this.dgvApprovalHistory.ColumnHeadersHeight =
                36;

            this.dgvApprovalHistory.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            this.dgvApprovalHistory.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            this.dgvApprovalHistory.Margin =
                new Padding(3, 8, 3, 3);

            this.dgvApprovalHistory.Name =
                "dgvApprovalHistory";

            this.dgvApprovalHistory.TabIndex = 1;

            this.dgvApprovalHistory.Columns.AddRange(
                new DataGridViewColumn[]
                {
                    this.colApprovalLevel,
                    this.colDecision,
                    this.colApprovedAmount,
                    this.colApprover,
                    this.colDecisionDate
                });

            //
            // colApprovalLevel
            //
            this.colApprovalLevel.HeaderText = "Level";
            this.colApprovalLevel.Name = "colApprovalLevel";
            this.colApprovalLevel.FillWeight = 10F;
            this.colApprovalLevel.MinimumWidth = 65;
            this.colApprovalLevel.ReadOnly = true;

            //
            // colDecision
            //
            this.colDecision.HeaderText = "Decision";
            this.colDecision.Name = "colDecision";
            this.colDecision.FillWeight = 25F;
            this.colDecision.MinimumWidth = 110;
            this.colDecision.ReadOnly = true;

            //
            // colApprovedAmount
            //
            this.colApprovedAmount.HeaderText = "Amount";
            this.colApprovedAmount.Name = "colApprovedAmount";
            this.colApprovedAmount.FillWeight = 20F;
            this.colApprovedAmount.MinimumWidth = 110;
            this.colApprovedAmount.ReadOnly = true;

            this.colApprovedAmount.DefaultCellStyle.Format =
                "\"₱\"#,##0.00";

            this.colApprovedAmount.DefaultCellStyle.NullValue =
                "—";

            this.colApprovedAmount.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            //
            // colApprover
            //
            this.colApprover.HeaderText = "Approver";
            this.colApprover.Name = "colApprover";
            this.colApprover.FillWeight = 23F;
            this.colApprover.MinimumWidth = 110;
            this.colApprover.ReadOnly = true;

            //
            // colDecisionDate
            //
            this.colDecisionDate.HeaderText = "Decision date";
            this.colDecisionDate.Name = "colDecisionDate";
            this.colDecisionDate.FillWeight = 22F;
            this.colDecisionDate.MinimumWidth = 130;
            this.colDecisionDate.ReadOnly = true;

            this.colDecisionDate.DefaultCellStyle.Format =
                "MMM dd, yyyy";

            this.colDecisionDate.DefaultCellStyle.NullValue =
                "—";

            //
            // lblHistorySelection
            //
            this.lblHistorySelection.LabelStyle =
                LabelStyle.Custom2;

            this.lblHistorySelection.Dock = DockStyle.Fill;

            this.lblHistorySelection.Name =
                "lblHistorySelection";

            this.lblHistorySelection.Values.Text =
                "Select a decision to view its complete details.";

            //
            // tableDecisionDetails
            //
            this.tableDecisionDetails.BackColor =
                ThemeColors.Surface;

            this.tableDecisionDetails.ColumnCount = 2;

            this.tableDecisionDetails.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            this.tableDecisionDetails.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            this.tableDecisionDetails.RowCount = 7;

            this.tableDecisionDetails.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 36F));

            this.tableDecisionDetails.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F));

            this.tableDecisionDetails.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 36F));

            this.tableDecisionDetails.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F));

            this.tableDecisionDetails.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 36F));

            this.tableDecisionDetails.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 28F));

            this.tableDecisionDetails.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableDecisionDetails.Dock = DockStyle.Fill;

            this.tableDecisionDetails.Padding =
                new Padding(16, 12, 16, 12);

            this.tableDecisionDetails.Margin =
                new Padding(0, 0, 0, 12);

            this.tableDecisionDetails.Name =
                "tableDecisionDetails";

            //
            // lblDecisionDetailsTitle
            //
            this.lblDecisionDetailsTitle.LabelStyle =
                LabelStyle.Custom1;

            this.lblDecisionDetailsTitle.Dock =
                DockStyle.Fill;

            this.lblDecisionDetailsTitle.Name =
                "lblDecisionDetailsTitle";

            this.lblDecisionDetailsTitle.Values.Text =
                "Decision details";

            //
            // Decision
            //
            this.lblDecisionTitle.LabelStyle =
                LabelStyle.Custom2;

            this.lblDecisionTitle.Dock = DockStyle.Fill;
            this.lblDecisionTitle.Name = "lblDecisionTitle";
            this.lblDecisionTitle.Values.Text = "Decision";

            this.lblDecision.Dock = DockStyle.Fill;
            this.lblDecision.Name = "lblDecision";
            this.lblDecision.Values.Text = "—";

            //
            // Approved amount
            //
            this.lblApprovedAmountTitle.LabelStyle =
                LabelStyle.Custom2;

            this.lblApprovedAmountTitle.Dock =
                DockStyle.Fill;

            this.lblApprovedAmountTitle.Name =
                "lblApprovedAmountTitle";

            this.lblApprovedAmountTitle.Values.Text =
                "Approved amount";

            this.lblApprovedAmount.Dock = DockStyle.Fill;

            this.lblApprovedAmount.Name =
                "lblApprovedAmount";

            this.lblApprovedAmount.Values.Text = "—";

            //
            // Approver
            //
            this.lblApproverTitle.LabelStyle =
                LabelStyle.Custom2;

            this.lblApproverTitle.Dock = DockStyle.Fill;
            this.lblApproverTitle.Name = "lblApproverTitle";
            this.lblApproverTitle.Values.Text = "Approver";

            this.lblApprover.Dock = DockStyle.Fill;
            this.lblApprover.Name = "lblApprover";
            this.lblApprover.Values.Text = "—";

            //
            // Decision date
            //
            this.lblDecisionDateTitle.LabelStyle =
                LabelStyle.Custom2;

            this.lblDecisionDateTitle.Dock =
                DockStyle.Fill;

            this.lblDecisionDateTitle.Name =
                "lblDecisionDateTitle";

            this.lblDecisionDateTitle.Values.Text =
                "Decision date";

            this.lblDecisionDate.Dock = DockStyle.Fill;
            this.lblDecisionDate.Name = "lblDecisionDate";
            this.lblDecisionDate.Values.Text = "—";

            //
            // lblRemarksTitle
            //
            this.lblRemarksTitle.LabelStyle =
                LabelStyle.Custom2;

            this.lblRemarksTitle.Dock = DockStyle.Fill;
            this.lblRemarksTitle.Name = "lblRemarksTitle";

            this.lblRemarksTitle.Values.Text =
                "Decision remarks";

            //
            // txtDecisionRemarks
            //
            this.txtDecisionRemarks.Dock = DockStyle.Fill;
            this.txtDecisionRemarks.Multiline = true;
            this.txtDecisionRemarks.ReadOnly = true;

            this.txtDecisionRemarks.InputControlStyle =
                InputControlStyle.Custom1;

            this.txtDecisionRemarks.ScrollBars =
                ScrollBars.Vertical;

            this.txtDecisionRemarks.Margin =
                new Padding(3);

            this.txtDecisionRemarks.Name =
                "txtDecisionRemarks";

            this.txtDecisionRemarks.Text =
                "No decision selected.";

            this.txtDecisionRemarks.TabStop = false;

            //
            // Add decision detail controls
            //
            this.tableDecisionDetails.Controls.Add(
                this.lblDecisionDetailsTitle, 0, 0);

            this.tableDecisionDetails.SetColumnSpan(
                this.lblDecisionDetailsTitle, 2);

            this.tableDecisionDetails.Controls.Add(
                this.lblDecisionTitle, 0, 1);

            this.tableDecisionDetails.Controls.Add(
                this.lblDecision, 0, 2);

            this.tableDecisionDetails.Controls.Add(
                this.lblApprovedAmountTitle, 1, 1);

            this.tableDecisionDetails.Controls.Add(
                this.lblApprovedAmount, 1, 2);

            this.tableDecisionDetails.Controls.Add(
                this.lblApproverTitle, 0, 3);

            this.tableDecisionDetails.Controls.Add(
                this.lblApprover, 0, 4);

            this.tableDecisionDetails.Controls.Add(
                this.lblDecisionDateTitle, 1, 3);

            this.tableDecisionDetails.Controls.Add(
                this.lblDecisionDate, 1, 4);

            this.tableDecisionDetails.Controls.Add(
                this.lblRemarksTitle, 0, 5);

            this.tableDecisionDetails.SetColumnSpan(
                this.lblRemarksTitle, 2);

            this.tableDecisionDetails.Controls.Add(
                this.txtDecisionRemarks, 0, 6);

            this.tableDecisionDetails.SetColumnSpan(
                this.txtDecisionRemarks, 2);

            //
            // lblReadOnlyNotice
            //
            this.lblReadOnlyNotice.LabelStyle =
                LabelStyle.Custom2;

            this.lblReadOnlyNotice.Dock = DockStyle.Fill;

            this.lblReadOnlyNotice.Margin =
                new Padding(4, 0, 4, 0);

            this.lblReadOnlyNotice.Name =
                "lblReadOnlyNotice";

            this.lblReadOnlyNotice.Values.Text =
                "Document review timestamps are not recorded; see Documents for current status.";

            //
            // ApprovalHistoryView
            //
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;

            this.BackColor = ThemeColors.Background;
            this.Font = new Font("Segoe UI", 9.75F);

            this.Controls.Add(this.panelBackground);

            this.Name = "ApprovalHistoryView";
            this.Size = new Size(1050, 640);

            ((ISupportInitialize)
                (this.dgvApprovalHistory)).EndInit();

            this.flowActivity.ResumeLayout(false);
            this.flowActivity.PerformLayout();

            this.tableActivityHeader.ResumeLayout(false);
            this.tableActivityHeader.PerformLayout();

            this.tableActivity.ResumeLayout(false);

            this.tableHistory.ResumeLayout(false);
            this.tableHistory.PerformLayout();

            this.tableDecisionDetails.ResumeLayout(false);
            this.tableDecisionDetails.PerformLayout();

            this.tableMain.ResumeLayout(false);
            this.panelBackground.ResumeLayout(false);

            this.ResumeLayout(false);
        }

        #endregion

        private Panel panelBackground;
        private KryptonTableLayoutPanel tableMain;

        // Application activity
        private TableLayoutPanel tableActivity;
        private TableLayoutPanel tableActivityHeader;

        private KryptonLabel lblActivityTitle;
        private KryptonLabel lblActivityDescription;

        private KryptonButton btnRefresh;

        private FlowLayoutPanel flowActivity;
        private KryptonLabel lblNoActivity;

        // Approval decision history
        private TableLayoutPanel tableHistory;

        private KryptonLabel lblHistoryTitle;
        private KryptonLabel lblHistoryDescription;

        private KryptonDataGridView dgvApprovalHistory;

        private KryptonDataGridViewTextBoxColumn colApprovalLevel;
        private KryptonDataGridViewTextBoxColumn colDecision;
        private KryptonDataGridViewTextBoxColumn colApprovedAmount;
        private KryptonDataGridViewTextBoxColumn colApprover;
        private KryptonDataGridViewTextBoxColumn colDecisionDate;

        private KryptonLabel lblHistorySelection;

        // Decision details
        private TableLayoutPanel tableDecisionDetails;

        private KryptonLabel lblDecisionDetailsTitle;

        private KryptonLabel lblDecisionTitle;
        private KryptonLabel lblApprovedAmountTitle;
        private KryptonLabel lblApproverTitle;
        private KryptonLabel lblDecisionDateTitle;

        private KryptonLabel lblDecision;
        private KryptonLabel lblApprovedAmount;
        private KryptonLabel lblApprover;
        private KryptonLabel lblDecisionDate;

        private KryptonLabel lblRemarksTitle;
        private AppTextBox txtDecisionRemarks;

        private KryptonLabel lblReadOnlyNotice;
    }
}

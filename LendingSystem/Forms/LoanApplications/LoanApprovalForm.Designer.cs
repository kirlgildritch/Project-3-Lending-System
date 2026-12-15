
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;
using LendingSystem.Controls;
using LendingSystem.Theme;

namespace LendingSystem.Forms
{
    partial class LoanApprovalForm
    {
        private IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelBackground = new KryptonPanel();
            this.tableMain = new KryptonTableLayoutPanel();

            // Header
            this.tableHeader = new KryptonTableLayoutPanel();
            this.lblDescription = new KryptonLabel();

            // Summary
            this.tableSummary = new KryptonTableLayoutPanel();

            this.cardAwaitingApproval = new KryptonPanel();
            this.cardRecommended = new KryptonPanel();
            this.cardConditional = new KryptonPanel();
            this.cardApprovedToday = new KryptonPanel();

            this.lblAwaitingApprovalTitle = new KryptonLabel();
            this.lblRecommendedTitle = new KryptonLabel();
            this.lblConditionalTitle = new KryptonLabel();
            this.lblApprovedTodayTitle = new KryptonLabel();

            this.lblAwaitingApprovalCount = new KryptonLabel();
            this.lblRecommendedCount = new KryptonLabel();
            this.lblConditionalCount = new KryptonLabel();
            this.lblApprovedTodayCount = new KryptonLabel();

            // Navigation tabs
            this.tableTabs = new KryptonTableLayoutPanel();

            this.btnAwaitingApprovalTab = new KryptonCheckButton();
            this.btnConditionalApprovalsTab = new KryptonCheckButton();
            this.btnDecisionHistoryTab = new KryptonCheckButton();

            // Records
            this.panelRecords = new KryptonPanel();
            this.tableRecords = new KryptonTableLayoutPanel();

            // Filters
            this.tableFilters = new KryptonTableLayoutPanel();
            this.lblSearch = new KryptonLabel();
            this.txtSearch = new AppTextBox();

            this.lblApprovalLevel = new KryptonLabel();
            this.cmbApprovalLevel = new AppComboBox();

            this.btnRefresh = new KryptonButton();

            // Applications grid
            this.dgvApplications = new KryptonDataGridView();

            this.colApplicationId =
                new KryptonDataGridViewTextBoxColumn();

            this.colCustomerName =
                new KryptonDataGridViewTextBoxColumn();

            this.colLoanProduct =
                new KryptonDataGridViewTextBoxColumn();

            this.colRequestedAmount =
                new KryptonDataGridViewTextBoxColumn();

            this.colEvaluationResult =
                new KryptonDataGridViewTextBoxColumn();

            this.colApprovalLevel =
                new KryptonDataGridViewTextBoxColumn();

            this.colApplicationStatus =
                new KryptonDataGridViewTextBoxColumn();

            this.lblRecordCount = new KryptonLabel();

            // Footer actions
            this.tableActions = new KryptonTableLayoutPanel();

            this.lblSelectedApplication = new KryptonLabel();
            this.btnClearSelection = new KryptonButton();
            this.btnReviewApplication = new KryptonButton();

            ((ISupportInitialize)this.panelBackground).BeginInit();
            ((ISupportInitialize)this.cardAwaitingApproval).BeginInit();
            ((ISupportInitialize)this.cardRecommended).BeginInit();
            ((ISupportInitialize)this.cardConditional).BeginInit();
            ((ISupportInitialize)this.cardApprovedToday).BeginInit();
            ((ISupportInitialize)this.panelRecords).BeginInit();
            ((ISupportInitialize)this.cmbApprovalLevel).BeginInit();
            ((ISupportInitialize)this.dgvApplications).BeginInit();

            this.panelBackground.SuspendLayout();
            this.tableMain.SuspendLayout();
            this.tableHeader.SuspendLayout();
            this.tableSummary.SuspendLayout();

            this.cardAwaitingApproval.SuspendLayout();
            this.cardRecommended.SuspendLayout();
            this.cardConditional.SuspendLayout();
            this.cardApprovedToday.SuspendLayout();

            this.tableTabs.SuspendLayout();
            this.panelRecords.SuspendLayout();
            this.tableRecords.SuspendLayout();
            this.tableFilters.SuspendLayout();
            this.tableActions.SuspendLayout();

            this.SuspendLayout();

            //
            // panelBackground
            //
            this.panelBackground.Dock = DockStyle.Fill;

            this.panelBackground.PanelBackStyle =
                PaletteBackStyle.PanelClient;

            this.panelBackground.Padding = new Padding(24);
            this.panelBackground.Name = "panelBackground";

            this.panelBackground.Controls.Add(this.tableMain);

            //
            // tableMain
            //
            this.tableMain.ColumnCount = 1;

            this.tableMain.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.tableMain.RowCount = 4;

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 40F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 112F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 58F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableMain.Dock = DockStyle.Fill;
            this.tableMain.Margin = new Padding(0);
            this.tableMain.Name = "tableMain";

            this.tableMain.Controls.Add(
                this.tableHeader, 0, 0);

            this.tableMain.Controls.Add(
                this.tableSummary, 0, 1);

            this.tableMain.Controls.Add(
                this.tableTabs, 0, 2);

            this.tableMain.Controls.Add(
                this.panelRecords, 0, 3);

            //
            // tableHeader
            //
            this.tableHeader.ColumnCount = 1;

            this.tableHeader.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.tableHeader.RowCount = 1;

            this.tableHeader.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableHeader.Dock = DockStyle.Fill;
            this.tableHeader.Margin = new Padding(0);
            this.tableHeader.Name = "tableHeader";
            this.tableHeader.Controls.Add(this.lblDescription, 0, 0);

            //

            //
            // lblDescription
            //
            this.lblDescription.Anchor = AnchorStyles.Left;

            this.lblDescription.LabelStyle =
                LabelStyle.Custom2;

            this.lblDescription.Name = "lblDescription";

            this.lblDescription.Values.Text =
                "Review loan applications and manage approval decisions.";

            //
            // tableSummary
            //
            this.tableSummary.ColumnCount = 4;

            this.tableSummary.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 25F));

            this.tableSummary.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 25F));

            this.tableSummary.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 25F));

            this.tableSummary.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 25F));

            this.tableSummary.RowCount = 1;

            this.tableSummary.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableSummary.Dock = DockStyle.Fill;
            this.tableSummary.Margin = new Padding(0, 0, 0, 12);
            this.tableSummary.Name = "tableSummary";

            this.tableSummary.Controls.Add(
                this.cardAwaitingApproval, 0, 0);

            this.tableSummary.Controls.Add(
                this.cardRecommended, 1, 0);

            this.tableSummary.Controls.Add(
                this.cardConditional, 2, 0);

            this.tableSummary.Controls.Add(
                this.cardApprovedToday, 3, 0);

            //
            // cardAwaitingApproval
            //
            this.cardAwaitingApproval.Dock = DockStyle.Fill;

            this.cardAwaitingApproval.PanelBackStyle =
                PaletteBackStyle.PanelAlternate;

            this.cardAwaitingApproval.Margin =
                new Padding(0, 0, 8, 0);

            this.cardAwaitingApproval.Name =
                "cardAwaitingApproval";

            this.cardAwaitingApproval.Controls.Add(
                this.lblAwaitingApprovalTitle);

            this.cardAwaitingApproval.Controls.Add(
                this.lblAwaitingApprovalCount);

            //
            // lblAwaitingApprovalTitle
            //
            this.lblAwaitingApprovalTitle.LabelStyle =
                LabelStyle.Custom2;

            this.lblAwaitingApprovalTitle.Location =
                new Point(16, 14);

            this.lblAwaitingApprovalTitle.Name =
                "lblAwaitingApprovalTitle";

            this.lblAwaitingApprovalTitle.Values.Text =
                "Awaiting approval";

            //
            // lblAwaitingApprovalCount
            //
            this.lblAwaitingApprovalCount.LabelStyle =
                LabelStyle.BoldPanel;

            this.lblAwaitingApprovalCount.StateCommon
                .ShortText.Color1 = ThemeColors.Warning;

            this.lblAwaitingApprovalCount.Location =
                new Point(16, 42);

            this.lblAwaitingApprovalCount.Name =
                "lblAwaitingApprovalCount";

            this.lblAwaitingApprovalCount.Values.Text = "—";

            //
            // cardRecommended
            //
            this.cardRecommended.Dock = DockStyle.Fill;

            this.cardRecommended.PanelBackStyle =
                PaletteBackStyle.PanelAlternate;

            this.cardRecommended.Margin =
                new Padding(4, 0, 4, 0);

            this.cardRecommended.Name = "cardRecommended";

            this.cardRecommended.Controls.Add(
                this.lblRecommendedTitle);

            this.cardRecommended.Controls.Add(
                this.lblRecommendedCount);

            //
            // lblRecommendedTitle
            //
            this.lblRecommendedTitle.LabelStyle =
                LabelStyle.Custom2;

            this.lblRecommendedTitle.Location =
                new Point(16, 14);

            this.lblRecommendedTitle.Name =
                "lblRecommendedTitle";

            this.lblRecommendedTitle.Values.Text =
                "Recommended";

            //
            // lblRecommendedCount
            //
            this.lblRecommendedCount.LabelStyle =
                LabelStyle.BoldPanel;

            this.lblRecommendedCount.Location =
                new Point(16, 42);

            this.lblRecommendedCount.Name =
                "lblRecommendedCount";

            this.lblRecommendedCount.Values.Text = "—";

            //
            // cardConditional
            //
            this.cardConditional.Dock = DockStyle.Fill;

            this.cardConditional.PanelBackStyle =
                PaletteBackStyle.PanelAlternate;

            this.cardConditional.Margin =
                new Padding(4, 0, 4, 0);

            this.cardConditional.Name = "cardConditional";

            this.cardConditional.Controls.Add(
                this.lblConditionalTitle);

            this.cardConditional.Controls.Add(
                this.lblConditionalCount);

            //
            // lblConditionalTitle
            //
            this.lblConditionalTitle.LabelStyle =
                LabelStyle.Custom2;

            this.lblConditionalTitle.Location =
                new Point(16, 14);

            this.lblConditionalTitle.Name =
                "lblConditionalTitle";

            this.lblConditionalTitle.Values.Text =
                "Conditional";

            //
            // lblConditionalCount
            //
            this.lblConditionalCount.LabelStyle =
                LabelStyle.BoldPanel;

            this.lblConditionalCount.StateCommon
                .ShortText.Color1 = ThemeColors.Warning;

            this.lblConditionalCount.Location =
                new Point(16, 42);

            this.lblConditionalCount.Name =
                "lblConditionalCount";

            this.lblConditionalCount.Values.Text = "—";

            //
            // cardApprovedToday
            //
            this.cardApprovedToday.Dock = DockStyle.Fill;

            this.cardApprovedToday.PanelBackStyle =
                PaletteBackStyle.PanelAlternate;

            this.cardApprovedToday.Margin =
                new Padding(8, 0, 0, 0);

            this.cardApprovedToday.Name = "cardApprovedToday";

            this.cardApprovedToday.Controls.Add(
                this.lblApprovedTodayTitle);

            this.cardApprovedToday.Controls.Add(
                this.lblApprovedTodayCount);

            //
            // lblApprovedTodayTitle
            //
            this.lblApprovedTodayTitle.LabelStyle =
                LabelStyle.Custom2;

            this.lblApprovedTodayTitle.Location =
                new Point(16, 14);

            this.lblApprovedTodayTitle.Name =
                "lblApprovedTodayTitle";

            this.lblApprovedTodayTitle.Values.Text =
                "Approved today";

            //
            // lblApprovedTodayCount
            //
            this.lblApprovedTodayCount.LabelStyle =
                LabelStyle.BoldPanel;

            this.lblApprovedTodayCount.StateCommon
                .ShortText.Color1 = ThemeColors.Success;

            this.lblApprovedTodayCount.Location =
                new Point(16, 42);

            this.lblApprovedTodayCount.Name =
                "lblApprovedTodayCount";

            this.lblApprovedTodayCount.Values.Text = "—";

            //
            // tableTabs
            //
            this.tableTabs.ColumnCount = 3;

            this.tableTabs.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 33.33F));

            this.tableTabs.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 33.33F));

            this.tableTabs.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 33.34F));

            this.tableTabs.RowCount = 1;

            this.tableTabs.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableTabs.Dock = DockStyle.Fill;
            this.tableTabs.Margin = new Padding(0, 0, 0, 12);
            this.tableTabs.Name = "tableTabs";

            this.tableTabs.Controls.Add(
                this.btnAwaitingApprovalTab, 0, 0);

            this.tableTabs.Controls.Add(
                this.btnConditionalApprovalsTab, 1, 0);

            this.tableTabs.Controls.Add(
                this.btnDecisionHistoryTab, 2, 0);

            //
            // btnAwaitingApprovalTab
            //
            this.btnAwaitingApprovalTab.Dock = DockStyle.Fill;

            this.btnAwaitingApprovalTab.ButtonStyle =
                ButtonStyle.Custom3;

            this.btnAwaitingApprovalTab.Checked = true;
            this.btnAwaitingApprovalTab.Margin = new Padding(0);

            this.btnAwaitingApprovalTab.Name =
                "btnAwaitingApprovalTab";

            this.btnAwaitingApprovalTab.Values.Text =
                "Awaiting Approval";

            this.btnAwaitingApprovalTab.TabIndex = 0;

            //
            // btnConditionalApprovalsTab
            //
            this.btnConditionalApprovalsTab.Dock =
                DockStyle.Fill;

            this.btnConditionalApprovalsTab.ButtonStyle =
                ButtonStyle.Custom3;

            this.btnConditionalApprovalsTab.Checked = false;

            this.btnConditionalApprovalsTab.Margin =
                new Padding(0);

            this.btnConditionalApprovalsTab.Name =
                "btnConditionalApprovalsTab";

            this.btnConditionalApprovalsTab.Values.Text =
                "Conditional Approvals";

            this.btnConditionalApprovalsTab.TabIndex = 1;

            //
            // btnDecisionHistoryTab
            //
            this.btnDecisionHistoryTab.Dock = DockStyle.Fill;

            this.btnDecisionHistoryTab.ButtonStyle =
                ButtonStyle.Custom3;

            this.btnDecisionHistoryTab.Checked = false;
            this.btnDecisionHistoryTab.Margin = new Padding(0);

            this.btnDecisionHistoryTab.Name =
                "btnDecisionHistoryTab";

            this.btnDecisionHistoryTab.Values.Text =
                "Decision History";

            this.btnDecisionHistoryTab.TabIndex = 2;

            //
            // panelRecords
            //
            this.panelRecords.Dock = DockStyle.Fill;

            this.panelRecords.PanelBackStyle =
                PaletteBackStyle.PanelAlternate;

            this.panelRecords.Padding = new Padding(12);
            this.panelRecords.Margin = new Padding(0);
            this.panelRecords.Name = "panelRecords";

            this.panelRecords.Controls.Add(this.tableRecords);

            //
            // tableRecords
            //
            this.tableRecords.ColumnCount = 1;

            this.tableRecords.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.tableRecords.RowCount = 4;

            this.tableRecords.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 52F));

            this.tableRecords.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableRecords.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 30F));

            this.tableRecords.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 52F));

            this.tableRecords.Dock = DockStyle.Fill;
            this.tableRecords.Margin = new Padding(0);
            this.tableRecords.Name = "tableRecords";

            this.tableRecords.Controls.Add(
                this.tableFilters, 0, 0);

            this.tableRecords.Controls.Add(
                this.dgvApplications, 0, 1);

            this.tableRecords.Controls.Add(
                this.lblRecordCount, 0, 2);

            this.tableRecords.Controls.Add(
                this.tableActions, 0, 3);

            //
            // tableFilters
            //
            this.tableFilters.ColumnCount = 5;

            this.tableFilters.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 65F));

            this.tableFilters.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.tableFilters.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 110F));

            this.tableFilters.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 170F));

            this.tableFilters.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 110F));

            this.tableFilters.RowCount = 1;

            this.tableFilters.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableFilters.Dock = DockStyle.Fill;
            this.tableFilters.Margin = new Padding(0);
            this.tableFilters.Name = "tableFilters";

            this.tableFilters.Controls.Add(
                this.lblSearch, 0, 0);

            this.tableFilters.Controls.Add(
                this.txtSearch, 1, 0);

            this.tableFilters.Controls.Add(
                this.lblApprovalLevel, 2, 0);

            this.tableFilters.Controls.Add(
                this.cmbApprovalLevel, 3, 0);

            this.tableFilters.Controls.Add(
                this.btnRefresh, 4, 0);

            //
            // lblSearch
            //
            this.lblSearch.Anchor = AnchorStyles.Left;
            this.lblSearch.LabelStyle = LabelStyle.NormalPanel;
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Values.Text = "Search";

            //
            // txtSearch
            //
            this.txtSearch.CueHint.CueHintText = "Search applications by ID or borrower...";
            this.txtSearch.CueHint.Padding = new Padding(0);
            this.txtSearch.CueHint.TextH = PaletteRelativeAlign.Near;
            this.txtSearch.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.txtSearch.InputControlStyle =
                InputControlStyle.Custom1;

            this.txtSearch.Margin = new Padding(3, 3, 12, 3);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.TabIndex = 3;

            //
            // lblApprovalLevel
            //
            this.lblApprovalLevel.Anchor = AnchorStyles.Left;

            this.lblApprovalLevel.LabelStyle =
                LabelStyle.NormalPanel;

            this.lblApprovalLevel.Name = "lblApprovalLevel";

            this.lblApprovalLevel.Values.Text =
                "Approval level";

            //
            // cmbApprovalLevel
            //
            this.cmbApprovalLevel.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.cmbApprovalLevel.InputControlStyle =
                InputControlStyle.Custom1;

            this.cmbApprovalLevel.DropDownStyle =
                ComboBoxStyle.DropDownList;

            this.cmbApprovalLevel.Margin =
                new Padding(3, 3, 8, 3);

            this.cmbApprovalLevel.Items.Add("All Levels");
            this.cmbApprovalLevel.SelectedIndex = 0;

            this.cmbApprovalLevel.Name = "cmbApprovalLevel";
            this.cmbApprovalLevel.TabIndex = 4;

            //
            // btnRefresh
            //
            this.btnRefresh.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.btnRefresh.ButtonStyle =
                ButtonStyle.Alternate;

            this.btnRefresh.Height = 38;
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Values.Text = "Refresh";
            this.btnRefresh.TabIndex = 5;

            //
            // dgvApplications
            //
            this.dgvApplications.AllowUserToAddRows = false;
            this.dgvApplications.AllowUserToDeleteRows = false;
            this.dgvApplications.AllowUserToResizeRows = false;
            this.dgvApplications.AllowUserToResizeColumns = false;

            this.dgvApplications.AutoGenerateColumns = false;

            this.dgvApplications.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            this.dgvApplications.BorderStyle =
                BorderStyle.None;

            this.dgvApplications.Dock = DockStyle.Fill;
            this.dgvApplications.MultiSelect = false;
            this.dgvApplications.ReadOnly = true;
            this.dgvApplications.RowHeadersVisible = false;

            this.dgvApplications.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            this.dgvApplications.RowTemplate.Height = 38;
            this.dgvApplications.ColumnHeadersHeight = 38;

            this.dgvApplications.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode
                    .DisableResizing;

            this.dgvApplications.Margin =
                new Padding(3, 8, 3, 3);

            this.dgvApplications.Name = "dgvApplications";
            this.dgvApplications.TabIndex = 6;

            this.dgvApplications.Columns.AddRange(
                new DataGridViewColumn[]
                {
                    this.colApplicationId,
                    this.colCustomerName,
                    this.colLoanProduct,
                    this.colRequestedAmount,
                    this.colEvaluationResult,
                    this.colApprovalLevel,
                    this.colApplicationStatus
                });

            //
            // colApplicationId
            //
            this.colApplicationId.Name = "colApplicationId";

            this.colApplicationId.DataPropertyName =
                "ApplicationId";

            this.colApplicationId.HeaderText = "ID";
            this.colApplicationId.FillWeight = 7F;
            this.colApplicationId.MinimumWidth = 45;
            this.colApplicationId.ReadOnly = true;

            this.colApplicationId.SortMode =
                DataGridViewColumnSortMode.NotSortable;

            //
            // colCustomerName
            //
            this.colCustomerName.Name = "colCustomerName";

            this.colCustomerName.DataPropertyName =
                "CustomerName";

            this.colCustomerName.HeaderText = "Borrower";
            this.colCustomerName.FillWeight = 20F;
            this.colCustomerName.MinimumWidth = 120;
            this.colCustomerName.ReadOnly = true;

            this.colCustomerName.SortMode =
                DataGridViewColumnSortMode.NotSortable;

            //
            // colLoanProduct
            //
            this.colLoanProduct.Name = "colLoanProduct";

            this.colLoanProduct.DataPropertyName =
                "LoanProductName";

            this.colLoanProduct.HeaderText = "Product";
            this.colLoanProduct.FillWeight = 16F;
            this.colLoanProduct.MinimumWidth = 100;
            this.colLoanProduct.ReadOnly = true;

            this.colLoanProduct.SortMode =
                DataGridViewColumnSortMode.NotSortable;

            //
            // colRequestedAmount
            //
            this.colRequestedAmount.Name =
                "colRequestedAmount";

            this.colRequestedAmount.DataPropertyName =
                "RequestedAmount";

            this.colRequestedAmount.HeaderText = "Amount";
            this.colRequestedAmount.FillWeight = 15F;
            this.colRequestedAmount.MinimumWidth = 105;
            this.colRequestedAmount.ReadOnly = true;

            this.colRequestedAmount.DefaultCellStyle.Format =
                "\"₱\"#,##0.00";

            this.colRequestedAmount.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            this.colRequestedAmount.SortMode =
                DataGridViewColumnSortMode.NotSortable;

            //
            // colEvaluationResult
            //
            this.colEvaluationResult.Name =
                "colEvaluationResult";

            this.colEvaluationResult.DataPropertyName =
                "EvaluationResult";

            this.colEvaluationResult.HeaderText = "Evaluation";
            this.colEvaluationResult.FillWeight = 20F;
            this.colEvaluationResult.MinimumWidth = 140;
            this.colEvaluationResult.ReadOnly = true;

            this.colEvaluationResult.DefaultCellStyle.NullValue =
                "Not assessed";

            this.colEvaluationResult.SortMode =
                DataGridViewColumnSortMode.NotSortable;

            //
            // colApprovalLevel
            //
            this.colApprovalLevel.Name = "colApprovalLevel";
            this.colApprovalLevel.DataPropertyName =
                "CurrentApprovalLevel";
            this.colApprovalLevel.HeaderText = "Level";
            this.colApprovalLevel.FillWeight = 7F;
            this.colApprovalLevel.MinimumWidth = 55;
            this.colApprovalLevel.ReadOnly = true;

            this.colApprovalLevel.DefaultCellStyle.NullValue =
                "—";

            this.colApprovalLevel.SortMode =
                DataGridViewColumnSortMode.NotSortable;

            //
            // colApplicationStatus
            //
            this.colApplicationStatus.Name =
                "colApplicationStatus";

            this.colApplicationStatus.DataPropertyName =
                "ApplicationStatus";

            this.colApplicationStatus.HeaderText = "Status";
            this.colApplicationStatus.FillWeight = 15F;
            this.colApplicationStatus.MinimumWidth = 100;
            this.colApplicationStatus.ReadOnly = true;

            this.colApplicationStatus.SortMode =
                DataGridViewColumnSortMode.NotSortable;

            //
            // lblRecordCount
            //
            this.lblRecordCount.Anchor = AnchorStyles.Left;

            this.lblRecordCount.LabelStyle =
                LabelStyle.Custom2;

            this.lblRecordCount.Name = "lblRecordCount";

            this.lblRecordCount.Values.Text =
                "0 application(s) shown";

            //
            // tableActions
            //
            this.tableActions.ColumnCount = 3;

            this.tableActions.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.tableActions.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 145F));

            this.tableActions.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 185F));

            this.tableActions.RowCount = 1;

            this.tableActions.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableActions.Dock = DockStyle.Fill;
            this.tableActions.Margin = new Padding(0);
            this.tableActions.Name = "tableActions";

            this.tableActions.Controls.Add(
                this.lblSelectedApplication, 0, 0);

            this.tableActions.Controls.Add(
                this.btnClearSelection, 1, 0);

            this.tableActions.Controls.Add(
                this.btnReviewApplication, 2, 0);

            //
            // lblSelectedApplication
            //
            this.lblSelectedApplication.Anchor =
                AnchorStyles.Left;

            this.lblSelectedApplication.LabelStyle =
                LabelStyle.Custom2;

            this.lblSelectedApplication.Name =
                "lblSelectedApplication";

            this.lblSelectedApplication.Values.Text =
                "Select an application to review.";

            //
            // btnClearSelection
            //
            this.btnClearSelection.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.btnClearSelection.ButtonStyle =
                ButtonStyle.Alternate;

            this.btnClearSelection.Height = 38;

            this.btnClearSelection.Name =
                "btnClearSelection";

            this.btnClearSelection.Values.Text =
                "Clear Selection";

            this.btnClearSelection.Enabled = false;
            this.btnClearSelection.TabIndex = 7;

            //
            // btnReviewApplication
            //
            this.btnReviewApplication.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.btnReviewApplication.ButtonStyle =
                ButtonStyle.Standalone;

            this.btnReviewApplication.Height = 38;

            this.btnReviewApplication.Name =
                "btnReviewApplication";

            this.btnReviewApplication.Values.Text =
                "Review Application";

            this.btnReviewApplication.Enabled = false;
            this.btnReviewApplication.TabIndex = 8;

            //
            // LoanApprovalForm
            //
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;

            this.ClientSize = new Size(1148, 749);
            this.Font = new Font("Segoe UI", 9.75F);

            this.FormBorderStyle = FormBorderStyle.None;

            this.Controls.Add(this.panelBackground);

            this.Name = "LoanApprovalForm";
            this.Text = "Loan Approvals";

            ((ISupportInitialize)this.panelBackground).EndInit();
            ((ISupportInitialize)this.cardAwaitingApproval).EndInit();
            ((ISupportInitialize)this.cardRecommended).EndInit();
            ((ISupportInitialize)this.cardConditional).EndInit();
            ((ISupportInitialize)this.cardApprovedToday).EndInit();
            ((ISupportInitialize)this.panelRecords).EndInit();
            ((ISupportInitialize)this.cmbApprovalLevel).EndInit();
            ((ISupportInitialize)this.dgvApplications).EndInit();

            this.cardAwaitingApproval.ResumeLayout(false);
            this.cardAwaitingApproval.PerformLayout();

            this.cardRecommended.ResumeLayout(false);
            this.cardRecommended.PerformLayout();

            this.cardConditional.ResumeLayout(false);
            this.cardConditional.PerformLayout();

            this.cardApprovedToday.ResumeLayout(false);
            this.cardApprovedToday.PerformLayout();

            this.tableHeader.ResumeLayout(false);
            this.tableHeader.PerformLayout();

            this.tableSummary.ResumeLayout(false);
            this.tableTabs.ResumeLayout(false);

            this.tableFilters.ResumeLayout(false);
            this.tableFilters.PerformLayout();

            this.tableActions.ResumeLayout(false);
            this.tableActions.PerformLayout();

            this.tableRecords.ResumeLayout(false);
            this.tableRecords.PerformLayout();

            this.panelRecords.ResumeLayout(false);
            this.tableMain.ResumeLayout(false);
            this.panelBackground.ResumeLayout(false);

            this.ResumeLayout(false);
        }

        #endregion

        private KryptonPanel panelBackground;
        private KryptonTableLayoutPanel tableMain;

        // Header
        private KryptonTableLayoutPanel tableHeader;
        private KryptonLabel lblDescription;

        // Summary cards
        private KryptonTableLayoutPanel tableSummary;

        private KryptonPanel cardAwaitingApproval;
        private KryptonPanel cardRecommended;
        private KryptonPanel cardConditional;
        private KryptonPanel cardApprovedToday;

        private KryptonLabel lblAwaitingApprovalTitle;
        private KryptonLabel lblRecommendedTitle;
        private KryptonLabel lblConditionalTitle;
        private KryptonLabel lblApprovedTodayTitle;

        private KryptonLabel lblAwaitingApprovalCount;
        private KryptonLabel lblRecommendedCount;
        private KryptonLabel lblConditionalCount;
        private KryptonLabel lblApprovedTodayCount;

        // Navigation tabs
        private KryptonTableLayoutPanel tableTabs;

        private KryptonCheckButton btnAwaitingApprovalTab;
        private KryptonCheckButton btnConditionalApprovalsTab;
        private KryptonCheckButton btnDecisionHistoryTab;

        // Records
        private KryptonPanel panelRecords;
        private KryptonTableLayoutPanel tableRecords;

        // Filters
        private KryptonTableLayoutPanel tableFilters;

        private KryptonLabel lblSearch;
        private AppTextBox txtSearch;

        private KryptonLabel lblApprovalLevel;
        private AppComboBox cmbApprovalLevel;

        private KryptonButton btnRefresh;

        // Application grid
        private KryptonDataGridView dgvApplications;

        private KryptonDataGridViewTextBoxColumn colApplicationId;
        private KryptonDataGridViewTextBoxColumn colCustomerName;
        private KryptonDataGridViewTextBoxColumn colLoanProduct;
        private KryptonDataGridViewTextBoxColumn colRequestedAmount;
        private KryptonDataGridViewTextBoxColumn colEvaluationResult;
        private KryptonDataGridViewTextBoxColumn colApprovalLevel;
        private KryptonDataGridViewTextBoxColumn colApplicationStatus;

        private KryptonLabel lblRecordCount;

        // Footer actions
        private KryptonTableLayoutPanel tableActions;

        private KryptonLabel lblSelectedApplication;
        private KryptonButton btnClearSelection;
        private KryptonButton btnReviewApplication;
    }
}

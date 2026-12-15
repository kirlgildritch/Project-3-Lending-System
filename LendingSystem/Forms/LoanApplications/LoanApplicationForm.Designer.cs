using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;

namespace LendingSystem.Forms
{
    partial class LoanApplicationForm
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
            this.panelBackground = new Krypton.Toolkit.KryptonPanel();
            this.tableMain = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.tableHeader = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.lblDescription = new Krypton.Toolkit.KryptonLabel();
            this.btnNewApplication = new Krypton.Toolkit.KryptonButton();
            this.tableSummary = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.panelPending = new Krypton.Toolkit.KryptonPanel();
            this.lblPendingTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblPendingCount = new Krypton.Toolkit.KryptonLabel();
            this.panelReview = new Krypton.Toolkit.KryptonPanel();
            this.lblReviewTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblReviewCount = new Krypton.Toolkit.KryptonLabel();
            this.panelApproved = new Krypton.Toolkit.KryptonPanel();
            this.lblApprovedTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblApprovedCount = new Krypton.Toolkit.KryptonLabel();
            this.panelRejected = new Krypton.Toolkit.KryptonPanel();
            this.lblRejectedTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblRejectedCount = new Krypton.Toolkit.KryptonLabel();
            this.tableFilters = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.lblSearch = new Krypton.Toolkit.KryptonLabel();
            this.lblStatusFilter = new Krypton.Toolkit.KryptonLabel();
            this.btnRefresh = new Krypton.Toolkit.KryptonButton();
            this.panelDirectory = new Krypton.Toolkit.KryptonPanel();
            this.tableDirectory = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.panelGrid = new Krypton.Toolkit.KryptonPanel();
            this.dgvLoanApplications = new Krypton.Toolkit.KryptonDataGridView();
            this.lblEmptyApplications = new Krypton.Toolkit.KryptonLabel();
            this.tableActions = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.lblSelectedStatus = new Krypton.Toolkit.KryptonLabel();
            this.btnViewDetails = new Krypton.Toolkit.KryptonButton();
            this.colApplicationId = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.colBorrower = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.colLoanProduct = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.colTermMonths = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.colRequestedAmount = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.colApplicationStatus = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.colApplicationDate = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.colEvaluationResult = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.txtSearch = new LendingSystem.Controls.AppTextBox();
            this.cmbStatusFilter = new LendingSystem.Controls.AppComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.panelBackground)).BeginInit();
            this.panelBackground.SuspendLayout();
            this.tableMain.SuspendLayout();
            this.tableHeader.SuspendLayout();
            this.tableSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelPending)).BeginInit();
            this.panelPending.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelReview)).BeginInit();
            this.panelReview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelApproved)).BeginInit();
            this.panelApproved.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelRejected)).BeginInit();
            this.panelRejected.SuspendLayout();
            this.tableFilters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelDirectory)).BeginInit();
            this.panelDirectory.SuspendLayout();
            this.tableDirectory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelGrid)).BeginInit();
            this.panelGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoanApplications)).BeginInit();
            this.tableActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbStatusFilter)).BeginInit();
            this.SuspendLayout();
            // 
            // panelBackground
            // 
            this.panelBackground.Controls.Add(this.tableMain);
            this.panelBackground.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBackground.Location = new System.Drawing.Point(0, 0);
            this.panelBackground.Name = "panelBackground";
            this.panelBackground.Padding = new System.Windows.Forms.Padding(24);
            this.panelBackground.Size = new System.Drawing.Size(1220, 749);
            this.panelBackground.TabIndex = 0;
            // 
            // tableMain
            // 
            this.tableMain.ColumnCount = 1;
            this.tableMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableMain.Controls.Add(this.tableHeader, 0, 0);
            this.tableMain.Controls.Add(this.tableSummary, 0, 1);
            this.tableMain.Controls.Add(this.tableFilters, 0, 2);
            this.tableMain.Controls.Add(this.panelDirectory, 0, 3);
            this.tableMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableMain.Location = new System.Drawing.Point(24, 24);
            this.tableMain.Margin = new System.Windows.Forms.Padding(0);
            this.tableMain.Name = "tableMain";
            this.tableMain.RowCount = 4;
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 88F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableMain.Size = new System.Drawing.Size(1172, 701);
            this.tableMain.TabIndex = 0;
            // 
            // tableHeader
            // 
            this.tableHeader.ColumnCount = 2;
            this.tableHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 190F));
            this.tableHeader.Controls.Add(this.lblDescription, 0, 0);
            this.tableHeader.Controls.Add(this.btnNewApplication, 1, 0);
            this.tableHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableHeader.Location = new System.Drawing.Point(0, 0);
            this.tableHeader.Margin = new System.Windows.Forms.Padding(0);
            this.tableHeader.Name = "tableHeader";
            this.tableHeader.RowCount = 1;
            this.tableHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableHeader.Size = new System.Drawing.Size(1172, 48);
            this.tableHeader.TabIndex = 0;
            // 
            // 
            // lblDescription
            // 
            this.lblDescription.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblDescription.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblDescription.Location = new System.Drawing.Point(0, 8);
            this.lblDescription.Margin = new System.Windows.Forms.Padding(0);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(480, 20);
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Values.Text = "Review borrower applications and follow each request through the approval workflo" +
    "w.";
            // 
            // btnNewApplication
            // 
            this.btnNewApplication.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnNewApplication.Location = new System.Drawing.Point(994, 16);
            this.btnNewApplication.Margin = new System.Windows.Forms.Padding(4);
            this.btnNewApplication.Name = "btnNewApplication";
            this.btnNewApplication.Size = new System.Drawing.Size(174, 40);
            this.btnNewApplication.TabIndex = 2;
            this.btnNewApplication.Values.Text = "+  New Application";
            this.btnNewApplication.Click += new System.EventHandler(this.btnNewApplication_Click);
            // 
            // tableSummary
            // 
            this.tableSummary.ColumnCount = 4;
            this.tableSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableSummary.Controls.Add(this.panelPending, 0, 0);
            this.tableSummary.Controls.Add(this.panelReview, 1, 0);
            this.tableSummary.Controls.Add(this.panelApproved, 2, 0);
            this.tableSummary.Controls.Add(this.panelRejected, 3, 0);
            this.tableSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableSummary.Location = new System.Drawing.Point(0, 72);
            this.tableSummary.Margin = new System.Windows.Forms.Padding(0);
            this.tableSummary.Name = "tableSummary";
            this.tableSummary.RowCount = 1;
            this.tableSummary.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableSummary.Size = new System.Drawing.Size(1172, 88);
            this.tableSummary.TabIndex = 1;
            // 
            // panelPending
            // 
            this.panelPending.Controls.Add(this.lblPendingTitle);
            this.panelPending.Controls.Add(this.lblPendingCount);
            this.panelPending.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelPending.Location = new System.Drawing.Point(0, 4);
            this.panelPending.Margin = new System.Windows.Forms.Padding(0, 4, 12, 8);
            this.panelPending.Name = "panelPending";
            this.panelPending.Padding = new System.Windows.Forms.Padding(14, 8, 12, 6);
            this.panelPending.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.panelPending.Size = new System.Drawing.Size(281, 76);
            this.panelPending.TabIndex = 0;
            // 
            // lblPendingTitle
            // 
            this.lblPendingTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblPendingTitle.Location = new System.Drawing.Point(10, 6);
            this.lblPendingTitle.Name = "lblPendingTitle";
            this.lblPendingTitle.Size = new System.Drawing.Size(55, 20);
            this.lblPendingTitle.TabIndex = 0;
            this.lblPendingTitle.Values.Text = "Pending";
            // 
            // lblPendingCount
            // 
            this.lblPendingCount.LabelStyle = Krypton.Toolkit.LabelStyle.TitlePanel;
            this.lblPendingCount.Location = new System.Drawing.Point(10, 27);
            this.lblPendingCount.Name = "lblPendingCount";
            this.lblPendingCount.Size = new System.Drawing.Size(23, 29);
            this.lblPendingCount.TabIndex = 1;
            this.lblPendingCount.Values.Text = "0";
            // 
            // panelReview
            // 
            this.panelReview.Controls.Add(this.lblReviewTitle);
            this.panelReview.Controls.Add(this.lblReviewCount);
            this.panelReview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelReview.Location = new System.Drawing.Point(293, 4);
            this.panelReview.Margin = new System.Windows.Forms.Padding(0, 4, 12, 8);
            this.panelReview.Name = "panelReview";
            this.panelReview.Padding = new System.Windows.Forms.Padding(14, 8, 12, 6);
            this.panelReview.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.panelReview.Size = new System.Drawing.Size(281, 76);
            this.panelReview.TabIndex = 1;
            // 
            // lblReviewTitle
            // 
            this.lblReviewTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblReviewTitle.Location = new System.Drawing.Point(10, 6);
            this.lblReviewTitle.Name = "lblReviewTitle";
            this.lblReviewTitle.Size = new System.Drawing.Size(82, 20);
            this.lblReviewTitle.TabIndex = 0;
            this.lblReviewTitle.Values.Text = "Under review";
            // 
            // lblReviewCount
            // 
            this.lblReviewCount.LabelStyle = Krypton.Toolkit.LabelStyle.TitlePanel;
            this.lblReviewCount.Location = new System.Drawing.Point(10, 27);
            this.lblReviewCount.Name = "lblReviewCount";
            this.lblReviewCount.Size = new System.Drawing.Size(23, 29);
            this.lblReviewCount.TabIndex = 1;
            this.lblReviewCount.Values.Text = "0";
            // 
            // panelApproved
            // 
            this.panelApproved.Controls.Add(this.lblApprovedTitle);
            this.panelApproved.Controls.Add(this.lblApprovedCount);
            this.panelApproved.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelApproved.Location = new System.Drawing.Point(586, 4);
            this.panelApproved.Margin = new System.Windows.Forms.Padding(0, 4, 12, 8);
            this.panelApproved.Name = "panelApproved";
            this.panelApproved.Padding = new System.Windows.Forms.Padding(14, 8, 12, 6);
            this.panelApproved.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.panelApproved.Size = new System.Drawing.Size(281, 76);
            this.panelApproved.TabIndex = 2;
            // 
            // lblApprovedTitle
            // 
            this.lblApprovedTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblApprovedTitle.Location = new System.Drawing.Point(10, 6);
            this.lblApprovedTitle.Name = "lblApprovedTitle";
            this.lblApprovedTitle.Size = new System.Drawing.Size(64, 20);
            this.lblApprovedTitle.TabIndex = 0;
            this.lblApprovedTitle.Values.Text = "Approved";
            // 
            // lblApprovedCount
            // 
            this.lblApprovedCount.LabelStyle = Krypton.Toolkit.LabelStyle.TitlePanel;
            this.lblApprovedCount.Location = new System.Drawing.Point(10, 27);
            this.lblApprovedCount.Name = "lblApprovedCount";
            this.lblApprovedCount.Size = new System.Drawing.Size(23, 29);
            this.lblApprovedCount.TabIndex = 1;
            this.lblApprovedCount.Values.Text = "0";
            // 
            // panelRejected
            // 
            this.panelRejected.Controls.Add(this.lblRejectedTitle);
            this.panelRejected.Controls.Add(this.lblRejectedCount);
            this.panelRejected.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRejected.Location = new System.Drawing.Point(879, 4);
            this.panelRejected.Margin = new System.Windows.Forms.Padding(0, 4, 0, 8);
            this.panelRejected.Name = "panelRejected";
            this.panelRejected.Padding = new System.Windows.Forms.Padding(14, 8, 12, 6);
            this.panelRejected.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.panelRejected.Size = new System.Drawing.Size(293, 76);
            this.panelRejected.TabIndex = 3;
            // 
            // lblRejectedTitle
            // 
            this.lblRejectedTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblRejectedTitle.Location = new System.Drawing.Point(10, 6);
            this.lblRejectedTitle.Name = "lblRejectedTitle";
            this.lblRejectedTitle.Size = new System.Drawing.Size(57, 20);
            this.lblRejectedTitle.TabIndex = 0;
            this.lblRejectedTitle.Values.Text = "Rejected";
            // 
            // lblRejectedCount
            // 
            this.lblRejectedCount.LabelStyle = Krypton.Toolkit.LabelStyle.TitlePanel;
            this.lblRejectedCount.Location = new System.Drawing.Point(10, 27);
            this.lblRejectedCount.Name = "lblRejectedCount";
            this.lblRejectedCount.Size = new System.Drawing.Size(23, 29);
            this.lblRejectedCount.TabIndex = 1;
            this.lblRejectedCount.Values.Text = "0";
            // 
            // tableFilters
            // 
            this.tableFilters.ColumnCount = 5;
            this.tableFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 65F));
            this.tableFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tableFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tableFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.tableFilters.Controls.Add(this.lblSearch, 0, 0);
            this.tableFilters.Controls.Add(this.txtSearch, 1, 0);
            this.tableFilters.Controls.Add(this.lblStatusFilter, 2, 0);
            this.tableFilters.Controls.Add(this.cmbStatusFilter, 3, 0);
            this.tableFilters.Controls.Add(this.btnRefresh, 4, 0);
            this.tableFilters.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableFilters.Location = new System.Drawing.Point(0, 160);
            this.tableFilters.Margin = new System.Windows.Forms.Padding(0);
            this.tableFilters.Name = "tableFilters";
            this.tableFilters.RowCount = 1;
            this.tableFilters.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableFilters.Size = new System.Drawing.Size(1172, 58);
            this.tableFilters.TabIndex = 2;
            // 
            // lblSearch
            // 
            this.lblSearch.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblSearch.LabelStyle = Krypton.Toolkit.LabelStyle.NormalPanel;
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Values.Text = "Search";
            // 
            // lblStatusFilter
            // 
            this.lblStatusFilter.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblStatusFilter.LabelStyle = Krypton.Toolkit.LabelStyle.NormalPanel;
            this.lblStatusFilter.Name = "lblStatusFilter";
            this.lblStatusFilter.Values.Text = "Status";
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.ButtonStyle = Krypton.Toolkit.ButtonStyle.Alternate;
            this.btnRefresh.Location = new System.Drawing.Point(1062, 11);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(0, 8, 0, 8);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(110, 36);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Values.Text = "Refresh";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // panelDirectory
            // 
            this.panelDirectory.Controls.Add(this.tableDirectory);
            this.panelDirectory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDirectory.Location = new System.Drawing.Point(0, 218);
            this.panelDirectory.Margin = new System.Windows.Forms.Padding(0);
            this.panelDirectory.Name = "panelDirectory";
            this.panelDirectory.Size = new System.Drawing.Size(1172, 483);
            this.panelDirectory.TabIndex = 3;
            // 
            // tableDirectory
            // 
            this.tableDirectory.ColumnCount = 1;
            this.tableDirectory.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableDirectory.Controls.Add(this.panelGrid, 0, 0);
            this.tableDirectory.Controls.Add(this.tableActions, 0, 1);
            this.tableDirectory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableDirectory.Location = new System.Drawing.Point(0, 0);
            this.tableDirectory.Margin = new System.Windows.Forms.Padding(0);
            this.tableDirectory.Name = "tableDirectory";
            this.tableDirectory.RowCount = 2;
            this.tableDirectory.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableDirectory.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.tableDirectory.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableDirectory.Size = new System.Drawing.Size(1172, 483);
            this.tableDirectory.TabIndex = 0;
            // 
            // panelGrid
            // 
            this.panelGrid.Controls.Add(this.dgvLoanApplications);
            this.panelGrid.Controls.Add(this.lblEmptyApplications);
            this.panelGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelGrid.Location = new System.Drawing.Point(3, 3);
            this.panelGrid.Name = "panelGrid";
            this.panelGrid.Size = new System.Drawing.Size(1166, 423);
            this.panelGrid.TabIndex = 1;
            // 
            // dgvLoanApplications
            // 
            this.dgvLoanApplications.AllowUserToAddRows = false;
            this.dgvLoanApplications.AllowUserToDeleteRows = false;
            this.dgvLoanApplications.AllowUserToResizeColumns = false;
            this.dgvLoanApplications.AllowUserToResizeRows = false;
            this.dgvLoanApplications.AutoGenerateKryptonColumns = false;
            this.dgvLoanApplications.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLoanApplications.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvLoanApplications.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colApplicationId,
            this.colBorrower,
            this.colLoanProduct,
            this.colTermMonths,
            this.colRequestedAmount,
            this.colApplicationStatus,
            this.colApplicationDate,
            this.colEvaluationResult});
            this.dgvLoanApplications.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLoanApplications.Location = new System.Drawing.Point(0, 0);
            this.dgvLoanApplications.Margin = new System.Windows.Forms.Padding(0);
            this.dgvLoanApplications.MultiSelect = false;
            this.dgvLoanApplications.Name = "dgvLoanApplications";
            this.dgvLoanApplications.ReadOnly = true;
            this.dgvLoanApplications.RowHeadersVisible = false;
            this.dgvLoanApplications.RowTemplate.Height = 38;
            this.dgvLoanApplications.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLoanApplications.Size = new System.Drawing.Size(1166, 423);
            this.dgvLoanApplications.TabIndex = 0;
            this.dgvLoanApplications.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLoanApplications_CellDoubleClick);
            this.dgvLoanApplications.SelectionChanged += new System.EventHandler(this.dgvLoanApplications_SelectionChanged);
            // 
            // lblEmptyApplications
            // 
            this.lblEmptyApplications.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEmptyApplications.Location = new System.Drawing.Point(0, 0);
            this.lblEmptyApplications.Name = "lblEmptyApplications";
            this.lblEmptyApplications.Size = new System.Drawing.Size(1166, 423);
            this.lblEmptyApplications.TabIndex = 1;
            this.lblEmptyApplications.Values.Text = "No applications match the current search and status filter.";
            this.lblEmptyApplications.Visible = false;
            // 
            // tableActions
            // 
            this.tableActions.ColumnCount = 2;
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tableActions.Controls.Add(this.lblSelectedStatus, 0, 0);
            this.tableActions.Controls.Add(this.btnViewDetails, 1, 0);
            this.tableActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableActions.Location = new System.Drawing.Point(0, 429);
            this.tableActions.Margin = new System.Windows.Forms.Padding(0);
            this.tableActions.Name = "tableActions";
            this.tableActions.RowCount = 1;
            this.tableActions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableActions.Size = new System.Drawing.Size(1172, 54);
            this.tableActions.TabIndex = 2;
            // 
            // lblSelectedStatus
            // 
            this.lblSelectedStatus.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblSelectedStatus.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblSelectedStatus.Location = new System.Drawing.Point(3, 17);
            this.lblSelectedStatus.Name = "lblSelectedStatus";
            this.lblSelectedStatus.Size = new System.Drawing.Size(340, 20);
            this.lblSelectedStatus.TabIndex = 0;
            this.lblSelectedStatus.Values.Text = "Select an application to view its details and available actions.";
            // 
            // btnViewDetails
            // 
            this.btnViewDetails.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnViewDetails.Enabled = false;
            this.btnViewDetails.Location = new System.Drawing.Point(1029, 8);
            this.btnViewDetails.Name = "btnViewDetails";
            this.btnViewDetails.Size = new System.Drawing.Size(140, 38);
            this.btnViewDetails.TabIndex = 1;
            this.btnViewDetails.Values.Text = "View Details";
            this.btnViewDetails.Click += new System.EventHandler(this.btnViewDetails_Click);
            // 
            // colApplicationId
            // 
            this.colApplicationId.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colApplicationId.DataPropertyName = "ApplicationId";
            this.colApplicationId.FillWeight = 80F;
            this.colApplicationId.HeaderText = "Application ID";
            this.colApplicationId.Name = "colApplicationId";
            this.colApplicationId.ReadOnly = true;
            this.colApplicationId.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colApplicationId.Width = 114;
            // 
            // colBorrower
            // 
            this.colBorrower.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colBorrower.DataPropertyName = "CustomerName";
            this.colBorrower.FillWeight = 140F;
            this.colBorrower.HeaderText = "Borrower";
            this.colBorrower.Name = "colBorrower";
            this.colBorrower.ReadOnly = true;
            this.colBorrower.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colBorrower.Width = 200;
            // 
            // colLoanProduct
            // 
            this.colLoanProduct.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colLoanProduct.DataPropertyName = "LoanProductName";
            this.colLoanProduct.FillWeight = 140F;
            this.colLoanProduct.HeaderText = "Loan product";
            this.colLoanProduct.Name = "colLoanProduct";
            this.colLoanProduct.ReadOnly = true;
            this.colLoanProduct.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colLoanProduct.Width = 201;
            // 
            // colTermMonths
            // 
            this.colTermMonths.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colTermMonths.DataPropertyName = "TermMonths";
            this.colTermMonths.FillWeight = 60F;
            this.colTermMonths.HeaderText = "Term";
            this.colTermMonths.Name = "colTermMonths";
            this.colTermMonths.ReadOnly = true;
            this.colTermMonths.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colTermMonths.Width = 85;
            // 
            // colRequestedAmount
            // 
            this.colRequestedAmount.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colRequestedAmount.DataPropertyName = "RequestedAmount";
            this.colRequestedAmount.FillWeight = 105F;
            this.colRequestedAmount.HeaderText = "Requested amount";
            this.colRequestedAmount.Name = "colRequestedAmount";
            this.colRequestedAmount.ReadOnly = true;
            this.colRequestedAmount.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colRequestedAmount.Width = 150;
            // 
            // colApplicationStatus
            // 
            this.colApplicationStatus.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colApplicationStatus.DataPropertyName = "ApplicationStatus";
            this.colApplicationStatus.FillWeight = 90F;
            this.colApplicationStatus.HeaderText = "Status";
            this.colApplicationStatus.Name = "colApplicationStatus";
            this.colApplicationStatus.ReadOnly = true;
            this.colApplicationStatus.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colApplicationStatus.Width = 129;
            // 
            // colApplicationDate
            // 
            this.colApplicationDate.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colApplicationDate.DataPropertyName = "ApplicationDate";
            this.colApplicationDate.FillWeight = 95F;
            this.colApplicationDate.HeaderText = "Submitted";
            this.colApplicationDate.Name = "colApplicationDate";
            this.colApplicationDate.ReadOnly = true;
            this.colApplicationDate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colApplicationDate.Width = 136;
            // 
            // colEvaluationResult
            // 
            this.colEvaluationResult.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colEvaluationResult.DataPropertyName = "EvaluationResult";
            this.colEvaluationResult.FillWeight = 105F;
            this.colEvaluationResult.HeaderText = "Evaluation";
            this.colEvaluationResult.Name = "colEvaluationResult";
            this.colEvaluationResult.ReadOnly = true;
            this.colEvaluationResult.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colEvaluationResult.Width = 150;
            // 
            // txtSearch
            // 
            this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearch.CueHint.CueHintText = "Search applications by ID or borrower...";
            this.txtSearch.CueHint.Padding = new System.Windows.Forms.Padding(0);
            this.txtSearch.CueHint.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.txtSearch.InputControlStyle = Krypton.Toolkit.InputControlStyle.Custom1;
            this.txtSearch.Location = new System.Drawing.Point(0, 11);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(0, 8, 6, 8);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(896, 36);
            this.txtSearch.TabIndex = 0;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // cmbStatusFilter
            // 
            this.cmbStatusFilter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatusFilter.InputControlStyle = Krypton.Toolkit.InputControlStyle.Custom1;
            this.cmbStatusFilter.Items.AddRange(new object[] {
            "All",
            "Pending",
            "Under Review",
            "Needs Revision",
            "Approved",
            "Rejected",
            "Cancelled",
            "Released"});
            this.cmbStatusFilter.Location = new System.Drawing.Point(902, 18);
            this.cmbStatusFilter.Margin = new System.Windows.Forms.Padding(0, 8, 6, 8);
            this.cmbStatusFilter.Name = "cmbStatusFilter";
            this.cmbStatusFilter.Size = new System.Drawing.Size(154, 22);
            this.cmbStatusFilter.TabIndex = 1;
            this.cmbStatusFilter.SelectedIndexChanged += new System.EventHandler(this.cmbStatusFilter_SelectedIndexChanged);
            // 
            // LoanApplicationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1220, 749);
            this.Controls.Add(this.panelBackground);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MinimumSize = new System.Drawing.Size(980, 680);
            this.Name = "LoanApplicationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Loan Applications";
            this.Load += new System.EventHandler(this.LoanApplicationForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.panelBackground)).EndInit();
            this.panelBackground.ResumeLayout(false);
            this.tableMain.ResumeLayout(false);
            this.tableHeader.ResumeLayout(false);
            this.tableHeader.PerformLayout();
            this.tableSummary.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelPending)).EndInit();
            this.panelPending.ResumeLayout(false);
            this.panelPending.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelReview)).EndInit();
            this.panelReview.ResumeLayout(false);
            this.panelReview.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelApproved)).EndInit();
            this.panelApproved.ResumeLayout(false);
            this.panelApproved.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelRejected)).EndInit();
            this.panelRejected.ResumeLayout(false);
            this.panelRejected.PerformLayout();
            this.tableFilters.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelDirectory)).EndInit();
            this.panelDirectory.ResumeLayout(false);
            this.tableDirectory.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelGrid)).EndInit();
            this.panelGrid.ResumeLayout(false);
            this.panelGrid.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoanApplications)).EndInit();
            this.tableActions.ResumeLayout(false);
            this.tableActions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbStatusFilter)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private KryptonPanel panelBackground;
        private KryptonTableLayoutPanel tableMain;
        private KryptonTableLayoutPanel tableHeader;
        private KryptonLabel lblDescription;
        private KryptonButton btnNewApplication;
        private KryptonTableLayoutPanel tableSummary;
        private KryptonPanel panelPending;
        private KryptonLabel lblPendingTitle;
        private KryptonLabel lblPendingCount;
        private KryptonPanel panelReview;
        private KryptonLabel lblReviewTitle;
        private KryptonLabel lblReviewCount;
        private KryptonPanel panelApproved;
        private KryptonLabel lblApprovedTitle;
        private KryptonLabel lblApprovedCount;
        private KryptonPanel panelRejected;
        private KryptonLabel lblRejectedTitle;
        private KryptonLabel lblRejectedCount;
        private KryptonTableLayoutPanel tableFilters;
        private KryptonLabel lblSearch;
        private KryptonLabel lblStatusFilter;
        private LendingSystem.Controls.AppComboBox cmbStatusFilter;
        private KryptonButton btnRefresh;
        private LendingSystem.Controls.AppTextBox txtSearch;
        private KryptonPanel panelDirectory;
        private KryptonTableLayoutPanel tableDirectory;
        private KryptonPanel panelGrid;
        private KryptonDataGridView dgvLoanApplications;
       
       
       
        private KryptonLabel lblEmptyApplications;
        private KryptonTableLayoutPanel tableActions;
        private KryptonLabel lblSelectedStatus;
        private KryptonButton btnViewDetails;
        private KryptonDataGridViewTextBoxColumn colApplicationId;
        private KryptonDataGridViewTextBoxColumn colBorrower;
        private KryptonDataGridViewTextBoxColumn colLoanProduct;
        private KryptonDataGridViewTextBoxColumn colTermMonths;
        private KryptonDataGridViewTextBoxColumn colRequestedAmount;
        private KryptonDataGridViewTextBoxColumn colApplicationStatus;
        private KryptonDataGridViewTextBoxColumn colApplicationDate;
        private KryptonDataGridViewTextBoxColumn colEvaluationResult;
    }
}

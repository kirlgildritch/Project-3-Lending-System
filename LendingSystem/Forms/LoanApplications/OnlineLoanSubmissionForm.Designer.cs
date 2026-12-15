
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;
using LendingSystem.Controls;
using LendingSystem.Theme;

namespace LendingSystem.Forms.LoanApplications
{
    partial class OnlineLoanSubmissionForm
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
            this.lblTitle = new KryptonLabel();
            this.lblDescription = new KryptonLabel();

            // Summary
            this.tableSummary = new KryptonTableLayoutPanel();

            this.cardTotal = new KryptonPanel();
            this.cardSubmitted = new KryptonPanel();
            this.cardUnderReview = new KryptonPanel();
            this.cardConverted = new KryptonPanel();

            this.lblTotalTitle = new KryptonLabel();
            this.lblSubmittedTitle = new KryptonLabel();
            this.lblUnderReviewTitle = new KryptonLabel();
            this.lblConvertedTitle = new KryptonLabel();

            this.lblTotalCount = new KryptonLabel();
            this.lblSubmittedCount = new KryptonLabel();
            this.lblUnderReviewCount = new KryptonLabel();
            this.lblConvertedCount = new KryptonLabel();

            // Navigation tabs
            this.tableTabs = new KryptonTableLayoutPanel();

            this.btnAllTab = new KryptonCheckButton();
            this.btnOpenTab = new KryptonCheckButton();
            this.btnHistoryTab = new KryptonCheckButton();

            // Records
            this.panelRecords = new KryptonPanel();
            this.tableRecords = new KryptonTableLayoutPanel();

            // Filters
            this.tableFilters = new KryptonTableLayoutPanel();
            this.lblSearch = new KryptonLabel();
            this.txtSearch = new AppTextBox();

            this.lblStatus = new KryptonLabel();
            this.cmbStatus = new AppComboBox();

            this.btnRefresh = new KryptonButton();

            // Submissions grid
            this.dgvSubmissions = new KryptonDataGridView();

            this.colReferenceNumber =
                new KryptonDataGridViewTextBoxColumn();

            this.colBorrowerName =
                new KryptonDataGridViewTextBoxColumn();

            this.colProduct =
                new KryptonDataGridViewTextBoxColumn();

            this.colRequestedAmount =
                new KryptonDataGridViewTextBoxColumn();

            this.colTermMonths =
                new KryptonDataGridViewTextBoxColumn();

            this.colSubmittedAt =
                new KryptonDataGridViewTextBoxColumn();

            this.colSubmissionStatus =
                new KryptonDataGridViewTextBoxColumn();

            this.lblRecordCount = new KryptonLabel();

            // Footer actions
            this.tableActions = new KryptonTableLayoutPanel();

            this.lblSelectedSubmission = new KryptonLabel();
            this.btnClearSelection = new KryptonButton();
            this.btnReviewSubmission = new KryptonButton();

            ((ISupportInitialize)this.panelBackground).BeginInit();
            ((ISupportInitialize)this.cardTotal).BeginInit();
            ((ISupportInitialize)this.cardSubmitted).BeginInit();
            ((ISupportInitialize)this.cardUnderReview).BeginInit();
            ((ISupportInitialize)this.cardConverted).BeginInit();
            ((ISupportInitialize)this.panelRecords).BeginInit();
            ((ISupportInitialize)this.cmbStatus).BeginInit();
            ((ISupportInitialize)this.dgvSubmissions).BeginInit();

            this.panelBackground.SuspendLayout();
            this.tableMain.SuspendLayout();
            this.tableHeader.SuspendLayout();
            this.tableSummary.SuspendLayout();

            this.cardTotal.SuspendLayout();
            this.cardSubmitted.SuspendLayout();
            this.cardUnderReview.SuspendLayout();
            this.cardConverted.SuspendLayout();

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
                new RowStyle(SizeType.Absolute, 76F));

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

            this.tableHeader.RowCount = 2;

            this.tableHeader.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 44F));

            this.tableHeader.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableHeader.Dock = DockStyle.Fill;
            this.tableHeader.Margin = new Padding(0);
            this.tableHeader.Name = "tableHeader";

            this.tableHeader.Controls.Add(
                this.lblTitle, 0, 0);

            this.tableHeader.Controls.Add(
                this.lblDescription, 0, 1);

            //
            // lblTitle
            //
            this.lblTitle.Anchor = AnchorStyles.Left;
            this.lblTitle.LabelStyle = LabelStyle.TitlePanel;
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Values.Text = "Online Loan Submissions";

            //
            // lblDescription
            //
            this.lblDescription.Anchor = AnchorStyles.Left;

            this.lblDescription.LabelStyle =
                LabelStyle.Custom2;

            this.lblDescription.Name = "lblDescription";

            this.lblDescription.Values.Text =
                "Review applications submitted through the borrower portal.";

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
                this.cardTotal, 0, 0);

            this.tableSummary.Controls.Add(
                this.cardSubmitted, 1, 0);

            this.tableSummary.Controls.Add(
                this.cardUnderReview, 2, 0);

            this.tableSummary.Controls.Add(
                this.cardConverted, 3, 0);

            //
            // cardTotal
            //
            this.cardTotal.Dock = DockStyle.Fill;

            this.cardTotal.PanelBackStyle =
                PaletteBackStyle.PanelAlternate;

            this.cardTotal.Margin =
                new Padding(0, 0, 8, 0);

            this.cardTotal.Name =
                "cardTotal";

            this.cardTotal.Controls.Add(
                this.lblTotalTitle);

            this.cardTotal.Controls.Add(
                this.lblTotalCount);

            //
            // lblTotalTitle
            //
            this.lblTotalTitle.LabelStyle =
                LabelStyle.Custom2;

            this.lblTotalTitle.Location =
                new Point(16, 14);

            this.lblTotalTitle.Name =
                "lblTotalTitle";

            this.lblTotalTitle.Values.Text =
                "Total submissions";

            //
            // lblTotalCount
            //
            this.lblTotalCount.LabelStyle =
                LabelStyle.BoldPanel;

            this.lblTotalCount.Location =
                new Point(16, 42);

            this.lblTotalCount.Name =
                "lblTotalCount";

            this.lblTotalCount.Values.Text = "—";

            //
            // cardSubmitted
            //
            this.cardSubmitted.Dock = DockStyle.Fill;

            this.cardSubmitted.PanelBackStyle =
                PaletteBackStyle.PanelAlternate;

            this.cardSubmitted.Margin =
                new Padding(4, 0, 4, 0);

            this.cardSubmitted.Name = "cardSubmitted";

            this.cardSubmitted.Controls.Add(
                this.lblSubmittedTitle);

            this.cardSubmitted.Controls.Add(
                this.lblSubmittedCount);

            //
            // lblSubmittedTitle
            //
            this.lblSubmittedTitle.LabelStyle =
                LabelStyle.Custom2;

            this.lblSubmittedTitle.Location =
                new Point(16, 14);

            this.lblSubmittedTitle.Name =
                "lblSubmittedTitle";

            this.lblSubmittedTitle.Values.Text =
                "Submitted";

            //
            // lblSubmittedCount
            //
            this.lblSubmittedCount.LabelStyle =
                LabelStyle.BoldPanel;

            this.lblSubmittedCount.Location =
                new Point(16, 42);

            this.lblSubmittedCount.Name =
                "lblSubmittedCount";

            this.lblSubmittedCount.Values.Text = "—";

            //
            // cardUnderReview
            //
            this.cardUnderReview.Dock = DockStyle.Fill;

            this.cardUnderReview.PanelBackStyle =
                PaletteBackStyle.PanelAlternate;

            this.cardUnderReview.Margin =
                new Padding(4, 0, 4, 0);

            this.cardUnderReview.Name = "cardUnderReview";

            this.cardUnderReview.Controls.Add(
                this.lblUnderReviewTitle);

            this.cardUnderReview.Controls.Add(
                this.lblUnderReviewCount);

            //
            // lblUnderReviewTitle
            //
            this.lblUnderReviewTitle.LabelStyle =
                LabelStyle.Custom2;

            this.lblUnderReviewTitle.Location =
                new Point(16, 14);

            this.lblUnderReviewTitle.Name =
                "lblUnderReviewTitle";

            this.lblUnderReviewTitle.Values.Text =
                "Under Review";

            //
            // lblUnderReviewCount
            //
            this.lblUnderReviewCount.LabelStyle =
                LabelStyle.BoldPanel;

            this.lblUnderReviewCount.StateCommon
                .ShortText.Color1 = ThemeColors.Warning;

            this.lblUnderReviewCount.Location =
                new Point(16, 42);

            this.lblUnderReviewCount.Name =
                "lblUnderReviewCount";

            this.lblUnderReviewCount.Values.Text = "—";

            //
            // cardConverted
            //
            this.cardConverted.Dock = DockStyle.Fill;

            this.cardConverted.PanelBackStyle =
                PaletteBackStyle.PanelAlternate;

            this.cardConverted.Margin =
                new Padding(8, 0, 0, 0);

            this.cardConverted.Name = "cardConverted";

            this.cardConverted.Controls.Add(
                this.lblConvertedTitle);

            this.cardConverted.Controls.Add(
                this.lblConvertedCount);

            //
            // lblConvertedTitle
            //
            this.lblConvertedTitle.LabelStyle =
                LabelStyle.Custom2;

            this.lblConvertedTitle.Location =
                new Point(16, 14);

            this.lblConvertedTitle.Name =
                "lblConvertedTitle";

            this.lblConvertedTitle.Values.Text =
                "Converted";

            //
            // lblConvertedCount
            //
            this.lblConvertedCount.LabelStyle =
                LabelStyle.BoldPanel;

            this.lblConvertedCount.StateCommon
                .ShortText.Color1 = ThemeColors.Success;

            this.lblConvertedCount.Location =
                new Point(16, 42);

            this.lblConvertedCount.Name =
                "lblConvertedCount";

            this.lblConvertedCount.Values.Text = "—";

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
                this.btnAllTab, 0, 0);

            this.tableTabs.Controls.Add(
                this.btnOpenTab, 1, 0);

            this.tableTabs.Controls.Add(
                this.btnHistoryTab, 2, 0);

            //
            // btnAllTab
            //
            this.btnAllTab.Dock = DockStyle.Fill;

            this.btnAllTab.ButtonStyle =
                ButtonStyle.Custom3;

            this.btnAllTab.Checked = true;
            this.btnAllTab.Margin = new Padding(0);

            this.btnAllTab.Name =
                "btnAllTab";

            this.btnAllTab.Values.Text =
                "All Submissions";

            this.btnAllTab.TabIndex = 0;

            //
            // btnOpenTab
            //
            this.btnOpenTab.Dock =
                DockStyle.Fill;

            this.btnOpenTab.ButtonStyle =
                ButtonStyle.Custom3;

            this.btnOpenTab.Checked = false;

            this.btnOpenTab.Margin =
                new Padding(0);

            this.btnOpenTab.Name =
                "btnOpenTab";

            this.btnOpenTab.Values.Text =
                "Open Submissions";

            this.btnOpenTab.TabIndex = 1;

            //
            // btnHistoryTab
            //
            this.btnHistoryTab.Dock = DockStyle.Fill;

            this.btnHistoryTab.ButtonStyle =
                ButtonStyle.Custom3;

            this.btnHistoryTab.Checked = false;
            this.btnHistoryTab.Margin = new Padding(0);

            this.btnHistoryTab.Name =
                "btnHistoryTab";

            this.btnHistoryTab.Values.Text =
                "Submission History";

            this.btnHistoryTab.TabIndex = 2;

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
                this.dgvSubmissions, 0, 1);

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
                this.lblStatus, 2, 0);

            this.tableFilters.Controls.Add(
                this.cmbStatus, 3, 0);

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
            this.txtSearch.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.txtSearch.InputControlStyle =
                InputControlStyle.Custom1;

            this.txtSearch.Margin = new Padding(3, 3, 12, 3);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.TabIndex = 3;

            //
            // lblStatus
            //
            this.lblStatus.Anchor = AnchorStyles.Left;

            this.lblStatus.LabelStyle =
                LabelStyle.NormalPanel;

            this.lblStatus.Name = "lblStatus";

            this.lblStatus.Values.Text =
                "Status";

            //
            // cmbStatus
            //
            this.cmbStatus.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.cmbStatus.InputControlStyle =
                InputControlStyle.Custom1;

            this.cmbStatus.DropDownStyle =
                ComboBoxStyle.DropDownList;

            this.cmbStatus.Margin =
                new Padding(3, 3, 8, 3);

            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.TabIndex = 4;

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
            // dgvSubmissions
            //
            this.dgvSubmissions.AllowUserToAddRows = false;
            this.dgvSubmissions.AllowUserToDeleteRows = false;
            this.dgvSubmissions.AllowUserToResizeRows = false;
            this.dgvSubmissions.AllowUserToResizeColumns = false;

            this.dgvSubmissions.AutoGenerateColumns = false;

            this.dgvSubmissions.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            this.dgvSubmissions.BorderStyle =
                BorderStyle.None;

            this.dgvSubmissions.Dock = DockStyle.Fill;
            this.dgvSubmissions.MultiSelect = false;
            this.dgvSubmissions.ReadOnly = true;
            this.dgvSubmissions.RowHeadersVisible = false;

            this.dgvSubmissions.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            this.dgvSubmissions.RowTemplate.Height = 38;
            this.dgvSubmissions.ColumnHeadersHeight = 38;

            this.dgvSubmissions.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode
                    .DisableResizing;

            this.dgvSubmissions.Margin =
                new Padding(3, 8, 3, 3);

            this.dgvSubmissions.Name = "dgvSubmissions";
            this.dgvSubmissions.TabIndex = 6;

            this.dgvSubmissions.Columns.AddRange(
                new DataGridViewColumn[]
                {
                    this.colReferenceNumber,
                    this.colBorrowerName,
                    this.colProduct,
                    this.colRequestedAmount,
                    this.colTermMonths,
                    this.colSubmittedAt,
                    this.colSubmissionStatus
                });

            //
            // colReferenceNumber
            //
            this.colReferenceNumber.Name = "colReferenceNumber";

            this.colReferenceNumber.DataPropertyName =
                "ReferenceNumber";

            this.colReferenceNumber.HeaderText = "Reference";
            this.colReferenceNumber.FillWeight = 13F;
            this.colReferenceNumber.MinimumWidth = 96;
            this.colReferenceNumber.ReadOnly = true;

            this.colReferenceNumber.SortMode =
                DataGridViewColumnSortMode.NotSortable;

            //
            // colBorrowerName
            //
            this.colBorrowerName.Name = "colBorrowerName";

            this.colBorrowerName.DataPropertyName =
                "BorrowerName";

            this.colBorrowerName.HeaderText = "Borrower";
            this.colBorrowerName.FillWeight = 21F;
            this.colBorrowerName.MinimumWidth = 120;
            this.colBorrowerName.ReadOnly = true;

            this.colBorrowerName.SortMode =
                DataGridViewColumnSortMode.NotSortable;

            //
            // colProduct
            //
            this.colProduct.Name = "colProduct";

            this.colProduct.DataPropertyName =
                "ProductName";

            this.colProduct.HeaderText = "Product";
            this.colProduct.FillWeight = 19F;
            this.colProduct.MinimumWidth = 110;
            this.colProduct.ReadOnly = true;

            this.colProduct.SortMode =
                DataGridViewColumnSortMode.NotSortable;

            //
            // colRequestedAmount
            //
            this.colRequestedAmount.Name =
                "colRequestedAmount";

            this.colRequestedAmount.DataPropertyName =
                "RequestedAmount";

            this.colRequestedAmount.HeaderText = "Amount";
            this.colRequestedAmount.FillWeight = 14F;
            this.colRequestedAmount.MinimumWidth = 105;
            this.colRequestedAmount.ReadOnly = true;

            this.colRequestedAmount.DefaultCellStyle.Format =
                "\"₱\"#,##0.00";

            this.colRequestedAmount.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            this.colRequestedAmount.SortMode =
                DataGridViewColumnSortMode.NotSortable;

            //
            // colTermMonths
            //
            this.colTermMonths.Name =
                "colTermMonths";

            this.colTermMonths.DataPropertyName =
                "TermMonths";

            this.colTermMonths.HeaderText = "Term";
            this.colTermMonths.FillWeight = 9F;
            this.colTermMonths.MinimumWidth = 82;
            this.colTermMonths.ReadOnly = true;

            this.colTermMonths.DefaultCellStyle.Format = "0 'months'";

            this.colTermMonths.SortMode =
                DataGridViewColumnSortMode.NotSortable;

            //
            // colSubmittedAt
            //
            this.colSubmittedAt.Name = "colSubmittedAt";
            this.colSubmittedAt.DataPropertyName =
                "SubmittedAt";
            this.colSubmittedAt.HeaderText = "Submitted";
            this.colSubmittedAt.FillWeight = 12F;
            this.colSubmittedAt.MinimumWidth = 106;
            this.colSubmittedAt.ReadOnly = true;

            this.colSubmittedAt.DefaultCellStyle.Format = "MMM dd, yyyy";

            this.colSubmittedAt.SortMode =
                DataGridViewColumnSortMode.NotSortable;

            //
            // colSubmissionStatus
            //
            this.colSubmissionStatus.Name =
                "colSubmissionStatus";

            this.colSubmissionStatus.DataPropertyName =
                "SubmissionStatus";

            this.colSubmissionStatus.HeaderText = "Status";
            this.colSubmissionStatus.FillWeight = 12F;
            this.colSubmissionStatus.MinimumWidth = 112;
            this.colSubmissionStatus.ReadOnly = true;

            this.colSubmissionStatus.SortMode =
                DataGridViewColumnSortMode.NotSortable;

            //
            // lblRecordCount
            //
            this.lblRecordCount.Anchor = AnchorStyles.Left;

            this.lblRecordCount.LabelStyle =
                LabelStyle.Custom2;

            this.lblRecordCount.Name = "lblRecordCount";

            this.lblRecordCount.Values.Text =
                "0 submissions shown";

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
                this.lblSelectedSubmission, 0, 0);

            this.tableActions.Controls.Add(
                this.btnClearSelection, 1, 0);

            this.tableActions.Controls.Add(
                this.btnReviewSubmission, 2, 0);

            //
            // lblSelectedSubmission
            //
            this.lblSelectedSubmission.Anchor =
                AnchorStyles.Left;

            this.lblSelectedSubmission.LabelStyle =
                LabelStyle.Custom2;

            this.lblSelectedSubmission.Name =
                "lblSelectedSubmission";

            this.lblSelectedSubmission.Values.Text =
                "Select a submission to review.";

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
            // btnReviewSubmission
            //
            this.btnReviewSubmission.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.btnReviewSubmission.ButtonStyle =
                ButtonStyle.Standalone;

            this.btnReviewSubmission.Height = 38;

            this.btnReviewSubmission.Name =
                "btnReviewSubmission";

            this.btnReviewSubmission.Values.Text =
                "Review Submission";

            this.btnReviewSubmission.Enabled = false;
            this.btnReviewSubmission.TabIndex = 8;

            //
            // OnlineLoanSubmissionForm
            //
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;

            this.ClientSize = new Size(1148, 749);
            this.Font = new Font("Segoe UI", 9.75F);

            this.FormBorderStyle = FormBorderStyle.None;

            this.Controls.Add(this.panelBackground);

            this.Name = "OnlineLoanSubmissionForm";
            this.Text = "Online Loan Submissions";

            ((ISupportInitialize)this.panelBackground).EndInit();
            ((ISupportInitialize)this.cardTotal).EndInit();
            ((ISupportInitialize)this.cardSubmitted).EndInit();
            ((ISupportInitialize)this.cardUnderReview).EndInit();
            ((ISupportInitialize)this.cardConverted).EndInit();
            ((ISupportInitialize)this.panelRecords).EndInit();
            ((ISupportInitialize)this.cmbStatus).EndInit();
            ((ISupportInitialize)this.dgvSubmissions).EndInit();

            this.cardTotal.ResumeLayout(false);
            this.cardTotal.PerformLayout();

            this.cardSubmitted.ResumeLayout(false);
            this.cardSubmitted.PerformLayout();

            this.cardUnderReview.ResumeLayout(false);
            this.cardUnderReview.PerformLayout();

            this.cardConverted.ResumeLayout(false);
            this.cardConverted.PerformLayout();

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
        private KryptonLabel lblTitle;
        private KryptonLabel lblDescription;

        // Summary cards
        private KryptonTableLayoutPanel tableSummary;

        private KryptonPanel cardTotal;
        private KryptonPanel cardSubmitted;
        private KryptonPanel cardUnderReview;
        private KryptonPanel cardConverted;

        private KryptonLabel lblTotalTitle;
        private KryptonLabel lblSubmittedTitle;
        private KryptonLabel lblUnderReviewTitle;
        private KryptonLabel lblConvertedTitle;

        private KryptonLabel lblTotalCount;
        private KryptonLabel lblSubmittedCount;
        private KryptonLabel lblUnderReviewCount;
        private KryptonLabel lblConvertedCount;

        // Navigation tabs
        private KryptonTableLayoutPanel tableTabs;

        private KryptonCheckButton btnAllTab;
        private KryptonCheckButton btnOpenTab;
        private KryptonCheckButton btnHistoryTab;

        // Records
        private KryptonPanel panelRecords;
        private KryptonTableLayoutPanel tableRecords;

        // Filters
        private KryptonTableLayoutPanel tableFilters;

        private KryptonLabel lblSearch;
        private AppTextBox txtSearch;

        private KryptonLabel lblStatus;
        private AppComboBox cmbStatus;

        private KryptonButton btnRefresh;

        // Submissions grid
        private KryptonDataGridView dgvSubmissions;

        private KryptonDataGridViewTextBoxColumn colReferenceNumber;
        private KryptonDataGridViewTextBoxColumn colBorrowerName;
        private KryptonDataGridViewTextBoxColumn colProduct;
        private KryptonDataGridViewTextBoxColumn colRequestedAmount;
        private KryptonDataGridViewTextBoxColumn colTermMonths;
        private KryptonDataGridViewTextBoxColumn colSubmittedAt;
        private KryptonDataGridViewTextBoxColumn colSubmissionStatus;

        private KryptonLabel lblRecordCount;

        // Footer actions
        private KryptonTableLayoutPanel tableActions;

        private KryptonLabel lblSelectedSubmission;
        private KryptonButton btnClearSelection;
        private KryptonButton btnReviewSubmission;
    }
}

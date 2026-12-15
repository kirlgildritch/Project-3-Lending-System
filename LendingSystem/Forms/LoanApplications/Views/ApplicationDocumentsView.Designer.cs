
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;
using LendingSystem.Controls;
using LendingSystem.Theme;

namespace LendingSystem.Forms.LoanApplications.Views
{
    partial class ApplicationDocumentsView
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

            // Summary cards
            this.tableSummary = new KryptonTableLayoutPanel();

            this.cardRequired = new KryptonPanel();
            this.cardAccepted = new KryptonPanel();
            this.cardOutstanding = new KryptonPanel();

            this.lblRequiredTitle = new KryptonLabel();
            this.lblAcceptedTitle = new KryptonLabel();
            this.lblOutstandingTitle = new KryptonLabel();

            this.lblRequiredCount = new KryptonLabel();
            this.lblAcceptedCount = new KryptonLabel();
            this.lblOutstandingCount = new KryptonLabel();

            // Document requirements
            this.tableDocuments = new TableLayoutPanel();

            this.lblDocumentsTitle = new KryptonLabel();
            this.cmbDocumentFilter = new AppComboBox();
            this.lblDocumentProgress = new KryptonLabel();
            this.progressDocuments = new ProgressBar();

            this.dgvDocuments = new KryptonDataGridView();

            this.colDocumentName =
                new KryptonDataGridViewTextBoxColumn();

            this.colRequirement =
                new KryptonDataGridViewTextBoxColumn();

            this.colDocumentStatus =
                new KryptonDataGridViewTextBoxColumn();

            this.colSubmittedDate =
                new KryptonDataGridViewTextBoxColumn();

            this.lblDocumentSelection = new KryptonLabel();

            // Document review
            this.tableReview = new TableLayoutPanel();

            this.lblReviewTitle = new KryptonLabel();
            this.lblSelectedDocumentTitle = new KryptonLabel();
            this.lblSelectedDocument = new KryptonLabel();

            this.lblReviewStatus = new KryptonLabel();
            this.lblSubmittedDate = new KryptonLabel();

            this.cmbReviewStatus = new AppComboBox();
            this.dtpSubmittedDate = new LendingSystem.Controls.AppDateTimePicker();

            this.lblRemarks = new KryptonLabel();
            this.txtRemarks = new AppTextBox();

            this.tableReviewActions = new KryptonTableLayoutPanel();
            this.btnCancelReview = new KryptonButton();
            this.btnSaveReview = new KryptonButton();

            ((ISupportInitialize)(this.cardRequired)).BeginInit();
            ((ISupportInitialize)(this.cardAccepted)).BeginInit();
            ((ISupportInitialize)(this.cardOutstanding)).BeginInit();
            ((ISupportInitialize)(this.cmbDocumentFilter)).BeginInit();
            ((ISupportInitialize)(this.dgvDocuments)).BeginInit();
            ((ISupportInitialize)(this.cmbReviewStatus)).BeginInit();

            this.panelBackground.SuspendLayout();
            this.tableMain.SuspendLayout();
            this.tableSummary.SuspendLayout();

            this.cardRequired.SuspendLayout();
            this.cardAccepted.SuspendLayout();
            this.cardOutstanding.SuspendLayout();

            this.tableDocuments.SuspendLayout();
            this.tableReview.SuspendLayout();
            this.tableReviewActions.SuspendLayout();

            this.SuspendLayout();

            //
            // panelBackground
            //
            this.panelBackground.AutoScroll = true;
            this.panelBackground.BackColor = ThemeColors.Background;
            this.panelBackground.Dock = DockStyle.Fill;
            this.panelBackground.Padding = new Padding(4, 12, 4, 12);
            this.panelBackground.Name = "panelBackground";

            this.panelBackground.Controls.Add(this.tableMain);

            //
            // tableMain
            //
            this.tableMain.ColumnCount = 1;

            this.tableMain.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.tableMain.RowCount = 3;

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 108F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 330F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 340F));

            this.tableMain.Dock = DockStyle.Top;
            this.tableMain.Height = 778;
            this.tableMain.Margin = new Padding(0);
            this.tableMain.Name = "tableMain";

            this.tableMain.Controls.Add(
                this.tableSummary, 0, 0);

            this.tableMain.Controls.Add(
                this.tableDocuments, 0, 1);

            this.tableMain.Controls.Add(
                this.tableReview, 0, 2);

            //
            // tableSummary
            //
            this.tableSummary.ColumnCount = 3;

            this.tableSummary.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 33.33F));

            this.tableSummary.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 33.33F));

            this.tableSummary.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 33.34F));

            this.tableSummary.RowCount = 1;

            this.tableSummary.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableSummary.Dock = DockStyle.Fill;
            this.tableSummary.Margin = new Padding(0, 0, 0, 12);
            this.tableSummary.Name = "tableSummary";

            this.tableSummary.Controls.Add(
                this.cardRequired, 0, 0);

            this.tableSummary.Controls.Add(
                this.cardAccepted, 1, 0);

            this.tableSummary.Controls.Add(
                this.cardOutstanding, 2, 0);

            //
            // cardRequired
            //
            this.cardRequired.Dock = DockStyle.Fill;

            this.cardRequired.PanelBackStyle =
                PaletteBackStyle.PanelAlternate;

            this.cardRequired.Margin = new Padding(0, 0, 8, 0);
            this.cardRequired.Name = "cardRequired";

            this.cardRequired.Controls.Add(
                this.lblRequiredTitle);

            this.cardRequired.Controls.Add(
                this.lblRequiredCount);

            //
            // lblRequiredTitle
            //
            this.lblRequiredTitle.LabelStyle =
                LabelStyle.Custom2;

            this.lblRequiredTitle.Location = new Point(16, 14);
            this.lblRequiredTitle.Name = "lblRequiredTitle";

            this.lblRequiredTitle.Values.Text =
                "Required documents";

            //
            // lblRequiredCount
            //
            this.lblRequiredCount.LabelStyle =
                LabelStyle.BoldPanel;

            this.lblRequiredCount.Location = new Point(16, 39);
            this.lblRequiredCount.Name = "lblRequiredCount";
            this.lblRequiredCount.Values.Text = "—";

            //
            // cardAccepted
            //
            this.cardAccepted.Dock = DockStyle.Fill;

            this.cardAccepted.PanelBackStyle =
                PaletteBackStyle.PanelAlternate;

            this.cardAccepted.Margin = new Padding(4, 0, 4, 0);
            this.cardAccepted.Name = "cardAccepted";

            this.cardAccepted.Controls.Add(
                this.lblAcceptedTitle);

            this.cardAccepted.Controls.Add(
                this.lblAcceptedCount);

            //
            // lblAcceptedTitle
            //
            this.lblAcceptedTitle.LabelStyle =
                LabelStyle.Custom2;

            this.lblAcceptedTitle.Location = new Point(16, 14);
            this.lblAcceptedTitle.Name = "lblAcceptedTitle";
            this.lblAcceptedTitle.Values.Text = "Required accepted";

            //
            // lblAcceptedCount
            //
            this.lblAcceptedCount.LabelStyle =
                LabelStyle.BoldPanel;

            this.lblAcceptedCount.StateCommon.ShortText.Color1 =
                ThemeColors.Success;

            this.lblAcceptedCount.Location = new Point(16, 39);
            this.lblAcceptedCount.Name = "lblAcceptedCount";
            this.lblAcceptedCount.Values.Text = "—";

            //
            // cardOutstanding
            //
            this.cardOutstanding.Dock = DockStyle.Fill;

            this.cardOutstanding.PanelBackStyle =
                PaletteBackStyle.PanelAlternate;

            this.cardOutstanding.Margin =
                new Padding(8, 0, 0, 0);

            this.cardOutstanding.Name = "cardOutstanding";

            this.cardOutstanding.Controls.Add(
                this.lblOutstandingTitle);

            this.cardOutstanding.Controls.Add(
                this.lblOutstandingCount);

            //
            // lblOutstandingTitle
            //
            this.lblOutstandingTitle.LabelStyle =
                LabelStyle.Custom2;

            this.lblOutstandingTitle.Location =
                new Point(16, 14);

            this.lblOutstandingTitle.Name =
                "lblOutstandingTitle";

            this.lblOutstandingTitle.Values.Text =
                "Outstanding";

            //
            // lblOutstandingCount
            //
            this.lblOutstandingCount.LabelStyle =
                LabelStyle.BoldPanel;

            this.lblOutstandingCount.StateCommon.ShortText.Color1 =
                ThemeColors.Warning;

            this.lblOutstandingCount.Location =
                new Point(16, 39);

            this.lblOutstandingCount.Name =
                "lblOutstandingCount";

            this.lblOutstandingCount.Values.Text = "—";

            //
            // tableDocuments
            //
            this.tableDocuments.BackColor = ThemeColors.Surface;
            this.tableDocuments.ColumnCount = 2;

            this.tableDocuments.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 72F));

            this.tableDocuments.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 28F));

            this.tableDocuments.RowCount = 5;

            this.tableDocuments.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 34F));

            this.tableDocuments.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 26F));

            this.tableDocuments.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 18F));

            this.tableDocuments.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableDocuments.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 28F));

            this.tableDocuments.Dock = DockStyle.Fill;

            this.tableDocuments.Padding =
                new Padding(16, 12, 16, 12);

            this.tableDocuments.Margin =
                new Padding(0, 0, 0, 12);

            this.tableDocuments.Name = "tableDocuments";

            this.tableDocuments.Controls.Add(
                this.lblDocumentsTitle, 0, 0);

            this.tableDocuments.Controls.Add(
                this.cmbDocumentFilter, 1, 0);

            this.tableDocuments.Controls.Add(
                this.lblDocumentProgress, 0, 1);

            this.tableDocuments.SetColumnSpan(
                this.lblDocumentProgress, 2);

            this.tableDocuments.Controls.Add(
                this.progressDocuments, 0, 2);

            this.tableDocuments.SetColumnSpan(
                this.progressDocuments, 2);

            this.tableDocuments.Controls.Add(
                this.dgvDocuments, 0, 3);

            this.tableDocuments.SetColumnSpan(
                this.dgvDocuments, 2);

            this.tableDocuments.Controls.Add(
                this.lblDocumentSelection, 0, 4);

            this.tableDocuments.SetColumnSpan(
                this.lblDocumentSelection, 2);

            //
            // lblDocumentsTitle
            //
            this.lblDocumentsTitle.LabelStyle =
                LabelStyle.Custom1;

            this.lblDocumentsTitle.Dock = DockStyle.Fill;
            this.lblDocumentsTitle.Name = "lblDocumentsTitle";

            this.lblDocumentsTitle.Values.Text =
                "Document requirements";

            //
            // cmbDocumentFilter
            //
            this.cmbDocumentFilter.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.cmbDocumentFilter.DropDownStyle =
                ComboBoxStyle.DropDownList;

            this.cmbDocumentFilter.InputControlStyle =
                InputControlStyle.Custom1;

            this.cmbDocumentFilter.Items.AddRange(new object[] {
                "All documents",
                "Required outstanding"});

            this.cmbDocumentFilter.Margin = new Padding(3, 2, 3, 2);
            this.cmbDocumentFilter.Name = "cmbDocumentFilter";
            this.cmbDocumentFilter.TabIndex = 0;

            //
            // lblDocumentProgress
            //
            this.lblDocumentProgress.LabelStyle =
                LabelStyle.Custom2;

            this.lblDocumentProgress.Dock = DockStyle.Fill;
            this.lblDocumentProgress.Name = "lblDocumentProgress";

            this.lblDocumentProgress.Values.Text =
                "Document requirements not loaded.";

            //
            // progressDocuments
            //
            this.progressDocuments.Dock = DockStyle.Fill;
            this.progressDocuments.Minimum = 0;
            this.progressDocuments.Maximum = 100;
            this.progressDocuments.Value = 0;
            this.progressDocuments.Style = ProgressBarStyle.Continuous;
            this.progressDocuments.Margin = new Padding(3, 3, 3, 7);
            this.progressDocuments.Name = "progressDocuments";

            //
            // dgvDocuments
            //
            this.dgvDocuments.AllowUserToAddRows = false;
            this.dgvDocuments.AllowUserToDeleteRows = false;
            this.dgvDocuments.AllowUserToResizeRows = false;
            this.dgvDocuments.AllowUserToResizeColumns = false;

            this.dgvDocuments.AutoGenerateColumns = false;

            this.dgvDocuments.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            this.dgvDocuments.BorderStyle = BorderStyle.None;
            this.dgvDocuments.Dock = DockStyle.Fill;
            this.dgvDocuments.MultiSelect = false;
            this.dgvDocuments.ReadOnly = true;
            this.dgvDocuments.RowHeadersVisible = false;
            this.dgvDocuments.RowTemplate.Height = 36;

            this.dgvDocuments.ColumnHeadersHeight = 36;

            this.dgvDocuments.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            this.dgvDocuments.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            this.dgvDocuments.Margin =
                new Padding(3, 8, 3, 3);

            this.dgvDocuments.Name = "dgvDocuments";
            this.dgvDocuments.TabIndex = 0;

            this.dgvDocuments.Columns.AddRange(
                new DataGridViewColumn[]
                {
                    this.colDocumentName,
                    this.colRequirement,
                    this.colDocumentStatus,
                    this.colSubmittedDate
                });

            //
            // colDocumentName
            //
            this.colDocumentName.HeaderText = "Document";
            this.colDocumentName.DataPropertyName = "DocumentName";
            this.colDocumentName.Name = "colDocumentName";
            this.colDocumentName.FillWeight = 36F;
            this.colDocumentName.MinimumWidth = 140;
            this.colDocumentName.ReadOnly = true;

            //
            // colRequirement
            //
            this.colRequirement.HeaderText = "Requirement";
            this.colRequirement.DataPropertyName = "IsRequired";
            this.colRequirement.Name = "colRequirement";
            this.colRequirement.FillWeight = 19F;
            this.colRequirement.MinimumWidth = 100;
            this.colRequirement.ReadOnly = true;

            //
            // colDocumentStatus
            //
            this.colDocumentStatus.HeaderText = "Status";
            this.colDocumentStatus.DataPropertyName = "ReviewStatus";
            this.colDocumentStatus.Name = "colDocumentStatus";
            this.colDocumentStatus.FillWeight = 23F;
            this.colDocumentStatus.MinimumWidth = 110;
            this.colDocumentStatus.ReadOnly = true;

            //
            // colSubmittedDate
            //
            this.colSubmittedDate.HeaderText = "Submitted date";
            this.colSubmittedDate.DataPropertyName = "SubmittedAt";
            this.colSubmittedDate.Name = "colSubmittedDate";
            this.colSubmittedDate.FillWeight = 22F;
            this.colSubmittedDate.MinimumWidth = 110;
            this.colSubmittedDate.ReadOnly = true;

            this.colSubmittedDate.DefaultCellStyle.Format =
                "MMM dd, yyyy";

            this.colSubmittedDate.DefaultCellStyle.NullValue = "—";

            //
            // lblDocumentSelection
            //
            this.lblDocumentSelection.LabelStyle =
                LabelStyle.Custom2;

            this.lblDocumentSelection.Dock = DockStyle.Fill;
            this.lblDocumentSelection.Name = "lblDocumentSelection";

            this.lblDocumentSelection.Values.Text =
                "Select a document to review its submission status.";

            //
            // tableReview
            //
            this.tableReview.BackColor = ThemeColors.Surface;
            this.tableReview.ColumnCount = 2;

            this.tableReview.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            this.tableReview.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            this.tableReview.RowCount = 8;

            this.tableReview.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 36F));

            this.tableReview.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F));

            this.tableReview.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 32F));

            this.tableReview.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F));

            this.tableReview.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 44F));

            this.tableReview.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F));

            this.tableReview.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableReview.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 48F));

            this.tableReview.Dock = DockStyle.Fill;
            this.tableReview.Padding = new Padding(16, 12, 16, 12);
            this.tableReview.Margin = new Padding(0);
            this.tableReview.Name = "tableReview";

            //
            // lblReviewTitle
            //
            this.lblReviewTitle.LabelStyle =
                LabelStyle.Custom1;

            this.lblReviewTitle.Dock = DockStyle.Fill;
            this.lblReviewTitle.Name = "lblReviewTitle";
            this.lblReviewTitle.Values.Text = "Document review";

            //
            // lblSelectedDocumentTitle
            //
            this.lblSelectedDocumentTitle.LabelStyle =
                LabelStyle.Custom2;

            this.lblSelectedDocumentTitle.Dock = DockStyle.Fill;

            this.lblSelectedDocumentTitle.Name =
                "lblSelectedDocumentTitle";

            this.lblSelectedDocumentTitle.Values.Text =
                "Selected document";

            //
            // lblSelectedDocument
            //
            this.lblSelectedDocument.LabelStyle =
                LabelStyle.Custom1;

            this.lblSelectedDocument.Dock = DockStyle.Fill;
            this.lblSelectedDocument.Name = "lblSelectedDocument";

            this.lblSelectedDocument.Values.Text =
                "No document selected";

            //
            // lblReviewStatus
            //
            this.lblReviewStatus.LabelStyle =
                LabelStyle.Custom2;

            this.lblReviewStatus.Dock = DockStyle.Fill;
            this.lblReviewStatus.Name = "lblReviewStatus";
            this.lblReviewStatus.Values.Text = "Review status";

            //
            // cmbReviewStatus
            //
            this.cmbReviewStatus.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.cmbReviewStatus.DropDownStyle =
                ComboBoxStyle.DropDownList;

            this.cmbReviewStatus.InputControlStyle =
                InputControlStyle.Custom1;

            this.cmbReviewStatus.Margin =
                new Padding(3, 3, 12, 3);

            this.cmbReviewStatus.Name = "cmbReviewStatus";
            this.cmbReviewStatus.Enabled = false;
            this.cmbReviewStatus.TabIndex = 1;

            //
            // lblSubmittedDate
            //
            this.lblSubmittedDate.LabelStyle =
                LabelStyle.Custom2;

            this.lblSubmittedDate.Dock = DockStyle.Fill;
            this.lblSubmittedDate.Name = "lblSubmittedDate";

            this.lblSubmittedDate.Values.Text =
                "Submitted date";

            //
            // dtpSubmittedDate
            //
            this.dtpSubmittedDate.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.dtpSubmittedDate.Format =
                DateTimePickerFormat.Custom;

            this.dtpSubmittedDate.CustomFormat =
                "MMM dd, yyyy";

            this.dtpSubmittedDate.ShowCheckBox = true;
            this.dtpSubmittedDate.Checked = false;
            this.dtpSubmittedDate.Margin = new Padding(3);
            this.dtpSubmittedDate.Name = "dtpSubmittedDate";
            this.dtpSubmittedDate.Enabled = false;
            this.dtpSubmittedDate.TabIndex = 2;

            //
            // lblRemarks
            //
            this.lblRemarks.LabelStyle =
                LabelStyle.Custom2;

            this.lblRemarks.Dock = DockStyle.Fill;
            this.lblRemarks.Name = "lblRemarks";
            this.lblRemarks.Values.Text = "Remarks";

            //
            // txtRemarks
            //
            this.txtRemarks.Dock = DockStyle.Fill;
            this.txtRemarks.Multiline = true;
            this.txtRemarks.MaxLength = 255;

            this.txtRemarks.InputControlStyle =
                InputControlStyle.Custom1;

            this.txtRemarks.ScrollBars = ScrollBars.Vertical;
            this.txtRemarks.Margin = new Padding(3);
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Enabled = false;
            this.txtRemarks.TabIndex = 3;

            //
            // tableReviewActions
            //
            this.tableReviewActions.ColumnCount = 3;

            this.tableReviewActions.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.tableReviewActions.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 110F));

            this.tableReviewActions.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 150F));

            this.tableReviewActions.RowCount = 1;

            this.tableReviewActions.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableReviewActions.Dock = DockStyle.Fill;
            this.tableReviewActions.Margin = new Padding(0);
            this.tableReviewActions.Name = "tableReviewActions";

            this.tableReviewActions.Controls.Add(
                this.btnCancelReview, 1, 0);

            this.tableReviewActions.Controls.Add(
                this.btnSaveReview, 2, 0);

            //
            // btnCancelReview
            //
            this.btnCancelReview.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.btnCancelReview.ButtonStyle =
                ButtonStyle.Alternate;

            this.btnCancelReview.Size = new Size(104, 38);
            this.btnCancelReview.Name = "btnCancelReview";
            this.btnCancelReview.Values.Text = "Cancel";
            this.btnCancelReview.Enabled = false;
            this.btnCancelReview.TabIndex = 4;

            //
            // btnSaveReview
            //
            this.btnSaveReview.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.btnSaveReview.ButtonStyle =
                ButtonStyle.Standalone;

            this.btnSaveReview.Size = new Size(144, 38);
            this.btnSaveReview.Name = "btnSaveReview";
            this.btnSaveReview.Values.Text = "Save Review";
            this.btnSaveReview.Enabled = false;
            this.btnSaveReview.TabIndex = 5;

            //
            // Add review controls
            //
            this.tableReview.Controls.Add(
                this.lblReviewTitle, 0, 0);

            this.tableReview.SetColumnSpan(
                this.lblReviewTitle, 2);

            this.tableReview.Controls.Add(
                this.lblSelectedDocumentTitle, 0, 1);

            this.tableReview.SetColumnSpan(
                this.lblSelectedDocumentTitle, 2);

            this.tableReview.Controls.Add(
                this.lblSelectedDocument, 0, 2);

            this.tableReview.SetColumnSpan(
                this.lblSelectedDocument, 2);

            this.tableReview.Controls.Add(
                this.lblReviewStatus, 0, 3);

            this.tableReview.Controls.Add(
                this.lblSubmittedDate, 1, 3);

            this.tableReview.Controls.Add(
                this.cmbReviewStatus, 0, 4);

            this.tableReview.Controls.Add(
                this.dtpSubmittedDate, 1, 4);

            this.tableReview.Controls.Add(
                this.lblRemarks, 0, 5);

            this.tableReview.SetColumnSpan(
                this.lblRemarks, 2);

            this.tableReview.Controls.Add(
                this.txtRemarks, 0, 6);

            this.tableReview.SetColumnSpan(
                this.txtRemarks, 2);

            this.tableReview.Controls.Add(
                this.tableReviewActions, 0, 7);

            this.tableReview.SetColumnSpan(
                this.tableReviewActions, 2);

            //
            // ApplicationDocumentsView
            //
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = ThemeColors.Background;
            this.Font = new Font("Segoe UI", 9.75F);

            this.Controls.Add(this.panelBackground);

            this.Name = "ApplicationDocumentsView";
            this.Size = new Size(1050, 640);

            ((ISupportInitialize)(this.cardRequired)).EndInit();
            ((ISupportInitialize)(this.cardAccepted)).EndInit();
            ((ISupportInitialize)(this.cardOutstanding)).EndInit();
            ((ISupportInitialize)(this.cmbDocumentFilter)).EndInit();
            ((ISupportInitialize)(this.dgvDocuments)).EndInit();
            ((ISupportInitialize)(this.cmbReviewStatus)).EndInit();

            this.cardRequired.ResumeLayout(false);
            this.cardRequired.PerformLayout();

            this.cardAccepted.ResumeLayout(false);
            this.cardAccepted.PerformLayout();

            this.cardOutstanding.ResumeLayout(false);
            this.cardOutstanding.PerformLayout();

            this.tableDocuments.ResumeLayout(false);
            this.tableDocuments.PerformLayout();

            this.tableReviewActions.ResumeLayout(false);

            this.tableReview.ResumeLayout(false);
            this.tableReview.PerformLayout();

            this.tableSummary.ResumeLayout(false);
            this.tableMain.ResumeLayout(false);
            this.panelBackground.ResumeLayout(false);

            this.ResumeLayout(false);
        }

        #endregion

        private Panel panelBackground;
        private KryptonTableLayoutPanel tableMain;

        // Summary cards
        private KryptonTableLayoutPanel tableSummary;

        private KryptonPanel cardRequired;
        private KryptonPanel cardAccepted;
        private KryptonPanel cardOutstanding;

        private KryptonLabel lblRequiredTitle;
        private KryptonLabel lblAcceptedTitle;
        private KryptonLabel lblOutstandingTitle;

        private KryptonLabel lblRequiredCount;
        private KryptonLabel lblAcceptedCount;
        private KryptonLabel lblOutstandingCount;

        // Document requirements
        private TableLayoutPanel tableDocuments;

        private KryptonLabel lblDocumentsTitle;
        private AppComboBox cmbDocumentFilter;
        private KryptonLabel lblDocumentProgress;

        private ProgressBar progressDocuments;

        private KryptonDataGridView dgvDocuments;

        private KryptonDataGridViewTextBoxColumn colDocumentName;
        private KryptonDataGridViewTextBoxColumn colRequirement;
        private KryptonDataGridViewTextBoxColumn colDocumentStatus;
        private KryptonDataGridViewTextBoxColumn colSubmittedDate;

        private KryptonLabel lblDocumentSelection;

        // Document review
        private TableLayoutPanel tableReview;

        private KryptonLabel lblReviewTitle;
        private KryptonLabel lblSelectedDocumentTitle;
        private KryptonLabel lblSelectedDocument;

        private KryptonLabel lblReviewStatus;
        private KryptonLabel lblSubmittedDate;

        private AppComboBox cmbReviewStatus;
        private LendingSystem.Controls.AppDateTimePicker dtpSubmittedDate;

        private KryptonLabel lblRemarks;
        private AppTextBox txtRemarks;

        private KryptonTableLayoutPanel tableReviewActions;

        private KryptonButton btnCancelReview;
        private KryptonButton btnSaveReview;
    }
}


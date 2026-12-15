using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;
using LendingSystem.Controls;
using LendingSystem.Theme;

namespace LendingSystem.Forms
{
    partial class PaymentHistoryForm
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
            this.tableHeader = new KryptonTableLayoutPanel();
            this.lblTitle = new KryptonLabel();
            this.lblDescription = new KryptonLabel();
            this.panelRecords = new KryptonPanel();
            this.tableRecords = new KryptonTableLayoutPanel();
            this.tableFilters = new KryptonTableLayoutPanel();
            this.lblSearch = new KryptonLabel();
            this.txtSearch = new AppTextBox();
            this.btnRefresh = new KryptonButton();
            this.dgvPaymentHistory = new KryptonDataGridView();
            this.colPaymentId = new KryptonDataGridViewTextBoxColumn();
            this.colLoanId = new KryptonDataGridViewTextBoxColumn();
            this.colBorrower = new KryptonDataGridViewTextBoxColumn();
            this.colPaymentDate = new KryptonDataGridViewTextBoxColumn();
            this.colPaymentAmount = new KryptonDataGridViewTextBoxColumn();
            this.colPaymentMethod = new KryptonDataGridViewTextBoxColumn();
            this.colReferenceNumber = new KryptonDataGridViewTextBoxColumn();
            this.colProcessedBy = new KryptonDataGridViewTextBoxColumn();
            this.lblRecordCount = new KryptonLabel();
            this.tableActions = new KryptonTableLayoutPanel();
            this.lblSelectedPayment = new KryptonLabel();
            this.btnClearSelection = new KryptonButton();
            this.btnViewPaymentDetails = new KryptonButton();
            this.btnClose = new KryptonButton();

            ((ISupportInitialize)(this.panelBackground)).BeginInit();
            ((ISupportInitialize)(this.panelRecords)).BeginInit();
            ((ISupportInitialize)(this.dgvPaymentHistory)).BeginInit();
            this.panelBackground.SuspendLayout();
            this.tableMain.SuspendLayout();
            this.tableHeader.SuspendLayout();
            this.panelRecords.SuspendLayout();
            this.tableRecords.SuspendLayout();
            this.tableFilters.SuspendLayout();
            this.tableActions.SuspendLayout();
            this.SuspendLayout();

            // panelBackground
            this.panelBackground.Dock = DockStyle.Fill;
            this.panelBackground.Name = "panelBackground";
            this.panelBackground.Padding = new Padding(24);
            this.panelBackground.PanelBackStyle = PaletteBackStyle.PanelClient;
            this.panelBackground.Controls.Add(this.tableMain);

            // Main layout
            this.tableMain.ColumnCount = 1;
            this.tableMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tableMain.RowCount = 2;
            this.tableMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            this.tableMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tableMain.Dock = DockStyle.Fill;
            this.tableMain.Margin = new Padding(0);
            this.tableMain.Name = "tableMain";
            this.tableMain.Controls.Add(this.tableHeader, 0, 0);
            this.tableMain.Controls.Add(this.panelRecords, 0, 1);

            // Header
            this.tableHeader.ColumnCount = 1;
            this.tableHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tableHeader.RowCount = 2;
            this.tableHeader.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            this.tableHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tableHeader.Dock = DockStyle.Fill;
            this.tableHeader.Margin = new Padding(0);
            this.tableHeader.Name = "tableHeader";
            this.tableHeader.Controls.Add(this.lblTitle, 0, 0);
            this.tableHeader.Controls.Add(this.lblDescription, 0, 1);

            this.lblTitle.Anchor = AnchorStyles.Left;
            this.lblTitle.LabelStyle = LabelStyle.TitlePanel;
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Values.Text = "Payment History";

            this.lblDescription.Anchor = AnchorStyles.Left;
            this.lblDescription.LabelStyle = LabelStyle.Custom2;
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Values.Text =
                "Review recorded payments and open a transaction for its full details.";

            // Records panel
            this.panelRecords.Dock = DockStyle.Fill;
            this.panelRecords.Margin = new Padding(0);
            this.panelRecords.Name = "panelRecords";
            this.panelRecords.Padding = new Padding(12);
            this.panelRecords.PanelBackStyle = PaletteBackStyle.PanelAlternate;
            this.panelRecords.Controls.Add(this.tableRecords);

            this.tableRecords.ColumnCount = 1;
            this.tableRecords.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tableRecords.RowCount = 4;
            this.tableRecords.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            this.tableRecords.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tableRecords.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            this.tableRecords.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            this.tableRecords.Dock = DockStyle.Fill;
            this.tableRecords.Margin = new Padding(0);
            this.tableRecords.Name = "tableRecords";
            this.tableRecords.Controls.Add(this.tableFilters, 0, 0);
            this.tableRecords.Controls.Add(this.dgvPaymentHistory, 0, 1);
            this.tableRecords.Controls.Add(this.lblRecordCount, 0, 2);
            this.tableRecords.Controls.Add(this.tableActions, 0, 3);

            // Search / refresh
            this.tableFilters.ColumnCount = 3;
            this.tableFilters.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 65F));
            this.tableFilters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tableFilters.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            this.tableFilters.RowCount = 1;
            this.tableFilters.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tableFilters.Dock = DockStyle.Fill;
            this.tableFilters.Margin = new Padding(0);
            this.tableFilters.Name = "tableFilters";
            this.tableFilters.Size = new Size(1076, 58);
            this.tableFilters.Controls.Add(this.lblSearch, 0, 0);
            this.tableFilters.Controls.Add(this.txtSearch, 1, 0);
            this.tableFilters.Controls.Add(this.btnRefresh, 2, 0);

            this.lblSearch.Anchor = AnchorStyles.Left;
            this.lblSearch.LabelStyle = LabelStyle.NormalPanel;
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Values.Text = "Search";

            this.txtSearch.CueHint.CueHintText =
                "Search payment ID, loan ID, borrower, or reference...";
            this.txtSearch.CueHint.Padding = new Padding(0);
            this.txtSearch.CueHint.TextH = PaletteRelativeAlign.Near;
            this.txtSearch.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.txtSearch.InputControlStyle = InputControlStyle.Custom1;
            this.txtSearch.Margin = new Padding(3, 3, 12, 3);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.TabIndex = 0;

            this.btnRefresh.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.btnRefresh.ButtonStyle = ButtonStyle.Alternate;
            this.btnRefresh.Height = 38;
            this.btnRefresh.Margin = new Padding(0, 2, 0, 2);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Values.Text = "Refresh";

            // Read-only payment history table
            this.dgvPaymentHistory.AllowUserToAddRows = false;
            this.dgvPaymentHistory.AllowUserToDeleteRows = false;
            this.dgvPaymentHistory.AllowUserToResizeColumns = false;
            this.dgvPaymentHistory.AllowUserToResizeRows = false;
            this.dgvPaymentHistory.AutoGenerateColumns = false;
            this.dgvPaymentHistory.AutoGenerateKryptonColumns = false;
            this.dgvPaymentHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPaymentHistory.BorderStyle = BorderStyle.None;
            this.dgvPaymentHistory.ColumnHeadersHeight = 38;
            this.dgvPaymentHistory.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvPaymentHistory.Columns.AddRange(new DataGridViewColumn[]
            {
                this.colPaymentId,
                this.colLoanId,
                this.colBorrower,
                this.colPaymentDate,
                this.colPaymentAmount,
                this.colPaymentMethod,
                this.colReferenceNumber,
                this.colProcessedBy
            });
            this.dgvPaymentHistory.Dock = DockStyle.Fill;
            this.dgvPaymentHistory.MultiSelect = false;
            this.dgvPaymentHistory.Name = "dgvPaymentHistory";
            this.dgvPaymentHistory.ReadOnly = true;
            this.dgvPaymentHistory.RowHeadersVisible = false;
            this.dgvPaymentHistory.RowTemplate.Height = 38;
            this.dgvPaymentHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvPaymentHistory.TabIndex = 2;

            this.colPaymentId.DataPropertyName = "PaymentId";
            this.colPaymentId.HeaderText = "Payment ID";
            this.colPaymentId.Name = "colPaymentId";
            this.colPaymentId.MinimumWidth = 82;
            this.colPaymentId.FillWeight = 9F;
            this.colPaymentId.ReadOnly = true;
            this.colPaymentId.SortMode = DataGridViewColumnSortMode.NotSortable;

            this.colLoanId.DataPropertyName = "LoanId";
            this.colLoanId.HeaderText = "Loan ID";
            this.colLoanId.Name = "colLoanId";
            this.colLoanId.MinimumWidth = 75;
            this.colLoanId.FillWeight = 8F;
            this.colLoanId.ReadOnly = true;
            this.colLoanId.SortMode = DataGridViewColumnSortMode.NotSortable;

            this.colBorrower.DataPropertyName = "BorrowerName";
            this.colBorrower.HeaderText = "Borrower";
            this.colBorrower.Name = "colBorrower";
            this.colBorrower.MinimumWidth = 145;
            this.colBorrower.FillWeight = 22F;
            this.colBorrower.ReadOnly = true;
            this.colBorrower.SortMode = DataGridViewColumnSortMode.NotSortable;

            this.colPaymentDate.DataPropertyName = "PaymentDate";
            this.colPaymentDate.DefaultCellStyle.Format = "g";
            this.colPaymentDate.HeaderText = "Payment date";
            this.colPaymentDate.Name = "colPaymentDate";
            this.colPaymentDate.MinimumWidth = 145;
            this.colPaymentDate.FillWeight = 18F;
            this.colPaymentDate.ReadOnly = true;
            this.colPaymentDate.SortMode = DataGridViewColumnSortMode.NotSortable;

            this.colPaymentAmount.DataPropertyName = "PaymentAmount";
            this.colPaymentAmount.DefaultCellStyle.Format = "\"₱\"#,##0.00";
            this.colPaymentAmount.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.colPaymentAmount.HeaderText = "Amount";
            this.colPaymentAmount.Name = "colPaymentAmount";
            this.colPaymentAmount.MinimumWidth = 115;
            this.colPaymentAmount.FillWeight = 14F;
            this.colPaymentAmount.ReadOnly = true;
            this.colPaymentAmount.SortMode = DataGridViewColumnSortMode.NotSortable;

            this.colPaymentMethod.DataPropertyName = "PaymentMethod";
            this.colPaymentMethod.HeaderText = "Method";
            this.colPaymentMethod.Name = "colPaymentMethod";
            this.colPaymentMethod.MinimumWidth = 105;
            this.colPaymentMethod.FillWeight = 12F;
            this.colPaymentMethod.ReadOnly = true;
            this.colPaymentMethod.SortMode = DataGridViewColumnSortMode.NotSortable;

            this.colReferenceNumber.DataPropertyName = "ReferenceNumber";
            this.colReferenceNumber.HeaderText = "Reference";
            this.colReferenceNumber.Name = "colReferenceNumber";
            this.colReferenceNumber.MinimumWidth = 110;
            this.colReferenceNumber.FillWeight = 12F;
            this.colReferenceNumber.ReadOnly = true;
            this.colReferenceNumber.SortMode = DataGridViewColumnSortMode.NotSortable;

            this.colProcessedBy.DataPropertyName = "ProcessedBy";
            this.colProcessedBy.HeaderText = "Processed by";
            this.colProcessedBy.Name = "colProcessedBy";
            this.colProcessedBy.MinimumWidth = 120;
            this.colProcessedBy.FillWeight = 15F;
            this.colProcessedBy.ReadOnly = true;
            this.colProcessedBy.SortMode = DataGridViewColumnSortMode.NotSortable;

            this.lblRecordCount.Dock = DockStyle.Fill;
            this.lblRecordCount.LabelStyle = LabelStyle.Custom2;
            this.lblRecordCount.Name = "lblRecordCount";
            this.lblRecordCount.Values.Text = "0 payments shown.";

            // Bottom actions
            this.tableActions.ColumnCount = 4;
            this.tableActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tableActions.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140F));
            this.tableActions.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 185F));
            this.tableActions.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            this.tableActions.RowCount = 1;
            this.tableActions.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tableActions.Dock = DockStyle.Fill;
            this.tableActions.Margin = new Padding(0);
            this.tableActions.Name = "tableActions";
            this.tableActions.Controls.Add(this.lblSelectedPayment, 0, 0);
            this.tableActions.Controls.Add(this.btnClearSelection, 1, 0);
            this.tableActions.Controls.Add(this.btnViewPaymentDetails, 2, 0);
            this.tableActions.Controls.Add(this.btnClose, 3, 0);

            this.lblSelectedPayment.Anchor = AnchorStyles.Left;
            this.lblSelectedPayment.LabelStyle = LabelStyle.Custom2;
            this.lblSelectedPayment.Name = "lblSelectedPayment";
            this.lblSelectedPayment.Values.Text = "Select a payment to view its details.";

            this.btnClearSelection.ButtonStyle = ButtonStyle.Alternate;
            this.btnClearSelection.Dock = DockStyle.Fill;
            this.btnClearSelection.Enabled = false;
            this.btnClearSelection.Margin = new Padding(4, 2, 6, 2);
            this.btnClearSelection.Name = "btnClearSelection";
            this.btnClearSelection.TabIndex = 3;
            this.btnClearSelection.Values.Text = "Clear Selection";

            this.btnViewPaymentDetails.ButtonStyle = ButtonStyle.Standalone;
            this.btnViewPaymentDetails.Dock = DockStyle.Fill;
            this.btnViewPaymentDetails.Enabled = false;
            this.btnViewPaymentDetails.Margin = new Padding(0, 2, 6, 2);
            this.btnViewPaymentDetails.Name = "btnViewPaymentDetails";
            this.btnViewPaymentDetails.TabIndex = 4;
            this.btnViewPaymentDetails.Values.Text = "View Payment Details";

            this.btnClose.ButtonStyle = ButtonStyle.Alternate;
            this.btnClose.Dock = DockStyle.Fill;
            this.btnClose.Margin = new Padding(0, 2, 0, 2);
            this.btnClose.Name = "btnClose";
            this.btnClose.TabIndex = 5;
            this.btnClose.Values.Text = "Close";

            // PaymentHistoryForm
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = ThemeColors.Background;
            this.ClientSize = new Size(1148, 749);
            this.Font = new Font("Segoe UI", 9.75F);
            this.Controls.Add(this.panelBackground);
            this.FormBorderStyle = FormBorderStyle.None;
            this.Name = "PaymentHistoryForm";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Payment History";

            ((ISupportInitialize)(this.panelBackground)).EndInit();
            ((ISupportInitialize)(this.panelRecords)).EndInit();
            ((ISupportInitialize)(this.dgvPaymentHistory)).EndInit();
            this.panelBackground.ResumeLayout(false);
            this.tableMain.ResumeLayout(false);
            this.tableHeader.ResumeLayout(false);
            this.panelRecords.ResumeLayout(false);
            this.tableRecords.ResumeLayout(false);
            this.tableFilters.ResumeLayout(false);
            this.tableFilters.PerformLayout();
            this.tableActions.ResumeLayout(false);
            this.tableActions.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private KryptonPanel panelBackground;
        private KryptonTableLayoutPanel tableMain;
        private KryptonTableLayoutPanel tableHeader;
        private KryptonLabel lblTitle;
        private KryptonLabel lblDescription;
        private KryptonPanel panelRecords;
        private KryptonTableLayoutPanel tableRecords;
        private KryptonTableLayoutPanel tableFilters;
        private KryptonLabel lblSearch;
        private AppTextBox txtSearch;
        private KryptonButton btnRefresh;
        private KryptonDataGridView dgvPaymentHistory;
        private KryptonDataGridViewTextBoxColumn colPaymentId;
        private KryptonDataGridViewTextBoxColumn colLoanId;
        private KryptonDataGridViewTextBoxColumn colBorrower;
        private KryptonDataGridViewTextBoxColumn colPaymentDate;
        private KryptonDataGridViewTextBoxColumn colPaymentAmount;
        private KryptonDataGridViewTextBoxColumn colPaymentMethod;
        private KryptonDataGridViewTextBoxColumn colReferenceNumber;
        private KryptonDataGridViewTextBoxColumn colProcessedBy;
        private KryptonLabel lblRecordCount;
        private KryptonTableLayoutPanel tableActions;
        private KryptonLabel lblSelectedPayment;
        private KryptonButton btnClearSelection;
        private KryptonButton btnViewPaymentDetails;
        private KryptonButton btnClose;
    }
}

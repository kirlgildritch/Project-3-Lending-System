
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;
using LendingSystem.Controls;
using LendingSystem.Theme;

namespace LendingSystem.Forms
{
    partial class RecordPaymentForm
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
            this.panelBackground = new Panel();
            this.tableMain = new TableLayoutPanel();

            // Header
            this.tableHeader = new TableLayoutPanel();
            this.btnBack = new KryptonButton();
            this.lblTitle = new KryptonLabel();
            this.lblLoanDescription = new KryptonLabel();
            this.lblLoanStatus = new KryptonLabel();

            // Summary cards
            this.tableSummary = new TableLayoutPanel();

            this.cardLoanAmount = new KryptonPanel();
            this.cardOutstandingBalance = new KryptonPanel();
            this.cardNextInstallment = new KryptonPanel();

            this.lblLoanAmountTitle = new KryptonLabel();
            this.lblOutstandingBalanceTitle = new KryptonLabel();
            this.lblNextInstallmentTitle = new KryptonLabel();

            this.lblLoanAmount = new KryptonLabel();
            this.lblOutstandingBalance = new KryptonLabel();
            this.lblNextInstallment = new KryptonLabel();

            // Selected loan details
            this.tableLoanDetails = new TableLayoutPanel();
            this.lblLoanDetailsTitle = new KryptonLabel();

            this.lblLoanIdField = new KryptonLabel();
            this.lblCustomerName = new KryptonLabel();
            this.lblCustomerContactNumber = new KryptonLabel();
            this.lblLoanAmountField = new KryptonLabel();
            this.lblOutstandingBalanceField = new KryptonLabel();
            this.lblOutstandingPenaltiesField = new KryptonLabel();
            this.lblLoanStatusField = new KryptonLabel();

            this.txtLoanId = new AppTextBox();
            this.txtCustomerName = new AppTextBox();
            this.txtCustomerContactNumber = new AppTextBox();
            this.txtLoanAmount = new AppTextBox();
            this.txtOutstandingBalance = new AppTextBox();
            this.txtOutstandingPenalties = new AppTextBox();
            this.txtLoanStatus = new AppTextBox();

            // Repayment schedule
            this.tableSchedules = new TableLayoutPanel();
            this.lblPaymentSchedules = new KryptonLabel();
            this.lblScheduleDescription = new KryptonLabel();
            this.dgvPaymentSchedules = new KryptonDataGridView();

            // Payment information
            this.tablePaymentInformation = new TableLayoutPanel();
            this.lblPaymentInformationTitle = new KryptonLabel();

            this.lblPaymentAmount = new KryptonLabel();
            this.numPaymentAmount = new NumericUpDown();

            this.lblPaymentMethod = new KryptonLabel();
            this.cmbPaymentMethod = new AppComboBox();

            this.lblPaymentDate = new KryptonLabel();
            this.dtpPaymentDate = new LendingSystem.Controls.AppDateTimePicker();

            this.lblReferenceNumber = new KryptonLabel();
            this.txtReferenceNumber = new AppTextBox();

            this.lblRemarks = new KryptonLabel();
            this.txtRemarks = new AppTextBox();

            this.btnPreviewAllocation = new KryptonButton();

            // Allocation preview
            this.tableAllocationPreview = new TableLayoutPanel();

            this.lblAllocationTitle = new KryptonLabel();
            this.lblAllocationDescription = new KryptonLabel();
            this.dgvAllocationPreview = new KryptonDataGridView();

            this.lblTotalAllocated = new KryptonLabel();
            this.lblPenaltyAllocated = new KryptonLabel();
            this.lblProjectedBalance = new KryptonLabel();
            this.lblPreviewStatus = new KryptonLabel();

            // Footer
            this.tableActions = new TableLayoutPanel();

            this.lblPaymentNotice = new KryptonLabel();
            this.btnCancel = new KryptonButton();
            this.btnProcessPayment = new KryptonButton();

            ((ISupportInitialize)this.dgvPaymentSchedules).BeginInit();
            ((ISupportInitialize)this.dgvAllocationPreview).BeginInit();
            ((ISupportInitialize)this.numPaymentAmount).BeginInit();
            ((ISupportInitialize)this.cmbPaymentMethod).BeginInit();

            this.panelBackground.SuspendLayout();
            this.tableMain.SuspendLayout();
            this.tableHeader.SuspendLayout();
            this.tableSummary.SuspendLayout();

            this.cardLoanAmount.SuspendLayout();
            this.cardOutstandingBalance.SuspendLayout();
            this.cardNextInstallment.SuspendLayout();

            this.tableLoanDetails.SuspendLayout();
            this.tableSchedules.SuspendLayout();
            this.tablePaymentInformation.SuspendLayout();
            this.tableAllocationPreview.SuspendLayout();
            this.tableActions.SuspendLayout();

            this.SuspendLayout();

            //
            // panelBackground
            //
            this.panelBackground.AutoScroll = true;
            this.panelBackground.BackColor = ThemeColors.Background;
            this.panelBackground.Dock = DockStyle.Fill;
            this.panelBackground.Padding = new Padding(24);
            this.panelBackground.Name = "panelBackground";

            this.panelBackground.Controls.Add(this.tableMain);

            //
            // tableMain
            //
            this.tableMain.ColumnCount = 1;

            this.tableMain.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.tableMain.RowCount = 7;

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 110F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 112F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 336F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 330F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 440F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 380F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 60F));

            this.tableMain.Dock = DockStyle.Top;
            this.tableMain.Height = 1768;
            this.tableMain.Margin = new Padding(0);
            this.tableMain.Name = "tableMain";

            this.tableMain.Controls.Add(this.tableHeader, 0, 0);
            this.tableMain.Controls.Add(this.tableSummary, 0, 1);
            this.tableMain.Controls.Add(this.tableLoanDetails, 0, 2);
            this.tableMain.Controls.Add(this.tableSchedules, 0, 3);
            this.tableMain.Controls.Add(this.tablePaymentInformation, 0, 4);
            this.tableMain.Controls.Add(this.tableAllocationPreview, 0, 5);
            this.tableMain.Controls.Add(this.tableActions, 0, 6);

            //
            // tableHeader
            //
            this.tableHeader.ColumnCount = 2;

            this.tableHeader.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 70F));

            this.tableHeader.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 30F));

            this.tableHeader.RowCount = 3;

            this.tableHeader.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 34F));

            this.tableHeader.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 42F));

            this.tableHeader.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableHeader.Dock = DockStyle.Fill;
            this.tableHeader.Margin = new Padding(0, 0, 0, 8);
            this.tableHeader.Name = "tableHeader";

            //
            // btnBack
            //
            this.btnBack.Anchor = AnchorStyles.Left;
            this.btnBack.ButtonStyle = ButtonStyle.LowProfile;
            this.btnBack.Size = new Size(230, 28);
            this.btnBack.Margin = new Padding(0);
            this.btnBack.Name = "btnBack";

            this.btnBack.Values.Text =
                "← Back to Payment Processing";

            this.btnBack.TabIndex = 0;

            //
            // lblTitle
            //
            this.lblTitle.LabelStyle = LabelStyle.TitlePanel;
            this.lblTitle.Dock = DockStyle.Fill;
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Values.Text = "Record Payment";

            //
            // lblLoanDescription
            //
            this.lblLoanDescription.LabelStyle = LabelStyle.Custom2;
            this.lblLoanDescription.Dock = DockStyle.Fill;
            this.lblLoanDescription.Name = "lblLoanDescription";

            this.lblLoanDescription.Values.Text =
                "Loan #— · Borrower name";

            //
            // lblLoanStatus
            //
            this.lblLoanStatus.LabelStyle = LabelStyle.Custom1;
            this.lblLoanStatus.Anchor = AnchorStyles.Right;

            this.lblLoanStatus.StateCommon.ShortText.Color1 =
                ThemeColors.TextSecondary;

            this.lblLoanStatus.Name = "lblLoanStatus";
            this.lblLoanStatus.Values.Text = "Status not loaded";

            //
            // Add header controls
            //
            this.tableHeader.Controls.Add(this.btnBack, 0, 0);
            this.tableHeader.SetColumnSpan(this.btnBack, 2);

            this.tableHeader.Controls.Add(this.lblTitle, 0, 1);
            this.tableHeader.Controls.Add(this.lblLoanDescription, 0, 2);

            this.tableHeader.Controls.Add(this.lblLoanStatus, 1, 1);
            this.tableHeader.SetRowSpan(this.lblLoanStatus, 2);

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

            //
            // cardLoanAmount
            //
            this.cardLoanAmount.Dock = DockStyle.Fill;

            this.cardLoanAmount.PanelBackStyle =
                PaletteBackStyle.PanelAlternate;

            this.cardLoanAmount.Margin = new Padding(0, 0, 8, 0);
            this.cardLoanAmount.Name = "cardLoanAmount";

            this.lblLoanAmountTitle.LabelStyle = LabelStyle.Custom2;
            this.lblLoanAmountTitle.Location = new Point(16, 14);
            this.lblLoanAmountTitle.Name = "lblLoanAmountTitle";
            this.lblLoanAmountTitle.Values.Text = "Loan amount";

            this.lblLoanAmount.LabelStyle = LabelStyle.BoldPanel;
            this.lblLoanAmount.Location = new Point(16, 40);
            this.lblLoanAmount.Name = "lblLoanAmount";
            this.lblLoanAmount.Values.Text = "—";

            this.cardLoanAmount.Controls.Add(this.lblLoanAmountTitle);
            this.cardLoanAmount.Controls.Add(this.lblLoanAmount);

            //
            // cardOutstandingBalance
            //
            this.cardOutstandingBalance.Dock = DockStyle.Fill;

            this.cardOutstandingBalance.PanelBackStyle =
                PaletteBackStyle.PanelAlternate;

            this.cardOutstandingBalance.Margin =
                new Padding(4, 0, 4, 0);

            this.cardOutstandingBalance.Name =
                "cardOutstandingBalance";

            this.lblOutstandingBalanceTitle.LabelStyle =
                LabelStyle.Custom2;

            this.lblOutstandingBalanceTitle.Location =
                new Point(16, 14);

            this.lblOutstandingBalanceTitle.Name =
                "lblOutstandingBalanceTitle";

            this.lblOutstandingBalanceTitle.Values.Text =
                "Scheduled balance";

            this.lblOutstandingBalance.LabelStyle =
                LabelStyle.BoldPanel;

            this.lblOutstandingBalance.Location =
                new Point(16, 40);

            this.lblOutstandingBalance.StateCommon.ShortText.Color1 =
                ThemeColors.Primary;

            this.lblOutstandingBalance.Name =
                "lblOutstandingBalance";

            this.lblOutstandingBalance.Values.Text = "—";

            this.cardOutstandingBalance.Controls.Add(
                this.lblOutstandingBalanceTitle);

            this.cardOutstandingBalance.Controls.Add(
                this.lblOutstandingBalance);

            //
            // cardNextInstallment
            //
            this.cardNextInstallment.Dock = DockStyle.Fill;

            this.cardNextInstallment.PanelBackStyle =
                PaletteBackStyle.PanelAlternate;

            this.cardNextInstallment.Margin =
                new Padding(8, 0, 0, 0);

            this.cardNextInstallment.Name =
                "cardNextInstallment";

            this.lblNextInstallmentTitle.LabelStyle =
                LabelStyle.Custom2;

            this.lblNextInstallmentTitle.Location =
                new Point(16, 14);

            this.lblNextInstallmentTitle.Name =
                "lblNextInstallmentTitle";

            this.lblNextInstallmentTitle.Values.Text =
                "Next installment due";

            this.lblNextInstallment.LabelStyle =
                LabelStyle.BoldPanel;

            this.lblNextInstallment.Location =
                new Point(16, 40);

            this.lblNextInstallment.StateCommon.ShortText.Color1 =
                ThemeColors.Warning;

            this.lblNextInstallment.Name =
                "lblNextInstallment";

            this.lblNextInstallment.Values.Text = "—";

            this.cardNextInstallment.Controls.Add(
                this.lblNextInstallmentTitle);

            this.cardNextInstallment.Controls.Add(
                this.lblNextInstallment);

            //
            // Add summary cards
            //
            this.tableSummary.Controls.Add(
                this.cardLoanAmount, 0, 0);

            this.tableSummary.Controls.Add(
                this.cardOutstandingBalance, 1, 0);

            this.tableSummary.Controls.Add(
                this.cardNextInstallment, 2, 0);

            //
            // tableLoanDetails
            //
            this.tableLoanDetails.BackColor = ThemeColors.Surface;
            this.tableLoanDetails.ColumnCount = 2;

            this.tableLoanDetails.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            this.tableLoanDetails.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            this.tableLoanDetails.RowCount = 9;

            this.tableLoanDetails.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 36F));

            this.tableLoanDetails.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F));

            this.tableLoanDetails.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 42F));

            this.tableLoanDetails.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F));

            this.tableLoanDetails.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 42F));

            this.tableLoanDetails.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F));

            this.tableLoanDetails.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableLoanDetails.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F));

            this.tableLoanDetails.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 42F));

            this.tableLoanDetails.Dock = DockStyle.Fill;
            this.tableLoanDetails.Padding = new Padding(16, 12, 16, 12);
            this.tableLoanDetails.Margin = new Padding(0, 0, 0, 12);
            this.tableLoanDetails.Name = "tableLoanDetails";

            //
            // lblLoanDetailsTitle
            //
            this.lblLoanDetailsTitle.LabelStyle = LabelStyle.Custom1;
            this.lblLoanDetailsTitle.Dock = DockStyle.Fill;
            this.lblLoanDetailsTitle.Name = "lblLoanDetailsTitle";
            this.lblLoanDetailsTitle.Values.Text = "Selected loan details";

            //
            // Loan ID
            //
            this.lblLoanIdField.LabelStyle = LabelStyle.Custom2;
            this.lblLoanIdField.Dock = DockStyle.Fill;
            this.lblLoanIdField.Name = "lblLoanIdField";
            this.lblLoanIdField.Values.Text = "Loan ID";

            this.txtLoanId.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.txtLoanId.InputControlStyle =
                InputControlStyle.Custom1;

            this.txtLoanId.ReadOnly = true;
            this.txtLoanId.TabStop = false;
            this.txtLoanId.Name = "txtLoanId";

            //
            // Customer name
            //
            this.lblCustomerName.LabelStyle = LabelStyle.Custom2;
            this.lblCustomerName.Dock = DockStyle.Fill;
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.Values.Text = "Customer name";

            this.txtCustomerName.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.txtCustomerName.InputControlStyle =
                InputControlStyle.Custom1;

            this.txtCustomerName.ReadOnly = true;
            this.txtCustomerName.TabStop = false;
            this.txtCustomerName.Name = "txtCustomerName";

            //
            // Customer contact number
            //
            this.lblCustomerContactNumber.LabelStyle =
                LabelStyle.Custom2;

            this.lblCustomerContactNumber.Dock =
                DockStyle.Fill;

            this.lblCustomerContactNumber.Name =
                "lblCustomerContactNumber";

            this.lblCustomerContactNumber.Values.Text =
                "Contact number";

            this.txtCustomerContactNumber.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.txtCustomerContactNumber.InputControlStyle =
                InputControlStyle.Custom1;

            this.txtCustomerContactNumber.ReadOnly = true;
            this.txtCustomerContactNumber.TabStop = false;

            this.txtCustomerContactNumber.Name =
                "txtCustomerContactNumber";

            //
            // Loan status
            //
            this.lblLoanStatusField.LabelStyle = LabelStyle.Custom2;
            this.lblLoanStatusField.Dock = DockStyle.Fill;
            this.lblLoanStatusField.Name = "lblLoanStatusField";
            this.lblLoanStatusField.Values.Text = "Loan status";

            this.txtLoanStatus.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.txtLoanStatus.InputControlStyle =
                InputControlStyle.Custom1;

            this.txtLoanStatus.ReadOnly = true;
            this.txtLoanStatus.TabStop = false;
            this.txtLoanStatus.Name = "txtLoanStatus";

            //
            // Loan amount
            //
            this.lblLoanAmountField.LabelStyle = LabelStyle.Custom2;
            this.lblLoanAmountField.Dock = DockStyle.Fill;
            this.lblLoanAmountField.Name = "lblLoanAmountField";
            this.lblLoanAmountField.Values.Text = "Loan amount";

            this.txtLoanAmount.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.txtLoanAmount.InputControlStyle =
                InputControlStyle.Custom1;

            this.txtLoanAmount.ReadOnly = true;
            this.txtLoanAmount.TabStop = false;
            this.txtLoanAmount.Name = "txtLoanAmount";

            //
            // Outstanding balance
            //
            this.lblOutstandingBalanceField.LabelStyle =
                LabelStyle.Custom2;

            this.lblOutstandingBalanceField.Dock =
                DockStyle.Fill;

            this.lblOutstandingBalanceField.Name =
                "lblOutstandingBalanceField";

            this.lblOutstandingBalanceField.Values.Text =
                "Scheduled balance";

            this.txtOutstandingBalance.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.txtOutstandingBalance.InputControlStyle =
                InputControlStyle.Custom1;

            this.txtOutstandingBalance.ReadOnly = true;
            this.txtOutstandingBalance.TabStop = false;
            this.txtOutstandingBalance.Name = "txtOutstandingBalance";

            this.lblOutstandingPenaltiesField.LabelStyle = LabelStyle.Custom2;
            this.lblOutstandingPenaltiesField.Dock = DockStyle.Fill;
            this.lblOutstandingPenaltiesField.Name = "lblOutstandingPenaltiesField";
            this.lblOutstandingPenaltiesField.Values.Text = "Outstanding penalties";

            this.txtOutstandingPenalties.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.txtOutstandingPenalties.InputControlStyle =
                InputControlStyle.Custom1;

            this.txtOutstandingPenalties.ReadOnly = true;
            this.txtOutstandingPenalties.TabStop = false;
            this.txtOutstandingPenalties.Name = "txtOutstandingPenalties";

            //
            // Add loan details controls
            //
            this.tableLoanDetails.Controls.Add(
                this.lblLoanDetailsTitle, 0, 0);

            this.tableLoanDetails.SetColumnSpan(
                this.lblLoanDetailsTitle, 2);

            this.tableLoanDetails.Controls.Add(this.lblLoanIdField, 0, 1);
            this.tableLoanDetails.Controls.Add(this.txtLoanId, 0, 2);

            this.tableLoanDetails.Controls.Add(this.lblCustomerName, 1, 1);
            this.tableLoanDetails.Controls.Add(this.txtCustomerName, 1, 2);

            this.tableLoanDetails.Controls.Add(
                this.lblCustomerContactNumber, 0, 3);

            this.tableLoanDetails.Controls.Add(
                this.txtCustomerContactNumber, 0, 4);

            this.tableLoanDetails.Controls.Add(this.lblLoanStatusField, 1, 3);
            this.tableLoanDetails.Controls.Add(this.txtLoanStatus, 1, 4);

            this.tableLoanDetails.Controls.Add(this.lblLoanAmountField, 0, 5);
            this.tableLoanDetails.Controls.Add(this.txtLoanAmount, 0, 6);

            this.tableLoanDetails.Controls.Add(
                this.lblOutstandingBalanceField, 1, 5);

            this.tableLoanDetails.Controls.Add(
                this.txtOutstandingBalance, 1, 6);

            this.tableLoanDetails.Controls.Add(
                this.lblOutstandingPenaltiesField, 0, 7);

            this.tableLoanDetails.SetColumnSpan(
                this.lblOutstandingPenaltiesField, 2);

            this.tableLoanDetails.Controls.Add(
                this.txtOutstandingPenalties, 0, 8);

            this.tableLoanDetails.SetColumnSpan(
                this.txtOutstandingPenalties, 2);

            //
            // tableSchedules
            //
            this.tableSchedules.BackColor = ThemeColors.Surface;
            this.tableSchedules.ColumnCount = 1;

            this.tableSchedules.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.tableSchedules.RowCount = 3;

            this.tableSchedules.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 36F));

            this.tableSchedules.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 28F));

            this.tableSchedules.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableSchedules.Dock = DockStyle.Fill;
            this.tableSchedules.Padding = new Padding(16, 12, 16, 12);
            this.tableSchedules.Margin = new Padding(0, 0, 0, 12);
            this.tableSchedules.Name = "tableSchedules";

            //
            // lblPaymentSchedules
            //
            this.lblPaymentSchedules.LabelStyle = LabelStyle.Custom1;
            this.lblPaymentSchedules.Dock = DockStyle.Fill;
            this.lblPaymentSchedules.Name = "lblPaymentSchedules";
            this.lblPaymentSchedules.Values.Text = "Repayment schedule";

            //
            // lblScheduleDescription
            //
            this.lblScheduleDescription.LabelStyle = LabelStyle.Custom2;
            this.lblScheduleDescription.Dock = DockStyle.Fill;
            this.lblScheduleDescription.Name = "lblScheduleDescription";

            this.lblScheduleDescription.Values.Text =
                "Review scheduled installments and remaining amounts.";

            //
            // dgvPaymentSchedules
            //
            this.dgvPaymentSchedules.AllowUserToAddRows = false;
            this.dgvPaymentSchedules.AllowUserToDeleteRows = false;
            this.dgvPaymentSchedules.AllowUserToResizeRows = false;

            this.dgvPaymentSchedules.AutoGenerateColumns = false;

            this.dgvPaymentSchedules.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            this.dgvPaymentSchedules.BorderStyle = BorderStyle.None;
            this.dgvPaymentSchedules.Dock = DockStyle.Fill;
            this.dgvPaymentSchedules.MultiSelect = false;
            this.dgvPaymentSchedules.ReadOnly = true;
            this.dgvPaymentSchedules.RowHeadersVisible = false;

            this.dgvPaymentSchedules.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            this.dgvPaymentSchedules.RowTemplate.Height = 36;
            this.dgvPaymentSchedules.ColumnHeadersHeight = 42;

            this.dgvPaymentSchedules.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            this.dgvPaymentSchedules.Margin =
                new Padding(3, 8, 3, 3);

            this.dgvPaymentSchedules.Name = "dgvPaymentSchedules";
            this.dgvPaymentSchedules.TabIndex = 1;

            this.dgvPaymentSchedules.Columns.AddRange(
                new DataGridViewColumn[]
                {
                    new KryptonDataGridViewTextBoxColumn
                    {
                        Name = "InstallmentNumber",
                        DataPropertyName = "InstallmentNumber",
                        HeaderText = "No.",
                        MinimumWidth = 45,
                        FillWeight = 6F,
                        ReadOnly = true,
                        SortMode = DataGridViewColumnSortMode.NotSortable
                    },
                    new KryptonDataGridViewTextBoxColumn
                    {
                        Name = "DueDate",
                        DataPropertyName = "DueDate",
                        HeaderText = "Due date",
                        MinimumWidth = 95,
                        FillWeight = 12F,
                        DefaultCellStyle = new DataGridViewCellStyle
                        {
                            Format = "MMM dd, yyyy"
                        },
                        ReadOnly = true,
                        SortMode = DataGridViewColumnSortMode.NotSortable
                    },
                    new KryptonDataGridViewTextBoxColumn
                    {
                        Name = "PrincipalDue",
                        DataPropertyName = "PrincipalDue",
                        HeaderText = "Principal",
                        MinimumWidth = 90,
                        FillWeight = 12F,
                        DefaultCellStyle = new DataGridViewCellStyle
                        {
                            Format = "\"₱\"#,##0.00",
                            Alignment = DataGridViewContentAlignment.MiddleRight
                        },
                        ReadOnly = true
                    },
                    new KryptonDataGridViewTextBoxColumn
                    {
                        Name = "InterestDue",
                        DataPropertyName = "InterestDue",
                        HeaderText = "Interest",
                        MinimumWidth = 80,
                        FillWeight = 10F,
                        DefaultCellStyle = new DataGridViewCellStyle
                        {
                            Format = "\"₱\"#,##0.00",
                            Alignment = DataGridViewContentAlignment.MiddleRight
                        },
                        ReadOnly = true
                    },
                    new KryptonDataGridViewTextBoxColumn
                    {
                        Name = "ServiceChargeDue",
                        DataPropertyName = "ServiceChargeDue",
                        HeaderText = "Service charge",
                        MinimumWidth = 100,
                        FillWeight = 12F,
                        DefaultCellStyle = new DataGridViewCellStyle
                        {
                            Format = "\"₱\"#,##0.00",
                            Alignment = DataGridViewContentAlignment.MiddleRight
                        },
                        ReadOnly = true
                    },
                    new KryptonDataGridViewTextBoxColumn
                    {
                        Name = "TotalDue",
                        DataPropertyName = "TotalDue",
                        HeaderText = "Total due",
                        MinimumWidth = 95,
                        FillWeight = 12F,
                        DefaultCellStyle = new DataGridViewCellStyle
                        {
                            Format = "\"₱\"#,##0.00",
                            Alignment = DataGridViewContentAlignment.MiddleRight
                        },
                        ReadOnly = true
                    },
                    new KryptonDataGridViewTextBoxColumn
                    {
                        Name = "AmountPaid",
                        DataPropertyName = "AmountPaid",
                        HeaderText = "Paid",
                        MinimumWidth = 90,
                        FillWeight = 11F,
                        DefaultCellStyle = new DataGridViewCellStyle
                        {
                            Format = "\"₱\"#,##0.00",
                            Alignment = DataGridViewContentAlignment.MiddleRight
                        },
                        ReadOnly = true
                    },
                    new KryptonDataGridViewTextBoxColumn
                    {
                        Name = "RemainingAmount",
                        DataPropertyName = "RemainingAmountDisplay",
                        HeaderText = "Remaining",
                        MinimumWidth = 110,
                        FillWeight = 13F,
                        DefaultCellStyle = new DataGridViewCellStyle
                        {
                            Alignment = DataGridViewContentAlignment.MiddleRight
                        },
                        ReadOnly = true
                    },
                    new KryptonDataGridViewTextBoxColumn
                    {
                        Name = "PaymentStatus",
                        DataPropertyName = "PaymentStatus",
                        HeaderText = "Status",
                        MinimumWidth = 90,
                        FillWeight = 12F,
                        ReadOnly = true
                    }
                });

            this.tableSchedules.Controls.Add(
                this.lblPaymentSchedules, 0, 0);

            this.tableSchedules.Controls.Add(
                this.lblScheduleDescription, 0, 1);

            this.tableSchedules.Controls.Add(
                this.dgvPaymentSchedules, 0, 2);

            //
            // tablePaymentInformation
            //
            this.tablePaymentInformation.BackColor =
                ThemeColors.Surface;

            this.tablePaymentInformation.ColumnCount = 2;

            this.tablePaymentInformation.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            this.tablePaymentInformation.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            this.tablePaymentInformation.RowCount = 10;

            this.tablePaymentInformation.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 36F));

            this.tablePaymentInformation.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F));

            this.tablePaymentInformation.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 54F));

            this.tablePaymentInformation.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F));

            this.tablePaymentInformation.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 44F));

            this.tablePaymentInformation.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F));

            this.tablePaymentInformation.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 44F));

            this.tablePaymentInformation.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F));

            this.tablePaymentInformation.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tablePaymentInformation.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 48F));

            this.tablePaymentInformation.Dock = DockStyle.Fill;

            this.tablePaymentInformation.Padding =
                new Padding(16, 12, 16, 12);

            this.tablePaymentInformation.Margin =
                new Padding(0, 0, 0, 12);

            this.tablePaymentInformation.Name =
                "tablePaymentInformation";

            //
            // lblPaymentInformationTitle
            //
            this.lblPaymentInformationTitle.LabelStyle =
                LabelStyle.Custom1;

            this.lblPaymentInformationTitle.Dock =
                DockStyle.Fill;

            this.lblPaymentInformationTitle.Name =
                "lblPaymentInformationTitle";

            this.lblPaymentInformationTitle.Values.Text =
                "Payment information";

            //
            // lblPaymentAmount
            //
            this.lblPaymentAmount.LabelStyle = LabelStyle.Custom2;
            this.lblPaymentAmount.Dock = DockStyle.Fill;
            this.lblPaymentAmount.Name = "lblPaymentAmount";
            this.lblPaymentAmount.Values.Text = "Payment amount (₱) — penalties first";

            //
            // numPaymentAmount
            //
            this.numPaymentAmount.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.numPaymentAmount.DecimalPlaces = 2;
            this.numPaymentAmount.Increment = 1.00M;
            this.numPaymentAmount.Minimum = 0M;
            this.numPaymentAmount.Maximum = 9999999999999999.99M;
            this.numPaymentAmount.Value = 0M;
            this.numPaymentAmount.ThousandsSeparator = true;
            this.numPaymentAmount.TextAlign = HorizontalAlignment.Right;

            this.numPaymentAmount.Font =
                new Font("Segoe UI", 18F, FontStyle.Bold);

            this.numPaymentAmount.ForeColor = ThemeColors.Primary;
            this.numPaymentAmount.BackColor = ThemeColors.Surface;

            this.numPaymentAmount.Margin = new Padding(3, 4, 3, 4);
            this.numPaymentAmount.Name = "numPaymentAmount";
            this.numPaymentAmount.Enabled = false;
            this.numPaymentAmount.TabIndex = 2;

            //
            // lblPaymentMethod
            //
            this.lblPaymentMethod.LabelStyle = LabelStyle.Custom2;
            this.lblPaymentMethod.Dock = DockStyle.Fill;
            this.lblPaymentMethod.Name = "lblPaymentMethod";
            this.lblPaymentMethod.Values.Text = "Payment method";

            //
            // cmbPaymentMethod
            //
            this.cmbPaymentMethod.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.cmbPaymentMethod.InputControlStyle =
                InputControlStyle.Custom1;

            this.cmbPaymentMethod.DropDownStyle =
                ComboBoxStyle.DropDownList;

            this.cmbPaymentMethod.Items.AddRange(
                new object[]
                {
                    "Cash",
                    "Bank Transfer",
                    "GCash",
                    "Other"
                });

            this.cmbPaymentMethod.SelectedIndex = 0;
            this.cmbPaymentMethod.Name = "cmbPaymentMethod";
            this.cmbPaymentMethod.Enabled = false;
            this.cmbPaymentMethod.TabIndex = 3;

            //
            // lblPaymentDate
            //
            this.lblPaymentDate.LabelStyle = LabelStyle.Custom2;
            this.lblPaymentDate.Dock = DockStyle.Fill;
            this.lblPaymentDate.Name = "lblPaymentDate";
            this.lblPaymentDate.Values.Text = "Payment date and time";

            //
            // dtpPaymentDate
            //
            this.dtpPaymentDate.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.dtpPaymentDate.Format =
                DateTimePickerFormat.Custom;

            this.dtpPaymentDate.CustomFormat =
                "yyyy-MM-dd hh:mm tt";

            this.dtpPaymentDate.ShowUpDown = true;
            this.dtpPaymentDate.ShowCheckBox = false;

            this.dtpPaymentDate.Name = "dtpPaymentDate";
            this.dtpPaymentDate.Enabled = false;
            this.dtpPaymentDate.TabIndex = 4;

            //
            // lblReferenceNumber
            //
            this.lblReferenceNumber.LabelStyle = LabelStyle.Custom2;
            this.lblReferenceNumber.Dock = DockStyle.Fill;
            this.lblReferenceNumber.Name = "lblReferenceNumber";

            this.lblReferenceNumber.Values.Text =
                "Reference number";

            //
            // txtReferenceNumber
            //
            this.txtReferenceNumber.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.txtReferenceNumber.InputControlStyle =
                InputControlStyle.Custom1;

            this.txtReferenceNumber.Name = "txtReferenceNumber";
            this.txtReferenceNumber.Enabled = false;
            this.txtReferenceNumber.TabIndex = 5;

            //
            // lblRemarks
            //
            this.lblRemarks.LabelStyle = LabelStyle.Custom2;
            this.lblRemarks.Dock = DockStyle.Fill;
            this.lblRemarks.Name = "lblRemarks";
            this.lblRemarks.Values.Text = "Remarks";

            //
            // txtRemarks
            //
            this.txtRemarks.Dock = DockStyle.Fill;
            this.txtRemarks.Multiline = true;
            this.txtRemarks.WordWrap = true;

            this.txtRemarks.ScrollBars =
                ScrollBars.Vertical;

            this.txtRemarks.InputControlStyle =
                InputControlStyle.Custom1;

            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Enabled = false;
            this.txtRemarks.TabIndex = 6;

            //
            // btnPreviewAllocation
            //
            this.btnPreviewAllocation.Anchor =
                AnchorStyles.Right;

            this.btnPreviewAllocation.ButtonStyle =
                ButtonStyle.Standalone;

            this.btnPreviewAllocation.Size =
                new Size(190, 38);

            this.btnPreviewAllocation.Name =
                "btnPreviewAllocation";

            this.btnPreviewAllocation.Values.Text =
                "Preview Allocation";

            this.btnPreviewAllocation.Enabled = false;
            this.btnPreviewAllocation.TabIndex = 7;

            //
            // Add payment information controls
            //
            this.tablePaymentInformation.Controls.Add(
                this.lblPaymentInformationTitle, 0, 0);

            this.tablePaymentInformation.SetColumnSpan(
                this.lblPaymentInformationTitle, 2);

            this.tablePaymentInformation.Controls.Add(
                this.lblPaymentAmount, 0, 1);

            this.tablePaymentInformation.SetColumnSpan(
                this.lblPaymentAmount, 2);

            this.tablePaymentInformation.Controls.Add(
                this.numPaymentAmount, 0, 2);

            this.tablePaymentInformation.SetColumnSpan(
                this.numPaymentAmount, 2);

            this.tablePaymentInformation.Controls.Add(
                this.lblPaymentMethod, 0, 3);

            this.tablePaymentInformation.Controls.Add(
                this.cmbPaymentMethod, 0, 4);

            this.tablePaymentInformation.Controls.Add(
                this.lblPaymentDate, 1, 3);

            this.tablePaymentInformation.Controls.Add(
                this.dtpPaymentDate, 1, 4);

            this.tablePaymentInformation.Controls.Add(
                this.lblReferenceNumber, 0, 5);

            this.tablePaymentInformation.SetColumnSpan(
                this.lblReferenceNumber, 2);

            this.tablePaymentInformation.Controls.Add(
                this.txtReferenceNumber, 0, 6);

            this.tablePaymentInformation.SetColumnSpan(
                this.txtReferenceNumber, 2);

            this.tablePaymentInformation.Controls.Add(
                this.lblRemarks, 0, 7);

            this.tablePaymentInformation.SetColumnSpan(
                this.lblRemarks, 2);

            this.tablePaymentInformation.Controls.Add(
                this.txtRemarks, 0, 8);

            this.tablePaymentInformation.SetColumnSpan(
                this.txtRemarks, 2);

            this.tablePaymentInformation.Controls.Add(
                this.btnPreviewAllocation, 0, 9);

            this.tablePaymentInformation.SetColumnSpan(
                this.btnPreviewAllocation, 2);

            //
            // tableAllocationPreview
            //
            this.tableAllocationPreview.BackColor =
                ThemeColors.Surface;

            this.tableAllocationPreview.ColumnCount = 1;

            this.tableAllocationPreview.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.tableAllocationPreview.RowCount = 7;

            this.tableAllocationPreview.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 36F));

            this.tableAllocationPreview.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 28F));

            this.tableAllocationPreview.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableAllocationPreview.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 32F));

            this.tableAllocationPreview.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 32F));

            this.tableAllocationPreview.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 42F));

            this.tableAllocationPreview.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 28F));

            this.tableAllocationPreview.Dock = DockStyle.Fill;

            this.tableAllocationPreview.Padding =
                new Padding(16, 12, 16, 12);

            this.tableAllocationPreview.Margin =
                new Padding(0, 0, 0, 12);

            this.tableAllocationPreview.Name =
                "tableAllocationPreview";

            //
            // lblAllocationTitle
            //
            this.lblAllocationTitle.LabelStyle =
                LabelStyle.Custom1;

            this.lblAllocationTitle.Dock = DockStyle.Fill;
            this.lblAllocationTitle.Name = "lblAllocationTitle";

            this.lblAllocationTitle.Values.Text =
                "Payment allocation preview";

            //
            // lblAllocationDescription
            //
            this.lblAllocationDescription.LabelStyle =
                LabelStyle.Custom2;

            this.lblAllocationDescription.Dock =
                DockStyle.Fill;

            this.lblAllocationDescription.Name =
                "lblAllocationDescription";

            this.lblAllocationDescription.Values.Text =
                "Review how the payment will be applied to installments.";

            //
            // dgvAllocationPreview
            //
            this.dgvAllocationPreview.AllowUserToAddRows = false;
            this.dgvAllocationPreview.AllowUserToDeleteRows = false;
            this.dgvAllocationPreview.AllowUserToResizeRows = false;

            this.dgvAllocationPreview.AutoGenerateColumns = false;

            this.dgvAllocationPreview.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            this.dgvAllocationPreview.BorderStyle = BorderStyle.None;
            this.dgvAllocationPreview.Dock = DockStyle.Fill;
            this.dgvAllocationPreview.MultiSelect = false;
            this.dgvAllocationPreview.ReadOnly = true;
            this.dgvAllocationPreview.RowHeadersVisible = false;

            this.dgvAllocationPreview.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            this.dgvAllocationPreview.RowTemplate.Height = 36;
            this.dgvAllocationPreview.ColumnHeadersHeight = 38;

            this.dgvAllocationPreview.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            this.dgvAllocationPreview.Margin =
                new Padding(3, 8, 3, 3);

            this.dgvAllocationPreview.Name =
                "dgvAllocationPreview";

            this.dgvAllocationPreview.TabIndex = 8;

            this.dgvAllocationPreview.Columns.AddRange(
                new DataGridViewColumn[]
                {
                    new KryptonDataGridViewTextBoxColumn
                    {
                        Name = "InstallmentNumber",
                        DataPropertyName = "InstallmentNumber",
                        HeaderText = "Installment",
                        MinimumWidth = 85,
                        FillWeight = 12F,
                        ReadOnly = true,
                        SortMode = DataGridViewColumnSortMode.NotSortable
                    },
                    new KryptonDataGridViewTextBoxColumn
                    {
                        Name = "DueDate",
                        DataPropertyName = "DueDate",
                        HeaderText = "Due date",
                        MinimumWidth = 100,
                        FillWeight = 16F,
                        DefaultCellStyle = new DataGridViewCellStyle
                        {
                            Format = "MMM dd, yyyy"
                        },
                        ReadOnly = true
                    },
                    new KryptonDataGridViewTextBoxColumn
                    {
                        Name = "ServiceChargePaid",
                        DataPropertyName = "ServiceChargePaid",
                        HeaderText = "Service charge",
                        MinimumWidth = 110,
                        FillWeight = 18F,
                        DefaultCellStyle = new DataGridViewCellStyle
                        {
                            Format = "\"₱\"#,##0.00",
                            Alignment = DataGridViewContentAlignment.MiddleRight
                        },
                        ReadOnly = true
                    },
                    new KryptonDataGridViewTextBoxColumn
                    {
                        Name = "InterestPaid",
                        DataPropertyName = "InterestPaid",
                        HeaderText = "Interest",
                        MinimumWidth = 100,
                        FillWeight = 16F,
                        DefaultCellStyle = new DataGridViewCellStyle
                        {
                            Format = "\"₱\"#,##0.00",
                            Alignment = DataGridViewContentAlignment.MiddleRight
                        },
                        ReadOnly = true
                    },
                    new KryptonDataGridViewTextBoxColumn
                    {
                        Name = "PrincipalPaid",
                        DataPropertyName = "PrincipalPaid",
                        HeaderText = "Principal",
                        MinimumWidth = 110,
                        FillWeight = 18F,
                        DefaultCellStyle = new DataGridViewCellStyle
                        {
                            Format = "\"₱\"#,##0.00",
                            Alignment = DataGridViewContentAlignment.MiddleRight
                        },
                        ReadOnly = true
                    },
                    new KryptonDataGridViewTextBoxColumn
                    {
                        Name = "AllocationAmount",
                        DataPropertyName = "AllocationAmount",
                        HeaderText = "Allocated amount",
                        MinimumWidth = 130,
                        FillWeight = 20F,
                        DefaultCellStyle = new DataGridViewCellStyle
                        {
                            Format = "\"₱\"#,##0.00",
                            Alignment = DataGridViewContentAlignment.MiddleRight
                        },
                        ReadOnly = true
                    }
                });

            //
            // lblTotalAllocated
            //
            this.lblTotalAllocated.LabelStyle =
                LabelStyle.Custom1;

            this.lblTotalAllocated.Anchor =
                AnchorStyles.Right;

            this.lblTotalAllocated.Name = "lblTotalAllocated";

            this.lblTotalAllocated.Values.Text =
                "Total allocated: —";

            //
            // lblPenaltyAllocated
            //
            this.lblPenaltyAllocated.LabelStyle =
                LabelStyle.NormalPanel;

            this.lblPenaltyAllocated.Anchor =
                AnchorStyles.Right;

            this.lblPenaltyAllocated.Name =
                "lblPenaltyAllocated";

            this.lblPenaltyAllocated.Values.Text =
                "Penalties applied first: —";

            //
            // lblProjectedBalance
            //
            this.lblProjectedBalance.LabelStyle =
                LabelStyle.Custom1;

            this.lblProjectedBalance.Anchor =
                AnchorStyles.Right;

            this.lblProjectedBalance.StateCommon.ShortText.Color1 =
                ThemeColors.Primary;

            this.lblProjectedBalance.Name =
                "lblProjectedBalance";

            this.lblProjectedBalance.Values.Text =
                "Projected scheduled balance: —";

            //
            // lblPreviewStatus
            //
            this.lblPreviewStatus.LabelStyle =
                LabelStyle.Custom2;

            this.lblPreviewStatus.Dock =
                DockStyle.Fill;

            this.lblPreviewStatus.StateCommon.ShortText.Color1 =
                ThemeColors.Warning;

            this.lblPreviewStatus.Name =
                "lblPreviewStatus";

            this.lblPreviewStatus.Values.Text =
                "Generate an allocation preview before confirming payment.";

            //
            // Add allocation preview controls
            //
            this.tableAllocationPreview.Controls.Add(
                this.lblAllocationTitle, 0, 0);

            this.tableAllocationPreview.Controls.Add(
                this.lblAllocationDescription, 0, 1);

            this.tableAllocationPreview.Controls.Add(
                this.dgvAllocationPreview, 0, 2);

            this.tableAllocationPreview.Controls.Add(
                this.lblTotalAllocated, 0, 3);

            this.tableAllocationPreview.Controls.Add(
                this.lblPenaltyAllocated, 0, 4);

            this.tableAllocationPreview.Controls.Add(
                this.lblProjectedBalance, 0, 5);

            this.tableAllocationPreview.Controls.Add(
                this.lblPreviewStatus, 0, 6);

            //
            // tableActions
            //
            this.tableActions.ColumnCount = 3;

            this.tableActions.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.tableActions.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 115F));

            this.tableActions.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 200F));

            this.tableActions.RowCount = 1;

            this.tableActions.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableActions.Dock = DockStyle.Fill;
            this.tableActions.Margin = new Padding(0);
            this.tableActions.Name = "tableActions";

            //
            // lblPaymentNotice
            //
            this.lblPaymentNotice.LabelStyle =
                LabelStyle.Custom2;

            this.lblPaymentNotice.Anchor =
                AnchorStyles.Left;

            this.lblPaymentNotice.Name =
                "lblPaymentNotice";

            this.lblPaymentNotice.Values.Text =
                "Verify payment information before confirming.";

            //
            // btnCancel
            //
            this.btnCancel.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.btnCancel.ButtonStyle =
                ButtonStyle.Alternate;

            this.btnCancel.Height = 40;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Values.Text = "Cancel";
            this.btnCancel.TabIndex = 9;

            //
            // btnProcessPayment
            //
            this.btnProcessPayment.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.btnProcessPayment.ButtonStyle =
                ButtonStyle.Standalone;

            this.btnProcessPayment.Height = 40;
            this.btnProcessPayment.Name = "btnProcessPayment";

            this.btnProcessPayment.Values.Text =
                "Confirm Payment";

            this.btnProcessPayment.Enabled = false;
            this.btnProcessPayment.TabIndex = 10;

            //
            // Add footer controls
            //
            this.tableActions.Controls.Add(
                this.lblPaymentNotice, 0, 0);

            this.tableActions.Controls.Add(
                this.btnCancel, 1, 0);

            this.tableActions.Controls.Add(
                this.btnProcessPayment, 2, 0);

            //
            // RecordPaymentForm
            //
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = ThemeColors.Background;
            this.ClientSize = new Size(1148, 749);

            this.Font = new Font("Segoe UI", 9.75F);

            this.FormBorderStyle =
                FormBorderStyle.None;

            this.Controls.Add(this.panelBackground);

            this.Name = "RecordPaymentForm";
            this.Text = "Record Payment";

            ((ISupportInitialize)this.dgvPaymentSchedules).EndInit();
            ((ISupportInitialize)this.dgvAllocationPreview).EndInit();
            ((ISupportInitialize)this.numPaymentAmount).EndInit();
            ((ISupportInitialize)this.cmbPaymentMethod).EndInit();

            this.cardLoanAmount.ResumeLayout(false);
            this.cardLoanAmount.PerformLayout();

            this.cardOutstandingBalance.ResumeLayout(false);
            this.cardOutstandingBalance.PerformLayout();

            this.cardNextInstallment.ResumeLayout(false);
            this.cardNextInstallment.PerformLayout();

            this.tableHeader.ResumeLayout(false);
            this.tableHeader.PerformLayout();

            this.tableSummary.ResumeLayout(false);

            this.tableLoanDetails.ResumeLayout(false);
            this.tableLoanDetails.PerformLayout();

            this.tableSchedules.ResumeLayout(false);
            this.tableSchedules.PerformLayout();

            this.tablePaymentInformation.ResumeLayout(false);
            this.tablePaymentInformation.PerformLayout();

            this.tableAllocationPreview.ResumeLayout(false);
            this.tableAllocationPreview.PerformLayout();

            this.tableActions.ResumeLayout(false);
            this.tableActions.PerformLayout();

            this.tableMain.ResumeLayout(false);
            this.panelBackground.ResumeLayout(false);

            this.ResumeLayout(false);
        }

        #endregion

        private Panel panelBackground;
        private TableLayoutPanel tableMain;

        // Header
        private TableLayoutPanel tableHeader;
        private KryptonButton btnBack;
        private KryptonLabel lblTitle;
        private KryptonLabel lblLoanDescription;
        private KryptonLabel lblLoanStatus;

        // Summary cards
        private TableLayoutPanel tableSummary;

        private KryptonPanel cardLoanAmount;
        private KryptonPanel cardOutstandingBalance;
        private KryptonPanel cardNextInstallment;

        private KryptonLabel lblLoanAmountTitle;
        private KryptonLabel lblOutstandingBalanceTitle;
        private KryptonLabel lblNextInstallmentTitle;

        private KryptonLabel lblLoanAmount;
        private KryptonLabel lblOutstandingBalance;
        private KryptonLabel lblNextInstallment;

        // Selected loan details
        private TableLayoutPanel tableLoanDetails;
        private KryptonLabel lblLoanDetailsTitle;

        private KryptonLabel lblLoanIdField;
        private KryptonLabel lblCustomerName;
        private KryptonLabel lblCustomerContactNumber;
        private KryptonLabel lblLoanAmountField;
        private KryptonLabel lblOutstandingBalanceField;
        private KryptonLabel lblOutstandingPenaltiesField;
        private KryptonLabel lblLoanStatusField;

        private AppTextBox txtLoanId;
        private AppTextBox txtCustomerName;
        private AppTextBox txtCustomerContactNumber;
        private AppTextBox txtLoanAmount;
        private AppTextBox txtOutstandingBalance;
        private AppTextBox txtOutstandingPenalties;
        private AppTextBox txtLoanStatus;

        // Repayment schedule
        private TableLayoutPanel tableSchedules;

        private KryptonLabel lblPaymentSchedules;
        private KryptonLabel lblScheduleDescription;

        private KryptonDataGridView dgvPaymentSchedules;

        // Payment information
        private TableLayoutPanel tablePaymentInformation;

        private KryptonLabel lblPaymentInformationTitle;

        private KryptonLabel lblPaymentAmount;
        private NumericUpDown numPaymentAmount;

        private KryptonLabel lblPaymentMethod;
        private AppComboBox cmbPaymentMethod;

        private KryptonLabel lblPaymentDate;
        private LendingSystem.Controls.AppDateTimePicker dtpPaymentDate;

        private KryptonLabel lblReferenceNumber;
        private AppTextBox txtReferenceNumber;

        private KryptonLabel lblRemarks;
        private AppTextBox txtRemarks;

        private KryptonButton btnPreviewAllocation;

        // Allocation preview
        private TableLayoutPanel tableAllocationPreview;

        private KryptonLabel lblAllocationTitle;
        private KryptonLabel lblAllocationDescription;

        private KryptonDataGridView dgvAllocationPreview;

        private KryptonLabel lblTotalAllocated;
        private KryptonLabel lblPenaltyAllocated;
        private KryptonLabel lblProjectedBalance;
        private KryptonLabel lblPreviewStatus;

        // Footer actions
        private TableLayoutPanel tableActions;

        private KryptonLabel lblPaymentNotice;
        private KryptonButton btnCancel;
        private KryptonButton btnProcessPayment;
    }
}

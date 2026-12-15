namespace LendingSystem.Forms
{
    partial class PaymentProcessingForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblActiveLoans;
        private System.Windows.Forms.DataGridView dgvActiveLoans;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.GroupBox grpLoanDetails;
        private System.Windows.Forms.Label lblPaymentSchedules;
        private System.Windows.Forms.DataGridView dgvPaymentSchedules;
        private System.Windows.Forms.GroupBox grpPaymentInformation;
        private System.Windows.Forms.Label lblPaymentAmount;
        private System.Windows.Forms.NumericUpDown numPaymentAmount;
        private System.Windows.Forms.Label lblPaymentMethod;
        private System.Windows.Forms.ComboBox cmbPaymentMethod;
        private System.Windows.Forms.Label lblPaymentDate;
        private System.Windows.Forms.DateTimePicker dtpPaymentDate;
        private System.Windows.Forms.Button btnProcessPayment;
        private System.Windows.Forms.Label lblReferenceNumber;
        private System.Windows.Forms.TextBox txtReferenceNumber;
        private System.Windows.Forms.Label lblRemarks;
        private System.Windows.Forms.TextBox txtRemarks;
        private System.Windows.Forms.GroupBox grpAllocationPreview;
        private System.Windows.Forms.Button btnPreviewAllocation;
        private System.Windows.Forms.Label lblTotalAllocated;
        private System.Windows.Forms.DataGridView dgvAllocationPreview;
        private System.Windows.Forms.GroupBox grpPaymentHistory;
        private System.Windows.Forms.DataGridView dgvPaymentHistory;
        private System.Windows.Forms.GroupBox grpPaymentAllocationDetails;
        private System.Windows.Forms.DataGridView dgvPaymentAllocationDetails;
        private System.Windows.Forms.TextBox txtLoanId;
        private System.Windows.Forms.TextBox txtCustomerName;
        private System.Windows.Forms.TextBox txtCustomerContactNumber;
        private System.Windows.Forms.TextBox txtLoanAmount;
        private System.Windows.Forms.TextBox txtOutstandingBalance;
        private System.Windows.Forms.TextBox txtLoanStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblActiveLoans = new System.Windows.Forms.Label();
            this.dgvActiveLoans = new System.Windows.Forms.DataGridView();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.grpLoanDetails = new System.Windows.Forms.GroupBox();
            this.lblPaymentSchedules = new System.Windows.Forms.Label();
            this.dgvPaymentSchedules = new System.Windows.Forms.DataGridView();
            this.grpPaymentInformation = new System.Windows.Forms.GroupBox();
            this.lblPaymentAmount = new System.Windows.Forms.Label();
            this.numPaymentAmount = new System.Windows.Forms.NumericUpDown();
            this.lblPaymentMethod = new System.Windows.Forms.Label();
            this.cmbPaymentMethod = new System.Windows.Forms.ComboBox();
            this.lblPaymentDate = new System.Windows.Forms.Label();
            this.dtpPaymentDate = new System.Windows.Forms.DateTimePicker();
            this.btnProcessPayment = new System.Windows.Forms.Button();
            this.lblReferenceNumber = new System.Windows.Forms.Label();
            this.txtReferenceNumber = new System.Windows.Forms.TextBox();
            this.lblRemarks = new System.Windows.Forms.Label();
            this.txtRemarks = new System.Windows.Forms.TextBox();
            this.grpAllocationPreview = new System.Windows.Forms.GroupBox();
            this.btnPreviewAllocation = new System.Windows.Forms.Button();
            this.lblTotalAllocated = new System.Windows.Forms.Label();
            this.dgvAllocationPreview = new System.Windows.Forms.DataGridView();
            this.grpPaymentHistory = new System.Windows.Forms.GroupBox();
            this.dgvPaymentHistory = new System.Windows.Forms.DataGridView();
            this.grpPaymentAllocationDetails = new System.Windows.Forms.GroupBox();
            this.dgvPaymentAllocationDetails = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvActiveLoans)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPaymentSchedules)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPaymentAmount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllocationPreview)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPaymentHistory)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPaymentAllocationDetails)).BeginInit();
            this.SuspendLayout();
            // 
            // lblActiveLoans
            // 
            this.lblActiveLoans.AutoSize = true;
            this.lblActiveLoans.Location = new System.Drawing.Point(20, 20);
            this.lblActiveLoans.Name = "lblActiveLoans";
            this.lblActiveLoans.Size = new System.Drawing.Size(68, 13);
            this.lblActiveLoans.TabIndex = 0;
            this.lblActiveLoans.Text = "Active Loans";
            // 
            // dgvActiveLoans
            // 
            this.dgvActiveLoans.AllowUserToAddRows = false;
            this.dgvActiveLoans.AllowUserToDeleteRows = false;
            this.dgvActiveLoans.AutoGenerateColumns = false;
            this.dgvActiveLoans.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvActiveLoans.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvActiveLoans.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[]
            {
                new System.Windows.Forms.DataGridViewTextBoxColumn
                {
                    DataPropertyName = "LoanId",
                    HeaderText = "Loan ID",
                    Name = "LoanId"
                },
                new System.Windows.Forms.DataGridViewTextBoxColumn
                {
                    DataPropertyName = "CustomerId",
                    HeaderText = "Customer ID",
                    Name = "CustomerId"
                },
                new System.Windows.Forms.DataGridViewTextBoxColumn
                {
                    DataPropertyName = "CustomerName",
                    HeaderText = "Customer Name",
                    Name = "CustomerName"
                },
                new System.Windows.Forms.DataGridViewTextBoxColumn
                {
                    DataPropertyName = "LoanAmount",
                    DefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle { Format = "N2" },
                    HeaderText = "Loan Amount",
                    Name = "LoanAmount"
                },
                new System.Windows.Forms.DataGridViewTextBoxColumn
                {
                    DataPropertyName = "OutstandingBalance",
                    DefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle { Format = "N2" },
                    HeaderText = "Outstanding Balance",
                    Name = "OutstandingBalance"
                },
                new System.Windows.Forms.DataGridViewTextBoxColumn
                {
                    DataPropertyName = "LoanStatus",
                    HeaderText = "Loan Status",
                    Name = "LoanStatus"
                }
            });
            this.dgvActiveLoans.Location = new System.Drawing.Point(23, 45);
            this.dgvActiveLoans.MultiSelect = false;
            this.dgvActiveLoans.Name = "dgvActiveLoans";
            this.dgvActiveLoans.ReadOnly = true;
            this.dgvActiveLoans.RowHeadersVisible = false;
            this.dgvActiveLoans.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvActiveLoans.Size = new System.Drawing.Size(1058, 220);
            this.dgvActiveLoans.TabIndex = 1;
            this.dgvActiveLoans.SelectionChanged += new System.EventHandler(this.dgvActiveLoans_SelectionChanged);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(986, 14);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(95, 25);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // grpLoanDetails
            // 
            this.grpLoanDetails.Location = new System.Drawing.Point(23, 282);
            this.grpLoanDetails.Name = "grpLoanDetails";
            this.grpLoanDetails.Size = new System.Drawing.Size(1058, 325);
            this.grpLoanDetails.TabIndex = 3;
            this.grpLoanDetails.TabStop = false;
            this.grpLoanDetails.Text = "Selected Loan Details";

            this.txtLoanId = AddDetailField(this.grpLoanDetails, "Loan ID:", "txtLoanId", 18, 157, 45, 335);
            this.txtCustomerName = AddDetailField(this.grpLoanDetails, "Customer Name:", "txtCustomerName", 18, 157, 105, 335);
            this.txtCustomerContactNumber = AddDetailField(this.grpLoanDetails, "Customer Contact Number:", "txtCustomerContactNumber", 18, 157, 165, 335);
            this.txtLoanAmount = AddDetailField(this.grpLoanDetails, "Loan Amount:", "txtLoanAmount", 531, 670, 45, 350);
            this.txtOutstandingBalance = AddDetailField(this.grpLoanDetails, "Outstanding Balance:", "txtOutstandingBalance", 531, 670, 105, 350);
            this.txtLoanStatus = AddDetailField(this.grpLoanDetails, "Loan Status:", "txtLoanStatus", 531, 670, 165, 350);
            // 
            // lblPaymentSchedules
            // 
            this.lblPaymentSchedules.AutoSize = true;
            this.lblPaymentSchedules.Location = new System.Drawing.Point(20, 620);
            this.lblPaymentSchedules.Name = "lblPaymentSchedules";
            this.lblPaymentSchedules.Size = new System.Drawing.Size(94, 13);
            this.lblPaymentSchedules.TabIndex = 4;
            this.lblPaymentSchedules.Text = "Payment Schedules";
            // 
            // dgvPaymentSchedules
            // 
            this.dgvPaymentSchedules.AllowUserToAddRows = false;
            this.dgvPaymentSchedules.AllowUserToDeleteRows = false;
            this.dgvPaymentSchedules.AutoGenerateColumns = false;
            this.dgvPaymentSchedules.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPaymentSchedules.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPaymentSchedules.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[]
            {
                new System.Windows.Forms.DataGridViewTextBoxColumn
                {
                    DataPropertyName = "InstallmentNumber",
                    HeaderText = "Installment Number",
                    Name = "InstallmentNumber"
                },
                new System.Windows.Forms.DataGridViewTextBoxColumn
                {
                    DataPropertyName = "DueDate",
                    DefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle { Format = "d" },
                    HeaderText = "Due Date",
                    Name = "DueDate"
                },
                new System.Windows.Forms.DataGridViewTextBoxColumn
                {
                    DataPropertyName = "PrincipalDue",
                    DefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle { Format = "₱#,##0.00" },
                    HeaderText = "Principal Due",
                    Name = "PrincipalDue"
                },
                new System.Windows.Forms.DataGridViewTextBoxColumn
                {
                    DataPropertyName = "InterestDue",
                    DefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle { Format = "₱#,##0.00" },
                    HeaderText = "Interest Due",
                    Name = "InterestDue"
                },
                new System.Windows.Forms.DataGridViewTextBoxColumn
                {
                    DataPropertyName = "ServiceChargeDue",
                    DefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle { Format = "₱#,##0.00" },
                    HeaderText = "Service Charge Due",
                    Name = "ServiceChargeDue"
                },
                new System.Windows.Forms.DataGridViewTextBoxColumn
                {
                    DataPropertyName = "TotalDue",
                    DefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle { Format = "₱#,##0.00" },
                    HeaderText = "Total Due",
                    Name = "TotalDue"
                },
                new System.Windows.Forms.DataGridViewTextBoxColumn
                {
                    DataPropertyName = "AmountPaid",
                    DefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle { Format = "₱#,##0.00" },
                    HeaderText = "Amount Paid",
                    Name = "AmountPaid"
                },
                new System.Windows.Forms.DataGridViewTextBoxColumn
                {
                    DataPropertyName = "RemainingAmountDisplay",
                    HeaderText = "Remaining Amount",
                    Name = "RemainingAmount"
                },
                new System.Windows.Forms.DataGridViewTextBoxColumn
                {
                    DataPropertyName = "PaymentStatus",
                    HeaderText = "Payment Status",
                    Name = "PaymentStatus"
                }
            });
            this.dgvPaymentSchedules.Location = new System.Drawing.Point(23, 645);
            this.dgvPaymentSchedules.MultiSelect = false;
            this.dgvPaymentSchedules.Name = "dgvPaymentSchedules";
            this.dgvPaymentSchedules.ReadOnly = true;
            this.dgvPaymentSchedules.RowHeadersVisible = false;
            this.dgvPaymentSchedules.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPaymentSchedules.Size = new System.Drawing.Size(1058, 230);
            this.dgvPaymentSchedules.TabIndex = 5;
            // 
            // grpPaymentInformation
            // 
            this.grpPaymentInformation.Controls.Add(this.lblPaymentAmount);
            this.grpPaymentInformation.Controls.Add(this.numPaymentAmount);
            this.grpPaymentInformation.Controls.Add(this.lblPaymentMethod);
            this.grpPaymentInformation.Controls.Add(this.cmbPaymentMethod);
            this.grpPaymentInformation.Controls.Add(this.lblPaymentDate);
            this.grpPaymentInformation.Controls.Add(this.dtpPaymentDate);
            this.grpPaymentInformation.Controls.Add(this.btnProcessPayment);
            this.grpPaymentInformation.Controls.Add(this.lblReferenceNumber);
            this.grpPaymentInformation.Controls.Add(this.txtReferenceNumber);
            this.grpPaymentInformation.Controls.Add(this.lblRemarks);
            this.grpPaymentInformation.Controls.Add(this.txtRemarks);
            this.grpPaymentInformation.Location = new System.Drawing.Point(23, 890);
            this.grpPaymentInformation.Name = "grpPaymentInformation";
            this.grpPaymentInformation.Size = new System.Drawing.Size(385, 290);
            this.grpPaymentInformation.TabIndex = 6;
            this.grpPaymentInformation.TabStop = false;
            this.grpPaymentInformation.Text = "Payment Information";
            // 
            // lblPaymentAmount
            // 
            this.lblPaymentAmount.Location = new System.Drawing.Point(15, 34);
            this.lblPaymentAmount.Name = "lblPaymentAmount";
            this.lblPaymentAmount.Size = new System.Drawing.Size(130, 20);
            this.lblPaymentAmount.TabIndex = 0;
            this.lblPaymentAmount.Text = "Payment Amount:";
            this.lblPaymentAmount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // numPaymentAmount
            // 
            this.numPaymentAmount.DecimalPlaces = 2;
            this.numPaymentAmount.Increment = 1.00m;
            this.numPaymentAmount.Location = new System.Drawing.Point(155, 34);
            this.numPaymentAmount.Maximum = 9999999999999999.99m;
            this.numPaymentAmount.Name = "numPaymentAmount";
            this.numPaymentAmount.Size = new System.Drawing.Size(210, 20);
            this.numPaymentAmount.TabIndex = 1;
            this.numPaymentAmount.ThousandsSeparator = true;
            this.numPaymentAmount.ValueChanged += new System.EventHandler(this.PaymentPreviewInput_ValueChanged);
            // 
            // lblPaymentMethod
            // 
            this.lblPaymentMethod.Location = new System.Drawing.Point(15, 70);
            this.lblPaymentMethod.Name = "lblPaymentMethod";
            this.lblPaymentMethod.Size = new System.Drawing.Size(130, 20);
            this.lblPaymentMethod.TabIndex = 2;
            this.lblPaymentMethod.Text = "Payment Method:";
            this.lblPaymentMethod.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmbPaymentMethod
            // 
            this.cmbPaymentMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPaymentMethod.FormattingEnabled = true;
            this.cmbPaymentMethod.Items.AddRange(new object[] {
                "Cash",
                "Bank Transfer",
                "GCash",
                "Other"});
            this.cmbPaymentMethod.Location = new System.Drawing.Point(155, 70);
            this.cmbPaymentMethod.Name = "cmbPaymentMethod";
            this.cmbPaymentMethod.Size = new System.Drawing.Size(210, 21);
            this.cmbPaymentMethod.TabIndex = 3;
            this.cmbPaymentMethod.SelectedIndex = 0;
            // 
            // lblPaymentDate
            // 
            this.lblPaymentDate.Location = new System.Drawing.Point(15, 106);
            this.lblPaymentDate.Name = "lblPaymentDate";
            this.lblPaymentDate.Size = new System.Drawing.Size(130, 20);
            this.lblPaymentDate.TabIndex = 4;
            this.lblPaymentDate.Text = "Payment Date:";
            this.lblPaymentDate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dtpPaymentDate
            // 
            this.dtpPaymentDate.CustomFormat = "yyyy-MM-dd hh:mm tt";
            this.dtpPaymentDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpPaymentDate.Location = new System.Drawing.Point(155, 106);
            this.dtpPaymentDate.Name = "dtpPaymentDate";
            this.dtpPaymentDate.ShowUpDown = true;
            this.dtpPaymentDate.Size = new System.Drawing.Size(210, 20);
            this.dtpPaymentDate.TabIndex = 5;
            this.dtpPaymentDate.Value = System.DateTime.Now;
            this.dtpPaymentDate.ValueChanged += new System.EventHandler(this.PaymentPreviewInput_ValueChanged);
            // 
            // btnProcessPayment
            // 
            this.btnProcessPayment.Enabled = false;
            this.btnProcessPayment.Location = new System.Drawing.Point(155, 260);
            this.btnProcessPayment.Name = "btnProcessPayment";
            this.btnProcessPayment.Size = new System.Drawing.Size(210, 25);
            this.btnProcessPayment.TabIndex = 10;
            this.btnProcessPayment.Text = "Process Payment";
            this.btnProcessPayment.UseVisualStyleBackColor = true;
            this.btnProcessPayment.Click += new System.EventHandler(this.btnProcessPayment_Click);
            // 
            // lblReferenceNumber
            // 
            this.lblReferenceNumber.Location = new System.Drawing.Point(15, 142);
            this.lblReferenceNumber.Name = "lblReferenceNumber";
            this.lblReferenceNumber.Size = new System.Drawing.Size(130, 20);
            this.lblReferenceNumber.TabIndex = 6;
            this.lblReferenceNumber.Text = "Reference Number:";
            this.lblReferenceNumber.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtReferenceNumber
            // 
            this.txtReferenceNumber.Location = new System.Drawing.Point(155, 142);
            this.txtReferenceNumber.Name = "txtReferenceNumber";
            this.txtReferenceNumber.Size = new System.Drawing.Size(210, 20);
            this.txtReferenceNumber.TabIndex = 7;
            // 
            // lblRemarks
            // 
            this.lblRemarks.Location = new System.Drawing.Point(15, 178);
            this.lblRemarks.Name = "lblRemarks";
            this.lblRemarks.Size = new System.Drawing.Size(130, 20);
            this.lblRemarks.TabIndex = 8;
            this.lblRemarks.Text = "Remarks:";
            this.lblRemarks.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtRemarks
            // 
            this.txtRemarks.Location = new System.Drawing.Point(155, 178);
            this.txtRemarks.Multiline = true;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRemarks.Size = new System.Drawing.Size(210, 80);
            this.txtRemarks.TabIndex = 9;
            // 
            // grpAllocationPreview
            // 
            this.grpAllocationPreview.Controls.Add(this.btnPreviewAllocation);
            this.grpAllocationPreview.Controls.Add(this.lblTotalAllocated);
            this.grpAllocationPreview.Controls.Add(this.dgvAllocationPreview);
            this.grpAllocationPreview.Location = new System.Drawing.Point(420, 890);
            this.grpAllocationPreview.Name = "grpAllocationPreview";
            this.grpAllocationPreview.Size = new System.Drawing.Size(661, 290);
            this.grpAllocationPreview.TabIndex = 7;
            this.grpAllocationPreview.TabStop = false;
            this.grpAllocationPreview.Text = "Allocation Preview";
            // 
            // btnPreviewAllocation
            // 
            this.btnPreviewAllocation.Enabled = false;
            this.btnPreviewAllocation.Location = new System.Drawing.Point(17, 27);
            this.btnPreviewAllocation.Name = "btnPreviewAllocation";
            this.btnPreviewAllocation.Size = new System.Drawing.Size(150, 27);
            this.btnPreviewAllocation.TabIndex = 0;
            this.btnPreviewAllocation.Text = "Preview Allocation";
            this.btnPreviewAllocation.UseVisualStyleBackColor = true;
            this.btnPreviewAllocation.Click += new System.EventHandler(this.btnPreviewAllocation_Click);
            // 
            // lblTotalAllocated
            // 
            this.lblTotalAllocated.AutoSize = true;
            this.lblTotalAllocated.Location = new System.Drawing.Point(180, 34);
            this.lblTotalAllocated.Name = "lblTotalAllocated";
            this.lblTotalAllocated.Size = new System.Drawing.Size(133, 13);
            this.lblTotalAllocated.TabIndex = 1;
            this.lblTotalAllocated.Text = "Total Allocated: ₱0.00";
            // 
            // dgvAllocationPreview
            // 
            this.dgvAllocationPreview.AllowUserToAddRows = false;
            this.dgvAllocationPreview.AllowUserToDeleteRows = false;
            this.dgvAllocationPreview.AutoGenerateColumns = false;
            this.dgvAllocationPreview.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAllocationPreview.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAllocationPreview.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[]
            {
                new System.Windows.Forms.DataGridViewTextBoxColumn
                {
                    DataPropertyName = "InstallmentNumber",
                    HeaderText = "Installment Number",
                    Name = "InstallmentNumber"
                },
                new System.Windows.Forms.DataGridViewTextBoxColumn
                {
                    DataPropertyName = "DueDate",
                    DefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle { Format = "d" },
                    HeaderText = "Due Date",
                    Name = "DueDate"
                },
                new System.Windows.Forms.DataGridViewTextBoxColumn
                {
                    DataPropertyName = "ServiceChargePaid",
                    DefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle { Format = "₱#,##0.00" },
                    HeaderText = "Service Charge Paid",
                    Name = "ServiceChargePaid"
                },
                new System.Windows.Forms.DataGridViewTextBoxColumn
                {
                    DataPropertyName = "InterestPaid",
                    DefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle { Format = "₱#,##0.00" },
                    HeaderText = "Interest Paid",
                    Name = "InterestPaid"
                },
                new System.Windows.Forms.DataGridViewTextBoxColumn
                {
                    DataPropertyName = "PrincipalPaid",
                    DefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle { Format = "₱#,##0.00" },
                    HeaderText = "Principal Paid",
                    Name = "PrincipalPaid"
                },
                new System.Windows.Forms.DataGridViewTextBoxColumn
                {
                    DataPropertyName = "AllocationAmount",
                    DefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle { Format = "₱#,##0.00" },
                    HeaderText = "Allocation Amount",
                    Name = "AllocationAmount"
                }
            });
            this.dgvAllocationPreview.Location = new System.Drawing.Point(17, 64);
            this.dgvAllocationPreview.MultiSelect = false;
            this.dgvAllocationPreview.Name = "dgvAllocationPreview";
            this.dgvAllocationPreview.ReadOnly = true;
            this.dgvAllocationPreview.RowHeadersVisible = false;
            this.dgvAllocationPreview.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAllocationPreview.Size = new System.Drawing.Size(627, 210);
            this.dgvAllocationPreview.TabIndex = 2;
            // 
            // grpPaymentHistory
            // 
            this.grpPaymentHistory.Controls.Add(this.dgvPaymentHistory);
            this.grpPaymentHistory.Location = new System.Drawing.Point(23, 1195);
            this.grpPaymentHistory.Name = "grpPaymentHistory";
            this.grpPaymentHistory.Size = new System.Drawing.Size(1058, 270);
            this.grpPaymentHistory.TabIndex = 8;
            this.grpPaymentHistory.TabStop = false;
            this.grpPaymentHistory.Text = "Payment History";
            // 
            // dgvPaymentHistory
            // 
            this.dgvPaymentHistory.AllowUserToAddRows = false;
            this.dgvPaymentHistory.AllowUserToDeleteRows = false;
            this.dgvPaymentHistory.AutoGenerateColumns = false;
            this.dgvPaymentHistory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPaymentHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPaymentHistory.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[]
            {
                new System.Windows.Forms.DataGridViewTextBoxColumn
                {
                    DataPropertyName = "PaymentId",
                    HeaderText = "Payment ID",
                    Name = "PaymentId"
                },
                new System.Windows.Forms.DataGridViewTextBoxColumn
                {
                    DataPropertyName = "PaymentDate",
                    DefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle { Format = "g" },
                    HeaderText = "Payment Date",
                    Name = "PaymentDate"
                },
                new System.Windows.Forms.DataGridViewTextBoxColumn
                {
                    DataPropertyName = "PaymentAmount",
                    DefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle { Format = "₱#,##0.00" },
                    HeaderText = "Payment Amount",
                    Name = "PaymentAmount"
                },
                new System.Windows.Forms.DataGridViewTextBoxColumn
                {
                    DataPropertyName = "PaymentMethod",
                    HeaderText = "Payment Method",
                    Name = "PaymentMethod"
                },
                new System.Windows.Forms.DataGridViewTextBoxColumn
                {
                    DataPropertyName = "ReferenceNumber",
                    HeaderText = "Reference Number",
                    Name = "ReferenceNumber"
                },
                new System.Windows.Forms.DataGridViewTextBoxColumn
                {
                    DataPropertyName = "Remarks",
                    HeaderText = "Remarks",
                    Name = "Remarks"
                },
                new System.Windows.Forms.DataGridViewTextBoxColumn
                {
                    DataPropertyName = "PrincipalPaid",
                    DefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle { Format = "₱#,##0.00" },
                    HeaderText = "Principal Paid",
                    Name = "PrincipalPaid"
                },
                new System.Windows.Forms.DataGridViewTextBoxColumn
                {
                    DataPropertyName = "InterestPaid",
                    DefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle { Format = "₱#,##0.00" },
                    HeaderText = "Interest Paid",
                    Name = "InterestPaid"
                },
                new System.Windows.Forms.DataGridViewTextBoxColumn
                {
                    DataPropertyName = "PenaltyPaid",
                    DefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle { Format = "₱#,##0.00" },
                    HeaderText = "Penalty Paid",
                    Name = "PenaltyPaid"
                },
                new System.Windows.Forms.DataGridViewTextBoxColumn
                {
                    DataPropertyName = "ChargesPaid",
                    DefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle { Format = "₱#,##0.00" },
                    HeaderText = "Charges Paid",
                    Name = "ChargesPaid"
                },
                new System.Windows.Forms.DataGridViewTextBoxColumn
                {
                    DataPropertyName = "ProcessedBy",
                    HeaderText = "Processed By",
                    Name = "ProcessedBy"
                }
            });
            this.dgvPaymentHistory.Location = new System.Drawing.Point(17, 28);
            this.dgvPaymentHistory.MultiSelect = false;
            this.dgvPaymentHistory.Name = "dgvPaymentHistory";
            this.dgvPaymentHistory.ReadOnly = true;
            this.dgvPaymentHistory.RowHeadersVisible = false;
            this.dgvPaymentHistory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPaymentHistory.Size = new System.Drawing.Size(1022, 225);
            this.dgvPaymentHistory.TabIndex = 0;
            this.dgvPaymentHistory.SelectionChanged += new System.EventHandler(this.dgvPaymentHistory_SelectionChanged);
            // 
            // grpPaymentAllocationDetails
            // 
            this.grpPaymentAllocationDetails.Controls.Add(this.dgvPaymentAllocationDetails);
            this.grpPaymentAllocationDetails.Location = new System.Drawing.Point(23, 1475);
            this.grpPaymentAllocationDetails.Name = "grpPaymentAllocationDetails";
            this.grpPaymentAllocationDetails.Size = new System.Drawing.Size(1058, 250);
            this.grpPaymentAllocationDetails.TabIndex = 9;
            this.grpPaymentAllocationDetails.TabStop = false;
            this.grpPaymentAllocationDetails.Text = "Selected Payment Allocation Details";
            // 
            // dgvPaymentAllocationDetails
            // 
            this.dgvPaymentAllocationDetails.AllowUserToAddRows = false;
            this.dgvPaymentAllocationDetails.AllowUserToDeleteRows = false;
            this.dgvPaymentAllocationDetails.AutoGenerateColumns = false;
            this.dgvPaymentAllocationDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPaymentAllocationDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPaymentAllocationDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[]
            {
                new System.Windows.Forms.DataGridViewTextBoxColumn
                {
                    DataPropertyName = "InstallmentNumber",
                    HeaderText = "Installment Number",
                    Name = "InstallmentNumber"
                },
                new System.Windows.Forms.DataGridViewTextBoxColumn
                {
                    DataPropertyName = "DueDate",
                    DefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle { Format = "d" },
                    HeaderText = "Due Date",
                    Name = "DueDate"
                },
                new System.Windows.Forms.DataGridViewTextBoxColumn
                {
                    DataPropertyName = "ServiceChargePaid",
                    DefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle { Format = "₱#,##0.00" },
                    HeaderText = "Service Charge Paid",
                    Name = "ServiceChargePaid"
                },
                new System.Windows.Forms.DataGridViewTextBoxColumn
                {
                    DataPropertyName = "InterestPaid",
                    DefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle { Format = "₱#,##0.00" },
                    HeaderText = "Interest Paid",
                    Name = "InterestPaid"
                },
                new System.Windows.Forms.DataGridViewTextBoxColumn
                {
                    DataPropertyName = "PrincipalPaid",
                    DefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle { Format = "₱#,##0.00" },
                    HeaderText = "Principal Paid",
                    Name = "PrincipalPaid"
                },
                new System.Windows.Forms.DataGridViewTextBoxColumn
                {
                    DataPropertyName = "AllocationAmount",
                    DefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle { Format = "₱#,##0.00" },
                    HeaderText = "Allocation Amount",
                    Name = "AllocationAmount"
                }
            });
            this.dgvPaymentAllocationDetails.Location = new System.Drawing.Point(17, 28);
            this.dgvPaymentAllocationDetails.MultiSelect = false;
            this.dgvPaymentAllocationDetails.Name = "dgvPaymentAllocationDetails";
            this.dgvPaymentAllocationDetails.ReadOnly = true;
            this.dgvPaymentAllocationDetails.RowHeadersVisible = false;
            this.dgvPaymentAllocationDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPaymentAllocationDetails.Size = new System.Drawing.Size(1022, 205);
            this.dgvPaymentAllocationDetails.TabIndex = 0;
            // 
            // PaymentProcessingForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.AutoScrollMinSize = new System.Drawing.Size(1104, 1740);
            this.ClientSize = new System.Drawing.Size(1104, 900);
            this.Controls.Add(this.grpAllocationPreview);
            this.Controls.Add(this.grpPaymentInformation);
            this.Controls.Add(this.grpPaymentAllocationDetails);
            this.Controls.Add(this.grpPaymentHistory);
            this.Controls.Add(this.grpLoanDetails);
            this.Controls.Add(this.dgvPaymentSchedules);
            this.Controls.Add(this.lblPaymentSchedules);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.dgvActiveLoans);
            this.Controls.Add(this.lblActiveLoans);
            this.MinimumSize = new System.Drawing.Size(920, 880);
            this.Name = "PaymentProcessingForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Payment Processing";
            this.Load += new System.EventHandler(this.PaymentProcessingForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvActiveLoans)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPaymentSchedules)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPaymentAmount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllocationPreview)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPaymentHistory)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPaymentAllocationDetails)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TextBox AddDetailField(
            System.Windows.Forms.Control parent,
            string labelText,
            string controlName,
            int labelX,
            int textBoxX,
            int y,
            int textBoxWidth)
        {
            System.Windows.Forms.Label label = new System.Windows.Forms.Label();
            label.AutoSize = false;
            label.Location = new System.Drawing.Point(labelX, y + 3);
            label.Name = controlName + "Label";
            label.Size = new System.Drawing.Size(textBoxX - labelX - 8, 20);
            label.TabIndex = 4;
            label.Text = labelText;
            label.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            System.Windows.Forms.TextBox textBox = new System.Windows.Forms.TextBox();
            textBox.Location = new System.Drawing.Point(textBoxX, y);
            textBox.Name = controlName;
            textBox.ReadOnly = true;
            textBox.Size = new System.Drawing.Size(textBoxWidth, 20);
            textBox.TabIndex = 5;
            textBox.TabStop = false;

            parent.Controls.Add(label);
            parent.Controls.Add(textBox);
            return textBox;
        }
    }
}

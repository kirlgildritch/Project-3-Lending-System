namespace LendingSystem.Forms
{
    partial class LoanDisbursementForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblPendingLoans;
        private System.Windows.Forms.DataGridView dgvPendingLoans;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnDisburseLoan;
        private System.Windows.Forms.GroupBox grpLoanDetails;
        private System.Windows.Forms.TextBox txtCustomerFullName;
        private System.Windows.Forms.TextBox txtCustomerContactNumber;
        private System.Windows.Forms.TextBox txtLoanAmount;
        private System.Windows.Forms.TextBox txtInterestRate;
        private System.Windows.Forms.TextBox txtInterestType;
        private System.Windows.Forms.TextBox txtInterestMethod;
        private System.Windows.Forms.TextBox txtTermMonths;
        private System.Windows.Forms.TextBox txtTotalInterest;
        private System.Windows.Forms.TextBox txtServiceCharge;
        private System.Windows.Forms.TextBox txtTotalPayable;
        private System.Windows.Forms.TextBox txtMonthlyAmortization;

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
            this.lblPendingLoans = new System.Windows.Forms.Label();
            this.dgvPendingLoans = new System.Windows.Forms.DataGridView();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnDisburseLoan = new System.Windows.Forms.Button();
            this.grpLoanDetails = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPendingLoans)).BeginInit();
            this.SuspendLayout();

            this.lblPendingLoans.AutoSize = true;
            this.lblPendingLoans.Location = new System.Drawing.Point(20, 20);
            this.lblPendingLoans.Name = "lblPendingLoans";
            this.lblPendingLoans.Size = new System.Drawing.Size(78, 13);
            this.lblPendingLoans.TabIndex = 0;
            this.lblPendingLoans.Text = "Pending Loans";

            this.dgvPendingLoans.AllowUserToAddRows = false;
            this.dgvPendingLoans.AllowUserToDeleteRows = false;
            this.dgvPendingLoans.AutoGenerateColumns = false;
            this.dgvPendingLoans.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPendingLoans.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPendingLoans.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[]
            {
                new System.Windows.Forms.DataGridViewTextBoxColumn
                {
                    DataPropertyName = "LoanId",
                    HeaderText = "Loan ID",
                    Name = "LoanId"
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
                    DataPropertyName = "TotalPayable",
                    DefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle { Format = "N2" },
                    HeaderText = "Total Payable",
                    Name = "TotalPayable"
                },
                new System.Windows.Forms.DataGridViewTextBoxColumn
                {
                    DataPropertyName = "LoanStatus",
                    HeaderText = "Loan Status",
                    Name = "LoanStatus"
                }
            });
            this.dgvPendingLoans.Location = new System.Drawing.Point(23, 45);
            this.dgvPendingLoans.MultiSelect = false;
            this.dgvPendingLoans.Name = "dgvPendingLoans";
            this.dgvPendingLoans.ReadOnly = true;
            this.dgvPendingLoans.RowHeadersVisible = false;
            this.dgvPendingLoans.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPendingLoans.Size = new System.Drawing.Size(1058, 220);
            this.dgvPendingLoans.TabIndex = 1;
            this.dgvPendingLoans.SelectionChanged += new System.EventHandler(this.dgvPendingLoans_SelectionChanged);

            this.btnRefresh.Location = new System.Drawing.Point(878, 14);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(95, 25);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            this.btnDisburseLoan.Enabled = false;
            this.btnDisburseLoan.Location = new System.Drawing.Point(986, 14);
            this.btnDisburseLoan.Name = "btnDisburseLoan";
            this.btnDisburseLoan.Size = new System.Drawing.Size(95, 25);
            this.btnDisburseLoan.TabIndex = 3;
            this.btnDisburseLoan.Text = "Disburse Loan";
            this.btnDisburseLoan.UseVisualStyleBackColor = true;
            this.btnDisburseLoan.Click += new System.EventHandler(this.btnDisburseLoan_Click);

            this.grpLoanDetails.Location = new System.Drawing.Point(23, 282);
            this.grpLoanDetails.Name = "grpLoanDetails";
            this.grpLoanDetails.Size = new System.Drawing.Size(1058, 325);
            this.grpLoanDetails.TabIndex = 4;
            this.grpLoanDetails.TabStop = false;
            this.grpLoanDetails.Text = "Selected Loan Details";

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1104, 625);
            this.Controls.Add(this.grpLoanDetails);
            this.Controls.Add(this.btnDisburseLoan);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.dgvPendingLoans);
            this.Controls.Add(this.lblPendingLoans);
            this.MinimumSize = new System.Drawing.Size(920, 620);
            this.Name = "LoanDisbursementForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Loan Disbursement";
            this.Load += new System.EventHandler(this.LoanDisbursementForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPendingLoans)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

    }
}

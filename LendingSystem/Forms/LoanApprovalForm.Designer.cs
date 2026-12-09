
namespace LendingSystem.Forms
{
    partial class LoanApprovalForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblApplications;
        private System.Windows.Forms.DataGridView dgvApplications;

        private System.Windows.Forms.Label lblApplicationDetails;
        private System.Windows.Forms.Label lblApplicationId;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.Label lblLoanProduct;
        private System.Windows.Forms.Label lblRequestedAmount;
        private System.Windows.Forms.Label lblApplicationStatus;

        private System.Windows.Forms.Label lblApprovedAmount;
        private System.Windows.Forms.TextBox txtApprovedAmount;

        private System.Windows.Forms.Label lblRemarks;
        private System.Windows.Forms.TextBox txtRemarks;

        private System.Windows.Forms.Label lblConditions;
        private System.Windows.Forms.TextBox txtConditions;

        private System.Windows.Forms.Button btnApprove;
        private System.Windows.Forms.Button btnConditionalApprove;
        private System.Windows.Forms.Button btnReject;
        private System.Windows.Forms.Button btnRecommend;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnClose;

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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblApplications = new System.Windows.Forms.Label();
            this.dgvApplications = new System.Windows.Forms.DataGridView();
            this.lblApplicationDetails = new System.Windows.Forms.Label();
            this.lblApplicationId = new System.Windows.Forms.Label();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.lblLoanProduct = new System.Windows.Forms.Label();
            this.lblRequestedAmount = new System.Windows.Forms.Label();
            this.lblApplicationStatus = new System.Windows.Forms.Label();
            this.lblApprovedAmount = new System.Windows.Forms.Label();
            this.txtApprovedAmount = new System.Windows.Forms.TextBox();
            this.lblRemarks = new System.Windows.Forms.Label();
            this.txtRemarks = new System.Windows.Forms.TextBox();
            this.lblConditions = new System.Windows.Forms.Label();
            this.txtConditions = new System.Windows.Forms.TextBox();
            this.btnApprove = new System.Windows.Forms.Button();
            this.btnConditionalApprove = new System.Windows.Forms.Button();
            this.btnReject = new System.Windows.Forms.Button();
            this.btnRecommend = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblConditionList = new System.Windows.Forms.Label();
            this.dgvConditions = new System.Windows.Forms.DataGridView();
            this.btnMarkSatisfied = new System.Windows.Forms.Button();
            this.btnFinalizeConditional = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvApplications)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvConditions)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(19, 16);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(339, 32);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Loan Approval Management";
            // 
            // lblApplications
            // 
            this.lblApplications.AutoSize = true;
            this.lblApplications.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblApplications.Location = new System.Drawing.Point(22, 61);
            this.lblApplications.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblApplications.Name = "lblApplications";
            this.lblApplications.Size = new System.Drawing.Size(134, 20);
            this.lblApplications.TabIndex = 1;
            this.lblApplications.Text = "Loan Applications";
            // 
            // dgvApplications
            // 
            this.dgvApplications.AllowUserToAddRows = false;
            this.dgvApplications.AllowUserToDeleteRows = false;
            this.dgvApplications.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvApplications.BackgroundColor = System.Drawing.Color.White;
            this.dgvApplications.Location = new System.Drawing.Point(22, 85);
            this.dgvApplications.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvApplications.MultiSelect = false;
            this.dgvApplications.Name = "dgvApplications";
            this.dgvApplications.ReadOnly = true;
            this.dgvApplications.RowHeadersVisible = false;
            this.dgvApplications.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvApplications.Size = new System.Drawing.Size(772, 179);
            this.dgvApplications.TabIndex = 2;
            this.dgvApplications.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvApplications_CellClick);
            // 
            // lblApplicationDetails
            // 
            this.lblApplicationDetails.AutoSize = true;
            this.lblApplicationDetails.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblApplicationDetails.Location = new System.Drawing.Point(22, 280);
            this.lblApplicationDetails.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblApplicationDetails.Name = "lblApplicationDetails";
            this.lblApplicationDetails.Size = new System.Drawing.Size(203, 20);
            this.lblApplicationDetails.TabIndex = 3;
            this.lblApplicationDetails.Text = "Selected Application Details";
            // 
            // lblApplicationId
            // 
            this.lblApplicationId.AutoSize = true;
            this.lblApplicationId.Location = new System.Drawing.Point(26, 313);
            this.lblApplicationId.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblApplicationId.Name = "lblApplicationId";
            this.lblApplicationId.Size = new System.Drawing.Size(82, 13);
            this.lblApplicationId.TabIndex = 4;
            this.lblApplicationId.Text = "Application ID: -";
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Location = new System.Drawing.Point(26, 341);
            this.lblCustomer.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(60, 13);
            this.lblCustomer.TabIndex = 5;
            this.lblCustomer.Text = "Customer: -";
            // 
            // lblLoanProduct
            // 
            this.lblLoanProduct.AutoSize = true;
            this.lblLoanProduct.Location = new System.Drawing.Point(26, 370);
            this.lblLoanProduct.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblLoanProduct.Name = "lblLoanProduct";
            this.lblLoanProduct.Size = new System.Drawing.Size(80, 13);
            this.lblLoanProduct.TabIndex = 6;
            this.lblLoanProduct.Text = "Loan Product: -";
            // 
            // lblRequestedAmount
            // 
            this.lblRequestedAmount.AutoSize = true;
            this.lblRequestedAmount.Location = new System.Drawing.Point(375, 313);
            this.lblRequestedAmount.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblRequestedAmount.Name = "lblRequestedAmount";
            this.lblRequestedAmount.Size = new System.Drawing.Size(107, 13);
            this.lblRequestedAmount.TabIndex = 7;
            this.lblRequestedAmount.Text = "Requested Amount: -";
            // 
            // lblApplicationStatus
            // 
            this.lblApplicationStatus.AutoSize = true;
            this.lblApplicationStatus.Location = new System.Drawing.Point(375, 341);
            this.lblApplicationStatus.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblApplicationStatus.Name = "lblApplicationStatus";
            this.lblApplicationStatus.Size = new System.Drawing.Size(46, 13);
            this.lblApplicationStatus.TabIndex = 8;
            this.lblApplicationStatus.Text = "Status: -";
            // 
            // lblApprovedAmount
            // 
            this.lblApprovedAmount.AutoSize = true;
            this.lblApprovedAmount.Location = new System.Drawing.Point(26, 406);
            this.lblApprovedAmount.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblApprovedAmount.Name = "lblApprovedAmount";
            this.lblApprovedAmount.Size = new System.Drawing.Size(95, 13);
            this.lblApprovedAmount.TabIndex = 9;
            this.lblApprovedAmount.Text = "Approved Amount:";
            // 
            // txtApprovedAmount
            // 
            this.txtApprovedAmount.Location = new System.Drawing.Point(124, 404);
            this.txtApprovedAmount.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtApprovedAmount.Name = "txtApprovedAmount";
            this.txtApprovedAmount.Size = new System.Drawing.Size(188, 20);
            this.txtApprovedAmount.TabIndex = 10;
            // 
            // lblRemarks
            // 
            this.lblRemarks.AutoSize = true;
            this.lblRemarks.Location = new System.Drawing.Point(26, 439);
            this.lblRemarks.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblRemarks.Name = "lblRemarks";
            this.lblRemarks.Size = new System.Drawing.Size(148, 13);
            this.lblRemarks.TabIndex = 11;
            this.lblRemarks.Text = "Remarks / Rejection Reason:";
            // 
            // txtRemarks
            // 
            this.txtRemarks.Location = new System.Drawing.Point(165, 436);
            this.txtRemarks.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtRemarks.Multiline = true;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRemarks.Size = new System.Drawing.Size(631, 45);
            this.txtRemarks.TabIndex = 12;
            // 
            // lblConditions
            // 
            this.lblConditions.AutoSize = true;
            this.lblConditions.Location = new System.Drawing.Point(26, 496);
            this.lblConditions.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblConditions.Name = "lblConditions";
            this.lblConditions.Size = new System.Drawing.Size(168, 13);
            this.lblConditions.TabIndex = 13;
            this.lblConditions.Text = "Approval Conditions (one per line):";
            // 
            // txtConditions
            // 
            this.txtConditions.Location = new System.Drawing.Point(195, 493);
            this.txtConditions.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtConditions.Multiline = true;
            this.txtConditions.Name = "txtConditions";
            this.txtConditions.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtConditions.Size = new System.Drawing.Size(601, 45);
            this.txtConditions.TabIndex = 14;
            // 
            // btnApprove
            // 
            this.btnApprove.Location = new System.Drawing.Point(22, 552);
            this.btnApprove.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnApprove.Name = "btnApprove";
            this.btnApprove.Size = new System.Drawing.Size(90, 28);
            this.btnApprove.TabIndex = 15;
            this.btnApprove.Text = "Approve";
            this.btnApprove.Click += new System.EventHandler(this.btnApprove_Click);
            // 
            // btnConditionalApprove
            // 
            this.btnConditionalApprove.Location = new System.Drawing.Point(120, 552);
            this.btnConditionalApprove.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnConditionalApprove.Name = "btnConditionalApprove";
            this.btnConditionalApprove.Size = new System.Drawing.Size(128, 28);
            this.btnConditionalApprove.TabIndex = 16;
            this.btnConditionalApprove.Text = "Conditional Approval";
            this.btnConditionalApprove.Click += new System.EventHandler(this.btnConditionalApprove_Click);
            // 
            // btnReject
            // 
            this.btnReject.Location = new System.Drawing.Point(255, 552);
            this.btnReject.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnReject.Name = "btnReject";
            this.btnReject.Size = new System.Drawing.Size(90, 28);
            this.btnReject.TabIndex = 17;
            this.btnReject.Text = "Reject";
            this.btnReject.Click += new System.EventHandler(this.btnReject_Click);
            // 
            // btnRecommend
            // 
            this.btnRecommend.Location = new System.Drawing.Point(352, 552);
            this.btnRecommend.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnRecommend.Name = "btnRecommend";
            this.btnRecommend.Size = new System.Drawing.Size(128, 28);
            this.btnRecommend.TabIndex = 18;
            this.btnRecommend.Text = "Recommend";
            this.btnRecommend.Click += new System.EventHandler(this.btnRecommend_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(600, 552);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(90, 28);
            this.btnRefresh.TabIndex = 19;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(698, 552);
            this.btnClose.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(90, 28);
            this.btnClose.TabIndex = 20;
            this.btnClose.Text = "Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblConditionList
            // 
            this.lblConditionList.AutoSize = true;
            this.lblConditionList.Location = new System.Drawing.Point(814, 70);
            this.lblConditionList.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblConditionList.Name = "lblConditionList";
            this.lblConditionList.Size = new System.Drawing.Size(56, 13);
            this.lblConditionList.TabIndex = 21;
            this.lblConditionList.Text = "Conditions";
            // 
            // dgvConditions
            // 
            this.dgvConditions.AllowUserToAddRows = false;
            this.dgvConditions.AllowUserToDeleteRows = false;
            this.dgvConditions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvConditions.BackgroundColor = System.Drawing.Color.White;
            this.dgvConditions.Location = new System.Drawing.Point(817, 85);
            this.dgvConditions.Margin = new System.Windows.Forms.Padding(2);
            this.dgvConditions.MultiSelect = false;
            this.dgvConditions.Name = "dgvConditions";
            this.dgvConditions.ReadOnly = true;
            this.dgvConditions.RowHeadersVisible = false;
            this.dgvConditions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvConditions.Size = new System.Drawing.Size(433, 179);
            this.dgvConditions.TabIndex = 22;
            // 
            // btnMarkSatisfied
            // 
            this.btnMarkSatisfied.Location = new System.Drawing.Point(828, 298);
            this.btnMarkSatisfied.Margin = new System.Windows.Forms.Padding(2);
            this.btnMarkSatisfied.Name = "btnMarkSatisfied";
            this.btnMarkSatisfied.Size = new System.Drawing.Size(112, 28);
            this.btnMarkSatisfied.TabIndex = 23;
            this.btnMarkSatisfied.Text = "Marke as Satisfied";
            this.btnMarkSatisfied.Click += new System.EventHandler(this.btnMarkSatisfied_Click);
            // 
            // btnFinalizeConditional
            // 
            this.btnFinalizeConditional.Location = new System.Drawing.Point(944, 298);
            this.btnFinalizeConditional.Margin = new System.Windows.Forms.Padding(2);
            this.btnFinalizeConditional.Name = "btnFinalizeConditional";
            this.btnFinalizeConditional.Size = new System.Drawing.Size(156, 28);
            this.btnFinalizeConditional.TabIndex = 24;
            this.btnFinalizeConditional.Text = "Finalize Conditional Approval";
            this.btnFinalizeConditional.Click += new System.EventHandler(this.btnFinalizeConditional_Click);
            // 
            // LoanApprovalForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1264, 609);
            this.Controls.Add(this.btnFinalizeConditional);
            this.Controls.Add(this.btnMarkSatisfied);
            this.Controls.Add(this.dgvConditions);
            this.Controls.Add(this.lblConditionList);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblApplications);
            this.Controls.Add(this.dgvApplications);
            this.Controls.Add(this.lblApplicationDetails);
            this.Controls.Add(this.lblApplicationId);
            this.Controls.Add(this.lblCustomer);
            this.Controls.Add(this.lblLoanProduct);
            this.Controls.Add(this.lblRequestedAmount);
            this.Controls.Add(this.lblApplicationStatus);
            this.Controls.Add(this.lblApprovedAmount);
            this.Controls.Add(this.txtApprovedAmount);
            this.Controls.Add(this.lblRemarks);
            this.Controls.Add(this.txtRemarks);
            this.Controls.Add(this.lblConditions);
            this.Controls.Add(this.txtConditions);
            this.Controls.Add(this.btnApprove);
            this.Controls.Add(this.btnConditionalApprove);
            this.Controls.Add(this.btnReject);
            this.Controls.Add(this.btnRecommend);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnClose);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MinimumSize = new System.Drawing.Size(716, 535);
            this.Name = "LoanApprovalForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Loan Approval Management";
            ((System.ComponentModel.ISupportInitialize)(this.dgvApplications)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvConditions)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label lblConditionList;
        private System.Windows.Forms.DataGridView dgvConditions;
        private System.Windows.Forms.Button btnMarkSatisfied;
        private System.Windows.Forms.Button btnFinalizeConditional;
    }
}

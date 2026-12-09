namespace LendingSystem.Forms
{
    partial class LoanApplicationDocumentForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblApplication = new System.Windows.Forms.Label();
            this.lblDocumentStatus = new System.Windows.Forms.Label();
            this.lblChecklistFilter = new System.Windows.Forms.Label();
            this.lblChecklistSummary = new System.Windows.Forms.Label();
            this.cmbApplication = new System.Windows.Forms.ComboBox();
            this.cmbChecklistFilter = new System.Windows.Forms.ComboBox();
            this.lblApplicationId = new System.Windows.Forms.Label();
            this.txtApplicationId = new System.Windows.Forms.TextBox();
            this.lblBorrower = new System.Windows.Forms.Label();
            this.txtBorrower = new System.Windows.Forms.TextBox();
            this.lblLoanProductName = new System.Windows.Forms.Label();
            this.txtLoanProductName = new System.Windows.Forms.TextBox();
            this.dgvDocuments = new System.Windows.Forms.DataGridView();
            this.cmbDocumentStatus = new System.Windows.Forms.ComboBox();
            this.lblSubmissionDate = new System.Windows.Forms.Label();
            this.dtpSubmissionDate = new System.Windows.Forms.DateTimePicker();
            this.lblRemarks = new System.Windows.Forms.Label();
            this.txtRemarks = new System.Windows.Forms.TextBox();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDocuments)).BeginInit();
            this.SuspendLayout();
            // 
            // lblApplication
            // 
            this.lblApplication.AutoSize = true;
            this.lblApplication.Location = new System.Drawing.Point(64, 72);
            this.lblApplication.Name = "lblApplication";
            this.lblApplication.Size = new System.Drawing.Size(89, 13);
            this.lblApplication.TabIndex = 0;
            this.lblApplication.Text = "Loan Application:";
            // 
            // lblDocumentStatus
            // 
            this.lblDocumentStatus.AutoSize = true;
            this.lblDocumentStatus.Location = new System.Drawing.Point(64, 424);
            this.lblDocumentStatus.Name = "lblDocumentStatus";
            this.lblDocumentStatus.Size = new System.Drawing.Size(92, 13);
            this.lblDocumentStatus.TabIndex = 1;
            this.lblDocumentStatus.Text = "Review Status:";
            // 
            // cmbApplication
            // 
            this.cmbApplication.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbApplication.FormattingEnabled = true;
            this.cmbApplication.Location = new System.Drawing.Point(172, 64);
            this.cmbApplication.Name = "cmbApplication";
            this.cmbApplication.Size = new System.Drawing.Size(207, 21);
            this.cmbApplication.TabIndex = 2;
            this.cmbApplication.SelectedIndexChanged += new System.EventHandler(this.cmbApplication_SelectedIndexChanged);
            // 
            // lblBorrower
            // 
            this.lblBorrower.AutoSize = true;
            this.lblBorrower.Location = new System.Drawing.Point(332, 112);
            this.lblBorrower.Name = "lblBorrower";
            this.lblBorrower.Size = new System.Drawing.Size(52, 13);
            this.lblBorrower.TabIndex = 3;
            this.lblBorrower.Text = "Borrower:";
            // 
            // lblApplicationId
            // 
            this.lblApplicationId.AutoSize = true;
            this.lblApplicationId.Location = new System.Drawing.Point(64, 112);
            this.lblApplicationId.Name = "lblApplicationId";
            this.lblApplicationId.Size = new System.Drawing.Size(78, 13);
            this.lblApplicationId.TabIndex = 4;
            this.lblApplicationId.Text = "Application ID:";
            // 
            // txtApplicationId
            // 
            this.txtApplicationId.Location = new System.Drawing.Point(172, 109);
            this.txtApplicationId.Name = "txtApplicationId";
            this.txtApplicationId.ReadOnly = true;
            this.txtApplicationId.Size = new System.Drawing.Size(145, 20);
            this.txtApplicationId.TabIndex = 5;
            this.txtApplicationId.TabStop = false;
            // 
            // txtBorrower
            // 
            this.txtBorrower.Location = new System.Drawing.Point(430, 109);
            this.txtBorrower.Name = "txtBorrower";
            this.txtBorrower.ReadOnly = true;
            this.txtBorrower.Size = new System.Drawing.Size(369, 20);
            this.txtBorrower.TabIndex = 6;
            this.txtBorrower.TabStop = false;
            // 
            // lblLoanProductName
            // 
            this.lblLoanProductName.AutoSize = true;
            this.lblLoanProductName.Location = new System.Drawing.Point(64, 152);
            this.lblLoanProductName.Name = "lblLoanProductName";
            this.lblLoanProductName.Size = new System.Drawing.Size(68, 13);
            this.lblLoanProductName.TabIndex = 7;
            this.lblLoanProductName.Text = "Loan Product:";
            // 
            // txtLoanProductName
            // 
            this.txtLoanProductName.Location = new System.Drawing.Point(172, 149);
            this.txtLoanProductName.Name = "txtLoanProductName";
            this.txtLoanProductName.ReadOnly = true;
            this.txtLoanProductName.Size = new System.Drawing.Size(627, 20);
            this.txtLoanProductName.TabIndex = 8;
            this.txtLoanProductName.TabStop = false;
            // 
            // dgvDocuments
            // 
            this.dgvDocuments.AllowUserToAddRows = false;
            this.dgvDocuments.AllowUserToDeleteRows = false;
            this.dgvDocuments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDocuments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDocuments.Location = new System.Drawing.Point(67, 192);
            this.dgvDocuments.MultiSelect = false;
            this.dgvDocuments.Name = "dgvDocuments";
            this.dgvDocuments.ReadOnly = true;
            this.dgvDocuments.RowHeadersVisible = false;
            this.dgvDocuments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDocuments.Size = new System.Drawing.Size(732, 187);
            this.dgvDocuments.TabIndex = 5;
            this.dgvDocuments.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDocuments_CellClick);
            this.dgvDocuments.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvDocuments_CellFormatting);
            // 
            // lblChecklistFilter
            // 
            this.lblChecklistFilter.AutoSize = true;
            this.lblChecklistFilter.Location = new System.Drawing.Point(67, 392);
            this.lblChecklistFilter.Name = "lblChecklistFilter";
            this.lblChecklistFilter.Size = new System.Drawing.Size(35, 13);
            this.lblChecklistFilter.TabIndex = 13;
            this.lblChecklistFilter.Text = "Show:";
            // 
            // cmbChecklistFilter
            // 
            this.cmbChecklistFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbChecklistFilter.FormattingEnabled = true;
            this.cmbChecklistFilter.Location = new System.Drawing.Point(112, 388);
            this.cmbChecklistFilter.Name = "cmbChecklistFilter";
            this.cmbChecklistFilter.Size = new System.Drawing.Size(190, 21);
            this.cmbChecklistFilter.TabIndex = 14;
            this.cmbChecklistFilter.SelectedIndexChanged += new System.EventHandler(this.cmbChecklistFilter_SelectedIndexChanged);
            // 
            // lblChecklistSummary
            // 
            this.lblChecklistSummary.AutoEllipsis = true;
            this.lblChecklistSummary.Location = new System.Drawing.Point(318, 392);
            this.lblChecklistSummary.Name = "lblChecklistSummary";
            this.lblChecklistSummary.Size = new System.Drawing.Size(481, 20);
            this.lblChecklistSummary.TabIndex = 15;
            this.lblChecklistSummary.Text = "Select an application to view its document checklist.";
            this.lblChecklistSummary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbDocumentStatus
            // 
            this.cmbDocumentStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDocumentStatus.FormattingEnabled = true;
            this.cmbDocumentStatus.Location = new System.Drawing.Point(172, 421);
            this.cmbDocumentStatus.Name = "cmbDocumentStatus";
            this.cmbDocumentStatus.Size = new System.Drawing.Size(207, 21);
            this.cmbDocumentStatus.TabIndex = 6;
            // 
            // lblSubmissionDate
            // 
            this.lblSubmissionDate.AutoSize = true;
            this.lblSubmissionDate.Location = new System.Drawing.Point(64, 472);
            this.lblSubmissionDate.Name = "lblSubmissionDate";
            this.lblSubmissionDate.Size = new System.Drawing.Size(89, 13);
            this.lblSubmissionDate.TabIndex = 7;
            this.lblSubmissionDate.Text = "Submission Date:";
            // 
            // dtpSubmissionDate
            // 
            this.dtpSubmissionDate.Checked = false;
            this.dtpSubmissionDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpSubmissionDate.Location = new System.Drawing.Point(172, 472);
            this.dtpSubmissionDate.Name = "dtpSubmissionDate";
            this.dtpSubmissionDate.ShowCheckBox = true;
            this.dtpSubmissionDate.Size = new System.Drawing.Size(207, 20);
            this.dtpSubmissionDate.TabIndex = 8;
            // 
            // lblRemarks
            // 
            this.lblRemarks.AutoSize = true;
            this.lblRemarks.Location = new System.Drawing.Point(67, 514);
            this.lblRemarks.Name = "lblRemarks";
            this.lblRemarks.Size = new System.Drawing.Size(52, 13);
            this.lblRemarks.TabIndex = 9;
            this.lblRemarks.Text = "Remarks:";
            // 
            // txtRemarks
            // 
            this.txtRemarks.Location = new System.Drawing.Point(172, 511);
            this.txtRemarks.MaxLength = 255;
            this.txtRemarks.Multiline = true;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRemarks.Size = new System.Drawing.Size(207, 97);
            this.txtRemarks.TabIndex = 10;
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(589, 565);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(102, 43);
            this.btnUpdate.TabIndex = 11;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(697, 565);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(102, 43);
            this.btnClear.TabIndex = 12;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // LoanApplicationDocumentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 620);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.txtRemarks);
            this.Controls.Add(this.lblRemarks);
            this.Controls.Add(this.dtpSubmissionDate);
            this.Controls.Add(this.lblSubmissionDate);
            this.Controls.Add(this.cmbDocumentStatus);
            this.Controls.Add(this.dgvDocuments);
            this.Controls.Add(this.lblChecklistSummary);
            this.Controls.Add(this.cmbChecklistFilter);
            this.Controls.Add(this.lblChecklistFilter);
            this.Controls.Add(this.txtLoanProductName);
            this.Controls.Add(this.lblLoanProductName);
            this.Controls.Add(this.txtBorrower);
            this.Controls.Add(this.lblBorrower);
            this.Controls.Add(this.txtApplicationId);
            this.Controls.Add(this.lblApplicationId);
            this.Controls.Add(this.cmbApplication);
            this.Controls.Add(this.lblDocumentStatus);
            this.Controls.Add(this.lblApplication);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "LoanApplicationDocumentForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Manage Loan Application Documents";
            this.Load += new System.EventHandler(this.LoanApplicationDocumentForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDocuments)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblApplication;
        private System.Windows.Forms.Label lblDocumentStatus;
        private System.Windows.Forms.Label lblChecklistFilter;
        private System.Windows.Forms.Label lblChecklistSummary;
        private System.Windows.Forms.ComboBox cmbApplication;
        private System.Windows.Forms.ComboBox cmbChecklistFilter;
        private System.Windows.Forms.Label lblApplicationId;
        private System.Windows.Forms.TextBox txtApplicationId;
        private System.Windows.Forms.Label lblBorrower;
        private System.Windows.Forms.TextBox txtBorrower;
        private System.Windows.Forms.Label lblLoanProductName;
        private System.Windows.Forms.TextBox txtLoanProductName;
        private System.Windows.Forms.DataGridView dgvDocuments;
        private System.Windows.Forms.ComboBox cmbDocumentStatus;
        private System.Windows.Forms.Label lblSubmissionDate;
        private System.Windows.Forms.DateTimePicker dtpSubmissionDate;
        private System.Windows.Forms.Label lblRemarks;
        private System.Windows.Forms.TextBox txtRemarks;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnClear;
    }
}

namespace LendingSystem.Forms
{
    partial class LoanApplicationForm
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.grpApplicationDetails = new System.Windows.Forms.GroupBox();
            this.cmbLoanProduct = new System.Windows.Forms.ComboBox();
            this.lblLoanProduct = new System.Windows.Forms.Label();
            this.txtCollateralOwner = new System.Windows.Forms.TextBox();
            this.lblCollateralOwner = new System.Windows.Forms.Label();
            this.txtCollateralEstimatedValue = new System.Windows.Forms.TextBox();
            this.lblCollateralEstimatedValue = new System.Windows.Forms.Label();
            this.txtCollateralDescription = new System.Windows.Forms.TextBox();
            this.lblCollateralDescription = new System.Windows.Forms.Label();
            this.cmbCoMaker = new System.Windows.Forms.ComboBox();
            this.lblCoMaker = new System.Windows.Forms.Label();
            this.dtpDesiredReleaseDate = new System.Windows.Forms.DateTimePicker();
            this.lblDesiredReleaseDate = new System.Windows.Forms.Label();
            this.txtLoanPurpose = new System.Windows.Forms.TextBox();
            this.lblLoanPurpose = new System.Windows.Forms.Label();
            this.txtRequestedAmount = new System.Windows.Forms.TextBox();
            this.lblRequestedAmount = new System.Windows.Forms.Label();
            this.cmbLoanProductTerm = new System.Windows.Forms.ComboBox();
            this.lblLoanProductTerm = new System.Windows.Forms.Label();
            this.cmbCustomer = new System.Windows.Forms.ComboBox();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.dgvLoanApplications = new System.Windows.Forms.DataGridView();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblStatusFilter = new System.Windows.Forms.Label();
            this.cmbStatusFilter = new System.Windows.Forms.ComboBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.lblSearch = new System.Windows.Forms.Label();
            this.btnEvaluateApplication = new System.Windows.Forms.Button();
            this.grpApplicationDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoanApplications)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(421, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(374, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "LOAN APPLICATION MANAGEMENT";
            // 
            // grpApplicationDetails
            // 
            this.grpApplicationDetails.Controls.Add(this.cmbLoanProduct);
            this.grpApplicationDetails.Controls.Add(this.lblLoanProduct);
            this.grpApplicationDetails.Controls.Add(this.txtCollateralOwner);
            this.grpApplicationDetails.Controls.Add(this.lblCollateralOwner);
            this.grpApplicationDetails.Controls.Add(this.txtCollateralEstimatedValue);
            this.grpApplicationDetails.Controls.Add(this.lblCollateralEstimatedValue);
            this.grpApplicationDetails.Controls.Add(this.txtCollateralDescription);
            this.grpApplicationDetails.Controls.Add(this.lblCollateralDescription);
            this.grpApplicationDetails.Controls.Add(this.cmbCoMaker);
            this.grpApplicationDetails.Controls.Add(this.lblCoMaker);
            this.grpApplicationDetails.Controls.Add(this.dtpDesiredReleaseDate);
            this.grpApplicationDetails.Controls.Add(this.lblDesiredReleaseDate);
            this.grpApplicationDetails.Controls.Add(this.txtLoanPurpose);
            this.grpApplicationDetails.Controls.Add(this.lblLoanPurpose);
            this.grpApplicationDetails.Controls.Add(this.txtRequestedAmount);
            this.grpApplicationDetails.Controls.Add(this.lblRequestedAmount);
            this.grpApplicationDetails.Controls.Add(this.cmbLoanProductTerm);
            this.grpApplicationDetails.Controls.Add(this.lblLoanProductTerm);
            this.grpApplicationDetails.Controls.Add(this.cmbCustomer);
            this.grpApplicationDetails.Controls.Add(this.lblCustomer);
            this.grpApplicationDetails.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpApplicationDetails.ImeMode = System.Windows.Forms.ImeMode.Off;
            this.grpApplicationDetails.Location = new System.Drawing.Point(30, 65);
            this.grpApplicationDetails.Name = "grpApplicationDetails";
            this.grpApplicationDetails.Size = new System.Drawing.Size(1120, 252);
            this.grpApplicationDetails.TabIndex = 1;
            this.grpApplicationDetails.TabStop = false;
            this.grpApplicationDetails.Text = "Application Details";
            // 
            // cmbLoanProduct
            // 
            this.cmbLoanProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLoanProduct.FormattingEnabled = true;
            this.cmbLoanProduct.Location = new System.Drawing.Point(120, 67);
            this.cmbLoanProduct.Name = "cmbLoanProduct";
            this.cmbLoanProduct.Size = new System.Drawing.Size(300, 23);
            this.cmbLoanProduct.TabIndex = 19;
            this.cmbLoanProduct.SelectedIndexChanged += new System.EventHandler(this.cmbLoanProduct_SelectedIndexChanged);
            // 
            // lblLoanProduct
            // 
            this.lblLoanProduct.AutoSize = true;
            this.lblLoanProduct.Location = new System.Drawing.Point(20, 70);
            this.lblLoanProduct.Name = "lblLoanProduct";
            this.lblLoanProduct.Size = new System.Drawing.Size(81, 15);
            this.lblLoanProduct.TabIndex = 18;
            this.lblLoanProduct.Text = "Loan Product:";
            // 
            // txtCollateralOwner
            // 
            this.txtCollateralOwner.Location = new System.Drawing.Point(590, 190);
            this.txtCollateralOwner.Name = "txtCollateralOwner";
            this.txtCollateralOwner.Size = new System.Drawing.Size(200, 23);
            this.txtCollateralOwner.TabIndex = 17;
            // 
            // lblCollateralOwner
            // 
            this.lblCollateralOwner.AutoSize = true;
            this.lblCollateralOwner.Location = new System.Drawing.Point(450, 195);
            this.lblCollateralOwner.Name = "lblCollateralOwner";
            this.lblCollateralOwner.Size = new System.Drawing.Size(98, 15);
            this.lblCollateralOwner.TabIndex = 16;
            this.lblCollateralOwner.Text = "Collateral Owner:";
            // 
            // txtCollateralEstimatedValue
            // 
            this.txtCollateralEstimatedValue.Location = new System.Drawing.Point(590, 150);
            this.txtCollateralEstimatedValue.Name = "txtCollateralEstimatedValue";
            this.txtCollateralEstimatedValue.Size = new System.Drawing.Size(200, 23);
            this.txtCollateralEstimatedValue.TabIndex = 15;
            // 
            // lblCollateralEstimatedValue
            // 
            this.lblCollateralEstimatedValue.AutoSize = true;
            this.lblCollateralEstimatedValue.Location = new System.Drawing.Point(450, 155);
            this.lblCollateralEstimatedValue.Name = "lblCollateralEstimatedValue";
            this.lblCollateralEstimatedValue.Size = new System.Drawing.Size(93, 15);
            this.lblCollateralEstimatedValue.TabIndex = 14;
            this.lblCollateralEstimatedValue.Text = "Estimated Value:";
            // 
            // txtCollateralDescription
            // 
            this.txtCollateralDescription.Location = new System.Drawing.Point(150, 177);
            this.txtCollateralDescription.Name = "txtCollateralDescription";
            this.txtCollateralDescription.Size = new System.Drawing.Size(270, 23);
            this.txtCollateralDescription.TabIndex = 13;
            // 
            // lblCollateralDescription
            // 
            this.lblCollateralDescription.AutoSize = true;
            this.lblCollateralDescription.Location = new System.Drawing.Point(20, 182);
            this.lblCollateralDescription.Name = "lblCollateralDescription";
            this.lblCollateralDescription.Size = new System.Drawing.Size(123, 15);
            this.lblCollateralDescription.TabIndex = 12;
            this.lblCollateralDescription.Text = "Collateral Description:";
            // 
            // cmbCoMaker
            // 
            this.cmbCoMaker.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCoMaker.FormattingEnabled = true;
            this.cmbCoMaker.Location = new System.Drawing.Point(120, 137);
            this.cmbCoMaker.Name = "cmbCoMaker";
            this.cmbCoMaker.Size = new System.Drawing.Size(300, 23);
            this.cmbCoMaker.TabIndex = 11;
            // 
            // lblCoMaker
            // 
            this.lblCoMaker.AutoSize = true;
            this.lblCoMaker.Location = new System.Drawing.Point(20, 142);
            this.lblCoMaker.Name = "lblCoMaker";
            this.lblCoMaker.Size = new System.Drawing.Size(63, 15);
            this.lblCoMaker.TabIndex = 10;
            this.lblCoMaker.Text = "Co-maker:";
            // 
            // dtpDesiredReleaseDate
            // 
            this.dtpDesiredReleaseDate.Location = new System.Drawing.Point(590, 110);
            this.dtpDesiredReleaseDate.Name = "dtpDesiredReleaseDate";
            this.dtpDesiredReleaseDate.ShowCheckBox = true;
            this.dtpDesiredReleaseDate.Size = new System.Drawing.Size(200, 23);
            this.dtpDesiredReleaseDate.TabIndex = 9;
            // 
            // lblDesiredReleaseDate
            // 
            this.lblDesiredReleaseDate.AutoSize = true;
            this.lblDesiredReleaseDate.Location = new System.Drawing.Point(450, 115);
            this.lblDesiredReleaseDate.Name = "lblDesiredReleaseDate";
            this.lblDesiredReleaseDate.Size = new System.Drawing.Size(118, 15);
            this.lblDesiredReleaseDate.TabIndex = 8;
            this.lblDesiredReleaseDate.Text = "Desired Release Date:";
            // 
            // txtLoanPurpose
            // 
            this.txtLoanPurpose.Location = new System.Drawing.Point(590, 70);
            this.txtLoanPurpose.Name = "txtLoanPurpose";
            this.txtLoanPurpose.Size = new System.Drawing.Size(350, 23);
            this.txtLoanPurpose.TabIndex = 7;
            // 
            // lblLoanPurpose
            // 
            this.lblLoanPurpose.AutoSize = true;
            this.lblLoanPurpose.Location = new System.Drawing.Point(450, 75);
            this.lblLoanPurpose.Name = "lblLoanPurpose";
            this.lblLoanPurpose.Size = new System.Drawing.Size(82, 15);
            this.lblLoanPurpose.TabIndex = 6;
            this.lblLoanPurpose.Text = "Loan Purpose:";
            // 
            // txtRequestedAmount
            // 
            this.txtRequestedAmount.Location = new System.Drawing.Point(590, 30);
            this.txtRequestedAmount.Name = "txtRequestedAmount";
            this.txtRequestedAmount.Size = new System.Drawing.Size(200, 23);
            this.txtRequestedAmount.TabIndex = 5;
            // 
            // lblRequestedAmount
            // 
            this.lblRequestedAmount.AutoSize = true;
            this.lblRequestedAmount.Location = new System.Drawing.Point(450, 35);
            this.lblRequestedAmount.Name = "lblRequestedAmount";
            this.lblRequestedAmount.Size = new System.Drawing.Size(112, 15);
            this.lblRequestedAmount.TabIndex = 4;
            this.lblRequestedAmount.Text = "Requested Amount:";
            // 
            // cmbLoanProductTerm
            // 
            this.cmbLoanProductTerm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLoanProductTerm.FormattingEnabled = true;
            this.cmbLoanProductTerm.Location = new System.Drawing.Point(150, 97);
            this.cmbLoanProductTerm.Name = "cmbLoanProductTerm";
            this.cmbLoanProductTerm.Size = new System.Drawing.Size(270, 23);
            this.cmbLoanProductTerm.TabIndex = 3;
            // 
            // lblLoanProductTerm
            // 
            this.lblLoanProductTerm.AutoSize = true;
            this.lblLoanProductTerm.Location = new System.Drawing.Point(20, 102);
            this.lblLoanProductTerm.Name = "lblLoanProductTerm";
            this.lblLoanProductTerm.Size = new System.Drawing.Size(111, 15);
            this.lblLoanProductTerm.TabIndex = 2;
            this.lblLoanProductTerm.Text = "Loan Product Term:";
            // 
            // cmbCustomer
            // 
            this.cmbCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCustomer.FormattingEnabled = true;
            this.cmbCustomer.Location = new System.Drawing.Point(120, 30);
            this.cmbCustomer.Name = "cmbCustomer";
            this.cmbCustomer.Size = new System.Drawing.Size(300, 23);
            this.cmbCustomer.TabIndex = 1;
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Location = new System.Drawing.Point(20, 35);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(62, 15);
            this.lblCustomer.TabIndex = 0;
            this.lblCustomer.Text = "Customer:";
            // 
            // dgvLoanApplications
            // 
            this.dgvLoanApplications.AllowUserToAddRows = false;
            this.dgvLoanApplications.AllowUserToDeleteRows = false;
            this.dgvLoanApplications.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLoanApplications.BackgroundColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.dgvLoanApplications.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLoanApplications.Location = new System.Drawing.Point(30, 383);
            this.dgvLoanApplications.MultiSelect = false;
            this.dgvLoanApplications.Name = "dgvLoanApplications";
            this.dgvLoanApplications.ReadOnly = true;
            this.dgvLoanApplications.RowHeadersVisible = false;
            this.dgvLoanApplications.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLoanApplications.Size = new System.Drawing.Size(1120, 225);
            this.dgvLoanApplications.TabIndex = 2;
            this.dgvLoanApplications.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLoanApplications_CellClick);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(30, 614);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(140, 35);
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = "Save Application";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(180, 614);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(150, 35);
            this.btnUpdate.TabIndex = 4;
            this.btnUpdate.Text = "Update Application";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(340, 614);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(100, 35);
            this.btnClear.TabIndex = 5;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // lblStatusFilter
            // 
            this.lblStatusFilter.AutoSize = true;
            this.lblStatusFilter.Location = new System.Drawing.Point(30, 358);
            this.lblStatusFilter.Name = "lblStatusFilter";
            this.lblStatusFilter.Size = new System.Drawing.Size(79, 13);
            this.lblStatusFilter.TabIndex = 17;
            this.lblStatusFilter.Text = "Filter by Status:";
            // 
            // cmbStatusFilter
            // 
            this.cmbStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatusFilter.FormattingEnabled = true;
            this.cmbStatusFilter.Location = new System.Drawing.Point(140, 353);
            this.cmbStatusFilter.Name = "cmbStatusFilter";
            this.cmbStatusFilter.Size = new System.Drawing.Size(200, 21);
            this.cmbStatusFilter.TabIndex = 18;
            this.cmbStatusFilter.SelectedIndexChanged += new System.EventHandler(this.cmbStatusFilter_SelectedIndexChanged);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(350, 347);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 30);
            this.btnRefresh.TabIndex = 19;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(560, 355);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(270, 20);
            this.txtSearch.TabIndex = 20;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(836, 347);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(100, 30);
            this.btnSearch.TabIndex = 21;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(510, 358);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(44, 13);
            this.lblSearch.TabIndex = 22;
            this.lblSearch.Text = "Search:";
            // 
            // btnEvaluateApplication
            // 
            this.btnEvaluateApplication.Enabled = false;
            this.btnEvaluateApplication.Location = new System.Drawing.Point(645, 614);
            this.btnEvaluateApplication.Name = "btnEvaluateApplication";
            this.btnEvaluateApplication.Size = new System.Drawing.Size(150, 35);
            this.btnEvaluateApplication.TabIndex = 23;
            this.btnEvaluateApplication.Text = "Evaluate Application";
            this.btnEvaluateApplication.UseVisualStyleBackColor = true;
            this.btnEvaluateApplication.Click += new System.EventHandler(this.btnEvaluateApplication_Click);
            // 
            // LoanApplicationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(1184, 671);
            this.Controls.Add(this.btnEvaluateApplication);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.cmbStatusFilter);
            this.Controls.Add(this.lblStatusFilter);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.dgvLoanApplications);
            this.Controls.Add(this.grpApplicationDetails);
            this.Controls.Add(this.lblTitle);
            this.MinimumSize = new System.Drawing.Size(1000, 650);
            this.Name = "LoanApplicationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Loan Application Management";
            this.Load += new System.EventHandler(this.LoanApplicationForm_Load);
            this.grpApplicationDetails.ResumeLayout(false);
            this.grpApplicationDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoanApplications)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpApplicationDetails;
        private System.Windows.Forms.ComboBox cmbCustomer;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.Label lblRequestedAmount;
        private System.Windows.Forms.ComboBox cmbLoanProductTerm;
        private System.Windows.Forms.Label lblLoanProductTerm;
        private System.Windows.Forms.DateTimePicker dtpDesiredReleaseDate;
        private System.Windows.Forms.Label lblDesiredReleaseDate;
        private System.Windows.Forms.TextBox txtLoanPurpose;
        private System.Windows.Forms.Label lblLoanPurpose;
        private System.Windows.Forms.TextBox txtRequestedAmount;
        private System.Windows.Forms.TextBox txtCollateralEstimatedValue;
        private System.Windows.Forms.Label lblCollateralEstimatedValue;
        private System.Windows.Forms.TextBox txtCollateralDescription;
        private System.Windows.Forms.Label lblCollateralDescription;
        private System.Windows.Forms.ComboBox cmbCoMaker;
        private System.Windows.Forms.Label lblCoMaker;
        private System.Windows.Forms.TextBox txtCollateralOwner;
        private System.Windows.Forms.Label lblCollateralOwner;
        private System.Windows.Forms.DataGridView dgvLoanApplications;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblStatusFilter;
        private System.Windows.Forms.ComboBox cmbStatusFilter;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.ComboBox cmbLoanProduct;
        private System.Windows.Forms.Label lblLoanProduct;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.Button btnEvaluateApplication;
    }
}
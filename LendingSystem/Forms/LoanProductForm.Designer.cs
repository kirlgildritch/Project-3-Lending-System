namespace LendingSystem.Forms
{
    partial class LoanProductForm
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
            this.dgvLoanProducts = new System.Windows.Forms.DataGridView();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.txtCollateralDescription = new System.Windows.Forms.TextBox();
            this.lblCollateralDescription = new System.Windows.Forms.Label();
            this.chkRequiresCollateral = new System.Windows.Forms.CheckBox();
            this.txtPenaltyRate = new System.Windows.Forms.TextBox();
            this.lblPenaltyRate = new System.Windows.Forms.Label();
            this.txtGracePeriodDays = new System.Windows.Forms.TextBox();
            this.lblGracePeriod = new System.Windows.Forms.Label();
            this.txtMaximumAmount = new System.Windows.Forms.TextBox();
            this.lblMaximumAmount = new System.Windows.Forms.Label();
            this.txtMinimumAmount = new System.Windows.Forms.TextBox();
            this.lblMinimumAmount = new System.Windows.Forms.Label();
            this.txtServiceCharge = new System.Windows.Forms.TextBox();
            this.lblServiceCharge = new System.Windows.Forms.Label();
            this.lblInterestMethod = new System.Windows.Forms.Label();
            this.cmbInterestMethod = new System.Windows.Forms.ComboBox();
            this.lblInterestType = new System.Windows.Forms.Label();
            this.cmbInterestType = new System.Windows.Forms.ComboBox();
            this.txtInterestRate = new System.Windows.Forms.TextBox();
            this.lblInterestRate = new System.Windows.Forms.Label();
            this.txtProductName = new System.Windows.Forms.TextBox();
            this.lblProductName = new System.Windows.Forms.Label();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnDeactivate = new System.Windows.Forms.Button();
            this.btnActivate = new System.Windows.Forms.Button();
            this.btnManageTerm = new System.Windows.Forms.Button();
            this.btnManageDocuments = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoanProducts)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(391, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(334, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "LOAN PRODUCT MANAGEMENT";
            // 
            // dgvLoanProducts
            // 
            this.dgvLoanProducts.AllowUserToDeleteRows = false;
            this.dgvLoanProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLoanProducts.BackgroundColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.dgvLoanProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLoanProducts.Location = new System.Drawing.Point(12, 88);
            this.dgvLoanProducts.MultiSelect = false;
            this.dgvLoanProducts.Name = "dgvLoanProducts";
            this.dgvLoanProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLoanProducts.Size = new System.Drawing.Size(1060, 148);
            this.dgvLoanProducts.TabIndex = 24;
            this.dgvLoanProducts.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLoanProducts_CellClick);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(684, 584);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(111, 36);
            this.btnClear.TabIndex = 47;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(801, 584);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(111, 36);
            this.btnSave.TabIndex = 46;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // txtCollateralDescription
            // 
            this.txtCollateralDescription.Location = new System.Drawing.Point(704, 460);
            this.txtCollateralDescription.MaxLength = 255;
            this.txtCollateralDescription.Multiline = true;
            this.txtCollateralDescription.Name = "txtCollateralDescription";
            this.txtCollateralDescription.Size = new System.Drawing.Size(265, 81);
            this.txtCollateralDescription.TabIndex = 45;
            // 
            // lblCollateralDescription
            // 
            this.lblCollateralDescription.AutoSize = true;
            this.lblCollateralDescription.Location = new System.Drawing.Point(580, 463);
            this.lblCollateralDescription.Name = "lblCollateralDescription";
            this.lblCollateralDescription.Size = new System.Drawing.Size(109, 13);
            this.lblCollateralDescription.TabIndex = 44;
            this.lblCollateralDescription.Text = "Collateral Description:";
            // 
            // chkRequiresCollateral
            // 
            this.chkRequiresCollateral.AutoSize = true;
            this.chkRequiresCollateral.Location = new System.Drawing.Point(704, 434);
            this.chkRequiresCollateral.Name = "chkRequiresCollateral";
            this.chkRequiresCollateral.Size = new System.Drawing.Size(115, 17);
            this.chkRequiresCollateral.TabIndex = 43;
            this.chkRequiresCollateral.Text = "Required Collateral";
            this.chkRequiresCollateral.UseVisualStyleBackColor = true;
            // 
            // txtPenaltyRate
            // 
            this.txtPenaltyRate.Location = new System.Drawing.Point(704, 398);
            this.txtPenaltyRate.MaxLength = 10;
            this.txtPenaltyRate.Name = "txtPenaltyRate";
            this.txtPenaltyRate.Size = new System.Drawing.Size(265, 20);
            this.txtPenaltyRate.TabIndex = 42;
            // 
            // lblPenaltyRate
            // 
            this.lblPenaltyRate.AutoSize = true;
            this.lblPenaltyRate.Location = new System.Drawing.Point(580, 403);
            this.lblPenaltyRate.Name = "lblPenaltyRate";
            this.lblPenaltyRate.Size = new System.Drawing.Size(71, 13);
            this.lblPenaltyRate.TabIndex = 41;
            this.lblPenaltyRate.Text = "Penalty Rate:";
            // 
            // txtGracePeriodDays
            // 
            this.txtGracePeriodDays.Location = new System.Drawing.Point(704, 371);
            this.txtGracePeriodDays.MaxLength = 10;
            this.txtGracePeriodDays.Name = "txtGracePeriodDays";
            this.txtGracePeriodDays.Size = new System.Drawing.Size(265, 20);
            this.txtGracePeriodDays.TabIndex = 40;
            // 
            // lblGracePeriod
            // 
            this.lblGracePeriod.AutoSize = true;
            this.lblGracePeriod.Location = new System.Drawing.Point(580, 376);
            this.lblGracePeriod.Name = "lblGracePeriod";
            this.lblGracePeriod.Size = new System.Drawing.Size(105, 13);
            this.lblGracePeriod.TabIndex = 39;
            this.lblGracePeriod.Text = "Grace Period (Days):";
            // 
            // txtMaximumAmount
            // 
            this.txtMaximumAmount.Location = new System.Drawing.Point(704, 344);
            this.txtMaximumAmount.MaxLength = 20;
            this.txtMaximumAmount.Name = "txtMaximumAmount";
            this.txtMaximumAmount.Size = new System.Drawing.Size(265, 20);
            this.txtMaximumAmount.TabIndex = 38;
            // 
            // lblMaximumAmount
            // 
            this.lblMaximumAmount.AutoSize = true;
            this.lblMaximumAmount.Location = new System.Drawing.Point(580, 351);
            this.lblMaximumAmount.Name = "lblMaximumAmount";
            this.lblMaximumAmount.Size = new System.Drawing.Size(120, 13);
            this.lblMaximumAmount.TabIndex = 37;
            this.lblMaximumAmount.Text = "Maximum Loan Amount:";
            // 
            // txtMinimumAmount
            // 
            this.txtMinimumAmount.Location = new System.Drawing.Point(704, 317);
            this.txtMinimumAmount.MaxLength = 20;
            this.txtMinimumAmount.Name = "txtMinimumAmount";
            this.txtMinimumAmount.Size = new System.Drawing.Size(265, 20);
            this.txtMinimumAmount.TabIndex = 36;
            // 
            // lblMinimumAmount
            // 
            this.lblMinimumAmount.AutoSize = true;
            this.lblMinimumAmount.Location = new System.Drawing.Point(580, 324);
            this.lblMinimumAmount.Name = "lblMinimumAmount";
            this.lblMinimumAmount.Size = new System.Drawing.Size(117, 13);
            this.lblMinimumAmount.TabIndex = 35;
            this.lblMinimumAmount.Text = "Minimum Loan Amount:";
            // 
            // txtServiceCharge
            // 
            this.txtServiceCharge.Location = new System.Drawing.Point(237, 432);
            this.txtServiceCharge.MaxLength = 20;
            this.txtServiceCharge.Name = "txtServiceCharge";
            this.txtServiceCharge.Size = new System.Drawing.Size(265, 20);
            this.txtServiceCharge.TabIndex = 34;
            // 
            // lblServiceCharge
            // 
            this.lblServiceCharge.AutoSize = true;
            this.lblServiceCharge.Location = new System.Drawing.Point(113, 439);
            this.lblServiceCharge.Name = "lblServiceCharge";
            this.lblServiceCharge.Size = new System.Drawing.Size(83, 13);
            this.lblServiceCharge.TabIndex = 33;
            this.lblServiceCharge.Text = "Service Charge:";
            // 
            // lblInterestMethod
            // 
            this.lblInterestMethod.AutoSize = true;
            this.lblInterestMethod.Location = new System.Drawing.Point(113, 412);
            this.lblInterestMethod.Name = "lblInterestMethod";
            this.lblInterestMethod.Size = new System.Drawing.Size(84, 13);
            this.lblInterestMethod.TabIndex = 32;
            this.lblInterestMethod.Text = "Interest Method:";
            // 
            // cmbInterestMethod
            // 
            this.cmbInterestMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbInterestMethod.FormattingEnabled = true;
            this.cmbInterestMethod.Location = new System.Drawing.Point(237, 404);
            this.cmbInterestMethod.Name = "cmbInterestMethod";
            this.cmbInterestMethod.Size = new System.Drawing.Size(265, 21);
            this.cmbInterestMethod.TabIndex = 31;
            // 
            // lblInterestType
            // 
            this.lblInterestType.AutoSize = true;
            this.lblInterestType.Location = new System.Drawing.Point(113, 384);
            this.lblInterestType.Name = "lblInterestType";
            this.lblInterestType.Size = new System.Drawing.Size(72, 13);
            this.lblInterestType.TabIndex = 30;
            this.lblInterestType.Text = "Interest Type:";
            // 
            // cmbInterestType
            // 
            this.cmbInterestType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbInterestType.FormattingEnabled = true;
            this.cmbInterestType.Location = new System.Drawing.Point(237, 376);
            this.cmbInterestType.Name = "cmbInterestType";
            this.cmbInterestType.Size = new System.Drawing.Size(265, 21);
            this.cmbInterestType.TabIndex = 29;
            // 
            // txtInterestRate
            // 
            this.txtInterestRate.Location = new System.Drawing.Point(237, 348);
            this.txtInterestRate.MaxLength = 10;
            this.txtInterestRate.Name = "txtInterestRate";
            this.txtInterestRate.Size = new System.Drawing.Size(265, 20);
            this.txtInterestRate.TabIndex = 28;
            // 
            // lblInterestRate
            // 
            this.lblInterestRate.AutoSize = true;
            this.lblInterestRate.Location = new System.Drawing.Point(113, 355);
            this.lblInterestRate.Name = "lblInterestRate";
            this.lblInterestRate.Size = new System.Drawing.Size(71, 13);
            this.lblInterestRate.TabIndex = 27;
            this.lblInterestRate.Text = "Interest Rate:";
            // 
            // txtProductName
            // 
            this.txtProductName.Location = new System.Drawing.Point(237, 322);
            this.txtProductName.MaxLength = 100;
            this.txtProductName.Name = "txtProductName";
            this.txtProductName.Size = new System.Drawing.Size(265, 20);
            this.txtProductName.TabIndex = 26;
            // 
            // lblProductName
            // 
            this.lblProductName.AutoSize = true;
            this.lblProductName.Location = new System.Drawing.Point(113, 329);
            this.lblProductName.Name = "lblProductName";
            this.lblProductName.Size = new System.Drawing.Size(76, 13);
            this.lblProductName.TabIndex = 25;
            this.lblProductName.Text = "Product name:";
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(61, 58);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(84, 13);
            this.lblSearch.TabIndex = 48;
            this.lblSearch.Text = "Search Product:";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(151, 55);
            this.txtSearch.MaxLength = 100;
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(231, 20);
            this.txtSearch.TabIndex = 49;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // cmbStatus
            // 
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Location = new System.Drawing.Point(676, 58);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(121, 21);
            this.cmbStatus.TabIndex = 50;
            this.cmbStatus.SelectedIndexChanged += new System.EventHandler(this.cmbStatus_SelectedIndexChanged);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(567, 64);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(80, 13);
            this.lblStatus.TabIndex = 51;
            this.lblStatus.Text = "Product Status:";
            // 
            // btnDeactivate
            // 
            this.btnDeactivate.Location = new System.Drawing.Point(567, 584);
            this.btnDeactivate.Name = "btnDeactivate";
            this.btnDeactivate.Size = new System.Drawing.Size(111, 36);
            this.btnDeactivate.TabIndex = 53;
            this.btnDeactivate.Text = "Deactivate";
            this.btnDeactivate.UseVisualStyleBackColor = true;
            this.btnDeactivate.Click += new System.EventHandler(this.btnDeactivate_Click);
            // 
            // btnActivate
            // 
            this.btnActivate.Location = new System.Drawing.Point(450, 584);
            this.btnActivate.Name = "btnActivate";
            this.btnActivate.Size = new System.Drawing.Size(111, 36);
            this.btnActivate.TabIndex = 54;
            this.btnActivate.Text = "Activate";
            this.btnActivate.UseVisualStyleBackColor = true;
            this.btnActivate.Click += new System.EventHandler(this.btnActivate_Click);
            // 
            // btnManageTerm
            // 
            this.btnManageTerm.Location = new System.Drawing.Point(163, 584);
            this.btnManageTerm.Name = "btnManageTerm";
            this.btnManageTerm.Size = new System.Drawing.Size(111, 36);
            this.btnManageTerm.TabIndex = 55;
            this.btnManageTerm.Text = "Manage Term";
            this.btnManageTerm.UseVisualStyleBackColor = true;
            this.btnManageTerm.Click += new System.EventHandler(this.btnManageTerm_Click);
            // 
            // btnManageDocuments
            // 
            this.btnManageDocuments.Location = new System.Drawing.Point(28, 584);
            this.btnManageDocuments.Name = "btnManageDocuments";
            this.btnManageDocuments.Size = new System.Drawing.Size(111, 36);
            this.btnManageDocuments.TabIndex = 56;
            this.btnManageDocuments.Text = "Manage Documents";
            this.btnManageDocuments.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(918, 584);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(111, 36);
            this.btnUpdate.TabIndex = 57;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // LoanProductForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(1084, 690);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnManageDocuments);
            this.Controls.Add(this.btnManageTerm);
            this.Controls.Add(this.btnActivate);
            this.Controls.Add(this.btnDeactivate);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.cmbStatus);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.txtCollateralDescription);
            this.Controls.Add(this.lblCollateralDescription);
            this.Controls.Add(this.chkRequiresCollateral);
            this.Controls.Add(this.txtPenaltyRate);
            this.Controls.Add(this.lblPenaltyRate);
            this.Controls.Add(this.txtGracePeriodDays);
            this.Controls.Add(this.lblGracePeriod);
            this.Controls.Add(this.txtMaximumAmount);
            this.Controls.Add(this.lblMaximumAmount);
            this.Controls.Add(this.txtMinimumAmount);
            this.Controls.Add(this.lblMinimumAmount);
            this.Controls.Add(this.txtServiceCharge);
            this.Controls.Add(this.lblServiceCharge);
            this.Controls.Add(this.lblInterestMethod);
            this.Controls.Add(this.cmbInterestMethod);
            this.Controls.Add(this.lblInterestType);
            this.Controls.Add(this.cmbInterestType);
            this.Controls.Add(this.txtInterestRate);
            this.Controls.Add(this.lblInterestRate);
            this.Controls.Add(this.txtProductName);
            this.Controls.Add(this.lblProductName);
            this.Controls.Add(this.dgvLoanProducts);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "LoanProductForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Loan Product Management";
            this.Load += new System.EventHandler(this.LoanProductForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoanProducts)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView dgvLoanProducts;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.TextBox txtCollateralDescription;
        private System.Windows.Forms.Label lblCollateralDescription;
        private System.Windows.Forms.CheckBox chkRequiresCollateral;
        private System.Windows.Forms.TextBox txtPenaltyRate;
        private System.Windows.Forms.Label lblPenaltyRate;
        private System.Windows.Forms.TextBox txtGracePeriodDays;
        private System.Windows.Forms.Label lblGracePeriod;
        private System.Windows.Forms.TextBox txtMaximumAmount;
        private System.Windows.Forms.Label lblMaximumAmount;
        private System.Windows.Forms.TextBox txtMinimumAmount;
        private System.Windows.Forms.Label lblMinimumAmount;
        private System.Windows.Forms.TextBox txtServiceCharge;
        private System.Windows.Forms.Label lblServiceCharge;
        private System.Windows.Forms.Label lblInterestMethod;
        private System.Windows.Forms.ComboBox cmbInterestMethod;
        private System.Windows.Forms.Label lblInterestType;
        private System.Windows.Forms.ComboBox cmbInterestType;
        private System.Windows.Forms.TextBox txtInterestRate;
        private System.Windows.Forms.Label lblInterestRate;
        private System.Windows.Forms.TextBox txtProductName;
        private System.Windows.Forms.Label lblProductName;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnDeactivate;
        private System.Windows.Forms.Button btnActivate;
        private System.Windows.Forms.Button btnManageTerm;
        private System.Windows.Forms.Button btnManageDocuments;
        private System.Windows.Forms.Button btnUpdate;
    }
}
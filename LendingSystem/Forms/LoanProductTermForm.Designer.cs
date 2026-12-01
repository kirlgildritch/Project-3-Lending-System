namespace LendingSystem.Forms
{
    partial class LoanProductTermForm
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
            this.lblProductName = new System.Windows.Forms.Label();
            this.dgvLoanTerms = new System.Windows.Forms.DataGridView();
            this.lblTermMonths = new System.Windows.Forms.Label();
            this.txtTermMonths = new System.Windows.Forms.TextBox();
            this.btnAddTerm = new System.Windows.Forms.Button();
            this.btnUpdateTerm = new System.Windows.Forms.Button();
            this.btnDeleteTerm = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoanTerms)).BeginInit();
            this.SuspendLayout();
            // 
            // lblProductName
            // 
            this.lblProductName.AutoSize = true;
            this.lblProductName.Location = new System.Drawing.Point(53, 55);
            this.lblProductName.Name = "lblProductName";
            this.lblProductName.Size = new System.Drawing.Size(74, 13);
            this.lblProductName.TabIndex = 0;
            this.lblProductName.Text = "Loan Product:";
            // 
            // dgvLoanTerms
            // 
            this.dgvLoanTerms.AllowUserToAddRows = false;
            this.dgvLoanTerms.AllowUserToDeleteRows = false;
            this.dgvLoanTerms.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLoanTerms.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLoanTerms.Location = new System.Drawing.Point(56, 92);
            this.dgvLoanTerms.MultiSelect = false;
            this.dgvLoanTerms.Name = "dgvLoanTerms";
            this.dgvLoanTerms.ReadOnly = true;
            this.dgvLoanTerms.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLoanTerms.Size = new System.Drawing.Size(520, 122);
            this.dgvLoanTerms.TabIndex = 1;
            this.dgvLoanTerms.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLoanTerms_CellClick);
            // 
            // lblTermMonths
            // 
            this.lblTermMonths.AutoSize = true;
            this.lblTermMonths.Location = new System.Drawing.Point(53, 237);
            this.lblTermMonths.Name = "lblTermMonths";
            this.lblTermMonths.Size = new System.Drawing.Size(78, 13);
            this.lblTermMonths.TabIndex = 2;
            this.lblTermMonths.Text = "Term (Months):";
            // 
            // txtTermMonths
            // 
            this.txtTermMonths.Location = new System.Drawing.Point(137, 234);
            this.txtTermMonths.Name = "txtTermMonths";
            this.txtTermMonths.Size = new System.Drawing.Size(233, 20);
            this.txtTermMonths.TabIndex = 3;
            // 
            // btnAddTerm
            // 
            this.btnAddTerm.Location = new System.Drawing.Point(56, 365);
            this.btnAddTerm.Name = "btnAddTerm";
            this.btnAddTerm.Size = new System.Drawing.Size(75, 23);
            this.btnAddTerm.TabIndex = 4;
            this.btnAddTerm.Text = "Add Term";
            this.btnAddTerm.UseVisualStyleBackColor = true;
            this.btnAddTerm.Click += new System.EventHandler(this.btnAddTerm_Click);
            // 
            // btnUpdateTerm
            // 
            this.btnUpdateTerm.Location = new System.Drawing.Point(151, 365);
            this.btnUpdateTerm.Name = "btnUpdateTerm";
            this.btnUpdateTerm.Size = new System.Drawing.Size(99, 23);
            this.btnUpdateTerm.TabIndex = 5;
            this.btnUpdateTerm.Text = "Update Term";
            this.btnUpdateTerm.UseVisualStyleBackColor = true;
            this.btnUpdateTerm.Click += new System.EventHandler(this.btnUpdateTerm_Click);
            // 
            // btnDeleteTerm
            // 
            this.btnDeleteTerm.Location = new System.Drawing.Point(271, 365);
            this.btnDeleteTerm.Name = "btnDeleteTerm";
            this.btnDeleteTerm.Size = new System.Drawing.Size(99, 23);
            this.btnDeleteTerm.TabIndex = 6;
            this.btnDeleteTerm.Text = "Delete Term";
            this.btnDeleteTerm.UseVisualStyleBackColor = true;
            this.btnDeleteTerm.Click += new System.EventHandler(this.btnDeleteTerm_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(392, 365);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(99, 23);
            this.btnClear.TabIndex = 7;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // LoanProductTermForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(634, 461);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnDeleteTerm);
            this.Controls.Add(this.btnUpdateTerm);
            this.Controls.Add(this.btnAddTerm);
            this.Controls.Add(this.txtTermMonths);
            this.Controls.Add(this.lblTermMonths);
            this.Controls.Add(this.dgvLoanTerms);
            this.Controls.Add(this.lblProductName);
            this.MinimumSize = new System.Drawing.Size(650, 500);
            this.Name = "LoanProductTermForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Loan Product Term Management";
            this.Load += new System.EventHandler(this.LoanProductTermForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoanTerms)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblProductName;
        private System.Windows.Forms.DataGridView dgvLoanTerms;
        private System.Windows.Forms.Label lblTermMonths;
        private System.Windows.Forms.TextBox txtTermMonths;
        private System.Windows.Forms.Button btnAddTerm;
        private System.Windows.Forms.Button btnUpdateTerm;
        private System.Windows.Forms.Button btnDeleteTerm;
        private System.Windows.Forms.Button btnClear;
    }
}
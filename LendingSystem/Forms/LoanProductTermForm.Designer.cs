namespace LendingSystem.Forms
{
    partial class LoanProductTermForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelBackground = new Krypton.Toolkit.KryptonPanel();
            this.tableMain = new System.Windows.Forms.TableLayoutPanel();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblProductName = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.tableContent = new System.Windows.Forms.TableLayoutPanel();
            this.panelAvailableTerms = new Krypton.Toolkit.KryptonPanel();
            this.tableAvailableTerms = new System.Windows.Forms.TableLayoutPanel();
            this.lblAvailableTerms = new System.Windows.Forms.Label();
            this.panelTermsHost = new System.Windows.Forms.Panel();
            this.lblEmptyTerms = new System.Windows.Forms.Label();
            this.flowLoanTerms = new System.Windows.Forms.FlowLayoutPanel();
            this.panelTermDetails = new Krypton.Toolkit.KryptonPanel();
            this.tableTermDetails = new System.Windows.Forms.TableLayoutPanel();
            this.lblDetailsTitle = new System.Windows.Forms.Label();
            this.lblDetailsDescription = new System.Windows.Forms.Label();
            this.lblTermMonths = new System.Windows.Forms.Label();
            this.txtTermMonths = new Krypton.Toolkit.KryptonTextBox();
            this.lblInputHint = new System.Windows.Forms.Label();
            this.tableActions = new System.Windows.Forms.TableLayoutPanel();
            this.btnAddTerm = new Krypton.Toolkit.KryptonButton();
            this.btnUpdateTerm = new Krypton.Toolkit.KryptonButton();
            this.btnClear = new Krypton.Toolkit.KryptonButton();
            this.btnDeleteTerm = new Krypton.Toolkit.KryptonButton();
            ((System.ComponentModel.ISupportInitialize)(this.panelBackground)).BeginInit();
            this.panelBackground.SuspendLayout();
            this.tableMain.SuspendLayout();
            this.panelHeader.SuspendLayout();
            this.tableContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelAvailableTerms)).BeginInit();
            this.panelAvailableTerms.SuspendLayout();
            this.tableAvailableTerms.SuspendLayout();
            this.panelTermsHost.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelTermDetails)).BeginInit();
            this.panelTermDetails.SuspendLayout();
            this.tableTermDetails.SuspendLayout();
            this.tableActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelBackground
            // 
            this.panelBackground.Controls.Add(this.tableMain);
            this.panelBackground.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBackground.Location = new System.Drawing.Point(0, 0);
            this.panelBackground.Name = "panelBackground";
            this.panelBackground.Padding = new System.Windows.Forms.Padding(24, 20, 24, 24);
            this.panelBackground.Size = new System.Drawing.Size(1024, 664);
            this.panelBackground.TabIndex = 0;
            // 
            // tableMain
            // 
            this.tableMain.ColumnCount = 1;
            this.tableMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableMain.Controls.Add(this.panelHeader, 0, 0);
            this.tableMain.Controls.Add(this.tableContent, 0, 1);
            this.tableMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableMain.Location = new System.Drawing.Point(24, 20);
            this.tableMain.Name = "tableMain";
            this.tableMain.RowCount = 2;
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 88F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableMain.Size = new System.Drawing.Size(976, 620);
            this.tableMain.TabIndex = 0;
            // 
            // panelHeader
            // 
            this.panelHeader.Controls.Add(this.lblProductName);
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelHeader.Location = new System.Drawing.Point(3, 3);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(970, 82);
            this.panelHeader.TabIndex = 0;
            // 
            // lblProductName
            // 
            this.lblProductName.AutoEllipsis = true;
            this.lblProductName.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblProductName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblProductName.Location = new System.Drawing.Point(0, 49);
            this.lblProductName.Name = "lblProductName";
            this.lblProductName.Size = new System.Drawing.Size(970, 33);
            this.lblProductName.TabIndex = 1;
            this.lblProductName.Text = "Select a loan product to manage its terms.";
            this.lblProductName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 23F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(1, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(299, 42);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Manage Loan Terms";
            // 
            // tableContent
            // 
            this.tableContent.ColumnCount = 2;
            this.tableContent.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 59F));
            this.tableContent.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 41F));
            this.tableContent.Controls.Add(this.panelAvailableTerms, 0, 0);
            this.tableContent.Controls.Add(this.panelTermDetails, 1, 0);
            this.tableContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableContent.Location = new System.Drawing.Point(3, 91);
            this.tableContent.Name = "tableContent";
            this.tableContent.RowCount = 1;
            this.tableContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableContent.Size = new System.Drawing.Size(970, 526);
            this.tableContent.TabIndex = 1;
            // 
            // panelAvailableTerms
            // 
            this.panelAvailableTerms.Controls.Add(this.tableAvailableTerms);
            this.panelAvailableTerms.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelAvailableTerms.Location = new System.Drawing.Point(0, 0);
            this.panelAvailableTerms.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.panelAvailableTerms.Name = "panelAvailableTerms";
            this.panelAvailableTerms.Padding = new System.Windows.Forms.Padding(18);
            this.panelAvailableTerms.Size = new System.Drawing.Size(556, 526);
            this.panelAvailableTerms.TabIndex = 0;
            // 
            // tableAvailableTerms
            // 
            this.tableAvailableTerms.ColumnCount = 1;
            this.tableAvailableTerms.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableAvailableTerms.Controls.Add(this.lblAvailableTerms, 0, 0);
            this.tableAvailableTerms.Controls.Add(this.panelTermsHost, 0, 1);
            this.tableAvailableTerms.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableAvailableTerms.Location = new System.Drawing.Point(18, 18);
            this.tableAvailableTerms.Name = "tableAvailableTerms";
            this.tableAvailableTerms.RowCount = 2;
            this.tableAvailableTerms.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tableAvailableTerms.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableAvailableTerms.Size = new System.Drawing.Size(520, 490);
            this.tableAvailableTerms.TabIndex = 0;
            // 
            // lblAvailableTerms
            // 
            this.lblAvailableTerms.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAvailableTerms.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.lblAvailableTerms.Location = new System.Drawing.Point(3, 0);
            this.lblAvailableTerms.Name = "lblAvailableTerms";
            this.lblAvailableTerms.Size = new System.Drawing.Size(514, 48);
            this.lblAvailableTerms.TabIndex = 0;
            this.lblAvailableTerms.Text = "Available terms";
            this.lblAvailableTerms.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelTermsHost
            // 
            this.panelTermsHost.Controls.Add(this.lblEmptyTerms);
            this.panelTermsHost.Controls.Add(this.flowLoanTerms);
            this.panelTermsHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelTermsHost.Location = new System.Drawing.Point(3, 51);
            this.panelTermsHost.Name = "panelTermsHost";
            this.panelTermsHost.Size = new System.Drawing.Size(514, 436);
            this.panelTermsHost.TabIndex = 1;
            // 
            // lblEmptyTerms
            // 
            this.lblEmptyTerms.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEmptyTerms.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblEmptyTerms.Location = new System.Drawing.Point(0, 0);
            this.lblEmptyTerms.Name = "lblEmptyTerms";
            this.lblEmptyTerms.Size = new System.Drawing.Size(514, 436);
            this.lblEmptyTerms.TabIndex = 1;
            this.lblEmptyTerms.Text = "No loan terms have been added for this product.";
            this.lblEmptyTerms.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // flowLoanTerms
            // 
            this.flowLoanTerms.AutoScroll = true;
            this.flowLoanTerms.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.flowLoanTerms.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLoanTerms.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowLoanTerms.Location = new System.Drawing.Point(0, 0);
            this.flowLoanTerms.Name = "flowLoanTerms";
            this.flowLoanTerms.Padding = new System.Windows.Forms.Padding(2);
            this.flowLoanTerms.Size = new System.Drawing.Size(514, 436);
            this.flowLoanTerms.TabIndex = 0;
            this.flowLoanTerms.WrapContents = false;
            // 
            // panelTermDetails
            // 
            this.panelTermDetails.Controls.Add(this.tableTermDetails);
            this.panelTermDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelTermDetails.Location = new System.Drawing.Point(572, 0);
            this.panelTermDetails.Margin = new System.Windows.Forms.Padding(0);
            this.panelTermDetails.Name = "panelTermDetails";
            this.panelTermDetails.Padding = new System.Windows.Forms.Padding(20);
            this.panelTermDetails.Size = new System.Drawing.Size(398, 526);
            this.panelTermDetails.TabIndex = 1;
            // 
            // tableTermDetails
            // 
            this.tableTermDetails.ColumnCount = 1;
            this.tableTermDetails.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableTermDetails.Controls.Add(this.lblDetailsTitle, 0, 0);
            this.tableTermDetails.Controls.Add(this.lblDetailsDescription, 0, 1);
            this.tableTermDetails.Controls.Add(this.lblTermMonths, 0, 2);
            this.tableTermDetails.Controls.Add(this.txtTermMonths, 0, 3);
            this.tableTermDetails.Controls.Add(this.lblInputHint, 0, 4);
            this.tableTermDetails.Controls.Add(this.tableActions, 0, 5);
            this.tableTermDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableTermDetails.Location = new System.Drawing.Point(20, 20);
            this.tableTermDetails.Name = "tableTermDetails";
            this.tableTermDetails.RowCount = 6;
            this.tableTermDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableTermDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tableTermDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableTermDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tableTermDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tableTermDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableTermDetails.Size = new System.Drawing.Size(358, 486);
            this.tableTermDetails.TabIndex = 0;
            // 
            // lblDetailsTitle
            // 
            this.lblDetailsTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDetailsTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, System.Drawing.FontStyle.Bold);
            this.lblDetailsTitle.Location = new System.Drawing.Point(3, 0);
            this.lblDetailsTitle.Name = "lblDetailsTitle";
            this.lblDetailsTitle.Size = new System.Drawing.Size(352, 50);
            this.lblDetailsTitle.TabIndex = 0;
            this.lblDetailsTitle.Text = "Term details";
            this.lblDetailsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDetailsDescription
            // 
            this.lblDetailsDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDetailsDescription.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDetailsDescription.Location = new System.Drawing.Point(3, 50);
            this.lblDetailsDescription.Name = "lblDetailsDescription";
            this.lblDetailsDescription.Size = new System.Drawing.Size(352, 38);
            this.lblDetailsDescription.TabIndex = 1;
            this.lblDetailsDescription.Text = "Add a term or select one to update or delete it.";
            this.lblDetailsDescription.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTermMonths
            // 
            this.lblTermMonths.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTermMonths.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblTermMonths.Location = new System.Drawing.Point(3, 88);
            this.lblTermMonths.Name = "lblTermMonths";
            this.lblTermMonths.Size = new System.Drawing.Size(352, 32);
            this.lblTermMonths.TabIndex = 2;
            this.lblTermMonths.Text = "Term duration (months)";
            this.lblTermMonths.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtTermMonths
            // 
            this.txtTermMonths.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTermMonths.Location = new System.Drawing.Point(3, 123);
            this.txtTermMonths.Margin = new System.Windows.Forms.Padding(3, 3, 3, 5);
            this.txtTermMonths.Name = "txtTermMonths";
            this.txtTermMonths.Size = new System.Drawing.Size(352, 23);
            this.txtTermMonths.TabIndex = 3;
            // 
            // lblInputHint
            // 
            this.lblInputHint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInputHint.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblInputHint.Location = new System.Drawing.Point(3, 168);
            this.lblInputHint.Name = "lblInputHint";
            this.lblInputHint.Size = new System.Drawing.Size(352, 48);
            this.lblInputHint.TabIndex = 4;
            this.lblInputHint.Text = "Enter a positive whole number. Each duration can be used once per product.";
            this.lblInputHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tableActions
            // 
            this.tableActions.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableActions.ColumnCount = 2;
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableActions.Controls.Add(this.btnAddTerm, 0, 0);
            this.tableActions.Controls.Add(this.btnUpdateTerm, 1, 0);
            this.tableActions.Controls.Add(this.btnClear, 0, 1);
            this.tableActions.Controls.Add(this.btnDeleteTerm, 1, 1);
            this.tableActions.Location = new System.Drawing.Point(0, 386);
            this.tableActions.Margin = new System.Windows.Forms.Padding(0);
            this.tableActions.Name = "tableActions";
            this.tableActions.RowCount = 2;
            this.tableActions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableActions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableActions.Size = new System.Drawing.Size(358, 100);
            this.tableActions.TabIndex = 5;
            // 
            // btnAddTerm
            // 
            this.btnAddTerm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAddTerm.Location = new System.Drawing.Point(6, 6);
            this.btnAddTerm.Margin = new System.Windows.Forms.Padding(6);
            this.btnAddTerm.Name = "btnAddTerm";
            this.btnAddTerm.Size = new System.Drawing.Size(167, 38);
            this.btnAddTerm.TabIndex = 0;
            this.btnAddTerm.Values.Text = "Add Term";
            this.btnAddTerm.Click += new System.EventHandler(this.btnAddTerm_Click);
            // 
            // btnUpdateTerm
            // 
            this.btnUpdateTerm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnUpdateTerm.Location = new System.Drawing.Point(185, 6);
            this.btnUpdateTerm.Margin = new System.Windows.Forms.Padding(6);
            this.btnUpdateTerm.Name = "btnUpdateTerm";
            this.btnUpdateTerm.Size = new System.Drawing.Size(167, 38);
            this.btnUpdateTerm.TabIndex = 1;
            this.btnUpdateTerm.Values.Text = "Update Term";
            this.btnUpdateTerm.Click += new System.EventHandler(this.btnUpdateTerm_Click);
            // 
            // btnClear
            // 
            this.btnClear.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnClear.Location = new System.Drawing.Point(6, 56);
            this.btnClear.Margin = new System.Windows.Forms.Padding(6);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(167, 38);
            this.btnClear.TabIndex = 2;
            this.btnClear.Values.Text = "Clear";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnDeleteTerm
            // 
            this.btnDeleteTerm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDeleteTerm.Location = new System.Drawing.Point(185, 56);
            this.btnDeleteTerm.Margin = new System.Windows.Forms.Padding(6);
            this.btnDeleteTerm.Name = "btnDeleteTerm";
            this.btnDeleteTerm.Size = new System.Drawing.Size(167, 38);
            this.btnDeleteTerm.TabIndex = 3;
            this.btnDeleteTerm.Values.Text = "Delete Term";
            this.btnDeleteTerm.Click += new System.EventHandler(this.btnDeleteTerm_Click);
            // 
            // LoanProductTermForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1024, 664);
            this.Controls.Add(this.panelBackground);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(800, 520);
            this.Name = "LoanProductTermForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Manage Loan Terms";
            this.Load += new System.EventHandler(this.LoanProductTermForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.panelBackground)).EndInit();
            this.panelBackground.ResumeLayout(false);
            this.tableMain.ResumeLayout(false);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.tableContent.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelAvailableTerms)).EndInit();
            this.panelAvailableTerms.ResumeLayout(false);
            this.tableAvailableTerms.ResumeLayout(false);
            this.panelTermsHost.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelTermDetails)).EndInit();
            this.panelTermDetails.ResumeLayout(false);
            this.tableTermDetails.ResumeLayout(false);
            this.tableTermDetails.PerformLayout();
            this.tableActions.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Krypton.Toolkit.KryptonPanel panelBackground;
        private Krypton.Toolkit.KryptonPanel panelAvailableTerms;
        private Krypton.Toolkit.KryptonPanel panelTermDetails;
        private System.Windows.Forms.TableLayoutPanel tableMain;
        private System.Windows.Forms.TableLayoutPanel tableContent;
        private System.Windows.Forms.TableLayoutPanel tableAvailableTerms;
        private System.Windows.Forms.TableLayoutPanel tableTermDetails;
        private System.Windows.Forms.TableLayoutPanel tableActions;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Panel panelTermsHost;
        private System.Windows.Forms.FlowLayoutPanel flowLoanTerms;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblProductName;
        private System.Windows.Forms.Label lblAvailableTerms;
        private System.Windows.Forms.Label lblEmptyTerms;
        private System.Windows.Forms.Label lblDetailsTitle;
        private System.Windows.Forms.Label lblDetailsDescription;
        private System.Windows.Forms.Label lblTermMonths;
        private System.Windows.Forms.Label lblInputHint;
        private Krypton.Toolkit.KryptonTextBox txtTermMonths;
        private Krypton.Toolkit.KryptonButton btnAddTerm;
        private Krypton.Toolkit.KryptonButton btnUpdateTerm;
        private Krypton.Toolkit.KryptonButton btnClear;
        private Krypton.Toolkit.KryptonButton btnDeleteTerm;
    }
}

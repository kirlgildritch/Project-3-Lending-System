using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;
using LendingSystem.Controls;

namespace LendingSystem.Forms.LoanProducts.Views
{
    partial class LoanTermsView
    {
        private IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.panelBackground = new Krypton.Toolkit.KryptonPanel();
            this.tableMain = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.lblTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblDescription = new Krypton.Toolkit.KryptonLabel();
            this.lblTermMonths = new Krypton.Toolkit.KryptonLabel();
            this.tableInput = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.txtTermMonths = new LendingSystem.Controls.AppTextBox();
            this.btnAddTerm = new Krypton.Toolkit.KryptonButton();
            this.lblAvailableTerms = new Krypton.Toolkit.KryptonLabel();
            this.dgvLoanTerms = new Krypton.Toolkit.KryptonDataGridView();
            this.colTermId = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.colTermMonths = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.tableActions = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.btnDeleteTerm = new Krypton.Toolkit.KryptonButton();
            this.btnUpdateTerm = new Krypton.Toolkit.KryptonButton();
            this.btnClear = new Krypton.Toolkit.KryptonButton();
            this.btnNext = new Krypton.Toolkit.KryptonButton();
            ((System.ComponentModel.ISupportInitialize)(this.panelBackground)).BeginInit();
            this.panelBackground.SuspendLayout();
            this.tableMain.SuspendLayout();
            this.tableInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoanTerms)).BeginInit();
            this.tableActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelBackground
            // 
            this.panelBackground.Controls.Add(this.tableMain);
            this.panelBackground.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBackground.Location = new System.Drawing.Point(0, 0);
            this.panelBackground.Name = "panelBackground";
            this.panelBackground.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.panelBackground.Size = new System.Drawing.Size(1362, 1027);
            this.panelBackground.TabIndex = 0;
            // 
            // tableMain
            // 
            this.tableMain.ColumnCount = 1;
            this.tableMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableMain.Controls.Add(this.lblTitle, 0, 0);
            this.tableMain.Controls.Add(this.lblDescription, 0, 1);
            this.tableMain.Controls.Add(this.lblTermMonths, 0, 2);
            this.tableMain.Controls.Add(this.tableInput, 0, 3);
            this.tableMain.Controls.Add(this.lblAvailableTerms, 0, 5);
            this.tableMain.Controls.Add(this.dgvLoanTerms, 0, 6);
            this.tableMain.Controls.Add(this.tableActions, 0, 7);
            this.tableMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableMain.Location = new System.Drawing.Point(0, 0);
            this.tableMain.Margin = new System.Windows.Forms.Padding(0);
            this.tableMain.Name = "tableMain";
            this.tableMain.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.tableMain.RowCount = 8;
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 16F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.tableMain.Size = new System.Drawing.Size(1362, 1027);
            this.tableMain.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblTitle.Location = new System.Drawing.Point(3, 8);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(73, 20);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Values.Text = "Loan Terms";
            // 
            // lblDescription
            // 
            this.lblDescription.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblDescription.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblDescription.Location = new System.Drawing.Point(3, 42);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(334, 20);
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Values.Text = "Manage the available repayment durations for this product.";
            // 
            // lblTermMonths
            // 
            this.lblTermMonths.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTermMonths.Location = new System.Drawing.Point(3, 72);
            this.lblTermMonths.Name = "lblTermMonths";
            this.lblTermMonths.Size = new System.Drawing.Size(140, 20);
            this.lblTermMonths.TabIndex = 2;
            this.lblTermMonths.Values.Text = "Term duration (months)";
            // 
            // tableInput
            // 
            this.tableInput.ColumnCount = 3;
            this.tableInput.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 280F));
            this.tableInput.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tableInput.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableInput.Controls.Add(this.txtTermMonths, 0, 0);
            this.tableInput.Controls.Add(this.btnAddTerm, 1, 0);
            this.tableInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableInput.Location = new System.Drawing.Point(0, 96);
            this.tableInput.Margin = new System.Windows.Forms.Padding(0);
            this.tableInput.Name = "tableInput";
            this.tableInput.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.tableInput.RowCount = 1;
            this.tableInput.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableInput.Size = new System.Drawing.Size(1362, 48);
            this.tableInput.TabIndex = 3;
            // 
            // txtTermMonths
            // 
            this.txtTermMonths.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTermMonths.InputControlStyle = Krypton.Toolkit.InputControlStyle.Custom1;
            this.txtTermMonths.Location = new System.Drawing.Point(3, 6);
            this.txtTermMonths.Margin = new System.Windows.Forms.Padding(3, 3, 9, 3);
            this.txtTermMonths.MaxLength = 10;
            this.txtTermMonths.Name = "txtTermMonths";
            this.txtTermMonths.Size = new System.Drawing.Size(268, 36);
            this.txtTermMonths.TabIndex = 0;
            // 
            // btnAddTerm
            // 
            this.btnAddTerm.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddTerm.Location = new System.Drawing.Point(283, 5);
            this.btnAddTerm.Name = "btnAddTerm";
            this.btnAddTerm.Size = new System.Drawing.Size(144, 38);
            this.btnAddTerm.TabIndex = 1;
            this.btnAddTerm.Values.Text = "+ Add Term";
            this.btnAddTerm.Click += new System.EventHandler(this.btnAddTerm_Click);
            // 
            // lblAvailableTerms
            // 
            this.lblAvailableTerms.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblAvailableTerms.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblAvailableTerms.Location = new System.Drawing.Point(3, 168);
            this.lblAvailableTerms.Name = "lblAvailableTerms";
            this.lblAvailableTerms.Size = new System.Drawing.Size(96, 20);
            this.lblAvailableTerms.TabIndex = 4;
            this.lblAvailableTerms.Values.Text = "Available Terms";
            // 
            // dgvLoanTerms
            // 
            this.dgvLoanTerms.AllowUserToAddRows = false;
            this.dgvLoanTerms.AllowUserToDeleteRows = false;
            this.dgvLoanTerms.AllowUserToResizeColumns = false;
            this.dgvLoanTerms.AllowUserToResizeRows = false;
            this.dgvLoanTerms.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLoanTerms.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvLoanTerms.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTermId,
            this.colTermMonths});
            this.dgvLoanTerms.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLoanTerms.Location = new System.Drawing.Point(3, 199);
            this.dgvLoanTerms.MultiSelect = false;
            this.dgvLoanTerms.Name = "dgvLoanTerms";
            this.dgvLoanTerms.ReadOnly = true;
            this.dgvLoanTerms.RowHeadersVisible = false;
            this.dgvLoanTerms.RowTemplate.Height = 36;
            this.dgvLoanTerms.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLoanTerms.Size = new System.Drawing.Size(1356, 767);
            this.dgvLoanTerms.TabIndex = 2;
            this.dgvLoanTerms.SelectionChanged += new System.EventHandler(this.dgvLoanTerms_SelectionChanged);
            // 
            // colTermId
            // 
            this.colTermId.DataPropertyName = "LoanProductTermId";
            this.colTermId.HeaderText = "Term ID";
            this.colTermId.Name = "colTermId";
            this.colTermId.ReadOnly = true;
            this.colTermId.Visible = false;
            this.colTermId.Width = 100;
            // 
            // colTermMonths
            // 
            this.colTermMonths.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colTermMonths.DataPropertyName = "TermMonths";
            this.colTermMonths.HeaderText = "Term Duration (Months)";
            this.colTermMonths.Name = "colTermMonths";
            this.colTermMonths.ReadOnly = true;
            this.colTermMonths.Width = 1355;
            // 
            // tableActions
            // 
            this.tableActions.ColumnCount = 5;
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tableActions.Controls.Add(this.btnDeleteTerm, 3, 0);
            this.tableActions.Controls.Add(this.btnUpdateTerm, 2, 0);
            this.tableActions.Controls.Add(this.btnClear, 1, 0);
            this.tableActions.Controls.Add(this.btnNext, 4, 0);
            this.tableActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableActions.Location = new System.Drawing.Point(0, 969);
            this.tableActions.Margin = new System.Windows.Forms.Padding(0);
            this.tableActions.Name = "tableActions";
            this.tableActions.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.tableActions.RowCount = 1;
            this.tableActions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableActions.Size = new System.Drawing.Size(1362, 58);
            this.tableActions.TabIndex = 5;
            // 
            // btnDeleteTerm
            // 
            this.btnDeleteTerm.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDeleteTerm.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom1;
            this.btnDeleteTerm.Enabled = false;
            this.btnDeleteTerm.Location = new System.Drawing.Point(1095, 10);
            this.btnDeleteTerm.Name = "btnDeleteTerm";
            this.btnDeleteTerm.Size = new System.Drawing.Size(144, 38);
            this.btnDeleteTerm.TabIndex = 4;
            this.btnDeleteTerm.Values.Text = "Delete Term";
            this.btnDeleteTerm.Click += new System.EventHandler(this.btnDeleteTerm_Click);
            // 
            // btnUpdateTerm
            // 
            this.btnUpdateTerm.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnUpdateTerm.ButtonStyle = Krypton.Toolkit.ButtonStyle.Alternate;
            this.btnUpdateTerm.Enabled = false;
            this.btnUpdateTerm.Location = new System.Drawing.Point(945, 10);
            this.btnUpdateTerm.Name = "btnUpdateTerm";
            this.btnUpdateTerm.Size = new System.Drawing.Size(144, 38);
            this.btnUpdateTerm.TabIndex = 3;
            this.btnUpdateTerm.Values.Text = "Update Term";
            this.btnUpdateTerm.Click += new System.EventHandler(this.btnUpdateTerm_Click);
            // 
            // btnClear
            // 
            this.btnClear.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClear.ButtonStyle = Krypton.Toolkit.ButtonStyle.Alternate;
            this.btnClear.Enabled = false;
            this.btnClear.Location = new System.Drawing.Point(825, 10);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(114, 38);
            this.btnClear.TabIndex = 5;
            this.btnClear.Values.Text = "Clear";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnNext
            // 
            this.btnNext.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNext.Enabled = false;
            this.btnNext.Location = new System.Drawing.Point(1245, 10);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(114, 38);
            this.btnNext.TabIndex = 6;
            this.btnNext.Values.Text = "Next →";
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // LoanTermsView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panelBackground);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "LoanTermsView";
            this.Size = new System.Drawing.Size(1362, 1027);
            this.Load += new System.EventHandler(this.LoanTermsView_Load);
            ((System.ComponentModel.ISupportInitialize)(this.panelBackground)).EndInit();
            this.panelBackground.ResumeLayout(false);
            this.tableMain.ResumeLayout(false);
            this.tableMain.PerformLayout();
            this.tableInput.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoanTerms)).EndInit();
            this.tableActions.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private KryptonPanel panelBackground;
        private KryptonTableLayoutPanel tableMain;

        private KryptonLabel lblTitle;
        private KryptonLabel lblDescription;
        private KryptonLabel lblTermMonths;

        private KryptonTableLayoutPanel tableInput;
        private AppTextBox txtTermMonths;
        private KryptonButton btnAddTerm;

        private KryptonLabel lblAvailableTerms;
        private KryptonDataGridView dgvLoanTerms;

        private KryptonDataGridViewTextBoxColumn colTermId;
        private KryptonDataGridViewTextBoxColumn colTermMonths;

        private KryptonTableLayoutPanel tableActions;
        private KryptonButton btnUpdateTerm;
        private KryptonButton btnDeleteTerm;
        private KryptonButton btnClear;
        private KryptonButton btnNext;
    }
}
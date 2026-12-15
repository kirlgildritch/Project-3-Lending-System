using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;
using LendingSystem.Controls;

namespace LendingSystem.Forms.LoanProducts.Views
{
    partial class ProductDocumentsView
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
            this.lblDocumentName = new Krypton.Toolkit.KryptonLabel();
            this.tableInput = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.txtDocumentName = new LendingSystem.Controls.AppTextBox();
            this.chkIsRequired = new Krypton.Toolkit.KryptonCheckBox();
            this.btnAddDocument = new Krypton.Toolkit.KryptonButton();
            this.lblAvailableDocuments = new Krypton.Toolkit.KryptonLabel();
            this.dgvDocuments = new Krypton.Toolkit.KryptonDataGridView();
            this.colDocId = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.colDocName = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.colDocRequirement = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.tableActions = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.btnClear = new Krypton.Toolkit.KryptonButton();
            this.btnUpdateDocument = new Krypton.Toolkit.KryptonButton();
            this.btnDeleteDocument = new Krypton.Toolkit.KryptonButton();
            this.btnFinish = new Krypton.Toolkit.KryptonButton();
            ((System.ComponentModel.ISupportInitialize)(this.panelBackground)).BeginInit();
            this.panelBackground.SuspendLayout();
            this.tableMain.SuspendLayout();
            this.tableInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDocuments)).BeginInit();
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
            this.tableMain.Controls.Add(this.lblDocumentName, 0, 2);
            this.tableMain.Controls.Add(this.tableInput, 0, 3);
            this.tableMain.Controls.Add(this.lblAvailableDocuments, 0, 5);
            this.tableMain.Controls.Add(this.dgvDocuments, 0, 6);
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
            this.lblTitle.Values.Text = "Documents";
            // 
            // lblDescription
            // 
            this.lblDescription.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblDescription.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblDescription.Location = new System.Drawing.Point(3, 42);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(307, 20);
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Values.Text = "Manage document requirements for this loan product.";
            // 
            // lblDocumentName
            // 
            this.lblDocumentName.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblDocumentName.Location = new System.Drawing.Point(3, 72);
            this.lblDocumentName.Name = "lblDocumentName";
            this.lblDocumentName.Size = new System.Drawing.Size(101, 20);
            this.lblDocumentName.TabIndex = 2;
            this.lblDocumentName.Values.Text = "Document name";
            // 
            // tableInput
            // 
            this.tableInput.ColumnCount = 3;
            this.tableInput.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableInput.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 180F));
            this.tableInput.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 170F));
            this.tableInput.Controls.Add(this.txtDocumentName, 0, 0);
            this.tableInput.Controls.Add(this.chkIsRequired, 1, 0);
            this.tableInput.Controls.Add(this.btnAddDocument, 2, 0);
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
            // txtDocumentName
            // 
            this.txtDocumentName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDocumentName.InputControlStyle = Krypton.Toolkit.InputControlStyle.Custom1;
            this.txtDocumentName.Location = new System.Drawing.Point(3, 6);
            this.txtDocumentName.Margin = new System.Windows.Forms.Padding(3, 3, 12, 3);
            this.txtDocumentName.MaxLength = 150;
            this.txtDocumentName.Name = "txtDocumentName";
            this.txtDocumentName.Size = new System.Drawing.Size(997, 36);
            this.txtDocumentName.TabIndex = 0;
            // 
            // chkIsRequired
            // 
            this.chkIsRequired.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.chkIsRequired.Checked = true;
            this.chkIsRequired.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkIsRequired.Location = new System.Drawing.Point(1015, 14);
            this.chkIsRequired.Name = "chkIsRequired";
            this.chkIsRequired.Size = new System.Drawing.Size(132, 20);
            this.chkIsRequired.TabIndex = 1;
            this.chkIsRequired.Values.Text = "Required document";
            // 
            // btnAddDocument
            // 
            this.btnAddDocument.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddDocument.Location = new System.Drawing.Point(1195, 5);
            this.btnAddDocument.Name = "btnAddDocument";
            this.btnAddDocument.Size = new System.Drawing.Size(164, 38);
            this.btnAddDocument.TabIndex = 2;
            this.btnAddDocument.Values.Text = "+ Add Document";
            this.btnAddDocument.Click += new System.EventHandler(this.btnAddDocument_Click);
            // 
            // lblAvailableDocuments
            // 
            this.lblAvailableDocuments.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblAvailableDocuments.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblAvailableDocuments.Location = new System.Drawing.Point(3, 168);
            this.lblAvailableDocuments.Name = "lblAvailableDocuments";
            this.lblAvailableDocuments.Size = new System.Drawing.Size(146, 20);
            this.lblAvailableDocuments.TabIndex = 4;
            this.lblAvailableDocuments.Values.Text = "Document Requirements";
            // 
            // dgvDocuments
            // 
            this.dgvDocuments.AllowUserToAddRows = false;
            this.dgvDocuments.AllowUserToDeleteRows = false;
            this.dgvDocuments.AllowUserToResizeColumns = false;
            this.dgvDocuments.AllowUserToResizeRows = false;
            this.dgvDocuments.AutoGenerateKryptonColumns = false;
            this.dgvDocuments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDocuments.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvDocuments.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDocId,
            this.colDocName,
            this.colDocRequirement});
            this.dgvDocuments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDocuments.Location = new System.Drawing.Point(3, 199);
            this.dgvDocuments.MultiSelect = false;
            this.dgvDocuments.Name = "dgvDocuments";
            this.dgvDocuments.ReadOnly = true;
            this.dgvDocuments.RowHeadersVisible = false;
            this.dgvDocuments.RowTemplate.Height = 36;
            this.dgvDocuments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDocuments.Size = new System.Drawing.Size(1356, 767);
            this.dgvDocuments.TabIndex = 3;
            this.dgvDocuments.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvDocuments_CellFormatting);
            this.dgvDocuments.SelectionChanged += new System.EventHandler(this.dgvDocuments_SelectionChanged);
            // 
            // colDocId
            // 
            this.colDocId.DataPropertyName = "LoanProductDocumentId";
            this.colDocId.HeaderText = "Document ID";
            this.colDocId.Name = "colDocId";
            this.colDocId.ReadOnly = true;
            this.colDocId.Visible = false;
            this.colDocId.Width = 100;
            // 
            // colDocName
            // 
            this.colDocName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colDocName.DataPropertyName = "DocumentName";
            this.colDocName.FillWeight = 75F;
            this.colDocName.HeaderText = "Document Name";
            this.colDocName.Name = "colDocName";
            this.colDocName.ReadOnly = true;
            this.colDocName.Width = 1016;
            // 
            // colDocRequirement
            // 
            this.colDocRequirement.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colDocRequirement.DataPropertyName = "IsRequired";
            this.colDocRequirement.FillWeight = 25F;
            this.colDocRequirement.HeaderText = "Requirement";
            this.colDocRequirement.Name = "colDocRequirement";
            this.colDocRequirement.ReadOnly = true;
            this.colDocRequirement.Width = 339;
            // 
            // tableActions
            // 
            this.tableActions.ColumnCount = 5;
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 170F));
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 170F));
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tableActions.Controls.Add(this.btnClear, 1, 0);
            this.tableActions.Controls.Add(this.btnUpdateDocument, 2, 0);
            this.tableActions.Controls.Add(this.btnDeleteDocument, 3, 0);
            this.tableActions.Controls.Add(this.btnFinish, 4, 0);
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
            // btnClear
            // 
            this.btnClear.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClear.ButtonStyle = Krypton.Toolkit.ButtonStyle.Alternate;
            this.btnClear.Location = new System.Drawing.Point(785, 10);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(114, 38);
            this.btnClear.TabIndex = 4;
            this.btnClear.Values.Text = "Clear";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnUpdateDocument
            // 
            this.btnUpdateDocument.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnUpdateDocument.ButtonStyle = Krypton.Toolkit.ButtonStyle.Alternate;
            this.btnUpdateDocument.Enabled = false;
            this.btnUpdateDocument.Location = new System.Drawing.Point(905, 10);
            this.btnUpdateDocument.Name = "btnUpdateDocument";
            this.btnUpdateDocument.Size = new System.Drawing.Size(164, 38);
            this.btnUpdateDocument.TabIndex = 5;
            this.btnUpdateDocument.Values.Text = "Update Document";
            this.btnUpdateDocument.Click += new System.EventHandler(this.btnUpdateDocument_Click);
            // 
            // btnDeleteDocument
            // 
            this.btnDeleteDocument.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDeleteDocument.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom1;
            this.btnDeleteDocument.Enabled = false;
            this.btnDeleteDocument.Location = new System.Drawing.Point(1075, 10);
            this.btnDeleteDocument.Name = "btnDeleteDocument";
            this.btnDeleteDocument.Size = new System.Drawing.Size(164, 38);
            this.btnDeleteDocument.TabIndex = 6;
            this.btnDeleteDocument.Values.Text = "Delete Document";
            this.btnDeleteDocument.Click += new System.EventHandler(this.btnDeleteDocument_Click);
            // 
            // btnFinish
            // 
            this.btnFinish.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFinish.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom1;
            this.btnFinish.Location = new System.Drawing.Point(1245, 10);
            this.btnFinish.Name = "btnFinish";
            this.btnFinish.Size = new System.Drawing.Size(114, 38);
            this.btnFinish.TabIndex = 7;
            this.btnFinish.Values.Text = "Finish";
            this.btnFinish.Click += new System.EventHandler(this.btnFinish_Click);
            // 
            // ProductDocumentsView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panelBackground);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "ProductDocumentsView";
            this.Size = new System.Drawing.Size(1362, 1027);
            this.Load += new System.EventHandler(this.ProductDocumentsView_Load);
            ((System.ComponentModel.ISupportInitialize)(this.panelBackground)).EndInit();
            this.panelBackground.ResumeLayout(false);
            this.tableMain.ResumeLayout(false);
            this.tableMain.PerformLayout();
            this.tableInput.ResumeLayout(false);
            this.tableInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDocuments)).EndInit();
            this.tableActions.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private KryptonPanel panelBackground;
        private KryptonTableLayoutPanel tableMain;

        private KryptonLabel lblTitle;
        private KryptonLabel lblDescription;
        private KryptonLabel lblDocumentName;

        private KryptonTableLayoutPanel tableInput;
        private AppTextBox txtDocumentName;
        private KryptonCheckBox chkIsRequired;
        private KryptonButton btnAddDocument;

        private KryptonLabel lblAvailableDocuments;
        private KryptonDataGridView dgvDocuments;

      

        private KryptonTableLayoutPanel tableActions;
        private KryptonButton btnClear;
        private KryptonButton btnUpdateDocument;
        private KryptonButton btnDeleteDocument;
        private KryptonDataGridViewTextBoxColumn colDocId;
        private KryptonDataGridViewTextBoxColumn colDocName;
        private KryptonDataGridViewTextBoxColumn colDocRequirement;
        private KryptonButton btnFinish;
    }
}
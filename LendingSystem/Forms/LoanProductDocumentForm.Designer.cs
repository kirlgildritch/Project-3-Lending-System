namespace LendingSystem.Forms
{
    partial class LoanProductDocumentForm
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
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.tableProductSelector = new System.Windows.Forms.TableLayoutPanel();
            this.lblLoanProduct = new System.Windows.Forms.Label();
            this.cmbLoanProduct = new Krypton.Toolkit.KryptonComboBox();
            this.lblSelectedProduct = new System.Windows.Forms.Label();
            this.tableContent = new System.Windows.Forms.TableLayoutPanel();
            this.panelDocuments = new Krypton.Toolkit.KryptonPanel();
            this.tableDocuments = new System.Windows.Forms.TableLayoutPanel();
            this.lblDocumentsTitle = new System.Windows.Forms.Label();
            this.panelDocumentsHost = new System.Windows.Forms.Panel();
            this.lblEmptyDocuments = new System.Windows.Forms.Label();
            this.flowDocuments = new System.Windows.Forms.FlowLayoutPanel();
            this.panelDetails = new Krypton.Toolkit.KryptonPanel();
            this.tableDetails = new System.Windows.Forms.TableLayoutPanel();
            this.lblDetailsTitle = new System.Windows.Forms.Label();
            this.lblDetailsDescription = new System.Windows.Forms.Label();
            this.lblDocumentName = new System.Windows.Forms.Label();
            this.txtDocumentName = new Krypton.Toolkit.KryptonTextBox();
            this.chkIsRequired = new System.Windows.Forms.CheckBox();
            this.tableActions = new System.Windows.Forms.TableLayoutPanel();
            this.btnAdd = new Krypton.Toolkit.KryptonButton();
            this.btnUpdate = new Krypton.Toolkit.KryptonButton();
            this.btnClear = new Krypton.Toolkit.KryptonButton();
            this.btnDelete = new Krypton.Toolkit.KryptonButton();
            ((System.ComponentModel.ISupportInitialize)(this.panelBackground)).BeginInit();
            this.panelBackground.SuspendLayout();
            this.tableMain.SuspendLayout();
            this.panelHeader.SuspendLayout();
            this.tableProductSelector.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbLoanProduct)).BeginInit();
            this.tableContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelDocuments)).BeginInit();
            this.panelDocuments.SuspendLayout();
            this.tableDocuments.SuspendLayout();
            this.panelDocumentsHost.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelDetails)).BeginInit();
            this.panelDetails.SuspendLayout();
            this.tableDetails.SuspendLayout();
            this.tableActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelBackground
            // 
            this.panelBackground.Controls.Add(this.tableMain);
            this.panelBackground.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBackground.Location = new System.Drawing.Point(0, 0);
            this.panelBackground.Name = "panelBackground";
            this.panelBackground.Padding = new System.Windows.Forms.Padding(26, 20, 26, 24);
            this.panelBackground.Size = new System.Drawing.Size(1120, 700);
            this.panelBackground.TabIndex = 0;
            // 
            // tableMain
            // 
            this.tableMain.ColumnCount = 1;
            this.tableMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableMain.Controls.Add(this.panelHeader, 0, 0);
            this.tableMain.Controls.Add(this.tableProductSelector, 0, 1);
            this.tableMain.Controls.Add(this.tableContent, 0, 2);
            this.tableMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableMain.Location = new System.Drawing.Point(26, 20);
            this.tableMain.Name = "tableMain";
            this.tableMain.RowCount = 3;
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 78F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableMain.Size = new System.Drawing.Size(1068, 656);
            this.tableMain.TabIndex = 0;
            // 
            // panelHeader
            // 
            this.panelHeader.Controls.Add(this.lblDescription);
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelHeader.Location = new System.Drawing.Point(3, 3);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1062, 72);
            this.panelHeader.TabIndex = 0;
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDescription.Location = new System.Drawing.Point(2, 46);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(321, 15);
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Text = "Manage the document requirements for each loan product.";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 22F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(291, 41);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Product Documents";
            // 
            // tableProductSelector
            // 
            this.tableProductSelector.ColumnCount = 3;
            this.tableProductSelector.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 112F));
            this.tableProductSelector.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 350F));
            this.tableProductSelector.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableProductSelector.Controls.Add(this.lblLoanProduct, 0, 0);
            this.tableProductSelector.Controls.Add(this.cmbLoanProduct, 1, 0);
            this.tableProductSelector.Controls.Add(this.lblSelectedProduct, 2, 0);
            this.tableProductSelector.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableProductSelector.Location = new System.Drawing.Point(3, 81);
            this.tableProductSelector.Name = "tableProductSelector";
            this.tableProductSelector.RowCount = 1;
            this.tableProductSelector.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableProductSelector.Size = new System.Drawing.Size(1062, 52);
            this.tableProductSelector.TabIndex = 1;
            // 
            // lblLoanProduct
            // 
            this.lblLoanProduct.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLoanProduct.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblLoanProduct.Location = new System.Drawing.Point(3, 0);
            this.lblLoanProduct.Name = "lblLoanProduct";
            this.lblLoanProduct.Size = new System.Drawing.Size(106, 52);
            this.lblLoanProduct.TabIndex = 0;
            this.lblLoanProduct.Text = "Loan product";
            this.lblLoanProduct.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbLoanProduct
            // 
            this.cmbLoanProduct.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbLoanProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLoanProduct.Location = new System.Drawing.Point(115, 12);
            this.cmbLoanProduct.Margin = new System.Windows.Forms.Padding(3, 12, 16, 12);
            this.cmbLoanProduct.Name = "cmbLoanProduct";
            this.cmbLoanProduct.Size = new System.Drawing.Size(331, 28);
            this.cmbLoanProduct.StateCommon.ComboBox.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.cmbLoanProduct.StateCommon.ComboBox.Border.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.cmbLoanProduct.StateCommon.ComboBox.Border.Rounding = 5F;
            this.cmbLoanProduct.StateCommon.ComboBox.Content.Color1 = System.Drawing.Color.White;
            this.cmbLoanProduct.TabIndex = 1;
            this.cmbLoanProduct.SelectedIndexChanged += new System.EventHandler(this.cmbLoanProduct_SelectedIndexChanged);
            // 
            // lblSelectedProduct
            // 
            this.lblSelectedProduct.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSelectedProduct.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblSelectedProduct.Location = new System.Drawing.Point(465, 0);
            this.lblSelectedProduct.Name = "lblSelectedProduct";
            this.lblSelectedProduct.Size = new System.Drawing.Size(594, 52);
            this.lblSelectedProduct.TabIndex = 2;
            this.lblSelectedProduct.Text = "Select a loan product to view its documents.";
            this.lblSelectedProduct.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tableContent
            // 
            this.tableContent.ColumnCount = 2;
            this.tableContent.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 59F));
            this.tableContent.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 41F));
            this.tableContent.Controls.Add(this.panelDocuments, 0, 0);
            this.tableContent.Controls.Add(this.panelDetails, 1, 0);
            this.tableContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableContent.Location = new System.Drawing.Point(3, 139);
            this.tableContent.Name = "tableContent";
            this.tableContent.RowCount = 1;
            this.tableContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableContent.Size = new System.Drawing.Size(1062, 514);
            this.tableContent.TabIndex = 2;
            // 
            // panelDocuments
            // 
            this.panelDocuments.Controls.Add(this.tableDocuments);
            this.panelDocuments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDocuments.Location = new System.Drawing.Point(0, 0);
            this.panelDocuments.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.panelDocuments.Name = "panelDocuments";
            this.panelDocuments.Padding = new System.Windows.Forms.Padding(18);
            this.panelDocuments.Size = new System.Drawing.Size(610, 514);
            this.panelDocuments.TabIndex = 0;
            // 
            // tableDocuments
            // 
            this.tableDocuments.ColumnCount = 1;
            this.tableDocuments.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableDocuments.Controls.Add(this.lblDocumentsTitle, 0, 0);
            this.tableDocuments.Controls.Add(this.panelDocumentsHost, 0, 1);
            this.tableDocuments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableDocuments.Location = new System.Drawing.Point(18, 18);
            this.tableDocuments.Name = "tableDocuments";
            this.tableDocuments.RowCount = 2;
            this.tableDocuments.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tableDocuments.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableDocuments.Size = new System.Drawing.Size(574, 478);
            this.tableDocuments.TabIndex = 0;
            // 
            // lblDocumentsTitle
            // 
            this.lblDocumentsTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDocumentsTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.lblDocumentsTitle.Location = new System.Drawing.Point(3, 0);
            this.lblDocumentsTitle.Name = "lblDocumentsTitle";
            this.lblDocumentsTitle.Size = new System.Drawing.Size(568, 48);
            this.lblDocumentsTitle.TabIndex = 0;
            this.lblDocumentsTitle.Text = "Document requirements";
            this.lblDocumentsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelDocumentsHost
            // 
            this.panelDocumentsHost.Controls.Add(this.lblEmptyDocuments);
            this.panelDocumentsHost.Controls.Add(this.flowDocuments);
            this.panelDocumentsHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDocumentsHost.Location = new System.Drawing.Point(3, 51);
            this.panelDocumentsHost.Name = "panelDocumentsHost";
            this.panelDocumentsHost.Size = new System.Drawing.Size(568, 424);
            this.panelDocumentsHost.TabIndex = 1;
            // 
            // lblEmptyDocuments
            // 
            this.lblEmptyDocuments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEmptyDocuments.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblEmptyDocuments.Location = new System.Drawing.Point(0, 0);
            this.lblEmptyDocuments.Name = "lblEmptyDocuments";
            this.lblEmptyDocuments.Size = new System.Drawing.Size(568, 424);
            this.lblEmptyDocuments.TabIndex = 1;
            this.lblEmptyDocuments.Text = "Select a loan product to view its document requirements.";
            this.lblEmptyDocuments.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // flowDocuments
            // 
            this.flowDocuments.AutoScroll = true;
            this.flowDocuments.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.flowDocuments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowDocuments.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowDocuments.Location = new System.Drawing.Point(0, 0);
            this.flowDocuments.Name = "flowDocuments";
            this.flowDocuments.Padding = new System.Windows.Forms.Padding(2);
            this.flowDocuments.Size = new System.Drawing.Size(568, 424);
            this.flowDocuments.TabIndex = 0;
            this.flowDocuments.Visible = false;
            this.flowDocuments.WrapContents = false;
            // 
            // panelDetails
            // 
            this.panelDetails.Controls.Add(this.tableDetails);
            this.panelDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDetails.Location = new System.Drawing.Point(626, 0);
            this.panelDetails.Margin = new System.Windows.Forms.Padding(0);
            this.panelDetails.Name = "panelDetails";
            this.panelDetails.Padding = new System.Windows.Forms.Padding(20);
            this.panelDetails.Size = new System.Drawing.Size(436, 514);
            this.panelDetails.TabIndex = 1;
            // 
            // tableDetails
            // 
            this.tableDetails.ColumnCount = 1;
            this.tableDetails.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableDetails.Controls.Add(this.lblDetailsTitle, 0, 0);
            this.tableDetails.Controls.Add(this.lblDetailsDescription, 0, 1);
            this.tableDetails.Controls.Add(this.lblDocumentName, 0, 2);
            this.tableDetails.Controls.Add(this.txtDocumentName, 0, 3);
            this.tableDetails.Controls.Add(this.chkIsRequired, 0, 4);
            this.tableDetails.Controls.Add(this.tableActions, 0, 5);
            this.tableDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableDetails.Location = new System.Drawing.Point(20, 20);
            this.tableDetails.Name = "tableDetails";
            this.tableDetails.RowCount = 6;
            this.tableDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tableDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tableDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tableDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableDetails.Size = new System.Drawing.Size(396, 474);
            this.tableDetails.TabIndex = 0;
            // 
            // lblDetailsTitle
            // 
            this.lblDetailsTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDetailsTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, System.Drawing.FontStyle.Bold);
            this.lblDetailsTitle.Location = new System.Drawing.Point(3, 0);
            this.lblDetailsTitle.Name = "lblDetailsTitle";
            this.lblDetailsTitle.Size = new System.Drawing.Size(390, 50);
            this.lblDetailsTitle.TabIndex = 0;
            this.lblDetailsTitle.Text = "Document details";
            this.lblDetailsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDetailsDescription
            // 
            this.lblDetailsDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDetailsDescription.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDetailsDescription.Location = new System.Drawing.Point(3, 50);
            this.lblDetailsDescription.Name = "lblDetailsDescription";
            this.lblDetailsDescription.Size = new System.Drawing.Size(390, 38);
            this.lblDetailsDescription.TabIndex = 1;
            this.lblDetailsDescription.Text = "Choose a name and whether the borrower must provide it.";
            this.lblDetailsDescription.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDocumentName
            // 
            this.lblDocumentName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDocumentName.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblDocumentName.Location = new System.Drawing.Point(3, 88);
            this.lblDocumentName.Name = "lblDocumentName";
            this.lblDocumentName.Size = new System.Drawing.Size(390, 32);
            this.lblDocumentName.TabIndex = 2;
            this.lblDocumentName.Text = "Document name";
            this.lblDocumentName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtDocumentName
            // 
            this.txtDocumentName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDocumentName.Location = new System.Drawing.Point(3, 123);
            this.txtDocumentName.Margin = new System.Windows.Forms.Padding(3, 3, 3, 5);
            this.txtDocumentName.MaxLength = 150;
            this.txtDocumentName.Name = "txtDocumentName";
            this.txtDocumentName.Size = new System.Drawing.Size(390, 23);
            this.txtDocumentName.TabIndex = 3;
            // 
            // chkIsRequired
            // 
            this.chkIsRequired.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.chkIsRequired.Checked = true;
            this.chkIsRequired.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkIsRequired.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkIsRequired.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkIsRequired.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.chkIsRequired.ForeColor = System.Drawing.Color.White;
            this.chkIsRequired.Location = new System.Drawing.Point(3, 171);
            this.chkIsRequired.Name = "chkIsRequired";
            this.chkIsRequired.Size = new System.Drawing.Size(390, 36);
            this.chkIsRequired.TabIndex = 4;
            this.chkIsRequired.Text = "Required document";
            this.chkIsRequired.UseVisualStyleBackColor = false;
            // 
            // tableActions
            // 
            this.tableActions.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableActions.ColumnCount = 2;
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableActions.Controls.Add(this.btnAdd, 0, 0);
            this.tableActions.Controls.Add(this.btnUpdate, 1, 0);
            this.tableActions.Controls.Add(this.btnClear, 0, 1);
            this.tableActions.Controls.Add(this.btnDelete, 1, 1);
            this.tableActions.Location = new System.Drawing.Point(0, 374);
            this.tableActions.Margin = new System.Windows.Forms.Padding(0);
            this.tableActions.Name = "tableActions";
            this.tableActions.RowCount = 2;
            this.tableActions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableActions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableActions.Size = new System.Drawing.Size(396, 100);
            this.tableActions.TabIndex = 5;
            // 
            // btnAdd
            // 
            this.btnAdd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAdd.Location = new System.Drawing.Point(6, 6);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(6);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(186, 38);
            this.btnAdd.TabIndex = 0;
            this.btnAdd.Values.Text = "Add Document";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnUpdate.Location = new System.Drawing.Point(204, 6);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(6);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(186, 38);
            this.btnUpdate.TabIndex = 1;
            this.btnUpdate.Values.Text = "Update Document";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnClear
            // 
            this.btnClear.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnClear.Location = new System.Drawing.Point(6, 56);
            this.btnClear.Margin = new System.Windows.Forms.Padding(6);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(186, 38);
            this.btnClear.TabIndex = 2;
            this.btnClear.Values.Text = "Clear";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDelete.Location = new System.Drawing.Point(204, 56);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(6);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(186, 38);
            this.btnDelete.TabIndex = 3;
            this.btnDelete.Values.Text = "Delete Document";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // LoanProductDocumentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1120, 700);
            this.Controls.Add(this.panelBackground);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(860, 560);
            this.Name = "LoanProductDocumentForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Product Documents";
            this.Load += new System.EventHandler(this.LoanProductDocumentForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.panelBackground)).EndInit();
            this.panelBackground.ResumeLayout(false);
            this.tableMain.ResumeLayout(false);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.tableProductSelector.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.cmbLoanProduct)).EndInit();
            this.tableContent.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelDocuments)).EndInit();
            this.panelDocuments.ResumeLayout(false);
            this.tableDocuments.ResumeLayout(false);
            this.panelDocumentsHost.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelDetails)).EndInit();
            this.panelDetails.ResumeLayout(false);
            this.tableDetails.ResumeLayout(false);
            this.tableDetails.PerformLayout();
            this.tableActions.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Krypton.Toolkit.KryptonPanel panelBackground;
        private Krypton.Toolkit.KryptonPanel panelDocuments;
        private Krypton.Toolkit.KryptonPanel panelDetails;
        private System.Windows.Forms.TableLayoutPanel tableMain;
        private System.Windows.Forms.TableLayoutPanel tableProductSelector;
        private System.Windows.Forms.TableLayoutPanel tableContent;
        private System.Windows.Forms.TableLayoutPanel tableDocuments;
        private System.Windows.Forms.TableLayoutPanel tableDetails;
        private System.Windows.Forms.TableLayoutPanel tableActions;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Panel panelDocumentsHost;
        private System.Windows.Forms.FlowLayoutPanel flowDocuments;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblLoanProduct;
        private System.Windows.Forms.Label lblSelectedProduct;
        private System.Windows.Forms.Label lblDocumentsTitle;
        private System.Windows.Forms.Label lblEmptyDocuments;
        private System.Windows.Forms.Label lblDetailsTitle;
        private System.Windows.Forms.Label lblDetailsDescription;
        private System.Windows.Forms.Label lblDocumentName;
        private Krypton.Toolkit.KryptonComboBox cmbLoanProduct;
        private Krypton.Toolkit.KryptonTextBox txtDocumentName;
        private System.Windows.Forms.CheckBox chkIsRequired;
        private Krypton.Toolkit.KryptonButton btnAdd;
        private Krypton.Toolkit.KryptonButton btnUpdate;
        private Krypton.Toolkit.KryptonButton btnClear;
        private Krypton.Toolkit.KryptonButton btnDelete;
    }
}

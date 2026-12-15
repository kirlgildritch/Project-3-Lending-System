namespace LendingSystem.Forms.LoanProducts
{
    partial class NewLoanProductForm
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
            this.panelBackground = new Krypton.Toolkit.KryptonPanel();
            this.tableMain = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.tableHeader = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.lblDescription = new Krypton.Toolkit.KryptonLabel();
            this.btnAddProduct = new Krypton.Toolkit.KryptonButton();
            this.tableFilters = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.btnRefresh = new Krypton.Toolkit.KryptonButton();
            this.dgvLoanProducts = new Krypton.Toolkit.KryptonDataGridView();
            this.colProductId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProductName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colInterestRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colInterestMethod = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMinimumAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaximumAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tableActions = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.btnManageProduct = new Krypton.Toolkit.KryptonButton();
            this.lblSelection = new Krypton.Toolkit.KryptonLabel();
            this.btnChangeStatus = new Krypton.Toolkit.KryptonButton();
            this.txtSearch = new LendingSystem.Controls.AppTextBox();
            this.cmbStatus = new LendingSystem.Controls.AppComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.panelBackground)).BeginInit();
            this.panelBackground.SuspendLayout();
            this.tableMain.SuspendLayout();
            this.tableHeader.SuspendLayout();
            this.tableFilters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoanProducts)).BeginInit();
            this.tableActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbStatus)).BeginInit();
            this.SuspendLayout();
            // 
            // panelBackground
            // 
            this.panelBackground.Controls.Add(this.tableMain);
            this.panelBackground.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBackground.Location = new System.Drawing.Point(0, 0);
            this.panelBackground.Name = "panelBackground";
            this.panelBackground.Padding = new System.Windows.Forms.Padding(24);
            this.panelBackground.Size = new System.Drawing.Size(984, 661);
            this.panelBackground.TabIndex = 0;
            // 
            // tableMain
            // 
            this.tableMain.ColumnCount = 1;
            this.tableMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableMain.Controls.Add(this.tableHeader, 0, 0);
            this.tableMain.Controls.Add(this.tableFilters, 0, 1);
            this.tableMain.Controls.Add(this.dgvLoanProducts, 0, 2);
            this.tableMain.Controls.Add(this.tableActions, 0, 3);
            this.tableMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableMain.Location = new System.Drawing.Point(24, 24);
            this.tableMain.Margin = new System.Windows.Forms.Padding(0);
            this.tableMain.Name = "tableMain";
            this.tableMain.RowCount = 4;
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tableMain.Size = new System.Drawing.Size(936, 613);
            this.tableMain.TabIndex = 0;
            // 
            // tableHeader
            // 
            this.tableHeader.ColumnCount = 2;
            this.tableHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tableHeader.Controls.Add(this.lblDescription, 0, 0);
            this.tableHeader.Controls.Add(this.btnAddProduct, 1, 0);
            this.tableHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableHeader.Location = new System.Drawing.Point(0, 0);
            this.tableHeader.Margin = new System.Windows.Forms.Padding(0);
            this.tableHeader.Name = "tableHeader";
            this.tableHeader.RowCount = 1;
            this.tableHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableHeader.Size = new System.Drawing.Size(936, 48);
            this.tableHeader.TabIndex = 0;
            // 
            // 
            // lblDescription
            // 
            this.lblDescription.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblDescription.Location = new System.Drawing.Point(3, 8);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(334, 20);
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Values.Text = "Manage loan products, terms, and document requirements.";
            // 
            // btnAddProduct
            // 
            this.btnAddProduct.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnAddProduct.Location = new System.Drawing.Point(783, 15);
            this.btnAddProduct.Name = "btnAddProduct";
            this.btnAddProduct.Size = new System.Drawing.Size(150, 40);
            this.btnAddProduct.TabIndex = 2;
            this.btnAddProduct.Values.Text = "+ Add Product";
            this.btnAddProduct.Click += new System.EventHandler(this.btnAddProduct_Click);
            // 
            // tableFilters
            // 
            this.tableFilters.ColumnCount = 3;
            this.tableFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tableFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.tableFilters.Controls.Add(this.btnRefresh, 2, 0);
            this.tableFilters.Controls.Add(this.txtSearch, 0, 0);
            this.tableFilters.Controls.Add(this.cmbStatus, 1, 0);
            this.tableFilters.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableFilters.Location = new System.Drawing.Point(3, 73);
            this.tableFilters.Name = "tableFilters";
            this.tableFilters.RowCount = 1;
            this.tableFilters.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableFilters.Size = new System.Drawing.Size(930, 54);
            this.tableFilters.TabIndex = 2;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.ButtonStyle = Krypton.Toolkit.ButtonStyle.Alternate;
            this.btnRefresh.Location = new System.Drawing.Point(823, 9);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(104, 36);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Values.Text = "Refresh";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // dgvLoanProducts
            // 
            this.dgvLoanProducts.AllowUserToAddRows = false;
            this.dgvLoanProducts.AllowUserToDeleteRows = false;
            this.dgvLoanProducts.AllowUserToResizeColumns = false;
            this.dgvLoanProducts.AllowUserToResizeRows = false;
            this.dgvLoanProducts.AutoGenerateKryptonColumns = false;
            this.dgvLoanProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLoanProducts.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvLoanProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLoanProducts.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colProductId,
            this.colProductName,
            this.colInterestRate,
            this.colInterestMethod,
            this.colMinimumAmount,
            this.colMaximumAmount,
            this.colStatus});
            this.dgvLoanProducts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLoanProducts.Location = new System.Drawing.Point(3, 133);
            this.dgvLoanProducts.MultiSelect = false;
            this.dgvLoanProducts.Name = "dgvLoanProducts";
            this.dgvLoanProducts.ReadOnly = true;
            this.dgvLoanProducts.RowHeadersVisible = false;
            this.dgvLoanProducts.RowTemplate.Height = 36;
            this.dgvLoanProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLoanProducts.Size = new System.Drawing.Size(930, 417);
            this.dgvLoanProducts.TabIndex = 4;
            this.dgvLoanProducts.SelectionChanged += new System.EventHandler(this.dgvLoanProducts_SelectionChanged);
            // 
            // colProductId
            // 
            this.colProductId.HeaderText = "ID";
            this.colProductId.Name = "colProductId";
            this.colProductId.ReadOnly = true;
            this.colProductId.Visible = false;
            // 
            // colProductName
            // 
            this.colProductName.DataPropertyName = "ProductName";
            this.colProductName.FillWeight = 150F;
            this.colProductName.HeaderText = "Product Name";
            this.colProductName.Name = "colProductName";
            this.colProductName.ReadOnly = true;
            // 
            // colInterestRate
            // 
            this.colInterestRate.DataPropertyName = "InterestRate";
            this.colInterestRate.FillWeight = 75F;
            this.colInterestRate.HeaderText = "Annual Rate";
            this.colInterestRate.Name = "colInterestRate";
            this.colInterestRate.ReadOnly = true;
            // 
            // colInterestMethod
            // 
            this.colInterestMethod.DataPropertyName = "InterestMethod";
            this.colInterestMethod.FillWeight = 130F;
            this.colInterestMethod.HeaderText = "Interest Method";
            this.colInterestMethod.Name = "colInterestMethod";
            this.colInterestMethod.ReadOnly = true;
            // 
            // colMinimumAmount
            // 
            this.colMinimumAmount.DataPropertyName = "MinimumAmount";
            this.colMinimumAmount.FillWeight = 90F;
            this.colMinimumAmount.HeaderText = "Min. Amount";
            this.colMinimumAmount.Name = "colMinimumAmount";
            this.colMinimumAmount.ReadOnly = true;
            // 
            // colMaximumAmount
            // 
            this.colMaximumAmount.DataPropertyName = "MaximumAmount";
            this.colMaximumAmount.FillWeight = 90F;
            this.colMaximumAmount.HeaderText = "Max. Amount";
            this.colMaximumAmount.Name = "colMaximumAmount";
            this.colMaximumAmount.ReadOnly = true;
            // 
            // colStatus
            // 
            this.colStatus.DataPropertyName = "IsActive";
            this.colStatus.FillWeight = 65F;
            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            // 
            // tableActions
            // 
            this.tableActions.ColumnCount = 3;
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 170F));
            this.tableActions.Controls.Add(this.btnManageProduct, 2, 0);
            this.tableActions.Controls.Add(this.lblSelection, 0, 0);
            this.tableActions.Controls.Add(this.btnChangeStatus, 1, 0);
            this.tableActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableActions.Location = new System.Drawing.Point(0, 553);
            this.tableActions.Margin = new System.Windows.Forms.Padding(0);
            this.tableActions.Name = "tableActions";
            this.tableActions.RowCount = 1;
            this.tableActions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableActions.Size = new System.Drawing.Size(936, 60);
            this.tableActions.TabIndex = 5;
            // 
            // btnManageProduct
            // 
            this.btnManageProduct.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnManageProduct.Location = new System.Drawing.Point(769, 11);
            this.btnManageProduct.Name = "btnManageProduct";
            this.btnManageProduct.Size = new System.Drawing.Size(164, 38);
            this.btnManageProduct.TabIndex = 2;
            this.btnManageProduct.Values.Text = "Manage Product";
            this.btnManageProduct.Click += new System.EventHandler(this.btnManageProduct_Click);
            // 
            // lblSelection
            // 
            this.lblSelection.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblSelection.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblSelection.Location = new System.Drawing.Point(3, 20);
            this.lblSelection.Name = "lblSelection";
            this.lblSelection.Size = new System.Drawing.Size(164, 20);
            this.lblSelection.TabIndex = 0;
            this.lblSelection.Values.Text = "Select a product to manage.";
            // 
            // btnChangeStatus
            // 
            this.btnChangeStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnChangeStatus.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom1;
            this.btnChangeStatus.Location = new System.Drawing.Point(639, 11);
            this.btnChangeStatus.Name = "btnChangeStatus";
            this.btnChangeStatus.Size = new System.Drawing.Size(124, 38);
            this.btnChangeStatus.TabIndex = 1;
            this.btnChangeStatus.Values.Text = "Deactivate";
            this.btnChangeStatus.Click += new System.EventHandler(this.btnChangeStatus_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearch.CueHint.CueHintText = "Search loan products...";
            this.txtSearch.CueHint.Padding = new System.Windows.Forms.Padding(0);
            this.txtSearch.CueHint.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.txtSearch.InputControlStyle = Krypton.Toolkit.InputControlStyle.Custom1;
            this.txtSearch.Location = new System.Drawing.Point(3, 9);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(654, 36);
            this.txtSearch.TabIndex = 3;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // cmbStatus
            // 
            this.cmbStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.InputControlStyle = Krypton.Toolkit.InputControlStyle.Custom1;
            this.cmbStatus.Items.AddRange(new object[] {
            "Active",
            "Inactive"});
            this.cmbStatus.Location = new System.Drawing.Point(663, 16);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(154, 22);
            this.cmbStatus.StateTracking.Item.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(120)))), ((int)(((byte)(87)))));
            this.cmbStatus.StateTracking.Item.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(120)))), ((int)(((byte)(87)))));
            this.cmbStatus.StateTracking.Item.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.cmbStatus.StateTracking.Item.Back.Draw = Krypton.Toolkit.InheritBool.True;
            this.cmbStatus.StateTracking.Item.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None;
            this.cmbStatus.StateTracking.Item.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.cmbStatus.TabIndex = 4;
            this.cmbStatus.SelectedIndexChanged += new System.EventHandler(this.cmbStatus_SelectedIndexChanged_1);
            // 
            // NewLoanProductForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 661);
            this.Controls.Add(this.panelBackground);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "NewLoanProductForm";
            this.Text = "NewLoanProductForm";
            this.Load += new System.EventHandler(this.NewLoanProductForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.panelBackground)).EndInit();
            this.panelBackground.ResumeLayout(false);
            this.tableMain.ResumeLayout(false);
            this.tableHeader.ResumeLayout(false);
            this.tableHeader.PerformLayout();
            this.tableFilters.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoanProducts)).EndInit();
            this.tableActions.ResumeLayout(false);
            this.tableActions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbStatus)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Krypton.Toolkit.KryptonPanel panelBackground;
        private Krypton.Toolkit.KryptonTableLayoutPanel tableMain;
        private Krypton.Toolkit.KryptonTableLayoutPanel tableHeader;
        private Krypton.Toolkit.KryptonLabel lblDescription;
        private Krypton.Toolkit.KryptonButton btnAddProduct;
        private Krypton.Toolkit.KryptonTableLayoutPanel tableFilters;
        private Krypton.Toolkit.KryptonButton btnRefresh;
        private Krypton.Toolkit.KryptonDataGridView dgvLoanProducts;
        private Krypton.Toolkit.KryptonTableLayoutPanel tableActions;
        private Krypton.Toolkit.KryptonButton btnManageProduct;
        private Krypton.Toolkit.KryptonLabel lblSelection;
        private Krypton.Toolkit.KryptonButton btnChangeStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProductId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProductName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInterestRate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInterestMethod;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMinimumAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaximumAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private Controls.AppTextBox txtSearch;
        private Controls.AppComboBox cmbStatus;
    }
}

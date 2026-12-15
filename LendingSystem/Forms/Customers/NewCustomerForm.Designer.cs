using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;
using LendingSystem.Controls;

namespace LendingSystem.Forms.Customers
{
    partial class NewCustomerForm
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelBackground = new Krypton.Toolkit.KryptonPanel();
            this.tableMain = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.tableHeader = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.lblDescription = new Krypton.Toolkit.KryptonLabel();
            this.btnAddCustomer = new Krypton.Toolkit.KryptonButton();
            this.btnImportPortalAccount = new Krypton.Toolkit.KryptonButton();
            this.tableFilters = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.lblSearch = new Krypton.Toolkit.KryptonLabel();
            this.txtSearchCustomer = new LendingSystem.Controls.AppTextBox();
            this.lblFilter = new Krypton.Toolkit.KryptonLabel();
            this.cmbCustomerFilter = new LendingSystem.Controls.AppComboBox();
            this.btnRefresh = new Krypton.Toolkit.KryptonButton();
            this.dgvCustomers = new Krypton.Toolkit.KryptonDataGridView();
            this.colCustomerId = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.colFullname = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.colContactNumber = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.colEmploymentStatus = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.colClassification = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.colIsActive = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.tableActions = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.lblSelection = new Krypton.Toolkit.KryptonLabel();
            this.btnClear = new Krypton.Toolkit.KryptonButton();
            this.btnManageCustomer = new Krypton.Toolkit.KryptonButton();
            this.btnChangeStatus = new Krypton.Toolkit.KryptonButton();
            ((System.ComponentModel.ISupportInitialize)(this.panelBackground)).BeginInit();
            this.panelBackground.SuspendLayout();
            this.tableMain.SuspendLayout();
            this.tableHeader.SuspendLayout();
            this.tableFilters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbCustomerFilter)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).BeginInit();
            this.tableActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelBackground
            // 
            this.panelBackground.Controls.Add(this.tableMain);
            this.panelBackground.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBackground.Location = new System.Drawing.Point(0, 0);
            this.panelBackground.Name = "panelBackground";
            this.panelBackground.Padding = new System.Windows.Forms.Padding(24);
            this.panelBackground.Size = new System.Drawing.Size(1148, 749);
            this.panelBackground.TabIndex = 0;
            // 
            // tableMain
            // 
            this.tableMain.ColumnCount = 1;
            this.tableMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableMain.Controls.Add(this.tableHeader, 0, 0);
            this.tableMain.Controls.Add(this.tableFilters, 0, 1);
            this.tableMain.Controls.Add(this.dgvCustomers, 0, 2);
            this.tableMain.Controls.Add(this.tableActions, 0, 3);
            this.tableMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableMain.Location = new System.Drawing.Point(24, 24);
            this.tableMain.Margin = new System.Windows.Forms.Padding(0);
            this.tableMain.Name = "tableMain";
            this.tableMain.RowCount = 4;
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.tableMain.Size = new System.Drawing.Size(1100, 701);
            this.tableMain.TabIndex = 0;
            // 
            // tableHeader
            // 
            this.tableHeader.ColumnCount = 3;
            this.tableHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 180F));
            this.tableHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 230F));
            this.tableHeader.Controls.Add(this.lblDescription, 0, 0);
            this.tableHeader.Controls.Add(this.btnAddCustomer, 1, 0);
            this.tableHeader.Controls.Add(this.btnImportPortalAccount, 2, 0);
            this.tableHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableHeader.Location = new System.Drawing.Point(0, 0);
            this.tableHeader.Margin = new System.Windows.Forms.Padding(0);
            this.tableHeader.Name = "tableHeader";
            this.tableHeader.RowCount = 1;
            this.tableHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableHeader.Size = new System.Drawing.Size(1100, 48);
            this.tableHeader.TabIndex = 0;
            // 
            // 
            // lblDescription
            // 
            this.lblDescription.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblDescription.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblDescription.Location = new System.Drawing.Point(3, 8);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(325, 20);
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Values.Text = "Search and manage customer records and account status.";
            // 
            // btnAddCustomer
            // 
            this.btnAddCustomer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddCustomer.Location = new System.Drawing.Point(693, 4);
            this.btnAddCustomer.Name = "btnAddCustomer";
            this.btnAddCustomer.Size = new System.Drawing.Size(174, 40);
            this.btnAddCustomer.TabIndex = 0;
            this.btnAddCustomer.Values.Text = "+ Add Customer";
            this.btnAddCustomer.Click += new System.EventHandler(this.btnAddCustomer_Click);
            // 
            // btnImportPortalAccount
            // 
            this.btnImportPortalAccount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnImportPortalAccount.ButtonStyle = Krypton.Toolkit.ButtonStyle.Alternate;
            this.btnImportPortalAccount.Location = new System.Drawing.Point(873, 4);
            this.btnImportPortalAccount.Name = "btnImportPortalAccount";
            this.btnImportPortalAccount.Size = new System.Drawing.Size(224, 40);
            this.btnImportPortalAccount.TabIndex = 1;
            this.btnImportPortalAccount.Values.Text = "Import Portal Account";
            this.btnImportPortalAccount.Click += new System.EventHandler(this.btnImportPortalAccount_Click);
            // 
            // tableFilters
            // 
            this.tableFilters.ColumnCount = 5;
            this.tableFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 65F));
            this.tableFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 65F));
            this.tableFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 180F));
            this.tableFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.tableFilters.Controls.Add(this.lblSearch, 0, 0);
            this.tableFilters.Controls.Add(this.txtSearchCustomer, 1, 0);
            this.tableFilters.Controls.Add(this.lblFilter, 2, 0);
            this.tableFilters.Controls.Add(this.cmbCustomerFilter, 3, 0);
            this.tableFilters.Controls.Add(this.btnRefresh, 4, 0);
            this.tableFilters.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableFilters.Location = new System.Drawing.Point(0, 76);
            this.tableFilters.Margin = new System.Windows.Forms.Padding(0);
            this.tableFilters.Name = "tableFilters";
            this.tableFilters.RowCount = 1;
            this.tableFilters.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableFilters.Size = new System.Drawing.Size(1100, 58);
            this.tableFilters.TabIndex = 1;
            // 
            // lblSearch
            // 
            this.lblSearch.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblSearch.Location = new System.Drawing.Point(3, 19);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(47, 20);
            this.lblSearch.TabIndex = 0;
            this.lblSearch.Values.Text = "Search";
            // 
            // txtSearchCustomer
            // 
            this.txtSearchCustomer.CueHint.CueHintText = "Search customer by name";
            this.txtSearchCustomer.CueHint.Padding = new System.Windows.Forms.Padding(0);
            this.txtSearchCustomer.CueHint.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.txtSearchCustomer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearchCustomer.InputControlStyle = Krypton.Toolkit.InputControlStyle.Custom1;
            this.txtSearchCustomer.Location = new System.Drawing.Point(68, 11);
            this.txtSearchCustomer.Margin = new System.Windows.Forms.Padding(3, 3, 12, 3);
            this.txtSearchCustomer.Name = "txtSearchCustomer";
            this.txtSearchCustomer.Size = new System.Drawing.Size(665, 36);
            this.txtSearchCustomer.TabIndex = 1;
            this.txtSearchCustomer.TextChanged += new System.EventHandler(this.txtSearchCustomer_TextChanged);
            // 
            // lblFilter
            // 
            this.lblFilter.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblFilter.Location = new System.Drawing.Point(748, 19);
            this.lblFilter.Name = "lblFilter";
            this.lblFilter.Size = new System.Drawing.Size(44, 20);
            this.lblFilter.TabIndex = 2;
            this.lblFilter.Values.Text = "Status";
            // 
            // cmbCustomerFilter
            // 
            this.cmbCustomerFilter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbCustomerFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCustomerFilter.InputControlStyle = Krypton.Toolkit.InputControlStyle.Custom1;
            this.cmbCustomerFilter.Items.AddRange(new object[] {
            "Active Customers",
            "Inactive Customers"});
            this.cmbCustomerFilter.Location = new System.Drawing.Point(813, 18);
            this.cmbCustomerFilter.Name = "cmbCustomerFilter";
            this.cmbCustomerFilter.Size = new System.Drawing.Size(174, 22);
            this.cmbCustomerFilter.TabIndex = 2;
            this.cmbCustomerFilter.SelectedIndexChanged += new System.EventHandler(this.cmbCustomerFilter_SelectedIndexChanged);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.ButtonStyle = Krypton.Toolkit.ButtonStyle.Alternate;
            this.btnRefresh.Location = new System.Drawing.Point(993, 11);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(104, 36);
            this.btnRefresh.TabIndex = 3;
            this.btnRefresh.Values.Text = "Refresh";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // dgvCustomers
            // 
            this.dgvCustomers.AllowUserToAddRows = false;
            this.dgvCustomers.AllowUserToDeleteRows = false;
            this.dgvCustomers.AllowUserToResizeColumns = false;
            this.dgvCustomers.AllowUserToResizeRows = false;
            this.dgvCustomers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCustomers.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCustomers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCustomerId,
            this.colFullname,
            this.colContactNumber,
            this.colEmploymentStatus,
            this.colClassification,
            this.colIsActive});
            this.dgvCustomers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCustomers.Location = new System.Drawing.Point(3, 137);
            this.dgvCustomers.MultiSelect = false;
            this.dgvCustomers.Name = "dgvCustomers";
            this.dgvCustomers.ReadOnly = true;
            this.dgvCustomers.RowHeadersVisible = false;
            this.dgvCustomers.RowTemplate.Height = 36;
            this.dgvCustomers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCustomers.Size = new System.Drawing.Size(1094, 503);
            this.dgvCustomers.TabIndex = 4;
            this.dgvCustomers.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvCustomers_CellFormatting);
            this.dgvCustomers.SelectionChanged += new System.EventHandler(this.dgvCustomers_SelectionChanged);
            // 
            // colCustomerId
            // 
            this.colCustomerId.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colCustomerId.DataPropertyName = "CustomerId";
            this.colCustomerId.HeaderText = "Customer ID";
            this.colCustomerId.Name = "colCustomerId";
            this.colCustomerId.ReadOnly = true;
            this.colCustomerId.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colCustomerId.Visible = false;
            this.colCustomerId.Width = 547;
            // 
            // colFullname
            // 
            this.colFullname.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colFullname.DataPropertyName = "Fullname";
            this.colFullname.FillWeight = 30F;
            this.colFullname.HeaderText = "Customer Name";
            this.colFullname.Name = "colFullname";
            this.colFullname.ReadOnly = true;
            this.colFullname.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colFullname.Width = 328;
            // 
            // colContactNumber
            // 
            this.colContactNumber.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colContactNumber.DataPropertyName = "ContactNumber";
            this.colContactNumber.FillWeight = 18F;
            this.colContactNumber.HeaderText = "Contact Number";
            this.colContactNumber.Name = "colContactNumber";
            this.colContactNumber.ReadOnly = true;
            this.colContactNumber.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colContactNumber.Width = 197;
            // 
            // colEmploymentStatus
            // 
            this.colEmploymentStatus.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colEmploymentStatus.DataPropertyName = "EmploymentStatus";
            this.colEmploymentStatus.FillWeight = 20F;
            this.colEmploymentStatus.HeaderText = "Employment Status";
            this.colEmploymentStatus.Name = "colEmploymentStatus";
            this.colEmploymentStatus.ReadOnly = true;
            this.colEmploymentStatus.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colEmploymentStatus.Width = 218;
            // 
            // colClassification
            // 
            this.colClassification.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colClassification.DataPropertyName = "CustomerClassification";
            this.colClassification.FillWeight = 20F;
            this.colClassification.HeaderText = "Classification";
            this.colClassification.Name = "colClassification";
            this.colClassification.ReadOnly = true;
            this.colClassification.Width = 219;
            // 
            // colIsActive
            // 
            this.colIsActive.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colIsActive.DataPropertyName = "IsActive";
            this.colIsActive.FillWeight = 12F;
            this.colIsActive.HeaderText = "Status";
            this.colIsActive.Name = "colIsActive";
            this.colIsActive.ReadOnly = true;
            this.colIsActive.Width = 131;
            // 
            // tableActions
            // 
            this.tableActions.ColumnCount = 4;
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 180F));
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.tableActions.Controls.Add(this.lblSelection, 0, 0);
            this.tableActions.Controls.Add(this.btnClear, 1, 0);
            this.tableActions.Controls.Add(this.btnManageCustomer, 2, 0);
            this.tableActions.Controls.Add(this.btnChangeStatus, 3, 0);
            this.tableActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableActions.Location = new System.Drawing.Point(0, 643);
            this.tableActions.Margin = new System.Windows.Forms.Padding(0);
            this.tableActions.Name = "tableActions";
            this.tableActions.RowCount = 1;
            this.tableActions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableActions.Size = new System.Drawing.Size(1100, 58);
            this.tableActions.TabIndex = 5;
            // 
            // lblSelection
            // 
            this.lblSelection.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblSelection.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblSelection.Location = new System.Drawing.Point(3, 19);
            this.lblSelection.Name = "lblSelection";
            this.lblSelection.Size = new System.Drawing.Size(239, 20);
            this.lblSelection.TabIndex = 0;
            this.lblSelection.Values.Text = "Select a customer to manage their record.";
            // 
            // btnClear
            // 
            this.btnClear.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClear.ButtonStyle = Krypton.Toolkit.ButtonStyle.Alternate;
            this.btnClear.Location = new System.Drawing.Point(643, 10);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(134, 38);
            this.btnClear.TabIndex = 5;
            this.btnClear.Values.Text = "Clear Selection";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnManageCustomer
            // 
            this.btnManageCustomer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnManageCustomer.ButtonStyle = Krypton.Toolkit.ButtonStyle.Alternate;
            this.btnManageCustomer.Enabled = false;
            this.btnManageCustomer.Location = new System.Drawing.Point(783, 10);
            this.btnManageCustomer.Name = "btnManageCustomer";
            this.btnManageCustomer.Size = new System.Drawing.Size(174, 38);
            this.btnManageCustomer.TabIndex = 6;
            this.btnManageCustomer.Values.Text = "Manage Customer";
            this.btnManageCustomer.Click += new System.EventHandler(this.btnManageCustomer_Click);
            // 
            // btnChangeStatus
            // 
            this.btnChangeStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnChangeStatus.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom1;
            this.btnChangeStatus.Enabled = false;
            this.btnChangeStatus.Location = new System.Drawing.Point(963, 10);
            this.btnChangeStatus.Name = "btnChangeStatus";
            this.btnChangeStatus.Size = new System.Drawing.Size(134, 38);
            this.btnChangeStatus.TabIndex = 7;
            this.btnChangeStatus.Values.Text = "Deactivate";
            this.btnChangeStatus.Click += new System.EventHandler(this.btnChangeStatus_Click);
            // 
            // NewCustomerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1148, 749);
            this.Controls.Add(this.panelBackground);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "NewCustomerForm";
            this.Text = "Customer Management";
            this.Load += new System.EventHandler(this.NewCustomerForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.panelBackground)).EndInit();
            this.panelBackground.ResumeLayout(false);
            this.tableMain.ResumeLayout(false);
            this.tableHeader.ResumeLayout(false);
            this.tableHeader.PerformLayout();
            this.tableFilters.ResumeLayout(false);
            this.tableFilters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbCustomerFilter)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).EndInit();
            this.tableActions.ResumeLayout(false);
            this.tableActions.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private KryptonPanel panelBackground;

        private KryptonTableLayoutPanel tableMain;
        private KryptonTableLayoutPanel tableHeader;
        private KryptonLabel lblDescription;
        private KryptonButton btnAddCustomer;
        private KryptonButton btnImportPortalAccount;

        private KryptonTableLayoutPanel tableFilters;
        private KryptonLabel lblSearch;
        private AppTextBox txtSearchCustomer;
        private KryptonLabel lblFilter;
        private AppComboBox cmbCustomerFilter;
        private KryptonButton btnRefresh;

        private KryptonDataGridView dgvCustomers;

      

        private KryptonTableLayoutPanel tableActions;
        private KryptonLabel lblSelection;
        private KryptonButton btnClear;
        private KryptonButton btnManageCustomer;
        private KryptonButton btnChangeStatus;
        private KryptonDataGridViewTextBoxColumn colCustomerId;
        private KryptonDataGridViewTextBoxColumn colFullname;
        private KryptonDataGridViewTextBoxColumn colContactNumber;
        private KryptonDataGridViewTextBoxColumn colEmploymentStatus;
        private KryptonDataGridViewTextBoxColumn colClassification;
        private KryptonDataGridViewTextBoxColumn colIsActive;
    }
}


using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;
using LendingSystem.Controls;
using LendingSystem.Theme;

namespace LendingSystem.Forms.Administration
{
    partial class NewUserForm
    {
        private IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelBackground = new KryptonPanel();
            this.tableMain = new TableLayoutPanel();

            // Header
            this.tableHeader = new TableLayoutPanel();
            this.lblDescription = new KryptonLabel();
            this.btnAdd = new KryptonButton();

            // Summary cards
            this.tableSummary = new TableLayoutPanel();

            this.cardTotalUsers = new KryptonPanel();
            this.cardActiveUsers = new KryptonPanel();
            this.cardInactiveUsers = new KryptonPanel();

            this.lblTotalUsersTitle = new KryptonLabel();
            this.lblActiveUsersTitle = new KryptonLabel();
            this.lblInactiveUsersTitle = new KryptonLabel();

            this.lblTotalUsersCount = new KryptonLabel();
            this.lblActiveUsersCount = new KryptonLabel();
            this.lblInactiveUsersCount = new KryptonLabel();

            // Records
            this.panelRecords = new KryptonPanel();
            this.tableRecords = new TableLayoutPanel();

            // Search and filters
            this.panelSearch = new TableLayoutPanel();
            this.lblSearch = new KryptonLabel();
            this.txtSearch = new AppTextBox();

            this.cmbRoleFilter = new AppComboBox();
            this.cmbStatusFilter = new AppComboBox();

            this.btnRefresh = new KryptonButton();

            // User records
            this.dgvUsers = new KryptonDataGridView();

            this.colUserId = new KryptonDataGridViewTextBoxColumn();
            this.colFullName = new KryptonDataGridViewTextBoxColumn();
            this.colUsername = new KryptonDataGridViewTextBoxColumn();
            this.colRole = new KryptonDataGridViewTextBoxColumn();
            this.colMaxApprovalAmount = new KryptonDataGridViewTextBoxColumn();
            this.colIsActive = new KryptonDataGridViewTextBoxColumn();

            this.lblRecordCount = new KryptonLabel();

            // Footer actions
            this.tableActions = new TableLayoutPanel();
            this.lblSelectedUser = new KryptonLabel();

            this.btnClear = new KryptonButton();
            this.btnUpdate = new KryptonButton();

            ((ISupportInitialize)this.cmbRoleFilter).BeginInit();
            ((ISupportInitialize)this.cmbStatusFilter).BeginInit();
            ((ISupportInitialize)this.dgvUsers).BeginInit();

            this.panelBackground.SuspendLayout();
            this.tableMain.SuspendLayout();
            this.tableHeader.SuspendLayout();
            this.tableSummary.SuspendLayout();

            this.cardTotalUsers.SuspendLayout();
            this.cardActiveUsers.SuspendLayout();
            this.cardInactiveUsers.SuspendLayout();

            this.panelRecords.SuspendLayout();
            this.tableRecords.SuspendLayout();
            this.panelSearch.SuspendLayout();
            this.tableActions.SuspendLayout();

            this.SuspendLayout();

            //
            // panelBackground
            //
            this.panelBackground.Dock = DockStyle.Fill;

            this.panelBackground.PanelBackStyle =
                PaletteBackStyle.PanelClient;

            this.panelBackground.Padding = new Padding(24);
            this.panelBackground.Name = "panelBackground";

            this.panelBackground.Controls.Add(this.tableMain);

            //
            // tableMain
            //
            this.tableMain.ColumnCount = 1;

            this.tableMain.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.tableMain.RowCount = 3;

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 48F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 116F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableMain.Dock = DockStyle.Fill;
            this.tableMain.Margin = new Padding(0);
            this.tableMain.Name = "tableMain";

            this.tableMain.Controls.Add(this.tableHeader, 0, 0);
            this.tableMain.Controls.Add(this.tableSummary, 0, 1);
            this.tableMain.Controls.Add(this.panelRecords, 0, 2);

            //
            // tableHeader
            //
            this.tableHeader.ColumnCount = 2;

            this.tableHeader.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.tableHeader.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 160F));

            this.tableHeader.RowCount = 1;

            this.tableHeader.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableHeader.Dock = DockStyle.Fill;
            this.tableHeader.Margin = new Padding(0, 0, 0, 8);
            this.tableHeader.Name = "tableHeader";

            //

            //
            // lblDescription
            //
            this.lblDescription.Anchor = AnchorStyles.Left;
            this.lblDescription.LabelStyle = LabelStyle.Custom2;
            this.lblDescription.Name = "lblDescription";

            this.lblDescription.Values.Text =
                "Manage system accounts, roles and approval authority.";

            //
            // btnAdd
            //
            this.btnAdd.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.btnAdd.ButtonStyle = ButtonStyle.Standalone;
            this.btnAdd.Height = 40;
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Values.Text = "+ New User";
            this.btnAdd.Enabled = false;
            this.btnAdd.TabIndex = 0;
            this.tableHeader.Controls.Add(this.lblDescription, 0, 0);
            this.tableHeader.Controls.Add(this.btnAdd, 1, 0);

            //
            // tableSummary
            //
            this.tableSummary.ColumnCount = 3;

            this.tableSummary.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 33.33F));

            this.tableSummary.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 33.33F));

            this.tableSummary.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 33.34F));

            this.tableSummary.RowCount = 1;

            this.tableSummary.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableSummary.Dock = DockStyle.Fill;
            this.tableSummary.Margin = new Padding(0, 0, 0, 16);
            this.tableSummary.Name = "tableSummary";

            //
            // cardTotalUsers
            //
            this.cardTotalUsers.Dock = DockStyle.Fill;

            this.cardTotalUsers.PanelBackStyle =
                PaletteBackStyle.PanelAlternate;

            this.cardTotalUsers.Margin =
                new Padding(0, 0, 8, 0);

            this.cardTotalUsers.Name = "cardTotalUsers";

            //
            // lblTotalUsersTitle
            //
            this.lblTotalUsersTitle.LabelStyle = LabelStyle.Custom2;
            this.lblTotalUsersTitle.Location = new Point(16, 14);
            this.lblTotalUsersTitle.Name = "lblTotalUsersTitle";
            this.lblTotalUsersTitle.Values.Text = "Total users";

            //
            // lblTotalUsersCount
            //
            this.lblTotalUsersCount.LabelStyle = LabelStyle.BoldPanel;
            this.lblTotalUsersCount.Location = new Point(16, 42);
            this.lblTotalUsersCount.Name = "lblTotalUsersCount";
            this.lblTotalUsersCount.Values.Text = "—";

            this.cardTotalUsers.Controls.Add(this.lblTotalUsersTitle);
            this.cardTotalUsers.Controls.Add(this.lblTotalUsersCount);

            //
            // cardActiveUsers
            //
            this.cardActiveUsers.Dock = DockStyle.Fill;

            this.cardActiveUsers.PanelBackStyle =
                PaletteBackStyle.PanelAlternate;

            this.cardActiveUsers.Margin =
                new Padding(4, 0, 4, 0);

            this.cardActiveUsers.Name = "cardActiveUsers";

            //
            // lblActiveUsersTitle
            //
            this.lblActiveUsersTitle.LabelStyle = LabelStyle.Custom2;
            this.lblActiveUsersTitle.Location = new Point(16, 14);
            this.lblActiveUsersTitle.Name = "lblActiveUsersTitle";
            this.lblActiveUsersTitle.Values.Text = "Active accounts";

            //
            // lblActiveUsersCount
            //
            this.lblActiveUsersCount.LabelStyle = LabelStyle.BoldPanel;
            this.lblActiveUsersCount.Location = new Point(16, 42);

            this.lblActiveUsersCount.StateCommon.ShortText.Color1 =
                ThemeColors.Success;

            this.lblActiveUsersCount.Name = "lblActiveUsersCount";
            this.lblActiveUsersCount.Values.Text = "—";

            this.cardActiveUsers.Controls.Add(this.lblActiveUsersTitle);
            this.cardActiveUsers.Controls.Add(this.lblActiveUsersCount);

            //
            // cardInactiveUsers
            //
            this.cardInactiveUsers.Dock = DockStyle.Fill;

            this.cardInactiveUsers.PanelBackStyle =
                PaletteBackStyle.PanelAlternate;

            this.cardInactiveUsers.Margin =
                new Padding(8, 0, 0, 0);

            this.cardInactiveUsers.Name = "cardInactiveUsers";

            //
            // lblInactiveUsersTitle
            //
            this.lblInactiveUsersTitle.LabelStyle = LabelStyle.Custom2;
            this.lblInactiveUsersTitle.Location = new Point(16, 14);
            this.lblInactiveUsersTitle.Name = "lblInactiveUsersTitle";
            this.lblInactiveUsersTitle.Values.Text = "Inactive accounts";

            //
            // lblInactiveUsersCount
            //
            this.lblInactiveUsersCount.LabelStyle = LabelStyle.BoldPanel;
            this.lblInactiveUsersCount.Location = new Point(16, 42);

            this.lblInactiveUsersCount.StateCommon.ShortText.Color1 =
                ThemeColors.Warning;

            this.lblInactiveUsersCount.Name = "lblInactiveUsersCount";
            this.lblInactiveUsersCount.Values.Text = "—";

            this.cardInactiveUsers.Controls.Add(this.lblInactiveUsersTitle);
            this.cardInactiveUsers.Controls.Add(this.lblInactiveUsersCount);

            //
            // Add summary cards
            //
            this.tableSummary.Controls.Add(this.cardTotalUsers, 0, 0);
            this.tableSummary.Controls.Add(this.cardActiveUsers, 1, 0);
            this.tableSummary.Controls.Add(this.cardInactiveUsers, 2, 0);

            //
            // panelRecords
            //
            this.panelRecords.Dock = DockStyle.Fill;

            this.panelRecords.PanelBackStyle =
                PaletteBackStyle.PanelAlternate;

            this.panelRecords.Padding = new Padding(12);
            this.panelRecords.Margin = new Padding(0);
            this.panelRecords.Name = "panelRecords";

            this.panelRecords.Controls.Add(this.tableRecords);

            //
            // tableRecords
            //
            this.tableRecords.ColumnCount = 1;

            this.tableRecords.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.tableRecords.RowCount = 4;

            this.tableRecords.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 54F));

            this.tableRecords.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableRecords.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 30F));

            this.tableRecords.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 52F));

            this.tableRecords.Dock = DockStyle.Fill;
            this.tableRecords.Margin = new Padding(0);
            this.tableRecords.Name = "tableRecords";

            this.tableRecords.Controls.Add(this.panelSearch, 0, 0);
            this.tableRecords.Controls.Add(this.dgvUsers, 0, 1);
            this.tableRecords.Controls.Add(this.lblRecordCount, 0, 2);
            this.tableRecords.Controls.Add(this.tableActions, 0, 3);

            //
            // panelSearch
            //
            this.panelSearch.ColumnCount = 5;

            this.panelSearch.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 65F));

            this.panelSearch.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.panelSearch.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 160F));

            this.panelSearch.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 145F));

            this.panelSearch.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 105F));

            this.panelSearch.RowCount = 1;

            this.panelSearch.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.panelSearch.Dock = DockStyle.Fill;
            this.panelSearch.Margin = new Padding(0);
            this.panelSearch.Name = "panelSearch";
            this.panelSearch.Size = new Size(1076, 54);

            //
            // lblSearch
            //
            this.lblSearch.Anchor = AnchorStyles.Left;
            this.lblSearch.LabelStyle = LabelStyle.NormalPanel;
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Values.Text = "Search";

            //
            // txtSearch
            //
            this.txtSearch.CueHint.CueHintText = "Search by user ID, name, or username...";
            this.txtSearch.CueHint.Padding = new Padding(0);
            this.txtSearch.CueHint.TextH = PaletteRelativeAlign.Near;
            this.txtSearch.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.txtSearch.InputControlStyle =
                InputControlStyle.Custom1;

            this.txtSearch.Margin = new Padding(3, 3, 12, 3);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.TabIndex = 1;

            //
            // cmbRoleFilter
            //
            this.cmbRoleFilter.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.cmbRoleFilter.InputControlStyle =
                InputControlStyle.Custom1;

            this.cmbRoleFilter.DropDownStyle =
                ComboBoxStyle.DropDownList;

            this.cmbRoleFilter.Items.Add("All Roles");
            this.cmbRoleFilter.SelectedIndex = 0;
            this.cmbRoleFilter.Margin = new Padding(3, 3, 8, 3);
            this.cmbRoleFilter.Name = "cmbRoleFilter";
            this.cmbRoleFilter.TabIndex = 2;

            //
            // cmbStatusFilter
            //
            this.cmbStatusFilter.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.cmbStatusFilter.InputControlStyle =
                InputControlStyle.Custom1;

            this.cmbStatusFilter.DropDownStyle =
                ComboBoxStyle.DropDownList;

            this.cmbStatusFilter.Items.AddRange(
                new object[]
                {
                    "All Statuses",
                    "Active",
                    "Inactive"
                });

            this.cmbStatusFilter.SelectedIndex = 0;
            this.cmbStatusFilter.Margin = new Padding(3, 3, 8, 3);
            this.cmbStatusFilter.Name = "cmbStatusFilter";
            this.cmbStatusFilter.TabIndex = 3;

            //
            // btnRefresh
            //
            this.btnRefresh.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.btnRefresh.ButtonStyle = ButtonStyle.Alternate;
            this.btnRefresh.Height = 38;
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Values.Text = "Refresh";
            this.btnRefresh.TabIndex = 4;

            //
            // Add search controls
            //
            this.panelSearch.Controls.Add(this.lblSearch, 0, 0);
            this.panelSearch.Controls.Add(this.txtSearch, 1, 0);
            this.panelSearch.Controls.Add(this.cmbRoleFilter, 2, 0);
            this.panelSearch.Controls.Add(this.cmbStatusFilter, 3, 0);
            this.panelSearch.Controls.Add(this.btnRefresh, 4, 0);

            //
            // dgvUsers
            //
            this.dgvUsers.AllowUserToAddRows = false;
            this.dgvUsers.AllowUserToDeleteRows = false;
            this.dgvUsers.AllowUserToResizeRows = false;
            this.dgvUsers.AllowUserToResizeColumns = false;

            this.dgvUsers.AutoGenerateColumns = false;
            this.dgvUsers.AutoGenerateKryptonColumns = false;

            this.dgvUsers.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            this.dgvUsers.BorderStyle = BorderStyle.None;
            this.dgvUsers.Dock = DockStyle.Fill;
            this.dgvUsers.MultiSelect = false;
            this.dgvUsers.ReadOnly = true;
            this.dgvUsers.RowHeadersVisible = false;

            this.dgvUsers.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            this.dgvUsers.RowTemplate.Height = 40;
            this.dgvUsers.ColumnHeadersHeight = 40;

            this.dgvUsers.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode
                    .DisableResizing;

            this.dgvUsers.Margin = new Padding(3, 8, 3, 3);
            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.TabIndex = 6;

            this.dgvUsers.Columns.AddRange(
                new DataGridViewColumn[]
                {
                    this.colUserId,
                    this.colFullName,
                    this.colUsername,
                    this.colRole,
                    this.colMaxApprovalAmount,
                    this.colIsActive
                });

            //
            // colUserId
            //
            this.colUserId.Name = "UserId";
            this.colUserId.HeaderText = "User ID";
            this.colUserId.DataPropertyName = "UserId";
            this.colUserId.FillWeight = 10F;
            this.colUserId.MinimumWidth = 65;
            this.colUserId.ReadOnly = true;

            this.colUserId.SortMode =
                DataGridViewColumnSortMode.NotSortable;

            //
            // colFullName
            //
            this.colFullName.Name = "FullName";
            this.colFullName.HeaderText = "Full name";
            this.colFullName.DataPropertyName = "FullName";
            this.colFullName.FillWeight = 24F;
            this.colFullName.MinimumWidth = 160;
            this.colFullName.ReadOnly = true;

            this.colFullName.SortMode =
                DataGridViewColumnSortMode.NotSortable;

            //
            // colUsername
            //
            this.colUsername.Name = "Username";
            this.colUsername.HeaderText = "Username";
            this.colUsername.DataPropertyName = "Username";
            this.colUsername.FillWeight = 18F;
            this.colUsername.MinimumWidth = 110;
            this.colUsername.ReadOnly = true;

            this.colUsername.SortMode =
                DataGridViewColumnSortMode.NotSortable;

            //
            // colRole
            //
            this.colRole.Name = "Role";
            this.colRole.HeaderText = "Role";
            this.colRole.FillWeight = 17F;
            this.colRole.MinimumWidth = 110;
            this.colRole.ReadOnly = true;

            this.colRole.DataPropertyName = "Role";

            this.colRole.SortMode =
                DataGridViewColumnSortMode.NotSortable;

            //
            // colMaxApprovalAmount
            //
            this.colMaxApprovalAmount.Name = "MaxApprovalAmount";

            this.colMaxApprovalAmount.HeaderText =
                "Approval limit";

            this.colMaxApprovalAmount.DataPropertyName =
                "MaxApprovalAmount";

            this.colMaxApprovalAmount.FillWeight = 19F;
            this.colMaxApprovalAmount.MinimumWidth = 130;
            this.colMaxApprovalAmount.ReadOnly = true;

            this.colMaxApprovalAmount.DefaultCellStyle.Format =
                "\"₱\"#,##0.00";

            this.colMaxApprovalAmount.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            this.colMaxApprovalAmount.DefaultCellStyle.NullValue =
                "—";

            this.colMaxApprovalAmount.SortMode =
                DataGridViewColumnSortMode.NotSortable;

            //
            // colIsActive
            //
            this.colIsActive.Name = "IsActive";
            this.colIsActive.HeaderText = "Status";
            this.colIsActive.DataPropertyName = "IsActive";
            this.colIsActive.FillWeight = 12F;
            this.colIsActive.MinimumWidth = 90;
            this.colIsActive.ReadOnly = true;

            // Format Boolean values as Active / Inactive
            // in the grid's CellFormatting event.

            this.colIsActive.SortMode =
                DataGridViewColumnSortMode.NotSortable;

            //
            // lblRecordCount
            //
            this.lblRecordCount.Anchor = AnchorStyles.Left;
            this.lblRecordCount.LabelStyle = LabelStyle.Custom2;
            this.lblRecordCount.Name = "lblRecordCount";
            this.lblRecordCount.Values.Text = "0 user(s) shown";

            //
            // tableActions
            //
            this.tableActions.ColumnCount = 3;

            this.tableActions.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.tableActions.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 150F));

            this.tableActions.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 180F));

            this.tableActions.RowCount = 1;

            this.tableActions.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableActions.Dock = DockStyle.Fill;
            this.tableActions.Margin = new Padding(0);
            this.tableActions.Name = "tableActions";

            //
            // lblSelectedUser
            //
            this.lblSelectedUser.Anchor = AnchorStyles.Left;
            this.lblSelectedUser.LabelStyle = LabelStyle.Custom2;
            this.lblSelectedUser.Name = "lblSelectedUser";

            this.lblSelectedUser.Values.Text =
                "Select a user to manage their account.";

            //
            // btnClear
            //
            this.btnClear.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.btnClear.ButtonStyle = ButtonStyle.Alternate;
            this.btnClear.Height = 38;
            this.btnClear.Name = "btnClear";
            this.btnClear.Values.Text = "Clear Selection";
            this.btnClear.Enabled = false;
            this.btnClear.TabIndex = 7;

            //
            // btnUpdate
            //
            this.btnUpdate.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.btnUpdate.ButtonStyle = ButtonStyle.Standalone;
            this.btnUpdate.Height = 38;
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Values.Text = "Manage User";
            this.btnUpdate.Enabled = false;
            this.btnUpdate.TabIndex = 8;

            //
            // Add footer controls
            //
            this.tableActions.Controls.Add(this.lblSelectedUser, 0, 0);
            this.tableActions.Controls.Add(this.btnClear, 1, 0);
            this.tableActions.Controls.Add(this.btnUpdate, 2, 0);

            //
            // UserForm
            //
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;

            this.BackColor = ThemeColors.Background;
            this.ClientSize = new Size(1148, 749);
            this.Font = new Font("Segoe UI", 9.75F);

            this.FormBorderStyle = FormBorderStyle.None;

            this.Controls.Add(this.panelBackground);

            this.Name = "NewUserForm";
            this.Text = "User Management";

            ((ISupportInitialize)this.cmbRoleFilter).EndInit();
            ((ISupportInitialize)this.cmbStatusFilter).EndInit();
            ((ISupportInitialize)this.dgvUsers).EndInit();

            this.cardTotalUsers.ResumeLayout(false);
            this.cardTotalUsers.PerformLayout();

            this.cardActiveUsers.ResumeLayout(false);
            this.cardActiveUsers.PerformLayout();

            this.cardInactiveUsers.ResumeLayout(false);
            this.cardInactiveUsers.PerformLayout();

            this.tableHeader.ResumeLayout(false);
            this.tableHeader.PerformLayout();

            this.tableSummary.ResumeLayout(false);

            this.panelSearch.ResumeLayout(false);
            this.panelSearch.PerformLayout();

            this.tableActions.ResumeLayout(false);
            this.tableActions.PerformLayout();

            this.tableRecords.ResumeLayout(false);
            this.tableRecords.PerformLayout();

            this.panelRecords.ResumeLayout(false);
            this.tableMain.ResumeLayout(false);
            this.panelBackground.ResumeLayout(false);

            this.ResumeLayout(false);
        }

        #endregion

        private KryptonPanel panelBackground;
        private TableLayoutPanel tableMain;

        // Header
        private TableLayoutPanel tableHeader;
        private KryptonLabel lblDescription;
        private KryptonButton btnAdd;

        // Summary cards
        private TableLayoutPanel tableSummary;

        private KryptonPanel cardTotalUsers;
        private KryptonPanel cardActiveUsers;
        private KryptonPanel cardInactiveUsers;

        private KryptonLabel lblTotalUsersTitle;
        private KryptonLabel lblActiveUsersTitle;
        private KryptonLabel lblInactiveUsersTitle;

        private KryptonLabel lblTotalUsersCount;
        private KryptonLabel lblActiveUsersCount;
        private KryptonLabel lblInactiveUsersCount;

        // Records
        private KryptonPanel panelRecords;
        private TableLayoutPanel tableRecords;

        // Search and filters
        private TableLayoutPanel panelSearch;
        private KryptonLabel lblSearch;
        private AppTextBox txtSearch;

        private AppComboBox cmbRoleFilter;
        private AppComboBox cmbStatusFilter;

        private KryptonButton btnRefresh;

        // User records
        private KryptonDataGridView dgvUsers;

        private KryptonDataGridViewTextBoxColumn colUserId;
        private KryptonDataGridViewTextBoxColumn colFullName;
        private KryptonDataGridViewTextBoxColumn colUsername;
        private KryptonDataGridViewTextBoxColumn colRole;
        private KryptonDataGridViewTextBoxColumn colMaxApprovalAmount;
        private KryptonDataGridViewTextBoxColumn colIsActive;

        private KryptonLabel lblRecordCount;

        // Footer actions
        private TableLayoutPanel tableActions;
        private KryptonLabel lblSelectedUser;

        private KryptonButton btnClear;
        private KryptonButton btnUpdate;
    }
}

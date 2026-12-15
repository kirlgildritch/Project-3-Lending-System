
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;
using LendingSystem.Controls;
using LendingSystem.Theme;

namespace LendingSystem.Forms.Administration
{
    partial class AuditLogForm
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
            this.panelBackground = new Panel();
            this.tableMain = new TableLayoutPanel();

            // Header
            this.tableHeader = new TableLayoutPanel();
            this.lblDescription = new KryptonLabel();
            this.btnRefresh = new KryptonButton();

            // Summary cards
            this.tableSummary = new TableLayoutPanel();

            this.cardActivities = new Panel();
            this.cardActiveUsers = new Panel();
            this.cardFailedLogins = new Panel();

            this.lblActivitiesTitle = new KryptonLabel();
            this.lblActiveUsersTitle = new KryptonLabel();
            this.lblFailedLoginsTitle = new KryptonLabel();

            this.lblActivitiesToday = new KryptonLabel();
            this.lblActiveUsersToday = new KryptonLabel();
            this.lblFailedLoginsToday = new KryptonLabel();

            // Activity records
            this.panelRecords = new Panel();
            this.tableRecords = new TableLayoutPanel();
            this.lblRecordsTitle = new KryptonLabel();

            // Search filters
            this.tableSearchFilters = new TableLayoutPanel();
            this.lblSearch = new KryptonLabel();
            this.txtSearch = new AppTextBox();
            this.cmbUser = new AppComboBox();
            this.cmbAction = new AppComboBox();
            this.cmbModule = new AppComboBox();

            // Date filters
            this.tableDateFilters = new TableLayoutPanel();

            this.lblFromDate = new KryptonLabel();
            this.dtpFromDate = new LendingSystem.Controls.AppDateTimePicker();

            this.lblToDate = new KryptonLabel();
            this.dtpToDate = new LendingSystem.Controls.AppDateTimePicker();

            this.btnApplyFilters = new KryptonButton();
            this.btnClearFilters = new KryptonButton();

            // DataGridView
            this.dgvAuditLogs = new KryptonDataGridView();

            this.colAuditLogId =
                new KryptonDataGridViewTextBoxColumn();

            this.colDateTime =
                new KryptonDataGridViewTextBoxColumn();

            this.colUsername =
                new KryptonDataGridViewTextBoxColumn();

            this.colAction =
                new KryptonDataGridViewTextBoxColumn();

            this.colModule =
                new KryptonDataGridViewTextBoxColumn();

            this.colResult =
                new KryptonDataGridViewTextBoxColumn();

            // Pagination
            this.tablePagination = new TableLayoutPanel();

            this.lblRecordCount = new KryptonLabel();
            this.btnPreviousPage = new KryptonButton();
            this.lblPageNumber = new KryptonLabel();
            this.btnNextPage = new KryptonButton();

            // Footer
            this.tableActions = new TableLayoutPanel();

            this.lblSelectedRecord = new KryptonLabel();
            this.btnExport = new KryptonButton();
            this.btnViewDetails = new KryptonButton();

            this.lblReadOnlyNotice = new KryptonLabel();

            ((ISupportInitialize)this.cmbUser).BeginInit();
            ((ISupportInitialize)this.cmbAction).BeginInit();
            ((ISupportInitialize)this.cmbModule).BeginInit();
            ((ISupportInitialize)this.dgvAuditLogs).BeginInit();

            this.panelBackground.SuspendLayout();
            this.tableMain.SuspendLayout();
            this.tableHeader.SuspendLayout();

            this.tableSummary.SuspendLayout();
            this.cardActivities.SuspendLayout();
            this.cardActiveUsers.SuspendLayout();
            this.cardFailedLogins.SuspendLayout();

            this.panelRecords.SuspendLayout();
            this.tableRecords.SuspendLayout();
            this.tableSearchFilters.SuspendLayout();
            this.tableDateFilters.SuspendLayout();
            this.tablePagination.SuspendLayout();
            this.tableActions.SuspendLayout();

            this.SuspendLayout();

            //
            // panelBackground
            //
            this.panelBackground.BackColor = ThemeColors.Background;
            this.panelBackground.Dock = DockStyle.Fill;
            this.panelBackground.Padding = new Padding(24);
            this.panelBackground.Name = "panelBackground";

            this.panelBackground.Controls.Add(this.tableMain);

            //
            // tableMain
            //
            this.tableMain.ColumnCount = 1;

            this.tableMain.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.tableMain.RowCount = 4;

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 48F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 112F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 32F));

            this.tableMain.Dock = DockStyle.Fill;
            this.tableMain.Margin = new Padding(0);
            this.tableMain.Name = "tableMain";

            this.tableMain.Controls.Add(this.tableHeader, 0, 0);
            this.tableMain.Controls.Add(this.tableSummary, 0, 1);
            this.tableMain.Controls.Add(this.panelRecords, 0, 2);
            this.tableMain.Controls.Add(this.lblReadOnlyNotice, 0, 3);

            //
            // tableHeader
            //
            this.tableHeader.ColumnCount = 2;

            this.tableHeader.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.tableHeader.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 120F));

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
                "Monitor user activities and system changes.";

            //
            // btnRefresh
            //
            this.btnRefresh.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.btnRefresh.ButtonStyle = ButtonStyle.Alternate;
            this.btnRefresh.Height = 38;
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Values.Text = "Refresh";
            this.btnRefresh.TabIndex = 0;
            this.tableHeader.Controls.Add(this.lblDescription, 0, 0);
            this.tableHeader.Controls.Add(this.btnRefresh, 1, 0);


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
            this.tableSummary.Margin = new Padding(0, 0, 0, 12);
            this.tableSummary.Name = "tableSummary";

            //
            // cardActivities
            //
            this.cardActivities.BackColor = ThemeColors.Surface;
            this.cardActivities.Dock = DockStyle.Fill;
            this.cardActivities.Margin = new Padding(0, 0, 8, 0);
            this.cardActivities.Name = "cardActivities";

            this.lblActivitiesTitle.LabelStyle = LabelStyle.Custom2;
            this.lblActivitiesTitle.Location = new Point(16, 14);
            this.lblActivitiesTitle.Name = "lblActivitiesTitle";
            this.lblActivitiesTitle.Values.Text = "Activities today";

            this.lblActivitiesToday.LabelStyle = LabelStyle.BoldPanel;
            this.lblActivitiesToday.Location = new Point(16, 42);

            this.lblActivitiesToday.StateCommon.ShortText.Color1 =
                ThemeColors.Primary;

            this.lblActivitiesToday.Name = "lblActivitiesToday";
            this.lblActivitiesToday.Values.Text = "—";

            this.cardActivities.Controls.Add(this.lblActivitiesTitle);
            this.cardActivities.Controls.Add(this.lblActivitiesToday);

            //
            // cardActiveUsers
            //
            this.cardActiveUsers.BackColor = ThemeColors.Surface;
            this.cardActiveUsers.Dock = DockStyle.Fill;
            this.cardActiveUsers.Margin = new Padding(4, 0, 4, 0);
            this.cardActiveUsers.Name = "cardActiveUsers";

            this.lblActiveUsersTitle.LabelStyle = LabelStyle.Custom2;
            this.lblActiveUsersTitle.Location = new Point(16, 14);
            this.lblActiveUsersTitle.Name = "lblActiveUsersTitle";
            this.lblActiveUsersTitle.Values.Text = "Users active today";

            this.lblActiveUsersToday.LabelStyle = LabelStyle.BoldPanel;
            this.lblActiveUsersToday.Location = new Point(16, 42);
            this.lblActiveUsersToday.Name = "lblActiveUsersToday";
            this.lblActiveUsersToday.Values.Text = "—";

            this.cardActiveUsers.Controls.Add(this.lblActiveUsersTitle);
            this.cardActiveUsers.Controls.Add(this.lblActiveUsersToday);

            //
            // cardFailedLogins
            //
            this.cardFailedLogins.BackColor = ThemeColors.Surface;
            this.cardFailedLogins.Dock = DockStyle.Fill;
            this.cardFailedLogins.Margin = new Padding(8, 0, 0, 0);
            this.cardFailedLogins.Name = "cardFailedLogins";

            this.lblFailedLoginsTitle.LabelStyle = LabelStyle.Custom2;
            this.lblFailedLoginsTitle.Location = new Point(16, 14);
            this.lblFailedLoginsTitle.Name = "lblFailedLoginsTitle";
            this.lblFailedLoginsTitle.Values.Text = "Failed logins today";

            this.lblFailedLoginsToday.LabelStyle = LabelStyle.BoldPanel;
            this.lblFailedLoginsToday.Location = new Point(16, 42);

            this.lblFailedLoginsToday.StateCommon.ShortText.Color1 =
                ThemeColors.Danger;

            this.lblFailedLoginsToday.Name = "lblFailedLoginsToday";
            this.lblFailedLoginsToday.Values.Text = "—";

            this.cardFailedLogins.Controls.Add(this.lblFailedLoginsTitle);
            this.cardFailedLogins.Controls.Add(this.lblFailedLoginsToday);

            this.tableSummary.Controls.Add(this.cardActivities, 0, 0);
            this.tableSummary.Controls.Add(this.cardActiveUsers, 1, 0);
            this.tableSummary.Controls.Add(this.cardFailedLogins, 2, 0);

            //
            // panelRecords
            //
            this.panelRecords.BackColor = ThemeColors.Surface;
            this.panelRecords.Dock = DockStyle.Fill;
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

            this.tableRecords.RowCount = 6;

            this.tableRecords.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 34F));

            this.tableRecords.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 46F));

            this.tableRecords.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 48F));

            this.tableRecords.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableRecords.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 38F));

            this.tableRecords.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 50F));

            this.tableRecords.Dock = DockStyle.Fill;
            this.tableRecords.Margin = new Padding(0);
            this.tableRecords.Name = "tableRecords";

            this.tableRecords.Controls.Add(this.lblRecordsTitle, 0, 0);
            this.tableRecords.Controls.Add(this.tableSearchFilters, 0, 1);
            this.tableRecords.Controls.Add(this.tableDateFilters, 0, 2);
            this.tableRecords.Controls.Add(this.dgvAuditLogs, 0, 3);
            this.tableRecords.Controls.Add(this.tablePagination, 0, 4);
            this.tableRecords.Controls.Add(this.tableActions, 0, 5);

            //
            // lblRecordsTitle
            //
            this.lblRecordsTitle.Anchor = AnchorStyles.Left;
            this.lblRecordsTitle.LabelStyle = LabelStyle.Custom1;
            this.lblRecordsTitle.Name = "lblRecordsTitle";
            this.lblRecordsTitle.Values.Text = "Activity records";

            //
            // tableSearchFilters
            //
            this.tableSearchFilters.ColumnCount = 5;

            this.tableSearchFilters.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 60F));

            this.tableSearchFilters.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.tableSearchFilters.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 140F));

            this.tableSearchFilters.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 140F));

            this.tableSearchFilters.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 150F));

            this.tableSearchFilters.RowCount = 1;

            this.tableSearchFilters.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableSearchFilters.Dock = DockStyle.Fill;
            this.tableSearchFilters.Margin = new Padding(0);
            this.tableSearchFilters.Name = "tableSearchFilters";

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
            this.txtSearch.CueHint.CueHintText = "Search by audit ID, record ID, user, action, or module...";
            this.txtSearch.CueHint.Padding = new Padding(0);
            this.txtSearch.CueHint.TextH = PaletteRelativeAlign.Near;
            this.txtSearch.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.txtSearch.InputControlStyle =
                InputControlStyle.Custom1;

            this.txtSearch.Margin = new Padding(3, 3, 10, 3);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.MaxLength = 150;
            this.txtSearch.TabIndex = 1;

            //
            // cmbUser
            //
            this.cmbUser.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.cmbUser.InputControlStyle =
                InputControlStyle.Custom1;

            this.cmbUser.DropDownStyle =
                ComboBoxStyle.DropDownList;

            this.cmbUser.Items.Add("All Users");
            this.cmbUser.SelectedIndex = 0;
            this.cmbUser.Name = "cmbUser";
            this.cmbUser.TabIndex = 2;

            //
            // cmbAction
            //
            this.cmbAction.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.cmbAction.InputControlStyle =
                InputControlStyle.Custom1;

            this.cmbAction.DropDownStyle =
                ComboBoxStyle.DropDownList;

            this.cmbAction.Items.Add("All Actions");
            this.cmbAction.SelectedIndex = 0;
            this.cmbAction.Name = "cmbAction";
            this.cmbAction.TabIndex = 3;

            //
            // cmbModule
            //
            this.cmbModule.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.cmbModule.InputControlStyle =
                InputControlStyle.Custom1;

            this.cmbModule.DropDownStyle =
                ComboBoxStyle.DropDownList;

            this.cmbModule.Items.Add("All Modules");
            this.cmbModule.SelectedIndex = 0;
            this.cmbModule.Name = "cmbModule";
            this.cmbModule.TabIndex = 4;

            this.tableSearchFilters.Controls.Add(this.lblSearch, 0, 0);
            this.tableSearchFilters.Controls.Add(this.txtSearch, 1, 0);
            this.tableSearchFilters.Controls.Add(this.cmbUser, 2, 0);
            this.tableSearchFilters.Controls.Add(this.cmbAction, 3, 0);
            this.tableSearchFilters.Controls.Add(this.cmbModule, 4, 0);

            //
            // tableDateFilters
            //
            this.tableDateFilters.ColumnCount = 7;

            this.tableDateFilters.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 75F));

            this.tableDateFilters.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 150F));

            this.tableDateFilters.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 65F));

            this.tableDateFilters.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 150F));

            this.tableDateFilters.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.tableDateFilters.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 125F));

            this.tableDateFilters.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 110F));

            this.tableDateFilters.RowCount = 1;

            this.tableDateFilters.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableDateFilters.Dock = DockStyle.Fill;
            this.tableDateFilters.Margin = new Padding(0);
            this.tableDateFilters.Name = "tableDateFilters";

            //
            // lblFromDate
            //
            this.lblFromDate.Anchor = AnchorStyles.Left;
            this.lblFromDate.LabelStyle = LabelStyle.NormalPanel;
            this.lblFromDate.Name = "lblFromDate";
            this.lblFromDate.Values.Text = "From date";

            //
            // dtpFromDate
            //
            this.dtpFromDate.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.dtpFromDate.Format = DateTimePickerFormat.Custom;
            this.dtpFromDate.CustomFormat = "MMM dd, yyyy";
            this.dtpFromDate.Name = "dtpFromDate";
            this.dtpFromDate.TabIndex = 5;

            //
            // lblToDate
            //
            this.lblToDate.Anchor = AnchorStyles.Left;
            this.lblToDate.LabelStyle = LabelStyle.NormalPanel;
            this.lblToDate.Name = "lblToDate";
            this.lblToDate.Values.Text = "To date";

            //
            // dtpToDate
            //
            this.dtpToDate.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.dtpToDate.Format = DateTimePickerFormat.Custom;
            this.dtpToDate.CustomFormat = "MMM dd, yyyy";
            this.dtpToDate.Name = "dtpToDate";
            this.dtpToDate.TabIndex = 6;

            //
            // btnApplyFilters
            //
            this.btnApplyFilters.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.btnApplyFilters.ButtonStyle = ButtonStyle.Standalone;
            this.btnApplyFilters.Height = 36;
            this.btnApplyFilters.Name = "btnApplyFilters";
            this.btnApplyFilters.Values.Text = "Apply Filters";
            this.btnApplyFilters.TabIndex = 7;

            //
            // btnClearFilters
            //
            this.btnClearFilters.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.btnClearFilters.ButtonStyle = ButtonStyle.Alternate;
            this.btnClearFilters.Height = 36;
            this.btnClearFilters.Name = "btnClearFilters";
            this.btnClearFilters.Values.Text = "Clear Filters";
            this.btnClearFilters.TabIndex = 8;

            this.tableDateFilters.Controls.Add(this.lblFromDate, 0, 0);
            this.tableDateFilters.Controls.Add(this.dtpFromDate, 1, 0);
            this.tableDateFilters.Controls.Add(this.lblToDate, 2, 0);
            this.tableDateFilters.Controls.Add(this.dtpToDate, 3, 0);
            this.tableDateFilters.Controls.Add(this.btnApplyFilters, 5, 0);
            this.tableDateFilters.Controls.Add(this.btnClearFilters, 6, 0);

            //
            // dgvAuditLogs
            //
            this.dgvAuditLogs.AllowUserToAddRows = false;
            this.dgvAuditLogs.AllowUserToDeleteRows = false;
            this.dgvAuditLogs.AllowUserToResizeRows = false;

            this.dgvAuditLogs.AutoGenerateColumns = false;

            this.dgvAuditLogs.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            this.dgvAuditLogs.BorderStyle = BorderStyle.None;
            this.dgvAuditLogs.Dock = DockStyle.Fill;
            this.dgvAuditLogs.MultiSelect = false;
            this.dgvAuditLogs.ReadOnly = true;
            this.dgvAuditLogs.RowHeadersVisible = false;

            this.dgvAuditLogs.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            this.dgvAuditLogs.RowTemplate.Height = 36;
            this.dgvAuditLogs.ColumnHeadersHeight = 38;

            this.dgvAuditLogs.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            this.dgvAuditLogs.Margin = new Padding(3, 6, 3, 3);
            this.dgvAuditLogs.Name = "dgvAuditLogs";
            this.dgvAuditLogs.TabIndex = 9;

            //
            // colAuditLogId
            //
            this.colAuditLogId.Name = "AuditLogId";
            this.colAuditLogId.HeaderText = "Log ID";
            this.colAuditLogId.Visible = false;
            this.colAuditLogId.ReadOnly = true;

            //
            // colDateTime
            //
            this.colDateTime.Name = "DateTime";
            this.colDateTime.HeaderText = "Date and time";
            this.colDateTime.MinimumWidth = 155;
            this.colDateTime.FillWeight = 25F;
            this.colDateTime.ReadOnly = true;

            this.colDateTime.DefaultCellStyle.Format =
                "MMM dd, yyyy hh:mm tt";

            this.colDateTime.SortMode =
                DataGridViewColumnSortMode.NotSortable;

            //
            // colUsername
            //
            this.colUsername.Name = "Username";
            this.colUsername.HeaderText = "User";
            this.colUsername.MinimumWidth = 115;
            this.colUsername.FillWeight = 21F;
            this.colUsername.ReadOnly = true;

            this.colUsername.SortMode =
                DataGridViewColumnSortMode.NotSortable;

            //
            // colAction
            //
            this.colAction.Name = "Action";
            this.colAction.HeaderText = "Action";
            this.colAction.MinimumWidth = 110;
            this.colAction.FillWeight = 20F;
            this.colAction.ReadOnly = true;

            this.colAction.SortMode =
                DataGridViewColumnSortMode.NotSortable;

            //
            // colModule
            //
            this.colModule.Name = "Module";
            this.colModule.HeaderText = "Module";
            this.colModule.MinimumWidth = 125;
            this.colModule.FillWeight = 22F;
            this.colModule.ReadOnly = true;

            this.colModule.SortMode =
                DataGridViewColumnSortMode.NotSortable;

            //
            // colResult
            //
            this.colResult.Name = "Result";
            this.colResult.HeaderText = "Result";
            this.colResult.MinimumWidth = 85;
            this.colResult.FillWeight = 12F;
            this.colResult.ReadOnly = true;

            this.colResult.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            this.colResult.SortMode =
                DataGridViewColumnSortMode.NotSortable;

            //
            // Add DataGridView columns
            //
            this.dgvAuditLogs.Columns.AddRange(
                new DataGridViewColumn[]
                {
                    this.colAuditLogId,
                    this.colDateTime,
                    this.colUsername,
                    this.colAction,
                    this.colModule,
                    this.colResult
                });

            //
            // tablePagination
            //
            this.tablePagination.ColumnCount = 4;

            this.tablePagination.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.tablePagination.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 90F));

            this.tablePagination.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 110F));

            this.tablePagination.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 90F));

            this.tablePagination.RowCount = 1;

            this.tablePagination.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tablePagination.Dock = DockStyle.Fill;
            this.tablePagination.Margin = new Padding(0);
            this.tablePagination.Name = "tablePagination";

            //
            // lblRecordCount
            //
            this.lblRecordCount.Anchor = AnchorStyles.Left;
            this.lblRecordCount.LabelStyle = LabelStyle.Custom2;
            this.lblRecordCount.Name = "lblRecordCount";
            this.lblRecordCount.Values.Text = "Records not loaded.";

            //
            // btnPreviousPage
            //
            this.btnPreviousPage.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.btnPreviousPage.ButtonStyle = ButtonStyle.Alternate;
            this.btnPreviousPage.Height = 30;
            this.btnPreviousPage.Name = "btnPreviousPage";
            this.btnPreviousPage.Values.Text = "Previous";
            this.btnPreviousPage.Enabled = false;
            this.btnPreviousPage.TabIndex = 10;

            //
            // lblPageNumber
            //
            this.lblPageNumber.Anchor = AnchorStyles.None;
            this.lblPageNumber.LabelStyle = LabelStyle.Custom2;
            this.lblPageNumber.Name = "lblPageNumber";
            this.lblPageNumber.Values.Text = "Page —";

            //
            // btnNextPage
            //
            this.btnNextPage.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.btnNextPage.ButtonStyle = ButtonStyle.Alternate;
            this.btnNextPage.Height = 30;
            this.btnNextPage.Name = "btnNextPage";
            this.btnNextPage.Values.Text = "Next";
            this.btnNextPage.Enabled = false;
            this.btnNextPage.TabIndex = 11;

            this.tablePagination.Controls.Add(this.lblRecordCount, 0, 0);
            this.tablePagination.Controls.Add(this.btnPreviousPage, 1, 0);
            this.tablePagination.Controls.Add(this.lblPageNumber, 2, 0);
            this.tablePagination.Controls.Add(this.btnNextPage, 3, 0);

            //
            // tableActions
            //
            this.tableActions.ColumnCount = 3;

            this.tableActions.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.tableActions.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 120F));

            this.tableActions.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 155F));

            this.tableActions.RowCount = 1;

            this.tableActions.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableActions.Dock = DockStyle.Fill;
            this.tableActions.Margin = new Padding(0);
            this.tableActions.Name = "tableActions";

            //
            // lblSelectedRecord
            //
            this.lblSelectedRecord.Anchor = AnchorStyles.Left;
            this.lblSelectedRecord.LabelStyle = LabelStyle.Custom2;
            this.lblSelectedRecord.Name = "lblSelectedRecord";

            this.lblSelectedRecord.Values.Text =
                "Select an activity to view details.";

            //
            // btnExport
            //
            this.btnExport.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.btnExport.ButtonStyle = ButtonStyle.Alternate;
            this.btnExport.Height = 38;
            this.btnExport.Name = "btnExport";
            this.btnExport.Values.Text = "Export";
            this.btnExport.Enabled = false;
            this.btnExport.TabIndex = 12;

            //
            // btnViewDetails
            //
            this.btnViewDetails.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.btnViewDetails.ButtonStyle = ButtonStyle.Standalone;
            this.btnViewDetails.Height = 38;
            this.btnViewDetails.Name = "btnViewDetails";
            this.btnViewDetails.Values.Text = "View Details";
            this.btnViewDetails.Enabled = false;
            this.btnViewDetails.TabIndex = 13;

            this.tableActions.Controls.Add(this.lblSelectedRecord, 0, 0);
            this.tableActions.Controls.Add(this.btnExport, 1, 0);
            this.tableActions.Controls.Add(this.btnViewDetails, 2, 0);

            //
            // lblReadOnlyNotice
            //
            this.lblReadOnlyNotice.Anchor = AnchorStyles.Left;
            this.lblReadOnlyNotice.LabelStyle = LabelStyle.Custom2;

            this.lblReadOnlyNotice.StateCommon.ShortText.Color1 =
                ThemeColors.TextSecondary;

            this.lblReadOnlyNotice.Name = "lblReadOnlyNotice";

            this.lblReadOnlyNotice.Values.Text =
                "Audit records are read-only and cannot be edited here.";

            //
            // AuditLogForm
            //
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;

            this.BackColor = ThemeColors.Background;
            this.ClientSize = new Size(1148, 749);
            this.Font = new Font("Segoe UI", 9.75F);

            this.FormBorderStyle = FormBorderStyle.None;

            this.Controls.Add(this.panelBackground);

            this.Name = "AuditLogForm";
            this.Text = "Audit Logs";

            ((ISupportInitialize)this.cmbUser).EndInit();
            ((ISupportInitialize)this.cmbAction).EndInit();
            ((ISupportInitialize)this.cmbModule).EndInit();
            ((ISupportInitialize)this.dgvAuditLogs).EndInit();

            this.tableHeader.ResumeLayout(false);
            this.tableHeader.PerformLayout();

            this.cardActivities.ResumeLayout(false);
            this.cardActivities.PerformLayout();

            this.cardActiveUsers.ResumeLayout(false);
            this.cardActiveUsers.PerformLayout();

            this.cardFailedLogins.ResumeLayout(false);
            this.cardFailedLogins.PerformLayout();

            this.tableSummary.ResumeLayout(false);

            this.tableSearchFilters.ResumeLayout(false);
            this.tableSearchFilters.PerformLayout();

            this.tableDateFilters.ResumeLayout(false);
            this.tableDateFilters.PerformLayout();

            this.tablePagination.ResumeLayout(false);
            this.tablePagination.PerformLayout();

            this.tableActions.ResumeLayout(false);
            this.tableActions.PerformLayout();

            this.tableRecords.ResumeLayout(false);
            this.tableRecords.PerformLayout();

            this.panelRecords.ResumeLayout(false);
            this.tableMain.ResumeLayout(false);
            this.tableMain.PerformLayout();

            this.panelBackground.ResumeLayout(false);

            this.ResumeLayout(false);
        }

        #endregion

        private Panel panelBackground;
        private TableLayoutPanel tableMain;

        // Header
        private TableLayoutPanel tableHeader;
        private KryptonLabel lblDescription;
        private KryptonButton btnRefresh;

        // Summary cards
        private TableLayoutPanel tableSummary;

        private Panel cardActivities;
        private Panel cardActiveUsers;
        private Panel cardFailedLogins;

        private KryptonLabel lblActivitiesTitle;
        private KryptonLabel lblActiveUsersTitle;
        private KryptonLabel lblFailedLoginsTitle;

        private KryptonLabel lblActivitiesToday;
        private KryptonLabel lblActiveUsersToday;
        private KryptonLabel lblFailedLoginsToday;

        // Activity records
        private Panel panelRecords;
        private TableLayoutPanel tableRecords;
        private KryptonLabel lblRecordsTitle;

        // Search filters
        private TableLayoutPanel tableSearchFilters;
        private KryptonLabel lblSearch;
        private AppTextBox txtSearch;

        private AppComboBox cmbUser;
        private AppComboBox cmbAction;
        private AppComboBox cmbModule;

        // Date filters
        private TableLayoutPanel tableDateFilters;

        private KryptonLabel lblFromDate;
        private LendingSystem.Controls.AppDateTimePicker dtpFromDate;

        private KryptonLabel lblToDate;
        private LendingSystem.Controls.AppDateTimePicker dtpToDate;

        private KryptonButton btnApplyFilters;
        private KryptonButton btnClearFilters;

        // DataGridView
        private KryptonDataGridView dgvAuditLogs;

        private KryptonDataGridViewTextBoxColumn colAuditLogId;
        private KryptonDataGridViewTextBoxColumn colDateTime;
        private KryptonDataGridViewTextBoxColumn colUsername;
        private KryptonDataGridViewTextBoxColumn colAction;
        private KryptonDataGridViewTextBoxColumn colModule;
        private KryptonDataGridViewTextBoxColumn colResult;

        // Pagination
        private TableLayoutPanel tablePagination;

        private KryptonLabel lblRecordCount;
        private KryptonButton btnPreviousPage;
        private KryptonLabel lblPageNumber;
        private KryptonButton btnNextPage;

        // Footer
        private TableLayoutPanel tableActions;

        private KryptonLabel lblSelectedRecord;
        private KryptonButton btnExport;
        private KryptonButton btnViewDetails;

        private KryptonLabel lblReadOnlyNotice;
    }
}

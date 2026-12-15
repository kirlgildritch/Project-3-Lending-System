
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;
using LendingSystem.Controls;
using LendingSystem.Theme;

namespace LendingSystem.Forms.Administration
{
    partial class AuditLogDetailsForm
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
            this.panelBackground = new System.Windows.Forms.Panel();
            this.tableMain = new System.Windows.Forms.TableLayoutPanel();
            this.tableHeader = new System.Windows.Forms.TableLayoutPanel();
            this.lblTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblAuditLogId = new Krypton.Toolkit.KryptonLabel();
            this.tableInformation = new System.Windows.Forms.TableLayoutPanel();
            this.lblInformationTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblUserTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblUsername = new Krypton.Toolkit.KryptonLabel();
            this.lblRoleTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblRole = new Krypton.Toolkit.KryptonLabel();
            this.lblActionTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblAction = new Krypton.Toolkit.KryptonLabel();
            this.lblModuleTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblModule = new Krypton.Toolkit.KryptonLabel();
            this.lblDateTimeTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblDateTime = new Krypton.Toolkit.KryptonLabel();
            this.lblAffectedRecordTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblAffectedRecord = new Krypton.Toolkit.KryptonLabel();
            this.lblResultTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblResult = new Krypton.Toolkit.KryptonLabel();
            this.tableDescription = new System.Windows.Forms.TableLayoutPanel();
            this.lblDescriptionTitle = new Krypton.Toolkit.KryptonLabel();
            this.txtDescription = new LendingSystem.Controls.AppTextBox();
            this.tableChanges = new System.Windows.Forms.TableLayoutPanel();
            this.lblChangesTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblChangesDescription = new Krypton.Toolkit.KryptonLabel();
            this.dgvChanges = new Krypton.Toolkit.KryptonDataGridView();
            this.colFieldName = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.colOldValue = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.colNewValue = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.tableActions = new System.Windows.Forms.TableLayoutPanel();
            this.lblReadOnlyNotice = new Krypton.Toolkit.KryptonLabel();
            this.btnClose = new Krypton.Toolkit.KryptonButton();
            this.panelBackground.SuspendLayout();
            this.tableMain.SuspendLayout();
            this.tableHeader.SuspendLayout();
            this.tableInformation.SuspendLayout();
            this.tableDescription.SuspendLayout();
            this.tableChanges.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChanges)).BeginInit();
            this.tableActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelBackground
            // 
            this.panelBackground.AutoScroll = true;
            this.panelBackground.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(247)))), ((int)(((byte)(244)))));
            this.panelBackground.Controls.Add(this.tableMain);
            this.panelBackground.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBackground.Location = new System.Drawing.Point(0, 0);
            this.panelBackground.Name = "panelBackground";
            this.panelBackground.Padding = new System.Windows.Forms.Padding(24);
            this.panelBackground.Size = new System.Drawing.Size(740, 700);
            this.panelBackground.TabIndex = 0;
            // 
            // tableMain
            // 
            this.tableMain.ColumnCount = 1;
            this.tableMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableMain.Controls.Add(this.tableHeader, 0, 0);
            this.tableMain.Controls.Add(this.tableInformation, 0, 1);
            this.tableMain.Controls.Add(this.tableDescription, 0, 2);
            this.tableMain.Controls.Add(this.tableChanges, 0, 3);
            this.tableMain.Controls.Add(this.tableActions, 0, 4);
            this.tableMain.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableMain.Location = new System.Drawing.Point(24, 24);
            this.tableMain.Margin = new System.Windows.Forms.Padding(0);
            this.tableMain.Name = "tableMain";
            this.tableMain.RowCount = 5;
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 72F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 288F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 132F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 204F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.tableMain.Size = new System.Drawing.Size(675, 748);
            this.tableMain.TabIndex = 0;
            // 
            // tableHeader
            // 
            this.tableHeader.ColumnCount = 1;
            this.tableHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableHeader.Controls.Add(this.lblTitle, 0, 0);
            this.tableHeader.Controls.Add(this.lblAuditLogId, 0, 1);
            this.tableHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableHeader.Location = new System.Drawing.Point(0, 0);
            this.tableHeader.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.tableHeader.Name = "tableHeader";
            this.tableHeader.RowCount = 2;
            this.tableHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tableHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableHeader.Size = new System.Drawing.Size(675, 64);
            this.tableHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTitle.LabelStyle = Krypton.Toolkit.LabelStyle.TitlePanel;
            this.lblTitle.Location = new System.Drawing.Point(3, 6);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(144, 29);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Values.Text = "Activity Details";
            // 
            // lblAuditLogId
            // 
            this.lblAuditLogId.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblAuditLogId.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblAuditLogId.Location = new System.Drawing.Point(3, 45);
            this.lblAuditLogId.Name = "lblAuditLogId";
            this.lblAuditLogId.Size = new System.Drawing.Size(102, 20);
            this.lblAuditLogId.TabIndex = 1;
            this.lblAuditLogId.Values.Text = "Audit record #—";
            // 
            // tableInformation
            // 
            this.tableInformation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.tableInformation.ColumnCount = 2;
            this.tableInformation.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38F));
            this.tableInformation.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 62F));
            this.tableInformation.Controls.Add(this.lblInformationTitle, 0, 0);
            this.tableInformation.Controls.Add(this.lblUserTitle, 0, 1);
            this.tableInformation.Controls.Add(this.lblUsername, 1, 1);
            this.tableInformation.Controls.Add(this.lblRoleTitle, 0, 2);
            this.tableInformation.Controls.Add(this.lblRole, 1, 2);
            this.tableInformation.Controls.Add(this.lblActionTitle, 0, 3);
            this.tableInformation.Controls.Add(this.lblAction, 1, 3);
            this.tableInformation.Controls.Add(this.lblModuleTitle, 0, 4);
            this.tableInformation.Controls.Add(this.lblModule, 1, 4);
            this.tableInformation.Controls.Add(this.lblDateTimeTitle, 0, 5);
            this.tableInformation.Controls.Add(this.lblDateTime, 1, 5);
            this.tableInformation.Controls.Add(this.lblAffectedRecordTitle, 0, 6);
            this.tableInformation.Controls.Add(this.lblAffectedRecord, 1, 6);
            this.tableInformation.Controls.Add(this.lblResultTitle, 0, 7);
            this.tableInformation.Controls.Add(this.lblResult, 1, 7);
            this.tableInformation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableInformation.Location = new System.Drawing.Point(0, 72);
            this.tableInformation.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.tableInformation.Name = "tableInformation";
            this.tableInformation.Padding = new System.Windows.Forms.Padding(12);
            this.tableInformation.RowCount = 8;
            this.tableInformation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableInformation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.tableInformation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.tableInformation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.tableInformation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.tableInformation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.tableInformation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.tableInformation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableInformation.Size = new System.Drawing.Size(675, 276);
            this.tableInformation.TabIndex = 1;
            // 
            // lblInformationTitle
            // 
            this.tableInformation.SetColumnSpan(this.lblInformationTitle, 2);
            this.lblInformationTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInformationTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblInformationTitle.Location = new System.Drawing.Point(15, 15);
            this.lblInformationTitle.Name = "lblInformationTitle";
            this.lblInformationTitle.Size = new System.Drawing.Size(645, 26);
            this.lblInformationTitle.TabIndex = 0;
            this.lblInformationTitle.Values.Text = "Activity information";
            // 
            // lblUserTitle
            // 
            this.lblUserTitle.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblUserTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblUserTitle.Location = new System.Drawing.Point(15, 49);
            this.lblUserTitle.Name = "lblUserTitle";
            this.lblUserTitle.Size = new System.Drawing.Size(85, 20);
            this.lblUserTitle.TabIndex = 1;
            this.lblUserTitle.Values.Text = "Performed by";
            // 
            // lblUsername
            // 
            this.lblUsername.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblUsername.Location = new System.Drawing.Point(262, 49);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(23, 20);
            this.lblUsername.TabIndex = 2;
            this.lblUsername.Values.Text = "—";
            // 
            // lblRoleTitle
            // 
            this.lblRoleTitle.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblRoleTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblRoleTitle.Location = new System.Drawing.Point(15, 80);
            this.lblRoleTitle.Name = "lblRoleTitle";
            this.lblRoleTitle.Size = new System.Drawing.Size(35, 20);
            this.lblRoleTitle.TabIndex = 3;
            this.lblRoleTitle.Values.Text = "Role";
            // 
            // lblRole
            // 
            this.lblRole.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblRole.Location = new System.Drawing.Point(262, 80);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(23, 20);
            this.lblRole.TabIndex = 4;
            this.lblRole.Values.Text = "—";
            // 
            // lblActionTitle
            // 
            this.lblActionTitle.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblActionTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblActionTitle.Location = new System.Drawing.Point(15, 111);
            this.lblActionTitle.Name = "lblActionTitle";
            this.lblActionTitle.Size = new System.Drawing.Size(46, 20);
            this.lblActionTitle.TabIndex = 5;
            this.lblActionTitle.Values.Text = "Action";
            // 
            // lblAction
            // 
            this.lblAction.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblAction.Location = new System.Drawing.Point(262, 111);
            this.lblAction.Name = "lblAction";
            this.lblAction.Size = new System.Drawing.Size(23, 20);
            this.lblAction.TabIndex = 6;
            this.lblAction.Values.Text = "—";
            // 
            // lblModuleTitle
            // 
            this.lblModuleTitle.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblModuleTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblModuleTitle.Location = new System.Drawing.Point(15, 142);
            this.lblModuleTitle.Name = "lblModuleTitle";
            this.lblModuleTitle.Size = new System.Drawing.Size(53, 20);
            this.lblModuleTitle.TabIndex = 7;
            this.lblModuleTitle.Values.Text = "Module";
            // 
            // lblModule
            // 
            this.lblModule.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblModule.Location = new System.Drawing.Point(262, 142);
            this.lblModule.Name = "lblModule";
            this.lblModule.Size = new System.Drawing.Size(23, 20);
            this.lblModule.TabIndex = 8;
            this.lblModule.Values.Text = "—";
            // 
            // lblDateTimeTitle
            // 
            this.lblDateTimeTitle.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblDateTimeTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblDateTimeTitle.Location = new System.Drawing.Point(15, 173);
            this.lblDateTimeTitle.Name = "lblDateTimeTitle";
            this.lblDateTimeTitle.Size = new System.Drawing.Size(88, 20);
            this.lblDateTimeTitle.TabIndex = 9;
            this.lblDateTimeTitle.Values.Text = "Date and time";
            // 
            // lblDateTime
            // 
            this.lblDateTime.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblDateTime.Location = new System.Drawing.Point(262, 173);
            this.lblDateTime.Name = "lblDateTime";
            this.lblDateTime.Size = new System.Drawing.Size(23, 20);
            this.lblDateTime.TabIndex = 10;
            this.lblDateTime.Values.Text = "—";
            // 
            // lblAffectedRecordTitle
            // 
            this.lblAffectedRecordTitle.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblAffectedRecordTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblAffectedRecordTitle.Location = new System.Drawing.Point(15, 204);
            this.lblAffectedRecordTitle.Name = "lblAffectedRecordTitle";
            this.lblAffectedRecordTitle.Size = new System.Drawing.Size(95, 20);
            this.lblAffectedRecordTitle.TabIndex = 11;
            this.lblAffectedRecordTitle.Values.Text = "Affected record";
            // 
            // lblAffectedRecord
            // 
            this.lblAffectedRecord.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblAffectedRecord.Location = new System.Drawing.Point(262, 204);
            this.lblAffectedRecord.Name = "lblAffectedRecord";
            this.lblAffectedRecord.Size = new System.Drawing.Size(23, 20);
            this.lblAffectedRecord.TabIndex = 12;
            this.lblAffectedRecord.Values.Text = "—";
            // 
            // lblResultTitle
            // 
            this.lblResultTitle.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblResultTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblResultTitle.Location = new System.Drawing.Point(15, 237);
            this.lblResultTitle.Name = "lblResultTitle";
            this.lblResultTitle.Size = new System.Drawing.Size(44, 20);
            this.lblResultTitle.TabIndex = 13;
            this.lblResultTitle.Values.Text = "Result";
            // 
            // lblResult
            // 
            this.lblResult.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblResult.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblResult.Location = new System.Drawing.Point(262, 237);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(72, 20);
            this.lblResult.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(115)))), ((int)(((byte)(107)))));
            this.lblResult.TabIndex = 14;
            this.lblResult.Values.Text = "Not loaded";
            // 
            // tableDescription
            // 
            this.tableDescription.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.tableDescription.ColumnCount = 1;
            this.tableDescription.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableDescription.Controls.Add(this.lblDescriptionTitle, 0, 0);
            this.tableDescription.Controls.Add(this.txtDescription, 0, 1);
            this.tableDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableDescription.Location = new System.Drawing.Point(0, 360);
            this.tableDescription.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.tableDescription.Name = "tableDescription";
            this.tableDescription.Padding = new System.Windows.Forms.Padding(12);
            this.tableDescription.RowCount = 2;
            this.tableDescription.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableDescription.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableDescription.Size = new System.Drawing.Size(675, 120);
            this.tableDescription.TabIndex = 2;
            // 
            // lblDescriptionTitle
            // 
            this.lblDescriptionTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDescriptionTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblDescriptionTitle.Location = new System.Drawing.Point(15, 15);
            this.lblDescriptionTitle.Name = "lblDescriptionTitle";
            this.lblDescriptionTitle.Size = new System.Drawing.Size(645, 26);
            this.lblDescriptionTitle.TabIndex = 0;
            this.lblDescriptionTitle.Values.Text = "Activity description";
            // 
            // txtDescription
            // 
            this.txtDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDescription.InputControlStyle = Krypton.Toolkit.InputControlStyle.Custom1;
            this.txtDescription.Location = new System.Drawing.Point(15, 47);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.ReadOnly = true;
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescription.Size = new System.Drawing.Size(645, 58);
            this.txtDescription.TabIndex = 0;
            this.txtDescription.Text = "Activity not loaded.";
            // 
            // tableChanges
            // 
            this.tableChanges.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.tableChanges.ColumnCount = 1;
            this.tableChanges.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableChanges.Controls.Add(this.lblChangesTitle, 0, 0);
            this.tableChanges.Controls.Add(this.lblChangesDescription, 0, 1);
            this.tableChanges.Controls.Add(this.dgvChanges, 0, 2);
            this.tableChanges.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableChanges.Location = new System.Drawing.Point(0, 492);
            this.tableChanges.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.tableChanges.Name = "tableChanges";
            this.tableChanges.Padding = new System.Windows.Forms.Padding(12);
            this.tableChanges.RowCount = 3;
            this.tableChanges.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableChanges.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableChanges.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableChanges.Size = new System.Drawing.Size(675, 192);
            this.tableChanges.TabIndex = 3;
            // 
            // lblChangesTitle
            // 
            this.lblChangesTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblChangesTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblChangesTitle.Location = new System.Drawing.Point(15, 15);
            this.lblChangesTitle.Name = "lblChangesTitle";
            this.lblChangesTitle.Size = new System.Drawing.Size(645, 26);
            this.lblChangesTitle.TabIndex = 0;
            this.lblChangesTitle.Values.Text = "Recorded changes";
            // 
            // lblChangesDescription
            // 
            this.lblChangesDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblChangesDescription.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblChangesDescription.Location = new System.Drawing.Point(15, 47);
            this.lblChangesDescription.Name = "lblChangesDescription";
            this.lblChangesDescription.Size = new System.Drawing.Size(645, 22);
            this.lblChangesDescription.TabIndex = 1;
            this.lblChangesDescription.Values.Text = "Previous and new values, when recorded.";
            // 
            // dgvChanges
            // 
            this.dgvChanges.AllowUserToAddRows = false;
            this.dgvChanges.AllowUserToDeleteRows = false;
            this.dgvChanges.AllowUserToResizeRows = false;
            this.dgvChanges.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvChanges.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvChanges.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvChanges.ColumnHeadersHeight = 36;
            this.dgvChanges.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvChanges.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colFieldName,
            this.colOldValue,
            this.colNewValue});
            this.dgvChanges.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvChanges.Location = new System.Drawing.Point(15, 75);
            this.dgvChanges.MultiSelect = false;
            this.dgvChanges.Name = "dgvChanges";
            this.dgvChanges.ReadOnly = true;
            this.dgvChanges.RowHeadersVisible = false;
            this.dgvChanges.RowTemplate.Height = 34;
            this.dgvChanges.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvChanges.Size = new System.Drawing.Size(645, 102);
            this.dgvChanges.TabIndex = 1;
            // 
            // colFieldName
            // 
            this.colFieldName.FillWeight = 30F;
            this.colFieldName.HeaderText = "Field";
            this.colFieldName.MinimumWidth = 120;
            this.colFieldName.Name = "colFieldName";
            this.colFieldName.ReadOnly = true;
            this.colFieldName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colFieldName.Width = 204;
            // 
            // colOldValue
            // 
            this.colOldValue.DefaultCellStyle.NullValue = "Not recorded";
            this.colOldValue.FillWeight = 35F;
            this.colOldValue.HeaderText = "Previous value";
            this.colOldValue.MinimumWidth = 130;
            this.colOldValue.Name = "colOldValue";
            this.colOldValue.ReadOnly = true;
            this.colOldValue.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colOldValue.Width = 220;
            // 
            // colNewValue
            // 
            this.colNewValue.DefaultCellStyle.NullValue = "Not recorded";
            this.colNewValue.FillWeight = 35F;
            this.colNewValue.HeaderText = "New value";
            this.colNewValue.MinimumWidth = 130;
            this.colNewValue.Name = "colNewValue";
            this.colNewValue.ReadOnly = true;
            this.colNewValue.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colNewValue.Width = 220;
            // 
            // tableActions
            // 
            this.tableActions.ColumnCount = 2;
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tableActions.Controls.Add(this.lblReadOnlyNotice, 0, 0);
            this.tableActions.Controls.Add(this.btnClose, 1, 0);
            this.tableActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableActions.Location = new System.Drawing.Point(0, 696);
            this.tableActions.Margin = new System.Windows.Forms.Padding(0);
            this.tableActions.Name = "tableActions";
            this.tableActions.RowCount = 1;
            this.tableActions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableActions.Size = new System.Drawing.Size(675, 52);
            this.tableActions.TabIndex = 4;
            // 
            // lblReadOnlyNotice
            // 
            this.lblReadOnlyNotice.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblReadOnlyNotice.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblReadOnlyNotice.Location = new System.Drawing.Point(3, 16);
            this.lblReadOnlyNotice.Name = "lblReadOnlyNotice";
            this.lblReadOnlyNotice.Size = new System.Drawing.Size(172, 20);
            this.lblReadOnlyNotice.TabIndex = 0;
            this.lblReadOnlyNotice.Values.Text = "This audit record is read-only.";
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Location = new System.Drawing.Point(558, 7);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(114, 38);
            this.btnClose.TabIndex = 2;
            this.btnClose.Values.Text = "Close";
            // 
            // AuditLogDetailsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(247)))), ((int)(((byte)(244)))));
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(740, 700);
            this.Controls.Add(this.panelBackground);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AuditLogDetailsForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Activity Details";
            this.panelBackground.ResumeLayout(false);
            this.tableMain.ResumeLayout(false);
            this.tableHeader.ResumeLayout(false);
            this.tableHeader.PerformLayout();
            this.tableInformation.ResumeLayout(false);
            this.tableInformation.PerformLayout();
            this.tableDescription.ResumeLayout(false);
            this.tableDescription.PerformLayout();
            this.tableChanges.ResumeLayout(false);
            this.tableChanges.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChanges)).EndInit();
            this.tableActions.ResumeLayout(false);
            this.tableActions.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Panel panelBackground;
        private TableLayoutPanel tableMain;

        // Header
        private TableLayoutPanel tableHeader;
        private KryptonLabel lblTitle;
        private KryptonLabel lblAuditLogId;

        // Activity information
        private TableLayoutPanel tableInformation;
        private KryptonLabel lblInformationTitle;

        private KryptonLabel lblUserTitle;
        private KryptonLabel lblUsername;

        private KryptonLabel lblRoleTitle;
        private KryptonLabel lblRole;

        private KryptonLabel lblActionTitle;
        private KryptonLabel lblAction;

        private KryptonLabel lblModuleTitle;
        private KryptonLabel lblModule;

        private KryptonLabel lblDateTimeTitle;
        private KryptonLabel lblDateTime;

        private KryptonLabel lblAffectedRecordTitle;
        private KryptonLabel lblAffectedRecord;

        private KryptonLabel lblResultTitle;
        private KryptonLabel lblResult;

        // Activity description
        private TableLayoutPanel tableDescription;
        private KryptonLabel lblDescriptionTitle;
        private AppTextBox txtDescription;

        // Recorded changes
        private TableLayoutPanel tableChanges;
        private KryptonLabel lblChangesTitle;
        private KryptonLabel lblChangesDescription;

        private KryptonDataGridView dgvChanges;

        private KryptonDataGridViewTextBoxColumn colFieldName;
        private KryptonDataGridViewTextBoxColumn colOldValue;
        private KryptonDataGridViewTextBoxColumn colNewValue;

        // Footer
        private TableLayoutPanel tableActions;
        private KryptonLabel lblReadOnlyNotice;
        private KryptonButton btnClose;
    }
}

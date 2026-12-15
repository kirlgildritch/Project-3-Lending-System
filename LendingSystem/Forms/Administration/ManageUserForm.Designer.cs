
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;
using LendingSystem.Controls;
using LendingSystem.Theme;

namespace LendingSystem.Forms.Administration
{
    partial class ManageUserForm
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
            this.lblTitle = new KryptonLabel();
            this.lblUserDescription = new KryptonLabel();
            this.lblAccountStatus = new KryptonLabel();

            // Account information
            this.tableAccount = new TableLayoutPanel();

            this.tableProfile = new TableLayoutPanel();
            this.panelAvatar = new Panel();
            this.lblInitials = new KryptonLabel();
            this.lblProfileName = new KryptonLabel();
            this.lblProfileDescription = new KryptonLabel();

            this.lblAccountTitle = new KryptonLabel();

            this.lblFirstName = new KryptonLabel();
            this.txtFirstName = new AppTextBox();
            this.lblMiddleName = new KryptonLabel();
            this.txtMiddleName = new AppTextBox();
            this.lblLastName = new KryptonLabel();
            this.txtLastName = new AppTextBox();

            this.lblUsername = new KryptonLabel();
            this.txtUsername = new AppTextBox();

            // Role and approval authority
            this.tableAuthority = new TableLayoutPanel();
            this.lblAuthorityTitle = new KryptonLabel();

            this.lblRole = new KryptonLabel();
            this.cmbRole = new AppComboBox();

            this.lblMaxApprovalAmount = new KryptonLabel();
            this.txtMaxApprovalAmount = new AppTextBox();

            this.lblAuthorityDescription = new KryptonLabel();

            // Account status
            this.tableStatus = new TableLayoutPanel();
            this.lblStatusTitle = new KryptonLabel();
            this.chkIsActive = new CheckBox();
            this.lblStatusDescription = new KryptonLabel();

            // Account security
            this.tableSecurity = new TableLayoutPanel();

            this.lblSecurityTitle = new KryptonLabel();
            this.lblPasswordTitle = new KryptonLabel();
            this.lblPasswordDescription = new KryptonLabel();
            this.lblSecurityNotice = new KryptonLabel();

            this.btnResetPassword = new KryptonButton();

            // Footer
            this.tableActions = new TableLayoutPanel();
            this.lblRequiredFields = new KryptonLabel();
            this.btnCancel = new KryptonButton();
            this.btnUpdate = new KryptonButton();

            ((ISupportInitialize)this.cmbRole).BeginInit();

            this.panelBackground.SuspendLayout();
            this.tableMain.SuspendLayout();
            this.tableHeader.SuspendLayout();

            this.tableAccount.SuspendLayout();
            this.tableProfile.SuspendLayout();
            this.panelAvatar.SuspendLayout();

            this.tableAuthority.SuspendLayout();
            this.tableStatus.SuspendLayout();
            this.tableSecurity.SuspendLayout();
            this.tableActions.SuspendLayout();

            this.SuspendLayout();

            //
            // panelBackground
            //
            this.panelBackground.AutoScroll = true;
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

            this.tableMain.RowCount = 6;

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 82F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 270F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 168F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 116F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 144F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 56F));

            this.tableMain.Dock = DockStyle.Top;
            this.tableMain.Height = 836;
            this.tableMain.Margin = new Padding(0);
            this.tableMain.Name = "tableMain";

            this.tableMain.Controls.Add(this.tableHeader, 0, 0);
            this.tableMain.Controls.Add(this.tableAccount, 0, 1);
            this.tableMain.Controls.Add(this.tableAuthority, 0, 2);
            this.tableMain.Controls.Add(this.tableStatus, 0, 3);
            this.tableMain.Controls.Add(this.tableSecurity, 0, 4);
            this.tableMain.Controls.Add(this.tableActions, 0, 5);

            //
            // tableHeader
            //
            this.tableHeader.ColumnCount = 2;

            this.tableHeader.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 75F));

            this.tableHeader.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 25F));

            this.tableHeader.RowCount = 2;

            this.tableHeader.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 44F));

            this.tableHeader.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableHeader.Dock = DockStyle.Fill;
            this.tableHeader.Margin = new Padding(0, 0, 0, 12);
            this.tableHeader.Name = "tableHeader";

            //
            // lblTitle
            //
            this.lblTitle.LabelStyle = LabelStyle.TitlePanel;
            this.lblTitle.Dock = DockStyle.Fill;
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Values.Text = "Manage User";

            //
            // lblUserDescription
            //
            this.lblUserDescription.LabelStyle = LabelStyle.Custom2;
            this.lblUserDescription.Dock = DockStyle.Fill;
            this.lblUserDescription.Name = "lblUserDescription";

            this.lblUserDescription.Values.Text =
                "User #— · Full name";

            //
            // lblAccountStatus
            //
            this.lblAccountStatus.LabelStyle = LabelStyle.Custom1;
            this.lblAccountStatus.Anchor = AnchorStyles.Right;
            this.lblAccountStatus.Name = "lblAccountStatus";
            this.lblAccountStatus.Values.Text = "Not loaded";

            this.lblAccountStatus.StateCommon.ShortText.Color1 =
                ThemeColors.TextSecondary;

            this.tableHeader.Controls.Add(this.lblTitle, 0, 0);
            this.tableHeader.Controls.Add(this.lblUserDescription, 0, 1);
            this.tableHeader.Controls.Add(this.lblAccountStatus, 1, 0);
            this.tableHeader.SetRowSpan(this.lblAccountStatus, 2);

            //
            // tableAccount
            //
            this.tableAccount.BackColor = ThemeColors.Surface;
            this.tableAccount.ColumnCount = 3;

            this.tableAccount.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 33.33F));

            this.tableAccount.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 33.33F));
            this.tableAccount.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 33.34F));

            this.tableAccount.RowCount = 6;

            this.tableAccount.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 68F));

            this.tableAccount.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 34F));

            this.tableAccount.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 26F));

            this.tableAccount.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 40F));
            this.tableAccount.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 26F));
            this.tableAccount.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableAccount.Dock = DockStyle.Fill;
            this.tableAccount.Padding = new Padding(12);
            this.tableAccount.Margin = new Padding(0, 0, 0, 12);
            this.tableAccount.Name = "tableAccount";
            this.tableAccount.Size = new Size(712, 192);

            //
            // tableProfile
            //
            this.tableProfile.ColumnCount = 2;

            this.tableProfile.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 78F));

            this.tableProfile.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.tableProfile.RowCount = 2;

            this.tableProfile.RowStyles.Add(
                new RowStyle(SizeType.Percent, 55F));

            this.tableProfile.RowStyles.Add(
                new RowStyle(SizeType.Percent, 45F));

            this.tableProfile.Dock = DockStyle.Fill;
            this.tableProfile.Margin = new Padding(0, 0, 0, 6);
            this.tableProfile.Name = "tableProfile";

            //
            // panelAvatar
            //
            this.panelAvatar.BackColor = ThemeColors.Background;
            this.panelAvatar.Size = new Size(56, 56);
            this.panelAvatar.Anchor = AnchorStyles.Left;
            this.panelAvatar.Margin = new Padding(3);
            this.panelAvatar.Name = "panelAvatar";

            this.panelAvatar.Controls.Add(this.lblInitials);

            //
            // lblInitials
            //
            this.lblInitials.AutoSize = false;
            this.lblInitials.Dock = DockStyle.Fill;
            this.lblInitials.LabelStyle = LabelStyle.BoldPanel;
            this.lblInitials.Name = "lblInitials";
            this.lblInitials.Values.Text = "—";

            this.lblInitials.StateCommon.ShortText.Color1 =
                ThemeColors.Primary;

            this.lblInitials.StateCommon.ShortText.TextH =
                PaletteRelativeAlign.Center;

            this.lblInitials.StateCommon.ShortText.TextV =
                PaletteRelativeAlign.Center;

            //
            // lblProfileName
            //
            this.lblProfileName.LabelStyle = LabelStyle.Custom1;
            this.lblProfileName.Dock = DockStyle.Fill;
            this.lblProfileName.Name = "lblProfileName";
            this.lblProfileName.Values.Text = "User name";

            //
            // lblProfileDescription
            //
            this.lblProfileDescription.LabelStyle = LabelStyle.Custom2;
            this.lblProfileDescription.Dock = DockStyle.Fill;
            this.lblProfileDescription.Name = "lblProfileDescription";

            this.lblProfileDescription.Values.Text =
                "Username · Assigned role";

            this.tableProfile.Controls.Add(this.panelAvatar, 0, 0);
            this.tableProfile.SetRowSpan(this.panelAvatar, 2);

            this.tableProfile.Controls.Add(this.lblProfileName, 1, 0);
            this.tableProfile.Controls.Add(this.lblProfileDescription, 1, 1);

            //
            // lblAccountTitle
            //
            this.lblAccountTitle.LabelStyle = LabelStyle.Custom1;
            this.lblAccountTitle.Dock = DockStyle.Fill;
            this.lblAccountTitle.Name = "lblAccountTitle";
            this.lblAccountTitle.Values.Text = "Account information";

            //
            // Name fields
            //
            this.lblFirstName.LabelStyle = LabelStyle.Custom2;
            this.lblFirstName.Dock = DockStyle.Fill;
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.Values.Text = "First name *";
            this.lblMiddleName.LabelStyle = LabelStyle.Custom2;
            this.lblMiddleName.Dock = DockStyle.Fill;
            this.lblMiddleName.Name = "lblMiddleName";
            this.lblMiddleName.Values.Text = "Middle name (optional)";
            this.lblLastName.LabelStyle = LabelStyle.Custom2;
            this.lblLastName.Dock = DockStyle.Fill;
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.Values.Text = "Last name *";

            this.txtFirstName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.txtFirstName.InputControlStyle = InputControlStyle.Custom1;
            this.txtFirstName.Margin = new Padding(3, 3, 8, 3);
            this.txtFirstName.MaxLength = 75;
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Enabled = false;
            this.txtFirstName.TabIndex = 0;
            this.txtMiddleName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.txtMiddleName.InputControlStyle = InputControlStyle.Custom1;
            this.txtMiddleName.Margin = new Padding(8, 3, 8, 3);
            this.txtMiddleName.MaxLength = 75;
            this.txtMiddleName.Name = "txtMiddleName";
            this.txtMiddleName.Enabled = false;
            this.txtMiddleName.TabIndex = 1;
            this.txtLastName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.txtLastName.InputControlStyle = InputControlStyle.Custom1;
            this.txtLastName.Margin = new Padding(8, 3, 3, 3);
            this.txtLastName.MaxLength = 75;
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Enabled = false;
            this.txtLastName.TabIndex = 2;

            //
            // lblUsername
            //
            this.lblUsername.LabelStyle = LabelStyle.Custom2;
            this.lblUsername.Dock = DockStyle.Fill;
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Values.Text = "Username *";

            //
            // txtUsername
            //
            this.txtUsername.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.txtUsername.InputControlStyle =
                InputControlStyle.Custom1;

            this.txtUsername.Margin = new Padding(10, 3, 3, 3);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Enabled = false;
            this.txtUsername.TabIndex = 3;

            //
            // Add account controls
            //
            this.tableAccount.Controls.Add(this.tableProfile, 0, 0);
            this.tableAccount.SetColumnSpan(this.tableProfile, 3);

            this.tableAccount.Controls.Add(this.lblAccountTitle, 0, 1);
            this.tableAccount.SetColumnSpan(this.lblAccountTitle, 3);

            this.tableAccount.Controls.Add(this.lblFirstName, 0, 2);
            this.tableAccount.Controls.Add(this.lblMiddleName, 1, 2);
            this.tableAccount.Controls.Add(this.lblLastName, 2, 2);
            this.tableAccount.Controls.Add(this.txtFirstName, 0, 3);
            this.tableAccount.Controls.Add(this.txtMiddleName, 1, 3);
            this.tableAccount.Controls.Add(this.txtLastName, 2, 3);
            this.tableAccount.Controls.Add(this.lblUsername, 0, 4);
            this.tableAccount.SetColumnSpan(this.lblUsername, 3);
            this.tableAccount.Controls.Add(this.txtUsername, 0, 5);
            this.tableAccount.SetColumnSpan(this.txtUsername, 3);

            //
            // tableAuthority
            //
            this.tableAuthority.BackColor = ThemeColors.Surface;
            this.tableAuthority.ColumnCount = 2;

            this.tableAuthority.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            this.tableAuthority.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            this.tableAuthority.RowCount = 4;

            this.tableAuthority.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 34F));

            this.tableAuthority.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 26F));

            this.tableAuthority.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 44F));

            this.tableAuthority.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableAuthority.Dock = DockStyle.Fill;
            this.tableAuthority.Padding = new Padding(12);
            this.tableAuthority.Margin = new Padding(0, 0, 0, 12);
            this.tableAuthority.Name = "tableAuthority";

            //
            // lblAuthorityTitle
            //
            this.lblAuthorityTitle.LabelStyle = LabelStyle.Custom1;
            this.lblAuthorityTitle.Dock = DockStyle.Fill;
            this.lblAuthorityTitle.Name = "lblAuthorityTitle";

            this.lblAuthorityTitle.Values.Text =
                "Role and approval authority";

            //
            // lblRole
            //
            this.lblRole.LabelStyle = LabelStyle.Custom2;
            this.lblRole.Dock = DockStyle.Fill;
            this.lblRole.Name = "lblRole";
            this.lblRole.Values.Text = "Assigned role *";

            //
            // cmbRole
            //
            this.cmbRole.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.cmbRole.InputControlStyle =
                InputControlStyle.Custom1;

            this.cmbRole.DropDownStyle =
                ComboBoxStyle.DropDownList;

            this.cmbRole.Margin = new Padding(3, 3, 10, 3);
            this.cmbRole.Name = "cmbRole";
            this.cmbRole.Enabled = false;
            this.cmbRole.TabIndex = 2;

            // Load roles from the existing backend.

            //
            // lblMaxApprovalAmount
            //
            this.lblMaxApprovalAmount.LabelStyle =
                LabelStyle.Custom2;

            this.lblMaxApprovalAmount.Dock = DockStyle.Fill;
            this.lblMaxApprovalAmount.Name = "lblMaxApprovalAmount";

            this.lblMaxApprovalAmount.Values.Text =
                "Maximum approval amount (₱)";

            //
            // txtMaxApprovalAmount
            //
            this.txtMaxApprovalAmount.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.txtMaxApprovalAmount.InputControlStyle =
                InputControlStyle.Custom1;

            this.txtMaxApprovalAmount.TextAlign =
                HorizontalAlignment.Right;

            this.txtMaxApprovalAmount.Margin =
                new Padding(10, 3, 3, 3);

            this.txtMaxApprovalAmount.Name =
                "txtMaxApprovalAmount";

            this.txtMaxApprovalAmount.Enabled = false;
            this.txtMaxApprovalAmount.TabIndex = 3;

            //
            // lblAuthorityDescription
            //
            this.lblAuthorityDescription.LabelStyle =
                LabelStyle.Custom2;

            this.lblAuthorityDescription.Dock = DockStyle.Fill;

            this.lblAuthorityDescription.Name =
                "lblAuthorityDescription";

            this.lblAuthorityDescription.Values.Text =
                "Approval authority depends on the assigned role and system rules.";

            //
            // Add authority controls
            //
            this.tableAuthority.Controls.Add(
                this.lblAuthorityTitle, 0, 0);

            this.tableAuthority.SetColumnSpan(
                this.lblAuthorityTitle, 2);

            this.tableAuthority.Controls.Add(this.lblRole, 0, 1);
            this.tableAuthority.Controls.Add(this.cmbRole, 0, 2);

            this.tableAuthority.Controls.Add(
                this.lblMaxApprovalAmount, 1, 1);

            this.tableAuthority.Controls.Add(
                this.txtMaxApprovalAmount, 1, 2);

            this.tableAuthority.Controls.Add(
                this.lblAuthorityDescription, 0, 3);

            this.tableAuthority.SetColumnSpan(
                this.lblAuthorityDescription, 2);

            //
            // tableStatus
            //
            this.tableStatus.BackColor = ThemeColors.Surface;
            this.tableStatus.ColumnCount = 1;

            this.tableStatus.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.tableStatus.RowCount = 3;

            this.tableStatus.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 30F));

            this.tableStatus.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 26F));

            this.tableStatus.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableStatus.Dock = DockStyle.Fill;
            this.tableStatus.Padding = new Padding(10, 8, 10, 8);
            this.tableStatus.Margin = new Padding(0, 0, 0, 12);
            this.tableStatus.Name = "tableStatus";

            //
            // lblStatusTitle
            //
            this.lblStatusTitle.LabelStyle = LabelStyle.Custom1;
            this.lblStatusTitle.Dock = DockStyle.Fill;
            this.lblStatusTitle.Name = "lblStatusTitle";
            this.lblStatusTitle.Values.Text = "Account status";

            //
            // chkIsActive
            //
            this.chkIsActive.AutoSize = true;
            this.chkIsActive.Anchor = AnchorStyles.Left;

            this.chkIsActive.Checked = false;
            this.chkIsActive.Enabled = false;

            this.chkIsActive.ForeColor =
                ThemeColors.TextPrimary;

            this.chkIsActive.Name = "chkIsActive";
            this.chkIsActive.Text = "Active account";
            this.chkIsActive.TabIndex = 4;

            //
            // lblStatusDescription
            //
            this.lblStatusDescription.LabelStyle = LabelStyle.Custom2;
            this.lblStatusDescription.Dock = DockStyle.Fill;
            this.lblStatusDescription.Name = "lblStatusDescription";

            this.lblStatusDescription.Values.Text =
                "Inactive accounts cannot log in. Historical records are retained.";

            //
            // Add status controls
            //
            this.tableStatus.Controls.Add(this.lblStatusTitle, 0, 0);
            this.tableStatus.Controls.Add(this.chkIsActive, 0, 1);
            this.tableStatus.Controls.Add(this.lblStatusDescription, 0, 2);

            //
            // tableSecurity
            //
            this.tableSecurity.BackColor = ThemeColors.Surface;
            this.tableSecurity.ColumnCount = 2;

            this.tableSecurity.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.tableSecurity.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 170F));

            this.tableSecurity.RowCount = 4;

            this.tableSecurity.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 30F));

            this.tableSecurity.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 26F));

            this.tableSecurity.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 28F));

            this.tableSecurity.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableSecurity.Dock = DockStyle.Fill;
            this.tableSecurity.Padding = new Padding(10, 8, 10, 8);
            this.tableSecurity.Margin = new Padding(0, 0, 0, 12);
            this.tableSecurity.Name = "tableSecurity";

            //
            // lblSecurityTitle
            //
            this.lblSecurityTitle.LabelStyle = LabelStyle.Custom1;
            this.lblSecurityTitle.Dock = DockStyle.Fill;
            this.lblSecurityTitle.Name = "lblSecurityTitle";
            this.lblSecurityTitle.Values.Text = "Account security";

            //
            // lblPasswordTitle
            //
            this.lblPasswordTitle.LabelStyle = LabelStyle.NormalPanel;
            this.lblPasswordTitle.Dock = DockStyle.Fill;
            this.lblPasswordTitle.Name = "lblPasswordTitle";

            this.lblPasswordTitle.Values.Text =
                "Password management";

            //
            // lblPasswordDescription
            //
            this.lblPasswordDescription.LabelStyle =
                LabelStyle.Custom2;

            this.lblPasswordDescription.Dock = DockStyle.Fill;

            this.lblPasswordDescription.Name =
                "lblPasswordDescription";

            this.lblPasswordDescription.Values.Text =
                "Reset the password for this account.";

            //
            // btnResetPassword
            //
            this.btnResetPassword.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.btnResetPassword.ButtonStyle =
                ButtonStyle.Alternate;

            this.btnResetPassword.Height = 38;
            this.btnResetPassword.Name = "btnResetPassword";

            this.btnResetPassword.Values.Text =
                "Reset Password";

            this.btnResetPassword.Enabled = false;
            this.btnResetPassword.TabIndex = 5;

            //
            // lblSecurityNotice
            //
            this.lblSecurityNotice.LabelStyle = LabelStyle.Custom2;
            this.lblSecurityNotice.Dock = DockStyle.Fill;
            this.lblSecurityNotice.Name = "lblSecurityNotice";

            this.lblSecurityNotice.Values.Text =
                "Existing passwords cannot be viewed or retrieved.";

            //
            // Add security controls
            //
            this.tableSecurity.Controls.Add(this.lblSecurityTitle, 0, 0);
            this.tableSecurity.SetColumnSpan(this.lblSecurityTitle, 2);

            this.tableSecurity.Controls.Add(this.lblPasswordTitle, 0, 1);
            this.tableSecurity.Controls.Add(this.lblPasswordDescription, 0, 2);

            this.tableSecurity.Controls.Add(this.btnResetPassword, 1, 1);
            this.tableSecurity.SetRowSpan(this.btnResetPassword, 2);

            this.tableSecurity.Controls.Add(this.lblSecurityNotice, 0, 3);
            this.tableSecurity.SetColumnSpan(this.lblSecurityNotice, 2);

            //
            // tableActions
            //
            this.tableActions.ColumnCount = 3;

            this.tableActions.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.tableActions.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 110F));

            this.tableActions.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 170F));

            this.tableActions.RowCount = 1;

            this.tableActions.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableActions.Dock = DockStyle.Fill;
            this.tableActions.Margin = new Padding(0);
            this.tableActions.Name = "tableActions";

            //
            // lblRequiredFields
            //
            this.lblRequiredFields.LabelStyle = LabelStyle.Custom2;
            this.lblRequiredFields.Anchor = AnchorStyles.Left;
            this.lblRequiredFields.Name = "lblRequiredFields";
            this.lblRequiredFields.Values.Text = "* Required fields";

            //
            // btnCancel
            //
            this.btnCancel.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.btnCancel.ButtonStyle = ButtonStyle.Alternate;
            this.btnCancel.Height = 40;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Values.Text = "Cancel";
            this.btnCancel.DialogResult = DialogResult.Cancel;
            this.btnCancel.TabIndex = 7;

            //
            // btnUpdate
            //
            this.btnUpdate.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.btnUpdate.ButtonStyle = ButtonStyle.Standalone;
            this.btnUpdate.Height = 40;
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Values.Text = "Save Changes";
            this.btnUpdate.Enabled = false;
            this.btnUpdate.TabIndex = 6;

            //
            // Add footer controls
            //
            this.tableActions.Controls.Add(
                this.lblRequiredFields, 0, 0);

            this.tableActions.Controls.Add(this.btnCancel, 1, 0);
            this.tableActions.Controls.Add(this.btnUpdate, 2, 0);

            //
            // ManageUserForm
            //
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = ThemeColors.Background;
            this.ClientSize = new Size(760, 740);

            this.Font = new Font("Segoe UI", 9.75F);

            this.FormBorderStyle = FormBorderStyle.FixedDialog;

            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;

            this.StartPosition =
                FormStartPosition.CenterParent;

            this.CancelButton = this.btnCancel;

            this.Controls.Add(this.panelBackground);

            this.Name = "ManageUserForm";
            this.Text = "Manage User";

            ((ISupportInitialize)this.cmbRole).EndInit();

            this.panelAvatar.ResumeLayout(false);
            this.tableProfile.ResumeLayout(false);
            this.tableProfile.PerformLayout();

            this.tableHeader.ResumeLayout(false);
            this.tableHeader.PerformLayout();

            this.tableAccount.ResumeLayout(false);
            this.tableAccount.PerformLayout();

            this.tableAuthority.ResumeLayout(false);
            this.tableAuthority.PerformLayout();

            this.tableStatus.ResumeLayout(false);
            this.tableStatus.PerformLayout();

            this.tableSecurity.ResumeLayout(false);
            this.tableSecurity.PerformLayout();

            this.tableActions.ResumeLayout(false);
            this.tableActions.PerformLayout();

            this.tableMain.ResumeLayout(false);
            this.panelBackground.ResumeLayout(false);

            this.ResumeLayout(false);
        }

        #endregion

        private Panel panelBackground;
        private TableLayoutPanel tableMain;

        // Header
        private TableLayoutPanel tableHeader;
        private KryptonLabel lblTitle;
        private KryptonLabel lblUserDescription;
        private KryptonLabel lblAccountStatus;

        // Account information
        private TableLayoutPanel tableAccount;
        private TableLayoutPanel tableProfile;

        private Panel panelAvatar;
        private KryptonLabel lblInitials;
        private KryptonLabel lblProfileName;
        private KryptonLabel lblProfileDescription;

        private KryptonLabel lblAccountTitle;

        private KryptonLabel lblFirstName;
        private AppTextBox txtFirstName;
        private KryptonLabel lblMiddleName;
        private AppTextBox txtMiddleName;
        private KryptonLabel lblLastName;
        private AppTextBox txtLastName;

        private KryptonLabel lblUsername;
        private AppTextBox txtUsername;

        // Role and approval authority
        private TableLayoutPanel tableAuthority;

        private KryptonLabel lblAuthorityTitle;

        private KryptonLabel lblRole;
        private AppComboBox cmbRole;

        private KryptonLabel lblMaxApprovalAmount;
        private AppTextBox txtMaxApprovalAmount;

        private KryptonLabel lblAuthorityDescription;

        // Account status
        private TableLayoutPanel tableStatus;

        private KryptonLabel lblStatusTitle;
        private CheckBox chkIsActive;
        private KryptonLabel lblStatusDescription;

        // Account security
        private TableLayoutPanel tableSecurity;

        private KryptonLabel lblSecurityTitle;
        private KryptonLabel lblPasswordTitle;
        private KryptonLabel lblPasswordDescription;
        private KryptonLabel lblSecurityNotice;

        private KryptonButton btnResetPassword;

        // Footer
        private TableLayoutPanel tableActions;

        private KryptonLabel lblRequiredFields;

        private KryptonButton btnCancel;
        private KryptonButton btnUpdate;
    }
}

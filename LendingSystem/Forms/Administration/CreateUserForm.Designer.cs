
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;
using LendingSystem.Controls;
using LendingSystem.Theme;

namespace LendingSystem.Forms.Administration
{
    partial class CreateUserForm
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
            this.lblTitle = new KryptonLabel();
            this.lblDescription = new KryptonLabel();

            // Account information
            this.tableAccount = new TableLayoutPanel();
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
            this.chkIsActive = new CheckBox();

            // Login credentials
            this.tableCredentials = new TableLayoutPanel();
            this.lblCredentialsTitle = new KryptonLabel();

            this.lblPassword = new KryptonLabel();
            this.txtPassword = new AppTextBox();

            this.lblConfirmPassword = new KryptonLabel();
            this.txtConfirmPassword = new AppTextBox();

            this.lblPasswordNotice = new KryptonLabel();

            // Footer
            this.tableActions = new TableLayoutPanel();
            this.lblRequiredFields = new KryptonLabel();

            this.btnCancel = new KryptonButton();
            this.btnAdd = new KryptonButton();

            ((ISupportInitialize)this.cmbRole).BeginInit();

            this.panelBackground.SuspendLayout();
            this.tableMain.SuspendLayout();
            this.tableHeader.SuspendLayout();
            this.tableAccount.SuspendLayout();
            this.tableAuthority.SuspendLayout();
            this.tableCredentials.SuspendLayout();
            this.tableActions.SuspendLayout();

            this.SuspendLayout();

            //
            // panelBackground
            //
            this.panelBackground.Dock = DockStyle.Fill;

            this.panelBackground.PanelBackStyle =
                PaletteBackStyle.PanelAlternate;

            this.panelBackground.Padding = new Padding(24);
            this.panelBackground.AutoScroll = true;
            this.panelBackground.Name = "panelBackground";

            this.panelBackground.Controls.Add(this.tableMain);

            //
            // tableMain
            //
            this.tableMain.ColumnCount = 1;

            this.tableMain.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.tableMain.RowCount = 5;

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 76F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 190F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 198F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 172F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 56F));

            this.tableMain.Dock = DockStyle.Top;
            this.tableMain.Height = 692;
            this.tableMain.Margin = new Padding(0);
            this.tableMain.Name = "tableMain";

            this.tableMain.Controls.Add(this.tableHeader, 0, 0);
            this.tableMain.Controls.Add(this.tableAccount, 0, 1);
            this.tableMain.Controls.Add(this.tableAuthority, 0, 2);
            this.tableMain.Controls.Add(this.tableCredentials, 0, 3);
            this.tableMain.Controls.Add(this.tableActions, 0, 4);

            //
            // tableHeader
            //
            this.tableHeader.ColumnCount = 1;

            this.tableHeader.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.tableHeader.RowCount = 2;

            this.tableHeader.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 44F));

            this.tableHeader.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableHeader.Dock = DockStyle.Fill;
            this.tableHeader.Margin = new Padding(0, 0, 0, 8);
            this.tableHeader.Name = "tableHeader";

            //
            // lblTitle
            //
            this.lblTitle.LabelStyle = LabelStyle.TitlePanel;
            this.lblTitle.Dock = DockStyle.Fill;
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Values.Text = "Create New User";

            //
            // lblDescription
            //
            this.lblDescription.LabelStyle = LabelStyle.Custom2;
            this.lblDescription.Dock = DockStyle.Fill;
            this.lblDescription.Name = "lblDescription";

            this.lblDescription.Values.Text =
                "Register a new system account and assign access permissions.";

            this.tableHeader.Controls.Add(this.lblTitle, 0, 0);
            this.tableHeader.Controls.Add(this.lblDescription, 0, 1);

            //
            // tableAccount
            //
            this.tableAccount.BackColor = ThemeColors.Background;
            this.tableAccount.ColumnCount = 3;

            this.tableAccount.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 33.33F));

            this.tableAccount.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 33.33F));
            this.tableAccount.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 33.34F));

            this.tableAccount.RowCount = 5;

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
            this.tableAccount.Size = new Size(692, 130);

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

            this.txtFirstName.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;
            this.txtFirstName.InputControlStyle =
                InputControlStyle.Custom1;
            this.txtFirstName.Margin = new Padding(3, 3, 8, 3);
            this.txtFirstName.MaxLength = 75;
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.TabIndex = 0;
            this.txtMiddleName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.txtMiddleName.InputControlStyle = InputControlStyle.Custom1;
            this.txtMiddleName.Margin = new Padding(8, 3, 8, 3);
            this.txtMiddleName.MaxLength = 75;
            this.txtMiddleName.Name = "txtMiddleName";
            this.txtMiddleName.TabIndex = 1;
            this.txtLastName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.txtLastName.InputControlStyle = InputControlStyle.Custom1;
            this.txtLastName.Margin = new Padding(8, 3, 3, 3);
            this.txtLastName.MaxLength = 75;
            this.txtLastName.Name = "txtLastName";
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
            this.txtUsername.TabIndex = 3;

            //
            // Add account controls
            //
            this.tableAccount.Controls.Add(this.lblAccountTitle, 0, 0);
            this.tableAccount.SetColumnSpan(this.lblAccountTitle, 3);
            this.tableAccount.Controls.Add(this.lblFirstName, 0, 1);
            this.tableAccount.Controls.Add(this.lblMiddleName, 1, 1);
            this.tableAccount.Controls.Add(this.lblLastName, 2, 1);
            this.tableAccount.Controls.Add(this.txtFirstName, 0, 2);
            this.tableAccount.Controls.Add(this.txtMiddleName, 1, 2);
            this.tableAccount.Controls.Add(this.txtLastName, 2, 2);
            this.tableAccount.Controls.Add(this.lblUsername, 0, 3);
            this.tableAccount.SetColumnSpan(this.lblUsername, 3);
            this.tableAccount.Controls.Add(this.txtUsername, 0, 4);
            this.tableAccount.SetColumnSpan(this.txtUsername, 3);

            //
            // tableAuthority
            //
            this.tableAuthority.BackColor = ThemeColors.Background;
            this.tableAuthority.ColumnCount = 2;

            this.tableAuthority.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            this.tableAuthority.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            this.tableAuthority.RowCount = 5;

            this.tableAuthority.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 34F));

            this.tableAuthority.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 26F));

            this.tableAuthority.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 44F));

            this.tableAuthority.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 28F));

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
            this.lblRole.Values.Text = "Role *";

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
            this.cmbRole.TabIndex = 2;

            // Roles will be loaded from the existing backend.

            //
            // lblMaxApprovalAmount
            //
            this.lblMaxApprovalAmount.LabelStyle =
                LabelStyle.Custom2;

            this.lblMaxApprovalAmount.Dock = DockStyle.Fill;

            this.lblMaxApprovalAmount.Name =
                "lblMaxApprovalAmount";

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

            this.lblAuthorityDescription.Dock =
                DockStyle.Fill;

            this.lblAuthorityDescription.Name =
                "lblAuthorityDescription";

            this.lblAuthorityDescription.Values.Text =
                "Approval authority depends on the assigned role.";

            //
            // chkIsActive
            //
            this.chkIsActive.AutoSize = true;
            this.chkIsActive.Anchor = AnchorStyles.Left;
            this.chkIsActive.Checked = true;

            this.chkIsActive.CheckState =
                CheckState.Checked;

            this.chkIsActive.ForeColor =
                ThemeColors.TextPrimary;

            this.chkIsActive.Name = "chkIsActive";
            this.chkIsActive.Text = "Active account";
            this.chkIsActive.TabIndex = 4;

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

            this.tableAuthority.Controls.Add(
                this.chkIsActive, 0, 4);

            this.tableAuthority.SetColumnSpan(
                this.chkIsActive, 2);

            //
            // tableCredentials
            //
            this.tableCredentials.BackColor =
                ThemeColors.Background;

            this.tableCredentials.ColumnCount = 2;

            this.tableCredentials.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            this.tableCredentials.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            this.tableCredentials.RowCount = 4;

            this.tableCredentials.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 34F));

            this.tableCredentials.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 26F));

            this.tableCredentials.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 44F));

            this.tableCredentials.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableCredentials.Dock = DockStyle.Fill;
            this.tableCredentials.Padding = new Padding(12);
            this.tableCredentials.Margin = new Padding(0, 0, 0, 12);
            this.tableCredentials.Name = "tableCredentials";

            //
            // lblCredentialsTitle
            //
            this.lblCredentialsTitle.LabelStyle =
                LabelStyle.Custom1;

            this.lblCredentialsTitle.Dock = DockStyle.Fill;

            this.lblCredentialsTitle.Name =
                "lblCredentialsTitle";

            this.lblCredentialsTitle.Values.Text =
                "Login credentials";

            //
            // lblPassword
            //
            this.lblPassword.LabelStyle = LabelStyle.Custom2;
            this.lblPassword.Dock = DockStyle.Fill;
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Values.Text = "Password *";

            //
            // txtPassword
            //
            this.txtPassword.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.txtPassword.InputControlStyle =
                InputControlStyle.Custom1;

            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.Margin = new Padding(3, 3, 10, 3);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.TabIndex = 5;

            //
            // lblConfirmPassword
            //
            this.lblConfirmPassword.LabelStyle =
                LabelStyle.Custom2;

            this.lblConfirmPassword.Dock = DockStyle.Fill;
            this.lblConfirmPassword.Name = "lblConfirmPassword";

            this.lblConfirmPassword.Values.Text =
                "Confirm password *";

            //
            // txtConfirmPassword
            //
            this.txtConfirmPassword.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.txtConfirmPassword.InputControlStyle =
                InputControlStyle.Custom1;

            this.txtConfirmPassword.UseSystemPasswordChar = true;
            this.txtConfirmPassword.Margin =
                new Padding(10, 3, 3, 3);

            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.TabIndex = 6;

            //
            // lblPasswordNotice
            //
            this.lblPasswordNotice.LabelStyle =
                LabelStyle.Custom2;

            this.lblPasswordNotice.Dock = DockStyle.Fill;
            this.lblPasswordNotice.Name = "lblPasswordNotice";

            this.lblPasswordNotice.Values.Text =
                "Passwords must meet the system's security requirements.";

            //
            // Add credential controls
            //
            this.tableCredentials.Controls.Add(
                this.lblCredentialsTitle, 0, 0);

            this.tableCredentials.SetColumnSpan(
                this.lblCredentialsTitle, 2);

            this.tableCredentials.Controls.Add(
                this.lblPassword, 0, 1);

            this.tableCredentials.Controls.Add(
                this.txtPassword, 0, 2);

            this.tableCredentials.Controls.Add(
                this.lblConfirmPassword, 1, 1);

            this.tableCredentials.Controls.Add(
                this.txtConfirmPassword, 1, 2);

            this.tableCredentials.Controls.Add(
                this.lblPasswordNotice, 0, 3);

            this.tableCredentials.SetColumnSpan(
                this.lblPasswordNotice, 2);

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
            this.lblRequiredFields.LabelStyle =
                LabelStyle.Custom2;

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
            this.btnCancel.TabIndex = 8;

            //
            // btnAdd
            //
            this.btnAdd.Anchor =
                AnchorStyles.Left | AnchorStyles.Right;

            this.btnAdd.ButtonStyle = ButtonStyle.Standalone;
            this.btnAdd.Height = 40;
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Values.Text = "Create Account";

            this.btnAdd.Enabled = false;
            this.btnAdd.TabIndex = 7;

            //
            // Add footer controls
            //
            this.tableActions.Controls.Add(
                this.lblRequiredFields, 0, 0);

            this.tableActions.Controls.Add(this.btnCancel, 1, 0);
            this.tableActions.Controls.Add(this.btnAdd, 2, 0);

            //
            // NewUserForm
            //
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;

            this.BackColor = ThemeColors.Surface;
            this.ClientSize = new Size(740, 692);
            this.Font = new Font("Segoe UI", 9.75F);

            this.FormBorderStyle = FormBorderStyle.FixedDialog;

            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;

            this.StartPosition =
                FormStartPosition.CenterParent;

            this.CancelButton = this.btnCancel;

            this.Controls.Add(this.panelBackground);

            this.Name = "CreateUserForm";
            this.Text = "Create New User";

            ((ISupportInitialize)this.cmbRole).EndInit();

            this.tableHeader.ResumeLayout(false);
            this.tableHeader.PerformLayout();

            this.tableAccount.ResumeLayout(false);
            this.tableAccount.PerformLayout();

            this.tableAuthority.ResumeLayout(false);
            this.tableAuthority.PerformLayout();

            this.tableCredentials.ResumeLayout(false);
            this.tableCredentials.PerformLayout();

            this.tableActions.ResumeLayout(false);
            this.tableActions.PerformLayout();

            this.tableMain.ResumeLayout(false);
            this.panelBackground.ResumeLayout(false);

            this.ResumeLayout(false);
        }

        #endregion

        private KryptonPanel panelBackground;
        private TableLayoutPanel tableMain;

        // Header
        private TableLayoutPanel tableHeader;
        private KryptonLabel lblTitle;
        private KryptonLabel lblDescription;

        // Account information
        private TableLayoutPanel tableAccount;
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
        private CheckBox chkIsActive;

        // Login credentials
        private TableLayoutPanel tableCredentials;
        private KryptonLabel lblCredentialsTitle;

        private KryptonLabel lblPassword;
        private AppTextBox txtPassword;

        private KryptonLabel lblConfirmPassword;
        private AppTextBox txtConfirmPassword;

        private KryptonLabel lblPasswordNotice;

        // Footer
        private TableLayoutPanel tableActions;
        private KryptonLabel lblRequiredFields;

        private KryptonButton btnCancel;
        private KryptonButton btnAdd;
    }
}

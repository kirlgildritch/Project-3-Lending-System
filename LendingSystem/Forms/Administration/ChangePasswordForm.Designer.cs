using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;
using LendingSystem.Controls;
using LendingSystem.Theme;

namespace LendingSystem.Forms.Administration
{
    partial class ChangePasswordForm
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
            this.tableMain = new TableLayoutPanel();
            this.lblTitle = new KryptonLabel();
            this.lblAccount = new KryptonLabel();
            this.lblCurrentPassword = new KryptonLabel();
            this.txtCurrentPassword = new AppTextBox();
            this.lblNewPassword = new KryptonLabel();
            this.txtNewPassword = new AppTextBox();
            this.lblConfirmPassword = new KryptonLabel();
            this.txtConfirmPassword = new AppTextBox();
            this.tableActions = new TableLayoutPanel();
            this.btnCancel = new KryptonButton();
            this.btnSave = new KryptonButton();
            this.tableMain.SuspendLayout();
            this.tableActions.SuspendLayout();
            this.SuspendLayout();

            // tableMain
            this.tableMain.ColumnCount = 1;
            this.tableMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tableMain.Dock = DockStyle.Fill;
            this.tableMain.Name = "tableMain";
            this.tableMain.Padding = new Padding(24);
            this.tableMain.RowCount = 9;
            this.tableMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            this.tableMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            this.tableMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            this.tableMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            this.tableMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            this.tableMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            this.tableMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            this.tableMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            this.tableMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
            this.tableMain.Size = new Size(496, 416);
            this.tableMain.Controls.Add(this.lblTitle, 0, 0);
            this.tableMain.Controls.Add(this.lblAccount, 0, 1);
            this.tableMain.Controls.Add(this.lblCurrentPassword, 0, 2);
            this.tableMain.Controls.Add(this.txtCurrentPassword, 0, 3);
            this.tableMain.Controls.Add(this.lblNewPassword, 0, 4);
            this.tableMain.Controls.Add(this.txtNewPassword, 0, 5);
            this.tableMain.Controls.Add(this.lblConfirmPassword, 0, 6);
            this.tableMain.Controls.Add(this.txtConfirmPassword, 0, 7);
            this.tableMain.Controls.Add(this.tableActions, 0, 8);

            this.lblTitle.Anchor = AnchorStyles.Left;
            this.lblTitle.LabelStyle = LabelStyle.TitlePanel;
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Values.Text = "Change Password";

            this.lblAccount.Anchor = AnchorStyles.Left;
            this.lblAccount.LabelStyle = LabelStyle.Custom2;
            this.lblAccount.Name = "lblAccount";
            this.lblAccount.Values.Text = "Signed-in account";

            this.lblCurrentPassword.Anchor = AnchorStyles.Left;
            this.lblCurrentPassword.LabelStyle = LabelStyle.NormalPanel;
            this.lblCurrentPassword.Name = "lblCurrentPassword";
            this.lblCurrentPassword.Values.Text = "Current password";

            this.txtCurrentPassword.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.txtCurrentPassword.InputControlStyle = InputControlStyle.Custom1;
            this.txtCurrentPassword.Name = "txtCurrentPassword";
            this.txtCurrentPassword.TabIndex = 0;
            this.txtCurrentPassword.UseSystemPasswordChar = true;

            this.lblNewPassword.Anchor = AnchorStyles.Left;
            this.lblNewPassword.LabelStyle = LabelStyle.NormalPanel;
            this.lblNewPassword.Name = "lblNewPassword";
            this.lblNewPassword.Values.Text = "New password";

            this.txtNewPassword.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.txtNewPassword.InputControlStyle = InputControlStyle.Custom1;
            this.txtNewPassword.Name = "txtNewPassword";
            this.txtNewPassword.TabIndex = 1;
            this.txtNewPassword.UseSystemPasswordChar = true;

            this.lblConfirmPassword.Anchor = AnchorStyles.Left;
            this.lblConfirmPassword.LabelStyle = LabelStyle.NormalPanel;
            this.lblConfirmPassword.Name = "lblConfirmPassword";
            this.lblConfirmPassword.Values.Text = "Confirm new password";

            this.txtConfirmPassword.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.txtConfirmPassword.InputControlStyle = InputControlStyle.Custom1;
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.TabIndex = 2;
            this.txtConfirmPassword.UseSystemPasswordChar = true;

            // tableActions
            this.tableActions.ColumnCount = 3;
            this.tableActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tableActions.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            this.tableActions.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 175F));
            this.tableActions.RowCount = 1;
            this.tableActions.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tableActions.Dock = DockStyle.Fill;
            this.tableActions.Margin = new Padding(0);
            this.tableActions.Name = "tableActions";
            this.tableActions.TabIndex = 3;
            this.tableActions.Controls.Add(this.btnCancel, 1, 0);
            this.tableActions.Controls.Add(this.btnSave, 2, 0);

            this.btnCancel.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.btnCancel.ButtonStyle = ButtonStyle.Alternate;
            this.btnCancel.DialogResult = DialogResult.Cancel;
            this.btnCancel.Height = 40;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Values.Text = "Cancel";

            this.btnSave.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.btnSave.ButtonStyle = ButtonStyle.Standalone;
            this.btnSave.Enabled = false;
            this.btnSave.Height = 40;
            this.btnSave.Name = "btnSave";
            this.btnSave.TabIndex = 0;
            this.btnSave.Values.Text = "Change Password";

            // ChangePasswordForm
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = ThemeColors.Surface;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new Size(496, 416);
            this.Font = new Font("Segoe UI", 9.75F);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Controls.Add(this.tableMain);
            this.Name = "ChangePasswordForm";
            this.Text = "Change Password";
            this.tableActions.ResumeLayout(false);
            this.tableMain.ResumeLayout(false);
            this.tableMain.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableMain;
        private KryptonLabel lblTitle;
        private KryptonLabel lblAccount;
        private KryptonLabel lblCurrentPassword;
        private AppTextBox txtCurrentPassword;
        private KryptonLabel lblNewPassword;
        private AppTextBox txtNewPassword;
        private KryptonLabel lblConfirmPassword;
        private AppTextBox txtConfirmPassword;
        private TableLayoutPanel tableActions;
        private KryptonButton btnCancel;
        private KryptonButton btnSave;
    }
}

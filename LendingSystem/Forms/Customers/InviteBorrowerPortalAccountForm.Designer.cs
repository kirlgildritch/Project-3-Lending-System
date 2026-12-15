using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;

namespace LendingSystem.Forms.Customers
{
    partial class InviteBorrowerPortalAccountForm
    {
        private KryptonLabel lblCustomer;
        private KryptonLabel lblInfo;
        private KryptonLabel lblEmail;
        private KryptonTextBox txtEmail;
        private KryptonButton btnCancel;
        private KryptonButton btnSend;

        private void InitializeComponent()
        {
            lblCustomer = new KryptonLabel(); lblInfo = new KryptonLabel();
            lblEmail = new KryptonLabel(); txtEmail = new KryptonTextBox();
            btnCancel = new KryptonButton(); btnSend = new KryptonButton();
            SuspendLayout();
            Text = "Borrower Portal Invitation"; StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(600, 260); MinimumSize = new Size(560, 250); Font = new Font("Segoe UI", 9.75F);
            lblCustomer.Location = new Point(24, 20); lblCustomer.Size = new Size(540, 24);
            lblInfo.Location = new Point(24, 54); lblInfo.Size = new Size(540, 56); lblInfo.AutoSize = false;
            lblEmail.Location = new Point(24, 122); lblEmail.Size = new Size(120, 22); lblEmail.Values.Text = "Email address";
            txtEmail.Location = new Point(24, 148); txtEmail.Size = new Size(548, 34); txtEmail.MaxLength = 254;
            btnCancel.Location = new Point(350, 204); btnCancel.Size = new Size(100, 36); btnCancel.Values.Text = "Cancel"; btnCancel.DialogResult = DialogResult.Cancel; btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSend.Location = new Point(460, 204); btnSend.Size = new Size(112, 36); btnSend.Values.Text = "Send Invitation"; btnSend.Anchor = AnchorStyles.Bottom | AnchorStyles.Right; btnSend.Click += btnSend_Click;
            Controls.AddRange(new Control[] { lblCustomer, lblInfo, lblEmail, txtEmail, btnCancel, btnSend });
            AcceptButton = btnSend; CancelButton = btnCancel; ResumeLayout(false);
        }
    }
}

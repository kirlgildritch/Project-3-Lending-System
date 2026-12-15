using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;

namespace LendingSystem.Forms.Customers
{
    partial class LinkBorrowerPortalAccountForm
    {
        private KryptonLabel lblCustomer;
        private KryptonLabel lblLinkedAccount;
        private KryptonTextBox txtSearch;
        private KryptonLabel lblSearch;
        private KryptonButton btnSearch;
        private KryptonDataGridView dgvAccounts;
        private KryptonCheckBox chkIdentityVerified;
        private KryptonButton btnLink;
        private KryptonButton btnCancel;
        private KryptonButton btnViewProfile;
        private KryptonButton btnInvite;

        private void InitializeComponent()
        {
            lblCustomer = new KryptonLabel(); lblLinkedAccount = new KryptonLabel();
            txtSearch = new KryptonTextBox(); lblSearch = new KryptonLabel(); btnSearch = new KryptonButton();
            dgvAccounts = new KryptonDataGridView(); chkIdentityVerified = new KryptonCheckBox();
            btnLink = new KryptonButton(); btnCancel = new KryptonButton(); btnViewProfile = new KryptonButton(); btnInvite = new KryptonButton();
            ((System.ComponentModel.ISupportInitialize)dgvAccounts).BeginInit();
            SuspendLayout();
            Text = "Link Borrower Portal Account"; StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(760, 500); MinimumSize = new Size(700, 440); Font = new Font("Segoe UI", 9.75F);
            lblCustomer.Location = new Point(20, 16); lblCustomer.Size = new Size(700, 25);
            lblLinkedAccount.Location = new Point(20, 48); lblLinkedAccount.Size = new Size(700, 25);
            lblSearch.Location = new Point(20, 78); lblSearch.Size = new Size(280, 22); lblSearch.Values.Text = "Search by name, email, or phone";
            txtSearch.Location = new Point(20, 100); txtSearch.Size = new Size(570, 34);
            btnSearch.Location = new Point(600, 98); btnSearch.Size = new Size(135, 36); btnSearch.Values.Text = "Search";
            btnSearch.Click += btnSearch_Click;
            dgvAccounts.Location = new Point(20, 138); dgvAccounts.Size = new Size(715, 260); dgvAccounts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvAccounts.ReadOnly = true; dgvAccounts.MultiSelect = false; dgvAccounts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAccounts.AutoGenerateColumns = false; dgvAccounts.AllowUserToAddRows = false;
            dgvAccounts.Columns.Add(new KryptonDataGridViewTextBoxColumn { DataPropertyName = "FullName", HeaderText = "Portal account", Name = "colFullName", Width = 190 });
            dgvAccounts.Columns.Add(new KryptonDataGridViewTextBoxColumn { DataPropertyName = "Email", HeaderText = "Email", Name = "colEmail", Width = 210 });
            dgvAccounts.Columns.Add(new KryptonDataGridViewTextBoxColumn { DataPropertyName = "ContactNumber", HeaderText = "Contact number", Name = "colContact", Width = 130 });
            dgvAccounts.Columns.Add(new KryptonDataGridViewTextBoxColumn { DataPropertyName = "CustomerId", HeaderText = "Link", Name = "colLink", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvAccounts.CellFormatting += (s, e) => { if (e.RowIndex >= 0 && dgvAccounts.Columns[e.ColumnIndex].Name == "colLink") e.Value = e.Value == null || e.Value == System.DBNull.Value ? "Not linked" : "This customer"; };
            dgvAccounts.SelectionChanged += dgvAccounts_SelectionChanged;
            chkIdentityVerified.Location = new Point(20, 414); chkIdentityVerified.Size = new Size(430, 26); chkIdentityVerified.Text = "I verified this borrower’s identity before linking."; chkIdentityVerified.CheckedChanged += (s, e) => UpdateLinkButtonState();
            btnViewProfile.Location = new Point(20, 450); btnViewProfile.Size = new Size(180, 36); btnViewProfile.Values.Text = "View Portal Profile"; btnViewProfile.Enabled = false; btnViewProfile.Anchor = AnchorStyles.Bottom | AnchorStyles.Left; btnViewProfile.Click += btnViewProfile_Click;
            btnInvite.Location = new Point(210, 450); btnInvite.Size = new Size(170, 36); btnInvite.Values.Text = "Invite to Portal"; btnInvite.Enabled = false; btnInvite.Anchor = AnchorStyles.Bottom | AnchorStyles.Left; btnInvite.Click += btnInvite_Click;
            btnLink.Location = new Point(580, 450); btnLink.Size = new Size(155, 36); btnLink.Values.Text = "Link Account"; btnLink.Enabled = false; btnLink.Anchor = AnchorStyles.Bottom | AnchorStyles.Right; btnLink.Click += btnLink_Click;
            btnCancel.Location = new Point(470, 450); btnCancel.Size = new Size(100, 36); btnCancel.Values.Text = "Close"; btnCancel.DialogResult = DialogResult.Cancel; btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            Controls.AddRange(new Control[] { lblCustomer, lblLinkedAccount, lblSearch, txtSearch, btnSearch, dgvAccounts, chkIdentityVerified, btnViewProfile, btnInvite, btnCancel, btnLink });
            AcceptButton = btnSearch; CancelButton = btnCancel;
            ((System.ComponentModel.ISupportInitialize)dgvAccounts).EndInit(); ResumeLayout(false);
        }
    }
}

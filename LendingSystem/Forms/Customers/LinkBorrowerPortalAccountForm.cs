using LendingSystem.Managers;
using LendingSystem.Models;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace LendingSystem.Forms.Customers
{
    public partial class LinkBorrowerPortalAccountForm : LendingSystem.Forms.Base.AppForm
    {
        private readonly int customerId;
        private readonly Customer customer;
        private readonly BorrowerPortalAccountManager manager = new BorrowerPortalAccountManager();
        private BorrowerPortalAccount linkedAccount;
        public bool CustomerInformationUpdated { get; private set; }

        public LinkBorrowerPortalAccountForm(Customer customer)
        {
            this.customer = customer ?? throw new ArgumentNullException(nameof(customer));
            customerId = customer.CustomerId;
            InitializeComponent();
            lblCustomer.Text = "Customer: " + customer.Fullname;
            LoadLinkedAccount();
        }

        private void LoadLinkedAccount()
        {
            try
            {
                linkedAccount = manager.GetLinkedAccount(customerId);
                lblLinkedAccount.Text = linkedAccount == null
                    ? "No portal account is linked."
                    : "Linked portal account: " + linkedAccount.Email +
                      (!linkedAccount.IsActive ? " (inactive)" :
                       !linkedAccount.EmailVerifiedAt.HasValue ? " (awaiting email activation)" : " (active, verified)");
                btnInvite.Enabled = linkedAccount == null ||
                    (linkedAccount.IsActive && !linkedAccount.EmailVerifiedAt.HasValue);
                btnInvite.Values.Text = linkedAccount == null ? "Invite to Portal" : "Resend Invitation";
                ShowLinkedAccount();
            }
            catch (Exception ex)
            {
                btnInvite.Enabled = false;
                ShowError(ex, "Unable to load the linked portal account.");
            }
        }

        private void ShowLinkedAccount()
        {
            dgvAccounts.DataSource = linkedAccount == null
                ? null
                : new List<BorrowerPortalAccount> { linkedAccount };

            dgvAccounts.ClearSelection();
            if (dgvAccounts.Rows.Count > 0)
            {
                dgvAccounts.Rows[0].Selected = true;
                dgvAccounts.CurrentCell = dgvAccounts.Rows[0].Cells[0];
            }
            else
            {
                btnViewProfile.Enabled = false;
                btnLink.Enabled = false;
            }
        }

        private void btnInvite_Click(object sender, EventArgs e)
        {
            if (linkedAccount != null && (!linkedAccount.IsActive || linkedAccount.EmailVerifiedAt.HasValue))
                return;

            using (var form = new InviteBorrowerPortalAccountForm(
                customer,
                linkedAccount?.Email,
                resend: linkedAccount != null))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                    LoadLinkedAccount();
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                dgvAccounts.DataSource = manager.Search(customerId, txtSearch.Text);
                dgvAccounts.ClearSelection();
                btnLink.Enabled = false;
                btnViewProfile.Enabled = false;
            }
            catch (Exception ex) { ShowError(ex, "Unable to search portal accounts."); }
        }

        private void dgvAccounts_SelectionChanged(object sender, EventArgs e)
        {
            if (chkIdentityVerified.Checked)
                chkIdentityVerified.Checked = false;

            UpdateLinkButtonState();
            btnViewProfile.Enabled = dgvAccounts.SelectedRows.Count == 1;
        }

        private void UpdateLinkButtonState()
        {
            var account = dgvAccounts.SelectedRows.Count == 1
                ? dgvAccounts.SelectedRows[0].DataBoundItem as BorrowerPortalAccount
                : null;

            bool alreadyLinked = account?.CustomerId == customerId;
            btnLink.Text = alreadyLinked ? "Already Linked" : "Link Account";
            btnLink.Enabled = !alreadyLinked && chkIdentityVerified.Checked && account != null;
        }

        private void btnViewProfile_Click(object sender, EventArgs e)
        {
            if (dgvAccounts.SelectedRows.Count != 1) return;
            var account = dgvAccounts.SelectedRows[0].DataBoundItem as BorrowerPortalAccount;
            if (account == null) return;
            try
            {
                var profile = manager.GetProfile(account.BorrowerAccountId);
                using (var form = new PortalProfileComparisonForm(profile, customer))
                {
                    form.ShowDialog(this);
                    CustomerInformationUpdated |= form.CustomerUpdated;
                }
            }
            catch (Exception ex) { ShowError(ex, "Unable to load the borrower’s portal profile."); }
        }

        private void btnLink_Click(object sender, EventArgs e)
        {
            if (dgvAccounts.SelectedRows.Count != 1) return;
            var account = dgvAccounts.SelectedRows[0].DataBoundItem as BorrowerPortalAccount;
            if (account == null) return;
            try
            {
                manager.Link(account.BorrowerAccountId, customerId, chkIdentityVerified.Checked);
                MessageBox.Show("Portal account linked to the customer.", "Account Linked", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex) { ShowError(ex, "Unable to link the portal account."); }
        }

        private static void ShowError(Exception ex, string fallback)
        {
            MessageBox.Show(ex is ArgumentException || ex is InvalidOperationException || ex is UnauthorizedAccessException
                    ? ex.Message : fallback,
                "Portal Account", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}

using LendingSystem.Managers;
using LendingSystem.Models;
using System;
using System.Windows.Forms;

namespace LendingSystem.Forms.Customers
{
    public partial class InviteBorrowerPortalAccountForm : LendingSystem.Forms.Base.AppForm
    {
        private readonly Customer customer;
        private readonly bool resend;

        public InviteBorrowerPortalAccountForm(Customer customer, string existingEmail = null, bool resend = false)
        {
            this.customer = customer ?? throw new ArgumentNullException(nameof(customer));
            this.resend = resend;
            InitializeComponent();
            lblCustomer.Text = "Customer: " + customer.Fullname;
            lblInfo.Text = resend
                ? "Resend the activation link to the borrower’s verified email address."
                : "Enter the borrower’s email. They will receive a one-time link to verify it and set their own password.";
            txtEmail.Text = existingEmail ?? string.Empty;
            txtEmail.ReadOnly = resend;
            btnSend.Values.Text = resend ? "Resend Invitation" : "Send Invitation";
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            btnSend.Enabled = false;
            try
            {
                var manager = new BorrowerPortalAccountManager();
                if (resend)
                    manager.ResendInvitation(customer.CustomerId);
                else
                    manager.Invite(customer.CustomerId, txtEmail.Text);

                MessageBox.Show("The activation link was sent. The borrower must use it within 30 minutes to set their password.",
                    "Invitation Sent", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex is ArgumentException || ex is InvalidOperationException || ex is UnauthorizedAccessException
                        ? ex.Message
                        : "The account may have been prepared, but the invitation could not be delivered. You can retry it from Manage Customer.",
                    "Portal Invitation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                if (!IsDisposed) btnSend.Enabled = true;
            }
        }
    }
}

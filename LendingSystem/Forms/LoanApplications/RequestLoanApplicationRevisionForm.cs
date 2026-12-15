using System;
using System.Windows.Forms;

namespace LendingSystem.Forms.LoanApplications
{
    public partial class RequestLoanApplicationRevisionForm : LendingSystem.Forms.Base.AppForm
    {
        public string RevisionRemarks => txtRevisionRemarks.Text.Trim();

        public RequestLoanApplicationRevisionForm(int applicationId)
        {
            InitializeComponent();
            lblApplicationReference.Text = "Application #" + applicationId;
            btnSendRequest.Click += btnSendRequest_Click;
        }

        private void btnSendRequest_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(RevisionRemarks))
            {
                MessageBox.Show(this,
                    "Enter the information the borrower needs to update.",
                    "Revision Instructions Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                txtRevisionRemarks.Focus();
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}

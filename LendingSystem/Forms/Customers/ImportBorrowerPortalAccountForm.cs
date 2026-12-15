using LendingSystem.Forms.Base;
using LendingSystem.Managers;
using LendingSystem.Models;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace LendingSystem.Forms.Customers
{
    public partial class ImportBorrowerPortalAccountForm : BufferedForm
    {
        private readonly BorrowerPortalAccountManager _manager =
            new BorrowerPortalAccountManager();

        public BorrowerPortalAccount SelectedAccount { get; private set; }
        public bool IdentityVerified { get; private set; }

        public ImportBorrowerPortalAccountForm()
        {
            InitializeComponent();
            dgvAccounts.SelectionChanged += dgvAccounts_SelectionChanged;
            chkIdentityVerified.CheckedChanged += (sender, args) => UpdateContinueButton();
            btnSearch.Click += btnSearch_Click;
            btnContinue.Click += btnContinue_Click;
            btnCancel.Click += (sender, args) => Close();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim();
            ClearSelection();

            try
            {
                List<BorrowerPortalAccount> accounts =
                    _manager.SearchUnlinkedAccounts(searchText);
                dgvAccounts.DataSource = accounts;
                dgvAccounts.ClearSelection();
                lblResultCount.Values.Text = accounts.Count == 1
                    ? "1 verified, unlinked account found."
                    : accounts.Count + " verified, unlinked accounts found.";
            }
            catch (ArgumentException ex)
            {
                lblResultCount.Values.Text = "Enter at least two characters to search.";
                MessageBox.Show(ex.Message, "Portal Account Search",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception)
            {
                lblResultCount.Values.Text = "Unable to search portal accounts.";
                MessageBox.Show(
                    "Unable to search borrower portal accounts. Please try again.",
                    "Portal Account Search",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void dgvAccounts_SelectionChanged(object sender, EventArgs e)
        {
            chkIdentityVerified.Checked = false;
            SelectedAccount = dgvAccounts.SelectedRows.Count == 1
                ? dgvAccounts.SelectedRows[0].DataBoundItem as BorrowerPortalAccount
                : null;
            chkIdentityVerified.Enabled = SelectedAccount != null;

            if (SelectedAccount == null)
            {
                DisplayAccountProfile(null);
            }
            else
            {
                DisplayAccountProfile(SelectedAccount);
            }

            UpdateContinueButton();
        }

        private void ClearSelection()
        {
            dgvAccounts.ClearSelection();
            SelectedAccount = null;
            chkIdentityVerified.Checked = false;
            chkIdentityVerified.Enabled = false;
            DisplayAccountProfile(null);
            btnContinue.Enabled = false;
        }

        private void DisplayAccountProfile(BorrowerPortalAccount account)
        {
            if (account == null)
            {
                lblProfileTitle.Values.Text = "Select an account above to review its details.";
                lblPortalEmail.Values.Text = "Not provided";
                lblPortalContact.Values.Text = "Not provided";
                lblPortalAddress.Values.Text = "Not provided";
                lblEmploymentStatus.Values.Text = "Not provided";
                lblEmployer.Values.Text = "Not provided";
                lblOccupation.Values.Text = "Not provided";
                lblMonthlyIncome.Values.Text = "Not provided";
                lblEmploymentStartDate.Values.Text = "Not provided";
                return;
            }

            lblProfileTitle.Values.Text = "Borrower profile · " + Display(account.FullName);
            lblPortalEmail.Values.Text = Display(account.Email);
            lblPortalContact.Values.Text = Display(account.ContactNumber);
            lblPortalAddress.Values.Text = Display(account.Address);
            lblEmploymentStatus.Values.Text = Display(account.EmploymentStatus);
            lblEmployer.Values.Text = Display(account.EmployerName);
            lblOccupation.Values.Text = Display(account.Occupation);
            lblMonthlyIncome.Values.Text = FormatIncome(account.MonthlyIncome);
            lblEmploymentStartDate.Values.Text = account.EmploymentStartDate.HasValue
                    ? account.EmploymentStartDate.Value.ToString("MMM d, yyyy")
                    : "Not provided";
        }

        private void UpdateContinueButton()
        {
            btnContinue.Enabled = SelectedAccount != null && chkIdentityVerified.Checked;
        }

        private void btnContinue_Click(object sender, EventArgs e)
        {
            if (SelectedAccount == null || !chkIdentityVerified.Checked)
                return;

            IdentityVerified = true;
            DialogResult = DialogResult.OK;
            Close();
        }

        private static string FormatIncome(decimal? amount)
        {
            return amount.HasValue
                ? amount.Value.ToString("C2", System.Globalization.CultureInfo.GetCultureInfo("en-PH"))
                : "Not provided";
        }

        private static string Display(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? "Not provided" : value.Trim();
        }
    }
}

using LendingSystem.Forms.Base;
using LendingSystem.Forms.Customers.Views;
using LendingSystem.Models;
using LendingSystem.Managers;
using System;
using System.Windows.Forms;
namespace LendingSystem.Forms.Customers
{
    public partial class ManageCustomerForm : BufferedForm
    {
        public ManageCustomerForm()
        {
            InitializeComponent();
        }
        private Customer _customer;
        private readonly CustomerManager _customerManager = new CustomerManager();

        public ManageCustomerForm(Customer customer) : this()
        {
            _customer = customer ??
                throw new ArgumentNullException(nameof(customer));

            lblCustomerName.Text = _customer.Fullname;
            lblStatus.Text = _customer.IsActive
                ? "Status: Active"
                : "Status: Inactive";

            ShowPersonalInformationView();
        }
        private void ShowPersonalInformationView()
        {
            var view = new PersonalInformationView(_customer);

            view.CustomerUpdated += customer =>
            {
                _customer = customer;
                lblCustomerName.Text = customer.Fullname;
            };

            ShowView(view);
        }

        private void ShowView(UserControl view)
        {
            while (panelContent.Controls.Count > 0)
            {
                panelContent.Controls[0].Dispose();
            }

            view.Dock = DockStyle.Fill;
            panelContent.Controls.Add(view);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnEmploymentIncome_Click(object sender, EventArgs e)
        {
            if (panelContent.Controls.Count > 0 &&
         panelContent.Controls[0] is EmploymentIncomeView)
                return;

            if (!ConfirmDiscardChanges())
            {
                RestoreSelectedTab();
                return;
            }

            var view = new EmploymentIncomeView(_customer);

            view.CustomerUpdated += customer =>
            {
                _customer = customer;
            };

            ShowView(view);
        }

        private void btnPersonalInformation_Click(object sender, EventArgs e)
        {
            if (panelContent.Controls.Count > 0 &&
      panelContent.Controls[0] is PersonalInformationView)
                return;

            if (!ConfirmDiscardChanges())
            {
                RestoreSelectedTab();
                return;
            }

            ShowPersonalInformationView();
        }

        private void btnLoanHistory_Click(object sender, EventArgs e)
        {
            if (panelContent.Controls.Count > 0 &&
       panelContent.Controls[0] is LoanHistoryView)
                return;

            if (!ConfirmDiscardChanges())
            {
                RestoreSelectedTab();
                return;
            }

            ShowView(new LoanHistoryView(_customer));
        }

        private void btnPortalAccount_Click(object sender, EventArgs e)
        {
            if (!ConfirmDiscardChanges())
            {
                RestoreSelectedTab();
                return;
            }

            using (var form = new LinkBorrowerPortalAccountForm(_customer))
            {
                form.ShowDialog(this);
                if (form.CustomerInformationUpdated)
                {
                    _customer = _customerManager.GetCustomerById(_customer.CustomerId);
                    lblCustomerName.Text = _customer.Fullname;
                    ShowPersonalInformationView();
                    btnPersonalInformation.Checked = true;
                }
            }
        }
        private bool ConfirmDiscardChanges()
        {
            if (panelContent.Controls.Count == 0)
                return true;

            Control currentView = panelContent.Controls[0];

            bool hasChanges = false;

            if (currentView is PersonalInformationView personal)
                hasChanges = personal.HasUnsavedChanges;

            else if (currentView is EmploymentIncomeView employment)
                hasChanges = employment.HasUnsavedChanges;

            if (!hasChanges)
                return true;

            return MessageBox.Show(
                "You have unsaved changes. Do you want to discard them?",
                "Unsaved Changes",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2
            ) == DialogResult.Yes;
        }
        private void RestoreSelectedTab()
        {
            if (panelContent.Controls.Count == 0)
                return;

            Control currentView = panelContent.Controls[0];

            if (currentView is PersonalInformationView)
                btnPersonalInformation.Checked = true;

            else if (currentView is EmploymentIncomeView)
                btnEmploymentIncome.Checked = true;

            else if (currentView is LoanHistoryView)
                btnLoanHistory.Checked = true;
        }

        private void ManageCustomerForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!ConfirmDiscardChanges())
                e.Cancel = true;
        }
    }
}

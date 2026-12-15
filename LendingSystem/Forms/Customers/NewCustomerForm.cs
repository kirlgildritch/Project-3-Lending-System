using LendingSystem.Forms.Base;
using LendingSystem.Managers;
using LendingSystem.Models;
using LendingSystem.Theme;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
namespace LendingSystem.Forms.Customers
{
    public partial class NewCustomerForm : BufferedForm
    {
        private readonly CustomerManager _customerManager =
    new CustomerManager();

        private List<Customer> _customers = new List<Customer>();
        private int? _selectedCustomerId;
        public NewCustomerForm()
        {
            InitializeComponent();
        }

        private void LoadCustomers()
        {
            try
            {
                bool isActive = cmbCustomerFilter.SelectedIndex == 0;

                string searchText = txtSearchCustomer.Text.Trim();

                _customers = (string.IsNullOrWhiteSpace(searchText)
                    ? _customerManager.GetCustomersByStatus(isActive)
                    : _customerManager.SearchCustomersByName(searchText, isActive))
                    ?? new List<Customer>();

                dgvCustomers.AutoGenerateColumns = false;
                dgvCustomers.DataSource = _customers;

                dgvCustomers.CurrentCell = null;
                dgvCustomers.ClearSelection();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);

                MessageBox.Show(
                    "Unable to load customer records.",
                    "Loading Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void NewCustomerForm_Load(object sender, EventArgs e)
        {
            cmbCustomerFilter.SelectedIndex = 0;

            LoadCustomers();

            BeginInvoke(new Action(() =>
            {
                txtSearchCustomer.Focus();
                dgvCustomers.CurrentCell = null;
                dgvCustomers.ClearSelection();
            }));
        }

        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
            OpenCustomerDetailsForm(new NewCustomerDetailsForm());
        }

        private void btnImportPortalAccount_Click(object sender, EventArgs e)
        {
            using (var importForm = new ImportBorrowerPortalAccountForm())
            {
                IWin32Window owner = panelBackground.FindForm() ?? this;
                if (importForm.ShowDialog(owner) != DialogResult.OK ||
                    importForm.SelectedAccount == null)
                    return;

                OpenCustomerDetailsForm(new NewCustomerDetailsForm(
                    importForm.SelectedAccount,
                    importForm.IdentityVerified));
            }
        }

        private void OpenCustomerDetailsForm(NewCustomerDetailsForm form)
        {
            form.TopLevel = false;
            form.Dock = DockStyle.Fill;

            form.FormClosed += (s, args) =>
            {
                tableMain.Visible = true;
                LoadCustomers();

                if (form.RegisteredCustomerId.HasValue &&
                    !form.WasCreatedFromPortalAccount)
                    OfferPortalInvitation(form.RegisteredCustomerId.Value);
            };

            tableMain.Visible = false;
            panelBackground.Controls.Add(form);

            form.Show();
            form.BringToFront();
        }

        private void OfferPortalInvitation(int customerId)
        {
            if (MessageBox.Show(
                "Would you like to invite this customer to the Borrower Portal now?",
                "Portal Access",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                Customer customer = _customerManager.GetCustomerById(customerId);
                using (var invitation = new InviteBorrowerPortalAccountForm(customer))
                    invitation.ShowDialog();
            }
            catch (Exception)
            {
                MessageBox.Show("The customer was saved, but the portal invitation could not be opened.",
                    "Portal Invitation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgvCustomers_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (dgvCustomers.Columns[e.ColumnIndex].DataPropertyName == "IsActive"
                && e.Value is bool isActive)
            {
                e.Value = isActive ? "Active" : "Inactive";
                e.FormattingApplied = true;
            }
        }

        private void dgvCustomers_SelectionChanged(object sender, EventArgs e)
        {
            Customer customer = dgvCustomers.SelectedRows.Count > 0
       ? dgvCustomers.SelectedRows[0].DataBoundItem as Customer
       : null;

            _selectedCustomerId = customer?.CustomerId;

            btnManageCustomer.Enabled = customer != null;
            btnChangeStatus.Enabled = customer != null;
            btnClear.Enabled = customer != null;

            lblSelection.Text = customer != null
                ? "Selected: " + customer.Fullname
                : "Select a customer to manage their record.";

            btnChangeStatus.Text = customer != null && !customer.IsActive
                ? "Activate"
                : "Deactivate";

            AppTheme.ApplyStatusButtonStyle(
    btnChangeStatus,
    customer == null || customer.IsActive);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            dgvCustomers.CurrentCell = null;
            dgvCustomers.ClearSelection();
            txtSearchCustomer.Focus();
        }

        private void txtSearchCustomer_TextChanged(object sender, EventArgs e)
        {
            LoadCustomers();
        }

        private void cmbCustomerFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCustomerFilter.SelectedIndex >= 0)
                LoadCustomers();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            if (txtSearchCustomer.Text.Length > 0)
                txtSearchCustomer.Clear();
            else
                LoadCustomers();
        }

        private void btnChangeStatus_Click(object sender, EventArgs e)
        {
            if (!_selectedCustomerId.HasValue ||
       dgvCustomers.SelectedRows.Count == 0)
                return;

            var customer = dgvCustomers.SelectedRows[0]
                .DataBoundItem as Customer;

            if (customer == null)
                return;

            bool activate = !customer.IsActive;
            string action = activate ? "activate" : "deactivate";

            var result = MessageBox.Show(
                $"Are you sure you want to {action} {customer.Fullname}?",
                "Confirm " + (activate ? "Activation" : "Deactivation"),
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                if (activate)
                    _customerManager.ActivateCustomer(customer.CustomerId);
                else
                    _customerManager.DeactivateCustomer(customer.CustomerId);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Unable to Proceed",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);

                MessageBox.Show(
                    $"Unable to {action} this customer.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoadCustomers();

            MessageBox.Show(
                $"Customer successfully {action}d.",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnManageCustomer_Click(object sender, EventArgs e)
        {
            if (!_selectedCustomerId.HasValue)
                return;

            try
            {
                var customer = _customerManager.GetCustomerById(
                    _selectedCustomerId.Value);

                if (customer == null)
                {
                    MessageBox.Show("Customer not found.");
                    return;
                }

                var form = new ManageCustomerForm(customer);

                form.TopLevel = false;
                form.Dock = DockStyle.Fill;

                form.FormClosed += (s, args) =>
                {
                    tableMain.Visible = true;
                    LoadCustomers();
                };

                tableMain.Visible = false;
                panelBackground.Controls.Add(form);

                form.Show();
                form.BringToFront();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);

                MessageBox.Show("Unable to open customer details.",
                    "Error", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}

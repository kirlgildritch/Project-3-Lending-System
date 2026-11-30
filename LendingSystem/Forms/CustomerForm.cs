using LendingSystem.Managers;
using LendingSystem.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace LendingSystem.Forms
{
    public partial class CustomerForm : Form
    {
        private readonly CustomerManager customerManager = new CustomerManager();
        public CustomerForm()
        {
            InitializeComponent();
            cmbEmploymentStatus.Items.Add("Employed");
            cmbEmploymentStatus.Items.Add("Self-Employed");
            cmbEmploymentStatus.Items.Add("Unemployed");
            cmbEmploymentStatus.Items.Add("Retired");

            

            cmbCustomerFilter.Items.Add("Active Customers");
            cmbCustomerFilter.Items.Add("Inactive Customers");

            cmbCustomerFilter.SelectedIndex = 0;

            
        }
      
        private void btnLoadCustomers_Click(object sender, EventArgs e)
        {
            LoadCustomers();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {

            txtSearchCustomer.Clear();
            LoadCustomers();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                bool isActive = cmbCustomerFilter.SelectedIndex == 0;
                dgvCustomers.DataSource =
                    customerManager.SearchCustomersByName(txtSearchCustomer.Text, isActive);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Search Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private void btnSaveCustomer_Click(object sender, EventArgs e)
        {
            try
            {
                Customer customer = new Customer
                {
                    Fullname = txtFullname.Text.Trim(),
                    Address = txtAddress.Text.Trim(),
                    ContactNumber = txtContactNumber.Text.Trim(),
                    EmploymentStatus = cmbEmploymentStatus.SelectedItem?.ToString(),
                    IsActive = true
                };

                customerManager.AddCustomer(customer);

                MessageBox.Show(
                    "Customer successfully added!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                btnLoadCustomers_Click(sender, e);

                txtFullname.Clear();
                txtAddress.Clear();
                txtContactNumber.Clear();
                cmbEmploymentStatus.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Unable to Save Customer",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }

     
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvCustomers.CurrentRow == null)
                {
                    MessageBox.Show("Please select a customer first.");
                    return;
                }

                int customerId = Convert.ToInt32(
                    dgvCustomers.CurrentRow.Cells["CustomerId"].Value
                );

                Customer customer = new Customer
                {
                    CustomerId = customerId,
                    Fullname = txtFullname.Text.Trim(),
                    Address = txtAddress.Text.Trim(),
                    ContactNumber = txtContactNumber.Text.Trim(),
                    EmploymentStatus = cmbEmploymentStatus.SelectedItem?.ToString(),
                    IsActive = Convert.ToBoolean(
                        dgvCustomers.CurrentRow.Cells["IsActive"].Value
                    )
                };

                customerManager.UpdateCustomer(customer);

                MessageBox.Show(
                    "Customer successfully updated!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                btnLoadCustomers_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Update Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];

            txtFullname.Text = row.Cells["FullName"].Value?.ToString();
            txtAddress.Text = row.Cells["Address"].Value?.ToString();
            txtContactNumber.Text = row.Cells["ContactNumber"].Value?.ToString();

            cmbEmploymentStatus.SelectedItem =
                row.Cells["EmploymentStatus"].Value?.ToString();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvCustomers.CurrentRow == null)
                {
                    MessageBox.Show("Please select a customer first.");
                    return;
                }

                int customerId = Convert.ToInt32(
                    dgvCustomers.CurrentRow.Cells["CustomerId"].Value
                );

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to deactivate this customer?",
                    "Confirm Deactivation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    customerManager.DeactivateCustomer(customerId);

                    MessageBox.Show(
                        "Customer successfully deactivated!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    btnLoadCustomers_Click(sender, e);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Deactivation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private void CustomerForm_Load(object sender, EventArgs e)
        {
            LoadCustomers();
        }
        private void LoadCustomers()
        {
            LoadCustomersByStatus();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtFullname.Clear();
            txtAddress.Clear();
            txtContactNumber.Clear();

            cmbEmploymentStatus.SelectedIndex = -1;

            dgvCustomers.ClearSelection();

            dgvCustomers.CurrentCell = null;

        }

        private void txtSearchCustomer_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnSearch_Click(sender, e);
                e.SuppressKeyPress = true;
            }
        }

        private void LoadCustomersByStatus()
        {
            try
            {
                bool isActive = cmbCustomerFilter.SelectedIndex == 0;

                dgvCustomers.DataSource =
                    customerManager.GetCustomersByStatus(isActive);

                dgvCustomers.Columns["CustomerId"].HeaderText = "Customer ID";
                dgvCustomers.Columns["FullName"].HeaderText = "Full Name";
                dgvCustomers.Columns["ContactNumber"].HeaderText = "Contact Number";
                dgvCustomers.Columns["EmploymentStatus"].HeaderText = "Employment Status";

                dgvCustomers.Columns["IsActive"].Visible = false;
                dgvCustomers.Columns["CreatedAt"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading customers: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void cmbCustomerFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadCustomersByStatus();
        }

        private void btnActiveCustomer_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvCustomers.CurrentRow == null)
                {
                    MessageBox.Show("Please select a customer first.");
                    return;
                }

                int customerId = Convert.ToInt32(
                    dgvCustomers.CurrentRow.Cells["CustomerId"].Value
                );

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to activate this customer?",
                    "Confirm Activation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    customerManager.ActivateCustomer(customerId);

                    MessageBox.Show(
                        "Customer successfully activated!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    LoadCustomers();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Activation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }
    }
}

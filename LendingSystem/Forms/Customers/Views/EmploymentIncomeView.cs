using LendingSystem.Managers;
using LendingSystem.Models;
using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
namespace LendingSystem.Forms.Customers.Views
{

    public partial class EmploymentIncomeView : UserControl
    {
        private string[] _originalValues;

        public bool HasUnsavedChanges =>
            _originalValues != null &&
            !_originalValues.SequenceEqual(GetCurrentValues());
        private readonly CustomerManager _customerManager =
    new CustomerManager();

        public event Action<Customer> CustomerUpdated;
        private Customer _customer;
        public EmploymentIncomeView()
        {
            InitializeComponent();
        }
        private string[] GetCurrentValues()
        {
            return new string[]
            {
        cmbEmploymentStatus.SelectedItem as string,
        txtEmployerName.Text,
        txtOccupation.Text,
        txtMonthlyIncome.Text,

        dtpEmploymentStartDate.Checked
            ? dtpEmploymentStartDate.Value.ToString("yyyy-MM-dd")
            : null
            };
        }
        public EmploymentIncomeView(Customer customer) : this()
        {
            _customer = customer ??
                throw new ArgumentNullException(nameof(customer));

            LoadEmploymentInformation();
        }
        private void LoadEmploymentInformation()
        {
            cmbEmploymentStatus.SelectedItem =
                _customer.EmploymentStatus;

            txtEmployerName.Text = _customer.EmployerName ?? "";
            txtOccupation.Text = _customer.Occupation ?? "";

            txtMonthlyIncome.Text = _customer.MonthlyIncome?
                .ToString("N2", CultureInfo.CurrentCulture) ?? "";

            dtpEmploymentStartDate.Value =
                _customer.EmploymentStartDate ?? DateTime.Today;

            dtpEmploymentStartDate.Checked =
                _customer.EmploymentStartDate.HasValue;

            ApplyEmploymentRules();
            _originalValues = GetCurrentValues();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            LoadEmploymentInformation();
        }

        private void ApplyEmploymentRules()
        {
            string status = cmbEmploymentStatus.SelectedItem as string;

            bool isEmployed = status == "Employed";
            bool isSelfEmployed = status == "Self-Employed";
            bool isRetired = status == "Retired";

            txtEmployerName.Enabled = isEmployed || isSelfEmployed;
            txtOccupation.Enabled = isEmployed || isSelfEmployed || isRetired;
            dtpEmploymentStartDate.Enabled = isEmployed || isSelfEmployed;
            txtMonthlyIncome.Enabled = true;

            lblEmployerName.Text = isEmployed
                ? "Employer Name *" : "Employer Name";

            lblOccupation.Text = isEmployed || isSelfEmployed
                ? "Occupation *" : "Occupation";

            lblMonthlyIncome.Text = isEmployed || isSelfEmployed
                ? "Monthly Income (₱) *" : "Monthly Income (₱)";

            lblEmploymentStartDate.Text = isEmployed
                ? "Employment Start Date *" : "Employment Start Date";

            if (!txtEmployerName.Enabled)
                txtEmployerName.Clear();

            if (!txtOccupation.Enabled)
                txtOccupation.Clear();

            if (!dtpEmploymentStartDate.Enabled)
                dtpEmploymentStartDate.Checked = false;

        }

        private void cmbEmploymentStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyEmploymentRules();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_customer == null)
                return;

            decimal? monthlyIncome = null;

            if (!string.IsNullOrWhiteSpace(txtMonthlyIncome.Text))
            {
                if (!decimal.TryParse(
                    txtMonthlyIncome.Text,
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture,
                    out decimal income))
                {
                    MessageBox.Show("Enter a valid monthly income.",
                        "Validation Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtMonthlyIncome.Focus();
                    return;
                }

                monthlyIncome = income;
            }

            Customer updatedCustomer;
            try
            {
                updatedCustomer = _customerManager.GetCustomerById(
                    _customer.CustomerId);

                if (updatedCustomer == null)
                    throw new InvalidOperationException("Customer not found.");

                updatedCustomer.EmploymentStatus =
                    cmbEmploymentStatus.SelectedItem as string;

                updatedCustomer.EmployerName = txtEmployerName.Enabled
                    ? txtEmployerName.Text.Trim() : null;

                updatedCustomer.Occupation = txtOccupation.Enabled
                    ? txtOccupation.Text.Trim() : null;

                updatedCustomer.MonthlyIncome = monthlyIncome;

                updatedCustomer.EmploymentStartDate =
                    dtpEmploymentStartDate.Enabled &&
                    dtpEmploymentStartDate.Checked
                        ? (DateTime?)dtpEmploymentStartDate.Value.Date
                        : null;

                _customerManager.UpdateEmploymentInformation(updatedCustomer);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Update Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.GetType().Name);

                MessageBox.Show("Unable to update employment information.",
                    "Update Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            bool reloaded = TryReloadSavedCustomer(ref updatedCustomer);
            _customer = updatedCustomer;
            LoadEmploymentInformation();
            CustomerUpdated?.Invoke(_customer);

            MessageBox.Show(
                reloaded
                    ? "Employment information successfully updated."
                    : "Employment information was saved, but the latest values could not be reloaded. Your changes are retained.",
                reloaded ? "Success" : "Saved with Warning",
                MessageBoxButtons.OK,
                reloaded ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }

        private bool TryReloadSavedCustomer(ref Customer updatedCustomer)
        {
            try
            {
                Customer persistedCustomer = _customerManager.GetCustomerById(
                    updatedCustomer.CustomerId);

                if (persistedCustomer == null)
                    return false;

                updatedCustomer = persistedCustomer;
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.GetType().Name);
                return false;
            }
        }
    }
}

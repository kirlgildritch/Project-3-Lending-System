using LendingSystem.Managers;
using LendingSystem.Models;
using System;
using System.Linq;
using System.Windows.Forms;
namespace LendingSystem.Forms.Customers.Views
{
    public partial class PersonalInformationView : UserControl
    {
        private string[] _originalValues;

        public bool HasUnsavedChanges =>
            _originalValues != null &&
            !_originalValues.SequenceEqual(GetCurrentValues());

        private readonly CustomerManager _customerManager =
    new CustomerManager();

        public event Action<Customer> CustomerUpdated;
        private Customer _customer;
        public PersonalInformationView()
        {
            InitializeComponent();
        }

        private string[] GetCurrentValues()
        {
            return new string[]
            {
        txtFirstName.Text,
        txtMiddleName.Text,
        txtLastName.Text,
        txtContactNumber.Text,
        txtAddress.Text,
        cmbIdentificationType.SelectedItem as string,
        txtIdentificationNumber.Text,
        txtOtherIdentificationType.Text,
        cmbCustomerClassification.SelectedItem as string
            };
        }
        public PersonalInformationView(Customer customer) : this()
        {
            _customer = customer ??
                throw new ArgumentNullException(nameof(customer));

            LoadCustomerInformation();
        }



        private void LoadCustomerInformation()
        {
            txtFirstName.Text = _customer.FirstName ?? "";
            txtMiddleName.Text = _customer.MiddleName ?? "";
            txtLastName.Text = _customer.LastName ?? "";
            txtContactNumber.Text = _customer.ContactNumber ?? "";
            txtAddress.Text = _customer.Address ?? "";

            txtIdentificationNumber.Text =
                _customer.IdentificationNumber ?? "";

            cmbCustomerClassification.SelectedItem =
                _customer.CustomerClassification ?? "Regular";

            string idType = _customer.IdentificationType;

            if (string.IsNullOrWhiteSpace(idType))
            {
                cmbIdentificationType.SelectedItem = "None";
                txtOtherIdentificationType.Clear();
            }
            else if (cmbIdentificationType.Items.Contains(idType)
                && idType != "Other")
            {
                cmbIdentificationType.SelectedItem = idType;
                txtOtherIdentificationType.Clear();
            }
            else
            {
                cmbIdentificationType.SelectedItem = "Other";
                txtOtherIdentificationType.Text = idType;
            }

            bool isOther =
                cmbIdentificationType.SelectedItem as string == "Other";

            lblOtherIdentificationType.Visible = isOther;
            txtOtherIdentificationType.Visible = isOther;

            txtIdentificationNumber.Enabled =
                cmbIdentificationType.SelectedItem as string != "None";

            _originalValues = GetCurrentValues();
        }

        private void cmbIdentificationType_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedType =
    cmbIdentificationType.SelectedItem as string;

            bool isOther = selectedType == "Other";
            bool hasIdentification =
                !string.IsNullOrEmpty(selectedType)
                && selectedType != "None";

            lblOtherIdentificationType.Visible = isOther;
            txtOtherIdentificationType.Visible = isOther;

            txtIdentificationNumber.Enabled = hasIdentification;

            if (!isOther)
                txtOtherIdentificationType.Clear();

            if (!hasIdentification)
                txtIdentificationNumber.Clear();

            lblIdentificationNumber.Text = hasIdentification
                ? "Identification Number *"
                : "Identification Number";
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            LoadCustomerInformation();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_customer == null)
                return;

            string idType = cmbIdentificationType.SelectedItem as string;

            if (idType == "Other")
            {
                idType = txtOtherIdentificationType.Text.Trim();

                if (string.IsNullOrWhiteSpace(idType))
                {
                    MessageBox.Show("Please specify the identification type.");
                    txtOtherIdentificationType.Focus();
                    return;
                }
            }
            else if (idType == "None")
            {
                idType = null;
            }

            Customer updatedCustomer;
            try
            {
                updatedCustomer = _customerManager.GetCustomerById(
                    _customer.CustomerId);

                if (updatedCustomer == null)
                    throw new InvalidOperationException("Customer not found.");

                updatedCustomer.FirstName = txtFirstName.Text.Trim();
                updatedCustomer.MiddleName = string.IsNullOrWhiteSpace(txtMiddleName.Text)
                    ? null
                    : txtMiddleName.Text.Trim();
                updatedCustomer.LastName = txtLastName.Text.Trim();
                updatedCustomer.ContactNumber = txtContactNumber.Text.Trim();
                updatedCustomer.Address = txtAddress.Text.Trim();
                updatedCustomer.IdentificationType = idType;

                updatedCustomer.IdentificationNumber = idType == null
                    ? null
                    : txtIdentificationNumber.Text.Trim();

                updatedCustomer.CustomerClassification =
                    cmbCustomerClassification.SelectedItem as string
                    ?? updatedCustomer.CustomerClassification;

                _customerManager.UpdatePersonalInformation(updatedCustomer);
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

                MessageBox.Show("Unable to update customer information.",
                    "Update Error", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            bool reloaded = TryReloadSavedCustomer(ref updatedCustomer);
            _customer = updatedCustomer;
            LoadCustomerInformation();
            CustomerUpdated?.Invoke(_customer);

            MessageBox.Show(
                reloaded
                    ? "Customer information successfully updated."
                    : "Customer information was saved, but the latest values could not be reloaded. Your changes are retained.",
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

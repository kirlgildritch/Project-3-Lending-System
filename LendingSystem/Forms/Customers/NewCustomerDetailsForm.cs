using LendingSystem.Forms.Base;
using LendingSystem.Managers;
using LendingSystem.Models;
using System;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace LendingSystem.Forms.Customers
{
    public partial class NewCustomerDetailsForm : BufferedForm
    {
        private static readonly Regex MonthlyIncomePattern = new Regex(
            @"^[+-]?(?:[0-9]+|[0-9]{1,3}(?:,[0-9]{3})+)(?:\.[0-9]+)?$",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

        private readonly CustomerManager _customerManager = new CustomerManager();
        private readonly BorrowerPortalAccountManager _portalAccountManager =
            new BorrowerPortalAccountManager();
        private bool _isSaving;
        private int? _borrowerAccountId;
        private bool _portalIdentityVerified;
        internal int? RegisteredCustomerId { get; private set; }
        internal bool WasCreatedFromPortalAccount => _borrowerAccountId.HasValue;

        public NewCustomerDetailsForm()
        {
            InitializeComponent();

            cmbCustomerClassification.SelectedItem = "Regular";
            cmbIdentificationType.SelectedIndex = 0;
            cmbEmploymentStatus.SelectedIndexChanged += cmbEmploymentStatus_SelectedIndexChanged;
            cmbIdentificationType.SelectedIndexChanged += cmbIdentificationType_SelectedIndexChanged;
            txtIdentificationNumber.TextChanged += IdentificationDetails_TextChanged;
            txtOtherIdentificationType.TextChanged += IdentificationDetails_TextChanged;

            UpdateEmploymentFieldStates();
            UpdateIdentificationFieldStates();
        }

        internal NewCustomerDetailsForm(Customer initialValues) : this()
        {
            PopulateInitialValues(initialValues);
        }

        internal NewCustomerDetailsForm(
            BorrowerPortalAccount account,
            bool identityVerified) : this()
        {
            if (account == null)
                throw new ArgumentNullException(nameof(account));

            _borrowerAccountId = account.BorrowerAccountId;
            _portalIdentityVerified = identityVerified;
            PopulateInitialValues(new Customer
            {
                FirstName = account.FirstName,
                MiddleName = account.MiddleName,
                LastName = account.LastName,
                ContactNumber = account.ContactNumber,
                Address = account.Address,
                EmploymentStatus = account.EmploymentStatus,
                EmployerName = account.EmployerName,
                Occupation = account.Occupation,
                MonthlyIncome = account.MonthlyIncome,
                EmploymentStartDate = account.EmploymentStartDate
            });

            lblTitle.Values.Text = "Add Customer";
            lblDescription.AutoSize = true;
            lblDescription.Values.Text =
                "Review portal details and complete any required customer fields.";
            btnSave.Values.Text = "Create & Link";
        }

        private void PopulateInitialValues(Customer initialValues)
        {
            if (initialValues == null)
                return;

            StartPosition = FormStartPosition.CenterParent;
            txtFirstName.Text = initialValues.FirstName;
            txtMiddleName.Text = initialValues.MiddleName;
            txtLastName.Text = initialValues.LastName;
            txtContactNumber.Text = initialValues.ContactNumber;
            txtAddress.Text = initialValues.Address;
            cmbEmploymentStatus.SelectedItem = initialValues.EmploymentStatus;
            if (txtEmployerName.Enabled)
                txtEmployerName.Text = initialValues.EmployerName;
            if (txtOccupation.Enabled)
                txtOccupation.Text = initialValues.Occupation;
            txtMonthlyIncome.Text = initialValues.MonthlyIncome?.ToString(CultureInfo.InvariantCulture);

            if (dtpEmploymentStartDate.Enabled && initialValues.EmploymentStartDate.HasValue)
            {
                dtpEmploymentStartDate.Value = initialValues.EmploymentStartDate.Value.Date;
                dtpEmploymentStartDate.Checked = true;
            }
        }

        private void cmbEmploymentStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateEmploymentFieldStates();
        }

        private void UpdateEmploymentFieldStates()
        {
            string status = cmbEmploymentStatus.SelectedItem as string;
            bool employed = string.Equals(status, "Employed", StringComparison.OrdinalIgnoreCase);
            bool selfEmployed = string.Equals(status, "Self-Employed", StringComparison.OrdinalIgnoreCase);
            bool retired = string.Equals(status, "Retired", StringComparison.OrdinalIgnoreCase);

            SetEmploymentField(txtEmployerName, lblEmployerName, "Employer Name", employed || selfEmployed, employed);
            SetEmploymentField(
                txtOccupation,
                lblOccupation,
                "Occupation",
                employed || selfEmployed || retired,
                employed || selfEmployed);

            txtMonthlyIncome.Enabled = true;
            SetRequiredLabel(lblMonthlyIncome, "Monthly Income (₱)", employed || selfEmployed);

            bool employmentDateApplies = employed || selfEmployed;
            dtpEmploymentStartDate.Enabled = employmentDateApplies;
            SetRequiredLabel(lblEmploymentStartDate, "Employment Start Date", employed);
            if (!employmentDateApplies)
            {
                dtpEmploymentStartDate.Checked = false;
                dtpEmploymentStartDate.Value = DateTime.Today;
            }
        }

        private void cmbIdentificationType_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateIdentificationFieldStates();
        }

        private void IdentificationDetails_TextChanged(object sender, EventArgs e)
        {
            UpdateIdentificationFieldStates();
        }

        private void UpdateIdentificationFieldStates()
        {
            string selectedType = cmbIdentificationType.SelectedItem as string;
            bool otherSelected = string.Equals(selectedType, "Other", StringComparison.Ordinal);

            txtOtherIdentificationType.Enabled = otherSelected;
            txtOtherIdentificationType.Visible = otherSelected;
            txtOtherIdentificationType.Height = otherSelected ? 34 : 1;
            lblOtherIdentificationType.Visible = otherSelected;
            tablePersonal.RowStyles[7].Height = otherSelected ? 40F : 0F;
            if (!otherSelected)
            {
                txtOtherIdentificationType.Clear();
            }

            bool identificationStarted =
                (!string.IsNullOrWhiteSpace(selectedType) && selectedType.Length > 0) ||
                !string.IsNullOrWhiteSpace(txtOtherIdentificationType.Text) ||
                !string.IsNullOrWhiteSpace(txtIdentificationNumber.Text);

            SetRequiredLabel(lblIdentificationType, "Identification Type", identificationStarted);
            SetRequiredLabel(lblIdentificationNumber, "Identification Number", identificationStarted);
            tablePersonal.PerformLayout();
        }

        private static void SetEmploymentField(
            Control field,
            Krypton.Toolkit.KryptonLabel label,
            string caption,
            bool enabled,
            bool required)
        {
            field.Enabled = enabled;
            label.Enabled = enabled;
            SetRequiredLabel(label, caption, enabled && required);
            if (!enabled)
            {
                field.Text = string.Empty;
            }
        }

        private static void SetRequiredLabel(
            Krypton.Toolkit.KryptonLabel label,
            string caption,
            bool required)
        {
            label.Values.Text = required ? caption + " *" : caption;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_isSaving)
            {
                return;
            }

            _isSaving = true;
            btnSave.Enabled = false;

            try
            {
                if (!TryReadMonthlyIncome(out decimal? monthlyIncome))
                {
                    MessageBox.Show(
                        "Enter a valid monthly income, such as 15,000.00.",
                        "Invalid Input",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtMonthlyIncome.Focus();
                    return;
                }

                Customer customer = new Customer
                {
                    FirstName = txtFirstName.Text,
                    MiddleName = txtMiddleName.Text,
                    LastName = txtLastName.Text,
                    ContactNumber = txtContactNumber.Text,
                    Address = txtAddress.Text,
                    IdentificationType = GetIdentificationTypeForSave(),
                    IdentificationNumber = NullIfWhiteSpace(txtIdentificationNumber.Text),
                    CustomerClassification = cmbCustomerClassification.SelectedItem as string,
                    EmploymentStatus = cmbEmploymentStatus.SelectedItem as string,
                    EmployerName = NullIfWhiteSpace(txtEmployerName.Text),
                    Occupation = NullIfWhiteSpace(txtOccupation.Text),
                    MonthlyIncome = monthlyIncome,
                    EmploymentStartDate = dtpEmploymentStartDate.Checked
                        ? (DateTime?)dtpEmploymentStartDate.Value.Date
                        : null,
                    IsActive = true
                };

                if (_borrowerAccountId.HasValue)
                {
                    _portalAccountManager.CreateCustomerFromAccount(
                        _borrowerAccountId.Value,
                        customer,
                        _portalIdentityVerified);
                }
                else
                {
                    _customerManager.AddCustomer(customer);
                }
                RegisteredCustomerId = customer.CustomerId;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                FocusInvalidField(ex.ParamName);
                return;
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "Unable to save the customer. Please check the information and try again.",
                    "Saving Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }
            finally
            {
                _isSaving = false;
                if (!IsDisposed && !btnSave.IsDisposed)
                {
                    btnSave.Enabled = true;
                }
            }

            MessageBox.Show(
                "Customer successfully registered!",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            Close();
        }

        private bool TryReadMonthlyIncome(out decimal? monthlyIncome)
        {
            monthlyIncome = null;
            string value = txtMonthlyIncome.Text.Trim();
            if (value.Length == 0)
            {
                return true;
            }

            if (!MonthlyIncomePattern.IsMatch(value) ||
                !decimal.TryParse(
                    value,
                    NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands,
                    CultureInfo.InvariantCulture,
                    out decimal parsed))
            {
                return false;
            }

            monthlyIncome = parsed;
            return true;
        }

        private string GetIdentificationTypeForSave()
        {
            string selectedType = cmbIdentificationType.SelectedItem as string;
            if (string.Equals(selectedType, "Other", StringComparison.Ordinal))
            {
                return NullIfWhiteSpace(txtOtherIdentificationType.Text) ?? "Other";
            }

            return NullIfWhiteSpace(selectedType);
        }

        private static string NullIfWhiteSpace(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        private void FocusInvalidField(string parameterName)
        {
            switch (parameterName)
            {
                case nameof(Customer.FirstName):
                    txtFirstName.Focus();
                    break;
                case nameof(Customer.MiddleName):
                    txtMiddleName.Focus();
                    break;
                case nameof(Customer.LastName):
                    txtLastName.Focus();
                    break;
                case nameof(Customer.ContactNumber):
                    txtContactNumber.Focus();
                    break;
                case nameof(Customer.Address):
                    txtAddress.Focus();
                    break;
                case nameof(Customer.IdentificationType):
                    if (string.Equals(cmbIdentificationType.SelectedItem as string, "Other", StringComparison.Ordinal))
                    {
                        txtOtherIdentificationType.Focus();
                    }
                    else
                    {
                        cmbIdentificationType.Focus();
                    }
                    break;
                case nameof(Customer.IdentificationNumber):
                    txtIdentificationNumber.Focus();
                    break;
                case nameof(Customer.EmploymentStatus):
                    cmbEmploymentStatus.Focus();
                    break;
                case nameof(Customer.EmployerName):
                    txtEmployerName.Focus();
                    break;
                case nameof(Customer.Occupation):
                    txtOccupation.Focus();
                    break;
                case nameof(Customer.MonthlyIncome):
                    txtMonthlyIncome.Focus();
                    break;
                case nameof(Customer.EmploymentStartDate):
                    dtpEmploymentStartDate.Focus();
                    break;
                case nameof(Customer.CustomerClassification):
                    cmbCustomerClassification.Focus();
                    break;
                default:
                    txtFirstName.Focus();
                    break;
            }
        }
    }
}

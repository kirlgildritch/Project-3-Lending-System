using LendingSystem.Models;
using LendingSystem.Managers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace LendingSystem.Forms.Customers
{
    public partial class PortalProfileComparisonForm : LendingSystem.Forms.Base.AppForm
    {
        private readonly int customerId;
        private readonly BorrowerPortalAccount portal;
        public bool CustomerUpdated { get; private set; }

        public PortalProfileComparisonForm(BorrowerPortalAccount portal, Customer customer)
        {
            if (portal == null) throw new ArgumentNullException(nameof(portal));
            if (customer == null) throw new ArgumentNullException(nameof(customer));
            this.portal = portal;
            customerId = customer.CustomerId;
            InitializeComponent();
            lblTitle.Text = "Portal profile for " + portal.FullName;
            lblNote.Text = "Select only the changed values confirmed by the borrower. Accepted fields are validated before updating the customer record.";
            AddRow(CustomerPortalField.FirstName, "First name", portal.FirstName, customer.FirstName);
            AddRow(CustomerPortalField.MiddleName, "Middle name", portal.MiddleName, customer.MiddleName);
            AddRow(CustomerPortalField.LastName, "Last name", portal.LastName, customer.LastName);
            AddRow(null, "Portal email", portal.Email, "Not stored in customer record");
            AddRow(CustomerPortalField.ContactNumber, "Contact number", portal.ContactNumber, customer.ContactNumber);
            AddRow(CustomerPortalField.Address, "Address", portal.Address, customer.Address);
            AddRow(CustomerPortalField.EmploymentStatus, "Employment status", portal.EmploymentStatus, customer.EmploymentStatus);
            AddRow(CustomerPortalField.EmployerName, "Employer", portal.EmployerName, customer.EmployerName);
            AddRow(CustomerPortalField.Occupation, "Occupation", portal.Occupation, customer.Occupation);
            AddRow(CustomerPortalField.MonthlyIncome, "Monthly income", FormatAmount(portal.MonthlyIncome), FormatAmount(customer.MonthlyIncome), portal.MonthlyIncome == customer.MonthlyIncome);
            AddRow(CustomerPortalField.EmploymentStartDate, "Employment start date", FormatDate(portal.EmploymentStartDate), FormatDate(customer.EmploymentStartDate), portal.EmploymentStartDate?.Date == customer.EmploymentStartDate?.Date);
            UpdateAcceptButton();
        }

        private void AddRow(CustomerPortalField? field, string name, string portalValue, string customerValue, bool? matches = null)
        {
            portalValue = Display(portalValue);
            customerValue = Display(customerValue);
            bool changed = matches ?? !string.Equals(portalValue, customerValue, StringComparison.OrdinalIgnoreCase);
            int rowIndex = dgvComparison.Rows.Add(false, name, portalValue, customerValue);
            DataGridViewRow row = dgvComparison.Rows[rowIndex];
            row.Tag = field;
            row.Cells[0].ReadOnly = !field.HasValue || !changed;
            if (!changed) row.Cells[0].Value = false;
        }

        private static string Display(string value) => string.IsNullOrWhiteSpace(value) ? "Not provided" : value.Trim();

        private void dgvComparison_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvComparison.IsCurrentCellDirty)
                dgvComparison.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void dgvComparison_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == 0) UpdateAcceptButton();
        }

        private void UpdateAcceptButton()
        {
            btnAcceptChanges.Enabled = dgvComparison.Rows.Cast<DataGridViewRow>()
                .Any(row => row.Cells[0].Value is bool selected && selected && row.Tag is CustomerPortalField);
        }

        private void btnAcceptChanges_Click(object sender, EventArgs e)
        {
            try
            {
                var fields = new List<CustomerPortalField>();
                foreach (DataGridViewRow row in dgvComparison.Rows)
                    if (row.Cells[0].Value is bool selected && selected && row.Tag is CustomerPortalField field)
                        fields.Add(field);

                var values = new Customer
                {
                    CustomerId = customerId, FirstName = portal.FirstName,
                    MiddleName = portal.MiddleName, LastName = portal.LastName,
                    ContactNumber = portal.ContactNumber, Address = portal.Address,
                    EmploymentStatus = portal.EmploymentStatus, EmployerName = portal.EmployerName,
                    Occupation = portal.Occupation, MonthlyIncome = portal.MonthlyIncome,
                    EmploymentStartDate = portal.EmploymentStartDate
                };
                new CustomerManager().ApplyPortalProfileChanges(customerId, values, fields);
                CustomerUpdated = true;
                MessageBox.Show("Selected portal changes were reviewed and applied to the customer record.",
                    "Customer Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex is ArgumentException || ex is InvalidOperationException || ex is UnauthorizedAccessException
                        ? ex.Message : "Unable to apply the selected changes. Please try again.",
                    "Update Customer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private static string FormatAmount(decimal? value)
        {
            return value.HasValue
                ? "₱" + value.Value.ToString("N2", CultureInfo.InvariantCulture)
                : "Not provided";
        }

        private static string FormatDate(DateTime? value)
        {
            return value.HasValue ? value.Value.ToString("MMM d, yyyy") : "Not provided";
        }
    }
}

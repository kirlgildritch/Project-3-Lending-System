using LendingSystem.Models;
using Krypton.Toolkit;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;

namespace LendingSystem.Forms
{
    public partial class CustomerDetailsForm : Form
    {
        private Customer _workingCustomer;

        public Customer CustomerResult { get; private set; }
        public event EventHandler SaveRequested;
        public event EventHandler CancelRequested;

        public CustomerDetailsForm()
        {
            InitializeComponent();

            StyleSaveButton();
            StyleDarkDropdown(cmbEmploymentStatus);
            StyleDarkDropdown(cmbCustomerClassification);
            ApplyRoundedCorners(panelCard, 16);
            panelCard.Resize += (sender, args) => ApplyRoundedCorners(panelCard, 16);
            StyleFieldLabels();

            cmbEmploymentStatus.Items.AddRange(new object[]
            {
                "Employed", "Self-Employed", "Unemployed", "Retired"
            });
            cmbCustomerClassification.Items.AddRange(new object[]
            {
                "Regular", "VIP", "Blacklisted"
            });
            InitializeForCustomer(null);
        }

        private static void StyleDarkDropdown(KryptonComboBox comboBox)
        {
            Color input = Color.FromArgb(15, 23, 42);
            comboBox.Font = new Font("Segoe UI", 9F);
            comboBox.StateCommon.ComboBox.Back.Color1 = input;
            comboBox.StateCommon.ComboBox.Content.Color1 = Color.White;
            comboBox.StateCommon.ComboBox.Border.Color1 = Color.FromArgb(71, 85, 105);
            comboBox.StateCommon.ComboBox.Border.Rounding = 5F;
        }

        public void InitializeForCustomer(Customer customer)
        {
            _workingCustomer = CopyCustomer(customer) ?? new Customer
            {
                IsActive = true,
                CustomerClassification = "Regular"
            };
            CustomerResult = null;
            PopulateFields(_workingCustomer);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            CustomerResult = null;
            EventHandler handler = CancelRequested;
            if (handler != null)
                handler(this, EventArgs.Empty);
        }

        private void StyleFieldLabels()
        {
            Label[] labels =
            {
                lblFullName, lblAddress, lblIdentificationType, lblEmployerName,
                lblMonthlyIncome, lblContactNumber, lblIdentificationNumber,
                lblOccupation, lblEmploymentStatus, lblEmploymentStartDate,
                lblCustomerClassification
            };

            foreach (Label label in labels)
            {
                label.Dock = DockStyle.Fill;
                label.BackColor = Color.Transparent;
                label.ForeColor = Color.FromArgb(226, 232, 240);
                label.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
                label.TextAlign = ContentAlignment.MiddleLeft;
            }
        }

        private void StyleSaveButton()
        {
            Color primaryBlue = Color.FromArgb(37, 99, 235);
            Color hoverBlue = Color.FromArgb(29, 78, 216);

            btnSave.StateCommon.Back.Color1 = primaryBlue;
            btnSave.StateCommon.Back.Color2 = primaryBlue;
            btnSave.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            btnSave.StateCommon.Content.ShortText.Color1 = Color.White;
            btnSave.StateCommon.Content.ShortText.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);

            btnSave.StateNormal.Back.Color1 = primaryBlue;
            btnSave.StateNormal.Back.Color2 = primaryBlue;
            btnSave.StateNormal.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            btnSave.StateNormal.Content.ShortText.Color1 = Color.White;
            btnSave.StateNormal.Content.ShortText.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);

            btnSave.StateTracking.Back.Color1 = hoverBlue;
            btnSave.StateTracking.Back.Color2 = hoverBlue;
            btnSave.StateTracking.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            btnSave.StateTracking.Content.ShortText.Color1 = Color.White;

            btnSave.StatePressed.Back.Color1 = hoverBlue;
            btnSave.StatePressed.Back.Color2 = hoverBlue;
            btnSave.StatePressed.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            btnSave.StatePressed.Content.ShortText.Color1 = Color.White;

            // Krypton uses OverrideDefault for a form's default/accept button.
            btnSave.OverrideDefault.Back.Color1 = primaryBlue;
            btnSave.OverrideDefault.Back.Color2 = primaryBlue;
            btnSave.OverrideDefault.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            btnSave.OverrideDefault.Content.ShortText.Color1 = Color.White;
            btnSave.OverrideDefault.Content.ShortText.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);

            // The Save button is the form's AcceptButton, so Krypton can render
            // it with its focused override palette immediately after opening.
            btnSave.OverrideFocus.Back.Color1 = primaryBlue;
            btnSave.OverrideFocus.Back.Color2 = primaryBlue;
            btnSave.OverrideFocus.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            btnSave.OverrideFocus.Content.ShortText.Color1 = Color.White;
            btnSave.OverrideFocus.Content.ShortText.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);

            btnSave.Values.Text = "Save Customer";
        }

        private static void ApplyRoundedCorners(Control control, int radius)
        {
            if (control.Width <= 0 || control.Height <= 0)
                return;

            int diameter = Math.Min(radius * 2, Math.Min(control.Width, control.Height));
            Rectangle bounds = new Rectangle(0, 0, control.Width, control.Height);

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
                path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
                path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
                path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
                path.CloseFigure();

                Region previousRegion = control.Region;
                control.Region = new Region(path);
                if (previousRegion != null)
                    previousRegion.Dispose();
            }
        }

        private void PopulateFields(Customer customer)
        {
            txtFullName.Text = customer.Fullname ?? string.Empty;
            txtContactNumber.Text = customer.ContactNumber ?? string.Empty;
            txtAddress.Text = customer.Address ?? string.Empty;
            txtIdentificationType.Text = customer.IdentificationType ?? string.Empty;
            txtIdentificationNumber.Text = customer.IdentificationNumber ?? string.Empty;
            txtEmployerName.Text = customer.EmployerName ?? string.Empty;
            txtOccupation.Text = customer.Occupation ?? string.Empty;
            txtMonthlyIncome.Text = customer.MonthlyIncome.HasValue
                ? customer.MonthlyIncome.Value.ToString(CultureInfo.CurrentCulture)
                : string.Empty;
            cmbEmploymentStatus.SelectedItem = customer.EmploymentStatus;
            string classification = string.IsNullOrWhiteSpace(customer.CustomerClassification)
                ? "Regular"
                : customer.CustomerClassification;
            cmbCustomerClassification.SelectedItem = classification;
            dtpEmploymentStartDate.Checked = customer.EmploymentStartDate.HasValue;
            dtpEmploymentStartDate.Value = customer.EmploymentStartDate ?? DateTime.Today;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string contactNumber = txtContactNumber.Text.Trim();
            string address = txtAddress.Text.Trim();
            string employmentStatus = cmbEmploymentStatus.SelectedItem as string;

            if (string.IsNullOrWhiteSpace(fullName))
            {
                ShowRequiredFieldMessage("Full Name", txtFullName);
                return;
            }

            if (string.IsNullOrWhiteSpace(contactNumber))
            {
                ShowRequiredFieldMessage("Contact Number", txtContactNumber);
                return;
            }

            if (string.IsNullOrWhiteSpace(address))
            {
                ShowRequiredFieldMessage("Address", txtAddress);
                return;
            }

            if (string.IsNullOrWhiteSpace(employmentStatus))
            {
                ShowRequiredFieldMessage("Employment Status", cmbEmploymentStatus);
                return;
            }

            string customerClassification = cmbCustomerClassification.SelectedItem as string;
            if (string.IsNullOrWhiteSpace(customerClassification))
            {
                ShowRequiredFieldMessage("Customer Classification", cmbCustomerClassification);
                return;
            }

            decimal? monthlyIncome = null;
            string incomeText = txtMonthlyIncome.Text.Trim();
            if (!string.IsNullOrEmpty(incomeText))
            {
                decimal parsedIncome;
                if (!decimal.TryParse(incomeText, NumberStyles.Number, CultureInfo.CurrentCulture, out parsedIncome))
                {
                    MessageBox.Show(
                        "Enter a valid monthly income amount.",
                        "Invalid Monthly Income",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtMonthlyIncome.Focus();
                    return;
                }

                if (parsedIncome < 0)
                {
                    MessageBox.Show(
                        "Monthly income cannot be negative.",
                        "Invalid Monthly Income",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtMonthlyIncome.Focus();
                    return;
                }

                monthlyIncome = parsedIncome;
            }

            _workingCustomer.Fullname = fullName;
            _workingCustomer.ContactNumber = contactNumber;
            _workingCustomer.Address = address;
            _workingCustomer.IdentificationType = NullIfWhiteSpace(txtIdentificationType.Text);
            _workingCustomer.IdentificationNumber = NullIfWhiteSpace(txtIdentificationNumber.Text);
            _workingCustomer.EmployerName = NullIfWhiteSpace(txtEmployerName.Text);
            _workingCustomer.Occupation = NullIfWhiteSpace(txtOccupation.Text);
            _workingCustomer.MonthlyIncome = monthlyIncome;
            _workingCustomer.EmploymentStatus = employmentStatus;
            _workingCustomer.CustomerClassification = customerClassification;
            _workingCustomer.EmploymentStartDate = dtpEmploymentStartDate.Checked
                ? (DateTime?)dtpEmploymentStartDate.Value.Date
                : null;

            CustomerResult = _workingCustomer;
            EventHandler handler = SaveRequested;
            if (handler != null)
                handler(this, EventArgs.Empty);
        }

        private static Customer CopyCustomer(Customer source)
        {
            if (source == null)
                return null;

            return new Customer
            {
                CustomerId = source.CustomerId,
                Fullname = source.Fullname,
                Address = source.Address,
                ContactNumber = source.ContactNumber,
                EmploymentStatus = source.EmploymentStatus,
                EmploymentStartDate = source.EmploymentStartDate,
                IsActive = source.IsActive,
                CreatedAt = source.CreatedAt,
                IdentificationType = source.IdentificationType,
                IdentificationNumber = source.IdentificationNumber,
                EmployerName = source.EmployerName,
                Occupation = source.Occupation,
                MonthlyIncome = source.MonthlyIncome,
                CustomerClassification = source.CustomerClassification
            };
        }

        private static string NullIfWhiteSpace(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        private static void ShowRequiredFieldMessage(string fieldName, Control control)
        {
            MessageBox.Show(
                fieldName + " is required.",
                "Missing Information",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            control.Focus();
        }
    }
}

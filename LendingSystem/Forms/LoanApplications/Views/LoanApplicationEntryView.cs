
using LendingSystem.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
namespace LendingSystem.Forms.LoanApplications.Views
{
    public partial class LoanApplicationEntryView : UserControl
    {
        private bool _loadingValues;

        public event EventHandler SaveRequested;
        public event EventHandler CancelRequested;
        public event Action<int> LoanProductChanged;

        public LoanApplication ApplicationData { get; private set; }

        public LoanApplicationEntryView()
        {
            InitializeComponent();
            dtpDesiredReleaseDate.Checked = false;
        }

        public void SetMode(bool isEditing)
        {
            btnSave.Values.Text = isEditing ? "Update Application" : "Save Application";
            btnClear.Values.Text = "Clear";
        }

        public void SetCustomers(IEnumerable<Customer> customers)
        {
            _loadingValues = true;
            try
            {
                var items = customers == null
                    ? new List<Customer>()
                    : customers.Where(customer => customer.IsActive).ToList();
                cmbCustomer.DataSource = null;
                cmbCustomer.DataSource = items;
                cmbCustomer.DisplayMember = "Fullname";
                cmbCustomer.ValueMember = "CustomerId";
                cmbCustomer.SelectedIndex = -1;

                cmbCoMaker.DataSource = null;
                cmbCoMaker.DataSource = new List<Customer>(items);
                cmbCoMaker.DisplayMember = "Fullname";
                cmbCoMaker.ValueMember = "CustomerId";
                ClearCoMakerSelection();
            }
            finally
            {
                _loadingValues = false;
            }
        }

        public void SetLoanProducts(IEnumerable<LoanProduct> products)
        {
            _loadingValues = true;
            try
            {
                cmbLoanProduct.DataSource = null;
                cmbLoanProduct.DataSource = products == null
                    ? new List<LoanProduct>()
                    : products.ToList();
                cmbLoanProduct.DisplayMember = "ProductName";
                cmbLoanProduct.ValueMember = "LoanProductId";
                cmbLoanProduct.SelectedIndex = -1;
                ClearTerms();
            }
            finally
            {
                _loadingValues = false;
            }
        }

        public void SetTerms(IEnumerable<LoanProductTerm> terms)
        {
            _loadingValues = true;
            try
            {
                cmbLoanProductTerm.DataSource = null;
                cmbLoanProductTerm.DataSource = terms == null
                    ? new List<LoanProductTerm>()
                    : terms.OrderBy(term => term.TermMonths).ToList();
                cmbLoanProductTerm.DisplayMember = "TermMonths";
                cmbLoanProductTerm.ValueMember = "LoanProductTermId";
                cmbLoanProductTerm.SelectedIndex = -1;
            }
            finally
            {
                _loadingValues = false;
            }
        }

        public void ClearTerms()
        {
            cmbLoanProductTerm.DataSource = null;
            cmbLoanProductTerm.Items.Clear();
        }

        private void ClearCoMakerSelection()
        {
            // The binding manager can move back to the first row when clearing a later selection.
            cmbCoMaker.SelectedIndex = -1;
            if (cmbCoMaker.SelectedIndex >= 0)
                cmbCoMaker.SelectedIndex = -1;
        }

        public void Populate(LoanApplication application, int loanProductId,
            IEnumerable<LoanProductTerm> terms)
        {
            if (application == null)
                throw new ArgumentNullException(nameof(application));

            _loadingValues = true;
            try
            {
                cmbCustomer.SelectedValue = application.CustomerId;
                cmbLoanProduct.SelectedValue = loanProductId;
                cmbLoanProductTerm.DataSource = null;
                cmbLoanProductTerm.DataSource = terms == null
                    ? new List<LoanProductTerm>()
                    : terms.OrderBy(term => term.TermMonths).ToList();
                cmbLoanProductTerm.DisplayMember = "TermMonths";
                cmbLoanProductTerm.ValueMember = "LoanProductTermId";
                cmbLoanProductTerm.SelectedValue = application.LoanProductTermId;
                if (application.CoMakerCustomerId.HasValue)
                    cmbCoMaker.SelectedValue = application.CoMakerCustomerId.Value;
                else
                    ClearCoMakerSelection();
                txtRequestedAmount.Text = application.RequestedAmount.ToString(CultureInfo.InvariantCulture);
                txtLoanPurpose.Text = application.LoanPurpose ?? string.Empty;
                dtpDesiredReleaseDate.Checked = application.DesiredReleaseDate.HasValue;
                if (application.DesiredReleaseDate.HasValue)
                    dtpDesiredReleaseDate.Value = application.DesiredReleaseDate.Value;
                txtCollateralDescription.Text = application.CollateralDescription ?? string.Empty;
                txtCollateralEstimatedValue.Text = application.CollateralEstimatedValue.HasValue
                    ? application.CollateralEstimatedValue.Value.ToString(CultureInfo.InvariantCulture)
                    : string.Empty;
                txtCollateralOwner.Text = application.CollateralOwner ?? string.Empty;
            }
            finally
            {
                _loadingValues = false;
            }
        }

        public void ClearFields()
        {
            _loadingValues = true;
            try
            {
                cmbCustomer.SelectedIndex = -1;
                cmbLoanProduct.SelectedIndex = -1;
                ClearTerms();
                ClearCoMakerSelection();
                txtRequestedAmount.Clear();
                txtLoanPurpose.Clear();
                dtpDesiredReleaseDate.Checked = false;
                txtCollateralDescription.Clear();
                txtCollateralEstimatedValue.Clear();
                txtCollateralOwner.Clear();
                ApplicationData = null;
            }
            finally
            {
                _loadingValues = false;
            }
        }

        private bool TryReadApplication(out LoanApplication application)
        {
            application = null;

            if (cmbCustomer.SelectedValue == null)
            {
                MessageBox.Show("Please select a customer.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCustomer.Focus();
                return false;
            }

            if (cmbLoanProductTerm.SelectedValue == null)
            {
                MessageBox.Show("Please select a loan product term.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbLoanProductTerm.Focus();
                return false;
            }

            if (!decimal.TryParse(txtRequestedAmount.Text.Trim(), NumberStyles.Number,
                CultureInfo.InvariantCulture, out decimal requestedAmount) || requestedAmount <= 0)
            {
                MessageBox.Show("Please enter a valid requested amount.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRequestedAmount.Focus();
                txtRequestedAmount.SelectAll();
                return false;
            }

            decimal? estimatedValue = null;
            if (!string.IsNullOrWhiteSpace(txtCollateralEstimatedValue.Text))
            {
                if (!decimal.TryParse(txtCollateralEstimatedValue.Text.Trim(), NumberStyles.Number,
                    CultureInfo.InvariantCulture, out decimal parsedValue))
                {
                    MessageBox.Show("Please enter a valid estimated collateral value.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCollateralEstimatedValue.Focus();
                    txtCollateralEstimatedValue.SelectAll();
                    return false;
                }

                estimatedValue = parsedValue;
            }

            application = new LoanApplication
            {
                CustomerId = Convert.ToInt32(cmbCustomer.SelectedValue, CultureInfo.InvariantCulture),
                LoanProductTermId = Convert.ToInt32(cmbLoanProductTerm.SelectedValue, CultureInfo.InvariantCulture),
                RequestedAmount = requestedAmount,
                LoanPurpose = txtLoanPurpose.Text.Trim(),
                DesiredReleaseDate = dtpDesiredReleaseDate.Checked
                    ? dtpDesiredReleaseDate.Value.Date
                    : (DateTime?)null,
                CoMakerCustomerId = cmbCoMaker.SelectedValue == null
                    ? (int?)null
                    : Convert.ToInt32(cmbCoMaker.SelectedValue, CultureInfo.InvariantCulture),
                CollateralDescription = string.IsNullOrWhiteSpace(txtCollateralDescription.Text)
                    ? null
                    : txtCollateralDescription.Text.Trim(),
                CollateralEstimatedValue = estimatedValue,
                CollateralOwner = string.IsNullOrWhiteSpace(txtCollateralOwner.Text)
                    ? null
                    : txtCollateralOwner.Text.Trim()
            };
            return true;
        }

        private void cmbLoanProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_loadingValues)
                return;

            ClearTerms();
            if (cmbLoanProduct.SelectedValue == null)
                return;

            if (int.TryParse(cmbLoanProduct.SelectedValue.ToString(), out int productId))
                LoanProductChanged?.Invoke(productId);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!TryReadApplication(out LoanApplication application))
                return;

            ApplicationData = application;
            SaveRequested?.Invoke(this, EventArgs.Empty);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            CancelRequested?.Invoke(this, EventArgs.Empty);
        }

        private void panelCollateral_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

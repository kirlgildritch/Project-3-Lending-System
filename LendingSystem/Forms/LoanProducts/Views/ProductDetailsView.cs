using LendingSystem.Data;
using LendingSystem.Managers;
using LendingSystem.Models;
using System;
using System.Windows.Forms;

namespace LendingSystem.Forms.LoanApplications.Views
{
    public partial class ProductDetailsView : UserControl
    {
        private readonly LoanProductManager _loanProductManager =
    new LoanProductManager(new LoanProductRepository());

        public event Action<LoanProduct> ProductSaved;
        private LoanProduct _editingProduct;
        public ProductDetailsView()
        {
            InitializeComponent();

            InitializeDefaultValues();
        }
        public ProductDetailsView(LoanProduct product) : this()
        {
            _editingProduct = product;
            LoadProductDetails(product);
        }
        private void LoadProductDetails(LoanProduct product)
        {
            txtProductName.Text = product.ProductName;
            txtInterestRate.Text = product.InterestRate.ToString();

            cmbInterestType.SelectedItem = product.InterestType;
            cmbInterestMethod.SelectedItem = product.InterestMethod;

            txtMinimumAmount.Text = product.MinimumAmount.ToString();
            txtMaximumAmount.Text = product.MaximumAmount.ToString();
            txtServiceCharge.Text = product.ServiceCharge.ToString();

            txtGracePeriodDays.Text = product.GracePeriodDays.ToString();
            txtPenaltyRate.Text = product.PenaltyRate.ToString();

            chkRequiresCollateral.Checked = product.RequiresCollateral;
            txtCollateralDescription.Text = product.CollateralDescription
                ?? string.Empty;

            btnSave.Values.Text = "Save Changes";
        }
        private void InitializeDefaultValues()
        {
            cmbInterestType.SelectedItem = "Fixed";
            cmbInterestMethod.SelectedItem = "Diminishing Balance";

            txtServiceCharge.Text = "0";
            txtGracePeriodDays.Text = "0";
            txtPenaltyRate.Text = "0";

            chkRequiresCollateral.Checked = false;
        }

        private bool TryReadProduct(out LoanProduct product)
        {
            product = null;

            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Please enter a product name.");
                txtProductName.Focus();
                return false;
            }

            if (!decimal.TryParse(txtInterestRate.Text, out decimal interestRate) ||
                !decimal.TryParse(txtServiceCharge.Text, out decimal serviceCharge) ||
                !decimal.TryParse(txtMinimumAmount.Text, out decimal minimumAmount) ||
                !decimal.TryParse(txtMaximumAmount.Text, out decimal maximumAmount) ||
                !decimal.TryParse(txtPenaltyRate.Text, out decimal penaltyRate) ||
                !int.TryParse(txtGracePeriodDays.Text, out int gracePeriodDays))
            {
                MessageBox.Show("Please enter valid numeric values.");
                return false;
            }

            if (cmbInterestType.SelectedIndex < 0 ||
                cmbInterestMethod.SelectedIndex < 0)
            {
                MessageBox.Show("Please select an interest type and method.");
                return false;
            }

            if (chkRequiresCollateral.Checked &&
                string.IsNullOrWhiteSpace(txtCollateralDescription.Text))
            {
                MessageBox.Show("Please enter the collateral description.");
                return false;
            }

            product = new LoanProduct
            {
                ProductName = txtProductName.Text.Trim(),
                InterestRate = interestRate,
                InterestType = cmbInterestType.Text,
                InterestMethod = cmbInterestMethod.Text,
                ServiceCharge = serviceCharge,
                MinimumAmount = minimumAmount,
                MaximumAmount = maximumAmount,
                GracePeriodDays = gracePeriodDays,
                PenaltyRate = penaltyRate,
                RequiresCollateral = chkRequiresCollateral.Checked,
                CollateralDescription = txtCollateralDescription.Text.Trim()
            };

            return true;
        }

        private void btnSave_Click(object sender, System.EventArgs e)
        {
            if (!TryReadProduct(out LoanProduct product))
                return;

            bool isEditing = _editingProduct != null;

            try
            {
                if (isEditing)
                {
                    product.LoanProductId = _editingProduct.LoanProductId;
                    product.IsActive = _editingProduct.IsActive;

                    _loanProductManager.Update(product);
                }
                else
                {
                    product.IsActive = false;

                    _loanProductManager.Add(product);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Unable to Save Product",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return;
            }

            MessageBox.Show(
                isEditing
                    ? "Loan product updated successfully."
                    : "Loan product added successfully.",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            ProductSaved?.Invoke(product);
        }
        public event EventHandler CancelRequested;

        private void btnCancel_Click(object sender, EventArgs e)
        {
            CancelRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}

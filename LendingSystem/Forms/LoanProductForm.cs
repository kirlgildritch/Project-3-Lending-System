using LendingSystem.Data;
using LendingSystem.Managers;
using LendingSystem.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LendingSystem.Forms
{
    public partial class LoanProductForm : Form
    {
        private readonly LoanProductManager _loanProductManager;
        private int? _selectedLoanProductId;
        public LoanProductForm()
        {
            InitializeComponent();
            _loanProductManager = new LoanProductManager(new LoanProductRepository());

            cmbInterestType.Items.AddRange(new string[]
   {
        "Fixed",
        "Variable"
   });

            cmbInterestMethod.Items.AddRange(new string[]
            {
        "Diminishing Balance",
        "Flat Rate",
        "Add-On Rate",
        "Compound Interest"
            });

            cmbStatus.Items.AddRange(new string[]
            {
        "Active",
        "Inactive"
            });

            cmbInterestType.SelectedIndex = 0;
            cmbInterestMethod.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;
        }

        private void LoanProductForm_Load(object sender, EventArgs e)
        {
            _selectedLoanProductId = null;

            UpdateButtonStates();

            LoadLoanProducts();
        }
        private void LoadLoanProducts()
        {
            try
            {
                List<LoanProduct> loanProducts = _loanProductManager.GetByStatus(
                    cmbStatus.SelectedIndex == 0
                );

                dgvLoanProducts.DataSource = loanProducts;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading loan products: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            _selectedLoanProductId = null;

            LoadLoanProducts();

            UpdateButtonStates();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string productName = txtProductName.Text.Trim();

            if (string.IsNullOrWhiteSpace(productName))
            {
                MessageBox.Show("Please enter a product name.");
                txtProductName.Focus();
                return;
            }

            decimal interestRate;
            decimal serviceCharge;
            decimal minimumAmount;
            decimal maximumAmount;
            decimal penaltyRate;
            int gracePeriodDays;

            if (!decimal.TryParse(txtInterestRate.Text, NumberStyles.Number,
                CultureInfo.CurrentCulture, out interestRate))
            {
                MessageBox.Show("Please enter a valid interest rate.");
                txtInterestRate.Focus();
                return;
            }

            if (!decimal.TryParse(txtServiceCharge.Text, NumberStyles.Number,
                CultureInfo.CurrentCulture, out serviceCharge))
            {
                MessageBox.Show("Please enter a valid service charge.");
                txtServiceCharge.Focus();
                return;
            }

            if (!decimal.TryParse(txtMinimumAmount.Text, NumberStyles.Number,
                CultureInfo.CurrentCulture, out minimumAmount))
            {
                MessageBox.Show("Please enter a valid minimum loan amount.");
                txtMinimumAmount.Focus();
                return;
            }

            if (!decimal.TryParse(txtMaximumAmount.Text, NumberStyles.Number,
                CultureInfo.CurrentCulture, out maximumAmount))
            {
                MessageBox.Show("Please enter a valid maximum loan amount.");
                txtMaximumAmount.Focus();
                return;
            }

            if (!int.TryParse(txtGracePeriodDays.Text, out gracePeriodDays))
            {
                MessageBox.Show("Please enter a valid grace period.");
                txtGracePeriodDays.Focus();
                return;
            }

            if (!decimal.TryParse(txtPenaltyRate.Text, NumberStyles.Number,
                CultureInfo.CurrentCulture, out penaltyRate))
            {
                MessageBox.Show("Please enter a valid penalty rate.");
                txtPenaltyRate.Focus();
                return;
            }

            if (cmbInterestType.SelectedIndex == -1 ||
                cmbInterestMethod.SelectedIndex == -1)
            {
                MessageBox.Show("Please select an interest type and method.");
                return;
            }
            if (chkRequiresCollateral.Checked &&
    string.IsNullOrWhiteSpace(txtCollateralDescription.Text))
            {
                MessageBox.Show("Please enter the collateral description.");
                txtCollateralDescription.Focus();
                return;
            }
            LoanProduct loanProduct = new LoanProduct
            {
                ProductName = productName,
                InterestRate = interestRate,
                InterestType = cmbInterestType.Text,
                InterestMethod = cmbInterestMethod.Text,
                ServiceCharge = serviceCharge,
                MinimumAmount = minimumAmount,
                MaximumAmount = maximumAmount,
                GracePeriodDays = gracePeriodDays,
                PenaltyRate = penaltyRate,
                IsActive = true,
                RequiresCollateral = chkRequiresCollateral.Checked,
                CollateralDescription = txtCollateralDescription.Text.Trim()
            };

            try
            {
                _loanProductManager.Add(loanProduct);

                MessageBox.Show(
                    "Loan product added successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                cmbStatus.SelectedIndex = 0;
                LoadLoanProducts();

                _selectedLoanProductId = null;
                UpdateButtonStates();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Unable to Save Loan Product",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            
            txtProductName.Clear();
            txtInterestRate.Clear();
            txtServiceCharge.Clear();
            txtMinimumAmount.Clear();
            txtMaximumAmount.Clear();
            txtGracePeriodDays.Clear();
            txtPenaltyRate.Clear();
            txtCollateralDescription.Clear();

            cmbInterestType.SelectedIndex = 0;
            cmbInterestMethod.SelectedIndex = 0;

            chkRequiresCollateral.Checked = false;

            txtProductName.Focus();


            _selectedLoanProductId = null;
            UpdateButtonStates();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                List<LoanProduct> loanProducts =
                    _loanProductManager.SearchByName(
                        txtSearch.Text,
                        cmbStatus.SelectedIndex == 0
                    );

                dgvLoanProducts.DataSource = loanProducts;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error searching loan products: " + ex.Message,
                    "Search Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void dgvLoanProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            LoanProduct selectedProduct =
                dgvLoanProducts.Rows[e.RowIndex].DataBoundItem as LoanProduct;

            if (selectedProduct == null)
                return;

            try
            {
                LoanProduct loanProduct =
                    _loanProductManager.GetById(selectedProduct.LoanProductId);

                _selectedLoanProductId = loanProduct.LoanProductId;
                UpdateButtonStates();
                txtProductName.Text = loanProduct.ProductName;
                txtInterestRate.Text = loanProduct.InterestRate.ToString();
                cmbInterestType.Text = loanProduct.InterestType;
                cmbInterestMethod.Text = loanProduct.InterestMethod;
                txtServiceCharge.Text = loanProduct.ServiceCharge.ToString();
                txtMinimumAmount.Text = loanProduct.MinimumAmount.ToString();
                txtMaximumAmount.Text = loanProduct.MaximumAmount.ToString();
                txtGracePeriodDays.Text = loanProduct.GracePeriodDays.ToString();
                txtPenaltyRate.Text = loanProduct.PenaltyRate.ToString();

                chkRequiresCollateral.Checked = loanProduct.RequiresCollateral;

                txtCollateralDescription.Text =
                    loanProduct.CollateralDescription ?? "";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading loan product details: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!_selectedLoanProductId.HasValue)
            {
                MessageBox.Show("Please select a loan product first.");
                return;
            }

            decimal interestRate;
            decimal serviceCharge;
            decimal minimumAmount;
            decimal maximumAmount;
            decimal penaltyRate;
            int gracePeriodDays;

            if (!decimal.TryParse(txtInterestRate.Text, out interestRate) ||
                !decimal.TryParse(txtServiceCharge.Text, out serviceCharge) ||
                !decimal.TryParse(txtMinimumAmount.Text, out minimumAmount) ||
                !decimal.TryParse(txtMaximumAmount.Text, out maximumAmount) ||
                !decimal.TryParse(txtPenaltyRate.Text, out penaltyRate) ||
                !int.TryParse(txtGracePeriodDays.Text, out gracePeriodDays))
            {
                MessageBox.Show("Please enter valid numeric values.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Please enter a product name.");
                txtProductName.Focus();
                return;
            }

            if (cmbInterestType.SelectedIndex == -1 ||
                cmbInterestMethod.SelectedIndex == -1)
            {
                MessageBox.Show("Please select an interest type and method.");
                return;
            }

            LoanProduct loanProduct = new LoanProduct
            {
                LoanProductId = _selectedLoanProductId.Value,
                ProductName = txtProductName.Text.Trim(),
                InterestRate = interestRate,
                InterestType = cmbInterestType.Text,
                InterestMethod = cmbInterestMethod.Text,
                ServiceCharge = serviceCharge,
                MinimumAmount = minimumAmount,
                MaximumAmount = maximumAmount,
                GracePeriodDays = gracePeriodDays,
                PenaltyRate = penaltyRate,
                IsActive = cmbStatus.SelectedIndex == 0,
                RequiresCollateral = chkRequiresCollateral.Checked,
                CollateralDescription = txtCollateralDescription.Text.Trim()
            };

            try
            {
                _loanProductManager.Update(loanProduct);

                MessageBox.Show(
                    "Loan product updated successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                LoadLoanProducts();
                _selectedLoanProductId = null;
                UpdateButtonStates();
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

        private void btnDeactivate_Click(object sender, EventArgs e)
        {
            if (!_selectedLoanProductId.HasValue)
            {
                MessageBox.Show("Please select a loan product first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to deactivate this loan product?",
                "Confirm Deactivation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            try
            {
                _loanProductManager.Deactivate(_selectedLoanProductId.Value);

                MessageBox.Show(
                    "Loan product deactivated successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                _selectedLoanProductId = null;
                LoadLoanProducts();
                UpdateButtonStates();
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

        private void btnActivate_Click(object sender, EventArgs e)
        {
            if (!_selectedLoanProductId.HasValue)
            {
                MessageBox.Show("Please select a loan product first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to activate this loan product?",
                "Confirm Activation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            try
            {
                _loanProductManager.Activate(_selectedLoanProductId.Value);

                MessageBox.Show(
                    "Loan product activated successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                _selectedLoanProductId = null;
                LoadLoanProducts();
                UpdateButtonStates();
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

        private void UpdateButtonStates()
        {
            bool hasSelection = _selectedLoanProductId.HasValue;
            bool isActive = cmbStatus.SelectedIndex == 0;

            btnSave.Enabled = !hasSelection;
            btnUpdate.Enabled = hasSelection;
            btnDeactivate.Enabled = hasSelection && isActive;
            btnActivate.Enabled = hasSelection && !isActive;
            btnManageTerm.Enabled = hasSelection;
        }

        private void btnManageTerm_Click(object sender, EventArgs e)
        {
            if (!_selectedLoanProductId.HasValue)
            {
                MessageBox.Show("Please select a loan product first.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                LoanProduct selectedProduct = _loanProductManager.GetById(_selectedLoanProductId.Value);

                if (selectedProduct == null)
                {
                    MessageBox.Show("The selected loan product could not be found.");
                    return;
                }

           

                LoanProductTermForm form = new LoanProductTermForm(
                    selectedProduct.LoanProductId,
                    selectedProduct.ProductName);

                form.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(),
                    "Manage Term Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}

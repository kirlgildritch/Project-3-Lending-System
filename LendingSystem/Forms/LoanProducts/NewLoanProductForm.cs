using LendingSystem.Data;
using LendingSystem.Forms.LoanApplications;
using LendingSystem.Managers;
using LendingSystem.Models;
using LendingSystem.Theme;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace LendingSystem.Forms.LoanProducts
{
    public partial class NewLoanProductForm : LendingSystem.Forms.Base.AppForm
    {
        private readonly LoanProductManager _loanProductManager;

        private List<LoanProduct> _loanProducts =
            new List<LoanProduct>();

        private int? _selectedLoanProductId;
        public NewLoanProductForm()
        {
            InitializeComponent();


            _loanProductManager =
                new LoanProductManager(new LoanProductRepository());

            AppTheme.ApplyLoanProductGridFormatting(dgvLoanProducts);


        }

        private void LoadLoanProducts()
        {
            try
            {
                bool isActive = cmbStatus.SelectedIndex == 0;

                string search = txtSearch.Text.Trim();

                _loanProducts = string.IsNullOrWhiteSpace(search)
                    ? _loanProductManager.GetByStatus(isActive)
                    : _loanProductManager.SearchByName(search, isActive);

                dgvLoanProducts.AutoGenerateColumns = false;
                dgvLoanProducts.DataSource = _loanProducts;

                dgvLoanProducts.ClearSelection();
                UpdateProductSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load loan products: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void NewLoanProductForm_Load(object sender, EventArgs e)
        {
            if (cmbStatus.SelectedIndex != 0)
                cmbStatus.SelectedIndex = 0;
            else
                LoadLoanProducts();
        }



        private void btnRefresh_Click(object sender, EventArgs e)
        {
            if (txtSearch.Text.Length > 0)
                txtSearch.Clear();
            else
                LoadLoanProducts();
        }

        private void UpdateProductSelection()
        {
            LoanProduct product = dgvLoanProducts.SelectedRows.Count > 0
                ? dgvLoanProducts.SelectedRows[0].DataBoundItem as LoanProduct
                : null;

            _selectedLoanProductId = product?.LoanProductId;

            bool hasSelection = product != null;

            btnManageProduct.Enabled = hasSelection;
            btnChangeStatus.Enabled = hasSelection;

            lblSelection.Text = hasSelection
                ? "Selected: " + product.ProductName
                : "Select a product to manage.";

            btnChangeStatus.Values.Text = hasSelection && !product.IsActive
                ? "Activate"
                : "Deactivate";

            AppTheme.ApplyStatusButtonStyle(
    btnChangeStatus, product?.IsActive ?? true);
        }

        private void dgvLoanProducts_SelectionChanged(object sender, EventArgs e)
        {
            UpdateProductSelection();
        }

        private void btnChangeStatus_Click(object sender, EventArgs e)
        {
            if (!_selectedLoanProductId.HasValue)
                return;

            try
            {
                var product = _loanProductManager.GetById(
                    _selectedLoanProductId.Value);

                if (product == null)
                {
                    MessageBox.Show("Loan product not found.");
                    return;
                }

                string action = product.IsActive
                    ? "deactivate"
                    : "activate";

                if (MessageBox.Show(
                    $"Are you sure you want to {action} this product?",
                    "Confirm Status Change",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                if (product.IsActive)
                    _loanProductManager.Deactivate(product.LoanProductId);
                else
                    _loanProductManager.Activate(product.LoanProductId);

                LoadLoanProducts();

                MessageBox.Show("Product status updated successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadLoanProducts();
        }

        private void cmbStatus_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            LoadLoanProducts();
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            OpenProductDetails();
        }

        private void OpenProductDetails(LoanProduct product = null)
        {
            var form = new LoanProductDetailsForm(product);

            form.TopLevel = false;
            form.Dock = DockStyle.Fill;

            form.FormClosed += (s, e) =>
            {
                tableMain.Show();
                LoadLoanProducts();
            };

            tableMain.Hide();

            panelBackground.Controls.Add(form);
            form.Show();
            form.BringToFront();
        }

        private void btnManageProduct_Click(object sender, EventArgs e)
        {
            if (!_selectedLoanProductId.HasValue)
                return;

            try
            {
                var product = _loanProductManager.GetById(
                    _selectedLoanProductId.Value);

                if (product == null)
                {
                    MessageBox.Show("Loan product not found.");
                    return;
                }

                OpenProductDetails(product);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}

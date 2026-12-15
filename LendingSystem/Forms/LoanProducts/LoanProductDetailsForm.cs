using LendingSystem.Data;
using LendingSystem.Forms.Base;
using LendingSystem.Forms.LoanApplications.Views;
using LendingSystem.Forms.LoanProducts.Views;
using LendingSystem.Managers;
using LendingSystem.Models;
using System;
using System.Windows.Forms;
namespace LendingSystem.Forms.LoanApplications
{
    public partial class LoanProductDetailsForm : BufferedForm
    {
        private readonly LoanProductManager _loanProductManager =
    new LoanProductManager(new LoanProductRepository());
        private LoanProduct _selectedProduct;
        public LoanProductDetailsForm() : this(null)
        {
        }

        public LoanProductDetailsForm(LoanProduct product)
        {
            InitializeComponent();

            _selectedProduct = product;

            bool isEditing = product != null;

            lblProductName.Values.Text = isEditing
                ? product.ProductName
                : "New Loan Product";

            lblStatus.Visible = isEditing;

            if (isEditing)
            {
                lblStatus.Values.Text = product.IsActive
                    ? "Active"
                    : "Inactive";
            }

            btnLoanTerms.Enabled = isEditing;
            btnDocuments.Enabled = isEditing;

            ShowDetailsView();
        }

        private void ShowDetailsView()
        {
            var view = _selectedProduct == null
                ? new ProductDetailsView()
                : new ProductDetailsView(_selectedProduct);

            view.ProductSaved += HandleProductSaved;
            view.CancelRequested += (s, e) => Close();

            ShowView(view);
        }
        private void ShowView(UserControl view)
        {
            while (panelContent.Controls.Count > 0)
            {
                panelContent.Controls[0].Dispose();
            }

            view.Dock = DockStyle.Fill;
            panelContent.Controls.Add(view);
        }
        private void btnBack_Click(object sender, System.EventArgs e)
        {
            Close();
        }

        private void btnDetails_Click(object sender, System.EventArgs e)
        {
            ShowDetailsView();
        }

        private void btnLoanTerms_Click(object sender, System.EventArgs e)
        {
            ShowLoanTermsView();
        }
        private void HandleProductSaved(LoanProduct product)
        {
            bool isNewProduct = _selectedProduct == null;

            _selectedProduct = product;

            if (!isNewProduct)
            {
                Close();
                return;
            }

            lblProductName.Values.Text = product.ProductName;

            lblStatus.Visible = true;
            lblStatus.Values.Text = product.IsActive
                ? "Active"
                : "Inactive";

            btnLoanTerms.Enabled = true;
            btnDocuments.Enabled = true;

            checkSetTabs.CheckedButton = btnLoanTerms;

            ShowLoanTermsView();
        }

        private void btnDocuments_Click(object sender, System.EventArgs e)
        {
            ShowDocumentsView();
        }
        private void ShowLoanTermsView()
        {
            if (_selectedProduct == null)
                return;

            var view = new LoanTermsView(
                _selectedProduct.LoanProductId);

            view.NextRequested += (s, e) =>
            {
                if (!ValidateLoanTerms())
                    return;

                checkSetTabs.CheckedButton = btnDocuments;
                ShowDocumentsView();
            };

            ShowView(view);
        }
        private void ShowDocumentsView()
        {
            if (_selectedProduct == null)
                return;

            var view = new ProductDocumentsView(
                _selectedProduct.LoanProductId);

            view.FinishRequested += (s, e) => FinishProductSetup();

            ShowView(view);
        }

        private void FinishProductSetup()
        {
            if (!ValidateLoanTerms())
                return;

            try
            {
                if (!_selectedProduct.IsActive)
                {
                    var result = MessageBox.Show(
                        "Do you want to activate this loan product?",
                        "Confirm Activation",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (result != DialogResult.Yes)
                        return;

                    _loanProductManager.Activate(
                        _selectedProduct.LoanProductId);

                    _selectedProduct.IsActive = true;

                    MessageBox.Show(
                        "Loan product configured and activated successfully.");
                }
                else
                {
                    MessageBox.Show(
                        "Loan product configuration completed successfully.");
                }

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private bool ValidateLoanTerms()
        {
            if (_selectedProduct == null)
                return false;

            try
            {
                var terms = _loanProductManager.GetTermsByProductId(
                    _selectedProduct.LoanProductId);

                if (terms == null || terms.Count == 0)
                {
                    MessageBox.Show(
                        "Please add at least one loan term before proceeding.",
                        "Incomplete Configuration",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }
    }
}

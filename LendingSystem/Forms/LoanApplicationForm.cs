using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LendingSystem.Data;
using LendingSystem.Managers;
using LendingSystem.Models;
using System.Globalization;
using LendingSystem.Calculators;
namespace LendingSystem.Forms
{
    public partial class LoanApplicationForm : Form
    {
        private readonly LoanProductManager _loanProductManager;
        private readonly LoanApplicationManager _loanApplicationManager;
        private readonly CustomerManager _customerManager;
        private readonly LoanEvaluationProcessor _loanEvaluationProcessor;
        private int _selectedApplicationId = 0;

        public LoanApplicationForm()
        {
            InitializeComponent();


            _loanApplicationManager = new LoanApplicationManager(
      new LoanApplicationRepository());

            _loanProductManager = new LoanProductManager(
                new LoanProductRepository());

            _customerManager = new CustomerManager();

            CreditScoreManager creditScoreManager =
                new CreditScoreManager(
                    new CreditScoreRepository(),
                    new CreditScoreCalculator());

            LoanManager loanManager =
                new LoanManager(
                    new LoanRepository(),
                    _customerManager);

            LoanEvaluationManager evaluationManager =
                new LoanEvaluationManager(
                    new LoanEvaluationRepository());

            _loanEvaluationProcessor = new LoanEvaluationProcessor(
                _loanApplicationManager,
                creditScoreManager,
                loanManager,
                new LoanEvaluator(),
                evaluationManager);

        }

        private void LoanApplicationForm_Load(object sender, EventArgs e)
        {
            LoadCustomers();
            LoadLoanProducts();
            LoadStatusFilter();
            LoadApplications();
        }
        private void LoadCustomers()
        {
            List<Customer> customers = _customerManager.GetAllCustomers()
                .FindAll(c => c.IsActive);

            cmbCustomer.DataSource = null;
            cmbCustomer.DataSource = customers;
            cmbCustomer.DisplayMember = "Fullname";
            cmbCustomer.ValueMember = "CustomerId";
            cmbCustomer.SelectedIndex = -1;

            cmbCoMaker.DataSource = null;
            cmbCoMaker.DataSource = new List<Customer>(customers);
            cmbCoMaker.DisplayMember = "Fullname";
            cmbCoMaker.ValueMember = "CustomerId";
            cmbCoMaker.SelectedIndex = -1;
        }
        private void LoadLoanProducts()
        {
            List<LoanProduct> loanProducts = _loanProductManager.GetAll();

            cmbLoanProduct.DataSource = null;
            cmbLoanProduct.DataSource = loanProducts;
            cmbLoanProduct.DisplayMember = "ProductName";
            cmbLoanProduct.ValueMember = "LoanProductId";
            cmbLoanProduct.SelectedIndex = -1;

            cmbLoanProductTerm.DataSource = null;
            cmbLoanProductTerm.Items.Clear();
        }

        private void LoadLoanProductTerms(int loanProductId)
        {
            List<LoanProductTerm> terms =
                _loanProductManager.GetTermsByProductId(loanProductId);

            cmbLoanProductTerm.DataSource = null;
            cmbLoanProductTerm.DataSource = terms;
            cmbLoanProductTerm.DisplayMember = "TermMonths";
            cmbLoanProductTerm.ValueMember = "LoanProductTermId";
            cmbLoanProductTerm.SelectedIndex = -1;
        }

        private void cmbLoanProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbLoanProduct.SelectedValue == null)
            {
                cmbLoanProductTerm.DataSource = null;
                return;
            }

            int loanProductId;

            if (int.TryParse(cmbLoanProduct.SelectedValue.ToString(), out loanProductId))
            {
                LoadLoanProductTerms(loanProductId);
            }
        }

        private void LoadStatusFilter()
        {
            cmbStatusFilter.Items.Clear();

            cmbStatusFilter.Items.Add("All");
            cmbStatusFilter.Items.Add("Pending");
            cmbStatusFilter.Items.Add("Under Review");
            cmbStatusFilter.Items.Add("Approved");
            cmbStatusFilter.Items.Add("Rejected");
            cmbStatusFilter.Items.Add("Cancelled");
            cmbStatusFilter.Items.Add("Released");

            cmbStatusFilter.SelectedIndex = 0;
        }
        private void LoadApplications()
        {
            List<LoanApplication> applications =
         _loanApplicationManager.GetAll();

            dgvLoanApplications.DataSource = null;
            dgvLoanApplications.DataSource = applications;

            FormatApplicationGrid();
        }
        private void FormatApplicationGrid()
        {
            dgvLoanApplications.Columns["CustomerId"].Visible = false;
            dgvLoanApplications.Columns["LoanProductTermId"].Visible = false;

            dgvLoanApplications.Columns["CreditScore"].HeaderText = "Credit Score";
            dgvLoanApplications.Columns["ExistingLoanCount"].HeaderText = "Existing Loans";
            dgvLoanApplications.Columns["EvaluationResult"].HeaderText = "Evaluation Result";
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbCustomer.SelectedValue == null)
                {
                    MessageBox.Show("Please select a customer.");
                    return;
                }

                if (cmbLoanProductTerm.SelectedValue == null)
                {
                    MessageBox.Show("Please select a loan product term.");
                    return;
                }

                if (!decimal.TryParse(
                    txtRequestedAmount.Text.Trim(),
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out decimal requestedAmount) || requestedAmount <= 0)
                {
                    MessageBox.Show("Please enter a valid requested amount.");
                    return;
                }

                LoanApplication application = new LoanApplication
                {
                    CustomerId = Convert.ToInt32(cmbCustomer.SelectedValue),

                    LoanProductTermId = Convert.ToInt32(cmbLoanProductTerm.SelectedValue),

                    RequestedAmount = requestedAmount,

                    LoanPurpose = txtLoanPurpose.Text.Trim(),

                    DesiredReleaseDate = dtpDesiredReleaseDate.Checked
                        ? dtpDesiredReleaseDate.Value.Date
                        : (DateTime?)null,

                    CoMakerCustomerId = cmbCoMaker.SelectedValue == null
                        ? (int?)null
                        : Convert.ToInt32(cmbCoMaker.SelectedValue),

                    CollateralDescription = string.IsNullOrWhiteSpace(txtCollateralDescription.Text)
                        ? null
                        : txtCollateralDescription.Text.Trim(),

                    CollateralEstimatedValue = string.IsNullOrWhiteSpace(txtCollateralEstimatedValue.Text)
                        ? (decimal?)null
                        : decimal.Parse(txtCollateralEstimatedValue.Text.Trim(),
                            CultureInfo.InvariantCulture),

                    CollateralOwner = string.IsNullOrWhiteSpace(txtCollateralOwner.Text)
                        ? null
                        : txtCollateralOwner.Text.Trim()
                };

                int applicationId = _loanApplicationManager.Add(application);

                MessageBox.Show(
                    "Loan application saved successfully!\nApplication ID: " + applicationId,
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadApplications();
                btnClear_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error saving loan application: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedApplicationId <= 0)
                {
                    MessageBox.Show("Please select a loan application to update.");
                    return;
                }

                if (cmbCustomer.SelectedValue == null)
                {
                    MessageBox.Show("Please select a customer.");
                    return;
                }

                if (cmbLoanProductTerm.SelectedValue == null)
                {
                    MessageBox.Show("Please select a loan product term.");
                    return;
                }

                if (!decimal.TryParse(
                    txtRequestedAmount.Text.Trim(),
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out decimal requestedAmount) || requestedAmount <= 0)
                {
                    MessageBox.Show("Please enter a valid requested amount.");
                    return;
                }

                LoanApplication application = new LoanApplication
                {
                    ApplicationId = _selectedApplicationId,
                    CustomerId = Convert.ToInt32(cmbCustomer.SelectedValue),
                    LoanProductTermId = Convert.ToInt32(cmbLoanProductTerm.SelectedValue),
                    RequestedAmount = requestedAmount,
                    LoanPurpose = txtLoanPurpose.Text.Trim(),

                    DesiredReleaseDate = dtpDesiredReleaseDate.Checked
                        ? dtpDesiredReleaseDate.Value.Date
                        : (DateTime?)null,

                    CoMakerCustomerId = cmbCoMaker.SelectedValue == null
                        ? (int?)null
                        : Convert.ToInt32(cmbCoMaker.SelectedValue),

                    CollateralDescription = string.IsNullOrWhiteSpace(txtCollateralDescription.Text)
                        ? null
                        : txtCollateralDescription.Text.Trim(),

                    CollateralEstimatedValue = string.IsNullOrWhiteSpace(txtCollateralEstimatedValue.Text)
                        ? (decimal?)null
                        : decimal.Parse(
                            txtCollateralEstimatedValue.Text.Trim(),
                            CultureInfo.InvariantCulture),

                    CollateralOwner = string.IsNullOrWhiteSpace(txtCollateralOwner.Text)
                        ? null
                        : txtCollateralOwner.Text.Trim()
                };

                _loanApplicationManager.Update(application);

                MessageBox.Show(
                    "Loan application updated successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadApplications();
                btnClear_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error updating loan application: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            _selectedApplicationId = 0;

            cmbCustomer.SelectedIndex = -1;
            cmbLoanProduct.SelectedIndex = -1;
            cmbLoanProductTerm.DataSource = null;
            cmbCoMaker.SelectedIndex = -1;

            txtRequestedAmount.Clear();
            txtLoanPurpose.Clear();

            dtpDesiredReleaseDate.Checked = false;

            txtCollateralDescription.Clear();
            txtCollateralEstimatedValue.Clear();
            txtCollateralOwner.Clear();

            dgvLoanApplications.ClearSelection();

            btnEvaluateApplication.Enabled = false;
        }

        private void dgvLoanApplications_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            LoanApplication application =
                dgvLoanApplications.Rows[e.RowIndex].DataBoundItem as LoanApplication;

            if (application == null)
                return;

            _selectedApplicationId = application.ApplicationId;

            btnEvaluateApplication.Enabled =
            application.ApplicationStatus == "Pending" ||
            application.ApplicationStatus == "Under Review";

            cmbCustomer.SelectedValue = application.CustomerId;

            // Find the loan product associated with the selected term.
            foreach (LoanProduct product in _loanProductManager.GetAll())
            {
                List<LoanProductTerm> terms =
                    _loanProductManager.GetTermsByProductId(product.LoanProductId);

                if (terms.Exists(t =>
                    t.LoanProductTermId == application.LoanProductTermId))
                {
                    cmbLoanProduct.SelectedValue = product.LoanProductId;
                    cmbLoanProductTerm.SelectedValue = application.LoanProductTermId;
                    break;
                }
            }

            txtRequestedAmount.Text =
                application.RequestedAmount.ToString(CultureInfo.InvariantCulture);

            txtLoanPurpose.Text = application.LoanPurpose;

            if (application.DesiredReleaseDate.HasValue)
            {
                dtpDesiredReleaseDate.Value =
                    application.DesiredReleaseDate.Value;
                dtpDesiredReleaseDate.Checked = true;
            }
            else
            {
                dtpDesiredReleaseDate.Checked = false;
            }

            if (application.CoMakerCustomerId.HasValue)
                cmbCoMaker.SelectedValue = application.CoMakerCustomerId.Value;
            else
                cmbCoMaker.SelectedIndex = -1;

            txtCollateralDescription.Text = application.CollateralDescription ?? "";

            txtCollateralEstimatedValue.Text =
                application.CollateralEstimatedValue.HasValue
                    ? application.CollateralEstimatedValue.Value.ToString(CultureInfo.InvariantCulture)
                    : "";

            txtCollateralOwner.Text = application.CollateralOwner ?? "";
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadApplications();
        }

        private void cmbStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbStatusFilter.SelectedItem == null)
                return;

            string selectedStatus = cmbStatusFilter.SelectedItem.ToString();

            if (selectedStatus == "All")
            {
                LoadApplications();
            }
            else
            {
                List<LoanApplication> applications =
                    _loanApplicationManager.GetByStatus(selectedStatus);

                dgvLoanApplications.DataSource = null;
                dgvLoanApplications.DataSource = applications;

                FormatApplicationGrid();
            }

            _selectedApplicationId = 0;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                MessageBox.Show("Please enter an Application ID or customer name.");
                return;
            }

            try
            {
                List<LoanApplication> applications =
                    _loanApplicationManager.GetAll();

                List<LoanApplication> filteredApplications =
                    applications.FindAll(a =>
                        a.ApplicationId.ToString().Contains(searchText) ||
                        _customerManager.GetCustomerById(a.CustomerId)
                            .Fullname.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0
                    );

                dgvLoanApplications.DataSource = null;
                dgvLoanApplications.DataSource = filteredApplications;

                FormatApplicationGrid();

                _selectedApplicationId = 0;

                if (filteredApplications.Count == 0)
                {
                    MessageBox.Show("No matching loan applications found.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error searching loan applications: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnEvaluateApplication_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedApplicationId <= 0)
                {
                    MessageBox.Show("Please select a loan application to evaluate.");
                    return;
                }

                LoanEvaluation evaluation =
                    _loanEvaluationProcessor.EvaluateApplication(
                        _selectedApplicationId,
                        null);

                MessageBox.Show(
                    "Loan Evaluation Completed!\n\n" +
                    "Application ID: " + evaluation.ApplicationId + "\n" +
                    "Evaluation ID: " + evaluation.EvaluationId + "\n" +
                    "Credit Score: " +
                    (evaluation.CreditScore.HasValue
                        ? evaluation.CreditScore.Value.ToString()
                        : "Not Assessed") + "\n" +
                    "Existing Loan Count: " + evaluation.ExistingLoanCount + "\n" +
                    "Evaluation Result: " + evaluation.EvaluationResult,
                    "Evaluation Result",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadApplications();
                btnClear_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error evaluating loan application: " + ex.Message,
                    "Evaluation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}

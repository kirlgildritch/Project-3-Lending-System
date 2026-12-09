using Krypton.Toolkit;
using LendingSystem.Calculators;
using LendingSystem.Data;
using LendingSystem.Interfaces;
using LendingSystem.Managers;
using LendingSystem.Models;
using LendingSystem.Security;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
namespace LendingSystem.Forms
{
    public partial class LoanApplicationForm : Form
    {
        private readonly LoanProductManager _loanProductManager;
        private readonly LoanApplicationManager _loanApplicationManager;
        private readonly CustomerManager _customerManager;
        private readonly LoanEvaluationProcessor _loanEvaluationProcessor;
        private readonly ILoanRepository _loanRepository;
        private readonly LoanManager _loanManager;
        private int _selectedApplicationId = 0;

        public LoanApplicationForm()
        {
            InitializeComponent();
            ApplyTheme();

            ILoanProductRepository loanProductRepository =
                new LoanProductRepository();
            _loanProductManager = new LoanProductManager(loanProductRepository);

            _loanApplicationManager = new LoanApplicationManager(
                new LoanApplicationRepository(),
                new UserManager(new UserRepository()),
                new LoanApprovalDecisionRepository(),
                new LoanApprovalConditionManager(new LoanApprovalConditionRepository()),
                loanProductRepository);

            _customerManager = new CustomerManager();

            CreditScoreManager creditScoreManager =
                new CreditScoreManager(
                    new CreditScoreRepository(),
                    new CreditScoreCalculator());

            _loanRepository = new LoanRepository();
            _loanManager = new LoanManager(
                _loanRepository,
                _customerManager,
                _loanApplicationManager,
                _loanProductManager);

            LoanEvaluationManager evaluationManager =
                new LoanEvaluationManager(
                    new LoanEvaluationRepository());

            _loanEvaluationProcessor = new LoanEvaluationProcessor(
                _loanApplicationManager,
                creditScoreManager,
                _loanManager,
                new LoanEvaluator(),
                evaluationManager);

        }

        private void ApplyTheme()
        {
            Color background = Color.FromArgb(15, 23, 42);
            Color card = Color.FromArgb(30, 41, 59);
            Color input = Color.FromArgb(15, 23, 42);
            Color border = Color.FromArgb(71, 85, 105);

            BackColor = background;
            panelBackground.StateCommon.Color1 = background;
            panelBackground.StateCommon.Color2 = background;
            panelApplicationDetails.StateCommon.Color1 = card;
            panelApplicationDetails.StateCommon.Color2 = card;
            panelRecords.StateCommon.Color1 = card;
            panelRecords.StateCommon.Color2 = card;

            Label[] labels =
            {
                lblTitle, lblDescription, lblDetailsTitle, lblCustomer, lblCoMaker,
                lblLoanProduct, lblLoanProductTerm, lblRequestedAmount, lblLoanPurpose,
                lblDesiredReleaseDate, lblCollateralSection, lblCollateralDescription,
                lblCollateralEstimatedValue, lblCollateralOwner, lblRecordsTitle,
                lblStatusFilter, lblSearch, lblSelectedStatus
            };
            foreach (Label label in labels)
            {
                label.BackColor = Color.Transparent;
                label.ForeColor = label == lblTitle || label == lblDetailsTitle || label == lblRecordsTitle
                    ? Color.White
                    : Color.FromArgb(203, 213, 225);
            }

            lblTitle.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            lblDescription.Font = new Font("Segoe UI", 9F);
            lblDetailsTitle.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            lblRecordsTitle.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            lblCollateralSection.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblSelectedStatus.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);

            KryptonTextBox[] textBoxes =
            {
                txtRequestedAmount, txtLoanPurpose, txtCollateralDescription,
                txtCollateralEstimatedValue, txtCollateralOwner, txtSearch
            };
            foreach (KryptonTextBox textBox in textBoxes)
            {
                textBox.StateCommon.Back.Color1 = input;
                textBox.StateCommon.Content.Color1 = Color.White;
                textBox.StateCommon.Border.Color1 = border;
                textBox.StateCommon.Border.Rounding = 5F;
                textBox.Font = new Font("Segoe UI", 9F);
            }

            KryptonComboBox[] comboBoxes =
            {
                cmbCustomer, cmbCoMaker, cmbLoanProduct, cmbLoanProductTerm, cmbStatusFilter
            };
            foreach (KryptonComboBox comboBox in comboBoxes)
            {
                comboBox.Font = new Font("Segoe UI", 9F);
                comboBox.StateCommon.ComboBox.Back.Color1 = card;
                comboBox.StateCommon.ComboBox.Content.Color1 = Color.White;
                comboBox.StateCommon.ComboBox.Border.Color1 = border;
                comboBox.StateCommon.ComboBox.Border.Rounding = 5F;
            }

            dtpDesiredReleaseDate.StateCommon.Back.Color1 = input;
            dtpDesiredReleaseDate.StateCommon.Content.Color1 = Color.White;
            dtpDesiredReleaseDate.StateCommon.Border.Color1 = border;
            dtpDesiredReleaseDate.StateCommon.Border.Rounding = 5F;

            StyleButton(btnSave, Color.FromArgb(37, 99, 235), Color.FromArgb(29, 78, 216), Color.FromArgb(30, 64, 175));
            StyleButton(btnUpdate, Color.FromArgb(37, 99, 235), Color.FromArgb(29, 78, 216), Color.FromArgb(30, 64, 175));
            StyleButton(btnSearch, Color.FromArgb(51, 65, 85), Color.FromArgb(71, 85, 105), Color.FromArgb(30, 41, 59));
            StyleButton(btnRefresh, Color.FromArgb(51, 65, 85), Color.FromArgb(71, 85, 105), Color.FromArgb(30, 41, 59));
            StyleButton(btnClear, Color.FromArgb(51, 65, 85), Color.FromArgb(71, 85, 105), Color.FromArgb(30, 41, 59));
            StyleButton(btnEvaluateApplication, Color.FromArgb(124, 58, 237), Color.FromArgb(109, 40, 217), Color.FromArgb(91, 33, 182));
            StyleButton(btnCreateLoan, Color.FromArgb(21, 128, 61), Color.FromArgb(22, 163, 74), Color.FromArgb(20, 83, 45));

            dgvLoanApplications.BackgroundColor = background;
            dgvLoanApplications.BorderStyle = BorderStyle.None;
            dgvLoanApplications.GridColor = border;
            dgvLoanApplications.EnableHeadersVisualStyles = false;
            dgvLoanApplications.ColumnHeadersDefaultCellStyle.BackColor = card;
            dgvLoanApplications.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvLoanApplications.ColumnHeadersDefaultCellStyle.SelectionBackColor = card;
            dgvLoanApplications.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            dgvLoanApplications.DefaultCellStyle.BackColor = Color.FromArgb(23, 34, 53);
            dgvLoanApplications.DefaultCellStyle.ForeColor = Color.FromArgb(226, 232, 240);
            dgvLoanApplications.DefaultCellStyle.SelectionBackColor = Color.FromArgb(31, 58, 94);
            dgvLoanApplications.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvLoanApplications.AlternatingRowsDefaultCellStyle.BackColor = card;
            dgvLoanApplications.AlternatingRowsDefaultCellStyle.ForeColor = Color.FromArgb(226, 232, 240);
            dgvLoanApplications.RowHeadersDefaultCellStyle.BackColor = card;
            dgvLoanApplications.RowHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvLoanApplications.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
        }

        private static void StyleButton(KryptonButton button, Color normal, Color hover, Color pressed)
        {
            button.StateCommon.Back.ColorStyle = PaletteColorStyle.Solid;
            button.StateCommon.Back.Color1 = normal;
            button.StateCommon.Back.Color2 = normal;
            button.StateCommon.Border.Rounding = 6F;
            button.StateCommon.Content.ShortText.Color1 = Color.White;
            button.StateCommon.Content.ShortText.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);

            SetButtonState(button.StateNormal, normal);
            SetButtonState(button.StateTracking, hover);
            SetButtonState(button.StatePressed, pressed);
            button.StateNormal.Content.ShortText.Color1 = Color.White;
            button.StateTracking.Content.ShortText.Color1 = Color.White;
            button.StatePressed.Content.ShortText.Color1 = Color.White;

            button.OverrideDefault.Back.Draw = InheritBool.True;
            button.OverrideDefault.Back.ColorStyle = PaletteColorStyle.Solid;
            button.OverrideDefault.Back.Color1 = normal;
            button.OverrideDefault.Back.Color2 = normal;
            button.OverrideDefault.Content.ShortText.Color1 = Color.White;
        }

        private static void SetButtonState(PaletteTriple state, Color color)
        {
            state.Back.Draw = InheritBool.True;
            state.Back.ColorStyle = PaletteColorStyle.Solid;
            state.Back.Color1 = color;
            state.Back.Color2 = color;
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
            ResetSelectedApplication();

            List<LoanApplication> applications =
         _loanApplicationManager.GetAll();

            dgvLoanApplications.DataSource = null;
            dgvLoanApplications.DataSource = applications;

            FormatApplicationGrid();
            dgvLoanApplications.ClearSelection();
        }

        private void ResetSelectedApplication()
        {
            _selectedApplicationId = 0;
            lblSelectedStatus.Text = "Select an application to see its status and available actions.";
            btnEvaluateApplication.Enabled = false;
            btnUpdate.Enabled = false;
            btnCreateLoan.Enabled = false;
            btnCreateLoan.Values.Text = "Create Loan";
        }

        private void UpdateActionEligibility(LoanApplication application)
        {
            ResetSelectedApplication();

            if (application == null)
                return;

            _selectedApplicationId = application.ApplicationId;
            lblSelectedStatus.Text = "Application " + application.ApplicationId + "  •  " +
                (application.ApplicationStatus ?? "Status unavailable");
            btnEvaluateApplication.Enabled =
                application.ApplicationStatus == "Pending" ||
                application.ApplicationStatus == "Under Review";
            btnUpdate.Enabled = string.Equals(
                application.ApplicationStatus,
                "Pending",
                StringComparison.Ordinal);

            bool authorizedUser = UserSession.IsAuthenticated &&
                (UserSession.CurrentUser.Role == "Admin" ||
                 UserSession.CurrentUser.Role == "Loan Officer");

            if (!authorizedUser ||
                application.ApplicationStatus != "Approved" ||
                !application.ApprovedAmount.HasValue ||
                application.ApprovedAmount.Value <= 0)
            {
                return;
            }

            try
            {
                Loan existingLoan =
                    _loanRepository.GetByApplicationId(application.ApplicationId);

                if (existingLoan != null)
                {
                    btnCreateLoan.Values.Text = "Loan Already Created";
                    return;
                }

                btnCreateLoan.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to check whether this application already has a loan. " +
                    "Loan creation has been disabled.\n\n" + ex.Message,
                    "Loan Check Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void dgvLoanApplications_SelectionChanged(object sender, EventArgs e)
        {
            LoanApplication application = null;

            if (dgvLoanApplications.SelectedRows.Count > 0)
            {
                application =
                    dgvLoanApplications.SelectedRows[0].DataBoundItem as LoanApplication;
            }

            UpdateActionEligibility(application);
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

                LoanApplication selectedApplication =
                    dgvLoanApplications.SelectedRows.Count > 0
                        ? dgvLoanApplications.SelectedRows[0].DataBoundItem as LoanApplication
                        : null;

                if (selectedApplication == null ||
                    selectedApplication.ApplicationId != _selectedApplicationId)
                {
                    MessageBox.Show("Please select a loan application to update.");
                    return;
                }

                if (!string.Equals(
                    selectedApplication.ApplicationStatus,
                    "Pending",
                    StringComparison.Ordinal))
                {
                    MessageBox.Show(
                        "Only Pending loan applications can be edited.",
                        "Update Not Allowed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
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
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Update Not Allowed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                LoadApplications();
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
            ResetSelectedApplication();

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

        }

        private void dgvLoanApplications_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            LoanApplication application =
                dgvLoanApplications.Rows[e.RowIndex].DataBoundItem as LoanApplication;

            if (application == null)
            {
                ResetSelectedApplication();
                return;
            }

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
            ResetSelectedApplication();
            dgvLoanApplications.ClearSelection();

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

            ResetSelectedApplication();
            dgvLoanApplications.ClearSelection();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                MessageBox.Show("Please enter an Application ID or customer name.");
                return;
            }

            ResetSelectedApplication();
            dgvLoanApplications.ClearSelection();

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

                ResetSelectedApplication();
                dgvLoanApplications.ClearSelection();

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

        private void btnCreateLoan_Click(object sender, EventArgs e)
        {
            if (_selectedApplicationId <= 0)
            {
                MessageBox.Show(
                    "Please select an approved application first.",
                    "No Application Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                ResetSelectedApplication();
                return;
            }

            try
            {
                Loan loan =
                    _loanManager.CreateLoanFromApprovedApplication(_selectedApplicationId);

                if (loan == null)
                {
                    MessageBox.Show(
                        "The loan was created, but its details could not be loaded. " +
                        "Refresh the application list before taking further action.",
                        "Loan Created, Details Unavailable",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    LoadApplications();
                    return;
                }

                MessageBox.Show(
                    "Loan created successfully.\nLoan ID: " + loan.LoanId,
                    "Loan Created",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadApplications();
            }
            catch (InvalidOperationException ex)
            {
                ShowLoanCreationError(_selectedApplicationId, ex);
                LoadApplications();
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Access Denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                ResetSelectedApplication();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Invalid Application",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                LoadApplications();
            }
            catch (Exception ex)
            {
                ShowLoanCreationError(_selectedApplicationId, ex);
                LoadApplications();
            }
        }

        private void ShowLoanCreationError(int applicationId, Exception creationError)
        {
            try
            {
                Loan existingLoan = _loanRepository.GetByApplicationId(applicationId);

                if (existingLoan != null)
                {
                    MessageBox.Show(
                        "A loan is associated with this application. Loan ID: " +
                        existingLoan.LoanId + ". Verify the loan before trying again.\n\n" +
                        creationError.Message,
                        "Loan May Already Exist",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show(
                    "Loan creation could not be confirmed. No loan was found in the " +
                    "follow-up check. Refresh and verify the application before trying again.\n\n" +
                    creationError.Message,
                    "Loan Creation Not Confirmed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception verificationError)
            {
                MessageBox.Show(
                    "Loan creation could not be confirmed. A loan may already exist, " +
                    "but its record could not be checked. Verify the application before trying again.\n\n" +
                    "Creation error: " + creationError.Message + "\n\n" +
                    "Verification error: " + verificationError.Message,
                    "Loan Creation Not Confirmed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
    }
}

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

namespace LendingSystem.Forms
{
    public partial class LoanApplicationForm : Form
    {
        private readonly LoanProductManager _loanProductManager;
        private readonly LoanApplicationManager _loanApplicationManager;
        private readonly CustomerManager _customerManager;
        public LoanApplicationForm()
        {
            InitializeComponent();


            _loanApplicationManager = new LoanApplicationManager(
                new LoanApplicationRepository());

            _loanProductManager = new LoanProductManager(
        new LoanProductRepository());
            _customerManager = new CustomerManager();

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
        }
    }
}

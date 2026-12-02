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

namespace LendingSystem.Forms
{
    public partial class LoanApplicationDocumentForm : Form
    {
        private readonly LoanApplicationManager _loanApplicationManager;
        private readonly LoanApplicationDocumentManager _loanApplicationDocumentManager;
        private readonly CustomerManager _customerManager;

        private int _selectedLoanApplicationDocumentId = 0;
        public LoanApplicationDocumentForm()
        {
            InitializeComponent();
            _loanApplicationManager = new LoanApplicationManager(new LoanApplicationRepository());
            _loanApplicationDocumentManager = new LoanApplicationDocumentManager(new LoanApplicationDocumentRepository());
            _customerManager = new CustomerManager();

            cmbDocumentStatus.Items.Clear();
            cmbDocumentStatus.Items.Add("Not Submitted");
            cmbDocumentStatus.Items.Add("Submitted");
            cmbDocumentStatus.SelectedIndex = 0;


        

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedLoanApplicationDocumentId == 0)
            {
                MessageBox.Show(
                    "Please select a document first.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                LoanApplicationDocument document = new LoanApplicationDocument
                {
                    LoanApplicationDocumentId = _selectedLoanApplicationDocumentId,
                    IsSubmitted = cmbDocumentStatus.SelectedItem.ToString() == "Submitted",
                    SubmittedAt = dtpSubmissionDate.Checked
                        ? dtpSubmissionDate.Value
                        : (DateTime?)null,
                    Remarks = txtRemarks.Text.Trim()
                };

                _loanApplicationDocumentManager.Update(document);

                MessageBox.Show(
                    "Document updated successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                if (cmbApplication.SelectedItem is LoanApplication application)
                {
                    LoadDocuments(application.ApplicationId);
                }

                btnClear_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error updating document: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            _selectedLoanApplicationDocumentId = 0;

            cmbDocumentStatus.SelectedIndex = 0;
            dtpSubmissionDate.Checked = false;
            txtRemarks.Clear();

            dgvDocuments.ClearSelection();
        }

        private void LoanApplicationDocumentForm_Load(object sender, EventArgs e)
        {
       
            LoadApplications();
        }

        private void LoadApplications()
        {
            try
            {
                List<LoanApplication> applications = _loanApplicationManager.GetAll();
      
                cmbApplication.DataSource = null;
                cmbApplication.DisplayMember = "ApplicationId";
                cmbApplication.ValueMember = "ApplicationId";
                cmbApplication.DataSource = applications;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading loan applications: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void cmbApplication_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbApplication.SelectedItem is LoanApplication application)
            {
                LoadBorrower(application.CustomerId);
                LoadDocuments(application.ApplicationId);
            }
        }

        private void LoadBorrower(int customerId)
        {
            try
            {
                Customer customer = _customerManager.GetCustomerById(customerId);

                if (customer != null)
                {
                    txtBorrower.Text = customer.Fullname;
                }
                else
                {
                    txtBorrower.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading borrower information: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void LoadDocuments(int applicationId)
        {
            try
            {
                List<LoanApplicationDocument> documents =
                    _loanApplicationDocumentManager.GetByApplicationId(applicationId);

                dgvDocuments.DataSource = null;
                dgvDocuments.DataSource = documents;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading application documents: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void dgvDocuments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvDocuments.Rows[e.RowIndex];

            _selectedLoanApplicationDocumentId =
                Convert.ToInt32(row.Cells["LoanApplicationDocumentId"].Value);

            bool isSubmitted =
                Convert.ToBoolean(row.Cells["IsSubmitted"].Value);

            cmbDocumentStatus.SelectedItem = isSubmitted
                ? "Submitted"
                : "Not Submitted";

            object submittedAtValue = row.Cells["SubmittedAt"].Value;

            if (submittedAtValue != null && submittedAtValue != DBNull.Value)
            {
                dtpSubmissionDate.Value = Convert.ToDateTime(submittedAtValue);
                dtpSubmissionDate.Checked = true;
            }
            else
            {
                dtpSubmissionDate.Checked = false;
            }

            txtRemarks.Text = Convert.ToString(
                row.Cells["Remarks"].Value
            );
        }
    }
}

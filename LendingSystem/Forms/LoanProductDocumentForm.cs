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
    public partial class LoanProductDocumentForm : Form
    {
        private readonly LoanProductManager _loanProductManager;
        private readonly LoanProductDocumentManager _loanProductDocumentManager;

        private int _selectedLoanProductDocumentId = 0;
        public LoanProductDocumentForm()
        {
            InitializeComponent();

            _loanProductManager = new LoanProductManager(
        new LoanProductRepository());

            _loanProductDocumentManager = new LoanProductDocumentManager(
                new LoanProductDocumentRepository());
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbLoanProduct.SelectedValue == null ||
    !(cmbLoanProduct.SelectedValue is int))
            {
                MessageBox.Show(
                    "Please select a loan product.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (string.IsNullOrWhiteSpace(txtDocumentName.Text))
            {
                MessageBox.Show(
                    "Please enter a document name.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtDocumentName.Focus();
                return;
            }

            try
            {
                LoanProductDocument document = new LoanProductDocument
                {
                    LoanProductId = Convert.ToInt32(cmbLoanProduct.SelectedValue),
                    DocumentName = txtDocumentName.Text.Trim(),
                    IsRequired = chkIsRequired.Checked
                };

                _loanProductDocumentManager.Add(document);

                MessageBox.Show(
                    "Document added successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadDocuments(document.LoanProductId);

                txtDocumentName.Clear();
                chkIsRequired.Checked = true;
                _selectedLoanProductDocumentId = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedLoanProductDocumentId <= 0)
            {
                MessageBox.Show(
                    "Please select a document to delete.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this document?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                int loanProductId =
                    Convert.ToInt32(cmbLoanProduct.SelectedValue);

                _loanProductDocumentManager.Delete(
                    _selectedLoanProductDocumentId);

                MessageBox.Show(
                    "Document deleted successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadDocuments(loanProductId);

                txtDocumentName.Clear();
                chkIsRequired.Checked = true;
                _selectedLoanProductDocumentId = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedLoanProductDocumentId <= 0)
            {
                MessageBox.Show(
                    "Please select a document to update.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (cmbLoanProduct.SelectedValue == null ||
                !(cmbLoanProduct.SelectedValue is int))
            {
                MessageBox.Show(
                    "Please select a loan product.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (string.IsNullOrWhiteSpace(txtDocumentName.Text))
            {
                MessageBox.Show(
                    "Please enter a document name.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtDocumentName.Focus();
                return;
            }

            try
            {
                LoanProductDocument document = new LoanProductDocument
                {
                    LoanProductDocumentId = _selectedLoanProductDocumentId,
                    LoanProductId = Convert.ToInt32(cmbLoanProduct.SelectedValue),
                    DocumentName = txtDocumentName.Text.Trim(),
                    IsRequired = chkIsRequired.Checked
                };

                _loanProductDocumentManager.Update(document);

                MessageBox.Show(
                    "Document updated successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadDocuments(document.LoanProductId);

                txtDocumentName.Clear();
                chkIsRequired.Checked = true;
                _selectedLoanProductDocumentId = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtDocumentName.Clear();
            chkIsRequired.Checked = true;

            _selectedLoanProductDocumentId = 0;

            dgvDocuments.ClearSelection();

            txtDocumentName.Focus();
        }

        private void LoanProductDocumentForm_Load(object sender, EventArgs e)
        {
            cmbLoanProduct.DataSource = _loanProductManager.GetAll();

            cmbLoanProduct.DisplayMember = "ProductName";
            cmbLoanProduct.ValueMember = "LoanProductId";

            cmbLoanProduct.SelectedIndex = -1;
        }

        private void cmbLoanProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbLoanProduct.SelectedValue == null ||
        !(cmbLoanProduct.SelectedValue is int))
            {
                dgvDocuments.DataSource = null;
                return;
            }

            int loanProductId = Convert.ToInt32(cmbLoanProduct.SelectedValue);

            LoadDocuments(loanProductId);
        }
        private void LoadDocuments(int loanProductId)
        {
            dgvDocuments.DataSource = null;

            dgvDocuments.DataSource =
                _loanProductDocumentManager.GetByLoanProductId(loanProductId);

            dgvDocuments.Columns["LoanProductDocumentId"].Visible = false;
            dgvDocuments.Columns["LoanProductId"].Visible = false;

            dgvDocuments.Columns["DocumentName"].HeaderText = "Document Name";
            dgvDocuments.Columns["IsRequired"].HeaderText = "Required";
        }

        private void dgvDocuments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvDocuments.Rows[e.RowIndex];

            _selectedLoanProductDocumentId =
                Convert.ToInt32(row.Cells["LoanProductDocumentId"].Value);

            txtDocumentName.Text =
                row.Cells["DocumentName"].Value.ToString();

            chkIsRequired.Checked =
                Convert.ToBoolean(row.Cells["IsRequired"].Value);
        }
    }
}

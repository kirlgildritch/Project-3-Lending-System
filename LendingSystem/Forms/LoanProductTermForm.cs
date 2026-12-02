using LendingSystem.Data;
using LendingSystem.Managers;
using LendingSystem.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LendingSystem.Forms
{
    public partial class LoanProductTermForm : Form
    {
        private readonly LoanProductManager _loanProductManager;
        private int _loanProductId;
        private int? _selectedTermId;
        public LoanProductTermForm()
        {
            InitializeComponent();
            _loanProductManager = new LoanProductManager(new LoanProductRepository());
        }
        public LoanProductTermForm(int loanProductId, string productName)
    : this()
        {
            _loanProductId = loanProductId;
            lblProductName.Text = "Loan Product: " + productName;
        }

        private void LoanProductTermForm_Load(object sender, EventArgs e)
        {
            btnAddTerm.Enabled = true;
            btnUpdateTerm.Enabled = false;
            btnDeleteTerm.Enabled = false;
            LoadLoanTerms();
        }
        private void LoadLoanTerms()
        {
            dgvLoanTerms.DataSource = null;
            dgvLoanTerms.DataSource = _loanProductManager.GetTermsByProductId(_loanProductId);

            dgvLoanTerms.Columns["LoanProductTermId"].Visible = false;
            dgvLoanTerms.Columns["LoanProductId"].Visible = false;

            dgvLoanTerms.Columns["TermMonths"].HeaderText = "Term (Months)";
        }

        private void dgvLoanTerms_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvLoanTerms.Rows[e.RowIndex];

            _selectedTermId = Convert.ToInt32(row.Cells["LoanProductTermId"].Value);
            txtTermMonths.Text = row.Cells["TermMonths"].Value.ToString();

            btnAddTerm.Enabled = false;
            btnUpdateTerm.Enabled = true;
            btnDeleteTerm.Enabled = true;

        }

        private void btnAddTerm_Click(object sender, EventArgs e)
        {
            int termMonths;

            if (!int.TryParse(txtTermMonths.Text.Trim(), out termMonths))
            {
                MessageBox.Show("Please enter a valid number of months.",
                    "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                LoanProductTerm term = new LoanProductTerm
                {
                    LoanProductId = _loanProductId,
                    TermMonths = termMonths
                };

                _loanProductManager.AddTerm(term);

                MessageBox.Show("Loan term added successfully.",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadLoanTerms();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearFields()
        {
            txtTermMonths.Clear();

            _selectedTermId = null;

            btnAddTerm.Enabled = true;
            btnUpdateTerm.Enabled = false;
            btnDeleteTerm.Enabled = false;

            dgvLoanTerms.ClearSelection();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void btnUpdateTerm_Click(object sender, EventArgs e)
        {
            if (!_selectedTermId.HasValue)
            {
                MessageBox.Show("Please select a loan term first.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int termMonths;

            if (!int.TryParse(txtTermMonths.Text.Trim(), out termMonths))
            {
                MessageBox.Show("Please enter a valid number of months.",
                    "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                LoanProductTerm term = new LoanProductTerm
                {
                    LoanProductTermId = _selectedTermId.Value,
                    LoanProductId = _loanProductId,
                    TermMonths = termMonths
                };

                _loanProductManager.UpdateTerm(term);

                MessageBox.Show("Loan term updated successfully.",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadLoanTerms();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteTerm_Click(object sender, EventArgs e)
        {
            if (!_selectedTermId.HasValue)
            {
                MessageBox.Show("Please select a loan term first.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this loan term?",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _loanProductManager.DeleteTerm(_selectedTermId.Value);

                MessageBox.Show("Loan term deleted successfully.",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadLoanTerms();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to delete this loan term. It may already be used by a loan application.\n\n" + ex.Message,
                    "Deletion Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}

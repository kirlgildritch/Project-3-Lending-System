using LendingSystem.Data;
using LendingSystem.Managers;
using LendingSystem.Models;
using System;
using System.Linq;
using System.Windows.Forms;
namespace LendingSystem.Forms.LoanProducts.Views
{
    public partial class LoanTermsView : UserControl
    {
        private readonly LoanProductManager _loanProductManager =
    new LoanProductManager(new LoanProductRepository());
        public event EventHandler NextRequested;

        private int _loanProductId;
        public LoanTermsView()
        {
            InitializeComponent();


        }

        public LoanTermsView(int loanProductId) : this()
        {
            _loanProductId = loanProductId;
        }
        private void LoadLoanTerms()
        {
            try
            {
                dgvLoanTerms.AutoGenerateColumns = false;

                dgvLoanTerms.DataSource = _loanProductManager
                    .GetTermsByProductId(_loanProductId)
                    .OrderBy(term => term.TermMonths)
                    .ToList();

                dgvLoanTerms.ClearSelection();

                ClearTermSelection();
                btnNext.Enabled = dgvLoanTerms.Rows.Count > 0;
            }
            catch (Exception ex)
            {
                btnNext.Enabled = false;
                MessageBox.Show(ex.Message);
            }
        }

        private bool TryReadTermMonths(out int termMonths)
        {
            if (!int.TryParse(txtTermMonths.Text.Trim(), out termMonths)
                || termMonths <= 0)
            {
                MessageBox.Show("Please enter a positive whole number of months.");

                txtTermMonths.Focus();
                txtTermMonths.SelectAll();

                return false;
            }

            return true;
        }

        private void btnAddTerm_Click(object sender, EventArgs e)
        {
            if (!TryReadTermMonths(out int termMonths))
                return;

            try
            {
                var term = new LoanProductTerm
                {
                    LoanProductId = _loanProductId,
                    TermMonths = termMonths
                };

                _loanProductManager.AddTerm(term);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            txtTermMonths.Clear();


            LoadLoanTerms();

            MessageBox.Show("Loan term added successfully.");
        }

        private void dgvLoanTerms_SelectionChanged(object sender, EventArgs e)
        {
            var term = dgvLoanTerms.SelectedRows.Count > 0
       ? dgvLoanTerms.SelectedRows[0].DataBoundItem as LoanProductTerm
       : null;

            bool hasSelection = term != null;

            btnAddTerm.Enabled = !hasSelection;
            btnUpdateTerm.Enabled = hasSelection;
            btnDeleteTerm.Enabled = hasSelection;

            if (hasSelection)
            {
                txtTermMonths.Text = term.TermMonths.ToString();
            }

            btnClear.Enabled = true;
        }

        private void btnUpdateTerm_Click(object sender, EventArgs e)
        {
            if (dgvLoanTerms.SelectedRows.Count == 0)
                return;

            var selectedTerm = dgvLoanTerms.SelectedRows[0]
                .DataBoundItem as LoanProductTerm;

            if (selectedTerm == null)
                return;

            if (!TryReadTermMonths(out int termMonths))
                return;
            if (termMonths == selectedTerm.TermMonths)
            {
                MessageBox.Show(
                    "No changes were made.",
                    "No Changes",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            try
            {
                var term = new LoanProductTerm
                {
                    LoanProductTermId = selectedTerm.LoanProductTermId,
                    LoanProductId = _loanProductId,
                    TermMonths = termMonths
                };

                _loanProductManager.UpdateTerm(term);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }

            LoadLoanTerms();
            txtTermMonths.Clear();

            MessageBox.Show("Loan term updated successfully.");
        }

        private void btnDeleteTerm_Click(object sender, EventArgs e)
        {
            if (dgvLoanTerms.SelectedRows.Count == 0)
                return;

            var term = dgvLoanTerms.SelectedRows[0]
                .DataBoundItem as LoanProductTerm;

            if (term == null)
                return;

            var result = MessageBox.Show(
                $"Are you sure you want to delete the {term.TermMonths}-month term?",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                _loanProductManager.DeleteTerm(term.LoanProductTermId);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message,
                    "Unable to Delete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);

                MessageBox.Show(
                    "An unexpected error occurred while deleting the loan term.",
                    "Deletion Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            LoadLoanTerms();
            txtTermMonths.Clear();

            MessageBox.Show("Loan term deleted successfully.");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearTermSelection();
            txtTermMonths.Focus();
        }

        private void LoanTermsView_Load(object sender, EventArgs e)
        {
            if (_loanProductId <= 0)
                return;

            LoadLoanTerms();

            BeginInvoke(new Action(() =>
            {
                txtTermMonths.Focus();
                ClearTermSelection();
            }));
        }

        private void ClearTermSelection()
        {
            dgvLoanTerms.CurrentCell = null;
            dgvLoanTerms.ClearSelection();

            txtTermMonths.Clear();

            btnAddTerm.Enabled = true;
            btnClear.Enabled = true;
            btnUpdateTerm.Enabled = false;
            btnDeleteTerm.Enabled = false;
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            NextRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}

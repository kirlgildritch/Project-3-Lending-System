using LendingSystem.Data;
using LendingSystem.Managers;
using LendingSystem.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;


namespace LendingSystem.Forms.LoanProducts.Views
{
    public partial class ProductDocumentsView : UserControl
    {

        public event EventHandler FinishRequested;
        private readonly LoanProductDocumentManager _documentManager =
    new LoanProductDocumentManager(
        new LoanProductDocumentRepository());

        private int _loanProductId;
        public ProductDocumentsView()
        {
            InitializeComponent();
        }
        public ProductDocumentsView(int loanProductId) : this()
        {
            _loanProductId = loanProductId;
        }
        private void LoadDocuments()
        {
            try
            {
                var documents = _documentManager
                    .GetByLoanProductId(_loanProductId)
                    ?? new List<LoanProductDocument>();

                dgvDocuments.AutoGenerateColumns = false;

                dgvDocuments.DataSource = documents
                    .OrderBy(d => d.DocumentName)
                    .ToList();

                ClearDocumentSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ClearDocumentSelection()
        {
            dgvDocuments.CurrentCell = null;
            dgvDocuments.ClearSelection();

            txtDocumentName.Clear();
            chkIsRequired.Checked = true;

            btnAddDocument.Enabled = true;
            btnClear.Enabled = true;
            btnUpdateDocument.Enabled = false;
            btnDeleteDocument.Enabled = false;
        }

        private void ProductDocumentsView_Load(object sender, EventArgs e)
        {
            if (_loanProductId <= 0)
                return;

            LoadDocuments();

            BeginInvoke(new Action(() =>
            {
                txtDocumentName.Focus();
                ClearDocumentSelection();
            }));
        }

        private void dgvDocuments_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            var grid = sender as DataGridView;

            if (grid == null || e.ColumnIndex >= grid.Columns.Count)
                return;

            if (grid.Columns[e.ColumnIndex].DataPropertyName != "IsRequired")
                return;

            if (e.Value is bool isRequired)
            {
                e.Value = isRequired ? "Required" : "Optional";
                e.FormattingApplied = true;
            }
        }
        private bool TryReadDocumentName(out string documentName)
        {
            documentName = txtDocumentName.Text.Trim();

            if (string.IsNullOrWhiteSpace(documentName))
            {
                MessageBox.Show("Please enter a document name.");
                txtDocumentName.Focus();
                return false;
            }

            return true;
        }

        private void btnAddDocument_Click(object sender, EventArgs e)
        {
            if (_loanProductId <= 0)
                return;

            if (!TryReadDocumentName(out string documentName))
                return;

            try
            {
                var document = new LoanProductDocument
                {
                    LoanProductId = _loanProductId,
                    DocumentName = documentName,
                    IsRequired = chkIsRequired.Checked
                };

                _documentManager.Add(document);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            LoadDocuments();
            txtDocumentName.Focus();

            MessageBox.Show("Document added successfully.");
        }

        private void dgvDocuments_SelectionChanged(object sender, EventArgs e)
        {
            var document = dgvDocuments.SelectedRows.Count > 0
      ? dgvDocuments.SelectedRows[0].DataBoundItem as LoanProductDocument
      : null;

            bool hasSelection = document != null;

            btnAddDocument.Enabled = !hasSelection;
            btnUpdateDocument.Enabled = hasSelection;
            btnDeleteDocument.Enabled = hasSelection;
            btnClear.Enabled = true;

            if (hasSelection)
            {
                txtDocumentName.Text = document.DocumentName;
                chkIsRequired.Checked = document.IsRequired;
            }
        }

        private void btnUpdateDocument_Click(object sender, EventArgs e)
        {
            if (dgvDocuments.SelectedRows.Count == 0)
                return;

            var selectedDocument = dgvDocuments.SelectedRows[0]
                .DataBoundItem as LoanProductDocument;

            if (selectedDocument == null)
                return;

            if (!TryReadDocumentName(out string documentName))
                return;

            // Prevent unnecessary updates
            if (documentName == selectedDocument.DocumentName &&
                chkIsRequired.Checked == selectedDocument.IsRequired)
            {
                MessageBox.Show("No changes were made.");
                return;
            }

            try
            {
                var document = new LoanProductDocument
                {
                    LoanProductDocumentId =
                        selectedDocument.LoanProductDocumentId,

                    LoanProductId = _loanProductId,
                    DocumentName = documentName,
                    IsRequired = chkIsRequired.Checked
                };

                _documentManager.Update(document);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }

            LoadDocuments();
            txtDocumentName.Focus();

            MessageBox.Show("Document updated successfully.");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearDocumentSelection();
            txtDocumentName.Focus();
        }

        private void btnDeleteDocument_Click(object sender, EventArgs e)
        {
            if (dgvDocuments.SelectedRows.Count == 0)
                return;

            var document = dgvDocuments.SelectedRows[0]
                .DataBoundItem as LoanProductDocument;

            if (document == null)
                return;

            var result = MessageBox.Show(
                $"Are you sure you want to delete '{document.DocumentName}'?",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                _documentManager.Delete(document.LoanProductDocumentId);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Unable to Delete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);

                MessageBox.Show(
                    "An unexpected error occurred while deleting the document.",
                    "Deletion Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            LoadDocuments();
            txtDocumentName.Focus();

            MessageBox.Show("Document deleted successfully.");
        }

        private void btnFinish_Click(object sender, EventArgs e)
        {
            FinishRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}

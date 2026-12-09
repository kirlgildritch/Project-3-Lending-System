using LendingSystem.Data;
using LendingSystem.Managers;
using LendingSystem.Models;
using Krypton.Toolkit;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace LendingSystem.Forms
{
    public partial class LoanProductDocumentForm : Form
    {
        private readonly LoanProductManager _loanProductManager;
        private readonly LoanProductDocumentManager _loanProductDocumentManager;
        private readonly List<LoanProductDocument> _documents = new List<LoanProductDocument>();
        private int _selectedLoanProductDocumentId;
        private bool _isLoadingProducts;
        private bool _isRenderingCards;

        public LoanProductDocumentForm()
        {
            InitializeComponent();

            _loanProductManager = new LoanProductManager(new LoanProductRepository());
            _loanProductDocumentManager = new LoanProductDocumentManager(new LoanProductDocumentRepository());

            ApplyTheme();
            flowDocuments.SizeChanged += flowDocuments_SizeChanged;
            UpdateActionStates();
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
            panelDocuments.StateCommon.Color1 = card;
            panelDocuments.StateCommon.Color2 = card;
            panelDetails.StateCommon.Color1 = card;
            panelDetails.StateCommon.Color2 = card;

            tableActions.Dock = DockStyle.None;
            tableActions.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            tableActions.Height = 100;

            Label[] labels = { lblTitle, lblDescription, lblLoanProduct, lblSelectedProduct,
                lblDocumentsTitle, lblEmptyDocuments, lblDetailsTitle, lblDetailsDescription, lblDocumentName };
            foreach (Label label in labels)
            {
                label.BackColor = Color.Transparent;
                label.ForeColor = label == lblTitle || label == lblDocumentsTitle || label == lblDetailsTitle
                    ? Color.White
                    : Color.FromArgb(148, 163, 184);
            }

            lblTitle.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            lblDescription.Font = new Font("Segoe UI", 9F);
            lblLoanProduct.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblSelectedProduct.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblDocumentsTitle.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            lblDetailsTitle.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold);
            lblDetailsDescription.Font = new Font("Segoe UI", 9F);
            lblDocumentName.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblEmptyDocuments.Font = new Font("Segoe UI", 10F);

            cmbLoanProduct.Font = new Font("Segoe UI", 9F);
            cmbLoanProduct.StateCommon.ComboBox.Back.Color1 = card;
            cmbLoanProduct.StateCommon.ComboBox.Content.Color1 = Color.White;
            cmbLoanProduct.StateCommon.ComboBox.Border.Color1 = border;
            cmbLoanProduct.StateCommon.ComboBox.Border.Rounding = 5F;

            txtDocumentName.Font = new Font("Segoe UI", 9F);
            txtDocumentName.StateCommon.Back.Color1 = input;
            txtDocumentName.StateCommon.Content.Color1 = Color.White;
            txtDocumentName.StateCommon.Border.Color1 = border;
            txtDocumentName.StateCommon.Border.Rounding = 5F;

            chkIsRequired.BackColor = card;
            chkIsRequired.ForeColor = Color.FromArgb(226, 232, 240);
            chkIsRequired.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);

            StyleButton(btnAdd, Color.FromArgb(37, 99, 235), Color.FromArgb(29, 78, 216), Color.FromArgb(30, 64, 175));
            StyleButton(btnUpdate, Color.FromArgb(37, 99, 235), Color.FromArgb(29, 78, 216), Color.FromArgb(30, 64, 175));
            StyleButton(btnClear, Color.FromArgb(51, 65, 85), Color.FromArgb(71, 85, 105), Color.FromArgb(30, 41, 59));
            StyleButton(btnDelete, Color.FromArgb(127, 29, 29), Color.FromArgb(153, 27, 27), Color.FromArgb(69, 10, 10));
        }

        private static void StyleButton(KryptonButton button, Color normal, Color hover, Color pressed)
        {
            button.StateCommon.Back.ColorStyle = PaletteColorStyle.Solid;
            button.StateCommon.Back.Color1 = normal;
            button.StateCommon.Back.Color2 = normal;
            button.StateCommon.Content.ShortText.Color1 = Color.White;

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

        private void LoanProductDocumentForm_Load(object sender, EventArgs e)
        {
            try
            {
                _isLoadingProducts = true;
                List<LoanProduct> products = _loanProductManager.GetAll() ?? new List<LoanProduct>();
                cmbLoanProduct.DataSource = null;
                cmbLoanProduct.DisplayMember = "ProductName";
                cmbLoanProduct.ValueMember = "LoanProductId";
                cmbLoanProduct.DataSource = products;
                cmbLoanProduct.SelectedIndex = -1;
                lblSelectedProduct.Text = "Select a loan product to view its documents.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Unable to Load Loan Products",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isLoadingProducts = false;
                ClearFields();
                UpdateActionStates();
            }
        }

        private void cmbLoanProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoadingProducts)
                return;

            ClearFields();
            int loanProductId;
            if (!TryGetSelectedProductId(out loanProductId))
            {
                _documents.Clear();
                lblSelectedProduct.Text = "Select a loan product to view its documents.";
                RenderDocumentCards();
                UpdateActionStates();
                return;
            }

            LoanProduct selectedProduct = cmbLoanProduct.SelectedItem as LoanProduct;
            lblSelectedProduct.Text = selectedProduct == null || string.IsNullOrWhiteSpace(selectedProduct.ProductName)
                ? "Selected loan product"
                : "Selected product: " + selectedProduct.ProductName;

            LoadDocuments(loanProductId);
            UpdateActionStates();
        }

        private bool TryGetSelectedProductId(out int loanProductId)
        {
            loanProductId = 0;
            if (cmbLoanProduct.SelectedValue is int)
                loanProductId = (int)cmbLoanProduct.SelectedValue;
            else
            {
                LoanProduct selectedProduct = cmbLoanProduct.SelectedItem as LoanProduct;
                if (selectedProduct != null)
                    loanProductId = selectedProduct.LoanProductId;
            }

            return loanProductId > 0;
        }

        private void LoadDocuments(int loanProductId)
        {
            try
            {
                List<LoanProductDocument> documents = _loanProductDocumentManager.GetByLoanProductId(loanProductId);
                _documents.Clear();
                if (documents != null)
                {
                    _documents.AddRange(documents
                        .OrderBy(document => document.DocumentName, StringComparer.OrdinalIgnoreCase)
                        .ThenBy(document => document.LoanProductDocumentId));
                }

                RenderDocumentCards();
            }
            catch (Exception ex)
            {
                _documents.Clear();
                RenderDocumentCards();
                lblEmptyDocuments.Text = "Unable to load this product's document requirements.";
                MessageBox.Show(ex.Message, "Unable to Load Documents",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RenderDocumentCards()
        {
            if (flowDocuments == null || flowDocuments.IsDisposed)
                return;

            _isRenderingCards = true;
            flowDocuments.SuspendLayout();
            try
            {
                for (int index = flowDocuments.Controls.Count - 1; index >= 0; index--)
                {
                    Control oldCard = flowDocuments.Controls[index];
                    flowDocuments.Controls.RemoveAt(index);
                    oldCard.Dispose();
                }

                int cardWidth = Math.Max(220,
                    flowDocuments.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 14);
                foreach (LoanProductDocument document in _documents)
                {
                    flowDocuments.Controls.Add(CreateDocumentCard(document, cardWidth,
                        document.LoanProductDocumentId == _selectedLoanProductDocumentId));
                }

                bool hasDocuments = _documents.Count > 0;
                flowDocuments.Visible = hasDocuments;
                lblEmptyDocuments.Visible = !hasDocuments;
                if (!hasDocuments)
                {
                    int selectedProductId;
                    lblEmptyDocuments.Text = TryGetSelectedProductId(out selectedProductId)
                        ? "No document requirements have been added for this product."
                        : "Select a loan product to view its document requirements.";
                }
            }
            finally
            {
                flowDocuments.ResumeLayout(true);
                _isRenderingCards = false;
            }
        }

        private KryptonPanel CreateDocumentCard(LoanProductDocument document, int width, bool selected)
        {
            Color cardColor = selected ? Color.FromArgb(31, 58, 94) : Color.FromArgb(30, 41, 59);
            KryptonPanel card = new KryptonPanel
            {
                Width = width,
                Height = 96,
                Margin = new Padding(0, 0, 0, 10),
                Padding = new Padding(14),
                Tag = document.LoanProductDocumentId,
                Cursor = Cursors.Hand
            };
            card.StateCommon.Color1 = cardColor;
            card.StateCommon.Color2 = cardColor;
            card.Click += documentCard_Click;

            Label name = CreateCardLabel(document.DocumentName ?? "(Name unavailable)", 12F, FontStyle.Bold, Color.White);
            name.Location = new Point(14, 10);
            name.Size = new Size(Math.Max(100, width - 28), 42);
            name.AutoEllipsis = true;

            string requirement = document.IsRequired ? "REQUIRED" : "OPTIONAL";
            Color statusColor = document.IsRequired
                ? Color.FromArgb(74, 222, 128)
                : Color.FromArgb(147, 197, 253);
            Label status = CreateCardLabel(requirement, 8.5F, FontStyle.Bold, statusColor);
            status.Location = new Point(14, 58);
            status.Size = new Size(width - 28, 20);

            AddDocumentCardControl(card, name);
            AddDocumentCardControl(card, status);
            return card;
        }

        private static Label CreateCardLabel(string text, float size, FontStyle style, Color color)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI", size, style),
                ForeColor = color,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };
        }

        private void AddDocumentCardControl(KryptonPanel card, Control control)
        {
            control.Click += documentCard_Click;
            card.Controls.Add(control);
        }

        private void documentCard_Click(object sender, EventArgs e)
        {
            if (_isRenderingCards)
                return;

            Control source = sender as Control;
            while (source != null && !(source is KryptonPanel))
                source = source.Parent;

            KryptonPanel card = source as KryptonPanel;
            if (card == null || !(card.Tag is int))
                return;

            SelectDocument((int)card.Tag);
        }

        private void SelectDocument(int documentId)
        {
            LoanProductDocument document = _documents.FirstOrDefault(item => item.LoanProductDocumentId == documentId);
            if (document == null)
                return;

            _selectedLoanProductDocumentId = document.LoanProductDocumentId;
            txtDocumentName.Text = document.DocumentName ?? string.Empty;
            chkIsRequired.Checked = document.IsRequired;
            UpdateActionStates();
            RenderDocumentCards();
        }

        private bool TryGetDocumentName(out string documentName)
        {
            documentName = txtDocumentName.Text.Trim();
            if (string.IsNullOrWhiteSpace(documentName))
            {
                MessageBox.Show("Please enter a document name.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDocumentName.Focus();
                return false;
            }

            if (documentName.Length > 150)
            {
                MessageBox.Show("Document name cannot exceed 150 characters.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDocumentName.Focus();
                txtDocumentName.SelectAll();
                return false;
            }

            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            int loanProductId;
            if (!TryGetSelectedProductId(out loanProductId))
            {
                MessageBox.Show("Please select a loan product.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string documentName;
            if (!TryGetDocumentName(out documentName))
                return;

            try
            {
                LoanProductDocument document = new LoanProductDocument
                {
                    LoanProductId = loanProductId,
                    DocumentName = documentName,
                    IsRequired = chkIsRequired.Checked
                };

                _loanProductDocumentManager.Add(document);
                MessageBox.Show("Document added successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDocuments(loanProductId);
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int loanProductId;
            if (_selectedLoanProductDocumentId <= 0)
            {
                MessageBox.Show("Please select a document to update.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryGetSelectedProductId(out loanProductId))
            {
                MessageBox.Show("Please select a loan product.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string documentName;
            if (!TryGetDocumentName(out documentName))
                return;

            try
            {
                LoanProductDocument document = new LoanProductDocument
                {
                    LoanProductDocumentId = _selectedLoanProductDocumentId,
                    LoanProductId = loanProductId,
                    DocumentName = documentName,
                    IsRequired = chkIsRequired.Checked
                };

                _loanProductDocumentManager.Update(document);
                MessageBox.Show("Document updated successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDocuments(loanProductId);
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int loanProductId;
            if (_selectedLoanProductDocumentId <= 0 || !TryGetSelectedProductId(out loanProductId))
            {
                MessageBox.Show("Please select a document to delete.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this document?", "Confirm Delete",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                _loanProductDocumentManager.Delete(_selectedLoanProductDocumentId);
                MessageBox.Show("Document deleted successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDocuments(loanProductId);
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to delete this document. It may already be associated with a loan application.\n\n" + ex.Message,
                    "Deletion Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearFields()
        {
            txtDocumentName.Clear();
            chkIsRequired.Checked = true;
            _selectedLoanProductDocumentId = 0;
            UpdateActionStates();
            RenderDocumentCards();
            if (txtDocumentName != null && !txtDocumentName.IsDisposed)
                txtDocumentName.Focus();
        }

        private void UpdateActionStates()
        {
            int loanProductId;
            bool hasProduct = TryGetSelectedProductId(out loanProductId);
            bool hasDocument = hasProduct && _selectedLoanProductDocumentId > 0;
            btnAdd.Enabled = hasProduct && !hasDocument;
            btnUpdate.Enabled = hasDocument;
            btnDelete.Enabled = hasDocument;
            btnClear.Enabled = hasProduct || _selectedLoanProductDocumentId > 0;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void flowDocuments_SizeChanged(object sender, EventArgs e)
        {
            if (!_isRenderingCards && _documents.Count > 0)
                RenderDocumentCards();
        }
    }
}

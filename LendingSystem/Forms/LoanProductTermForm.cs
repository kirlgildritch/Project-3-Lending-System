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
    public partial class LoanProductTermForm : Form
    {
        private readonly LoanProductManager _loanProductManager;
        private readonly List<LoanProductTerm> _loanTerms = new List<LoanProductTerm>();
        private int _loanProductId;
        private int? _selectedTermId;
        private bool _isRenderingCards;

        public LoanProductTermForm()
        {
            InitializeComponent();
            _loanProductManager = new LoanProductManager(new LoanProductRepository());
            ApplyTheme();
            flowLoanTerms.SizeChanged += flowLoanTerms_SizeChanged;
            UpdateActionStates();
        }

        public LoanProductTermForm(int loanProductId, string productName)
            : this()
        {
            _loanProductId = loanProductId;
            lblProductName.Text = string.IsNullOrWhiteSpace(productName)
                ? "Select a loan product to manage its terms."
                : "Loan product: " + productName;
        }

        private void ApplyTheme()
        {
            Color background = Color.FromArgb(15, 23, 42);
            Color card = Color.FromArgb(30, 41, 59);
            Color input = Color.FromArgb(15, 23, 42);
            Color border = Color.FromArgb(51, 65, 85);

            BackColor = background;
            panelBackground.StateCommon.Color1 = background;
            panelBackground.StateCommon.Color2 = background;
            panelAvailableTerms.StateCommon.Color1 = card;
            panelAvailableTerms.StateCommon.Color2 = card;
            panelTermDetails.StateCommon.Color1 = card;
            panelTermDetails.StateCommon.Color2 = card;

            tableActions.Dock = DockStyle.None;
            tableActions.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            tableActions.Height = 100;

            lblTitle.ForeColor = Color.White;
            lblProductName.ForeColor = Color.FromArgb(148, 163, 184);
            lblAvailableTerms.ForeColor = Color.White;
            lblDetailsTitle.ForeColor = Color.White;
            lblDetailsDescription.ForeColor = Color.FromArgb(148, 163, 184);
            lblTermMonths.ForeColor = Color.FromArgb(203, 213, 225);
            lblInputHint.ForeColor = Color.FromArgb(148, 163, 184);
            lblEmptyTerms.ForeColor = Color.FromArgb(148, 163, 184);

            txtTermMonths.StateCommon.Back.Color1 = input;
            txtTermMonths.StateCommon.Content.Color1 = Color.White;
            txtTermMonths.StateCommon.Border.Color1 = border;
            txtTermMonths.StateCommon.Border.Rounding = 5F;
            txtTermMonths.Font = new Font("Segoe UI", 10F);

            StyleButton(btnAddTerm, Color.FromArgb(37, 99, 235), Color.FromArgb(29, 78, 216), Color.FromArgb(30, 64, 175));
            StyleButton(btnUpdateTerm, Color.FromArgb(37, 99, 235), Color.FromArgb(29, 78, 216), Color.FromArgb(30, 64, 175));
            StyleButton(btnClear, Color.FromArgb(51, 65, 85), Color.FromArgb(71, 85, 105), Color.FromArgb(30, 41, 59));
            StyleButton(btnDeleteTerm, Color.FromArgb(127, 29, 29), Color.FromArgb(153, 27, 27), Color.FromArgb(69, 10, 10));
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

        private void LoanProductTermForm_Load(object sender, EventArgs e)
        {
            if (_loanProductId <= 0)
            {
                _loanTerms.Clear();
                RenderTermCards();
                return;
            }

            LoadLoanTerms();
        }

        private void LoadLoanTerms()
        {
            if (_loanProductId <= 0)
                throw new InvalidOperationException("A valid loan product is required to manage terms.");

            List<LoanProductTerm> terms = _loanProductManager.GetTermsByProductId(_loanProductId);
            _loanTerms.Clear();
            if (terms != null)
            {
                _loanTerms.AddRange(terms
                    .OrderBy(term => term.TermMonths)
                    .ThenBy(term => term.LoanProductTermId));
            }

            RenderTermCards();
        }

        private void RenderTermCards()
        {
            if (flowLoanTerms == null || flowLoanTerms.IsDisposed)
                return;

            _isRenderingCards = true;
            flowLoanTerms.SuspendLayout();
            try
            {
                for (int index = flowLoanTerms.Controls.Count - 1; index >= 0; index--)
                {
                    Control oldCard = flowLoanTerms.Controls[index];
                    flowLoanTerms.Controls.RemoveAt(index);
                    oldCard.Dispose();
                }

                int cardWidth = Math.Max(220,
                    flowLoanTerms.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 14);
                foreach (LoanProductTerm term in _loanTerms)
                {
                    flowLoanTerms.Controls.Add(CreateTermCard(term, cardWidth,
                        _selectedTermId.HasValue && term.LoanProductTermId == _selectedTermId.Value));
                }

                bool hasTerms = _loanTerms.Count > 0;
                lblEmptyTerms.Visible = !hasTerms;
                flowLoanTerms.Visible = hasTerms;
            }
            finally
            {
                flowLoanTerms.ResumeLayout(true);
                _isRenderingCards = false;
            }
        }

        private KryptonPanel CreateTermCard(LoanProductTerm term, int width, bool selected)
        {
            Color cardColor = selected ? Color.FromArgb(31, 58, 94) : Color.FromArgb(30, 41, 59);
            KryptonPanel card = new KryptonPanel
            {
                Width = width,
                Height = 82,
                Margin = new Padding(0, 0, 0, 10),
                Padding = new Padding(14),
                Tag = term.LoanProductTermId,
                Cursor = Cursors.Hand
            };
            card.StateCommon.Color1 = cardColor;
            card.StateCommon.Color2 = cardColor;
            card.Click += termCard_Click;

            Label duration = CreateTermLabel(term.TermMonths + " months", 14F, FontStyle.Bold, Color.White);
            duration.Location = new Point(14, 10);
            duration.Size = new Size(Math.Max(100, width - 28), 28);

            Label description = CreateTermLabel("Loan repayment duration", 9F, FontStyle.Regular,
                Color.FromArgb(148, 163, 184));
            description.Location = new Point(14, 42);
            description.Size = new Size(Math.Max(100, width - 28), 22);

            AddTermCardControl(card, duration);
            AddTermCardControl(card, description);
            return card;
        }

        private static Label CreateTermLabel(string text, float size, FontStyle style, Color color)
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

        private void AddTermCardControl(KryptonPanel card, Control control)
        {
            control.Click += termCard_Click;
            card.Controls.Add(control);
        }

        private void termCard_Click(object sender, EventArgs e)
        {
            if (_isRenderingCards)
                return;

            Control source = sender as Control;
            while (source != null && !(source is KryptonPanel))
                source = source.Parent;

            KryptonPanel card = source as KryptonPanel;
            if (card == null || !(card.Tag is int))
                return;

            SelectTerm((int)card.Tag);
        }

        private void SelectTerm(int termId)
        {
            LoanProductTerm term = _loanTerms.FirstOrDefault(item => item.LoanProductTermId == termId);
            if (term == null)
                return;

            _selectedTermId = term.LoanProductTermId;
            txtTermMonths.Text = term.TermMonths.ToString();
            UpdateActionStates();
            RenderTermCards();
        }

        private bool TryReadTermMonths(out int termMonths)
        {
            if (!int.TryParse(txtTermMonths.Text.Trim(), out termMonths) || termMonths <= 0)
            {
                MessageBox.Show("Please enter a positive whole number of months.",
                    "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTermMonths.Focus();
                txtTermMonths.SelectAll();
                return false;
            }

            return true;
        }

        private void btnAddTerm_Click(object sender, EventArgs e)
        {
            int termMonths;
            if (!TryReadTermMonths(out termMonths))
                return;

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
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
            if (!TryReadTermMonths(out termMonths))
                return;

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
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

            if (MessageBox.Show("Are you sure you want to delete this loan term?",
                    "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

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
                    "Deletion Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearFields()
        {
            txtTermMonths.Clear();
            _selectedTermId = null;
            UpdateActionStates();
            RenderTermCards();
        }

        private void UpdateActionStates()
        {
            bool hasSelection = _selectedTermId.HasValue;
            btnAddTerm.Enabled = !hasSelection;
            btnUpdateTerm.Enabled = hasSelection;
            btnDeleteTerm.Enabled = hasSelection;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void flowLoanTerms_SizeChanged(object sender, EventArgs e)
        {
            if (!_isRenderingCards && _loanTerms.Count > 0)
                RenderTermCards();
        }
    }
}

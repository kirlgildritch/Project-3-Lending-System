using LendingSystem.Data;
using LendingSystem.Managers;
using LendingSystem.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Krypton.Toolkit;

namespace LendingSystem.Forms
{
    public partial class LoanProductForm : Form
    {
        private readonly LoanProductManager _loanProductManager;
        private List<LoanProduct> _displayedProducts = new List<LoanProduct>();
        private int? _selectedLoanProductId;
        private LoanProduct _editingProduct;
        private bool _isEditMode;
        private bool _isRenderingCards;

        public LoanProductForm()
        {
            InitializeComponent();
            ApplyInputStyles();
            _loanProductManager = new LoanProductManager(new LoanProductRepository());

            cmbInterestType.Items.AddRange(new object[] { "Fixed", "Variable" });
            cmbInterestMethod.Items.AddRange(new object[]
            {
                "Diminishing Balance", "Flat Rate", "Add-On Rate", "Compound Interest"
            });
            cmbStatus.Items.AddRange(new object[] { "Active", "Inactive" });

            cmbInterestType.SelectedIndex = 0;
            cmbInterestMethod.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;

            ApplyButtonStyles();
            flowProductCards.SizeChanged += flowProductCards_SizeChanged;
            ShowProductListing();
            UpdateButtonStates();
        }

        private void ApplyInputStyles()
        {
            Color input = Color.FromArgb(15, 23, 42);
            KryptonTextBox[] editors =
            {
                txtProductName, txtInterestRate, txtServiceCharge, txtMinimumAmount,
                txtMaximumAmount, txtGracePeriodDays, txtPenaltyRate, txtCollateralDescription
            };
            foreach (KryptonTextBox editor in editors)
            {
                editor.Dock = DockStyle.Fill;
                editor.Margin = new Padding(3, 2, 8, 5);
                editor.Font = new Font("Segoe UI", 9F);
                editor.StateCommon.Back.Color1 = input;
                editor.StateCommon.Border.Color1 = Color.FromArgb(71, 85, 105);
                editor.StateCommon.Border.Rounding = 5F;
                editor.StateCommon.Content.Color1 = Color.White;
            }

            txtSearch.Dock = DockStyle.None;
            txtSearch.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtSearch.Margin = new Padding(0, 0, 8, 0);
            txtSearch.Height = 32;

            StyleComboBox(cmbStatus);
            StyleComboBox(cmbInterestType);
            StyleComboBox(cmbInterestMethod);

            cmbStatus.Dock = DockStyle.None;
            cmbStatus.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cmbStatus.Margin = new Padding(0, 0, 8, 0);
            cmbStatus.Height = 32;

            btnRefresh.Dock = DockStyle.None;
            btnRefresh.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnRefresh.Margin = Padding.Empty;
            btnRefresh.Height = 32;

            Label[] labels =
            {
                lblProductName, lblInterestRate, lblInterestType, lblInterestMethod, lblServiceCharge,
                lblMinimumAmount, lblMaximumAmount, lblGracePeriod, lblPenaltyRate, lblCollateralDescription
            };
            foreach (Label label in labels)
            {
                label.Dock = DockStyle.Fill;
                label.Font = new Font("Segoe UI", 8.5F);
                label.ForeColor = Color.FromArgb(203, 213, 225);
                label.Margin = new Padding(3, 3, 3, 0);
                label.TextAlign = ContentAlignment.MiddleLeft;
            }

            Label[] sectionLabels = { lblBasicGroup, lblLimitsGroup, lblPenaltyGroup, lblCollateralGroup };
            foreach (Label label in sectionLabels)
            {
                label.Dock = DockStyle.Fill;
                label.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                label.ForeColor = Color.FromArgb(96, 165, 250);
                label.TextAlign = ContentAlignment.MiddleLeft;
            }
        }

        private static void StyleComboBox(KryptonComboBox comboBox)
        {
            comboBox.Font = new Font("Segoe UI", 9F);
            comboBox.StateCommon.ComboBox.Back.Color1 = Color.FromArgb(30, 41, 59);
            comboBox.StateCommon.ComboBox.Content.Color1 = Color.White;
            comboBox.StateCommon.ComboBox.Border.Color1 = Color.FromArgb(71, 85, 105);
            comboBox.StateCommon.ComboBox.Border.Rounding = 5F;
        }

        private void ApplyButtonStyles()
        {
            StyleButton(btnAddProduct, Color.FromArgb(37, 99, 235), Color.FromArgb(29, 78, 216), Color.FromArgb(30, 64, 175));
            StyleButton(btnRefresh, Color.FromArgb(51, 65, 85), Color.FromArgb(71, 85, 105), Color.FromArgb(30, 41, 59));
            StyleButton(btnSave, Color.FromArgb(37, 99, 235), Color.FromArgb(29, 78, 216), Color.FromArgb(30, 64, 175));
            StyleButton(btnUpdate, Color.FromArgb(37, 99, 235), Color.FromArgb(29, 78, 216), Color.FromArgb(30, 64, 175));
            StyleButton(btnActivate, Color.FromArgb(21, 128, 61), Color.FromArgb(22, 163, 74), Color.FromArgb(20, 83, 45));
            StyleButton(btnDeactivate, Color.FromArgb(127, 29, 29), Color.FromArgb(153, 27, 27), Color.FromArgb(69, 10, 10));
            StyleButton(btnManageTerm, Color.FromArgb(51, 65, 85), Color.FromArgb(71, 85, 105), Color.FromArgb(30, 41, 59));
            StyleButton(btnClear, Color.FromArgb(51, 65, 85), Color.FromArgb(71, 85, 105), Color.FromArgb(30, 41, 59));
            StyleButton(btnEditProduct, Color.FromArgb(37, 99, 235), Color.FromArgb(29, 78, 216), Color.FromArgb(30, 64, 175));
        }

        private static void StyleButton(KryptonButton button, Color normal, Color hover, Color pressed)
        {
            button.StateCommon.Back.ColorStyle = PaletteColorStyle.Solid;
            button.StateCommon.Back.Color1 = normal;
            button.StateCommon.Back.Color2 = normal;
            button.StateCommon.Border.Rounding = 6F;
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

        private void LoanProductForm_Load(object sender, EventArgs e)
        {
            _selectedLoanProductId = null;
            UpdateButtonStates();
            LoadLoanProducts();
        }

        private void LoadLoanProducts()
        {
            try
            {
                bool isActive = cmbStatus.SelectedIndex == 0;
                string search = txtSearch.Text.Trim();
                List<LoanProduct> products = string.IsNullOrWhiteSpace(search)
                    ? _loanProductManager.GetByStatus(isActive)
                    : _loanProductManager.SearchByName(search, isActive);
                DisplayProducts(products);
            }
            catch (Exception ex)
            {
                DisplayProducts(new List<LoanProduct>());
                MessageBox.Show(
                    "Error loading loan products: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void DisplayProducts(IEnumerable<LoanProduct> products)
        {
            _displayedProducts = products == null ? new List<LoanProduct>() : products.ToList();
            _selectedLoanProductId = null;
            RenderProductCards();
            lblEmptyState.Visible = _displayedProducts.Count == 0;
            lblEmptyState.Text = string.IsNullOrWhiteSpace(txtSearch.Text)
                ? "No loan products are available for this status."
                : "No products match your search.";
            UpdateButtonStates();
        }

        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            _selectedLoanProductId = null;
            LoadLoanProducts();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadLoanProducts();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadLoanProducts();
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            ClearProductFields();
            _selectedLoanProductId = null;
            _editingProduct = null;
            _isEditMode = false;
            txtServiceCharge.Text = "0";
            txtGracePeriodDays.Text = "0";
            txtPenaltyRate.Text = "0";
            RenderProductCards();
            ShowProductDetails();
            UpdateButtonStates();
            txtProductName.Focus();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!TryReadProductFields(out decimal interestRate, out decimal serviceCharge,
                out decimal minimumAmount, out decimal maximumAmount, out decimal penaltyRate,
                out int gracePeriodDays))
                return;

            LoanProduct loanProduct = new LoanProduct
            {
                ProductName = txtProductName.Text.Trim(),
                InterestRate = interestRate,
                InterestType = cmbInterestType.Text,
                InterestMethod = cmbInterestMethod.Text,
                ServiceCharge = serviceCharge,
                MinimumAmount = minimumAmount,
                MaximumAmount = maximumAmount,
                GracePeriodDays = gracePeriodDays,
                PenaltyRate = penaltyRate,
                IsActive = true,
                RequiresCollateral = chkRequiresCollateral.Checked,
                CollateralDescription = txtCollateralDescription.Text.Trim()
            };

            try
            {
                _loanProductManager.Add(loanProduct);
                MessageBox.Show("Loan product added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearProductFields();
                _selectedLoanProductId = null;
                _editingProduct = null;
                _isEditMode = false;
                ShowProductListing();
                if (cmbStatus.SelectedIndex != 0)
                    cmbStatus.SelectedIndex = 0;
                else
                    LoadLoanProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Unable to Save Loan Product", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private bool TryReadProductFields(
            out decimal interestRate,
            out decimal serviceCharge,
            out decimal minimumAmount,
            out decimal maximumAmount,
            out decimal penaltyRate,
            out int gracePeriodDays)
        {
            interestRate = serviceCharge = minimumAmount = maximumAmount = penaltyRate = 0m;
            gracePeriodDays = 0;

            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Please enter a product name.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtProductName.Focus();
                return false;
            }

            if (!decimal.TryParse(txtInterestRate.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out interestRate))
                return ShowNumericError("Please enter a valid interest rate.", txtInterestRate);
            if (!decimal.TryParse(txtServiceCharge.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out serviceCharge))
                return ShowNumericError("Please enter a valid service charge.", txtServiceCharge);
            if (!decimal.TryParse(txtMinimumAmount.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out minimumAmount))
                return ShowNumericError("Please enter a valid minimum loan amount.", txtMinimumAmount);
            if (!decimal.TryParse(txtMaximumAmount.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out maximumAmount))
                return ShowNumericError("Please enter a valid maximum loan amount.", txtMaximumAmount);
            if (!int.TryParse(txtGracePeriodDays.Text, NumberStyles.Integer, CultureInfo.CurrentCulture, out gracePeriodDays))
                return ShowNumericError("Please enter a valid grace period.", txtGracePeriodDays);
            if (!decimal.TryParse(txtPenaltyRate.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out penaltyRate))
                return ShowNumericError("Please enter a valid penalty rate.", txtPenaltyRate);

            if (cmbInterestType.SelectedIndex < 0 || cmbInterestMethod.SelectedIndex < 0)
            {
                MessageBox.Show("Please select an interest type and method.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (chkRequiresCollateral.Checked && string.IsNullOrWhiteSpace(txtCollateralDescription.Text))
            {
                MessageBox.Show("Please enter the collateral description.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCollateralDescription.Focus();
                return false;
            }

            return true;
        }

        private static bool ShowNumericError(string message, Control control)
        {
            MessageBox.Show(message, "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            control.Focus();
            return false;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearProductFields();
            if (!_isEditMode)
                _selectedLoanProductId = null;
            _editingProduct = null;
            _isEditMode = false;
            ShowProductListing();
            RenderProductCards();
            UpdateButtonStates();
        }

        private void ShowProductListing()
        {
            tableMain.Visible = true;
            tableMain.BringToFront();
            panelDetails.Visible = false;
        }

        private void ShowProductDetails()
        {
            tableMain.Visible = false;
            panelDetails.Visible = true;
            panelDetails.BringToFront();
        }

        private void ClearProductFields()
        {
            txtProductName.Clear();
            txtInterestRate.Clear();
            txtServiceCharge.Clear();
            txtMinimumAmount.Clear();
            txtMaximumAmount.Clear();
            txtGracePeriodDays.Clear();
            txtPenaltyRate.Clear();
            txtCollateralDescription.Clear();
            cmbInterestType.SelectedIndex = 0;
            cmbInterestMethod.SelectedIndex = 0;
            chkRequiresCollateral.Checked = false;
        }

        private void flowProductCards_SizeChanged(object sender, EventArgs e)
        {
            RenderProductCards();
        }

        private void RenderProductCards()
        {
            if (_isRenderingCards || flowProductCards.IsDisposed)
                return;

            _isRenderingCards = true;
            flowProductCards.SuspendLayout();
            try
            {
                foreach (Control control in flowProductCards.Controls.Cast<Control>().ToList())
                {
                    flowProductCards.Controls.Remove(control);
                    control.Dispose();
                }

                int gap = 12;
                int usableWidth = Math.Max(280, flowProductCards.ClientSize.Width - flowProductCards.Padding.Horizontal - 4);
                int columns = Math.Max(1, (usableWidth + gap) / (320 + gap));
                int cardWidth = Math.Max(260, (usableWidth - (columns - 1) * gap) / columns);

                foreach (LoanProduct product in _displayedProducts)
                {
                    flowProductCards.Controls.Add(CreateProductCard(
                        product, cardWidth, _selectedLoanProductId == product.LoanProductId));
                }
            }
            finally
            {
                flowProductCards.ResumeLayout(true);
                _isRenderingCards = false;
            }
        }

        private KryptonPanel CreateProductCard(LoanProduct product, int width, bool selected)
        {
            Color surface = selected ? Color.FromArgb(31, 58, 94) : Color.FromArgb(30, 41, 59);
            KryptonPanel card = new KryptonPanel
            {
                Width = width,
                Height = 190,
                Margin = new Padding(0, 0, 12, 12),
                Padding = new Padding(14),
                Tag = product.LoanProductId,
                Cursor = Cursors.Hand
            };
            card.StateCommon.Color1 = surface;
            card.StateCommon.Color2 = surface;
            card.Click += productCard_Click;

            Panel selectionAccent = new Panel
            {
                BackColor = Color.FromArgb(59, 130, 246),
                Dock = DockStyle.Left,
                Width = 4,
                Visible = selected
            };
            card.Controls.Add(selectionAccent);

            Label name = CreateCardLabel(product.ProductName ?? "(Name unavailable)", 14F, FontStyle.Bold, Color.White);
            name.Location = new Point(14, 12);
            name.Size = new Size(Math.Max(120, width - 128), 26);

            Label status = CreateCardLabel(product.IsActive ? "ACTIVE" : "INACTIVE", 8.5F, FontStyle.Bold,
                product.IsActive ? Color.FromArgb(74, 222, 128) : Color.FromArgb(248, 113, 113));
            status.TextAlign = ContentAlignment.MiddleRight;
            status.Location = new Point(width - 110, 15);
            status.Size = new Size(82, 20);

            Label rate = CreateCardLabel("Annual rate  " + product.InterestRate.ToString("0.####", CultureInfo.CurrentCulture) + "%", 9F, FontStyle.Regular, Color.FromArgb(191, 219, 254));
            rate.Location = new Point(14, 48);
            rate.Size = new Size(width - 28, 22);

            Label method = CreateCardLabel("Method  " + (product.InterestMethod ?? "Not specified"), 9F, FontStyle.Regular, Color.FromArgb(203, 213, 225));
            method.Location = new Point(14, 76);
            method.Size = new Size(width - 28, 22);

            Label amounts = CreateCardLabel(
                "Amount range  " + FormatCurrency(product.MinimumAmount) + " – " + FormatCurrency(product.MaximumAmount),
                9F, FontStyle.Regular, Color.FromArgb(203, 213, 225));
            amounts.Location = new Point(14, 104);
            amounts.Size = new Size(width - 28, 22);

            Label collateral = CreateCardLabel(
                product.RequiresCollateral ? "Collateral required" : "Collateral not required",
                9F, FontStyle.Regular, Color.FromArgb(148, 163, 184));
            collateral.Location = new Point(14, 132);
            collateral.Size = new Size(width - 28, 22);

            AddCardLabel(card, name);
            AddCardLabel(card, status);
            AddCardLabel(card, rate);
            AddCardLabel(card, method);
            AddCardLabel(card, amounts);
            AddCardLabel(card, collateral);
            return card;
        }

        private static Label CreateCardLabel(string text, float fontSize, FontStyle fontStyle, Color color)
        {
            return new Label
            {
                Text = text ?? string.Empty,
                Font = new Font("Segoe UI", fontSize, fontStyle),
                ForeColor = color,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };
        }

        private void AddCardLabel(KryptonPanel card, Label label)
        {
            label.Click += productCard_Click;
            card.Controls.Add(label);
        }

        private static string FormatCurrency(decimal amount)
        {
            return "₱" + amount.ToString("N2", CultureInfo.CurrentCulture);
        }

        private void productCard_Click(object sender, EventArgs e)
        {
            Control control = sender as Control;
            KryptonPanel card = control as KryptonPanel ?? control?.Parent as KryptonPanel;
            if (card == null || !(card.Tag is int))
                return;

            SelectProduct((int)card.Tag);
        }

        private void SelectProduct(int loanProductId)
        {
            try
            {
                LoanProduct product = _loanProductManager.GetById(loanProductId);
                if (product == null)
                    throw new InvalidOperationException("The selected loan product no longer exists.");

                _selectedLoanProductId = product.LoanProductId;
                _editingProduct = product;

                RenderProductCards();
                UpdateButtonStates();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading loan product details: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditProduct_Click(object sender, EventArgs e)
        {
            if (!_selectedLoanProductId.HasValue)
            {
                MessageBox.Show("Please select a loan product first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                LoanProduct product = _loanProductManager.GetById(_selectedLoanProductId.Value);
                if (product == null)
                    throw new InvalidOperationException("The selected loan product could not be found.");

                _editingProduct = product;
                _isEditMode = true;
                txtProductName.Text = product.ProductName;
                txtInterestRate.Text = product.InterestRate.ToString(CultureInfo.CurrentCulture);
                cmbInterestType.Text = product.InterestType;
                cmbInterestMethod.Text = product.InterestMethod;
                txtServiceCharge.Text = product.ServiceCharge.ToString(CultureInfo.CurrentCulture);
                txtMinimumAmount.Text = product.MinimumAmount.ToString(CultureInfo.CurrentCulture);
                txtMaximumAmount.Text = product.MaximumAmount.ToString(CultureInfo.CurrentCulture);
                txtGracePeriodDays.Text = product.GracePeriodDays.ToString(CultureInfo.CurrentCulture);
                txtPenaltyRate.Text = product.PenaltyRate.ToString(CultureInfo.CurrentCulture);
                chkRequiresCollateral.Checked = product.RequiresCollateral;
                txtCollateralDescription.Text = product.CollateralDescription ?? string.Empty;

                ShowProductDetails();
                UpdateButtonStates();
                txtProductName.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading loan product details: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!_selectedLoanProductId.HasValue || !_isEditMode || _editingProduct == null)
            {
                MessageBox.Show("Please select a loan product first.");
                return;
            }

            if (!TryReadProductFields(out decimal interestRate, out decimal serviceCharge,
                out decimal minimumAmount, out decimal maximumAmount, out decimal penaltyRate,
                out int gracePeriodDays))
                return;

            LoanProduct product = new LoanProduct
            {
                LoanProductId = _editingProduct.LoanProductId,
                ProductName = txtProductName.Text.Trim(),
                InterestRate = interestRate,
                InterestType = cmbInterestType.Text,
                InterestMethod = cmbInterestMethod.Text,
                ServiceCharge = serviceCharge,
                MinimumAmount = minimumAmount,
                MaximumAmount = maximumAmount,
                GracePeriodDays = gracePeriodDays,
                PenaltyRate = penaltyRate,
                IsActive = _editingProduct.IsActive,
                RequiresCollateral = chkRequiresCollateral.Checked,
                CollateralDescription = txtCollateralDescription.Text.Trim()
            };

            try
            {
                _loanProductManager.Update(product);
                MessageBox.Show("Loan product updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearProductFields();
                _selectedLoanProductId = null;
                _editingProduct = null;
                _isEditMode = false;
                ShowProductListing();
                LoadLoanProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDeactivate_Click(object sender, EventArgs e)
        {
            ChangeProductStatus(false);
        }

        private void btnActivate_Click(object sender, EventArgs e)
        {
            ChangeProductStatus(true);
        }

        private void ChangeProductStatus(bool activate)
        {
            if (!_selectedLoanProductId.HasValue)
            {
                MessageBox.Show("Please select a loan product first.");
                return;
            }

            string action = activate ? "activate" : "deactivate";
            string title = activate ? "Confirm Activation" : "Confirm Deactivation";
            if (MessageBox.Show("Are you sure you want to " + action + " this loan product?", title,
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                if (activate)
                    _loanProductManager.Activate(_selectedLoanProductId.Value);
                else
                    _loanProductManager.Deactivate(_selectedLoanProductId.Value);

                MessageBox.Show("Loan product " + (activate ? "activated" : "deactivated") + " successfully!",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _selectedLoanProductId = null;
                ClearProductFields();
                LoadLoanProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                    activate ? "Activation Error" : "Deactivation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void UpdateButtonStates()
        {
            bool hasSelection = _selectedLoanProductId.HasValue;
            bool isActive = cmbStatus.SelectedIndex == 0;
            LoanProduct selected = hasSelection
                ? _displayedProducts.FirstOrDefault(product => product.LoanProductId == _selectedLoanProductId.Value)
                : null;
            lblSelection.Text = selected == null
                ? "Select a product card to manage it."
                : "Selected product: " + selected.ProductName;
            lblDetailsHeading.Text = _isEditMode ? "Edit loan product" : "New loan product";
            btnSave.Visible = !_isEditMode;
            btnUpdate.Visible = _isEditMode;
            btnSave.Enabled = !_isEditMode;
            btnUpdate.Enabled = _isEditMode && _selectedLoanProductId.HasValue;
            btnClear.Text = "Cancel";
            btnEditProduct.Enabled = hasSelection;
            btnDeactivate.Enabled = hasSelection && isActive;
            btnActivate.Enabled = hasSelection && !isActive;
            btnManageTerm.Enabled = hasSelection;
        }

        private void btnManageTerm_Click(object sender, EventArgs e)
        {
            if (!_selectedLoanProductId.HasValue)
            {
                MessageBox.Show("Please select a loan product first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                LoanProduct selectedProduct = _loanProductManager.GetById(_selectedLoanProductId.Value);
                if (selectedProduct == null)
                {
                    MessageBox.Show("The selected loan product could not be found.");
                    return;
                }

                using (LoanProductTermForm form = new LoanProductTermForm(
                    selectedProduct.LoanProductId, selectedProduct.ProductName))
                {
                    form.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Manage Term Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

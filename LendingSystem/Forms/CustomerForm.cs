using LendingSystem.Managers;
using LendingSystem.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Krypton.Toolkit;

namespace LendingSystem.Forms
{
    public partial class CustomerForm : Form
    {
        private readonly CustomerManager customerManager = new CustomerManager();
        private List<Customer> _displayedCustomers = new List<Customer>();
        private int? _selectedCustomerId;
        private bool _isRenderingCards;
        private bool _isEditingCustomer;
        private CustomerDetailsForm _customerDetailsView;
        private readonly Timer _searchDebounceTimer;

        public CustomerForm()
        {
            InitializeComponent();
            ApplyActionButtonStyles();
            _searchDebounceTimer = new Timer { Interval = 300 };
            _searchDebounceTimer.Tick += searchDebounceTimer_Tick;
            FormClosed += CustomerForm_FormClosed;
            cmbCustomerFilter.Items.Add("Active Customers");
            cmbCustomerFilter.Items.Add("Inactive Customers");
            cmbCustomerFilter.SelectedIndex = 0;
            flowCustomerCards.SizeChanged += flowCustomerCards_SizeChanged;
            UpdateSelectionActions();

            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
                InitializeEmbeddedDetailsView();
        }

        private void InitializeEmbeddedDetailsView()
        {
            _customerDetailsView = new CustomerDetailsForm
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                ControlBox = false,
                ShowInTaskbar = false,
                StartPosition = FormStartPosition.Manual,
                Dock = DockStyle.Fill
            };
            _customerDetailsView.SaveRequested += customerDetailsView_SaveRequested;
            _customerDetailsView.CancelRequested += customerDetailsView_CancelRequested;
            panelBackground.Controls.Add(_customerDetailsView);
            _customerDetailsView.Hide();
            tableMain.BringToFront();
        }

        private void ApplyActionButtonStyles()
        {
            StyleActionButton(btnSaveCustomer,
                Color.FromArgb(37, 99, 235), Color.FromArgb(29, 78, 216), Color.FromArgb(30, 64, 175));
            StyleActionButton(btnUpdate,
                Color.FromArgb(37, 99, 235), Color.FromArgb(29, 78, 216), Color.FromArgb(30, 64, 175));
            StyleActionButton(btnRefresh,
                Color.FromArgb(51, 65, 85), Color.FromArgb(71, 85, 105), Color.FromArgb(30, 41, 59));
            StyleActionButton(btnClear,
                Color.FromArgb(51, 65, 85), Color.FromArgb(71, 85, 105), Color.FromArgb(30, 41, 59));
            StyleActionButton(btnDelete,
                Color.FromArgb(127, 29, 29), Color.FromArgb(153, 27, 27), Color.FromArgb(69, 10, 10));
            StyleActionButton(btnActiveCustomer,
                Color.FromArgb(21, 128, 61), Color.FromArgb(22, 163, 74), Color.FromArgb(20, 83, 45));
        }

        private static void StyleActionButton(KryptonButton button, Color normal, Color hover, Color pressed)
        {
            button.StateCommon.Back.ColorStyle = PaletteColorStyle.Solid;
            button.StateCommon.Back.Color1 = normal;
            button.StateCommon.Back.Color2 = normal;
            button.StateCommon.Content.ShortText.Color1 = Color.White;

            SetActionButtonState(button.StateNormal, normal);
            SetActionButtonState(button.StateTracking, hover);
            SetActionButtonState(button.StatePressed, pressed);
            button.StateNormal.Content.ShortText.Color1 = Color.White;
            button.StateTracking.Content.ShortText.Color1 = Color.White;
            button.StatePressed.Content.ShortText.Color1 = Color.White;

            button.OverrideDefault.Back.Draw = InheritBool.True;
            button.OverrideDefault.Back.ColorStyle = PaletteColorStyle.Solid;
            button.OverrideDefault.Back.Color1 = normal;
            button.OverrideDefault.Back.Color2 = normal;
            button.OverrideDefault.Content.ShortText.Color1 = Color.White;
        }

        private static void SetActionButtonState(PaletteTriple state, Color color)
        {
            state.Back.Draw = InheritBool.True;
            state.Back.ColorStyle = PaletteColorStyle.Solid;
            state.Back.Color1 = color;
            state.Back.Color2 = color;
        }

        private void CustomerForm_Load(object sender, EventArgs e)
        {
            LoadCustomers();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            _searchDebounceTimer.Stop();
            txtSearchCustomer.Clear();
            _searchDebounceTimer.Stop();
            LoadCustomers();
        }

        private void btnSaveCustomer_Click(object sender, EventArgs e)
        {
            if (_customerDetailsView == null)
                return;

            _isEditingCustomer = false;
            _customerDetailsView.InitializeForCustomer(null);
            ShowDetailsView();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!_selectedCustomerId.HasValue)
                {
                    MessageBox.Show("Please select a customer first.", "Customer Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                Customer customer = customerManager.GetCustomerById(_selectedCustomerId.Value);
                if (customer == null)
                    throw new InvalidOperationException("The selected customer no longer exists.");

                if (_customerDetailsView == null)
                    throw new InvalidOperationException("The customer details view is not available.");

                _isEditingCustomer = true;
                _customerDetailsView.InitializeForCustomer(customer);
                ShowDetailsView();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ShowDetailsView()
        {
            tableMain.Visible = false;
            _customerDetailsView.Visible = true;
            _customerDetailsView.BringToFront();
            _customerDetailsView.Show();
        }

        private void customerDetailsView_SaveRequested(object sender, EventArgs e)
        {
            try
            {
                Customer customer = _customerDetailsView.CustomerResult;
                if (customer == null)
                    throw new InvalidOperationException("The customer details were not returned by the form.");

                if (_isEditingCustomer)
                {
                    customerManager.UpdateCustomer(customer);
                    MessageBox.Show("Customer successfully updated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    customerManager.AddCustomer(customer);
                    MessageBox.Show("Customer successfully added!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                HideDetailsView();
                LoadCustomersByStatus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    _isEditingCustomer ? "Update Error" : "Unable to Save Customer",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void customerDetailsView_CancelRequested(object sender, EventArgs e)
        {
            HideDetailsView();
        }

        private void HideDetailsView()
        {
            if (_customerDetailsView != null)
                _customerDetailsView.Hide();

            tableMain.Visible = true;
            tableMain.BringToFront();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            ChangeCustomerStatus(false);
        }

        private void btnActiveCustomer_Click(object sender, EventArgs e)
        {
            ChangeCustomerStatus(true);
        }

        private void ChangeCustomerStatus(bool activate)
        {
            if (!_selectedCustomerId.HasValue)
            {
                MessageBox.Show("Please select a customer first.", "Customer Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string action = activate ? "activate" : "deactivate";
            string title = activate ? "Confirm Activation" : "Confirm Deactivation";
            string success = activate ? "Customer successfully activated!" : "Customer successfully deactivated!";

            if (MessageBox.Show(
                    "Are you sure you want to " + action + " this customer?",
                    title,
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                if (activate)
                    customerManager.ActivateCustomer(_selectedCustomerId.Value);
                else
                    customerManager.DeactivateCustomer(_selectedCustomerId.Value);

                MessageBox.Show(success, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadCustomersByStatus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                    activate ? "Activation Error" : "Deactivation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            SelectCustomer(null);
        }

        private void txtSearchCustomer_TextChanged(object sender, EventArgs e)
        {
            _searchDebounceTimer.Stop();
            _searchDebounceTimer.Start();
        }

        private void searchDebounceTimer_Tick(object sender, EventArgs e)
        {
            _searchDebounceTimer.Stop();
            LoadCustomersByStatus();
        }

        private void CustomerForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            _searchDebounceTimer.Stop();
            _searchDebounceTimer.Dispose();
        }

        private void cmbCustomerFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCustomerFilter.SelectedIndex >= 0)
                LoadCustomersByStatus();
        }

        private void LoadCustomers()
        {
            LoadCustomersByStatus();
        }

        private void LoadCustomersByStatus()
        {
            try
            {
                bool isActive = cmbCustomerFilter.SelectedIndex == 0;
                string searchText = txtSearchCustomer.Text.Trim();
                if (searchText.Length == 0)
                    DisplayCustomers(customerManager.GetCustomersByStatus(isActive));
                else
                    DisplayCustomers(customerManager.SearchCustomersByName(searchText, isActive));
            }
            catch (Exception ex)
            {
                DisplayCustomers(new List<Customer>());
                MessageBox.Show(
                    (string.IsNullOrWhiteSpace(txtSearchCustomer.Text)
                        ? "Error loading customers: "
                        : "Error searching customers: ") + ex.Message,
                    string.IsNullOrWhiteSpace(txtSearchCustomer.Text) ? "Error" : "Search Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void DisplayCustomers(IEnumerable<Customer> customers)
        {
            _displayedCustomers = customers == null ? new List<Customer>() : customers.ToList();
            SelectCustomer(null);
            RenderCustomerCards();
            lblEmptyState.Visible = _displayedCustomers.Count == 0;
            lblEmptyState.Text = _displayedCustomers.Count == 0
                ? "No customers match the selected status and search."
                : string.Empty;
        }

        private void flowCustomerCards_SizeChanged(object sender, EventArgs e)
        {
            RenderCustomerCards();
        }

        private void RenderCustomerCards()
        {
            if (_isRenderingCards || flowCustomerCards.IsDisposed)
                return;

            _isRenderingCards = true;
            int selectedId = _selectedCustomerId ?? -1;
            flowCustomerCards.SuspendLayout();
            try
            {
                foreach (Control existing in flowCustomerCards.Controls.Cast<Control>().ToList())
                {
                    flowCustomerCards.Controls.Remove(existing);
                    existing.Dispose();
                }

                int gap = 12;
                int usableWidth = Math.Max(280, flowCustomerCards.ClientSize.Width - flowCustomerCards.Padding.Horizontal - 4);
                int columns = Math.Max(1, (usableWidth + gap) / (320 + gap));
                int cardWidth = Math.Max(260, (usableWidth - (columns - 1) * gap) / columns);

                foreach (Customer customer in _displayedCustomers)
                {
                    KryptonPanel card = CreateCustomerCard(customer, cardWidth, selectedId == customer.CustomerId);
                    flowCustomerCards.Controls.Add(card);
                }
            }
            finally
            {
                flowCustomerCards.ResumeLayout(true);
                _isRenderingCards = false;
            }
        }

        private KryptonPanel CreateCustomerCard(Customer customer, int width, bool selected)
        {
            Color cardColor = selected ? Color.FromArgb(31, 58, 94) : Color.FromArgb(30, 41, 59);

            KryptonPanel card = new KryptonPanel
            {
                Width = width,
                Height = 190,
                Margin = new Padding(0, 0, 12, 12),
                Padding = new Padding(14),
                Tag = customer.CustomerId,
                Cursor = Cursors.Hand
            };
            card.StateCommon.Color1 = cardColor;
            card.StateCommon.Color2 = cardColor;
            card.Click += customerCard_Click;

            Label name = CreateCardLabel(customer.Fullname ?? "(Name unavailable)", 14, FontStyle.Bold, Color.White, 26);
            name.Location = new Point(14, 12);
            name.Size = new Size(Math.Max(120, width - 128), 26);

            Label status = CreateCardLabel(customer.IsActive ? "ACTIVE" : "INACTIVE", 8.5F, FontStyle.Bold,
                customer.IsActive ? Color.FromArgb(74, 222, 128) : Color.FromArgb(248, 113, 113), 20);
            status.TextAlign = ContentAlignment.MiddleRight;
            status.Location = new Point(width - 110, 15);
            status.Size = new Size(82, 20);

            Label contact = CreateCardLabel("Contact  " + (customer.ContactNumber ?? "Not provided"), 9F, FontStyle.Regular, Color.FromArgb(203, 213, 225), 22);
            contact.Location = new Point(14, 48);
            contact.Size = new Size(width - 28, 22);

            Label employment = CreateCardLabel("Employment  " + (customer.EmploymentStatus ?? "Not provided"), 9F, FontStyle.Regular, Color.FromArgb(203, 213, 225), 22);
            employment.Location = new Point(14, 76);
            employment.Size = new Size(width - 28, 22);

            string employmentStart = customer.EmploymentStartDate.HasValue
                ? customer.EmploymentStartDate.Value.ToString("yyyy-MM-dd")
                : "Not provided";
            Label employmentStartDate = CreateCardLabel("Employment start date  " + employmentStart, 9F, FontStyle.Regular, Color.FromArgb(203, 213, 225), 22);
            employmentStartDate.Location = new Point(14, 104);
            employmentStartDate.Size = new Size(width - 28, 22);

            Label address = CreateCardLabel("Address  " + (string.IsNullOrWhiteSpace(customer.Address) ? "Not provided" : customer.Address), 9F, FontStyle.Regular, Color.FromArgb(148, 163, 184), 44);
            address.Location = new Point(14, 132);
            address.Size = new Size(width - 28, 42);
            address.MaximumSize = new Size(width - 28, 42);
            address.AutoEllipsis = true;

            AddCardControl(card, name);
            AddCardControl(card, status);
            AddCardControl(card, contact);
            AddCardControl(card, employment);
            AddCardControl(card, employmentStartDate);
            AddCardControl(card, address);
            return card;
        }

        private static Label CreateCardLabel(string text, float size, FontStyle style, Color color, int height)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI", size, style),
                ForeColor = color,
                BackColor = Color.Transparent,
                Height = height,
                AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft
            };
        }

        private void AddCardControl(KryptonPanel card, Control control)
        {
            control.Click += customerCard_Click;
            card.Controls.Add(control);
        }

        private void customerCard_Click(object sender, EventArgs e)
        {
            Control control = sender as Control;
            KryptonPanel card = control as KryptonPanel ?? control?.Parent as KryptonPanel;
            if (card == null || !(card.Tag is int))
                return;

            SelectCustomer((int)card.Tag);
        }

        private void SelectCustomer(int? customerId)
        {
            _selectedCustomerId = customerId;
            foreach (KryptonPanel card in flowCustomerCards.Controls.OfType<KryptonPanel>())
            {
                int id = (int)card.Tag;
                bool selected = customerId.HasValue && id == customerId.Value;
                Color color = selected ? Color.FromArgb(31, 58, 94) : Color.FromArgb(30, 41, 59);
                card.StateCommon.Color1 = color;
                card.StateCommon.Color2 = color;
            }

            UpdateSelectionActions();
        }

        private void UpdateSelectionActions()
        {
            Customer selected = _selectedCustomerId.HasValue
                ? _displayedCustomers.FirstOrDefault(c => c.CustomerId == _selectedCustomerId.Value)
                : null;

            bool hasSelection = selected != null;
            btnUpdate.Enabled = hasSelection;
            btnDelete.Enabled = hasSelection && selected.IsActive;
            btnActiveCustomer.Enabled = hasSelection && !selected.IsActive;
            btnDelete.Text = "Deactivate";
            btnActiveCustomer.Text = "Activate";
            lblSelection.Text = hasSelection
                ? "Selected: " + selected.Fullname + "  •  Customer " + selected.CustomerId
                : "Select a customer card to edit or change its status.";
        }
    }
}

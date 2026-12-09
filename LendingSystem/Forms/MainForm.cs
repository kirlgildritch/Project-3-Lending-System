using LendingSystem.Data;
using LendingSystem.Managers;
using LendingSystem.Security;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Krypton.Toolkit;

namespace LendingSystem.Forms
{
    public partial class MainForm : Form
    {
        private readonly Dictionary<KryptonButton, LinkLabel> _workflowLinks =
            new Dictionary<KryptonButton, LinkLabel>();
        private readonly List<KryptonButton> _navigationButtons =
            new List<KryptonButton>();

        private LoanApplicationManager _loanApplicationManager;
        private LoanManager _loanManager;
        private KryptonButton _activeNavigationButton;
        private Label _originationNavigationHeader;
        private Label _servicingNavigationHeader;
        private Label _administrationNavigationHeader;
        private TableLayoutPanel _tableKpis;
        private Label _lblPendingApplicationsValue;
        private Label _lblAwaitingApprovalValue;
        private Label _lblActiveLoansValue;
        private Label _lblPendingDisbursementsValue;
        private ToolTip _kpiToolTip;

        public MainForm()
        {
            InitializeComponent();

            ConfigureNavigationButtons();
            BuildGroupedNavigation();
            ConfigureDashboardLayout();
            BuildWorkflowCards();
            ConfigureResponsiveAccessNote();

            ApplyRoundedCorners(panelUserBadge, 10);
            ApplyRoundedCorners(panelOriginationCard, 14);
            ApplyRoundedCorners(panelServicingCard, 14);
            ApplyRoundedCorners(panelAdministrationCard, 14);
            ApplyRoundedCorners(panelWorkspaceNote, 14);
            ApplyRoundedCorners(panelKpiPendingApplications, 12);
            ApplyRoundedCorners(panelKpiAwaitingApproval, 12);
            ApplyRoundedCorners(panelKpiActiveLoans, 12);
            ApplyRoundedCorners(panelKpiPendingDisbursements, 12);

            panelUserBadge.Resize += (sender, args) => ApplyRoundedCorners(panelUserBadge, 10);
            panelOriginationCard.Resize += (sender, args) => ApplyRoundedCorners(panelOriginationCard, 14);
            panelServicingCard.Resize += (sender, args) => ApplyRoundedCorners(panelServicingCard, 14);
            panelAdministrationCard.Resize += (sender, args) => ApplyRoundedCorners(panelAdministrationCard, 14);
            panelKpiPendingApplications.Resize += (sender, args) => ApplyRoundedCorners(panelKpiPendingApplications, 12);
            panelKpiAwaitingApproval.Resize += (sender, args) => ApplyRoundedCorners(panelKpiAwaitingApproval, 12);
            panelKpiActiveLoans.Resize += (sender, args) => ApplyRoundedCorners(panelKpiActiveLoans, 12);
            panelKpiPendingDisbursements.Resize += (sender, args) => ApplyRoundedCorners(panelKpiPendingDisbursements, 12);
            panelWorkspaceNote.Resize += (sender, args) =>
            {
                ApplyRoundedCorners(panelWorkspaceNote, 14);
                UpdateAccessNoteWidth();
            };
            flowNavigation.Resize += (sender, args) => ResizeNavigationItems();
            tableDashboardCards.Resize += (sender, args) => ResizeWorkflowLinks();

            bool designMode = IsInDesignMode();
            if (designMode)
            {
                // Show all existing destinations in the Designer preview only.
                foreach (KryptonButton button in _navigationButtons)
                    button.Visible = true;

                SetWorkflowLinkVisibility("Admin");
                return;
            }

            if (!UserSession.IsAuthenticated)
            {
                MessageBox.Show(
                    "No authenticated user session found.",
                    "Access Denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                Close();
                return;
            }

            lblWelcome.Text = "Welcome, " + UserSession.CurrentUser.FullName;
            lblRole.Text = UserSession.CurrentUser.Role;

            ApplyRoleBasedAccess();
            LoadDashboardKpis();
        }

        private bool IsInDesignMode()
        {
            return LicenseManager.UsageMode == LicenseUsageMode.Designtime ||
                   (Site != null && Site.DesignMode);
        }

        private int ScaleForDpi(float value)
        {
            return (int)Math.Round(value * DeviceDpi / 96.0f);
        }

        private void ConfigureNavigationButtons()
        {
            _navigationButtons.AddRange(new[]
            {
                btnDashboard,
                btnCustomers,
                btnLoanApplications,
                btnApplicationDocuments,
                btnLoanApprovals,
                btnLoanDisbursement,
                btnPaymentProcessing,
                btnLoanProducts,
                btnProductDocuments,
                btnUsers
            });

            foreach (KryptonButton button in _navigationButtons)
                StyleNavigationButton(button, button == btnDashboard);

            _activeNavigationButton = btnDashboard;
            btnDashboard.Click += btnDashboard_Click;
        }

        private void StyleNavigationButton(KryptonButton button, bool active)
        {
            Color normal = active
                ? Color.FromArgb(24, 46, 78)
                : Color.FromArgb(13, 20, 34);
            Color hover = active
                ? Color.FromArgb(31, 58, 94)
                : Color.FromArgb(30, 64, 100);
            Color pressed = active
                ? Color.FromArgb(19, 39, 68)
                : Color.FromArgb(23, 45, 75);

            button.Margin = new Padding(0, 0, 0, ScaleForDpi(6));
            button.Size = new Size(ScaleForDpi(228), ScaleForDpi(42));
            button.StateCommon.Back.ColorStyle = PaletteColorStyle.Solid;
            button.StateCommon.Back.Color1 = normal;
            button.StateCommon.Back.Color2 = normal;
            button.StateCommon.Border.Rounding = ScaleForDpi(7);
            button.StateCommon.Content.ShortText.Color1 = Color.White;
            button.StateCommon.Content.ShortText.Font = new Font(
                "Segoe UI",
                9.5F,
                active ? FontStyle.Bold : FontStyle.Regular);
            button.StateCommon.Content.ShortText.TextH = PaletteRelativeAlign.Near;
            button.StateCommon.Content.ShortText.Prefix = PaletteTextHotkeyPrefix.None;

            SetButtonState(button.StateNormal, normal);
            SetButtonState(button.StateTracking, hover);
            SetButtonState(button.StatePressed, pressed);
            button.StateNormal.Content.ShortText.Color1 = Color.White;
            button.StateTracking.Content.ShortText.Color1 = Color.White;
            button.StatePressed.Content.ShortText.Color1 = Color.White;

            // Keep Krypton's default/focused button state from falling back to
            // the light system palette (visible on the Customers button).
            button.OverrideDefault.Back.Draw = InheritBool.True;
            button.OverrideDefault.Back.ColorStyle = PaletteColorStyle.Solid;
            button.OverrideDefault.Back.Color1 = normal;
            button.OverrideDefault.Back.Color2 = normal;
            button.OverrideDefault.Content.ShortText.Color1 = Color.White;
            button.OverrideDefault.Content.ShortText.Font = new Font(
                "Segoe UI",
                9.5F,
                active ? FontStyle.Bold : FontStyle.Regular);

            button.Values.Text = NavigationText(button);
            button.TabStop = true;
        }

        private static void SetButtonState(
            PaletteTriple back,
            Color color)
        {
            back.Back.Draw = InheritBool.True;
            back.Back.ColorStyle = PaletteColorStyle.Solid;
            back.Back.Color1 = color;
            back.Back.Color2 = color;
        }

        private string NavigationText(KryptonButton button)
        {
            if (button == btnDashboard) return "Dashboard";
            if (button == btnCustomers) return "Customers";
            if (button == btnLoanProducts) return "Loan Products";
            if (button == btnLoanApplications) return "Loan Applications";
            if (button == btnApplicationDocuments) return "Application Documents";
            if (button == btnProductDocuments) return "Product Documents";
            if (button == btnUsers) return "User Management";
            if (button == btnLoanApprovals) return "Loan Approvals";
            if (button == btnLoanDisbursement) return "Loan Disbursement";
            return "Payment Processing";
        }

        private void SetActiveNavigationButton(KryptonButton activeButton)
        {
            if (activeButton == null)
                return;

            _activeNavigationButton = activeButton;
            foreach (KryptonButton button in _navigationButtons)
                StyleNavigationButton(button, button == _activeNavigationButton);
        }

        private void BuildGroupedNavigation()
        {
            _originationNavigationHeader = lblOriginationNavHeader;
            _servicingNavigationHeader = lblServicingNavHeader;
            _administrationNavigationHeader = lblAdministrationNavHeader;

            flowNavigation.SuspendLayout();
            flowNavigation.Controls.Clear();
            flowNavigation.FlowDirection = FlowDirection.TopDown;
            flowNavigation.WrapContents = false;
            flowNavigation.AutoScroll = true;
            flowNavigation.BackColor = Color.FromArgb(13, 20, 34);
            flowNavigation.Controls.Add(btnDashboard);
            flowNavigation.Controls.Add(_originationNavigationHeader);
            flowNavigation.Controls.Add(btnCustomers);
            flowNavigation.Controls.Add(btnLoanApplications);
            flowNavigation.Controls.Add(btnApplicationDocuments);
            flowNavigation.Controls.Add(btnLoanApprovals);
            flowNavigation.Controls.Add(_servicingNavigationHeader);
            flowNavigation.Controls.Add(btnLoanDisbursement);
            flowNavigation.Controls.Add(btnPaymentProcessing);
            flowNavigation.Controls.Add(_administrationNavigationHeader);
            flowNavigation.Controls.Add(btnLoanProducts);
            flowNavigation.Controls.Add(btnProductDocuments);
            flowNavigation.Controls.Add(btnUsers);
            flowNavigation.ResumeLayout(true);
            ResizeNavigationItems();
        }

        private void ResizeNavigationItems()
        {
            if (flowNavigation == null)
                return;

            int width = Math.Max(
                ScaleForDpi(150),
                flowNavigation.ClientSize.Width - flowNavigation.Padding.Horizontal -
                (flowNavigation.VerticalScroll.Visible ? SystemInformation.VerticalScrollBarWidth : 0));

            foreach (KryptonButton button in _navigationButtons)
                button.Width = width;

            if (_originationNavigationHeader != null) _originationNavigationHeader.Width = width;
            if (_servicingNavigationHeader != null) _servicingNavigationHeader.Width = width;
            if (_administrationNavigationHeader != null) _administrationNavigationHeader.Width = width;
        }

        private void ConfigureDashboardLayout()
        {
            Color dashboardSurface = Color.FromArgb(15, 23, 42);
            tableDashboard.BackColor = dashboardSurface;
            tableDashboardCards.BackColor = dashboardSurface;
            tableKpis.BackColor = dashboardSurface;
            panelContent.StateCommon.Color1 = dashboardSurface;
            panelContent.StateCommon.Color2 = dashboardSurface;

            float scale = DeviceDpi / 96.0f;
            tableDashboard.SuspendLayout();
            tableDashboard.RowCount = 5;
            tableDashboard.RowStyles.Clear();
            tableDashboard.RowStyles.Add(new RowStyle(SizeType.Absolute, ScaleForDpi(54)));
            tableDashboard.RowStyles.Add(new RowStyle(SizeType.Absolute, ScaleForDpi(42)));
            tableDashboard.RowStyles.Add(new RowStyle(SizeType.Absolute, ScaleForDpi(104)));
            tableDashboard.RowStyles.Add(new RowStyle(SizeType.Absolute, ScaleForDpi(212)));
            tableDashboard.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            lblDashboardTitle.Font = new Font("Segoe UI Semibold", 22F * scale, FontStyle.Bold);
            lblDashboardDescription.Font = new Font("Segoe UI", 10F * scale);
            lblDashboardDescription.Text = "Choose a workflow below or use the sidebar to manage lending operations.";

            _tableKpis = tableKpis;
            _lblPendingApplicationsValue = lblKpiPendingApplicationsValue;
            _lblAwaitingApprovalValue = lblKpiAwaitingApprovalValue;
            _lblActiveLoansValue = lblKpiActiveLoansValue;
            _lblPendingDisbursementsValue = lblKpiPendingDisbursementsValue;
            tableDashboardCards.Margin = new Padding(0, ScaleForDpi(4), 0, ScaleForDpi(4));
            tableDashboardCards.Padding = new Padding(0);
            panelWorkspaceNote.Margin = new Padding(0, ScaleForDpi(8), 0, 0);
            tableDashboard.ResumeLayout(true);

            _kpiToolTip = new ToolTip();
            SetKpiUnavailable("Loading summary…", null);
        }

        private void BuildWorkflowCards()
        {
            lblOriginationTitle.Text = "Loan origination";
            lblOriginationDescription.Text = "Customers, applications, documents, and review.";
            lblServicingTitle.Text = "Loan servicing";
            lblServicingDescription.Text = "Disburse approved loans and process borrower payments.";
            lblAdministrationTitle.Text = "Administration";
            lblAdministrationDescription.Text = "Maintain products, product documents, and user access.";

            _workflowLinks[btnCustomers] = linkCustomers;
            _workflowLinks[btnLoanApplications] = linkLoanApplications;
            _workflowLinks[btnApplicationDocuments] = linkApplicationDocuments;
            _workflowLinks[btnLoanApprovals] = linkLoanApprovals;
            _workflowLinks[btnLoanDisbursement] = linkLoanDisbursement;
            _workflowLinks[btnPaymentProcessing] = linkPaymentProcessing;
            _workflowLinks[btnLoanProducts] = linkLoanProducts;
            _workflowLinks[btnProductDocuments] = linkProductDocuments;
            _workflowLinks[btnUsers] = linkUsers;
        }

        private void ConfigureResponsiveAccessNote()
        {
            panelWorkspaceNote.Padding = new Padding(ScaleForDpi(22));
            lblWorkspaceNoteTitle.Location = new Point(ScaleForDpi(24), ScaleForDpi(18));
            lblWorkspaceNoteDescription.Location = new Point(ScaleForDpi(24), ScaleForDpi(50));
            lblWorkspaceNoteDescription.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblWorkspaceNoteDescription.AutoSize = true;
            lblWorkspaceNoteDescription.MaximumSize = new Size(
                Math.Max(ScaleForDpi(240), panelWorkspaceNote.ClientSize.Width - ScaleForDpi(48)),
                0);
            lblWorkspaceNoteDescription.Text =
                "The navigation shows the tools available to your authenticated role. Use the sidebar to open a workflow; existing access restrictions remain in effect.";
            panelWorkspaceNote.Resize += (sender, args) => UpdateAccessNoteWidth();
            UpdateAccessNoteWidth();
        }

        private void UpdateAccessNoteWidth()
        {
            if (panelWorkspaceNote == null || lblWorkspaceNoteDescription == null)
                return;

            lblWorkspaceNoteDescription.MaximumSize = new Size(
                Math.Max(ScaleForDpi(240), panelWorkspaceNote.ClientSize.Width - ScaleForDpi(48)),
                0);
        }

        private void ResizeWorkflowLinks()
        {
            foreach (LinkLabel link in _workflowLinks.Values)
            {
                if (link.Parent is FlowLayoutPanel flow)
                    link.MaximumSize = new Size(
                        Math.Max(ScaleForDpi(120), flow.ClientSize.Width - ScaleForDpi(4)),
                        0);
            }
        }

        private void SetWorkflowLinkVisibility(string role)
        {
            foreach (KeyValuePair<KryptonButton, LinkLabel> item in _workflowLinks)
                item.Value.Visible = IsNavigationItemAllowed(item.Key, role);

            _originationNavigationHeader.Visible =
                IsNavigationItemAllowed(btnCustomers, role) ||
                IsNavigationItemAllowed(btnLoanApplications, role) ||
                IsNavigationItemAllowed(btnApplicationDocuments, role) ||
                IsNavigationItemAllowed(btnLoanApprovals, role);
            _servicingNavigationHeader.Visible =
                IsNavigationItemAllowed(btnLoanDisbursement, role) ||
                IsNavigationItemAllowed(btnPaymentProcessing, role);
            _administrationNavigationHeader.Visible =
                IsNavigationItemAllowed(btnLoanProducts, role) ||
                IsNavigationItemAllowed(btnProductDocuments, role) ||
                IsNavigationItemAllowed(btnUsers, role);
        }

        private bool IsNavigationItemAllowed(KryptonButton button, string role)
        {
            bool isAdmin = string.Equals(role, "Admin", StringComparison.Ordinal);
            bool isLoanOfficer = string.Equals(role, "Loan Officer", StringComparison.Ordinal);

            if (button == btnLoanProducts || button == btnProductDocuments || button == btnUsers)
                return isAdmin;

            return button == btnDashboard || isAdmin || isLoanOfficer;
        }

        private void LoadDashboardKpis()
        {
            try
            {
                _loanApplicationManager = new LoanApplicationManager(
                    new LoanApplicationRepository(),
                    new UserManager(new UserRepository()),
                    new LoanApprovalDecisionRepository(),
                    new LoanApprovalConditionManager(new LoanApprovalConditionRepository()),
                    new LoanProductRepository());
            }
            catch (Exception exception)
            {
                _lblPendingApplicationsValue.Text = "Unavailable";
                _lblAwaitingApprovalValue.Text = "Unavailable";
                _kpiToolTip.SetToolTip(_lblPendingApplicationsValue, "Could not load this summary: " + exception.Message);
                _kpiToolTip.SetToolTip(_lblAwaitingApprovalValue, "Could not load this summary: " + exception.Message);
            }

            try
            {
                _loanManager = new LoanManager(new CustomerManager());
            }
            catch (Exception exception)
            {
                SetLoanKpisUnavailable(exception.Message);
            }

            SetKpiValue(
                _lblPendingApplicationsValue,
                () => _loanApplicationManager.GetByStatus("Pending").Count);
            SetKpiValue(
                _lblAwaitingApprovalValue,
                () => _loanApplicationManager.GetByStatus("Under Review").Count);

            if (_loanManager != null)
            {
                SetKpiValue(_lblActiveLoansValue, () => _loanManager.GetActiveLoans().Count);
                SetKpiValue(_lblPendingDisbursementsValue, () => _loanManager.GetPendingLoans().Count);
            }
        }

        private void SetKpiValue(Label valueLabel, Func<int> getCount)
        {
            try
            {
                int count = getCount();
                if (count < 0)
                    throw new InvalidOperationException("The data source returned an invalid count.");

                valueLabel.Text = count.ToString(CultureInfo.InvariantCulture);
                _kpiToolTip.SetToolTip(valueLabel, string.Empty);
            }
            catch (Exception exception)
            {
                valueLabel.Text = "Unavailable";
                _kpiToolTip.SetToolTip(valueLabel, "Could not load this summary: " + exception.Message);
            }
        }

        private void SetKpiUnavailable(string message, string details)
        {
            Label[] values =
            {
                _lblPendingApplicationsValue,
                _lblAwaitingApprovalValue,
                _lblActiveLoansValue,
                _lblPendingDisbursementsValue
            };

            foreach (Label value in values)
            {
                if (value == null) continue;
                value.Text = message;
                if (details != null && _kpiToolTip != null)
                    _kpiToolTip.SetToolTip(value, "Could not load this summary: " + details);
            }
        }

        private void SetLoanKpisUnavailable(string details)
        {
            _lblActiveLoansValue.Text = "Unavailable";
            _lblPendingDisbursementsValue.Text = "Unavailable";
            _kpiToolTip.SetToolTip(_lblActiveLoansValue, "Could not load this summary: " + details);
            _kpiToolTip.SetToolTip(_lblPendingDisbursementsValue, "Could not load this summary: " + details);
        }

        private static void ApplyRoundedCorners(Control control, int logicalRadius)
        {
            if (control.Width <= 0 || control.Height <= 0)
                return;

            float dpiScale = control.DeviceDpi / 96.0f;
            int radius = Math.Max(1, (int)Math.Round(logicalRadius * dpiScale));
            int diameter = Math.Min(radius * 2, Math.Min(control.Width, control.Height));
            Rectangle bounds = new Rectangle(0, 0, control.Width, control.Height);

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
                path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
                path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
                path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
                path.CloseFigure();

                Region previousRegion = control.Region;
                control.Region = new Region(path);
                if (previousRegion != null)
                    previousRegion.Dispose();
            }
        }

        private void ApplyRoleBasedAccess()
        {
            string role = UserSession.CurrentUser.Role;

            btnCustomers.Visible =
                role == "Admin" || role == "Loan Officer";

            btnLoanProducts.Visible =
                role == "Admin";

            btnLoanApplications.Visible =
                role == "Admin" || role == "Loan Officer";

            btnApplicationDocuments.Visible =
                role == "Admin" || role == "Loan Officer";

            btnProductDocuments.Visible =
                role == "Admin";

            btnUsers.Visible = role == "Admin";
            btnLoanApprovals.Visible =
                role == "Admin" || role == "Loan Officer";
            btnLoanDisbursement.Visible =
                role == "Admin" || role == "Loan Officer";
            btnPaymentProcessing.Visible =
                role == "Admin" || role == "Loan Officer";

            SetWorkflowLinkVisibility(role);
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            SetActiveNavigationButton(btnDashboard);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to log out?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                UserSession.EndSession();
                Close();
            }
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            SetActiveNavigationButton(btnCustomers);
            using (CustomerForm customerForm = new CustomerForm())
                customerForm.ShowDialog();
        }

        private void btnLoanProducts_Click(object sender, EventArgs e)
        {
            SetActiveNavigationButton(btnLoanProducts);
            using (LoanProductForm loanProductForm = new LoanProductForm())
                loanProductForm.ShowDialog();
        }

        private void btnLoanApplications_Click(object sender, EventArgs e)
        {
            SetActiveNavigationButton(btnLoanApplications);
            using (LoanApplicationForm loanApplicationForm = new LoanApplicationForm())
                loanApplicationForm.ShowDialog();
        }

        private void btnApplicationDocuments_Click(object sender, EventArgs e)
        {
            SetActiveNavigationButton(btnApplicationDocuments);
            using (LoanApplicationDocumentForm documentForm = new LoanApplicationDocumentForm())
                documentForm.ShowDialog();
        }

        private void btnProductDocuments_Click(object sender, EventArgs e)
        {
            SetActiveNavigationButton(btnProductDocuments);
            using (LoanProductDocumentForm documentForm = new LoanProductDocumentForm())
                documentForm.ShowDialog();
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            SetActiveNavigationButton(btnUsers);
            using (UserForm userForm = new UserForm())
                userForm.ShowDialog();
        }

        private void btnLoanApprovals_Click(object sender, EventArgs e)
        {
            SetActiveNavigationButton(btnLoanApprovals);
            using (LoanApprovalForm approvalForm = new LoanApprovalForm())
                approvalForm.ShowDialog();
        }

        private void btnLoanDisbursement_Click(object sender, EventArgs e)
        {
            SetActiveNavigationButton(btnLoanDisbursement);
            using (LoanDisbursementForm disbursementForm = new LoanDisbursementForm())
                disbursementForm.ShowDialog();
        }

        private void btnPaymentProcessing_Click(object sender, EventArgs e)
        {
            SetActiveNavigationButton(btnPaymentProcessing);
            using (PaymentProcessingForm paymentProcessingForm = new PaymentProcessingForm())
                paymentProcessingForm.ShowDialog();
        }
    }
}


using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;

namespace LendingSystem.Forms.Administration
{
    partial class ReviewBorrowerRegistrationForm
    {
        private IContainer components = null;

        private TableLayoutPanel tableMain;
        private TableLayoutPanel tableInformation;
        private TableLayoutPanel tableVerification;
        private TableLayoutPanel tableCustomerSearch;
        private TableLayoutPanel tableRemarks;
        private FlowLayoutPanel panelActions;

        private KryptonLabel lblTitle;
        private KryptonLabel lblRequestStatus;
        private KryptonLabel lblInformationTitle;

        private KryptonLabel lblFullNameTitle;
        private KryptonLabel lblContactNumberTitle;
        private KryptonLabel lblEmailTitle;
        private KryptonLabel lblSubmittedTitle;

        private KryptonLabel lblFullName;
        private KryptonLabel lblContactNumber;
        private KryptonLabel lblEmail;
        private KryptonLabel lblSubmitted;

        private KryptonLabel lblVerificationTitle;
        private KryptonLabel lblVerificationDescription;
        private KryptonTextBox txtCustomerId;
        private KryptonButton btnFindCustomer;
        private KryptonTextBox txtCustomerDetails;
        private KryptonCheckBox chkIdentityVerified;

        private KryptonLabel lblRemarksTitle;
        private KryptonTextBox txtRemarks;

        private KryptonButton btnCancel;
        private KryptonButton btnReject;
        private KryptonButton btnApprove;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new Container();

            this.tableMain = new TableLayoutPanel();
            this.tableInformation = new TableLayoutPanel();
            this.tableVerification = new TableLayoutPanel();
            this.tableCustomerSearch = new TableLayoutPanel();
            this.tableRemarks = new TableLayoutPanel();
            this.panelActions = new FlowLayoutPanel();

            this.lblTitle = new KryptonLabel();
            this.lblRequestStatus = new KryptonLabel();
            this.lblInformationTitle = new KryptonLabel();

            this.lblFullNameTitle = new KryptonLabel();
            this.lblContactNumberTitle = new KryptonLabel();
            this.lblEmailTitle = new KryptonLabel();
            this.lblSubmittedTitle = new KryptonLabel();

            this.lblFullName = new KryptonLabel();
            this.lblContactNumber = new KryptonLabel();
            this.lblEmail = new KryptonLabel();
            this.lblSubmitted = new KryptonLabel();

            this.lblVerificationTitle = new KryptonLabel();
            this.lblVerificationDescription = new KryptonLabel();
            this.txtCustomerId = new KryptonTextBox();
            this.btnFindCustomer = new KryptonButton();
            this.txtCustomerDetails = new KryptonTextBox();
            this.chkIdentityVerified = new KryptonCheckBox();

            this.lblRemarksTitle = new KryptonLabel();
            this.txtRemarks = new KryptonTextBox();

            this.btnCancel = new KryptonButton();
            this.btnReject = new KryptonButton();
            this.btnApprove = new KryptonButton();

            this.SuspendLayout();

            // Main layout

            this.tableMain.Dock = DockStyle.Fill;
            this.tableMain.ColumnCount = 1;
            this.tableMain.RowCount = 6;

            this.tableMain.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 40F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 32F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 194F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 242F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 52F));

            // Header

            this.lblTitle.Values.Text =
                "Review Borrower Registration";

            this.lblTitle.LabelStyle = LabelStyle.TitlePanel;
            this.lblTitle.Dock = DockStyle.Fill;

            this.lblRequestStatus.Values.Text =
                "Registration Request";

            this.lblRequestStatus.LabelStyle = LabelStyle.Custom2;
            this.lblRequestStatus.Dock = DockStyle.Fill;

            // Registration information

            this.tableInformation.Dock = DockStyle.Fill;
            this.tableInformation.BackColor = Color.White;
            this.tableInformation.Padding = new Padding(14);
            this.tableInformation.Margin =
                new Padding(0, 0, 0, 12);

            this.tableInformation.ColumnCount = 2;
            this.tableInformation.RowCount = 5;

            this.tableInformation.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 170F));

            this.tableInformation.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.tableInformation.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 30F));

            this.tableInformation.RowStyles.Add(
                new RowStyle(SizeType.Percent, 25F));

            this.tableInformation.RowStyles.Add(
                new RowStyle(SizeType.Percent, 25F));

            this.tableInformation.RowStyles.Add(
                new RowStyle(SizeType.Percent, 25F));

            this.tableInformation.RowStyles.Add(
                new RowStyle(SizeType.Percent, 25F));

            this.lblInformationTitle.Values.Text =
                "Registration Information";

            this.lblInformationTitle.LabelStyle =
                LabelStyle.Custom1;

            this.lblFullNameTitle.Values.Text = "Full Name";
            this.lblContactNumberTitle.Values.Text =
                "Contact Number";

            this.lblEmailTitle.Values.Text = "Email Address";
            this.lblSubmittedTitle.Values.Text = "Submitted";

            this.lblFullName.Values.Text = "-";
            this.lblContactNumber.Values.Text = "-";
            this.lblEmail.Values.Text = "-";
            this.lblSubmitted.Values.Text = "-";

            this.lblFullName.Dock = DockStyle.Fill;
            this.lblContactNumber.Dock = DockStyle.Fill;
            this.lblEmail.Dock = DockStyle.Fill;
            this.lblSubmitted.Dock = DockStyle.Fill;

            this.tableInformation.Controls.Add(
                this.lblInformationTitle, 0, 0);

            this.tableInformation.SetColumnSpan(
                this.lblInformationTitle, 2);

            this.tableInformation.Controls.Add(
                this.lblFullNameTitle, 0, 1);

            this.tableInformation.Controls.Add(
                this.lblFullName, 1, 1);

            this.tableInformation.Controls.Add(
                this.lblContactNumberTitle, 0, 2);

            this.tableInformation.Controls.Add(
                this.lblContactNumber, 1, 2);

            this.tableInformation.Controls.Add(
                this.lblEmailTitle, 0, 3);

            this.tableInformation.Controls.Add(
                this.lblEmail, 1, 3);

            this.tableInformation.Controls.Add(
                this.lblSubmittedTitle, 0, 4);

            this.tableInformation.Controls.Add(
                this.lblSubmitted, 1, 4);

            // Customer verification

            this.tableVerification.Dock = DockStyle.Fill;
            this.tableVerification.BackColor = Color.White;
            this.tableVerification.Padding = new Padding(14);
            this.tableVerification.Margin =
                new Padding(0, 0, 0, 12);

            this.tableVerification.ColumnCount = 1;
            this.tableVerification.RowCount = 5;

            this.tableVerification.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 28F));

            this.tableVerification.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 28F));

            this.tableVerification.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 42F));

            this.tableVerification.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableVerification.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 38F));

            this.lblVerificationTitle.Values.Text =
                "Customer Verification";

            this.lblVerificationTitle.LabelStyle =
                LabelStyle.Custom1;

            this.lblVerificationDescription.Values.Text =
                "Find and link an existing customer record.";

            this.lblVerificationDescription.LabelStyle =
                LabelStyle.Custom2;

            // Customer search

            this.tableCustomerSearch.Dock = DockStyle.Fill;
            this.tableCustomerSearch.ColumnCount = 2;
            this.tableCustomerSearch.RowCount = 1;
            this.tableCustomerSearch.Margin = new Padding(0);

            this.tableCustomerSearch.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.tableCustomerSearch.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 155F));

            this.txtCustomerId.Dock = DockStyle.Fill;
            this.txtCustomerId.MaxLength = 10;
            this.txtCustomerId.CueHint.CueHintText =
                "Enter Customer ID";

            this.btnFindCustomer.Values.Text = "Find Customer";
            this.btnFindCustomer.ButtonStyle =
                ButtonStyle.Alternate;

            this.btnFindCustomer.Dock = DockStyle.Fill;
            this.btnFindCustomer.Enabled = false;

            this.tableCustomerSearch.Controls.Add(
                this.txtCustomerId, 0, 0);

            this.tableCustomerSearch.Controls.Add(
                this.btnFindCustomer, 1, 0);

            // Selected customer details

            this.txtCustomerDetails.Dock = DockStyle.Fill;
            this.txtCustomerDetails.Multiline = true;
            this.txtCustomerDetails.ReadOnly = true;
            this.txtCustomerDetails.Text =
                "No customer selected.";

            this.chkIdentityVerified.Values.Text =
                "I have verified the borrower's identity and email ownership.";

            this.chkIdentityVerified.Checked = false;
            this.chkIdentityVerified.Enabled = false;
            this.chkIdentityVerified.Dock = DockStyle.Fill;

            this.tableVerification.Controls.Add(
                this.lblVerificationTitle, 0, 0);

            this.tableVerification.Controls.Add(
                this.lblVerificationDescription, 0, 1);

            this.tableVerification.Controls.Add(
                this.tableCustomerSearch, 0, 2);

            this.tableVerification.Controls.Add(
                this.txtCustomerDetails, 0, 3);

            this.tableVerification.Controls.Add(
                this.chkIdentityVerified, 0, 4);

            // Review remarks

            this.tableRemarks.Dock = DockStyle.Fill;
            this.tableRemarks.BackColor = Color.White;
            this.tableRemarks.Padding = new Padding(14);
            this.tableRemarks.Margin =
                new Padding(0, 0, 0, 12);

            this.tableRemarks.ColumnCount = 1;
            this.tableRemarks.RowCount = 2;

            this.tableRemarks.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 30F));

            this.tableRemarks.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.lblRemarksTitle.Values.Text = "Review Remarks";
            this.lblRemarksTitle.LabelStyle = LabelStyle.Custom1;

            this.txtRemarks.Dock = DockStyle.Fill;
            this.txtRemarks.Multiline = true;
            this.txtRemarks.MaxLength = 500;

            this.tableRemarks.Controls.Add(
                this.lblRemarksTitle, 0, 0);

            this.tableRemarks.Controls.Add(
                this.txtRemarks, 0, 1);

            // Action buttons

            this.panelActions.Dock = DockStyle.Fill;
            this.panelActions.FlowDirection =
                FlowDirection.RightToLeft;

            this.panelActions.WrapContents = false;

            this.btnApprove.Values.Text = "Approve Account";
            this.btnApprove.ButtonStyle = ButtonStyle.Standalone;
            this.btnApprove.Size = new Size(160, 42);
            this.btnApprove.Enabled = false;

            this.btnReject.Values.Text = "Reject";
            this.btnReject.ButtonStyle = ButtonStyle.Custom1;
            this.btnReject.Size = new Size(110, 42);
            this.btnReject.Enabled = false;

            this.btnCancel.Values.Text = "Cancel";
            this.btnCancel.ButtonStyle = ButtonStyle.Alternate;
            this.btnCancel.Size = new Size(100, 42);
            this.btnCancel.DialogResult = DialogResult.Cancel;

            this.panelActions.Controls.Add(this.btnApprove);
            this.panelActions.Controls.Add(this.btnReject);
            this.panelActions.Controls.Add(this.btnCancel);

            // Add main sections

            this.tableMain.Controls.Add(this.lblTitle, 0, 0);
            this.tableMain.Controls.Add(this.lblRequestStatus, 0, 1);
            this.tableMain.Controls.Add(this.tableInformation, 0, 2);
            this.tableMain.Controls.Add(this.tableVerification, 0, 3);
            this.tableMain.Controls.Add(this.tableRemarks, 0, 4);
            this.tableMain.Controls.Add(this.panelActions, 0, 5);

            // Form settings

            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(246, 247, 244);
            this.ClientSize = new Size(780, 750);
            this.Padding = new Padding(24);

            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;

            this.CancelButton = this.btnCancel;

            this.Name = "ReviewBorrowerRegistrationForm";
            this.Text = "Review Borrower Registration";

            this.Controls.Add(this.tableMain);

            this.ResumeLayout(false);
        }
    }
}

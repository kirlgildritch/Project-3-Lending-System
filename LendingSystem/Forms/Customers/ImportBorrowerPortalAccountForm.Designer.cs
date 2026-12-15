using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;
using LendingSystem.Controls;
using LendingSystem.Theme;

namespace LendingSystem.Forms.Customers
{
    partial class ImportBorrowerPortalAccountForm
    {
        private IContainer components;
        private KryptonPanel panelBackground;
        private KryptonTableLayoutPanel tableMain;
        private KryptonTableLayoutPanel tableHeader;
        private KryptonLabel lblTitle;
        private KryptonLabel lblDescription;
        private KryptonTableLayoutPanel tableSearch;
        private KryptonLabel lblSearch;
        private AppTextBox txtSearch;
        private KryptonButton btnSearch;
        private KryptonLabel lblResultCount;
        private KryptonDataGridView dgvAccounts;
        private KryptonDataGridViewTextBoxColumn colAccountId;
        private KryptonDataGridViewTextBoxColumn colFullName;
        private KryptonDataGridViewTextBoxColumn colEmail;
        private KryptonDataGridViewTextBoxColumn colContactNumber;
        private KryptonPanel panelProfile;
        private KryptonTableLayoutPanel tableProfile;
        private KryptonLabel lblProfileTitle;
        private KryptonTableLayoutPanel tableProfileColumns;
        private KryptonTableLayoutPanel tablePersonalDetails;
        private KryptonTableLayoutPanel tableEmploymentDetails;
        private KryptonLabel lblPersonalDetailsHeading;
        private KryptonLabel lblEmailCaption;
        private KryptonLabel lblPortalEmail;
        private KryptonLabel lblContactCaption;
        private KryptonLabel lblPortalContact;
        private KryptonLabel lblAddressCaption;
        private KryptonLabel lblPortalAddress;
        private KryptonLabel lblEmploymentDetailsHeading;
        private KryptonLabel lblEmploymentStatusCaption;
        private KryptonLabel lblEmploymentStatus;
        private KryptonLabel lblEmployerCaption;
        private KryptonLabel lblEmployer;
        private KryptonLabel lblOccupationCaption;
        private KryptonLabel lblOccupation;
        private KryptonLabel lblIncomeCaption;
        private KryptonLabel lblMonthlyIncome;
        private KryptonLabel lblEmploymentStartDateCaption;
        private KryptonLabel lblEmploymentStartDate;
        private KryptonTableLayoutPanel tableFooter;
        private KryptonCheckBox chkIdentityVerified;
        private KryptonButton btnCancel;
        private KryptonButton btnContinue;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                components?.Dispose();
            base.Dispose(disposing);
        }

        private static void ConfigureProfileValueLabel(KryptonLabel label, string text)
        {
            label.Dock = DockStyle.Fill;
            label.AutoSize = false;
            label.Margin = new Padding(0, 0, 8, 3);
            label.LabelStyle = LabelStyle.NormalPanel;
            label.Values.Text = text;
        }

        private static void ConfigureProfileCaptionLabel(KryptonLabel label, string text)
        {
            label.Dock = DockStyle.Fill;
            label.AutoSize = false;
            label.Margin = new Padding(0, 0, 8, 0);
            label.LabelStyle = LabelStyle.Custom2;
            label.Values.Text = text;
        }

        private void InitializeComponent()
        {
            components = new Container();
            panelBackground = new KryptonPanel();
            tableMain = new KryptonTableLayoutPanel();
            tableHeader = new KryptonTableLayoutPanel();
            lblTitle = new KryptonLabel();
            lblDescription = new KryptonLabel();
            tableSearch = new KryptonTableLayoutPanel();
            lblSearch = new KryptonLabel();
            txtSearch = new AppTextBox();
            btnSearch = new KryptonButton();
            lblResultCount = new KryptonLabel();
            dgvAccounts = new KryptonDataGridView();
            colAccountId = new KryptonDataGridViewTextBoxColumn();
            colFullName = new KryptonDataGridViewTextBoxColumn();
            colEmail = new KryptonDataGridViewTextBoxColumn();
            colContactNumber = new KryptonDataGridViewTextBoxColumn();
            panelProfile = new KryptonPanel();
            tableProfile = new KryptonTableLayoutPanel();
            lblProfileTitle = new KryptonLabel();
            tableProfileColumns = new KryptonTableLayoutPanel();
            tablePersonalDetails = new KryptonTableLayoutPanel();
            tableEmploymentDetails = new KryptonTableLayoutPanel();
            lblPersonalDetailsHeading = new KryptonLabel();
            lblEmailCaption = new KryptonLabel();
            lblPortalEmail = new KryptonLabel();
            lblContactCaption = new KryptonLabel();
            lblPortalContact = new KryptonLabel();
            lblAddressCaption = new KryptonLabel();
            lblPortalAddress = new KryptonLabel();
            lblEmploymentDetailsHeading = new KryptonLabel();
            lblEmploymentStatusCaption = new KryptonLabel();
            lblEmploymentStatus = new KryptonLabel();
            lblEmployerCaption = new KryptonLabel();
            lblEmployer = new KryptonLabel();
            lblOccupationCaption = new KryptonLabel();
            lblOccupation = new KryptonLabel();
            lblIncomeCaption = new KryptonLabel();
            lblMonthlyIncome = new KryptonLabel();
            lblEmploymentStartDateCaption = new KryptonLabel();
            lblEmploymentStartDate = new KryptonLabel();
            tableFooter = new KryptonTableLayoutPanel();
            chkIdentityVerified = new KryptonCheckBox();
            btnCancel = new KryptonButton();
            btnContinue = new KryptonButton();

            ((ISupportInitialize)panelBackground).BeginInit();
            panelBackground.SuspendLayout();
            tableMain.SuspendLayout();
            tableHeader.SuspendLayout();
            tableSearch.SuspendLayout();
            ((ISupportInitialize)dgvAccounts).BeginInit();
            ((ISupportInitialize)panelProfile).BeginInit();
            panelProfile.SuspendLayout();
            tableProfile.SuspendLayout();
            tableProfileColumns.SuspendLayout();
            tablePersonalDetails.SuspendLayout();
            tableEmploymentDetails.SuspendLayout();
            tableFooter.SuspendLayout();
            SuspendLayout();

            // Form
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(940, 690);
            MinimumSize = new Size(880, 680);
            StartPosition = FormStartPosition.CenterParent;
            Text = "Import Borrower Portal Account";

            // Main background and layout
            panelBackground.Dock = DockStyle.Fill;
            panelBackground.Padding = new Padding(20);
            panelBackground.PanelBackStyle = PaletteBackStyle.PanelClient;
            panelBackground.Controls.Add(tableMain);

            tableMain.ColumnCount = 1;
            tableMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableMain.RowCount = 6;
            tableMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
            tableMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            tableMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tableMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 286F));
            tableMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            tableMain.Dock = DockStyle.Fill;
            tableMain.Margin = new Padding(0);
            tableMain.Controls.Add(tableHeader, 0, 0);
            tableMain.Controls.Add(tableSearch, 0, 1);
            tableMain.Controls.Add(lblResultCount, 0, 2);
            tableMain.Controls.Add(dgvAccounts, 0, 3);
            tableMain.Controls.Add(panelProfile, 0, 4);
            tableMain.Controls.Add(tableFooter, 0, 5);

            // Header
            tableHeader.ColumnCount = 1;
            tableHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableHeader.RowCount = 2;
            tableHeader.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tableHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableHeader.Dock = DockStyle.Fill;
            tableHeader.Margin = new Padding(0);
            tableHeader.Controls.Add(lblTitle, 0, 0);
            tableHeader.Controls.Add(lblDescription, 0, 1);

            lblTitle.Dock = DockStyle.Fill;
            lblTitle.LabelStyle = LabelStyle.TitlePanel;
            lblTitle.Values.Text = "Import Borrower Portal Account";

            lblDescription.Dock = DockStyle.Fill;
            lblDescription.LabelStyle = LabelStyle.Custom2;
            lblDescription.Values.Text =
                "Find the borrower’s verified portal account, review their details, and continue to customer registration.";

            // Search row
            tableSearch.ColumnCount = 3;
            tableSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70F));
            tableSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            tableSearch.RowCount = 1;
            tableSearch.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableSearch.Dock = DockStyle.Fill;
            tableSearch.Margin = new Padding(0);
            tableSearch.Controls.Add(lblSearch, 0, 0);
            tableSearch.Controls.Add(txtSearch, 1, 0);
            tableSearch.Controls.Add(btnSearch, 2, 0);

            lblSearch.Anchor = AnchorStyles.Left;
            lblSearch.LabelStyle = LabelStyle.NormalPanel;
            lblSearch.Values.Text = "Search";

            txtSearch.AutoSize = false;
            txtSearch.Dock = DockStyle.Fill;
            txtSearch.CueHint.CueHintText = "Search by name, email, or phone...";
            txtSearch.CueHint.Padding = new Padding(0);
            txtSearch.CueHint.TextH = PaletteRelativeAlign.Near;
            txtSearch.InputControlStyle = InputControlStyle.Custom1;
            txtSearch.Margin = new Padding(3, 7, 12, 7);
            txtSearch.TabIndex = 0;

            btnSearch.Dock = DockStyle.Fill;
            btnSearch.Margin = new Padding(3, 7, 0, 7);
            btnSearch.ButtonStyle = ButtonStyle.Alternate;
            btnSearch.Values.Text = "Search";
            btnSearch.TabIndex = 1;

            lblResultCount.Dock = DockStyle.Fill;
            lblResultCount.LabelStyle = LabelStyle.Custom2;
            lblResultCount.Margin = new Padding(0, 4, 0, 4);
            lblResultCount.Values.Text =
                "Search returns active accounts with verified email that are not linked to a customer.";

            // Results
            dgvAccounts.Dock = DockStyle.Fill;
            dgvAccounts.Margin = new Padding(0);
            dgvAccounts.AutoGenerateColumns = false;
            dgvAccounts.AllowUserToAddRows = false;
            dgvAccounts.AllowUserToDeleteRows = false;
            dgvAccounts.AllowUserToResizeRows = false;
            dgvAccounts.ReadOnly = true;
            dgvAccounts.MultiSelect = false;
            dgvAccounts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAccounts.RowHeadersVisible = false;
            dgvAccounts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAccounts.Columns.AddRange(new DataGridViewColumn[]
            {
                colAccountId, colFullName, colEmail, colContactNumber
            });

            colAccountId.DataPropertyName = "BorrowerAccountId";
            colAccountId.HeaderText = "Portal ID";
            colAccountId.Name = "colAccountId";
            colAccountId.FillWeight = 55F;
            colAccountId.ReadOnly = true;

            colFullName.DataPropertyName = "FullName";
            colFullName.HeaderText = "Borrower";
            colFullName.Name = "colFullName";
            colFullName.FillWeight = 115F;
            colFullName.ReadOnly = true;

            colEmail.DataPropertyName = "Email";
            colEmail.HeaderText = "Email";
            colEmail.Name = "colEmail";
            colEmail.FillWeight = 145F;
            colEmail.ReadOnly = true;

            colContactNumber.DataPropertyName = "ContactNumber";
            colContactNumber.HeaderText = "Contact number";
            colContactNumber.Name = "colContactNumber";
            colContactNumber.FillWeight = 95F;
            colContactNumber.ReadOnly = true;

            // Selected account profile
            panelProfile.Dock = DockStyle.Fill;
            panelProfile.Padding = new Padding(14, 10, 14, 12);
            panelProfile.Margin = new Padding(0, 8, 0, 0);
            panelProfile.PanelBackStyle = PaletteBackStyle.PanelAlternate;
            panelProfile.Controls.Add(tableProfile);

            tableProfile.ColumnCount = 1;
            tableProfile.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableProfile.RowCount = 2;
            tableProfile.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tableProfile.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableProfile.Dock = DockStyle.Fill;
            tableProfile.Margin = new Padding(0);
            tableProfile.Controls.Add(lblProfileTitle, 0, 0);
            tableProfile.Controls.Add(tableProfileColumns, 0, 1);

            lblProfileTitle.Dock = DockStyle.Fill;
            lblProfileTitle.AutoSize = false;
            lblProfileTitle.Margin = new Padding(0);
            lblProfileTitle.LabelStyle = LabelStyle.Custom1;
            lblProfileTitle.Values.Text = "Select an account above to review its details.";

            tableProfileColumns.ColumnCount = 2;
            tableProfileColumns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));
            tableProfileColumns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));
            tableProfileColumns.RowCount = 1;
            tableProfileColumns.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableProfileColumns.Dock = DockStyle.Fill;
            tableProfileColumns.Margin = new Padding(0);
            tableProfileColumns.Controls.Add(tablePersonalDetails, 0, 0);
            tableProfileColumns.Controls.Add(tableEmploymentDetails, 1, 0);

            tablePersonalDetails.ColumnCount = 1;
            tablePersonalDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tablePersonalDetails.RowCount = 7;
            tablePersonalDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tablePersonalDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tablePersonalDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tablePersonalDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tablePersonalDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tablePersonalDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tablePersonalDetails.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tablePersonalDetails.Dock = DockStyle.Fill;
            tablePersonalDetails.Margin = new Padding(0, 0, 12, 0);
            tablePersonalDetails.Controls.Add(lblPersonalDetailsHeading, 0, 0);
            tablePersonalDetails.Controls.Add(lblEmailCaption, 0, 1);
            tablePersonalDetails.Controls.Add(lblPortalEmail, 0, 2);
            tablePersonalDetails.Controls.Add(lblContactCaption, 0, 3);
            tablePersonalDetails.Controls.Add(lblPortalContact, 0, 4);
            tablePersonalDetails.Controls.Add(lblAddressCaption, 0, 5);
            tablePersonalDetails.Controls.Add(lblPortalAddress, 0, 6);

            lblPersonalDetailsHeading.Dock = DockStyle.Fill;
            lblPersonalDetailsHeading.AutoSize = false;
            lblPersonalDetailsHeading.Margin = new Padding(0);
            lblPersonalDetailsHeading.LabelStyle = LabelStyle.Custom1;
            lblPersonalDetailsHeading.Values.Text = "Personal information";

            ConfigureProfileCaptionLabel(lblEmailCaption, "Email");
            ConfigureProfileCaptionLabel(lblContactCaption, "Contact number");
            ConfigureProfileCaptionLabel(lblAddressCaption, "Residential address");
            ConfigureProfileValueLabel(lblPortalEmail, "Not provided");
            ConfigureProfileValueLabel(lblPortalContact, "Not provided");
            ConfigureProfileValueLabel(lblPortalAddress, "Not provided");

            tableEmploymentDetails.ColumnCount = 2;
            tableEmploymentDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableEmploymentDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableEmploymentDetails.RowCount = 8;
            tableEmploymentDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tableEmploymentDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tableEmploymentDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tableEmploymentDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tableEmploymentDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tableEmploymentDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tableEmploymentDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tableEmploymentDetails.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableEmploymentDetails.Dock = DockStyle.Fill;
            tableEmploymentDetails.Margin = new Padding(12, 0, 0, 0);
            tableEmploymentDetails.Controls.Add(lblEmploymentDetailsHeading, 0, 0);
            tableEmploymentDetails.SetColumnSpan(lblEmploymentDetailsHeading, 2);
            tableEmploymentDetails.Controls.Add(lblEmploymentStatusCaption, 0, 1);
            tableEmploymentDetails.Controls.Add(lblEmployerCaption, 1, 1);
            tableEmploymentDetails.Controls.Add(lblEmploymentStatus, 0, 2);
            tableEmploymentDetails.Controls.Add(lblEmployer, 1, 2);
            tableEmploymentDetails.Controls.Add(lblOccupationCaption, 0, 3);
            tableEmploymentDetails.Controls.Add(lblIncomeCaption, 1, 3);
            tableEmploymentDetails.Controls.Add(lblOccupation, 0, 4);
            tableEmploymentDetails.Controls.Add(lblMonthlyIncome, 1, 4);
            tableEmploymentDetails.Controls.Add(lblEmploymentStartDateCaption, 0, 5);
            tableEmploymentDetails.SetColumnSpan(lblEmploymentStartDateCaption, 2);
            tableEmploymentDetails.Controls.Add(lblEmploymentStartDate, 0, 6);
            tableEmploymentDetails.SetColumnSpan(lblEmploymentStartDate, 2);

            lblEmploymentDetailsHeading.Dock = DockStyle.Fill;
            lblEmploymentDetailsHeading.AutoSize = false;
            lblEmploymentDetailsHeading.Margin = new Padding(0);
            lblEmploymentDetailsHeading.LabelStyle = LabelStyle.Custom1;
            lblEmploymentDetailsHeading.Values.Text = "Employment & income";

            ConfigureProfileCaptionLabel(lblEmploymentStatusCaption, "Employment status");
            ConfigureProfileCaptionLabel(lblEmployerCaption, "Employer");
            ConfigureProfileCaptionLabel(lblOccupationCaption, "Occupation");
            ConfigureProfileCaptionLabel(lblIncomeCaption, "Monthly income");
            ConfigureProfileCaptionLabel(lblEmploymentStartDateCaption, "Employment start date");
            ConfigureProfileValueLabel(lblEmploymentStatus, "Not provided");
            ConfigureProfileValueLabel(lblEmployer, "Not provided");
            ConfigureProfileValueLabel(lblOccupation, "Not provided");
            ConfigureProfileValueLabel(lblMonthlyIncome, "Not provided");
            ConfigureProfileValueLabel(lblEmploymentStartDate, "Not provided");

            // Footer actions
            tableFooter.ColumnCount = 3;
            tableFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            tableFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190F));
            tableFooter.RowCount = 1;
            tableFooter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableFooter.Dock = DockStyle.Fill;
            tableFooter.Margin = new Padding(0, 8, 0, 0);
            tableFooter.Controls.Add(chkIdentityVerified, 0, 0);
            tableFooter.Controls.Add(btnCancel, 1, 0);
            tableFooter.Controls.Add(btnContinue, 2, 0);

            chkIdentityVerified.Anchor = AnchorStyles.Left;
            chkIdentityVerified.Text = "I verified the borrower’s identity.";
            chkIdentityVerified.Enabled = false;

            btnCancel.Dock = DockStyle.Fill;
            btnCancel.Margin = new Padding(3, 6, 6, 6);
            btnCancel.ButtonStyle = ButtonStyle.Alternate;
            btnCancel.Values.Text = "Cancel";
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.TabIndex = 3;

            btnContinue.Dock = DockStyle.Fill;
            btnContinue.Margin = new Padding(3, 6, 0, 6);
            btnContinue.ButtonStyle = ButtonStyle.Standalone;
            btnContinue.Values.Text = "Use Selected Account";
            btnContinue.Enabled = false;
            btnContinue.TabIndex = 4;

            AcceptButton = btnSearch;
            CancelButton = btnCancel;
            Controls.Add(panelBackground);

            ((ISupportInitialize)panelBackground).EndInit();
            ((ISupportInitialize)panelProfile).EndInit();
            ((ISupportInitialize)dgvAccounts).EndInit();
            panelProfile.ResumeLayout(false);
            tableEmploymentDetails.ResumeLayout(false);
            tablePersonalDetails.ResumeLayout(false);
            tableProfileColumns.ResumeLayout(false);
            tableProfile.ResumeLayout(false);
            panelProfile.PerformLayout();
            tableFooter.ResumeLayout(false);
            tableFooter.PerformLayout();
            tableSearch.ResumeLayout(false);
            tableSearch.PerformLayout();
            tableHeader.ResumeLayout(false);
            tableHeader.PerformLayout();
            tableMain.ResumeLayout(false);
            tableMain.PerformLayout();
            panelBackground.ResumeLayout(false);
            panelBackground.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}

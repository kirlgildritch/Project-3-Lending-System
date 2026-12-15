
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;
using LendingSystem.Theme;

namespace LendingSystem.Forms.LoanApplications.Views
{
    partial class LoanApplicationBorrowerView
    {
        private IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.panelBackground = new Panel();
            this.tableMain = new KryptonTableLayoutPanel();

            // Personal information
            this.tableBorrower = new TableLayoutPanel();

            this.lblBorrowerName = new KryptonLabel();
            this.lblBorrowerDescription = new KryptonLabel();
            this.btnViewBorrowerProfile = new KryptonButton();

            this.lblPersonalInformationTitle = new KryptonLabel();

            this.lblContactNumberTitle = new KryptonLabel();
            this.lblCustomerStatusTitle = new KryptonLabel();
            this.lblAddressTitle = new KryptonLabel();
            this.lblClassificationTitle = new KryptonLabel();

            this.lblContactNumber = new KryptonLabel();
            this.lblCustomerStatus = new KryptonLabel();
            this.lblAddress = new KryptonLabel();
            this.lblClassification = new KryptonLabel();

            // Employment and financial information
            this.tableFinancial = new TableLayoutPanel();

            this.lblFinancialTitle = new KryptonLabel();

            this.lblEmploymentStatusTitle = new KryptonLabel();
            this.lblEmployerTitle = new KryptonLabel();
            this.lblOccupationTitle = new KryptonLabel();
            this.lblMonthlyIncomeTitle = new KryptonLabel();
            this.lblMonthlyExpensesTitle = new KryptonLabel();
            this.lblMonthlyObligationsTitle = new KryptonLabel();
            this.lblRemainingIncomeTitle = new KryptonLabel();

            this.lblEmploymentStatus = new KryptonLabel();
            this.lblEmployer = new KryptonLabel();
            this.lblOccupation = new KryptonLabel();
            this.lblMonthlyIncome = new KryptonLabel();
            this.lblMonthlyExpenses = new KryptonLabel();
            this.lblMonthlyObligations = new KryptonLabel();
            this.lblRemainingIncome = new KryptonLabel();

            // Co-maker information
            this.tableCoMaker = new TableLayoutPanel();

            this.lblCoMakerTitle = new KryptonLabel();
            this.btnViewCoMakerProfile = new KryptonButton();

            this.lblCoMakerNameTitle = new KryptonLabel();
            this.lblCoMakerRelationshipTitle = new KryptonLabel();
            this.lblCoMakerContactTitle = new KryptonLabel();
            this.lblCoMakerAddressTitle = new KryptonLabel();

            this.lblCoMakerName = new KryptonLabel();
            this.lblCoMakerRelationship = new KryptonLabel();
            this.lblCoMakerContact = new KryptonLabel();
            this.lblCoMakerAddress = new KryptonLabel();

            this.panelBackground.SuspendLayout();
            this.tableMain.SuspendLayout();
            this.tableBorrower.SuspendLayout();
            this.tableFinancial.SuspendLayout();
            this.tableCoMaker.SuspendLayout();
            this.SuspendLayout();

            //
            // panelBackground
            //
            this.panelBackground.AutoScroll = true;
            this.panelBackground.BackColor = ThemeColors.Background;
            this.panelBackground.Dock = DockStyle.Fill;
            this.panelBackground.Padding = new Padding(4, 12, 4, 12);
            this.panelBackground.Name = "panelBackground";
            this.panelBackground.Controls.Add(this.tableMain);

            //
            // tableMain
            //
            this.tableMain.ColumnCount = 1;

            this.tableMain.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            this.tableMain.RowCount = 3;

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 250F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 310F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 190F));

            this.tableMain.Dock = DockStyle.Top;
            this.tableMain.Height = 750;
            this.tableMain.Margin = new Padding(0);
            this.tableMain.Name = "tableMain";

            this.tableMain.Controls.Add(
                this.tableBorrower, 0, 0);

            this.tableMain.Controls.Add(
                this.tableFinancial, 0, 1);

            this.tableMain.Controls.Add(
                this.tableCoMaker, 0, 2);

            //
            // tableBorrower
            //
            this.tableBorrower.BackColor = ThemeColors.Surface;
            this.tableBorrower.ColumnCount = 2;

            this.tableBorrower.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            this.tableBorrower.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            this.tableBorrower.RowCount = 7;

            this.tableBorrower.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 36F));

            this.tableBorrower.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F));

            this.tableBorrower.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 36F));

            this.tableBorrower.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 22F));

            this.tableBorrower.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 32F));

            this.tableBorrower.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 22F));

            this.tableBorrower.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableBorrower.Dock = DockStyle.Fill;
            this.tableBorrower.Padding = new Padding(16, 12, 16, 12);
            this.tableBorrower.Margin = new Padding(0, 0, 0, 12);
            this.tableBorrower.Name = "tableBorrower";

            //
            // lblBorrowerName
            //
            this.lblBorrowerName.LabelStyle = LabelStyle.TitlePanel;
            this.lblBorrowerName.Dock = DockStyle.Fill;
            this.lblBorrowerName.Name = "lblBorrowerName";
            this.lblBorrowerName.Values.Text = "Borrower name";

            //
            // lblBorrowerDescription
            //
            this.lblBorrowerDescription.LabelStyle = LabelStyle.Custom2;
            this.lblBorrowerDescription.Dock = DockStyle.Fill;
            this.lblBorrowerDescription.Name = "lblBorrowerDescription";
            this.lblBorrowerDescription.Values.Text = "Primary borrower";

            //
            // btnViewBorrowerProfile
            //
            this.btnViewBorrowerProfile.Anchor = AnchorStyles.Right;
            this.btnViewBorrowerProfile.ButtonStyle = ButtonStyle.Alternate;
            this.btnViewBorrowerProfile.Size = new Size(190, 36);
            this.btnViewBorrowerProfile.Name = "btnViewBorrowerProfile";
            this.btnViewBorrowerProfile.Values.Text = "View Customer Profile";
            this.btnViewBorrowerProfile.Enabled = false;
            this.btnViewBorrowerProfile.TabIndex = 0;

            //
            // lblPersonalInformationTitle
            //
            this.lblPersonalInformationTitle.LabelStyle = LabelStyle.Custom1;
            this.lblPersonalInformationTitle.Dock = DockStyle.Fill;
            this.lblPersonalInformationTitle.Name = "lblPersonalInformationTitle";
            this.lblPersonalInformationTitle.Values.Text =
                "Personal information";

            //
            // Contact number
            //
            this.lblContactNumberTitle.LabelStyle = LabelStyle.Custom2;
            this.lblContactNumberTitle.Dock = DockStyle.Fill;
            this.lblContactNumberTitle.Name = "lblContactNumberTitle";
            this.lblContactNumberTitle.Values.Text = "Contact number";

            this.lblContactNumber.Dock = DockStyle.Fill;
            this.lblContactNumber.Name = "lblContactNumber";
            this.lblContactNumber.Values.Text = "—";

            //
            // Customer status
            //
            this.lblCustomerStatusTitle.LabelStyle = LabelStyle.Custom2;
            this.lblCustomerStatusTitle.Dock = DockStyle.Fill;
            this.lblCustomerStatusTitle.Name = "lblCustomerStatusTitle";
            this.lblCustomerStatusTitle.Values.Text = "Customer status";

            this.lblCustomerStatus.Dock = DockStyle.Fill;
            this.lblCustomerStatus.Name = "lblCustomerStatus";
            this.lblCustomerStatus.Values.Text = "—";

            //
            // Residential address
            //
            this.lblAddressTitle.LabelStyle = LabelStyle.Custom2;
            this.lblAddressTitle.Dock = DockStyle.Fill;
            this.lblAddressTitle.Name = "lblAddressTitle";
            this.lblAddressTitle.Values.Text = "Residential address";

            this.lblAddress.Dock = DockStyle.Fill;
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Values.Text = "—";

            //
            // Classification
            //
            this.lblClassificationTitle.LabelStyle = LabelStyle.Custom2;
            this.lblClassificationTitle.Dock = DockStyle.Fill;
            this.lblClassificationTitle.Name = "lblClassificationTitle";
            this.lblClassificationTitle.Values.Text = "Classification";

            this.lblClassification.Dock = DockStyle.Fill;
            this.lblClassification.Name = "lblClassification";
            this.lblClassification.Values.Text = "—";

            //
            // Add borrower controls
            //
            this.tableBorrower.Controls.Add(
                this.lblBorrowerName, 0, 0);

            this.tableBorrower.Controls.Add(
                this.lblBorrowerDescription, 0, 1);

            this.tableBorrower.Controls.Add(
                this.btnViewBorrowerProfile, 1, 0);

            this.tableBorrower.SetRowSpan(
                this.btnViewBorrowerProfile, 2);

            this.tableBorrower.Controls.Add(
                this.lblPersonalInformationTitle, 0, 2);

            this.tableBorrower.SetColumnSpan(
                this.lblPersonalInformationTitle, 2);

            this.tableBorrower.Controls.Add(
                this.lblContactNumberTitle, 0, 3);

            this.tableBorrower.Controls.Add(
                this.lblContactNumber, 0, 4);

            this.tableBorrower.Controls.Add(
                this.lblCustomerStatusTitle, 1, 3);

            this.tableBorrower.Controls.Add(
                this.lblCustomerStatus, 1, 4);

            this.tableBorrower.Controls.Add(
                this.lblAddressTitle, 0, 5);

            this.tableBorrower.Controls.Add(
                this.lblAddress, 0, 6);

            this.tableBorrower.Controls.Add(
                this.lblClassificationTitle, 1, 5);

            this.tableBorrower.Controls.Add(
                this.lblClassification, 1, 6);

            //
            // tableFinancial
            //
            this.tableFinancial.BackColor = ThemeColors.Surface;
            this.tableFinancial.ColumnCount = 2;

            this.tableFinancial.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            this.tableFinancial.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            this.tableFinancial.RowCount = 9;

            this.tableFinancial.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 36F));

            this.tableFinancial.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F));

            this.tableFinancial.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 32F));

            this.tableFinancial.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F));

            this.tableFinancial.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 32F));

            this.tableFinancial.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F));

            this.tableFinancial.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 32F));

            this.tableFinancial.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F));

            this.tableFinancial.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableFinancial.Dock = DockStyle.Fill;
            this.tableFinancial.Padding = new Padding(16, 12, 16, 12);
            this.tableFinancial.Margin = new Padding(0, 0, 0, 12);
            this.tableFinancial.Name = "tableFinancial";

            //
            // lblFinancialTitle
            //
            this.lblFinancialTitle.LabelStyle = LabelStyle.Custom1;
            this.lblFinancialTitle.Dock = DockStyle.Fill;
            this.lblFinancialTitle.Name = "lblFinancialTitle";
            this.lblFinancialTitle.Values.Text =
                "Employment and financial information";

            //
            // Employment status
            //
            this.lblEmploymentStatusTitle.LabelStyle = LabelStyle.Custom2;
            this.lblEmploymentStatusTitle.Dock = DockStyle.Fill;
            this.lblEmploymentStatusTitle.Name = "lblEmploymentStatusTitle";
            this.lblEmploymentStatusTitle.Values.Text = "Employment status";

            this.lblEmploymentStatus.Dock = DockStyle.Fill;
            this.lblEmploymentStatus.Name = "lblEmploymentStatus";
            this.lblEmploymentStatus.Values.Text = "—";

            //
            // Employer
            //
            this.lblEmployerTitle.LabelStyle = LabelStyle.Custom2;
            this.lblEmployerTitle.Dock = DockStyle.Fill;
            this.lblEmployerTitle.Name = "lblEmployerTitle";
            this.lblEmployerTitle.Values.Text = "Employer";

            this.lblEmployer.Dock = DockStyle.Fill;
            this.lblEmployer.Name = "lblEmployer";
            this.lblEmployer.Values.Text = "—";

            //
            // Occupation
            //
            this.lblOccupationTitle.LabelStyle = LabelStyle.Custom2;
            this.lblOccupationTitle.Dock = DockStyle.Fill;
            this.lblOccupationTitle.Name = "lblOccupationTitle";
            this.lblOccupationTitle.Values.Text = "Occupation";

            this.lblOccupation.Dock = DockStyle.Fill;
            this.lblOccupation.Name = "lblOccupation";
            this.lblOccupation.Values.Text = "—";

            //
            // Monthly income
            //
            this.lblMonthlyIncomeTitle.LabelStyle = LabelStyle.Custom2;
            this.lblMonthlyIncomeTitle.Dock = DockStyle.Fill;
            this.lblMonthlyIncomeTitle.Name = "lblMonthlyIncomeTitle";
            this.lblMonthlyIncomeTitle.Values.Text = "Monthly income";

            this.lblMonthlyIncome.Dock = DockStyle.Fill;
            this.lblMonthlyIncome.Name = "lblMonthlyIncome";
            this.lblMonthlyIncome.Values.Text = "—";

            //
            // Monthly expenses
            //
            this.lblMonthlyExpensesTitle.LabelStyle = LabelStyle.Custom2;
            this.lblMonthlyExpensesTitle.Dock = DockStyle.Fill;
            this.lblMonthlyExpensesTitle.Name = "lblMonthlyExpensesTitle";
            this.lblMonthlyExpensesTitle.Values.Text = "Monthly expenses";

            this.lblMonthlyExpenses.Dock = DockStyle.Fill;
            this.lblMonthlyExpenses.Name = "lblMonthlyExpenses";
            this.lblMonthlyExpenses.Values.Text = "—";

            //
            // Existing monthly loan obligations
            //
            this.lblMonthlyObligationsTitle.LabelStyle = LabelStyle.Custom2;
            this.lblMonthlyObligationsTitle.Dock = DockStyle.Fill;
            this.lblMonthlyObligationsTitle.Name = "lblMonthlyObligationsTitle";
            this.lblMonthlyObligationsTitle.Values.Text =
                "Existing monthly loan obligations";

            this.lblMonthlyObligations.Dock = DockStyle.Fill;
            this.lblMonthlyObligations.Name = "lblMonthlyObligations";
            this.lblMonthlyObligations.Values.Text = "—";

            //
            // Remaining monthly income
            //
            this.lblRemainingIncomeTitle.LabelStyle = LabelStyle.Custom2;
            this.lblRemainingIncomeTitle.Dock = DockStyle.Fill;
            this.lblRemainingIncomeTitle.Name = "lblRemainingIncomeTitle";
            this.lblRemainingIncomeTitle.Values.Text =
                "Remaining monthly income";

            this.lblRemainingIncome.LabelStyle = LabelStyle.BoldPanel;
            this.lblRemainingIncome.Dock = DockStyle.Fill;
            this.lblRemainingIncome.Name = "lblRemainingIncome";
            this.lblRemainingIncome.Values.Text = "—";

            //
            // Add financial controls
            //
            this.tableFinancial.Controls.Add(
                this.lblFinancialTitle, 0, 0);

            this.tableFinancial.SetColumnSpan(
                this.lblFinancialTitle, 2);

            this.tableFinancial.Controls.Add(
                this.lblEmploymentStatusTitle, 0, 1);

            this.tableFinancial.Controls.Add(
                this.lblEmploymentStatus, 0, 2);

            this.tableFinancial.Controls.Add(
                this.lblEmployerTitle, 1, 1);

            this.tableFinancial.Controls.Add(
                this.lblEmployer, 1, 2);

            this.tableFinancial.Controls.Add(
                this.lblOccupationTitle, 0, 3);

            this.tableFinancial.Controls.Add(
                this.lblOccupation, 0, 4);

            this.tableFinancial.Controls.Add(
                this.lblMonthlyIncomeTitle, 1, 3);

            this.tableFinancial.Controls.Add(
                this.lblMonthlyIncome, 1, 4);

            this.tableFinancial.Controls.Add(
                this.lblMonthlyExpensesTitle, 0, 5);

            this.tableFinancial.Controls.Add(
                this.lblMonthlyExpenses, 0, 6);

            this.tableFinancial.Controls.Add(
                this.lblMonthlyObligationsTitle, 1, 5);

            this.tableFinancial.Controls.Add(
                this.lblMonthlyObligations, 1, 6);

            this.tableFinancial.Controls.Add(
                this.lblRemainingIncomeTitle, 0, 7);

            this.tableFinancial.SetColumnSpan(
                this.lblRemainingIncomeTitle, 2);

            this.tableFinancial.Controls.Add(
                this.lblRemainingIncome, 0, 8);

            this.tableFinancial.SetColumnSpan(
                this.lblRemainingIncome, 2);

            //
            // tableCoMaker
            //
            this.tableCoMaker.BackColor = ThemeColors.Surface;
            this.tableCoMaker.ColumnCount = 2;

            this.tableCoMaker.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            this.tableCoMaker.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            this.tableCoMaker.RowCount = 5;

            this.tableCoMaker.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 44F));

            this.tableCoMaker.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F));

            this.tableCoMaker.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 32F));

            this.tableCoMaker.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F));

            this.tableCoMaker.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableCoMaker.Dock = DockStyle.Fill;
            this.tableCoMaker.Padding = new Padding(16, 12, 16, 12);
            this.tableCoMaker.Margin = new Padding(0);
            this.tableCoMaker.Name = "tableCoMaker";

            //
            // lblCoMakerTitle
            //
            this.lblCoMakerTitle.LabelStyle = LabelStyle.Custom1;
            this.lblCoMakerTitle.Dock = DockStyle.Fill;
            this.lblCoMakerTitle.Name = "lblCoMakerTitle";
            this.lblCoMakerTitle.Values.Text = "Co-maker information";

            //
            // btnViewCoMakerProfile
            //
            this.btnViewCoMakerProfile.Anchor = AnchorStyles.Right;
            this.btnViewCoMakerProfile.ButtonStyle = ButtonStyle.Alternate;
            this.btnViewCoMakerProfile.Size = new Size(190, 36);
            this.btnViewCoMakerProfile.Name = "btnViewCoMakerProfile";
            this.btnViewCoMakerProfile.Values.Text = "View Customer Profile";
            this.btnViewCoMakerProfile.Enabled = false;
            this.btnViewCoMakerProfile.TabIndex = 1;

            //
            // Co-maker full name
            //
            this.lblCoMakerNameTitle.LabelStyle = LabelStyle.Custom2;
            this.lblCoMakerNameTitle.Dock = DockStyle.Fill;
            this.lblCoMakerNameTitle.Name = "lblCoMakerNameTitle";
            this.lblCoMakerNameTitle.Values.Text = "Full name";

            this.lblCoMakerName.Dock = DockStyle.Fill;
            this.lblCoMakerName.Name = "lblCoMakerName";
            this.lblCoMakerName.Values.Text = "—";

            //
            // Relationship to borrower
            //
            this.lblCoMakerRelationshipTitle.LabelStyle = LabelStyle.Custom2;
            this.lblCoMakerRelationshipTitle.Dock = DockStyle.Fill;
            this.lblCoMakerRelationshipTitle.Name =
                "lblCoMakerRelationshipTitle";

            this.lblCoMakerRelationshipTitle.Values.Text =
                "Relationship to borrower";

            this.lblCoMakerRelationship.Dock = DockStyle.Fill;
            this.lblCoMakerRelationship.Name = "lblCoMakerRelationship";
            this.lblCoMakerRelationship.Values.Text = "—";

            //
            // Co-maker contact number
            //
            this.lblCoMakerContactTitle.LabelStyle = LabelStyle.Custom2;
            this.lblCoMakerContactTitle.Dock = DockStyle.Fill;
            this.lblCoMakerContactTitle.Name = "lblCoMakerContactTitle";
            this.lblCoMakerContactTitle.Values.Text = "Contact number";

            this.lblCoMakerContact.Dock = DockStyle.Fill;
            this.lblCoMakerContact.Name = "lblCoMakerContact";
            this.lblCoMakerContact.Values.Text = "—";

            //
            // Co-maker address
            //
            this.lblCoMakerAddressTitle.LabelStyle = LabelStyle.Custom2;
            this.lblCoMakerAddressTitle.Dock = DockStyle.Fill;
            this.lblCoMakerAddressTitle.Name = "lblCoMakerAddressTitle";
            this.lblCoMakerAddressTitle.Values.Text = "Residential address";

            this.lblCoMakerAddress.Dock = DockStyle.Fill;
            this.lblCoMakerAddress.Name = "lblCoMakerAddress";
            this.lblCoMakerAddress.Values.Text = "—";

            //
            // Add co-maker controls
            //
            this.tableCoMaker.Controls.Add(
                this.lblCoMakerTitle, 0, 0);

            this.tableCoMaker.Controls.Add(
                this.btnViewCoMakerProfile, 1, 0);

            this.tableCoMaker.Controls.Add(
                this.lblCoMakerNameTitle, 0, 1);

            this.tableCoMaker.Controls.Add(
                this.lblCoMakerName, 0, 2);

            this.tableCoMaker.Controls.Add(
                this.lblCoMakerRelationshipTitle, 1, 1);

            this.tableCoMaker.Controls.Add(
                this.lblCoMakerRelationship, 1, 2);

            this.tableCoMaker.Controls.Add(
                this.lblCoMakerContactTitle, 0, 3);

            this.tableCoMaker.Controls.Add(
                this.lblCoMakerContact, 0, 4);

            this.tableCoMaker.Controls.Add(
                this.lblCoMakerAddressTitle, 1, 3);

            this.tableCoMaker.Controls.Add(
                this.lblCoMakerAddress, 1, 4);

            //
            // LoanApplicationBorrowerView
            //
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = ThemeColors.Background;
            this.Font = new Font("Segoe UI", 9.75F);
            this.Controls.Add(this.panelBackground);
            this.Name = "LoanApplicationBorrowerView";
            this.Size = new Size(1050, 640);

            this.tableBorrower.ResumeLayout(false);
            this.tableBorrower.PerformLayout();

            this.tableFinancial.ResumeLayout(false);
            this.tableFinancial.PerformLayout();

            this.tableCoMaker.ResumeLayout(false);
            this.tableCoMaker.PerformLayout();

            this.tableMain.ResumeLayout(false);
            this.panelBackground.ResumeLayout(false);

            this.ResumeLayout(false);
        }

        #endregion

        private Panel panelBackground;
        private KryptonTableLayoutPanel tableMain;

        // Borrower information
        private TableLayoutPanel tableBorrower;

        private KryptonLabel lblBorrowerName;
        private KryptonLabel lblBorrowerDescription;
        private KryptonButton btnViewBorrowerProfile;

        private KryptonLabel lblPersonalInformationTitle;

        private KryptonLabel lblContactNumberTitle;
        private KryptonLabel lblCustomerStatusTitle;
        private KryptonLabel lblAddressTitle;
        private KryptonLabel lblClassificationTitle;

        private KryptonLabel lblContactNumber;
        private KryptonLabel lblCustomerStatus;
        private KryptonLabel lblAddress;
        private KryptonLabel lblClassification;

        // Employment and financial information
        private TableLayoutPanel tableFinancial;

        private KryptonLabel lblFinancialTitle;

        private KryptonLabel lblEmploymentStatusTitle;
        private KryptonLabel lblEmployerTitle;
        private KryptonLabel lblOccupationTitle;
        private KryptonLabel lblMonthlyIncomeTitle;
        private KryptonLabel lblMonthlyExpensesTitle;
        private KryptonLabel lblMonthlyObligationsTitle;
        private KryptonLabel lblRemainingIncomeTitle;

        private KryptonLabel lblEmploymentStatus;
        private KryptonLabel lblEmployer;
        private KryptonLabel lblOccupation;
        private KryptonLabel lblMonthlyIncome;
        private KryptonLabel lblMonthlyExpenses;
        private KryptonLabel lblMonthlyObligations;
        private KryptonLabel lblRemainingIncome;

        // Co-maker information
        private TableLayoutPanel tableCoMaker;

        private KryptonLabel lblCoMakerTitle;
        private KryptonButton btnViewCoMakerProfile;

        private KryptonLabel lblCoMakerNameTitle;
        private KryptonLabel lblCoMakerRelationshipTitle;
        private KryptonLabel lblCoMakerContactTitle;
        private KryptonLabel lblCoMakerAddressTitle;

        private KryptonLabel lblCoMakerName;
        private KryptonLabel lblCoMakerRelationship;
        private KryptonLabel lblCoMakerContact;
        private KryptonLabel lblCoMakerAddress;
    }
}


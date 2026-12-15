
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;
using LendingSystem.Theme;

namespace LendingSystem.Forms.LoanApplications.Views
{
    partial class LoanApplicationOverviewView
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
            this.tableSummary = new KryptonTableLayoutPanel();

            this.cardRequestedAmount = new KryptonPanel();
            this.cardApprovedAmount = new KryptonPanel();
            this.cardLoanTerm = new KryptonPanel();

            this.lblRequestedAmountTitle = new KryptonLabel();
            this.lblApprovedAmountTitle = new KryptonLabel();
            this.lblLoanTermTitle = new KryptonLabel();

            this.lblRequestedAmount = new KryptonLabel();
            this.lblApprovedAmount = new KryptonLabel();
            this.lblLoanTerm = new KryptonLabel();

            this.tableInformation = new TableLayoutPanel();

            this.lblInformationTitle = new KryptonLabel();

            this.lblApplicationIdTitle = new KryptonLabel();
            this.lblApplicationDateTitle = new KryptonLabel();
            this.lblBorrowerTitle = new KryptonLabel();
            this.lblLoanProductTitle = new KryptonLabel();
            this.lblLoanPurposeTitle = new KryptonLabel();
            this.lblReleaseDateTitle = new KryptonLabel();

            this.lblApplicationId = new KryptonLabel();
            this.lblApplicationDate = new KryptonLabel();
            this.lblBorrower = new KryptonLabel();
            this.lblLoanProduct = new KryptonLabel();
            this.lblLoanPurpose = new KryptonLabel();
            this.lblReleaseDate = new KryptonLabel();

            this.tableCollateral = new TableLayoutPanel();

            this.lblCollateralTitle = new KryptonLabel();
            this.lblCollateralDescriptionTitle = new KryptonLabel();
            this.lblCollateralValueTitle = new KryptonLabel();
            this.lblCollateralOwnerTitle = new KryptonLabel();

            this.lblCollateralDescription = new KryptonLabel();
            this.lblCollateralValue = new KryptonLabel();
            this.lblCollateralOwner = new KryptonLabel();

            this.tableProgress = new TableLayoutPanel();

            this.lblProgressTitle = new KryptonLabel();
            this.lblProgressSubmitted = new KryptonLabel();
            this.lblProgressEvaluated = new KryptonLabel();
            this.lblProgressApproved = new KryptonLabel();
            this.lblProgressLoanCreated = new KryptonLabel();
            this.lblProgressReleased = new KryptonLabel();

            ((ISupportInitialize)(this.cardRequestedAmount)).BeginInit();
            ((ISupportInitialize)(this.cardApprovedAmount)).BeginInit();
            ((ISupportInitialize)(this.cardLoanTerm)).BeginInit();

            this.panelBackground.SuspendLayout();
            this.tableMain.SuspendLayout();
            this.tableSummary.SuspendLayout();

            this.cardRequestedAmount.SuspendLayout();
            this.cardApprovedAmount.SuspendLayout();
            this.cardLoanTerm.SuspendLayout();

            this.tableInformation.SuspendLayout();
            this.tableCollateral.SuspendLayout();
            this.tableProgress.SuspendLayout();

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

            this.tableMain.RowCount = 4;

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 108F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 254F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 138F));

            this.tableMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 108F));

            this.tableMain.Dock = DockStyle.Top;
            this.tableMain.Height = 608;
            this.tableMain.Margin = new Padding(0);
            this.tableMain.Name = "tableMain";

            this.tableMain.Controls.Add(
                this.tableSummary, 0, 0);

            this.tableMain.Controls.Add(
                this.tableInformation, 0, 1);

            this.tableMain.Controls.Add(
                this.tableCollateral, 0, 2);

            this.tableMain.Controls.Add(
                this.tableProgress, 0, 3);

            //
            // tableSummary
            //
            this.tableSummary.ColumnCount = 3;

            this.tableSummary.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 33.33F));

            this.tableSummary.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 33.33F));

            this.tableSummary.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 33.34F));

            this.tableSummary.RowCount = 1;

            this.tableSummary.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableSummary.Dock = DockStyle.Fill;
            this.tableSummary.Margin = new Padding(0, 0, 0, 12);
            this.tableSummary.Name = "tableSummary";

            this.tableSummary.Controls.Add(
                this.cardRequestedAmount, 0, 0);

            this.tableSummary.Controls.Add(
                this.cardApprovedAmount, 1, 0);

            this.tableSummary.Controls.Add(
                this.cardLoanTerm, 2, 0);

            //
            // cardRequestedAmount
            //
            this.cardRequestedAmount.Dock = DockStyle.Fill;

            this.cardRequestedAmount.PanelBackStyle =
                PaletteBackStyle.PanelAlternate;

            this.cardRequestedAmount.Margin =
                new Padding(0, 0, 8, 0);

            this.cardRequestedAmount.Name =
                "cardRequestedAmount";

            this.cardRequestedAmount.Controls.Add(
                this.lblRequestedAmountTitle);

            this.cardRequestedAmount.Controls.Add(
                this.lblRequestedAmount);

            //
            // lblRequestedAmountTitle
            //
            this.lblRequestedAmountTitle.LabelStyle =
                LabelStyle.Custom2;

            this.lblRequestedAmountTitle.Location =
                new Point(16, 14);

            this.lblRequestedAmountTitle.Name =
                "lblRequestedAmountTitle";

            this.lblRequestedAmountTitle.Values.Text =
                "Requested amount";

            //
            // lblRequestedAmount
            //
            this.lblRequestedAmount.LabelStyle =
                LabelStyle.BoldPanel;

            this.lblRequestedAmount.Location =
                new Point(16, 39);

            this.lblRequestedAmount.Name =
                "lblRequestedAmount";

            this.lblRequestedAmount.Values.Text = "—";

            //
            // cardApprovedAmount
            //
            this.cardApprovedAmount.Dock = DockStyle.Fill;

            this.cardApprovedAmount.PanelBackStyle =
                PaletteBackStyle.PanelAlternate;

            this.cardApprovedAmount.Margin =
                new Padding(4, 0, 4, 0);

            this.cardApprovedAmount.Name =
                "cardApprovedAmount";

            this.cardApprovedAmount.Controls.Add(
                this.lblApprovedAmountTitle);

            this.cardApprovedAmount.Controls.Add(
                this.lblApprovedAmount);

            //
            // lblApprovedAmountTitle
            //
            this.lblApprovedAmountTitle.LabelStyle =
                LabelStyle.Custom2;

            this.lblApprovedAmountTitle.Location =
                new Point(16, 14);

            this.lblApprovedAmountTitle.Name =
                "lblApprovedAmountTitle";

            this.lblApprovedAmountTitle.Values.Text =
                "Approved amount";

            //
            // lblApprovedAmount
            //
            this.lblApprovedAmount.LabelStyle =
                LabelStyle.BoldPanel;

            this.lblApprovedAmount.Location =
                new Point(16, 39);

            this.lblApprovedAmount.Name =
                "lblApprovedAmount";

            this.lblApprovedAmount.Values.Text = "—";

            //
            // cardLoanTerm
            //
            this.cardLoanTerm.Dock = DockStyle.Fill;

            this.cardLoanTerm.PanelBackStyle =
                PaletteBackStyle.PanelAlternate;

            this.cardLoanTerm.Margin =
                new Padding(8, 0, 0, 0);

            this.cardLoanTerm.Name = "cardLoanTerm";

            this.cardLoanTerm.Controls.Add(
                this.lblLoanTermTitle);

            this.cardLoanTerm.Controls.Add(
                this.lblLoanTerm);

            //
            // lblLoanTermTitle
            //
            this.lblLoanTermTitle.LabelStyle =
                LabelStyle.Custom2;

            this.lblLoanTermTitle.Location =
                new Point(16, 14);

            this.lblLoanTermTitle.Name = "lblLoanTermTitle";
            this.lblLoanTermTitle.Values.Text = "Loan term";

            //
            // lblLoanTerm
            //
            this.lblLoanTerm.LabelStyle =
                LabelStyle.BoldPanel;

            this.lblLoanTerm.Location = new Point(16, 39);
            this.lblLoanTerm.Name = "lblLoanTerm";
            this.lblLoanTerm.Values.Text = "—";

            //
            // tableInformation
            //
            this.tableInformation.BackColor =
                ThemeColors.Surface;

            this.tableInformation.ColumnCount = 2;

            this.tableInformation.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            this.tableInformation.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            this.tableInformation.RowCount = 7;

            this.tableInformation.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 36F));

            this.tableInformation.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F));

            this.tableInformation.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 36F));

            this.tableInformation.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F));

            this.tableInformation.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 36F));

            this.tableInformation.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F));

            this.tableInformation.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableInformation.Dock = DockStyle.Fill;
            this.tableInformation.Padding = new Padding(16, 12, 16, 12);
            this.tableInformation.Margin = new Padding(0, 0, 0, 12);
            this.tableInformation.Name = "tableInformation";

            //
            // lblInformationTitle
            //
            this.lblInformationTitle.LabelStyle =
                LabelStyle.Custom1;

            this.lblInformationTitle.Dock = DockStyle.Fill;
            this.lblInformationTitle.Name = "lblInformationTitle";

            this.lblInformationTitle.Values.Text =
                "Application information";

            //
            // Application ID
            //
            this.lblApplicationIdTitle.LabelStyle =
                LabelStyle.Custom2;

            this.lblApplicationIdTitle.Dock = DockStyle.Fill;
            this.lblApplicationIdTitle.Name = "lblApplicationIdTitle";
            this.lblApplicationIdTitle.Values.Text = "Application ID";

            this.lblApplicationId.Dock = DockStyle.Fill;
            this.lblApplicationId.Name = "lblApplicationId";
            this.lblApplicationId.Values.Text = "—";

            //
            // Application date
            //
            this.lblApplicationDateTitle.LabelStyle =
                LabelStyle.Custom2;

            this.lblApplicationDateTitle.Dock = DockStyle.Fill;
            this.lblApplicationDateTitle.Name = "lblApplicationDateTitle";
            this.lblApplicationDateTitle.Values.Text = "Application date";

            this.lblApplicationDate.Dock = DockStyle.Fill;
            this.lblApplicationDate.Name = "lblApplicationDate";
            this.lblApplicationDate.Values.Text = "—";

            //
            // Borrower
            //
            this.lblBorrowerTitle.LabelStyle =
                LabelStyle.Custom2;

            this.lblBorrowerTitle.Dock = DockStyle.Fill;
            this.lblBorrowerTitle.Name = "lblBorrowerTitle";
            this.lblBorrowerTitle.Values.Text = "Borrower";

            this.lblBorrower.Dock = DockStyle.Fill;
            this.lblBorrower.Name = "lblBorrower";
            this.lblBorrower.Values.Text = "—";

            //
            // Loan product
            //
            this.lblLoanProductTitle.LabelStyle =
                LabelStyle.Custom2;

            this.lblLoanProductTitle.Dock = DockStyle.Fill;
            this.lblLoanProductTitle.Name = "lblLoanProductTitle";
            this.lblLoanProductTitle.Values.Text = "Loan product";

            this.lblLoanProduct.Dock = DockStyle.Fill;
            this.lblLoanProduct.Name = "lblLoanProduct";
            this.lblLoanProduct.Values.Text = "—";

            //
            // Loan purpose
            //
            this.lblLoanPurposeTitle.LabelStyle =
                LabelStyle.Custom2;

            this.lblLoanPurposeTitle.Dock = DockStyle.Fill;
            this.lblLoanPurposeTitle.Name = "lblLoanPurposeTitle";
            this.lblLoanPurposeTitle.Values.Text = "Loan purpose";

            this.lblLoanPurpose.Dock = DockStyle.Fill;
            this.lblLoanPurpose.Name = "lblLoanPurpose";
            this.lblLoanPurpose.Values.Text = "—";

            //
            // Desired release date
            //
            this.lblReleaseDateTitle.LabelStyle =
                LabelStyle.Custom2;

            this.lblReleaseDateTitle.Dock = DockStyle.Fill;
            this.lblReleaseDateTitle.Name = "lblReleaseDateTitle";
            this.lblReleaseDateTitle.Values.Text =
                "Desired release date";

            this.lblReleaseDate.Dock = DockStyle.Fill;
            this.lblReleaseDate.Name = "lblReleaseDate";
            this.lblReleaseDate.Values.Text = "—";

            //
            // Add application information controls
            //
            this.tableInformation.Controls.Add(
                this.lblInformationTitle, 0, 0);

            this.tableInformation.SetColumnSpan(
                this.lblInformationTitle, 2);

            this.tableInformation.Controls.Add(
                this.lblApplicationIdTitle, 0, 1);

            this.tableInformation.Controls.Add(
                this.lblApplicationId, 0, 2);

            this.tableInformation.Controls.Add(
                this.lblApplicationDateTitle, 1, 1);

            this.tableInformation.Controls.Add(
                this.lblApplicationDate, 1, 2);

            this.tableInformation.Controls.Add(
                this.lblBorrowerTitle, 0, 3);

            this.tableInformation.Controls.Add(
                this.lblBorrower, 0, 4);

            this.tableInformation.Controls.Add(
                this.lblLoanProductTitle, 1, 3);

            this.tableInformation.Controls.Add(
                this.lblLoanProduct, 1, 4);

            this.tableInformation.Controls.Add(
                this.lblLoanPurposeTitle, 0, 5);

            this.tableInformation.Controls.Add(
                this.lblLoanPurpose, 0, 6);

            this.tableInformation.Controls.Add(
                this.lblReleaseDateTitle, 1, 5);

            this.tableInformation.Controls.Add(
                this.lblReleaseDate, 1, 6);

            //
            // tableCollateral
            //
            this.tableCollateral.BackColor =
                ThemeColors.Surface;

            this.tableCollateral.ColumnCount = 3;

            this.tableCollateral.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 40F));

            this.tableCollateral.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 30F));

            this.tableCollateral.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 30F));

            this.tableCollateral.RowCount = 3;

            this.tableCollateral.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 36F));

            this.tableCollateral.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 24F));

            this.tableCollateral.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableCollateral.Dock = DockStyle.Fill;
            this.tableCollateral.Padding = new Padding(16, 12, 16, 12);
            this.tableCollateral.Margin = new Padding(0, 0, 0, 12);
            this.tableCollateral.Name = "tableCollateral";

            //
            // Collateral heading
            //
            this.lblCollateralTitle.LabelStyle =
                LabelStyle.Custom1;

            this.lblCollateralTitle.Dock = DockStyle.Fill;
            this.lblCollateralTitle.Name = "lblCollateralTitle";
            this.lblCollateralTitle.Values.Text =
                "Collateral information";

            //
            // Collateral description
            //
            this.lblCollateralDescriptionTitle.LabelStyle =
                LabelStyle.Custom2;

            this.lblCollateralDescriptionTitle.Dock = DockStyle.Fill;
            this.lblCollateralDescriptionTitle.Name =
                "lblCollateralDescriptionTitle";

            this.lblCollateralDescriptionTitle.Values.Text =
                "Description";

            this.lblCollateralDescription.Dock = DockStyle.Fill;
            this.lblCollateralDescription.Name =
                "lblCollateralDescription";

            this.lblCollateralDescription.Values.Text = "—";

            //
            // Collateral value
            //
            this.lblCollateralValueTitle.LabelStyle =
                LabelStyle.Custom2;

            this.lblCollateralValueTitle.Dock = DockStyle.Fill;
            this.lblCollateralValueTitle.Name =
                "lblCollateralValueTitle";

            this.lblCollateralValueTitle.Values.Text =
                "Estimated value";

            this.lblCollateralValue.Dock = DockStyle.Fill;
            this.lblCollateralValue.Name = "lblCollateralValue";
            this.lblCollateralValue.Values.Text = "—";

            //
            // Collateral owner
            //
            this.lblCollateralOwnerTitle.LabelStyle =
                LabelStyle.Custom2;

            this.lblCollateralOwnerTitle.Dock = DockStyle.Fill;
            this.lblCollateralOwnerTitle.Name =
                "lblCollateralOwnerTitle";

            this.lblCollateralOwnerTitle.Values.Text =
                "Collateral owner";

            this.lblCollateralOwner.Dock = DockStyle.Fill;
            this.lblCollateralOwner.Name = "lblCollateralOwner";
            this.lblCollateralOwner.Values.Text = "—";

            //
            // Add collateral controls
            //
            this.tableCollateral.Controls.Add(
                this.lblCollateralTitle, 0, 0);

            this.tableCollateral.SetColumnSpan(
                this.lblCollateralTitle, 3);

            this.tableCollateral.Controls.Add(
                this.lblCollateralDescriptionTitle, 0, 1);

            this.tableCollateral.Controls.Add(
                this.lblCollateralDescription, 0, 2);

            this.tableCollateral.Controls.Add(
                this.lblCollateralValueTitle, 1, 1);

            this.tableCollateral.Controls.Add(
                this.lblCollateralValue, 1, 2);

            this.tableCollateral.Controls.Add(
                this.lblCollateralOwnerTitle, 2, 1);

            this.tableCollateral.Controls.Add(
                this.lblCollateralOwner, 2, 2);

            //
            // tableProgress
            //
            this.tableProgress.BackColor =
                ThemeColors.Surface;

            this.tableProgress.ColumnCount = 5;

            this.tableProgress.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 20F));

            this.tableProgress.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 20F));

            this.tableProgress.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 20F));

            this.tableProgress.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 20F));

            this.tableProgress.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 20F));

            this.tableProgress.RowCount = 2;

            this.tableProgress.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 36F));

            this.tableProgress.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.tableProgress.Dock = DockStyle.Fill;
            this.tableProgress.Padding = new Padding(16, 12, 16, 12);
            this.tableProgress.Margin = new Padding(0);
            this.tableProgress.Name = "tableProgress";

            //
            // Progress heading
            //
            this.lblProgressTitle.LabelStyle =
                LabelStyle.Custom1;

            this.lblProgressTitle.Dock = DockStyle.Fill;
            this.lblProgressTitle.Name = "lblProgressTitle";
            this.lblProgressTitle.Values.Text =
                "Application progress";

            //
            // Progress submitted
            //
            this.lblProgressSubmitted.LabelStyle =
                LabelStyle.Custom2;

            this.lblProgressSubmitted.Dock = DockStyle.Fill;
            this.lblProgressSubmitted.Name =
                "lblProgressSubmitted";

            this.lblProgressSubmitted.Values.Text =
                "○ Submitted";

            //
            // Progress evaluated
            //
            this.lblProgressEvaluated.LabelStyle =
                LabelStyle.Custom2;

            this.lblProgressEvaluated.Dock = DockStyle.Fill;
            this.lblProgressEvaluated.Name =
                "lblProgressEvaluated";

            this.lblProgressEvaluated.Values.Text =
                "○ Evaluated";

            //
            // Progress approved
            //
            this.lblProgressApproved.LabelStyle =
                LabelStyle.Custom2;

            this.lblProgressApproved.Dock = DockStyle.Fill;
            this.lblProgressApproved.Name =
                "lblProgressApproved";

            this.lblProgressApproved.Values.Text =
                "○ Approved";

            //
            // Progress loan created
            //
            this.lblProgressLoanCreated.LabelStyle =
                LabelStyle.Custom2;

            this.lblProgressLoanCreated.Dock = DockStyle.Fill;
            this.lblProgressLoanCreated.Name =
                "lblProgressLoanCreated";

            this.lblProgressLoanCreated.Values.Text =
                "○ Loan created";

            //
            // Progress released
            //
            this.lblProgressReleased.LabelStyle =
                LabelStyle.Custom2;

            this.lblProgressReleased.Dock = DockStyle.Fill;
            this.lblProgressReleased.Name =
                "lblProgressReleased";

            this.lblProgressReleased.Values.Text =
                "○ Released";

            //
            // Add progress controls
            //
            this.tableProgress.Controls.Add(
                this.lblProgressTitle, 0, 0);

            this.tableProgress.SetColumnSpan(
                this.lblProgressTitle, 5);

            this.tableProgress.Controls.Add(
                this.lblProgressSubmitted, 0, 1);

            this.tableProgress.Controls.Add(
                this.lblProgressEvaluated, 1, 1);

            this.tableProgress.Controls.Add(
                this.lblProgressApproved, 2, 1);

            this.tableProgress.Controls.Add(
                this.lblProgressLoanCreated, 3, 1);

            this.tableProgress.Controls.Add(
                this.lblProgressReleased, 4, 1);

            //
            // LoanApplicationOverviewView
            //
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = ThemeColors.Background;
            this.Font = new Font("Segoe UI", 9.75F);
            this.Controls.Add(this.panelBackground);
            this.Name = "LoanApplicationOverviewView";
            this.Size = new Size(1050, 640);

            ((ISupportInitialize)(this.cardRequestedAmount)).EndInit();
            ((ISupportInitialize)(this.cardApprovedAmount)).EndInit();
            ((ISupportInitialize)(this.cardLoanTerm)).EndInit();

            this.cardRequestedAmount.ResumeLayout(false);
            this.cardRequestedAmount.PerformLayout();

            this.cardApprovedAmount.ResumeLayout(false);
            this.cardApprovedAmount.PerformLayout();

            this.cardLoanTerm.ResumeLayout(false);
            this.cardLoanTerm.PerformLayout();

            this.tableInformation.ResumeLayout(false);
            this.tableInformation.PerformLayout();

            this.tableCollateral.ResumeLayout(false);
            this.tableCollateral.PerformLayout();

            this.tableProgress.ResumeLayout(false);
            this.tableProgress.PerformLayout();

            this.tableSummary.ResumeLayout(false);
            this.tableMain.ResumeLayout(false);
            this.panelBackground.ResumeLayout(false);

            this.ResumeLayout(false);
        }

        #endregion

        private Panel panelBackground;

        private KryptonTableLayoutPanel tableMain;
        private KryptonTableLayoutPanel tableSummary;

        private KryptonPanel cardRequestedAmount;
        private KryptonPanel cardApprovedAmount;
        private KryptonPanel cardLoanTerm;

        private KryptonLabel lblRequestedAmountTitle;
        private KryptonLabel lblApprovedAmountTitle;
        private KryptonLabel lblLoanTermTitle;

        private KryptonLabel lblRequestedAmount;
        private KryptonLabel lblApprovedAmount;
        private KryptonLabel lblLoanTerm;

        private TableLayoutPanel tableInformation;

        private KryptonLabel lblInformationTitle;

        private KryptonLabel lblApplicationIdTitle;
        private KryptonLabel lblApplicationDateTitle;
        private KryptonLabel lblBorrowerTitle;
        private KryptonLabel lblLoanProductTitle;
        private KryptonLabel lblLoanPurposeTitle;
        private KryptonLabel lblReleaseDateTitle;

        private KryptonLabel lblApplicationId;
        private KryptonLabel lblApplicationDate;
        private KryptonLabel lblBorrower;
        private KryptonLabel lblLoanProduct;
        private KryptonLabel lblLoanPurpose;
        private KryptonLabel lblReleaseDate;

        private TableLayoutPanel tableCollateral;

        private KryptonLabel lblCollateralTitle;
        private KryptonLabel lblCollateralDescriptionTitle;
        private KryptonLabel lblCollateralValueTitle;
        private KryptonLabel lblCollateralOwnerTitle;

        private KryptonLabel lblCollateralDescription;
        private KryptonLabel lblCollateralValue;
        private KryptonLabel lblCollateralOwner;

        private TableLayoutPanel tableProgress;

        private KryptonLabel lblProgressTitle;
        private KryptonLabel lblProgressSubmitted;
        private KryptonLabel lblProgressEvaluated;
        private KryptonLabel lblProgressApproved;
        private KryptonLabel lblProgressLoanCreated;
        private KryptonLabel lblProgressReleased;
    }
}


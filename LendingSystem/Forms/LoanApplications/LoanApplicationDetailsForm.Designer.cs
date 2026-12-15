using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;

namespace LendingSystem.Forms.LoanApplications
{
    partial class LoanApplicationDetailsForm
    {
        private IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new Container();
            this.panelBackground = new KryptonPanel();
            this.tableMain = new KryptonTableLayoutPanel();
            this.btnBack = new KryptonButton();
            this.tableHeader = new KryptonTableLayoutPanel();
            this.lblApplicationTitle = new KryptonLabel();
            this.lblApplicationSubtitle = new KryptonLabel();
            this.lblStatus = new KryptonLabel();
            this.tableTabs = new KryptonTableLayoutPanel();
            this.btnOverview = new KryptonCheckButton();
            this.btnBorrower = new KryptonCheckButton();
            this.btnDocuments = new KryptonCheckButton();
            this.btnEvaluation = new KryptonCheckButton();
            this.btnHistory = new KryptonCheckButton();
            this.panelContent = new KryptonPanel();
            this.tableActions = new KryptonTableLayoutPanel();
            this.lblActionHint = new KryptonLabel();
            this.btnUpdateApplication = new KryptonButton();
            this.btnRequestRevision = new KryptonButton();
            this.btnCreateLoan = new KryptonButton();
            this.checkSetTabs = new KryptonCheckSet(this.components);
            ((ISupportInitialize)(this.panelBackground)).BeginInit();
            this.panelBackground.SuspendLayout();
            this.tableMain.SuspendLayout();
            this.tableHeader.SuspendLayout();
            this.tableTabs.SuspendLayout();
            ((ISupportInitialize)(this.panelContent)).BeginInit();
            this.tableActions.SuspendLayout();
            ((ISupportInitialize)(this.checkSetTabs)).BeginInit();
            this.SuspendLayout();
            // 
            // panelBackground
            // 
            this.panelBackground.Controls.Add(this.tableMain);
            this.panelBackground.Dock = DockStyle.Fill;
            this.panelBackground.Name = "panelBackground";
            this.panelBackground.Padding = new Padding(24);
            this.panelBackground.TabIndex = 0;
            // 
            // tableMain
            // 
            this.tableMain.ColumnCount = 1;
            this.tableMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tableMain.Controls.Add(this.btnBack, 0, 0);
            this.tableMain.Controls.Add(this.tableHeader, 0, 1);
            this.tableMain.Controls.Add(this.tableTabs, 0, 2);
            this.tableMain.Controls.Add(this.panelContent, 0, 3);
            this.tableMain.Controls.Add(this.tableActions, 0, 4);
            this.tableMain.Dock = DockStyle.Fill;
            this.tableMain.Margin = Padding.Empty;
            this.tableMain.Name = "tableMain";
            this.tableMain.RowCount = 5;
            this.tableMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            this.tableMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));
            this.tableMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            this.tableMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tableMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            this.tableMain.TabIndex = 0;
            // 
            // btnBack
            // 
            this.btnBack.Anchor = AnchorStyles.Left;
            this.btnBack.ButtonStyle = ButtonStyle.LowProfile;
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new Size(180, 34);
            this.btnBack.TabIndex = 0;
            this.btnBack.Values.Text = "←  Back to Applications";
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // tableHeader
            // 
            this.tableHeader.ColumnCount = 2;
            this.tableHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tableHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            this.tableHeader.Controls.Add(this.lblApplicationTitle, 0, 0);
            this.tableHeader.Controls.Add(this.lblApplicationSubtitle, 0, 1);
            this.tableHeader.Controls.Add(this.lblStatus, 1, 0);
            this.tableHeader.SetRowSpan(this.lblStatus, 2);
            this.tableHeader.Dock = DockStyle.Fill;
            this.tableHeader.Margin = Padding.Empty;
            this.tableHeader.Name = "tableHeader";
            this.tableHeader.RowCount = 2;
            this.tableHeader.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            this.tableHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tableHeader.TabIndex = 1;
            this.lblApplicationTitle.Anchor = AnchorStyles.Left;
            this.lblApplicationTitle.LabelStyle = LabelStyle.TitlePanel;
            this.lblApplicationTitle.Name = "lblApplicationTitle";
            this.lblApplicationTitle.TabIndex = 0;
            this.lblApplicationTitle.Values.Text = "Loan Application";
            this.lblApplicationSubtitle.Anchor = AnchorStyles.Left;
            this.lblApplicationSubtitle.LabelStyle = LabelStyle.Custom2;
            this.lblApplicationSubtitle.Name = "lblApplicationSubtitle";
            this.lblApplicationSubtitle.TabIndex = 1;
            this.lblApplicationSubtitle.Values.Text = "Application summary";
            this.lblStatus.Anchor = AnchorStyles.Right;
            this.lblStatus.LabelStyle = LabelStyle.Custom2;
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.TabIndex = 2;
            this.lblStatus.Values.Text = "Status";
            // 
            // tableTabs
            // 
            this.tableTabs.ColumnCount = 5;
            this.tableTabs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            this.tableTabs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            this.tableTabs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            this.tableTabs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            this.tableTabs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            this.tableTabs.Controls.Add(this.btnOverview, 0, 0);
            this.tableTabs.Controls.Add(this.btnBorrower, 1, 0);
            this.tableTabs.Controls.Add(this.btnDocuments, 2, 0);
            this.tableTabs.Controls.Add(this.btnEvaluation, 3, 0);
            this.tableTabs.Controls.Add(this.btnHistory, 4, 0);
            this.tableTabs.Dock = DockStyle.Fill;
            this.tableTabs.Margin = Padding.Empty;
            this.tableTabs.Name = "tableTabs";
            this.tableTabs.RowCount = 1;
            this.tableTabs.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tableTabs.TabIndex = 2;
            this.btnOverview.ButtonStyle = ButtonStyle.Custom3;
            this.btnOverview.Checked = true;
            this.btnOverview.Dock = DockStyle.Fill;
            this.btnOverview.Margin = new Padding(0, 0, 4, 0);
            this.btnOverview.Name = "btnOverview";
            this.btnOverview.TabIndex = 0;
            this.btnOverview.Values.Text = "Overview";
            this.btnOverview.Click += new System.EventHandler(this.btnOverview_Click);
            this.btnBorrower.ButtonStyle = ButtonStyle.Custom3;
            this.btnBorrower.Dock = DockStyle.Fill;
            this.btnBorrower.Margin = new Padding(4, 0, 4, 0);
            this.btnBorrower.Name = "btnBorrower";
            this.btnBorrower.TabIndex = 1;
            this.btnBorrower.Values.Text = "Borrower";
            this.btnBorrower.Click += new System.EventHandler(this.btnBorrower_Click);
            this.btnDocuments.ButtonStyle = ButtonStyle.Custom3;
            this.btnDocuments.Dock = DockStyle.Fill;
            this.btnDocuments.Margin = new Padding(4, 0, 4, 0);
            this.btnDocuments.Name = "btnDocuments";
            this.btnDocuments.TabIndex = 2;
            this.btnDocuments.Values.Text = "Documents";
            this.btnDocuments.Click += new System.EventHandler(this.btnDocuments_Click);
            this.btnEvaluation.ButtonStyle = ButtonStyle.Custom3;
            this.btnEvaluation.Dock = DockStyle.Fill;
            this.btnEvaluation.Margin = new Padding(4, 0, 4, 0);
            this.btnEvaluation.Name = "btnEvaluation";
            this.btnEvaluation.TabIndex = 3;
            this.btnEvaluation.Values.Text = "Evaluation";
            this.btnEvaluation.Click += new System.EventHandler(this.btnEvaluation_Click);
            this.btnHistory.ButtonStyle = ButtonStyle.Custom3;
            this.btnHistory.Dock = DockStyle.Fill;
            this.btnHistory.Margin = new Padding(4, 0, 0, 0);
            this.btnHistory.Name = "btnHistory";
            this.btnHistory.TabIndex = 4;
            this.btnHistory.Values.Text = "History";
            this.btnHistory.Click += new System.EventHandler(this.btnHistory_Click);
            // 
            // panelContent
            // 
            this.panelContent.Dock = DockStyle.Fill;
            this.panelContent.Margin = new Padding(0, 10, 0, 0);
            this.panelContent.Padding = new Padding(14);
            this.panelContent.PanelBackStyle = PaletteBackStyle.PanelAlternate;
            this.panelContent.Name = "panelContent";
            this.panelContent.TabIndex = 3;
            // 
            // tableActions
            // 
            this.tableActions.ColumnCount = 4;
            this.tableActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tableActions.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            this.tableActions.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            this.tableActions.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            this.tableActions.Controls.Add(this.lblActionHint, 0, 0);
            this.tableActions.Controls.Add(this.btnUpdateApplication, 1, 0);
            this.tableActions.Controls.Add(this.btnRequestRevision, 2, 0);
            this.tableActions.Controls.Add(this.btnCreateLoan, 3, 0);
            this.tableActions.Dock = DockStyle.Fill;
            this.tableActions.Margin = new Padding(0, 8, 0, 0);
            this.tableActions.Name = "tableActions";
            this.tableActions.RowCount = 1;
            this.tableActions.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tableActions.TabIndex = 4;
            this.lblActionHint.Anchor = AnchorStyles.Left;
            this.lblActionHint.LabelStyle = LabelStyle.Custom2;
            this.lblActionHint.Name = "lblActionHint";
            this.lblActionHint.TabIndex = 0;
            this.lblActionHint.Values.Text = "Actions depend on the application status and your role.";
            this.btnUpdateApplication.Anchor = AnchorStyles.Right;
            this.btnUpdateApplication.ButtonStyle = ButtonStyle.Alternate;
            this.btnUpdateApplication.Name = "btnUpdateApplication";
            this.btnUpdateApplication.Size = new Size(140, 38);
            this.btnUpdateApplication.TabIndex = 1;
            this.btnUpdateApplication.Values.Text = "Update Application";
            this.btnUpdateApplication.Click += new System.EventHandler(this.btnUpdateApplication_Click);
            this.btnRequestRevision.Anchor = AnchorStyles.Right;
            this.btnRequestRevision.ButtonStyle = ButtonStyle.Alternate;
            this.btnRequestRevision.Name = "btnRequestRevision";
            this.btnRequestRevision.Size = new Size(140, 38);
            this.btnRequestRevision.TabIndex = 2;
            this.btnRequestRevision.Values.Text = "Request Revision";
            this.btnRequestRevision.Visible = false;
            this.btnRequestRevision.Click += new System.EventHandler(this.btnRequestRevision_Click);
            this.btnCreateLoan.Anchor = AnchorStyles.Right;
            this.btnCreateLoan.Enabled = false;
            this.btnCreateLoan.ButtonStyle = ButtonStyle.Custom2;
            this.btnCreateLoan.Name = "btnCreateLoan";
            this.btnCreateLoan.Size = new Size(140, 38);
            this.btnCreateLoan.TabIndex = 3;
            this.btnCreateLoan.Values.Text = "Create Loan";
            this.btnCreateLoan.Click += new System.EventHandler(this.btnCreateLoan_Click);
            // 
            // checkSetTabs
            // 
            this.checkSetTabs.CheckButtons.Add(this.btnOverview);
            this.checkSetTabs.CheckButtons.Add(this.btnBorrower);
            this.checkSetTabs.CheckButtons.Add(this.btnDocuments);
            this.checkSetTabs.CheckButtons.Add(this.btnEvaluation);
            this.checkSetTabs.CheckButtons.Add(this.btnHistory);
            this.checkSetTabs.CheckedButton = this.btnOverview;
            // 
            // LoanApplicationDetailsForm
            // 
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1148, 749);
            this.Controls.Add(this.panelBackground);
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.FormBorderStyle = FormBorderStyle.None;
            this.Name = "LoanApplicationDetailsForm";
            this.Text = "Loan Application Details";
            ((ISupportInitialize)(this.panelBackground)).EndInit();
            this.panelBackground.ResumeLayout(false);
            this.tableMain.ResumeLayout(false);
            this.tableHeader.ResumeLayout(false);
            this.tableTabs.ResumeLayout(false);
            ((ISupportInitialize)(this.panelContent)).EndInit();
            this.tableActions.ResumeLayout(false);
            ((ISupportInitialize)(this.checkSetTabs)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private KryptonPanel panelBackground;
        private KryptonTableLayoutPanel tableMain;
        private KryptonButton btnBack;
        private KryptonTableLayoutPanel tableHeader;
        private KryptonLabel lblApplicationTitle;
        private KryptonLabel lblApplicationSubtitle;
        private KryptonLabel lblStatus;
        private KryptonTableLayoutPanel tableTabs;
        private KryptonCheckButton btnOverview;
        private KryptonCheckButton btnBorrower;
        private KryptonCheckButton btnDocuments;
        private KryptonCheckButton btnEvaluation;
        private KryptonCheckButton btnHistory;
        private KryptonPanel panelContent;
        private KryptonTableLayoutPanel tableActions;
        private KryptonLabel lblActionHint;
        private KryptonButton btnUpdateApplication;
        private KryptonButton btnRequestRevision;
        private KryptonButton btnCreateLoan;
        private KryptonCheckSet checkSetTabs;
    }
}

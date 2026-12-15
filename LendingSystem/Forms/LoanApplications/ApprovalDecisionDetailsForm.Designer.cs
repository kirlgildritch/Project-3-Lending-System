
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;
using LendingSystem.Controls;
using LendingSystem.Theme;

namespace LendingSystem.Forms
{
    partial class ApprovalDecisionDetailsForm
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
            this.panelBackground = new System.Windows.Forms.Panel();
            this.tableMain = new System.Windows.Forms.TableLayoutPanel();
            this.tableHeader = new System.Windows.Forms.TableLayoutPanel();
            this.btnBack = new Krypton.Toolkit.KryptonButton();
            this.lblDecisionId = new Krypton.Toolkit.KryptonLabel();
            this.lblApplicationDescription = new Krypton.Toolkit.KryptonLabel();
            this.lblDecisionStatus = new Krypton.Toolkit.KryptonLabel();
            this.tableSummary = new System.Windows.Forms.TableLayoutPanel();
            this.cardRequestedAmount = new Krypton.Toolkit.KryptonPanel();
            this.lblRequestedAmountTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblRequestedAmount = new Krypton.Toolkit.KryptonLabel();
            this.cardApprovedAmount = new Krypton.Toolkit.KryptonPanel();
            this.lblApprovedAmountTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblApprovedAmount = new Krypton.Toolkit.KryptonLabel();
            this.cardApprovalLevel = new Krypton.Toolkit.KryptonPanel();
            this.lblApprovalLevelTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblApprovalLevel = new Krypton.Toolkit.KryptonLabel();
            this.tableApplication = new System.Windows.Forms.TableLayoutPanel();
            this.lblApplicationTitle = new Krypton.Toolkit.KryptonLabel();
            this.btnViewFullApplication = new Krypton.Toolkit.KryptonButton();
            this.lblApplicationIdTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblApplicationId = new Krypton.Toolkit.KryptonLabel();
            this.lblBorrowerTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblBorrower = new Krypton.Toolkit.KryptonLabel();
            this.lblLoanProductTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblLoanProduct = new Krypton.Toolkit.KryptonLabel();
            this.lblLoanTermTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblLoanTerm = new Krypton.Toolkit.KryptonLabel();
            this.lblApplicationDateTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblApplicationDate = new Krypton.Toolkit.KryptonLabel();
            this.lblApplicationStatusTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblApplicationStatus = new Krypton.Toolkit.KryptonLabel();
            this.tableDecision = new System.Windows.Forms.TableLayoutPanel();
            this.lblDecisionTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblDecisionTypeTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblDecisionType = new Krypton.Toolkit.KryptonLabel();
            this.lblDecisionLevelTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblDecisionLevel = new Krypton.Toolkit.KryptonLabel();
            this.lblDecidedByTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblDecidedBy = new Krypton.Toolkit.KryptonLabel();
            this.lblDecisionDateTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblDecisionDate = new Krypton.Toolkit.KryptonLabel();
            this.lblRemarksTitle = new Krypton.Toolkit.KryptonLabel();
            this.txtRemarks = new LendingSystem.Controls.AppTextBox();
            this.tableConditions = new System.Windows.Forms.TableLayoutPanel();
            this.lblConditionsTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblConditionsDescription = new Krypton.Toolkit.KryptonLabel();
            this.dgvConditions = new Krypton.Toolkit.KryptonDataGridView();
            this.colCondition = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.colConditionStatus = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.colVerifiedBy = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.lblConditionCount = new Krypton.Toolkit.KryptonLabel();
            this.tableFooter = new System.Windows.Forms.TableLayoutPanel();
            this.lblReadOnlyNotice = new Krypton.Toolkit.KryptonLabel();
            this.btnClose = new Krypton.Toolkit.KryptonButton();
            this.panelBackground.SuspendLayout();
            this.tableMain.SuspendLayout();
            this.tableHeader.SuspendLayout();
            this.tableSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cardRequestedAmount)).BeginInit();
            this.cardRequestedAmount.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cardApprovedAmount)).BeginInit();
            this.cardApprovedAmount.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cardApprovalLevel)).BeginInit();
            this.cardApprovalLevel.SuspendLayout();
            this.tableApplication.SuspendLayout();
            this.tableDecision.SuspendLayout();
            this.tableConditions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvConditions)).BeginInit();
            this.tableFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelBackground
            // 
            this.panelBackground.AutoScroll = true;
            this.panelBackground.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(247)))), ((int)(((byte)(244)))));
            this.panelBackground.Controls.Add(this.tableMain);
            this.panelBackground.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBackground.Location = new System.Drawing.Point(0, 0);
            this.panelBackground.Name = "panelBackground";
            this.panelBackground.Padding = new System.Windows.Forms.Padding(24);
            this.panelBackground.Size = new System.Drawing.Size(1148, 749);
            this.panelBackground.TabIndex = 0;
            // 
            // tableMain
            // 
            this.tableMain.ColumnCount = 1;
            this.tableMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableMain.Controls.Add(this.tableHeader, 0, 0);
            this.tableMain.Controls.Add(this.tableSummary, 0, 1);
            this.tableMain.Controls.Add(this.tableApplication, 0, 2);
            this.tableMain.Controls.Add(this.tableDecision, 0, 3);
            this.tableMain.Controls.Add(this.tableConditions, 0, 4);
            this.tableMain.Controls.Add(this.tableFooter, 0, 5);
            this.tableMain.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableMain.Location = new System.Drawing.Point(24, 24);
            this.tableMain.Margin = new System.Windows.Forms.Padding(0);
            this.tableMain.Name = "tableMain";
            this.tableMain.RowCount = 6;
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 108F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 112F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 280F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 320F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 260F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.tableMain.Size = new System.Drawing.Size(1083, 1138);
            this.tableMain.TabIndex = 0;
            // 
            // tableHeader
            // 
            this.tableHeader.ColumnCount = 2;
            this.tableHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 70F));
            this.tableHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableHeader.Controls.Add(this.btnBack, 0, 0);
            this.tableHeader.Controls.Add(this.lblDecisionId, 0, 1);
            this.tableHeader.Controls.Add(this.lblApplicationDescription, 0, 2);
            this.tableHeader.Controls.Add(this.lblDecisionStatus, 1, 1);
            this.tableHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableHeader.Location = new System.Drawing.Point(0, 0);
            this.tableHeader.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.tableHeader.Name = "tableHeader";
            this.tableHeader.RowCount = 3;
            this.tableHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tableHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tableHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableHeader.Size = new System.Drawing.Size(1083, 100);
            this.tableHeader.TabIndex = 0;
            // 
            // btnBack
            // 
            this.btnBack.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.btnBack.ButtonStyle = Krypton.Toolkit.ButtonStyle.LowProfile;
            this.tableHeader.SetColumnSpan(this.btnBack, 2);
            this.btnBack.Location = new System.Drawing.Point(0, 3);
            this.btnBack.Margin = new System.Windows.Forms.Padding(0);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(190, 28);
            this.btnBack.TabIndex = 0;
            this.btnBack.Values.Text = "← Back to Loan Approvals";
            // 
            // lblDecisionId
            // 
            this.lblDecisionId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDecisionId.LabelStyle = Krypton.Toolkit.LabelStyle.TitlePanel;
            this.lblDecisionId.Location = new System.Drawing.Point(3, 37);
            this.lblDecisionId.Name = "lblDecisionId";
            this.lblDecisionId.Size = new System.Drawing.Size(752, 36);
            this.lblDecisionId.TabIndex = 1;
            this.lblDecisionId.Values.Text = "Approval Decision #—";
            // 
            // lblApplicationDescription
            // 
            this.lblApplicationDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblApplicationDescription.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblApplicationDescription.Location = new System.Drawing.Point(3, 79);
            this.lblApplicationDescription.Name = "lblApplicationDescription";
            this.lblApplicationDescription.Size = new System.Drawing.Size(752, 18);
            this.lblApplicationDescription.TabIndex = 2;
            this.lblApplicationDescription.Values.Text = "Application #— · Borrower name";
            // 
            // lblDecisionStatus
            // 
            this.lblDecisionStatus.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblDecisionStatus.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblDecisionStatus.Location = new System.Drawing.Point(960, 57);
            this.lblDecisionStatus.Name = "lblDecisionStatus";
            this.tableHeader.SetRowSpan(this.lblDecisionStatus, 2);
            this.lblDecisionStatus.Size = new System.Drawing.Size(120, 20);
            this.lblDecisionStatus.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(115)))), ((int)(((byte)(107)))));
            this.lblDecisionStatus.TabIndex = 3;
            this.lblDecisionStatus.Values.Text = "Decision not loaded";
            // 
            // tableSummary
            // 
            this.tableSummary.ColumnCount = 3;
            this.tableSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tableSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tableSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
            this.tableSummary.Controls.Add(this.cardRequestedAmount, 0, 0);
            this.tableSummary.Controls.Add(this.cardApprovedAmount, 1, 0);
            this.tableSummary.Controls.Add(this.cardApprovalLevel, 2, 0);
            this.tableSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableSummary.Location = new System.Drawing.Point(0, 108);
            this.tableSummary.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.tableSummary.Name = "tableSummary";
            this.tableSummary.RowCount = 1;
            this.tableSummary.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableSummary.Size = new System.Drawing.Size(1083, 100);
            this.tableSummary.TabIndex = 1;
            // 
            // cardRequestedAmount
            // 
            this.cardRequestedAmount.Controls.Add(this.lblRequestedAmountTitle);
            this.cardRequestedAmount.Controls.Add(this.lblRequestedAmount);
            this.cardRequestedAmount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardRequestedAmount.Location = new System.Drawing.Point(0, 0);
            this.cardRequestedAmount.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.cardRequestedAmount.Name = "cardRequestedAmount";
            this.cardRequestedAmount.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.cardRequestedAmount.Size = new System.Drawing.Size(352, 100);
            this.cardRequestedAmount.TabIndex = 0;
            // 
            // lblRequestedAmountTitle
            // 
            this.lblRequestedAmountTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblRequestedAmountTitle.Location = new System.Drawing.Point(16, 14);
            this.lblRequestedAmountTitle.Name = "lblRequestedAmountTitle";
            this.lblRequestedAmountTitle.Size = new System.Drawing.Size(114, 20);
            this.lblRequestedAmountTitle.TabIndex = 0;
            this.lblRequestedAmountTitle.Values.Text = "Requested amount";
            // 
            // lblRequestedAmount
            // 
            this.lblRequestedAmount.LabelStyle = Krypton.Toolkit.LabelStyle.BoldPanel;
            this.lblRequestedAmount.Location = new System.Drawing.Point(16, 40);
            this.lblRequestedAmount.Name = "lblRequestedAmount";
            this.lblRequestedAmount.Size = new System.Drawing.Size(23, 20);
            this.lblRequestedAmount.TabIndex = 1;
            this.lblRequestedAmount.Values.Text = "—";
            // 
            // cardApprovedAmount
            // 
            this.cardApprovedAmount.Controls.Add(this.lblApprovedAmountTitle);
            this.cardApprovedAmount.Controls.Add(this.lblApprovedAmount);
            this.cardApprovedAmount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardApprovedAmount.Location = new System.Drawing.Point(364, 0);
            this.cardApprovedAmount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.cardApprovedAmount.Name = "cardApprovedAmount";
            this.cardApprovedAmount.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.cardApprovedAmount.Size = new System.Drawing.Size(352, 100);
            this.cardApprovedAmount.TabIndex = 1;
            // 
            // lblApprovedAmountTitle
            // 
            this.lblApprovedAmountTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblApprovedAmountTitle.Location = new System.Drawing.Point(16, 14);
            this.lblApprovedAmountTitle.Name = "lblApprovedAmountTitle";
            this.lblApprovedAmountTitle.Size = new System.Drawing.Size(110, 20);
            this.lblApprovedAmountTitle.TabIndex = 0;
            this.lblApprovedAmountTitle.Values.Text = "Approved amount";
            // 
            // lblApprovedAmount
            // 
            this.lblApprovedAmount.LabelStyle = Krypton.Toolkit.LabelStyle.BoldPanel;
            this.lblApprovedAmount.Location = new System.Drawing.Point(16, 40);
            this.lblApprovedAmount.Name = "lblApprovedAmount";
            this.lblApprovedAmount.Size = new System.Drawing.Size(23, 20);
            this.lblApprovedAmount.TabIndex = 1;
            this.lblApprovedAmount.Values.Text = "—";
            // 
            // cardApprovalLevel
            // 
            this.cardApprovalLevel.Controls.Add(this.lblApprovalLevelTitle);
            this.cardApprovalLevel.Controls.Add(this.lblApprovalLevel);
            this.cardApprovalLevel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardApprovalLevel.Location = new System.Drawing.Point(728, 0);
            this.cardApprovalLevel.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.cardApprovalLevel.Name = "cardApprovalLevel";
            this.cardApprovalLevel.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.cardApprovalLevel.Size = new System.Drawing.Size(355, 100);
            this.cardApprovalLevel.TabIndex = 2;
            // 
            // lblApprovalLevelTitle
            // 
            this.lblApprovalLevelTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblApprovalLevelTitle.Location = new System.Drawing.Point(16, 14);
            this.lblApprovalLevelTitle.Name = "lblApprovalLevelTitle";
            this.lblApprovalLevelTitle.Size = new System.Drawing.Size(88, 20);
            this.lblApprovalLevelTitle.TabIndex = 0;
            this.lblApprovalLevelTitle.Values.Text = "Approval level";
            // 
            // lblApprovalLevel
            // 
            this.lblApprovalLevel.LabelStyle = Krypton.Toolkit.LabelStyle.BoldPanel;
            this.lblApprovalLevel.Location = new System.Drawing.Point(16, 40);
            this.lblApprovalLevel.Name = "lblApprovalLevel";
            this.lblApprovalLevel.Size = new System.Drawing.Size(23, 20);
            this.lblApprovalLevel.TabIndex = 1;
            this.lblApprovalLevel.Values.Text = "—";
            // 
            // tableApplication
            // 
            this.tableApplication.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.tableApplication.ColumnCount = 2;
            this.tableApplication.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableApplication.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableApplication.Controls.Add(this.lblApplicationTitle, 0, 0);
            this.tableApplication.Controls.Add(this.btnViewFullApplication, 1, 0);
            this.tableApplication.Controls.Add(this.lblApplicationIdTitle, 0, 1);
            this.tableApplication.Controls.Add(this.lblApplicationId, 0, 2);
            this.tableApplication.Controls.Add(this.lblBorrowerTitle, 1, 1);
            this.tableApplication.Controls.Add(this.lblBorrower, 1, 2);
            this.tableApplication.Controls.Add(this.lblLoanProductTitle, 0, 3);
            this.tableApplication.Controls.Add(this.lblLoanProduct, 0, 4);
            this.tableApplication.Controls.Add(this.lblLoanTermTitle, 1, 3);
            this.tableApplication.Controls.Add(this.lblLoanTerm, 1, 4);
            this.tableApplication.Controls.Add(this.lblApplicationDateTitle, 0, 5);
            this.tableApplication.Controls.Add(this.lblApplicationDate, 0, 6);
            this.tableApplication.Controls.Add(this.lblApplicationStatusTitle, 1, 5);
            this.tableApplication.Controls.Add(this.lblApplicationStatus, 1, 6);
            this.tableApplication.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableApplication.Location = new System.Drawing.Point(0, 220);
            this.tableApplication.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.tableApplication.Name = "tableApplication";
            this.tableApplication.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.tableApplication.RowCount = 7;
            this.tableApplication.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tableApplication.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableApplication.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tableApplication.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableApplication.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tableApplication.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableApplication.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableApplication.Size = new System.Drawing.Size(1083, 268);
            this.tableApplication.TabIndex = 2;
            // 
            // lblApplicationTitle
            // 
            this.lblApplicationTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblApplicationTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblApplicationTitle.Location = new System.Drawing.Point(19, 15);
            this.lblApplicationTitle.Name = "lblApplicationTitle";
            this.lblApplicationTitle.Size = new System.Drawing.Size(519, 38);
            this.lblApplicationTitle.TabIndex = 0;
            this.lblApplicationTitle.Values.Text = "Application information";
            // 
            // btnViewFullApplication
            // 
            this.btnViewFullApplication.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnViewFullApplication.ButtonStyle = Krypton.Toolkit.ButtonStyle.Alternate;
            this.btnViewFullApplication.Enabled = false;
            this.btnViewFullApplication.Location = new System.Drawing.Point(874, 16);
            this.btnViewFullApplication.Name = "btnViewFullApplication";
            this.btnViewFullApplication.Size = new System.Drawing.Size(190, 36);
            this.btnViewFullApplication.TabIndex = 1;
            this.btnViewFullApplication.Values.Text = "View Full Application";
            // 
            // lblApplicationIdTitle
            // 
            this.lblApplicationIdTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblApplicationIdTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblApplicationIdTitle.Location = new System.Drawing.Point(19, 59);
            this.lblApplicationIdTitle.Name = "lblApplicationIdTitle";
            this.lblApplicationIdTitle.Size = new System.Drawing.Size(519, 18);
            this.lblApplicationIdTitle.TabIndex = 2;
            this.lblApplicationIdTitle.Values.Text = "Application ID";
            // 
            // lblApplicationId
            // 
            this.lblApplicationId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblApplicationId.Location = new System.Drawing.Point(19, 83);
            this.lblApplicationId.Name = "lblApplicationId";
            this.lblApplicationId.Size = new System.Drawing.Size(519, 30);
            this.lblApplicationId.TabIndex = 3;
            this.lblApplicationId.Values.Text = "—";
            // 
            // lblBorrowerTitle
            // 
            this.lblBorrowerTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBorrowerTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblBorrowerTitle.Location = new System.Drawing.Point(544, 59);
            this.lblBorrowerTitle.Name = "lblBorrowerTitle";
            this.lblBorrowerTitle.Size = new System.Drawing.Size(520, 18);
            this.lblBorrowerTitle.TabIndex = 4;
            this.lblBorrowerTitle.Values.Text = "Borrower";
            // 
            // lblBorrower
            // 
            this.lblBorrower.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBorrower.Location = new System.Drawing.Point(544, 83);
            this.lblBorrower.Name = "lblBorrower";
            this.lblBorrower.Size = new System.Drawing.Size(520, 30);
            this.lblBorrower.TabIndex = 5;
            this.lblBorrower.Values.Text = "—";
            // 
            // lblLoanProductTitle
            // 
            this.lblLoanProductTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLoanProductTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblLoanProductTitle.Location = new System.Drawing.Point(19, 119);
            this.lblLoanProductTitle.Name = "lblLoanProductTitle";
            this.lblLoanProductTitle.Size = new System.Drawing.Size(519, 18);
            this.lblLoanProductTitle.TabIndex = 6;
            this.lblLoanProductTitle.Values.Text = "Loan product";
            // 
            // lblLoanProduct
            // 
            this.lblLoanProduct.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLoanProduct.Location = new System.Drawing.Point(19, 143);
            this.lblLoanProduct.Name = "lblLoanProduct";
            this.lblLoanProduct.Size = new System.Drawing.Size(519, 30);
            this.lblLoanProduct.TabIndex = 7;
            this.lblLoanProduct.Values.Text = "—";
            // 
            // lblLoanTermTitle
            // 
            this.lblLoanTermTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLoanTermTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblLoanTermTitle.Location = new System.Drawing.Point(544, 119);
            this.lblLoanTermTitle.Name = "lblLoanTermTitle";
            this.lblLoanTermTitle.Size = new System.Drawing.Size(520, 18);
            this.lblLoanTermTitle.TabIndex = 8;
            this.lblLoanTermTitle.Values.Text = "Loan term";
            // 
            // lblLoanTerm
            // 
            this.lblLoanTerm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLoanTerm.Location = new System.Drawing.Point(544, 143);
            this.lblLoanTerm.Name = "lblLoanTerm";
            this.lblLoanTerm.Size = new System.Drawing.Size(520, 30);
            this.lblLoanTerm.TabIndex = 9;
            this.lblLoanTerm.Values.Text = "—";
            // 
            // lblApplicationDateTitle
            // 
            this.lblApplicationDateTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblApplicationDateTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblApplicationDateTitle.Location = new System.Drawing.Point(19, 179);
            this.lblApplicationDateTitle.Name = "lblApplicationDateTitle";
            this.lblApplicationDateTitle.Size = new System.Drawing.Size(519, 18);
            this.lblApplicationDateTitle.TabIndex = 10;
            this.lblApplicationDateTitle.Values.Text = "Application date";
            // 
            // lblApplicationDate
            // 
            this.lblApplicationDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblApplicationDate.Location = new System.Drawing.Point(19, 203);
            this.lblApplicationDate.Name = "lblApplicationDate";
            this.lblApplicationDate.Size = new System.Drawing.Size(519, 50);
            this.lblApplicationDate.TabIndex = 11;
            this.lblApplicationDate.Values.Text = "—";
            // 
            // lblApplicationStatusTitle
            // 
            this.lblApplicationStatusTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblApplicationStatusTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblApplicationStatusTitle.Location = new System.Drawing.Point(544, 179);
            this.lblApplicationStatusTitle.Name = "lblApplicationStatusTitle";
            this.lblApplicationStatusTitle.Size = new System.Drawing.Size(520, 18);
            this.lblApplicationStatusTitle.TabIndex = 12;
            this.lblApplicationStatusTitle.Values.Text = "Current application status";
            // 
            // lblApplicationStatus
            // 
            this.lblApplicationStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblApplicationStatus.Location = new System.Drawing.Point(544, 203);
            this.lblApplicationStatus.Name = "lblApplicationStatus";
            this.lblApplicationStatus.Size = new System.Drawing.Size(520, 50);
            this.lblApplicationStatus.TabIndex = 13;
            this.lblApplicationStatus.Values.Text = "—";
            // 
            // tableDecision
            // 
            this.tableDecision.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.tableDecision.ColumnCount = 2;
            this.tableDecision.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableDecision.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableDecision.Controls.Add(this.lblDecisionTitle, 0, 0);
            this.tableDecision.Controls.Add(this.lblDecisionTypeTitle, 0, 1);
            this.tableDecision.Controls.Add(this.lblDecisionType, 0, 2);
            this.tableDecision.Controls.Add(this.lblDecisionLevelTitle, 1, 1);
            this.tableDecision.Controls.Add(this.lblDecisionLevel, 1, 2);
            this.tableDecision.Controls.Add(this.lblDecidedByTitle, 0, 3);
            this.tableDecision.Controls.Add(this.lblDecidedBy, 0, 4);
            this.tableDecision.Controls.Add(this.lblDecisionDateTitle, 1, 3);
            this.tableDecision.Controls.Add(this.lblDecisionDate, 1, 4);
            this.tableDecision.Controls.Add(this.lblRemarksTitle, 0, 5);
            this.tableDecision.Controls.Add(this.txtRemarks, 0, 6);
            this.tableDecision.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableDecision.Location = new System.Drawing.Point(0, 500);
            this.tableDecision.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.tableDecision.Name = "tableDecision";
            this.tableDecision.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.tableDecision.RowCount = 7;
            this.tableDecision.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tableDecision.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableDecision.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tableDecision.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableDecision.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tableDecision.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableDecision.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableDecision.Size = new System.Drawing.Size(1083, 308);
            this.tableDecision.TabIndex = 3;
            // 
            // lblDecisionTitle
            // 
            this.tableDecision.SetColumnSpan(this.lblDecisionTitle, 2);
            this.lblDecisionTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDecisionTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblDecisionTitle.Location = new System.Drawing.Point(19, 15);
            this.lblDecisionTitle.Name = "lblDecisionTitle";
            this.lblDecisionTitle.Size = new System.Drawing.Size(1045, 30);
            this.lblDecisionTitle.TabIndex = 0;
            this.lblDecisionTitle.Values.Text = "Decision information";
            // 
            // lblDecisionTypeTitle
            // 
            this.lblDecisionTypeTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDecisionTypeTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblDecisionTypeTitle.Location = new System.Drawing.Point(19, 51);
            this.lblDecisionTypeTitle.Name = "lblDecisionTypeTitle";
            this.lblDecisionTypeTitle.Size = new System.Drawing.Size(519, 18);
            this.lblDecisionTypeTitle.TabIndex = 1;
            this.lblDecisionTypeTitle.Values.Text = "Decision";
            // 
            // lblDecisionType
            // 
            this.lblDecisionType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDecisionType.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblDecisionType.Location = new System.Drawing.Point(19, 75);
            this.lblDecisionType.Name = "lblDecisionType";
            this.lblDecisionType.Size = new System.Drawing.Size(519, 30);
            this.lblDecisionType.TabIndex = 2;
            this.lblDecisionType.Values.Text = "—";
            // 
            // lblDecisionLevelTitle
            // 
            this.lblDecisionLevelTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDecisionLevelTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblDecisionLevelTitle.Location = new System.Drawing.Point(544, 51);
            this.lblDecisionLevelTitle.Name = "lblDecisionLevelTitle";
            this.lblDecisionLevelTitle.Size = new System.Drawing.Size(520, 18);
            this.lblDecisionLevelTitle.TabIndex = 3;
            this.lblDecisionLevelTitle.Values.Text = "Approval level";
            // 
            // lblDecisionLevel
            // 
            this.lblDecisionLevel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDecisionLevel.Location = new System.Drawing.Point(544, 75);
            this.lblDecisionLevel.Name = "lblDecisionLevel";
            this.lblDecisionLevel.Size = new System.Drawing.Size(520, 30);
            this.lblDecisionLevel.TabIndex = 4;
            this.lblDecisionLevel.Values.Text = "—";
            // 
            // lblDecidedByTitle
            // 
            this.lblDecidedByTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDecidedByTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblDecidedByTitle.Location = new System.Drawing.Point(19, 111);
            this.lblDecidedByTitle.Name = "lblDecidedByTitle";
            this.lblDecidedByTitle.Size = new System.Drawing.Size(519, 18);
            this.lblDecidedByTitle.TabIndex = 5;
            this.lblDecidedByTitle.Values.Text = "Decision made by";
            // 
            // lblDecidedBy
            // 
            this.lblDecidedBy.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDecidedBy.Location = new System.Drawing.Point(19, 135);
            this.lblDecidedBy.Name = "lblDecidedBy";
            this.lblDecidedBy.Size = new System.Drawing.Size(519, 30);
            this.lblDecidedBy.TabIndex = 6;
            this.lblDecidedBy.Values.Text = "—";
            // 
            // lblDecisionDateTitle
            // 
            this.lblDecisionDateTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDecisionDateTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblDecisionDateTitle.Location = new System.Drawing.Point(544, 111);
            this.lblDecisionDateTitle.Name = "lblDecisionDateTitle";
            this.lblDecisionDateTitle.Size = new System.Drawing.Size(520, 18);
            this.lblDecisionDateTitle.TabIndex = 7;
            this.lblDecisionDateTitle.Values.Text = "Decision date";
            // 
            // lblDecisionDate
            // 
            this.lblDecisionDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDecisionDate.Location = new System.Drawing.Point(544, 135);
            this.lblDecisionDate.Name = "lblDecisionDate";
            this.lblDecisionDate.Size = new System.Drawing.Size(520, 30);
            this.lblDecisionDate.TabIndex = 8;
            this.lblDecisionDate.Values.Text = "—";
            // 
            // lblRemarksTitle
            // 
            this.tableDecision.SetColumnSpan(this.lblRemarksTitle, 2);
            this.lblRemarksTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRemarksTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblRemarksTitle.Location = new System.Drawing.Point(19, 171);
            this.lblRemarksTitle.Name = "lblRemarksTitle";
            this.lblRemarksTitle.Size = new System.Drawing.Size(1045, 26);
            this.lblRemarksTitle.TabIndex = 9;
            this.lblRemarksTitle.Values.Text = "Decision remarks";
            // 
            // txtRemarks
            // 
            this.tableDecision.SetColumnSpan(this.txtRemarks, 2);
            this.txtRemarks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtRemarks.InputControlStyle = Krypton.Toolkit.InputControlStyle.Custom1;
            this.txtRemarks.Location = new System.Drawing.Point(19, 203);
            this.txtRemarks.Multiline = true;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.ReadOnly = true;
            this.txtRemarks.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRemarks.Size = new System.Drawing.Size(1045, 90);
            this.txtRemarks.TabIndex = 10;
            this.txtRemarks.TabStop = false;
            this.txtRemarks.Text = "Decision remarks not loaded.";
            // 
            // tableConditions
            // 
            this.tableConditions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.tableConditions.ColumnCount = 1;
            this.tableConditions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableConditions.Controls.Add(this.lblConditionsTitle, 0, 0);
            this.tableConditions.Controls.Add(this.lblConditionsDescription, 0, 1);
            this.tableConditions.Controls.Add(this.dgvConditions, 0, 2);
            this.tableConditions.Controls.Add(this.lblConditionCount, 0, 3);
            this.tableConditions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableConditions.Location = new System.Drawing.Point(0, 820);
            this.tableConditions.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.tableConditions.Name = "tableConditions";
            this.tableConditions.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.tableConditions.RowCount = 4;
            this.tableConditions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tableConditions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableConditions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableConditions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableConditions.Size = new System.Drawing.Size(1083, 248);
            this.tableConditions.TabIndex = 4;
            // 
            // lblConditionsTitle
            // 
            this.lblConditionsTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblConditionsTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblConditionsTitle.Location = new System.Drawing.Point(19, 15);
            this.lblConditionsTitle.Name = "lblConditionsTitle";
            this.lblConditionsTitle.Size = new System.Drawing.Size(1045, 30);
            this.lblConditionsTitle.TabIndex = 0;
            this.lblConditionsTitle.Values.Text = "Related approval conditions";
            // 
            // lblConditionsDescription
            // 
            this.lblConditionsDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblConditionsDescription.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblConditionsDescription.Location = new System.Drawing.Point(19, 51);
            this.lblConditionsDescription.Name = "lblConditionsDescription";
            this.lblConditionsDescription.Size = new System.Drawing.Size(1045, 22);
            this.lblConditionsDescription.TabIndex = 1;
            this.lblConditionsDescription.Values.Text = "Current recorded status of related conditions.";
            // 
            // dgvConditions
            // 
            this.dgvConditions.AllowUserToAddRows = false;
            this.dgvConditions.AllowUserToDeleteRows = false;
            this.dgvConditions.AllowUserToResizeColumns = false;
            this.dgvConditions.AllowUserToResizeRows = false;
            this.dgvConditions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvConditions.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvConditions.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvConditions.ColumnHeadersHeight = 36;
            this.dgvConditions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvConditions.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCondition,
            this.colConditionStatus,
            this.colVerifiedBy});
            this.dgvConditions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvConditions.Location = new System.Drawing.Point(19, 84);
            this.dgvConditions.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this.dgvConditions.MultiSelect = false;
            this.dgvConditions.Name = "dgvConditions";
            this.dgvConditions.ReadOnly = true;
            this.dgvConditions.RowHeadersVisible = false;
            this.dgvConditions.RowTemplate.Height = 36;
            this.dgvConditions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvConditions.Size = new System.Drawing.Size(1045, 121);
            this.dgvConditions.TabIndex = 2;
            // 
            // colCondition
            // 
            this.colCondition.DefaultCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.colCondition.FillWeight = 60F;
            this.colCondition.HeaderText = "Condition";
            this.colCondition.MinimumWidth = 220;
            this.colCondition.Name = "colCondition";
            this.colCondition.ReadOnly = true;
            this.colCondition.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colCondition.Width = 486;
            // 
            // colConditionStatus
            // 
            this.colConditionStatus.FillWeight = 20F;
            this.colConditionStatus.HeaderText = "Status";
            this.colConditionStatus.MinimumWidth = 100;
            this.colConditionStatus.Name = "colConditionStatus";
            this.colConditionStatus.ReadOnly = true;
            this.colConditionStatus.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colConditionStatus.Width = 279;
            // 
            // colVerifiedBy
            // 
            this.colVerifiedBy.DefaultCellStyle.NullValue = "—";
            this.colVerifiedBy.FillWeight = 20F;
            this.colVerifiedBy.HeaderText = "Satisfied at";
            this.colVerifiedBy.MinimumWidth = 110;
            this.colVerifiedBy.Name = "colVerifiedBy";
            this.colVerifiedBy.ReadOnly = true;
            this.colVerifiedBy.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colVerifiedBy.Width = 279;
            // 
            // lblConditionCount
            // 
            this.lblConditionCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblConditionCount.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblConditionCount.Location = new System.Drawing.Point(19, 211);
            this.lblConditionCount.Name = "lblConditionCount";
            this.lblConditionCount.Size = new System.Drawing.Size(1045, 22);
            this.lblConditionCount.TabIndex = 3;
            this.lblConditionCount.Values.Text = "Conditions not loaded.";
            // 
            // tableFooter
            // 
            this.tableFooter.ColumnCount = 2;
            this.tableFooter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableFooter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 190F));
            this.tableFooter.Controls.Add(this.lblReadOnlyNotice, 0, 0);
            this.tableFooter.Controls.Add(this.btnClose, 1, 0);
            this.tableFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableFooter.Location = new System.Drawing.Point(0, 1080);
            this.tableFooter.Margin = new System.Windows.Forms.Padding(0);
            this.tableFooter.Name = "tableFooter";
            this.tableFooter.RowCount = 1;
            this.tableFooter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableFooter.Size = new System.Drawing.Size(1083, 58);
            this.tableFooter.TabIndex = 5;
            // 
            // lblReadOnlyNotice
            // 
            this.lblReadOnlyNotice.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblReadOnlyNotice.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblReadOnlyNotice.Location = new System.Drawing.Point(3, 19);
            this.lblReadOnlyNotice.Name = "lblReadOnlyNotice";
            this.lblReadOnlyNotice.Size = new System.Drawing.Size(245, 20);
            this.lblReadOnlyNotice.TabIndex = 0;
            this.lblReadOnlyNotice.Values.Text = "Historical approval decisions are read-only.";
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.ButtonStyle = Krypton.Toolkit.ButtonStyle.Alternate;
            this.btnClose.Location = new System.Drawing.Point(896, 10);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(184, 38);
            this.btnClose.TabIndex = 3;
            this.btnClose.Values.Text = "Back to Approvals";
            // 
            // ApprovalDecisionDetailsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(247)))), ((int)(((byte)(244)))));
            this.ClientSize = new System.Drawing.Size(1148, 749);
            this.Controls.Add(this.panelBackground);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "ApprovalDecisionDetailsForm";
            this.Text = "Approval Decision Details";
            this.panelBackground.ResumeLayout(false);
            this.tableMain.ResumeLayout(false);
            this.tableHeader.ResumeLayout(false);
            this.tableHeader.PerformLayout();
            this.tableSummary.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.cardRequestedAmount)).EndInit();
            this.cardRequestedAmount.ResumeLayout(false);
            this.cardRequestedAmount.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cardApprovedAmount)).EndInit();
            this.cardApprovedAmount.ResumeLayout(false);
            this.cardApprovedAmount.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cardApprovalLevel)).EndInit();
            this.cardApprovalLevel.ResumeLayout(false);
            this.cardApprovalLevel.PerformLayout();
            this.tableApplication.ResumeLayout(false);
            this.tableApplication.PerformLayout();
            this.tableDecision.ResumeLayout(false);
            this.tableDecision.PerformLayout();
            this.tableConditions.ResumeLayout(false);
            this.tableConditions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvConditions)).EndInit();
            this.tableFooter.ResumeLayout(false);
            this.tableFooter.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Panel panelBackground;
        private TableLayoutPanel tableMain;

        // Header
        private TableLayoutPanel tableHeader;

        private KryptonButton btnBack;
        private KryptonLabel lblDecisionId;
        private KryptonLabel lblApplicationDescription;
        private KryptonLabel lblDecisionStatus;

        // Summary cards
        private TableLayoutPanel tableSummary;

        private KryptonPanel cardRequestedAmount;
        private KryptonPanel cardApprovedAmount;
        private KryptonPanel cardApprovalLevel;

        private KryptonLabel lblRequestedAmountTitle;
        private KryptonLabel lblApprovedAmountTitle;
        private KryptonLabel lblApprovalLevelTitle;

        private KryptonLabel lblRequestedAmount;
        private KryptonLabel lblApprovedAmount;
        private KryptonLabel lblApprovalLevel;

        // Application information
        private TableLayoutPanel tableApplication;

        private KryptonLabel lblApplicationTitle;
        private KryptonButton btnViewFullApplication;

        private KryptonLabel lblApplicationIdTitle;
        private KryptonLabel lblBorrowerTitle;
        private KryptonLabel lblLoanProductTitle;
        private KryptonLabel lblLoanTermTitle;
        private KryptonLabel lblApplicationDateTitle;
        private KryptonLabel lblApplicationStatusTitle;

        private KryptonLabel lblApplicationId;
        private KryptonLabel lblBorrower;
        private KryptonLabel lblLoanProduct;
        private KryptonLabel lblLoanTerm;
        private KryptonLabel lblApplicationDate;
        private KryptonLabel lblApplicationStatus;

        // Decision information
        private TableLayoutPanel tableDecision;

        private KryptonLabel lblDecisionTitle;

        private KryptonLabel lblDecisionTypeTitle;
        private KryptonLabel lblDecisionLevelTitle;
        private KryptonLabel lblDecidedByTitle;
        private KryptonLabel lblDecisionDateTitle;

        private KryptonLabel lblDecisionType;
        private KryptonLabel lblDecisionLevel;
        private KryptonLabel lblDecidedBy;
        private KryptonLabel lblDecisionDate;

        private KryptonLabel lblRemarksTitle;
        private AppTextBox txtRemarks;

        // Related approval conditions
        private TableLayoutPanel tableConditions;

        private KryptonLabel lblConditionsTitle;
        private KryptonLabel lblConditionsDescription;

        private KryptonDataGridView dgvConditions;

        private KryptonDataGridViewTextBoxColumn colCondition;
        private KryptonDataGridViewTextBoxColumn colConditionStatus;
        private KryptonDataGridViewTextBoxColumn colVerifiedBy;

        private KryptonLabel lblConditionCount;

        // Footer
        private TableLayoutPanel tableFooter;

        private KryptonLabel lblReadOnlyNotice;
        private KryptonButton btnClose;
    }
}

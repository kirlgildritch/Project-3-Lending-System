
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;
using LendingSystem.Controls;
using LendingSystem.Theme;

namespace LendingSystem.Forms
{
    partial class NewManagementApprovalConditionForm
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
            this.lblApplicationId = new Krypton.Toolkit.KryptonLabel();
            this.lblApplicationDescription = new Krypton.Toolkit.KryptonLabel();
            this.lblApplicationStatus = new Krypton.Toolkit.KryptonLabel();
            this.tableSummary = new System.Windows.Forms.TableLayoutPanel();
            this.cardTotalConditions = new Krypton.Toolkit.KryptonPanel();
            this.lblTotalConditionsTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblTotalConditions = new Krypton.Toolkit.KryptonLabel();
            this.cardSatisfiedConditions = new Krypton.Toolkit.KryptonPanel();
            this.lblSatisfiedConditionsTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblSatisfiedConditions = new Krypton.Toolkit.KryptonLabel();
            this.cardOutstandingConditions = new Krypton.Toolkit.KryptonPanel();
            this.lblOutstandingConditionsTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblOutstandingConditions = new Krypton.Toolkit.KryptonLabel();
            this.tableInformation = new System.Windows.Forms.TableLayoutPanel();
            this.lblInformationTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblRequestedAmountTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblRequestedAmount = new Krypton.Toolkit.KryptonLabel();
            this.lblApprovedAmountTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblApprovedAmount = new Krypton.Toolkit.KryptonLabel();
            this.lblDecisionDateTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblDecisionDate = new Krypton.Toolkit.KryptonLabel();
            this.lblApprovedByTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblApprovedBy = new Krypton.Toolkit.KryptonLabel();
            this.tableConditions = new System.Windows.Forms.TableLayoutPanel();
            this.tableConditionsHeader = new System.Windows.Forms.TableLayoutPanel();
            this.lblConditionsTitle = new Krypton.Toolkit.KryptonLabel();
            this.btnRefresh = new Krypton.Toolkit.KryptonButton();
            this.lblConditionsProgress = new Krypton.Toolkit.KryptonLabel();
            this.progressConditions = new System.Windows.Forms.ProgressBar();
            this.dgvConditions = new Krypton.Toolkit.KryptonDataGridView();
            this.colCondition = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.colConditionStatus = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.colVerifiedBy = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.lblSelectedConditionTitle = new Krypton.Toolkit.KryptonLabel();
            this.txtSelectedCondition = new LendingSystem.Controls.AppTextBox();
            this.btnMarkSatisfied = new Krypton.Toolkit.KryptonButton();
            this.tableVerification = new System.Windows.Forms.TableLayoutPanel();
            this.lblVerificationTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblVerificationResult = new Krypton.Toolkit.KryptonLabel();
            this.lblVerificationDescription = new Krypton.Toolkit.KryptonLabel();
            this.lblFinalRemarks = new Krypton.Toolkit.KryptonLabel();
            this.txtFinalRemarks = new LendingSystem.Controls.AppTextBox();
            this.tableActions = new System.Windows.Forms.TableLayoutPanel();
            this.btnCancel = new Krypton.Toolkit.KryptonButton();
            this.btnFinalizeConditional = new Krypton.Toolkit.KryptonButton();
            this.panelBackground.SuspendLayout();
            this.tableMain.SuspendLayout();
            this.tableHeader.SuspendLayout();
            this.tableSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cardTotalConditions)).BeginInit();
            this.cardTotalConditions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cardSatisfiedConditions)).BeginInit();
            this.cardSatisfiedConditions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cardOutstandingConditions)).BeginInit();
            this.cardOutstandingConditions.SuspendLayout();
            this.tableInformation.SuspendLayout();
            this.tableConditions.SuspendLayout();
            this.tableConditionsHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvConditions)).BeginInit();
            this.tableVerification.SuspendLayout();
            this.tableActions.SuspendLayout();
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
            this.tableMain.Controls.Add(this.tableInformation, 0, 2);
            this.tableMain.Controls.Add(this.tableConditions, 0, 3);
            this.tableMain.Controls.Add(this.tableVerification, 0, 4);
            this.tableMain.Controls.Add(this.tableActions, 0, 5);
            this.tableMain.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableMain.Location = new System.Drawing.Point(24, 24);
            this.tableMain.Margin = new System.Windows.Forms.Padding(0);
            this.tableMain.Name = "tableMain";
            this.tableMain.RowCount = 6;
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 108F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 112F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 210F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 440F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 210F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.tableMain.Size = new System.Drawing.Size(1083, 1138);
            this.tableMain.TabIndex = 0;
            // 
            // tableHeader
            // 
            this.tableHeader.ColumnCount = 2;
            this.tableHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 65F));
            this.tableHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tableHeader.Controls.Add(this.btnBack, 0, 0);
            this.tableHeader.Controls.Add(this.lblApplicationId, 0, 1);
            this.tableHeader.Controls.Add(this.lblApplicationDescription, 0, 2);
            this.tableHeader.Controls.Add(this.lblApplicationStatus, 1, 1);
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
            // lblApplicationId
            // 
            this.lblApplicationId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblApplicationId.LabelStyle = Krypton.Toolkit.LabelStyle.TitlePanel;
            this.lblApplicationId.Location = new System.Drawing.Point(3, 37);
            this.lblApplicationId.Name = "lblApplicationId";
            this.lblApplicationId.Size = new System.Drawing.Size(697, 36);
            this.lblApplicationId.TabIndex = 1;
            this.lblApplicationId.Values.Text = "Application #—";
            // 
            // lblApplicationDescription
            // 
            this.lblApplicationDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblApplicationDescription.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblApplicationDescription.Location = new System.Drawing.Point(3, 79);
            this.lblApplicationDescription.Name = "lblApplicationDescription";
            this.lblApplicationDescription.Size = new System.Drawing.Size(697, 18);
            this.lblApplicationDescription.TabIndex = 2;
            this.lblApplicationDescription.Values.Text = "Borrower · Loan product";
            // 
            // lblApplicationStatus
            // 
            this.lblApplicationStatus.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblApplicationStatus.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblApplicationStatus.Location = new System.Drawing.Point(973, 57);
            this.lblApplicationStatus.Name = "lblApplicationStatus";
            this.tableHeader.SetRowSpan(this.lblApplicationStatus, 2);
            this.lblApplicationStatus.Size = new System.Drawing.Size(107, 20);
            this.lblApplicationStatus.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(115)))), ((int)(((byte)(107)))));
            this.lblApplicationStatus.TabIndex = 3;
            this.lblApplicationStatus.Values.Text = "Status not loaded";
            // 
            // tableSummary
            // 
            this.tableSummary.ColumnCount = 3;
            this.tableSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tableSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tableSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
            this.tableSummary.Controls.Add(this.cardTotalConditions, 0, 0);
            this.tableSummary.Controls.Add(this.cardSatisfiedConditions, 1, 0);
            this.tableSummary.Controls.Add(this.cardOutstandingConditions, 2, 0);
            this.tableSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableSummary.Location = new System.Drawing.Point(0, 108);
            this.tableSummary.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.tableSummary.Name = "tableSummary";
            this.tableSummary.RowCount = 1;
            this.tableSummary.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableSummary.Size = new System.Drawing.Size(1083, 100);
            this.tableSummary.TabIndex = 1;
            // 
            // cardTotalConditions
            // 
            this.cardTotalConditions.Controls.Add(this.lblTotalConditionsTitle);
            this.cardTotalConditions.Controls.Add(this.lblTotalConditions);
            this.cardTotalConditions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardTotalConditions.Location = new System.Drawing.Point(0, 0);
            this.cardTotalConditions.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.cardTotalConditions.Name = "cardTotalConditions";
            this.cardTotalConditions.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.cardTotalConditions.Size = new System.Drawing.Size(352, 100);
            this.cardTotalConditions.TabIndex = 0;
            // 
            // lblTotalConditionsTitle
            // 
            this.lblTotalConditionsTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblTotalConditionsTitle.Location = new System.Drawing.Point(16, 14);
            this.lblTotalConditionsTitle.Name = "lblTotalConditionsTitle";
            this.lblTotalConditionsTitle.Size = new System.Drawing.Size(98, 20);
            this.lblTotalConditionsTitle.TabIndex = 0;
            this.lblTotalConditionsTitle.Values.Text = "Total conditions";
            // 
            // lblTotalConditions
            // 
            this.lblTotalConditions.LabelStyle = Krypton.Toolkit.LabelStyle.BoldPanel;
            this.lblTotalConditions.Location = new System.Drawing.Point(16, 40);
            this.lblTotalConditions.Name = "lblTotalConditions";
            this.lblTotalConditions.Size = new System.Drawing.Size(23, 20);
            this.lblTotalConditions.TabIndex = 1;
            this.lblTotalConditions.Values.Text = "—";
            // 
            // cardSatisfiedConditions
            // 
            this.cardSatisfiedConditions.Controls.Add(this.lblSatisfiedConditionsTitle);
            this.cardSatisfiedConditions.Controls.Add(this.lblSatisfiedConditions);
            this.cardSatisfiedConditions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardSatisfiedConditions.Location = new System.Drawing.Point(364, 0);
            this.cardSatisfiedConditions.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.cardSatisfiedConditions.Name = "cardSatisfiedConditions";
            this.cardSatisfiedConditions.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.cardSatisfiedConditions.Size = new System.Drawing.Size(352, 100);
            this.cardSatisfiedConditions.TabIndex = 1;
            // 
            // lblSatisfiedConditionsTitle
            // 
            this.lblSatisfiedConditionsTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblSatisfiedConditionsTitle.Location = new System.Drawing.Point(16, 14);
            this.lblSatisfiedConditionsTitle.Name = "lblSatisfiedConditionsTitle";
            this.lblSatisfiedConditionsTitle.Size = new System.Drawing.Size(56, 20);
            this.lblSatisfiedConditionsTitle.TabIndex = 0;
            this.lblSatisfiedConditionsTitle.Values.Text = "Satisfied";
            // 
            // lblSatisfiedConditions
            // 
            this.lblSatisfiedConditions.LabelStyle = Krypton.Toolkit.LabelStyle.BoldPanel;
            this.lblSatisfiedConditions.Location = new System.Drawing.Point(16, 40);
            this.lblSatisfiedConditions.Name = "lblSatisfiedConditions";
            this.lblSatisfiedConditions.Size = new System.Drawing.Size(23, 20);
            this.lblSatisfiedConditions.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.lblSatisfiedConditions.TabIndex = 1;
            this.lblSatisfiedConditions.Values.Text = "—";
            // 
            // cardOutstandingConditions
            // 
            this.cardOutstandingConditions.Controls.Add(this.lblOutstandingConditionsTitle);
            this.cardOutstandingConditions.Controls.Add(this.lblOutstandingConditions);
            this.cardOutstandingConditions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardOutstandingConditions.Location = new System.Drawing.Point(728, 0);
            this.cardOutstandingConditions.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.cardOutstandingConditions.Name = "cardOutstandingConditions";
            this.cardOutstandingConditions.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.cardOutstandingConditions.Size = new System.Drawing.Size(355, 100);
            this.cardOutstandingConditions.TabIndex = 2;
            // 
            // lblOutstandingConditionsTitle
            // 
            this.lblOutstandingConditionsTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblOutstandingConditionsTitle.Location = new System.Drawing.Point(16, 14);
            this.lblOutstandingConditionsTitle.Name = "lblOutstandingConditionsTitle";
            this.lblOutstandingConditionsTitle.Size = new System.Drawing.Size(78, 20);
            this.lblOutstandingConditionsTitle.TabIndex = 0;
            this.lblOutstandingConditionsTitle.Values.Text = "Outstanding";
            // 
            // lblOutstandingConditions
            // 
            this.lblOutstandingConditions.LabelStyle = Krypton.Toolkit.LabelStyle.BoldPanel;
            this.lblOutstandingConditions.Location = new System.Drawing.Point(16, 40);
            this.lblOutstandingConditions.Name = "lblOutstandingConditions";
            this.lblOutstandingConditions.Size = new System.Drawing.Size(23, 20);
            this.lblOutstandingConditions.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(161)))), ((int)(((byte)(98)))), ((int)(((byte)(7)))));
            this.lblOutstandingConditions.TabIndex = 1;
            this.lblOutstandingConditions.Values.Text = "—";
            // 
            // tableInformation
            // 
            this.tableInformation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.tableInformation.ColumnCount = 2;
            this.tableInformation.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableInformation.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableInformation.Controls.Add(this.lblInformationTitle, 0, 0);
            this.tableInformation.Controls.Add(this.lblRequestedAmountTitle, 0, 1);
            this.tableInformation.Controls.Add(this.lblRequestedAmount, 0, 2);
            this.tableInformation.Controls.Add(this.lblApprovedAmountTitle, 1, 1);
            this.tableInformation.Controls.Add(this.lblApprovedAmount, 1, 2);
            this.tableInformation.Controls.Add(this.lblDecisionDateTitle, 0, 3);
            this.tableInformation.Controls.Add(this.lblDecisionDate, 0, 4);
            this.tableInformation.Controls.Add(this.lblApprovedByTitle, 1, 3);
            this.tableInformation.Controls.Add(this.lblApprovedBy, 1, 4);
            this.tableInformation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableInformation.Location = new System.Drawing.Point(0, 220);
            this.tableInformation.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.tableInformation.Name = "tableInformation";
            this.tableInformation.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.tableInformation.RowCount = 5;
            this.tableInformation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tableInformation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableInformation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tableInformation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableInformation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableInformation.Size = new System.Drawing.Size(1083, 198);
            this.tableInformation.TabIndex = 2;
            // 
            // lblInformationTitle
            // 
            this.tableInformation.SetColumnSpan(this.lblInformationTitle, 2);
            this.lblInformationTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInformationTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblInformationTitle.Location = new System.Drawing.Point(19, 15);
            this.lblInformationTitle.Name = "lblInformationTitle";
            this.lblInformationTitle.Size = new System.Drawing.Size(1045, 30);
            this.lblInformationTitle.TabIndex = 0;
            this.lblInformationTitle.Values.Text = "Application information";
            // 
            // lblRequestedAmountTitle
            // 
            this.lblRequestedAmountTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRequestedAmountTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblRequestedAmountTitle.Location = new System.Drawing.Point(19, 51);
            this.lblRequestedAmountTitle.Name = "lblRequestedAmountTitle";
            this.lblRequestedAmountTitle.Size = new System.Drawing.Size(519, 18);
            this.lblRequestedAmountTitle.TabIndex = 1;
            this.lblRequestedAmountTitle.Values.Text = "Requested amount";
            // 
            // lblRequestedAmount
            // 
            this.lblRequestedAmount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRequestedAmount.Location = new System.Drawing.Point(19, 75);
            this.lblRequestedAmount.Name = "lblRequestedAmount";
            this.lblRequestedAmount.Size = new System.Drawing.Size(519, 30);
            this.lblRequestedAmount.TabIndex = 2;
            this.lblRequestedAmount.Values.Text = "—";
            // 
            // lblApprovedAmountTitle
            // 
            this.lblApprovedAmountTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblApprovedAmountTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblApprovedAmountTitle.Location = new System.Drawing.Point(544, 51);
            this.lblApprovedAmountTitle.Name = "lblApprovedAmountTitle";
            this.lblApprovedAmountTitle.Size = new System.Drawing.Size(520, 18);
            this.lblApprovedAmountTitle.TabIndex = 3;
            this.lblApprovedAmountTitle.Values.Text = "Conditionally approved amount";
            // 
            // lblApprovedAmount
            // 
            this.lblApprovedAmount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblApprovedAmount.Location = new System.Drawing.Point(544, 75);
            this.lblApprovedAmount.Name = "lblApprovedAmount";
            this.lblApprovedAmount.Size = new System.Drawing.Size(520, 30);
            this.lblApprovedAmount.TabIndex = 4;
            this.lblApprovedAmount.Values.Text = "—";
            // 
            // lblDecisionDateTitle
            // 
            this.lblDecisionDateTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDecisionDateTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblDecisionDateTitle.Location = new System.Drawing.Point(19, 111);
            this.lblDecisionDateTitle.Name = "lblDecisionDateTitle";
            this.lblDecisionDateTitle.Size = new System.Drawing.Size(519, 18);
            this.lblDecisionDateTitle.TabIndex = 5;
            this.lblDecisionDateTitle.Values.Text = "Decision date";
            // 
            // lblDecisionDate
            // 
            this.lblDecisionDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDecisionDate.Location = new System.Drawing.Point(19, 135);
            this.lblDecisionDate.Name = "lblDecisionDate";
            this.lblDecisionDate.Size = new System.Drawing.Size(519, 48);
            this.lblDecisionDate.TabIndex = 6;
            this.lblDecisionDate.Values.Text = "—";
            // 
            // lblApprovedByTitle
            // 
            this.lblApprovedByTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblApprovedByTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblApprovedByTitle.Location = new System.Drawing.Point(544, 111);
            this.lblApprovedByTitle.Name = "lblApprovedByTitle";
            this.lblApprovedByTitle.Size = new System.Drawing.Size(520, 18);
            this.lblApprovedByTitle.TabIndex = 7;
            this.lblApprovedByTitle.Values.Text = "Conditional approval recorded by";
            // 
            // lblApprovedBy
            // 
            this.lblApprovedBy.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblApprovedBy.Location = new System.Drawing.Point(544, 135);
            this.lblApprovedBy.Name = "lblApprovedBy";
            this.lblApprovedBy.Size = new System.Drawing.Size(520, 48);
            this.lblApprovedBy.TabIndex = 8;
            this.lblApprovedBy.Values.Text = "—";
            // 
            // tableConditions
            // 
            this.tableConditions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.tableConditions.ColumnCount = 1;
            this.tableConditions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableConditions.Controls.Add(this.tableConditionsHeader, 0, 0);
            this.tableConditions.Controls.Add(this.lblConditionsProgress, 0, 1);
            this.tableConditions.Controls.Add(this.progressConditions, 0, 2);
            this.tableConditions.Controls.Add(this.dgvConditions, 0, 3);
            this.tableConditions.Controls.Add(this.lblSelectedConditionTitle, 0, 4);
            this.tableConditions.Controls.Add(this.txtSelectedCondition, 0, 5);
            this.tableConditions.Controls.Add(this.btnMarkSatisfied, 0, 6);
            this.tableConditions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableConditions.Location = new System.Drawing.Point(0, 430);
            this.tableConditions.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.tableConditions.Name = "tableConditions";
            this.tableConditions.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.tableConditions.RowCount = 7;
            this.tableConditions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tableConditions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableConditions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 18F));
            this.tableConditions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableConditions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableConditions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 66F));
            this.tableConditions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tableConditions.Size = new System.Drawing.Size(1083, 428);
            this.tableConditions.TabIndex = 3;
            // 
            // tableConditionsHeader
            // 
            this.tableConditionsHeader.ColumnCount = 2;
            this.tableConditionsHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableConditionsHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 115F));
            this.tableConditionsHeader.Controls.Add(this.lblConditionsTitle, 0, 0);
            this.tableConditionsHeader.Controls.Add(this.btnRefresh, 1, 0);
            this.tableConditionsHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableConditionsHeader.Location = new System.Drawing.Point(16, 12);
            this.tableConditionsHeader.Margin = new System.Windows.Forms.Padding(0);
            this.tableConditionsHeader.Name = "tableConditionsHeader";
            this.tableConditionsHeader.RowCount = 1;
            this.tableConditionsHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableConditionsHeader.Size = new System.Drawing.Size(1051, 44);
            this.tableConditionsHeader.TabIndex = 0;
            // 
            // lblConditionsTitle
            // 
            this.lblConditionsTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblConditionsTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblConditionsTitle.Location = new System.Drawing.Point(3, 3);
            this.lblConditionsTitle.Name = "lblConditionsTitle";
            this.lblConditionsTitle.Size = new System.Drawing.Size(930, 38);
            this.lblConditionsTitle.TabIndex = 0;
            this.lblConditionsTitle.Values.Text = "Approval conditions";
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.ButtonStyle = Krypton.Toolkit.ButtonStyle.Alternate;
            this.btnRefresh.Location = new System.Drawing.Point(939, 4);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(109, 36);
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Values.Text = "Refresh";
            // 
            // lblConditionsProgress
            // 
            this.lblConditionsProgress.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblConditionsProgress.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblConditionsProgress.Location = new System.Drawing.Point(19, 59);
            this.lblConditionsProgress.Name = "lblConditionsProgress";
            this.lblConditionsProgress.Size = new System.Drawing.Size(1045, 22);
            this.lblConditionsProgress.TabIndex = 1;
            this.lblConditionsProgress.Values.Text = "Approval conditions not loaded.";
            // 
            // progressConditions
            // 
            this.progressConditions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.progressConditions.Location = new System.Drawing.Point(19, 87);
            this.progressConditions.Margin = new System.Windows.Forms.Padding(3, 3, 3, 7);
            this.progressConditions.Name = "progressConditions";
            this.progressConditions.Size = new System.Drawing.Size(1045, 8);
            this.progressConditions.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.progressConditions.TabIndex = 2;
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
            this.dgvConditions.ColumnHeadersHeight = 38;
            this.dgvConditions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvConditions.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCondition,
            this.colConditionStatus,
            this.colVerifiedBy});
            this.dgvConditions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvConditions.Location = new System.Drawing.Point(19, 110);
            this.dgvConditions.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this.dgvConditions.MultiSelect = false;
            this.dgvConditions.Name = "dgvConditions";
            this.dgvConditions.ReadOnly = true;
            this.dgvConditions.RowHeadersVisible = false;
            this.dgvConditions.RowTemplate.Height = 38;
            this.dgvConditions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvConditions.Size = new System.Drawing.Size(1045, 161);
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
            this.colCondition.Width = 489;
            // 
            // colConditionStatus
            // 
            this.colConditionStatus.FillWeight = 20F;
            this.colConditionStatus.HeaderText = "Status";
            this.colConditionStatus.MinimumWidth = 110;
            this.colConditionStatus.Name = "colConditionStatus";
            this.colConditionStatus.ReadOnly = true;
            this.colConditionStatus.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colConditionStatus.Width = 277;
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
            this.colVerifiedBy.Width = 278;
            // 
            // lblSelectedConditionTitle
            // 
            this.lblSelectedConditionTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSelectedConditionTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblSelectedConditionTitle.Location = new System.Drawing.Point(19, 277);
            this.lblSelectedConditionTitle.Name = "lblSelectedConditionTitle";
            this.lblSelectedConditionTitle.Size = new System.Drawing.Size(1045, 22);
            this.lblSelectedConditionTitle.TabIndex = 3;
            this.lblSelectedConditionTitle.Values.Text = "Selected condition";
            // 
            // txtSelectedCondition
            // 
            this.txtSelectedCondition.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSelectedCondition.InputControlStyle = Krypton.Toolkit.InputControlStyle.Custom1;
            this.txtSelectedCondition.Location = new System.Drawing.Point(19, 305);
            this.txtSelectedCondition.Multiline = true;
            this.txtSelectedCondition.Name = "txtSelectedCondition";
            this.txtSelectedCondition.ReadOnly = true;
            this.txtSelectedCondition.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtSelectedCondition.Size = new System.Drawing.Size(1045, 60);
            this.txtSelectedCondition.TabIndex = 4;
            this.txtSelectedCondition.TabStop = false;
            this.txtSelectedCondition.Text = "No condition selected.";
            // 
            // btnMarkSatisfied
            // 
            this.btnMarkSatisfied.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnMarkSatisfied.Enabled = false;
            this.btnMarkSatisfied.Location = new System.Drawing.Point(884, 373);
            this.btnMarkSatisfied.Name = "btnMarkSatisfied";
            this.btnMarkSatisfied.Size = new System.Drawing.Size(180, 38);
            this.btnMarkSatisfied.TabIndex = 3;
            this.btnMarkSatisfied.Values.Text = "Mark as Satisfied";
            // 
            // tableVerification
            // 
            this.tableVerification.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.tableVerification.ColumnCount = 1;
            this.tableVerification.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableVerification.Controls.Add(this.lblVerificationTitle, 0, 0);
            this.tableVerification.Controls.Add(this.lblVerificationResult, 0, 1);
            this.tableVerification.Controls.Add(this.lblVerificationDescription, 0, 2);
            this.tableVerification.Controls.Add(this.lblFinalRemarks, 0, 3);
            this.tableVerification.Controls.Add(this.txtFinalRemarks, 0, 4);
            this.tableVerification.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableVerification.Location = new System.Drawing.Point(0, 870);
            this.tableVerification.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.tableVerification.Name = "tableVerification";
            this.tableVerification.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.tableVerification.RowCount = 5;
            this.tableVerification.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tableVerification.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tableVerification.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tableVerification.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableVerification.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tableVerification.Size = new System.Drawing.Size(1083, 198);
            this.tableVerification.TabIndex = 4;
            // 
            // lblVerificationTitle
            // 
            this.lblVerificationTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblVerificationTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblVerificationTitle.Location = new System.Drawing.Point(19, 15);
            this.lblVerificationTitle.Name = "lblVerificationTitle";
            this.lblVerificationTitle.Size = new System.Drawing.Size(1045, 30);
            this.lblVerificationTitle.TabIndex = 0;
            this.lblVerificationTitle.Values.Text = "Final approval verification";
            // 
            // lblVerificationResult
            // 
            this.lblVerificationResult.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblVerificationResult.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblVerificationResult.Location = new System.Drawing.Point(19, 51);
            this.lblVerificationResult.Name = "lblVerificationResult";
            this.lblVerificationResult.Size = new System.Drawing.Size(1045, 28);
            this.lblVerificationResult.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(161)))), ((int)(((byte)(98)))), ((int)(((byte)(7)))));
            this.lblVerificationResult.TabIndex = 1;
            this.lblVerificationResult.Values.Text = "Final approval requirements not verified.";
            // 
            // lblVerificationDescription
            // 
            this.lblVerificationDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblVerificationDescription.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblVerificationDescription.Location = new System.Drawing.Point(19, 85);
            this.lblVerificationDescription.Name = "lblVerificationDescription";
            this.lblVerificationDescription.Size = new System.Drawing.Size(1045, 32);
            this.lblVerificationDescription.TabIndex = 2;
            this.lblVerificationDescription.Values.Text = "All required conditions must be satisfied, and approval\r\nauthority must be verifi" +
    "ed before finalization.";
            // 
            // lblFinalRemarks
            // 
            this.lblFinalRemarks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFinalRemarks.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblFinalRemarks.Location = new System.Drawing.Point(19, 123);
            this.lblFinalRemarks.Name = "lblFinalRemarks";
            this.lblFinalRemarks.Size = new System.Drawing.Size(1045, 18);
            this.lblFinalRemarks.TabIndex = 3;
            this.lblFinalRemarks.Values.Text = "Final decision remarks (required for Admin)";
            // 
            // txtFinalRemarks
            // 
            this.txtFinalRemarks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtFinalRemarks.InputControlStyle = Krypton.Toolkit.InputControlStyle.Custom1;
            this.txtFinalRemarks.Location = new System.Drawing.Point(19, 147);
            this.txtFinalRemarks.MaxLength = 1000;
            this.txtFinalRemarks.Multiline = true;
            this.txtFinalRemarks.Name = "txtFinalRemarks";
            this.txtFinalRemarks.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtFinalRemarks.Size = new System.Drawing.Size(1045, 36);
            this.txtFinalRemarks.TabIndex = 4;
            // 
            // tableActions
            // 
            this.tableActions.ColumnCount = 3;
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 115F));
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 260F));
            this.tableActions.Controls.Add(this.btnCancel, 1, 0);
            this.tableActions.Controls.Add(this.btnFinalizeConditional, 2, 0);
            this.tableActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableActions.Location = new System.Drawing.Point(0, 1080);
            this.tableActions.Margin = new System.Windows.Forms.Padding(0);
            this.tableActions.Name = "tableActions";
            this.tableActions.RowCount = 1;
            this.tableActions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableActions.Size = new System.Drawing.Size(1083, 58);
            this.tableActions.TabIndex = 5;
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.ButtonStyle = Krypton.Toolkit.ButtonStyle.Alternate;
            this.btnCancel.Location = new System.Drawing.Point(711, 10);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(109, 38);
            this.btnCancel.TabIndex = 5;
            this.btnCancel.Values.Text = "Back";
            // 
            // btnFinalizeConditional
            // 
            this.btnFinalizeConditional.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFinalizeConditional.Enabled = false;
            this.btnFinalizeConditional.Location = new System.Drawing.Point(826, 10);
            this.btnFinalizeConditional.Name = "btnFinalizeConditional";
            this.btnFinalizeConditional.Size = new System.Drawing.Size(254, 38);
            this.btnFinalizeConditional.TabIndex = 6;
            this.btnFinalizeConditional.Values.Text = "Finalize Conditional Approval";
            // 
            // NewManagementApprovalConditionForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(247)))), ((int)(((byte)(244)))));
            this.ClientSize = new System.Drawing.Size(1148, 749);
            this.Controls.Add(this.panelBackground);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "NewManagementApprovalConditionForm";
            this.Text = "Manage Approval Conditions";
            this.panelBackground.ResumeLayout(false);
            this.tableMain.ResumeLayout(false);
            this.tableHeader.ResumeLayout(false);
            this.tableHeader.PerformLayout();
            this.tableSummary.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.cardTotalConditions)).EndInit();
            this.cardTotalConditions.ResumeLayout(false);
            this.cardTotalConditions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cardSatisfiedConditions)).EndInit();
            this.cardSatisfiedConditions.ResumeLayout(false);
            this.cardSatisfiedConditions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cardOutstandingConditions)).EndInit();
            this.cardOutstandingConditions.ResumeLayout(false);
            this.cardOutstandingConditions.PerformLayout();
            this.tableInformation.ResumeLayout(false);
            this.tableInformation.PerformLayout();
            this.tableConditions.ResumeLayout(false);
            this.tableConditions.PerformLayout();
            this.tableConditionsHeader.ResumeLayout(false);
            this.tableConditionsHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvConditions)).EndInit();
            this.tableVerification.ResumeLayout(false);
            this.tableVerification.PerformLayout();
            this.tableActions.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Panel panelBackground;
        private TableLayoutPanel tableMain;

        // Header
        private TableLayoutPanel tableHeader;

        private KryptonButton btnBack;
        private KryptonLabel lblApplicationId;
        private KryptonLabel lblApplicationDescription;
        private KryptonLabel lblApplicationStatus;

        // Summary cards
        private TableLayoutPanel tableSummary;

        private KryptonPanel cardTotalConditions;
        private KryptonPanel cardSatisfiedConditions;
        private KryptonPanel cardOutstandingConditions;

        private KryptonLabel lblTotalConditionsTitle;
        private KryptonLabel lblSatisfiedConditionsTitle;
        private KryptonLabel lblOutstandingConditionsTitle;

        private KryptonLabel lblTotalConditions;
        private KryptonLabel lblSatisfiedConditions;
        private KryptonLabel lblOutstandingConditions;

        // Application information
        private TableLayoutPanel tableInformation;

        private KryptonLabel lblInformationTitle;

        private KryptonLabel lblRequestedAmountTitle;
        private KryptonLabel lblApprovedAmountTitle;
        private KryptonLabel lblDecisionDateTitle;
        private KryptonLabel lblApprovedByTitle;

        private KryptonLabel lblRequestedAmount;
        private KryptonLabel lblApprovedAmount;
        private KryptonLabel lblDecisionDate;
        private KryptonLabel lblApprovedBy;

        // Approval conditions
        private TableLayoutPanel tableConditions;
        private TableLayoutPanel tableConditionsHeader;

        private KryptonLabel lblConditionsTitle;
        private KryptonButton btnRefresh;

        private KryptonLabel lblConditionsProgress;
        private ProgressBar progressConditions;

        private KryptonDataGridView dgvConditions;

        private KryptonDataGridViewTextBoxColumn colCondition;
        private KryptonDataGridViewTextBoxColumn colConditionStatus;
        private KryptonDataGridViewTextBoxColumn colVerifiedBy;

        private KryptonLabel lblSelectedConditionTitle;
        private AppTextBox txtSelectedCondition;

        private KryptonButton btnMarkSatisfied;

        // Final approval verification
        private TableLayoutPanel tableVerification;

        private KryptonLabel lblVerificationTitle;
        private KryptonLabel lblVerificationResult;
        private KryptonLabel lblVerificationDescription;
        private KryptonLabel lblFinalRemarks;
        private AppTextBox txtFinalRemarks;

        // Footer actions
        private TableLayoutPanel tableActions;

        private KryptonButton btnCancel;
        private KryptonButton btnFinalizeConditional;
    }
}

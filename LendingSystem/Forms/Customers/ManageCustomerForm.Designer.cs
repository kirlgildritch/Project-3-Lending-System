using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;

namespace LendingSystem.Forms.Customers
{
    partial class ManageCustomerForm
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
            this.components = new System.ComponentModel.Container();
            this.panelBackground = new Krypton.Toolkit.KryptonPanel();
            this.tableMain = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.tableHeader = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.lblTitle = new Krypton.Toolkit.KryptonLabel();
            this.btnBack = new Krypton.Toolkit.KryptonButton();
            this.tableCustomerInfo = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.lblCustomerName = new Krypton.Toolkit.KryptonLabel();
            this.lblStatus = new Krypton.Toolkit.KryptonLabel();
            this.tableTabs = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.btnPersonalInformation = new Krypton.Toolkit.KryptonCheckButton();
            this.btnEmploymentIncome = new Krypton.Toolkit.KryptonCheckButton();
            this.btnLoanHistory = new Krypton.Toolkit.KryptonCheckButton();
            this.btnPortalAccount = new Krypton.Toolkit.KryptonButton();
            this.panelContent = new Krypton.Toolkit.KryptonPanel();
            this.checkSetTabs = new Krypton.Toolkit.KryptonCheckSet(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.panelBackground)).BeginInit();
            this.panelBackground.SuspendLayout();
            this.tableMain.SuspendLayout();
            this.tableHeader.SuspendLayout();
            this.tableCustomerInfo.SuspendLayout();
            this.tableTabs.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelContent)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkSetTabs)).BeginInit();
            this.SuspendLayout();
            // 
            // panelBackground
            // 
            this.panelBackground.Controls.Add(this.tableMain);
            this.panelBackground.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBackground.Location = new System.Drawing.Point(0, 0);
            this.panelBackground.Name = "panelBackground";
            this.panelBackground.Size = new System.Drawing.Size(1321, 749);
            this.panelBackground.TabIndex = 0;
            // 
            // tableMain
            // 
            this.tableMain.ColumnCount = 1;
            this.tableMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableMain.Controls.Add(this.tableHeader, 0, 0);
            this.tableMain.Controls.Add(this.tableCustomerInfo, 0, 1);
            this.tableMain.Controls.Add(this.tableTabs, 0, 2);
            this.tableMain.Controls.Add(this.panelContent, 0, 3);
            this.tableMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableMain.Location = new System.Drawing.Point(0, 0);
            this.tableMain.Margin = new System.Windows.Forms.Padding(0);
            this.tableMain.Name = "tableMain";
            this.tableMain.RowCount = 4;
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableMain.Size = new System.Drawing.Size(1321, 749);
            this.tableMain.TabIndex = 0;
            // 
            // tableHeader
            // 
            this.tableHeader.ColumnCount = 2;
            this.tableHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tableHeader.Controls.Add(this.lblTitle, 0, 0);
            this.tableHeader.Controls.Add(this.btnBack, 1, 0);
            this.tableHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableHeader.Location = new System.Drawing.Point(0, 0);
            this.tableHeader.Margin = new System.Windows.Forms.Padding(0);
            this.tableHeader.Name = "tableHeader";
            this.tableHeader.RowCount = 1;
            this.tableHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableHeader.Size = new System.Drawing.Size(1321, 52);
            this.tableHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTitle.LabelStyle = Krypton.Toolkit.LabelStyle.TitlePanel;
            this.lblTitle.Location = new System.Drawing.Point(3, 11);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(172, 29);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Values.Text = "Manage Customer";
            // 
            // btnBack
            // 
            this.btnBack.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBack.ButtonStyle = Krypton.Toolkit.ButtonStyle.Alternate;
            this.btnBack.Location = new System.Drawing.Point(1224, 8);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(94, 36);
            this.btnBack.TabIndex = 0;
            this.btnBack.Values.Text = "Back";
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // tableCustomerInfo
            // 
            this.tableCustomerInfo.ColumnCount = 2;
            this.tableCustomerInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableCustomerInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.tableCustomerInfo.Controls.Add(this.lblCustomerName, 0, 0);
            this.tableCustomerInfo.Controls.Add(this.lblStatus, 1, 0);
            this.tableCustomerInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableCustomerInfo.Location = new System.Drawing.Point(0, 52);
            this.tableCustomerInfo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.tableCustomerInfo.Name = "tableCustomerInfo";
            this.tableCustomerInfo.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.tableCustomerInfo.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.tableCustomerInfo.RowCount = 1;
            this.tableCustomerInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableCustomerInfo.Size = new System.Drawing.Size(1321, 42);
            this.tableCustomerInfo.TabIndex = 1;
            // 
            // lblCustomerName
            // 
            this.lblCustomerName.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblCustomerName.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblCustomerName.Location = new System.Drawing.Point(15, 11);
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.Size = new System.Drawing.Size(99, 20);
            this.lblCustomerName.TabIndex = 0;
            this.lblCustomerName.Values.Text = "Customer Name";
            // 
            // lblStatus
            // 
            this.lblStatus.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblStatus.Location = new System.Drawing.Point(1246, 11);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(60, 20);
            this.lblStatus.TabIndex = 1;
            this.lblStatus.Values.Text = "Status: --";
            // 
            // tableTabs
            // 
            this.tableTabs.ColumnCount = 5;
            this.tableTabs.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 210F));
            this.tableTabs.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 210F));
            this.tableTabs.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tableTabs.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 190F));
            this.tableTabs.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableTabs.Controls.Add(this.btnPersonalInformation, 0, 0);
            this.tableTabs.Controls.Add(this.btnEmploymentIncome, 1, 0);
            this.tableTabs.Controls.Add(this.btnLoanHistory, 2, 0);
            this.tableTabs.Controls.Add(this.btnPortalAccount, 3, 0);
            this.tableTabs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableTabs.Location = new System.Drawing.Point(0, 100);
            this.tableTabs.Margin = new System.Windows.Forms.Padding(0);
            this.tableTabs.Name = "tableTabs";
            this.tableTabs.RowCount = 1;
            this.tableTabs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableTabs.Size = new System.Drawing.Size(1321, 48);
            this.tableTabs.TabIndex = 2;
            // 
            // btnPersonalInformation
            // 
            this.btnPersonalInformation.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom3;
            this.btnPersonalInformation.Checked = true;
            this.btnPersonalInformation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnPersonalInformation.Location = new System.Drawing.Point(0, 0);
            this.btnPersonalInformation.Margin = new System.Windows.Forms.Padding(0);
            this.btnPersonalInformation.Name = "btnPersonalInformation";
            this.btnPersonalInformation.Size = new System.Drawing.Size(210, 48);
            this.btnPersonalInformation.TabIndex = 1;
            this.btnPersonalInformation.Values.Text = "Personal Information";
            this.btnPersonalInformation.Click += new System.EventHandler(this.btnPersonalInformation_Click);
            // 
            // btnEmploymentIncome
            // 
            this.btnEmploymentIncome.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom3;
            this.btnEmploymentIncome.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnEmploymentIncome.Location = new System.Drawing.Point(210, 0);
            this.btnEmploymentIncome.Margin = new System.Windows.Forms.Padding(0);
            this.btnEmploymentIncome.Name = "btnEmploymentIncome";
            this.btnEmploymentIncome.Size = new System.Drawing.Size(210, 48);
            this.btnEmploymentIncome.TabIndex = 2;
            this.btnEmploymentIncome.Values.Text = "Employment && Income";
            this.btnEmploymentIncome.Click += new System.EventHandler(this.btnEmploymentIncome_Click);
            // 
            // btnLoanHistory
            // 
            this.btnLoanHistory.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom3;
            this.btnLoanHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnLoanHistory.Location = new System.Drawing.Point(420, 0);
            this.btnLoanHistory.Margin = new System.Windows.Forms.Padding(0);
            this.btnLoanHistory.Name = "btnLoanHistory";
            this.btnLoanHistory.Size = new System.Drawing.Size(160, 48);
            this.btnLoanHistory.TabIndex = 3;
            this.btnLoanHistory.Values.Text = "Loan History";
            this.btnLoanHistory.Click += new System.EventHandler(this.btnLoanHistory_Click);
            //
            // btnPortalAccount
            //
            this.btnPortalAccount.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.btnPortalAccount.ButtonStyle = Krypton.Toolkit.ButtonStyle.Alternate;
            this.btnPortalAccount.Location = new System.Drawing.Point(580, 6);
            this.btnPortalAccount.Name = "btnPortalAccount";
            this.btnPortalAccount.Size = new System.Drawing.Size(180, 36);
            this.btnPortalAccount.TabIndex = 4;
            this.btnPortalAccount.Values.Text = "Portal Account";
            this.btnPortalAccount.Click += new System.EventHandler(this.btnPortalAccount_Click);
            // 
            // panelContent
            // 
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(0, 160);
            this.panelContent.Margin = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.panelContent.Name = "panelContent";
            this.panelContent.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.panelContent.Size = new System.Drawing.Size(1321, 589);
            this.panelContent.TabIndex = 3;
            // 
            // checkSetTabs
            // 
            this.checkSetTabs.CheckButtons.Add(this.btnPersonalInformation);
            this.checkSetTabs.CheckButtons.Add(this.btnEmploymentIncome);
            this.checkSetTabs.CheckButtons.Add(this.btnLoanHistory);
            this.checkSetTabs.CheckedButton = this.btnPersonalInformation;
            // 
            // ManageCustomerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1321, 749);
            this.Controls.Add(this.panelBackground);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "ManageCustomerForm";
            this.Text = "Manage Customer";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ManageCustomerForm_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.panelBackground)).EndInit();
            this.panelBackground.ResumeLayout(false);
            this.tableMain.ResumeLayout(false);
            this.tableHeader.ResumeLayout(false);
            this.tableHeader.PerformLayout();
            this.tableCustomerInfo.ResumeLayout(false);
            this.tableCustomerInfo.PerformLayout();
            this.tableTabs.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelContent)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkSetTabs)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private KryptonPanel panelBackground;
        private KryptonTableLayoutPanel tableMain;
        private KryptonTableLayoutPanel tableHeader;
        private KryptonTableLayoutPanel tableCustomerInfo;
        private KryptonTableLayoutPanel tableTabs;

        private KryptonLabel lblTitle;
        private KryptonLabel lblCustomerName;
        private KryptonLabel lblStatus;
        private KryptonButton btnBack;

        private KryptonCheckButton btnPersonalInformation;
        private KryptonCheckButton btnEmploymentIncome;
        private KryptonCheckButton btnLoanHistory;
        private KryptonButton btnPortalAccount;

        private KryptonCheckSet checkSetTabs;
        private KryptonPanel panelContent;
    }
}

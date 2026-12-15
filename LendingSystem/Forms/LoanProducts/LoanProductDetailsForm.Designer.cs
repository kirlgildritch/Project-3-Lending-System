using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;

namespace LendingSystem.Forms.LoanApplications
{
    partial class LoanProductDetailsForm
    {
        private IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelBackground = new Krypton.Toolkit.KryptonPanel();
            this.tableMain = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.btnBack = new Krypton.Toolkit.KryptonButton();
            this.tableHeader = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.lblProductName = new Krypton.Toolkit.KryptonLabel();
            this.lblStatus = new Krypton.Toolkit.KryptonLabel();
            this.tableTabs = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.btnDetails = new Krypton.Toolkit.KryptonCheckButton();
            this.btnLoanTerms = new Krypton.Toolkit.KryptonCheckButton();
            this.btnDocuments = new Krypton.Toolkit.KryptonCheckButton();
            this.panelContent = new Krypton.Toolkit.KryptonPanel();
            this.checkSetTabs = new Krypton.Toolkit.KryptonCheckSet(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.panelBackground)).BeginInit();
            this.panelBackground.SuspendLayout();
            this.tableMain.SuspendLayout();
            this.tableHeader.SuspendLayout();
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
            this.panelBackground.Padding = new System.Windows.Forms.Padding(24);
            this.panelBackground.Size = new System.Drawing.Size(1148, 749);
            this.panelBackground.TabIndex = 0;
            // 
            // tableMain
            // 
            this.tableMain.ColumnCount = 1;
            this.tableMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableMain.Controls.Add(this.btnBack, 0, 0);
            this.tableMain.Controls.Add(this.tableHeader, 0, 1);
            this.tableMain.Controls.Add(this.tableTabs, 0, 2);
            this.tableMain.Controls.Add(this.panelContent, 0, 3);
            this.tableMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableMain.Location = new System.Drawing.Point(24, 24);
            this.tableMain.Margin = new System.Windows.Forms.Padding(0);
            this.tableMain.Name = "tableMain";
            this.tableMain.RowCount = 4;
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableMain.Size = new System.Drawing.Size(1100, 701);
            this.tableMain.TabIndex = 0;
            // 
            // btnBack
            // 
            this.btnBack.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.btnBack.ButtonStyle = Krypton.Toolkit.ButtonStyle.LowProfile;
            this.btnBack.Location = new System.Drawing.Point(0, 2);
            this.btnBack.Margin = new System.Windows.Forms.Padding(0);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(160, 32);
            this.btnBack.TabIndex = 0;
            this.btnBack.Values.Text = "← Back to Products";
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // tableHeader
            // 
            this.tableHeader.ColumnCount = 2;
            this.tableHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.tableHeader.Controls.Add(this.lblProductName, 0, 0);
            this.tableHeader.Controls.Add(this.lblStatus, 1, 0);
            this.tableHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableHeader.Location = new System.Drawing.Point(0, 36);
            this.tableHeader.Margin = new System.Windows.Forms.Padding(0);
            this.tableHeader.Name = "tableHeader";
            this.tableHeader.RowCount = 1;
            this.tableHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableHeader.Size = new System.Drawing.Size(1100, 56);
            this.tableHeader.TabIndex = 1;
            // 
            // lblProductName
            // 
            this.lblProductName.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblProductName.LabelStyle = Krypton.Toolkit.LabelStyle.TitlePanel;
            this.lblProductName.Location = new System.Drawing.Point(0, 13);
            this.lblProductName.Margin = new System.Windows.Forms.Padding(0);
            this.lblProductName.Name = "lblProductName";
            this.lblProductName.Size = new System.Drawing.Size(146, 29);
            this.lblProductName.TabIndex = 0;
            this.lblProductName.Values.Text = "Product Details";
            // 
            // lblStatus
            // 
            this.lblStatus.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblStatus.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblStatus.Location = new System.Drawing.Point(1011, 18);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(89, 20);
            this.lblStatus.TabIndex = 1;
            this.lblStatus.Values.Text = "Product status";
            // 
            // tableTabs
            // 
            this.tableTabs.ColumnCount = 3;
            this.tableTabs.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tableTabs.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tableTabs.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
            this.tableTabs.Controls.Add(this.btnDetails, 0, 0);
            this.tableTabs.Controls.Add(this.btnLoanTerms, 1, 0);
            this.tableTabs.Controls.Add(this.btnDocuments, 2, 0);
            this.tableTabs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableTabs.Location = new System.Drawing.Point(0, 92);
            this.tableTabs.Margin = new System.Windows.Forms.Padding(0);
            this.tableTabs.Name = "tableTabs";
            this.tableTabs.RowCount = 1;
            this.tableTabs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableTabs.Size = new System.Drawing.Size(1100, 44);
            this.tableTabs.TabIndex = 2;
            // 
            // btnDetails
            // 
            this.btnDetails.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom3;
            this.btnDetails.Checked = true;
            this.btnDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDetails.Location = new System.Drawing.Point(0, 0);
            this.btnDetails.Margin = new System.Windows.Forms.Padding(0, 0, 4, 0);
            this.btnDetails.Name = "btnDetails";
            this.btnDetails.Size = new System.Drawing.Size(362, 44);
            this.btnDetails.TabIndex = 0;
            this.btnDetails.Values.Text = "Details";
            this.btnDetails.Click += new System.EventHandler(this.btnDetails_Click);
            // 
            // btnLoanTerms
            // 
            this.btnLoanTerms.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom3;
            this.btnLoanTerms.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnLoanTerms.Location = new System.Drawing.Point(370, 0);
            this.btnLoanTerms.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.btnLoanTerms.Name = "btnLoanTerms";
            this.btnLoanTerms.Size = new System.Drawing.Size(358, 44);
            this.btnLoanTerms.TabIndex = 1;
            this.btnLoanTerms.Values.Text = "Loan Terms";
            this.btnLoanTerms.Click += new System.EventHandler(this.btnLoanTerms_Click);
            // 
            // btnDocuments
            // 
            this.btnDocuments.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom3;
            this.btnDocuments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDocuments.Location = new System.Drawing.Point(736, 0);
            this.btnDocuments.Margin = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.btnDocuments.Name = "btnDocuments";
            this.btnDocuments.Size = new System.Drawing.Size(364, 44);
            this.btnDocuments.TabIndex = 2;
            this.btnDocuments.Values.Text = "Documents";
            this.btnDocuments.Click += new System.EventHandler(this.btnDocuments_Click);
            // 
            // panelContent
            // 
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(0, 148);
            this.panelContent.Margin = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.panelContent.Name = "panelContent";
            this.panelContent.Padding = new System.Windows.Forms.Padding(16);
            this.panelContent.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.panelContent.Size = new System.Drawing.Size(1100, 553);
            this.panelContent.TabIndex = 3;
            // 
            // checkSetTabs
            // 
            this.checkSetTabs.CheckButtons.Add(this.btnDetails);
            this.checkSetTabs.CheckButtons.Add(this.btnLoanTerms);
            this.checkSetTabs.CheckButtons.Add(this.btnDocuments);
            this.checkSetTabs.CheckedButton = this.btnDetails;
            // 
            // LoanProductDetailsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1148, 749);
            this.Controls.Add(this.panelBackground);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "LoanProductDetailsForm";
            this.Text = "Loan Product Details";
            ((System.ComponentModel.ISupportInitialize)(this.panelBackground)).EndInit();
            this.panelBackground.ResumeLayout(false);
            this.tableMain.ResumeLayout(false);
            this.tableHeader.ResumeLayout(false);
            this.tableHeader.PerformLayout();
            this.tableTabs.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelContent)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkSetTabs)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private KryptonPanel panelBackground;
        private KryptonTableLayoutPanel tableMain;

        private KryptonButton btnBack;

        private KryptonTableLayoutPanel tableHeader;
        private KryptonLabel lblProductName;
        private KryptonLabel lblStatus;

        private KryptonTableLayoutPanel tableTabs;
        private KryptonCheckButton btnDetails;
        private KryptonCheckButton btnLoanTerms;
        private KryptonCheckButton btnDocuments;

        private KryptonCheckSet checkSetTabs;

        private KryptonPanel panelContent;
    }
}
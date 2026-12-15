
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;
using LendingSystem.Controls;
using LendingSystem.Theme;

namespace LendingSystem.Forms
{
    partial class ConditionalApprovalForm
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
            this.panelBackground = new Krypton.Toolkit.KryptonPanel();
            this.tableMain = new System.Windows.Forms.TableLayoutPanel();
            this.lblTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblApplicationDescription = new Krypton.Toolkit.KryptonLabel();
            this.tableSummary = new System.Windows.Forms.TableLayoutPanel();
            this.lblRequestedAmountTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblRequestedAmount = new Krypton.Toolkit.KryptonLabel();
            this.lblApprovedAmountTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblApprovedAmount = new Krypton.Toolkit.KryptonLabel();
            this.lblConditionsTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblConditionsDescription = new Krypton.Toolkit.KryptonLabel();
            this.txtConditions = new LendingSystem.Controls.AppTextBox();
            this.lblConditionsHint = new Krypton.Toolkit.KryptonLabel();
            this.lblRemarksTitle = new Krypton.Toolkit.KryptonLabel();
            this.txtRemarks = new LendingSystem.Controls.AppTextBox();
            this.lblNotice = new Krypton.Toolkit.KryptonLabel();
            this.tableActions = new System.Windows.Forms.TableLayoutPanel();
            this.btnCancel = new Krypton.Toolkit.KryptonButton();
            this.btnConfirm = new Krypton.Toolkit.KryptonButton();
            ((System.ComponentModel.ISupportInitialize)(this.panelBackground)).BeginInit();
            this.panelBackground.SuspendLayout();
            this.tableMain.SuspendLayout();
            this.tableSummary.SuspendLayout();
            this.tableActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelBackground
            // 
            this.panelBackground.AutoScroll = true;
            this.panelBackground.Controls.Add(this.tableMain);
            this.panelBackground.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBackground.Location = new System.Drawing.Point(0, 0);
            this.panelBackground.Name = "panelBackground";
            this.panelBackground.Padding = new System.Windows.Forms.Padding(24);
            this.panelBackground.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.panelBackground.Size = new System.Drawing.Size(680, 740);
            this.panelBackground.TabIndex = 0;
            // 
            // tableMain
            // 
            this.tableMain.ColumnCount = 1;
            this.tableMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableMain.Controls.Add(this.lblTitle, 0, 0);
            this.tableMain.Controls.Add(this.lblApplicationDescription, 0, 1);
            this.tableMain.Controls.Add(this.tableSummary, 0, 2);
            this.tableMain.Controls.Add(this.lblConditionsTitle, 0, 3);
            this.tableMain.Controls.Add(this.lblConditionsDescription, 0, 4);
            this.tableMain.Controls.Add(this.txtConditions, 0, 5);
            this.tableMain.Controls.Add(this.lblConditionsHint, 0, 6);
            this.tableMain.Controls.Add(this.lblRemarksTitle, 0, 7);
            this.tableMain.Controls.Add(this.txtRemarks, 0, 8);
            this.tableMain.Controls.Add(this.lblNotice, 0, 9);
            this.tableMain.Controls.Add(this.tableActions, 0, 10);
            this.tableMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableMain.Location = new System.Drawing.Point(24, 24);
            this.tableMain.Margin = new System.Windows.Forms.Padding(0);
            this.tableMain.MinimumSize = new System.Drawing.Size(0, 650);
            this.tableMain.Name = "tableMain";
            this.tableMain.RowCount = 11;
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 76F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.tableMain.Size = new System.Drawing.Size(632, 692);
            this.tableMain.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.LabelStyle = Krypton.Toolkit.LabelStyle.TitlePanel;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(632, 44);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Values.Text = "Conditional Approval";
            // 
            // lblApplicationDescription
            // 
            this.lblApplicationDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblApplicationDescription.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblApplicationDescription.Location = new System.Drawing.Point(0, 44);
            this.lblApplicationDescription.Margin = new System.Windows.Forms.Padding(0);
            this.lblApplicationDescription.Name = "lblApplicationDescription";
            this.lblApplicationDescription.Size = new System.Drawing.Size(632, 30);
            this.lblApplicationDescription.TabIndex = 1;
            this.lblApplicationDescription.Values.Text = "Application #— · Borrower name";
            // 
            // tableSummary
            // 
            this.tableSummary.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(247)))), ((int)(((byte)(244)))));
            this.tableSummary.ColumnCount = 2;
            this.tableSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableSummary.Controls.Add(this.lblRequestedAmountTitle, 0, 0);
            this.tableSummary.Controls.Add(this.lblRequestedAmount, 0, 1);
            this.tableSummary.Controls.Add(this.lblApprovedAmountTitle, 1, 0);
            this.tableSummary.Controls.Add(this.lblApprovedAmount, 1, 1);
            this.tableSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableSummary.Location = new System.Drawing.Point(0, 78);
            this.tableSummary.Margin = new System.Windows.Forms.Padding(0, 4, 0, 12);
            this.tableSummary.Name = "tableSummary";
            this.tableSummary.Padding = new System.Windows.Forms.Padding(12);
            this.tableSummary.RowCount = 2;
            this.tableSummary.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tableSummary.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableSummary.Size = new System.Drawing.Size(632, 84);
            this.tableSummary.TabIndex = 2;
            // 
            // lblRequestedAmountTitle
            // 
            this.lblRequestedAmountTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRequestedAmountTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblRequestedAmountTitle.Location = new System.Drawing.Point(15, 15);
            this.lblRequestedAmountTitle.Name = "lblRequestedAmountTitle";
            this.lblRequestedAmountTitle.Size = new System.Drawing.Size(298, 20);
            this.lblRequestedAmountTitle.TabIndex = 0;
            this.lblRequestedAmountTitle.Values.Text = "Requested amount";
            // 
            // lblRequestedAmount
            // 
            this.lblRequestedAmount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRequestedAmount.LabelStyle = Krypton.Toolkit.LabelStyle.BoldPanel;
            this.lblRequestedAmount.Location = new System.Drawing.Point(15, 41);
            this.lblRequestedAmount.Name = "lblRequestedAmount";
            this.lblRequestedAmount.Size = new System.Drawing.Size(298, 28);
            this.lblRequestedAmount.TabIndex = 1;
            this.lblRequestedAmount.Values.Text = "—";
            // 
            // lblApprovedAmountTitle
            // 
            this.lblApprovedAmountTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblApprovedAmountTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblApprovedAmountTitle.Location = new System.Drawing.Point(319, 15);
            this.lblApprovedAmountTitle.Name = "lblApprovedAmountTitle";
            this.lblApprovedAmountTitle.Size = new System.Drawing.Size(298, 20);
            this.lblApprovedAmountTitle.TabIndex = 2;
            this.lblApprovedAmountTitle.Values.Text = "Proposed approved amount";
            // 
            // lblApprovedAmount
            // 
            this.lblApprovedAmount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblApprovedAmount.LabelStyle = Krypton.Toolkit.LabelStyle.BoldPanel;
            this.lblApprovedAmount.Location = new System.Drawing.Point(319, 41);
            this.lblApprovedAmount.Name = "lblApprovedAmount";
            this.lblApprovedAmount.Size = new System.Drawing.Size(298, 28);
            this.lblApprovedAmount.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(120)))), ((int)(((byte)(87)))));
            this.lblApprovedAmount.TabIndex = 3;
            this.lblApprovedAmount.Values.Text = "—";
            this.lblApprovedAmount.Click += new System.EventHandler(this.lblApprovedAmount_Click);
            // 
            // lblConditionsTitle
            // 
            this.lblConditionsTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblConditionsTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblConditionsTitle.Location = new System.Drawing.Point(0, 174);
            this.lblConditionsTitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblConditionsTitle.Name = "lblConditionsTitle";
            this.lblConditionsTitle.Size = new System.Drawing.Size(632, 32);
            this.lblConditionsTitle.TabIndex = 3;
            this.lblConditionsTitle.Values.Text = "Approval conditions";
            // 
            // lblConditionsDescription
            // 
            this.lblConditionsDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblConditionsDescription.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblConditionsDescription.Location = new System.Drawing.Point(0, 206);
            this.lblConditionsDescription.Margin = new System.Windows.Forms.Padding(0);
            this.lblConditionsDescription.Name = "lblConditionsDescription";
            this.lblConditionsDescription.Size = new System.Drawing.Size(632, 44);
            this.lblConditionsDescription.TabIndex = 4;
            this.lblConditionsDescription.Values.Text = "Enter the requirements that must be satisfied before final approval.";
            // 
            // txtConditions
            // 
            this.txtConditions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtConditions.InputControlStyle = Krypton.Toolkit.InputControlStyle.Custom1;
            this.txtConditions.Location = new System.Drawing.Point(0, 254);
            this.txtConditions.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.txtConditions.Multiline = true;
            this.txtConditions.Name = "txtConditions";
            this.txtConditions.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtConditions.Size = new System.Drawing.Size(632, 142);
            this.txtConditions.TabIndex = 0;
            // 
            // lblConditionsHint
            // 
            this.lblConditionsHint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblConditionsHint.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblConditionsHint.Location = new System.Drawing.Point(0, 400);
            this.lblConditionsHint.Margin = new System.Windows.Forms.Padding(0);
            this.lblConditionsHint.Name = "lblConditionsHint";
            this.lblConditionsHint.Size = new System.Drawing.Size(632, 30);
            this.lblConditionsHint.TabIndex = 5;
            this.lblConditionsHint.Values.Text = "Enter one condition per line.";
            // 
            // lblRemarksTitle
            // 
            this.lblRemarksTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRemarksTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblRemarksTitle.Location = new System.Drawing.Point(0, 430);
            this.lblRemarksTitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblRemarksTitle.Name = "lblRemarksTitle";
            this.lblRemarksTitle.Size = new System.Drawing.Size(632, 32);
            this.lblRemarksTitle.TabIndex = 6;
            this.lblRemarksTitle.Values.Text = "Decision remarks";
            // 
            // txtRemarks
            // 
            this.txtRemarks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtRemarks.InputControlStyle = Krypton.Toolkit.InputControlStyle.Custom1;
            this.txtRemarks.Location = new System.Drawing.Point(0, 466);
            this.txtRemarks.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.txtRemarks.Multiline = true;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRemarks.Size = new System.Drawing.Size(632, 92);
            this.txtRemarks.TabIndex = 1;
            // 
            // lblNotice
            // 
            this.lblNotice.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNotice.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblNotice.Location = new System.Drawing.Point(0, 570);
            this.lblNotice.Margin = new System.Windows.Forms.Padding(0, 8, 0, 4);
            this.lblNotice.Name = "lblNotice";
            this.lblNotice.Size = new System.Drawing.Size(632, 64);
            this.lblNotice.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(161)))), ((int)(((byte)(98)))), ((int)(((byte)(7)))));
            this.lblNotice.TabIndex = 7;
            this.lblNotice.Values.Text = "Conditional approval does not authorize disbursement.\r\nAll required conditions an" +
    "d approval levels must be\r\nsatisfied before final approval.";
            // 
            // tableActions
            // 
            this.tableActions.ColumnCount = 3;
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 250F));
            this.tableActions.Controls.Add(this.btnCancel, 1, 0);
            this.tableActions.Controls.Add(this.btnConfirm, 2, 0);
            this.tableActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableActions.Location = new System.Drawing.Point(0, 638);
            this.tableActions.Margin = new System.Windows.Forms.Padding(0);
            this.tableActions.Name = "tableActions";
            this.tableActions.RowCount = 1;
            this.tableActions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableActions.Size = new System.Drawing.Size(632, 54);
            this.tableActions.TabIndex = 8;
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.ButtonStyle = Krypton.Toolkit.ButtonStyle.Alternate;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(272, 8);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(0, 3, 8, 3);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(102, 38);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Values.Text = "Cancel";
            // 
            // btnConfirm
            // 
            this.btnConfirm.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnConfirm.Location = new System.Drawing.Point(382, 8);
            this.btnConfirm.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Size = new System.Drawing.Size(250, 38);
            this.btnConfirm.TabIndex = 3;
            this.btnConfirm.Values.Text = "Confirm Conditional Approval";
            // 
            // ConditionalApprovalForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(680, 740);
            this.Controls.Add(this.panelBackground);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ConditionalApprovalForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Conditional Approval";
            ((System.ComponentModel.ISupportInitialize)(this.panelBackground)).EndInit();
            this.panelBackground.ResumeLayout(false);
            this.tableMain.ResumeLayout(false);
            this.tableMain.PerformLayout();
            this.tableSummary.ResumeLayout(false);
            this.tableSummary.PerformLayout();
            this.tableActions.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private KryptonPanel panelBackground;
        private TableLayoutPanel tableMain;

        // Header
        private KryptonLabel lblTitle;
        private KryptonLabel lblApplicationDescription;

        // Amount summary
        private TableLayoutPanel tableSummary;

        private KryptonLabel lblRequestedAmountTitle;
        private KryptonLabel lblRequestedAmount;

        private KryptonLabel lblApprovedAmountTitle;
        private KryptonLabel lblApprovedAmount;

        // Approval conditions
        private KryptonLabel lblConditionsTitle;
        private KryptonLabel lblConditionsDescription;
        private AppTextBox txtConditions;
        private KryptonLabel lblConditionsHint;

        // Decision remarks
        private KryptonLabel lblRemarksTitle;
        private AppTextBox txtRemarks;

        // Information notice
        private KryptonLabel lblNotice;

        // Footer actions
        private TableLayoutPanel tableActions;

        private KryptonButton btnCancel;
        private KryptonButton btnConfirm;
    }
}

using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;

namespace LendingSystem.Forms.Customers
{
    partial class CustomerLoanDetailsForm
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
            this.tableMain = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.lblTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblLoanStatus = new Krypton.Toolkit.KryptonLabel();
            this.lblLoanInformation = new Krypton.Toolkit.KryptonLabel();
            this.lblLoanAmount = new Krypton.Toolkit.KryptonLabel();
            this.lblLoanTerm = new Krypton.Toolkit.KryptonLabel();
            this.lblLoanAmountValue = new Krypton.Toolkit.KryptonLabel();
            this.lblLoanTermValue = new Krypton.Toolkit.KryptonLabel();
            this.lblInterestRate = new Krypton.Toolkit.KryptonLabel();
            this.lblInterestType = new Krypton.Toolkit.KryptonLabel();
            this.lblInterestRateValue = new Krypton.Toolkit.KryptonLabel();
            this.lblInterestTypeValue = new Krypton.Toolkit.KryptonLabel();
            this.lblInterestMethod = new Krypton.Toolkit.KryptonLabel();
            this.lblServiceCharge = new Krypton.Toolkit.KryptonLabel();
            this.lblInterestMethodValue = new Krypton.Toolkit.KryptonLabel();
            this.lblServiceChargeValue = new Krypton.Toolkit.KryptonLabel();
            this.lblReleaseDate = new Krypton.Toolkit.KryptonLabel();
            this.lblMaturityDate = new Krypton.Toolkit.KryptonLabel();
            this.lblReleaseDateValue = new Krypton.Toolkit.KryptonLabel();
            this.lblMaturityDateValue = new Krypton.Toolkit.KryptonLabel();
            this.lblFinancialSummary = new Krypton.Toolkit.KryptonLabel();
            this.lblTotalInterest = new Krypton.Toolkit.KryptonLabel();
            this.lblTotalPayable = new Krypton.Toolkit.KryptonLabel();
            this.lblTotalInterestValue = new Krypton.Toolkit.KryptonLabel();
            this.lblTotalPayableValue = new Krypton.Toolkit.KryptonLabel();
            this.lblMonthlyAmortization = new Krypton.Toolkit.KryptonLabel();
            this.lblOutstandingBalance = new Krypton.Toolkit.KryptonLabel();
            this.lblMonthlyAmortizationValue = new Krypton.Toolkit.KryptonLabel();
            this.lblOutstandingBalanceValue = new Krypton.Toolkit.KryptonLabel();
            this.btnClose = new Krypton.Toolkit.KryptonButton();
            this.tableMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableMain
            // 
            this.tableMain.ColumnCount = 2;
            this.tableMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableMain.Controls.Add(this.lblTitle, 0, 0);
            this.tableMain.Controls.Add(this.lblLoanStatus, 1, 0);
            this.tableMain.Controls.Add(this.lblLoanInformation, 0, 1);
            this.tableMain.Controls.Add(this.lblLoanAmount, 0, 2);
            this.tableMain.Controls.Add(this.lblLoanTerm, 1, 2);
            this.tableMain.Controls.Add(this.lblLoanAmountValue, 0, 3);
            this.tableMain.Controls.Add(this.lblLoanTermValue, 1, 3);
            this.tableMain.Controls.Add(this.lblInterestRate, 0, 4);
            this.tableMain.Controls.Add(this.lblInterestType, 1, 4);
            this.tableMain.Controls.Add(this.lblInterestRateValue, 0, 5);
            this.tableMain.Controls.Add(this.lblInterestTypeValue, 1, 5);
            this.tableMain.Controls.Add(this.lblInterestMethod, 0, 6);
            this.tableMain.Controls.Add(this.lblServiceCharge, 1, 6);
            this.tableMain.Controls.Add(this.lblInterestMethodValue, 0, 7);
            this.tableMain.Controls.Add(this.lblServiceChargeValue, 1, 7);
            this.tableMain.Controls.Add(this.lblReleaseDate, 0, 8);
            this.tableMain.Controls.Add(this.lblMaturityDate, 1, 8);
            this.tableMain.Controls.Add(this.lblReleaseDateValue, 0, 9);
            this.tableMain.Controls.Add(this.lblMaturityDateValue, 1, 9);
            this.tableMain.Controls.Add(this.lblFinancialSummary, 0, 10);
            this.tableMain.Controls.Add(this.lblTotalInterest, 0, 11);
            this.tableMain.Controls.Add(this.lblTotalPayable, 1, 11);
            this.tableMain.Controls.Add(this.lblTotalInterestValue, 0, 12);
            this.tableMain.Controls.Add(this.lblTotalPayableValue, 1, 12);
            this.tableMain.Controls.Add(this.lblMonthlyAmortization, 0, 13);
            this.tableMain.Controls.Add(this.lblOutstandingBalance, 1, 13);
            this.tableMain.Controls.Add(this.lblMonthlyAmortizationValue, 0, 14);
            this.tableMain.Controls.Add(this.lblOutstandingBalanceValue, 1, 14);
            this.tableMain.Controls.Add(this.btnClose, 1, 16);
            this.tableMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableMain.Location = new System.Drawing.Point(0, 0);
            this.tableMain.Name = "tableMain";
            this.tableMain.Padding = new System.Windows.Forms.Padding(24);
            this.tableMain.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.tableMain.RowCount = 17;
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.tableMain.Size = new System.Drawing.Size(915, 650);
            this.tableMain.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTitle.LabelStyle = Krypton.Toolkit.LabelStyle.TitlePanel;
            this.lblTitle.Location = new System.Drawing.Point(27, 33);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(119, 29);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Values.Text = "Loan Details";
            // 
            // lblLoanStatus
            // 
            this.lblLoanStatus.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblLoanStatus.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblLoanStatus.Location = new System.Drawing.Point(826, 38);
            this.lblLoanStatus.Name = "lblLoanStatus";
            this.lblLoanStatus.Size = new System.Drawing.Size(62, 20);
            this.lblLoanStatus.TabIndex = 1;
            this.lblLoanStatus.Values.Text = "Status: —";
            // 
            // lblLoanInformation
            // 
            this.lblLoanInformation.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.tableMain.SetColumnSpan(this.lblLoanInformation, 2);
            this.lblLoanInformation.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblLoanInformation.Location = new System.Drawing.Point(27, 82);
            this.lblLoanInformation.Name = "lblLoanInformation";
            this.lblLoanInformation.Size = new System.Drawing.Size(104, 20);
            this.lblLoanInformation.TabIndex = 2;
            this.lblLoanInformation.Values.Text = "Loan Information";
            // 
            // lblLoanAmount
            // 
            this.lblLoanAmount.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblLoanAmount.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblLoanAmount.Location = new System.Drawing.Point(27, 115);
            this.lblLoanAmount.Name = "lblLoanAmount";
            this.lblLoanAmount.Size = new System.Drawing.Size(84, 20);
            this.lblLoanAmount.TabIndex = 3;
            this.lblLoanAmount.Values.Text = "Loan Amount";
            // 
            // lblLoanTerm
            // 
            this.lblLoanTerm.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblLoanTerm.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblLoanTerm.Location = new System.Drawing.Point(460, 115);
            this.lblLoanTerm.Name = "lblLoanTerm";
            this.lblLoanTerm.Size = new System.Drawing.Size(68, 20);
            this.lblLoanTerm.TabIndex = 4;
            this.lblLoanTerm.Values.Text = "Loan Term";
            // 
            // lblLoanAmountValue
            // 
            this.lblLoanAmountValue.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblLoanAmountValue.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblLoanAmountValue.Location = new System.Drawing.Point(27, 145);
            this.lblLoanAmountValue.Name = "lblLoanAmountValue";
            this.lblLoanAmountValue.Size = new System.Drawing.Size(23, 20);
            this.lblLoanAmountValue.TabIndex = 5;
            this.lblLoanAmountValue.Values.Text = "—";
            // 
            // lblLoanTermValue
            // 
            this.lblLoanTermValue.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblLoanTermValue.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblLoanTermValue.Location = new System.Drawing.Point(460, 145);
            this.lblLoanTermValue.Name = "lblLoanTermValue";
            this.lblLoanTermValue.Size = new System.Drawing.Size(23, 20);
            this.lblLoanTermValue.TabIndex = 6;
            this.lblLoanTermValue.Values.Text = "—";
            // 
            // lblInterestRate
            // 
            this.lblInterestRate.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblInterestRate.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblInterestRate.Location = new System.Drawing.Point(27, 177);
            this.lblInterestRate.Name = "lblInterestRate";
            this.lblInterestRate.Size = new System.Drawing.Size(79, 20);
            this.lblInterestRate.TabIndex = 7;
            this.lblInterestRate.Values.Text = "Interest Rate";
            // 
            // lblInterestType
            // 
            this.lblInterestType.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblInterestType.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblInterestType.Location = new System.Drawing.Point(460, 177);
            this.lblInterestType.Name = "lblInterestType";
            this.lblInterestType.Size = new System.Drawing.Size(81, 20);
            this.lblInterestType.TabIndex = 8;
            this.lblInterestType.Values.Text = "Interest Type";
            // 
            // lblInterestRateValue
            // 
            this.lblInterestRateValue.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblInterestRateValue.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblInterestRateValue.Location = new System.Drawing.Point(27, 207);
            this.lblInterestRateValue.Name = "lblInterestRateValue";
            this.lblInterestRateValue.Size = new System.Drawing.Size(23, 20);
            this.lblInterestRateValue.TabIndex = 9;
            this.lblInterestRateValue.Values.Text = "—";
            // 
            // lblInterestTypeValue
            // 
            this.lblInterestTypeValue.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblInterestTypeValue.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblInterestTypeValue.Location = new System.Drawing.Point(460, 207);
            this.lblInterestTypeValue.Name = "lblInterestTypeValue";
            this.lblInterestTypeValue.Size = new System.Drawing.Size(23, 20);
            this.lblInterestTypeValue.TabIndex = 10;
            this.lblInterestTypeValue.Values.Text = "—";
            // 
            // lblInterestMethod
            // 
            this.lblInterestMethod.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblInterestMethod.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblInterestMethod.Location = new System.Drawing.Point(27, 239);
            this.lblInterestMethod.Name = "lblInterestMethod";
            this.lblInterestMethod.Size = new System.Drawing.Size(98, 20);
            this.lblInterestMethod.TabIndex = 11;
            this.lblInterestMethod.Values.Text = "Interest Method";
            // 
            // lblServiceCharge
            // 
            this.lblServiceCharge.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblServiceCharge.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblServiceCharge.Location = new System.Drawing.Point(460, 239);
            this.lblServiceCharge.Name = "lblServiceCharge";
            this.lblServiceCharge.Size = new System.Drawing.Size(91, 20);
            this.lblServiceCharge.TabIndex = 12;
            this.lblServiceCharge.Values.Text = "Service Charge";
            // 
            // lblInterestMethodValue
            // 
            this.lblInterestMethodValue.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblInterestMethodValue.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblInterestMethodValue.Location = new System.Drawing.Point(27, 269);
            this.lblInterestMethodValue.Name = "lblInterestMethodValue";
            this.lblInterestMethodValue.Size = new System.Drawing.Size(23, 20);
            this.lblInterestMethodValue.TabIndex = 13;
            this.lblInterestMethodValue.Values.Text = "—";
            // 
            // lblServiceChargeValue
            // 
            this.lblServiceChargeValue.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblServiceChargeValue.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblServiceChargeValue.Location = new System.Drawing.Point(460, 269);
            this.lblServiceChargeValue.Name = "lblServiceChargeValue";
            this.lblServiceChargeValue.Size = new System.Drawing.Size(23, 20);
            this.lblServiceChargeValue.TabIndex = 14;
            this.lblServiceChargeValue.Values.Text = "—";
            // 
            // lblReleaseDate
            // 
            this.lblReleaseDate.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblReleaseDate.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblReleaseDate.Location = new System.Drawing.Point(27, 301);
            this.lblReleaseDate.Name = "lblReleaseDate";
            this.lblReleaseDate.Size = new System.Drawing.Size(81, 20);
            this.lblReleaseDate.TabIndex = 15;
            this.lblReleaseDate.Values.Text = "Release Date";
            // 
            // lblMaturityDate
            // 
            this.lblMaturityDate.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblMaturityDate.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblMaturityDate.Location = new System.Drawing.Point(460, 301);
            this.lblMaturityDate.Name = "lblMaturityDate";
            this.lblMaturityDate.Size = new System.Drawing.Size(86, 20);
            this.lblMaturityDate.TabIndex = 16;
            this.lblMaturityDate.Values.Text = "Maturity Date";
            // 
            // lblReleaseDateValue
            // 
            this.lblReleaseDateValue.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblReleaseDateValue.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblReleaseDateValue.Location = new System.Drawing.Point(27, 331);
            this.lblReleaseDateValue.Name = "lblReleaseDateValue";
            this.lblReleaseDateValue.Size = new System.Drawing.Size(23, 20);
            this.lblReleaseDateValue.TabIndex = 17;
            this.lblReleaseDateValue.Values.Text = "—";
            // 
            // lblMaturityDateValue
            // 
            this.lblMaturityDateValue.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblMaturityDateValue.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblMaturityDateValue.Location = new System.Drawing.Point(460, 331);
            this.lblMaturityDateValue.Name = "lblMaturityDateValue";
            this.lblMaturityDateValue.Size = new System.Drawing.Size(23, 20);
            this.lblMaturityDateValue.TabIndex = 18;
            this.lblMaturityDateValue.Values.Text = "—";
            // 
            // lblFinancialSummary
            // 
            this.lblFinancialSummary.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.tableMain.SetColumnSpan(this.lblFinancialSummary, 2);
            this.lblFinancialSummary.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblFinancialSummary.Location = new System.Drawing.Point(27, 374);
            this.lblFinancialSummary.Name = "lblFinancialSummary";
            this.lblFinancialSummary.Size = new System.Drawing.Size(113, 20);
            this.lblFinancialSummary.TabIndex = 19;
            this.lblFinancialSummary.Values.Text = "Financial Summary";
            // 
            // lblTotalInterest
            // 
            this.lblTotalInterest.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTotalInterest.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblTotalInterest.Location = new System.Drawing.Point(27, 411);
            this.lblTotalInterest.Name = "lblTotalInterest";
            this.lblTotalInterest.Size = new System.Drawing.Size(82, 20);
            this.lblTotalInterest.TabIndex = 20;
            this.lblTotalInterest.Values.Text = "Total Interest";
            // 
            // lblTotalPayable
            // 
            this.lblTotalPayable.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTotalPayable.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblTotalPayable.Location = new System.Drawing.Point(460, 411);
            this.lblTotalPayable.Name = "lblTotalPayable";
            this.lblTotalPayable.Size = new System.Drawing.Size(83, 20);
            this.lblTotalPayable.TabIndex = 21;
            this.lblTotalPayable.Values.Text = "Total Payable";
            // 
            // lblTotalInterestValue
            // 
            this.lblTotalInterestValue.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTotalInterestValue.LabelStyle = Krypton.Toolkit.LabelStyle.TitlePanel;
            this.lblTotalInterestValue.Location = new System.Drawing.Point(27, 439);
            this.lblTotalInterestValue.Name = "lblTotalInterestValue";
            this.lblTotalInterestValue.Size = new System.Drawing.Size(31, 29);
            this.lblTotalInterestValue.TabIndex = 22;
            this.lblTotalInterestValue.Values.Text = "—";
            // 
            // lblTotalPayableValue
            // 
            this.lblTotalPayableValue.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTotalPayableValue.LabelStyle = Krypton.Toolkit.LabelStyle.TitlePanel;
            this.lblTotalPayableValue.Location = new System.Drawing.Point(460, 439);
            this.lblTotalPayableValue.Name = "lblTotalPayableValue";
            this.lblTotalPayableValue.Size = new System.Drawing.Size(31, 29);
            this.lblTotalPayableValue.TabIndex = 23;
            this.lblTotalPayableValue.Values.Text = "—";
            // 
            // lblMonthlyAmortization
            // 
            this.lblMonthlyAmortization.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblMonthlyAmortization.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblMonthlyAmortization.Location = new System.Drawing.Point(27, 479);
            this.lblMonthlyAmortization.Name = "lblMonthlyAmortization";
            this.lblMonthlyAmortization.Size = new System.Drawing.Size(130, 20);
            this.lblMonthlyAmortization.TabIndex = 24;
            this.lblMonthlyAmortization.Values.Text = "Monthly Amortization";
            // 
            // lblOutstandingBalance
            // 
            this.lblOutstandingBalance.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblOutstandingBalance.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblOutstandingBalance.Location = new System.Drawing.Point(460, 479);
            this.lblOutstandingBalance.Name = "lblOutstandingBalance";
            this.lblOutstandingBalance.Size = new System.Drawing.Size(123, 20);
            this.lblOutstandingBalance.TabIndex = 25;
            this.lblOutstandingBalance.Values.Text = "Outstanding Balance";
            // 
            // lblMonthlyAmortizationValue
            // 
            this.lblMonthlyAmortizationValue.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblMonthlyAmortizationValue.LabelStyle = Krypton.Toolkit.LabelStyle.TitlePanel;
            this.lblMonthlyAmortizationValue.Location = new System.Drawing.Point(27, 507);
            this.lblMonthlyAmortizationValue.Name = "lblMonthlyAmortizationValue";
            this.lblMonthlyAmortizationValue.Size = new System.Drawing.Size(31, 29);
            this.lblMonthlyAmortizationValue.TabIndex = 26;
            this.lblMonthlyAmortizationValue.Values.Text = "—";
            // 
            // lblOutstandingBalanceValue
            // 
            this.lblOutstandingBalanceValue.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblOutstandingBalanceValue.LabelStyle = Krypton.Toolkit.LabelStyle.TitlePanel;
            this.lblOutstandingBalanceValue.Location = new System.Drawing.Point(460, 507);
            this.lblOutstandingBalanceValue.Name = "lblOutstandingBalanceValue";
            this.lblOutstandingBalanceValue.Size = new System.Drawing.Size(31, 29);
            this.lblOutstandingBalanceValue.TabIndex = 27;
            this.lblOutstandingBalanceValue.Values.Text = "—";
            // 
            // btnClose
            // 
            this.btnClose.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Location = new System.Drawing.Point(768, 579);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(120, 40);
            this.btnClose.TabIndex = 0;
            this.btnClose.Values.Text = "Close";
            // 
            // CustomerLoanDetailsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(915, 650);
            this.Controls.Add(this.tableMain);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CustomerLoanDetailsForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Loan Details";
            this.tableMain.ResumeLayout(false);
            this.tableMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private KryptonTableLayoutPanel tableMain;

        private KryptonLabel lblTitle;
        private KryptonLabel lblLoanStatus;
        private KryptonLabel lblLoanInformation;

        private KryptonLabel lblLoanAmount;
        private KryptonLabel lblLoanAmountValue;

        private KryptonLabel lblLoanTerm;
        private KryptonLabel lblLoanTermValue;

        private KryptonLabel lblInterestRate;
        private KryptonLabel lblInterestRateValue;

        private KryptonLabel lblInterestType;
        private KryptonLabel lblInterestTypeValue;

        private KryptonLabel lblInterestMethod;
        private KryptonLabel lblInterestMethodValue;

        private KryptonLabel lblServiceCharge;
        private KryptonLabel lblServiceChargeValue;

        private KryptonLabel lblReleaseDate;
        private KryptonLabel lblReleaseDateValue;

        private KryptonLabel lblMaturityDate;
        private KryptonLabel lblMaturityDateValue;

        private KryptonLabel lblFinancialSummary;

        private KryptonLabel lblTotalInterest;
        private KryptonLabel lblTotalInterestValue;

        private KryptonLabel lblTotalPayable;
        private KryptonLabel lblTotalPayableValue;

        private KryptonLabel lblMonthlyAmortization;
        private KryptonLabel lblMonthlyAmortizationValue;

        private KryptonLabel lblOutstandingBalance;
        private KryptonLabel lblOutstandingBalanceValue;

        private KryptonButton btnClose;
    }
}
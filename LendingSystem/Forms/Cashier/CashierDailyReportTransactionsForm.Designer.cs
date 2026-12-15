using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;
using LendingSystem.Theme;

namespace LendingSystem.Forms.Cashier
{
    partial class CashierDailyReportTransactionsForm
    {
        private IContainer components = null;
        private TableLayoutPanel tableMain;
        private KryptonLabel lblTitle;
        private KryptonLabel lblDescription;
        private KryptonDataGridView dgvTransactions;
        private KryptonDataGridViewTextBoxColumn colTransactionId;
        private KryptonDataGridViewTextBoxColumn colTransactionDate;
        private KryptonDataGridViewTextBoxColumn colBorrower;
        private KryptonDataGridViewTextBoxColumn colType;
        private KryptonDataGridViewTextBoxColumn colMethod;
        private KryptonDataGridViewTextBoxColumn colAmount;
        private KryptonLabel lblRecordCount;
        private KryptonButton btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new Container();
            this.tableMain = new TableLayoutPanel();
            this.lblTitle = new KryptonLabel();
            this.lblDescription = new KryptonLabel();
            this.dgvTransactions = new KryptonDataGridView();
            this.colTransactionId = new KryptonDataGridViewTextBoxColumn();
            this.colTransactionDate = new KryptonDataGridViewTextBoxColumn();
            this.colBorrower = new KryptonDataGridViewTextBoxColumn();
            this.colType = new KryptonDataGridViewTextBoxColumn();
            this.colMethod = new KryptonDataGridViewTextBoxColumn();
            this.colAmount = new KryptonDataGridViewTextBoxColumn();
            this.lblRecordCount = new KryptonLabel();
            this.btnClose = new KryptonButton();
            ((ISupportInitialize)(this.dgvTransactions)).BeginInit();
            this.tableMain.SuspendLayout();
            this.SuspendLayout();
            //
            // tableMain
            //
            this.tableMain.BackColor = ThemeColors.Background;
            this.tableMain.ColumnCount = 2;
            this.tableMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tableMain.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            this.tableMain.Controls.Add(this.lblTitle, 0, 0);
            this.tableMain.Controls.Add(this.lblDescription, 0, 1);
            this.tableMain.Controls.Add(this.dgvTransactions, 0, 2);
            this.tableMain.SetColumnSpan(this.dgvTransactions, 2);
            this.tableMain.Controls.Add(this.lblRecordCount, 0, 3);
            this.tableMain.Controls.Add(this.btnClose, 1, 3);
            this.tableMain.Dock = DockStyle.Fill;
            this.tableMain.Padding = new Padding(18);
            this.tableMain.RowCount = 4;
            this.tableMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            this.tableMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            this.tableMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tableMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            this.tableMain.Name = "tableMain";
            //
            // lblTitle
            //
            this.lblTitle.Dock = DockStyle.Fill;
            this.lblTitle.LabelStyle = LabelStyle.TitlePanel;
            this.lblTitle.Values.Text = "Daily Transactions";
            //
            // lblDescription
            //
            this.lblDescription.Dock = DockStyle.Fill;
            this.lblDescription.LabelStyle = LabelStyle.Custom2;
            //
            // dgvTransactions
            //
            this.dgvTransactions.AllowUserToAddRows = false;
            this.dgvTransactions.AllowUserToDeleteRows = false;
            this.dgvTransactions.AllowUserToResizeRows = false;
            this.dgvTransactions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTransactions.BackgroundColor = ThemeColors.Surface;
            this.dgvTransactions.BorderStyle = BorderStyle.None;
            this.dgvTransactions.ColumnHeadersHeight = 38;
            this.dgvTransactions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvTransactions.Columns.AddRange(new DataGridViewColumn[] {
                this.colTransactionId,
                this.colTransactionDate,
                this.colBorrower,
                this.colType,
                this.colMethod,
                this.colAmount});
            this.dgvTransactions.Dock = DockStyle.Fill;
            this.dgvTransactions.MultiSelect = false;
            this.dgvTransactions.ReadOnly = true;
            this.dgvTransactions.RowHeadersVisible = false;
            this.dgvTransactions.RowTemplate.Height = 30;
            this.dgvTransactions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvTransactions.Name = "dgvTransactions";
            //
            // columns
            //
            this.colTransactionId.FillWeight = 12F;
            this.colTransactionId.HeaderText = "Transaction ID";
            this.colTransactionId.Name = "colTransactionId";
            this.colTransactionId.ReadOnly = true;
            this.colTransactionDate.FillWeight = 22F;
            this.colTransactionDate.HeaderText = "Date and time";
            this.colTransactionDate.Name = "colTransactionDate";
            this.colTransactionDate.ReadOnly = true;
            this.colBorrower.FillWeight = 24F;
            this.colBorrower.HeaderText = "Borrower";
            this.colBorrower.Name = "colBorrower";
            this.colBorrower.ReadOnly = true;
            this.colType.FillWeight = 14F;
            this.colType.HeaderText = "Transaction";
            this.colType.Name = "colType";
            this.colType.ReadOnly = true;
            this.colMethod.FillWeight = 15F;
            this.colMethod.HeaderText = "Method";
            this.colMethod.Name = "colMethod";
            this.colMethod.ReadOnly = true;
            this.colAmount.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            this.colAmount.FillWeight = 17F;
            this.colAmount.HeaderText = "Amount";
            this.colAmount.Name = "colAmount";
            this.colAmount.ReadOnly = true;
            //
            // lblRecordCount
            //
            this.lblRecordCount.Anchor = AnchorStyles.Left;
            this.lblRecordCount.LabelStyle = LabelStyle.Custom2;
            //
            // btnClose
            //
            this.btnClose.Dock = DockStyle.Fill;
            this.btnClose.Values.Text = "Close";
            //
            // CashierDailyReportTransactionsForm
            //
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = ThemeColors.Background;
            this.ClientSize = new Size(1050, 620);
            this.Controls.Add(this.tableMain);
            this.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular);
            this.MinimumSize = new Size(780, 450);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Daily Transactions";
            this.tableMain.ResumeLayout(false);
            this.tableMain.PerformLayout();
            ((ISupportInitialize)(this.dgvTransactions)).EndInit();
            this.ResumeLayout(false);
        }
    }
}

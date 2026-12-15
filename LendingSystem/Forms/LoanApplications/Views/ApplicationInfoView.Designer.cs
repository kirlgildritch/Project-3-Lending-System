using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;

namespace LendingSystem.Forms.LoanApplications.Views
{
    partial class ApplicationInfoView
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
            this.tableMain = new KryptonTableLayoutPanel();
            this.lblHeading = new KryptonLabel();
            this.dgvDetails = new KryptonDataGridView();
            this.colField = new KryptonDataGridViewTextBoxColumn();
            this.colValue = new KryptonDataGridViewTextBoxColumn();
            this.tableMain.SuspendLayout();
            ((ISupportInitialize)(this.dgvDetails)).BeginInit();
            this.SuspendLayout();
            // 
            // tableMain
            // 
            this.tableMain.ColumnCount = 1;
            this.tableMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tableMain.Controls.Add(this.lblHeading, 0, 0);
            this.tableMain.Controls.Add(this.dgvDetails, 0, 1);
            this.tableMain.Dock = DockStyle.Fill;
            this.tableMain.Margin = Padding.Empty;
            this.tableMain.Name = "tableMain";
            this.tableMain.RowCount = 2;
            this.tableMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            this.tableMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tableMain.TabIndex = 0;
            // 
            // lblHeading
            // 
            this.lblHeading.Anchor = AnchorStyles.Left;
            this.lblHeading.LabelStyle = LabelStyle.TitlePanel;
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.TabIndex = 0;
            this.lblHeading.Values.Text = "Application information";
            // 
            // dgvDetails
            // 
            this.dgvDetails.AllowUserToAddRows = false;
            this.dgvDetails.AllowUserToDeleteRows = false;
            this.dgvDetails.AllowUserToResizeRows = false;
            this.dgvDetails.AutoGenerateColumns = false;
            this.dgvDetails.AutoGenerateKryptonColumns = false;
            this.dgvDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDetails.Columns.AddRange(new DataGridViewColumn[] {
                this.colField,
                this.colValue});
            this.dgvDetails.Dock = DockStyle.Fill;
            this.dgvDetails.MultiSelect = false;
            this.dgvDetails.Name = "dgvDetails";
            this.dgvDetails.ReadOnly = true;
            this.dgvDetails.RowHeadersVisible = false;
            this.dgvDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvDetails.TabIndex = 1;
            // 
            // colField
            // 
            this.colField.DataPropertyName = "Field";
            this.colField.FillWeight = 35F;
            this.colField.HeaderText = "Information";
            this.colField.Name = "colField";
            this.colField.ReadOnly = true;
            // 
            // colValue
            // 
            this.colValue.DataPropertyName = "Value";
            this.colValue.FillWeight = 65F;
            this.colValue.HeaderText = "Details";
            this.colValue.Name = "colValue";
            this.colValue.ReadOnly = true;
            // 
            // ApplicationInfoView
            // 
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.Controls.Add(this.tableMain);
            this.Name = "ApplicationInfoView";
            this.Size = new Size(850, 470);
            this.tableMain.ResumeLayout(false);
            ((ISupportInitialize)(this.dgvDetails)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private KryptonTableLayoutPanel tableMain;
        private KryptonLabel lblHeading;
        private KryptonDataGridView dgvDetails;
        private KryptonDataGridViewTextBoxColumn colField;
        private KryptonDataGridViewTextBoxColumn colValue;
    }
}

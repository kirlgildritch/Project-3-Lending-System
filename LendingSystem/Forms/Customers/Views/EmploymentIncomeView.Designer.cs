using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;
using LendingSystem.Controls;

namespace LendingSystem.Forms.Customers.Views
{
    partial class EmploymentIncomeView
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
            this.tableMain = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.lblTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblDescription = new Krypton.Toolkit.KryptonLabel();
            this.lblEmploymentStatus = new Krypton.Toolkit.KryptonLabel();
            this.lblEmployerName = new Krypton.Toolkit.KryptonLabel();
            this.cmbEmploymentStatus = new LendingSystem.Controls.AppComboBox();
            this.txtEmployerName = new LendingSystem.Controls.AppTextBox();
            this.lblOccupation = new Krypton.Toolkit.KryptonLabel();
            this.lblMonthlyIncome = new Krypton.Toolkit.KryptonLabel();
            this.txtOccupation = new LendingSystem.Controls.AppTextBox();
            this.txtMonthlyIncome = new LendingSystem.Controls.AppTextBox();
            this.lblEmploymentStartDate = new Krypton.Toolkit.KryptonLabel();
            this.dtpEmploymentStartDate = new LendingSystem.Controls.AppDateTimePicker();
            this.tableActions = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.lblRequiredFields = new Krypton.Toolkit.KryptonLabel();
            this.btnReset = new Krypton.Toolkit.KryptonButton();
            this.btnSave = new Krypton.Toolkit.KryptonButton();
            this.tableMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbEmploymentStatus)).BeginInit();
            this.tableActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableMain
            // 
            this.tableMain.ColumnCount = 2;
            this.tableMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableMain.Controls.Add(this.lblTitle, 0, 0);
            this.tableMain.Controls.Add(this.lblDescription, 0, 1);
            this.tableMain.Controls.Add(this.lblEmploymentStatus, 0, 2);
            this.tableMain.Controls.Add(this.lblEmployerName, 1, 2);
            this.tableMain.Controls.Add(this.cmbEmploymentStatus, 0, 3);
            this.tableMain.Controls.Add(this.txtEmployerName, 1, 3);
            this.tableMain.Controls.Add(this.lblOccupation, 0, 4);
            this.tableMain.Controls.Add(this.lblMonthlyIncome, 1, 4);
            this.tableMain.Controls.Add(this.txtOccupation, 0, 5);
            this.tableMain.Controls.Add(this.txtMonthlyIncome, 1, 5);
            this.tableMain.Controls.Add(this.lblEmploymentStartDate, 0, 6);
            this.tableMain.Controls.Add(this.dtpEmploymentStartDate, 0, 7);
            this.tableMain.Controls.Add(this.tableActions, 0, 9);
            this.tableMain.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableMain.Location = new System.Drawing.Point(0, 0);
            this.tableMain.Margin = new System.Windows.Forms.Padding(0);
            this.tableMain.Name = "tableMain";
            this.tableMain.Padding = new System.Windows.Forms.Padding(20, 16, 20, 16);
            this.tableMain.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.tableMain.RowCount = 10;
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.tableMain.Size = new System.Drawing.Size(1050, 370);
            this.tableMain.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.tableMain.SetColumnSpan(this.lblTitle, 2);
            this.lblTitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom1;
            this.lblTitle.Location = new System.Drawing.Point(23, 21);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(136, 20);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Values.Text = "Employment && Income";
            // 
            // lblDescription
            // 
            this.lblDescription.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.tableMain.SetColumnSpan(this.lblDescription, 2);
            this.lblDescription.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblDescription.Location = new System.Drawing.Point(23, 49);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(400, 20);
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Values.Text = "View and update the customer\'s employment and financial information.";
            // 
            // lblEmploymentStatus
            // 
            this.lblEmploymentStatus.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblEmploymentStatus.Location = new System.Drawing.Point(23, 74);
            this.lblEmploymentStatus.Name = "lblEmploymentStatus";
            this.lblEmploymentStatus.Size = new System.Drawing.Size(125, 20);
            this.lblEmploymentStatus.TabIndex = 2;
            this.lblEmploymentStatus.Values.Text = "Employment Status *";
            // 
            // lblEmployerName
            // 
            this.lblEmployerName.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblEmployerName.Location = new System.Drawing.Point(528, 74);
            this.lblEmployerName.Name = "lblEmployerName";
            this.lblEmployerName.Size = new System.Drawing.Size(98, 20);
            this.lblEmployerName.TabIndex = 3;
            this.lblEmployerName.Values.Text = "Employer Name";
            // 
            // cmbEmploymentStatus
            // 
            this.cmbEmploymentStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbEmploymentStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEmploymentStatus.Items.AddRange(new object[] {
            "Employed",
            "Self-Employed",
            "Unemployed",
            "Retired"});
            this.cmbEmploymentStatus.Location = new System.Drawing.Point(23, 105);
            this.cmbEmploymentStatus.Name = "cmbEmploymentStatus";
            this.cmbEmploymentStatus.Size = new System.Drawing.Size(499, 22);
            this.cmbEmploymentStatus.TabIndex = 0;
            this.cmbEmploymentStatus.SelectedIndexChanged += new System.EventHandler(this.cmbEmploymentStatus_SelectedIndexChanged);
            // 
            // txtEmployerName
            // 
            this.txtEmployerName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtEmployerName.Location = new System.Drawing.Point(528, 98);
            this.txtEmployerName.MaxLength = 150;
            this.txtEmployerName.Name = "txtEmployerName";
            this.txtEmployerName.Size = new System.Drawing.Size(499, 36);
            this.txtEmployerName.TabIndex = 1;
            // 
            // lblOccupation
            // 
            this.lblOccupation.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblOccupation.Location = new System.Drawing.Point(23, 140);
            this.lblOccupation.Name = "lblOccupation";
            this.lblOccupation.Size = new System.Drawing.Size(73, 20);
            this.lblOccupation.TabIndex = 4;
            this.lblOccupation.Values.Text = "Occupation";
            // 
            // lblMonthlyIncome
            // 
            this.lblMonthlyIncome.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblMonthlyIncome.Location = new System.Drawing.Point(528, 140);
            this.lblMonthlyIncome.Name = "lblMonthlyIncome";
            this.lblMonthlyIncome.Size = new System.Drawing.Size(118, 20);
            this.lblMonthlyIncome.TabIndex = 5;
            this.lblMonthlyIncome.Values.Text = "Monthly Income (₱)";
            // 
            // txtOccupation
            // 
            this.txtOccupation.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtOccupation.Location = new System.Drawing.Point(23, 164);
            this.txtOccupation.MaxLength = 100;
            this.txtOccupation.Name = "txtOccupation";
            this.txtOccupation.Size = new System.Drawing.Size(499, 36);
            this.txtOccupation.TabIndex = 2;
            // 
            // txtMonthlyIncome
            // 
            this.txtMonthlyIncome.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMonthlyIncome.Location = new System.Drawing.Point(528, 164);
            this.txtMonthlyIncome.MaxLength = 32;
            this.txtMonthlyIncome.Name = "txtMonthlyIncome";
            this.txtMonthlyIncome.Size = new System.Drawing.Size(499, 36);
            this.txtMonthlyIncome.TabIndex = 3;
            // 
            // lblEmploymentStartDate
            // 
            this.lblEmploymentStartDate.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblEmploymentStartDate.Location = new System.Drawing.Point(23, 206);
            this.lblEmploymentStartDate.Name = "lblEmploymentStartDate";
            this.lblEmploymentStartDate.Size = new System.Drawing.Size(137, 20);
            this.lblEmploymentStartDate.TabIndex = 6;
            this.lblEmploymentStartDate.Values.Text = "Employment Start Date";
            // 
            // dtpEmploymentStartDate
            // 
            this.dtpEmploymentStartDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpEmploymentStartDate.Checked = false;
            this.dtpEmploymentStartDate.CustomFormat = "yyyy-MM-dd";
            this.dtpEmploymentStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpEmploymentStartDate.Location = new System.Drawing.Point(23, 237);
            this.dtpEmploymentStartDate.Name = "dtpEmploymentStartDate";
            this.dtpEmploymentStartDate.PaletteMode = Krypton.Toolkit.PaletteMode.Microsoft365Silver;
            this.dtpEmploymentStartDate.ShowCheckBox = true;
            this.dtpEmploymentStartDate.Size = new System.Drawing.Size(499, 21);
            this.dtpEmploymentStartDate.TabIndex = 4;
            // 
            // tableActions
            // 
            this.tableActions.ColumnCount = 3;
            this.tableMain.SetColumnSpan(this.tableActions, 2);
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 145F));
            this.tableActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 145F));
            this.tableActions.Controls.Add(this.lblRequiredFields, 0, 0);
            this.tableActions.Controls.Add(this.btnReset, 1, 0);
            this.tableActions.Controls.Add(this.btnSave, 2, 0);
            this.tableActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableActions.Location = new System.Drawing.Point(20, 302);
            this.tableActions.Margin = new System.Windows.Forms.Padding(0);
            this.tableActions.Name = "tableActions";
            this.tableActions.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.tableActions.RowCount = 1;
            this.tableActions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableActions.Size = new System.Drawing.Size(1010, 52);
            this.tableActions.TabIndex = 7;
            // 
            // lblRequiredFields
            // 
            this.lblRequiredFields.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblRequiredFields.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblRequiredFields.Location = new System.Drawing.Point(3, 16);
            this.lblRequiredFields.Name = "lblRequiredFields";
            this.lblRequiredFields.Size = new System.Drawing.Size(100, 20);
            this.lblRequiredFields.TabIndex = 0;
            this.lblRequiredFields.Values.Text = "* Required fields";
            // 
            // btnReset
            // 
            this.btnReset.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnReset.ButtonStyle = Krypton.Toolkit.ButtonStyle.Alternate;
            this.btnReset.Location = new System.Drawing.Point(723, 7);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(139, 38);
            this.btnReset.TabIndex = 5;
            this.btnReset.Values.Text = "Reset Changes";
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.Location = new System.Drawing.Point(868, 7);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(139, 38);
            this.btnSave.TabIndex = 6;
            this.btnSave.Values.Text = "Save Changes";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // EmploymentIncomeView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.Controls.Add(this.tableMain);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "EmploymentIncomeView";
            this.Size = new System.Drawing.Size(1050, 500);
            this.tableMain.ResumeLayout(false);
            this.tableMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbEmploymentStatus)).EndInit();
            this.tableActions.ResumeLayout(false);
            this.tableActions.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private KryptonTableLayoutPanel tableMain;
        private KryptonTableLayoutPanel tableActions;

        private KryptonLabel lblTitle;
        private KryptonLabel lblDescription;

        private KryptonLabel lblEmploymentStatus;
        private KryptonLabel lblEmployerName;
        private KryptonLabel lblOccupation;
        private KryptonLabel lblMonthlyIncome;
        private KryptonLabel lblEmploymentStartDate;

        private AppComboBox cmbEmploymentStatus;
        private AppTextBox txtEmployerName;
        private AppTextBox txtOccupation;
        private AppTextBox txtMonthlyIncome;
        private LendingSystem.Controls.AppDateTimePicker dtpEmploymentStartDate;

        private KryptonLabel lblRequiredFields;
        private KryptonButton btnReset;
        private KryptonButton btnSave;
    }
}
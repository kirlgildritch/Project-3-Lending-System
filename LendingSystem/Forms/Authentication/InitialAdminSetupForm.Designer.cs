namespace LendingSystem.Forms.Authentication
{
    partial class InitialAdminSetupForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(InitialAdminSetupForm));
            this.kryptonTableLayoutPanel1 = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.panelSetup = new Krypton.Toolkit.KryptonPanel();
            this.tableSetupCenter = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.tableSetupContent = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.lblSubtitle = new Krypton.Toolkit.KryptonLabel();
            this.lblTitle = new Krypton.Toolkit.KryptonLabel();
            this.tableNameParts = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.lblFirstName = new Krypton.Toolkit.KryptonLabel();
            this.lblMiddleName = new Krypton.Toolkit.KryptonLabel();
            this.lblLastName = new Krypton.Toolkit.KryptonLabel();
            this.lblUsername = new Krypton.Toolkit.KryptonLabel();
            this.lblPassword = new Krypton.Toolkit.KryptonLabel();
            this.lblConfirmPassword = new Krypton.Toolkit.KryptonLabel();
            this.lblFooter = new Krypton.Toolkit.KryptonLabel();
            this.txtFirstName = new Krypton.Toolkit.KryptonTextBox();
            this.txtMiddleName = new Krypton.Toolkit.KryptonTextBox();
            this.txtLastName = new Krypton.Toolkit.KryptonTextBox();
            this.txtUsername = new Krypton.Toolkit.KryptonTextBox();
            this.txtPassword = new Krypton.Toolkit.KryptonTextBox();
            this.btnTogglPassword = new Krypton.Toolkit.ButtonSpecAny();
            this.txtConfirmPassword = new Krypton.Toolkit.KryptonTextBox();
            this.btnToggleConfirmPassword = new Krypton.Toolkit.ButtonSpecAny();
            this.btnCreateAdmin = new Krypton.Toolkit.KryptonButton();
            this.panelBranding = new Krypton.Toolkit.KryptonPanel();
            this.tableBranding = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.lblBrandTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblBrandDescription = new Krypton.Toolkit.KryptonLabel();
            this.picBrandLogo = new Krypton.Toolkit.KryptonPictureBox();
            this.kryptonTableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelSetup)).BeginInit();
            this.panelSetup.SuspendLayout();
            this.tableSetupCenter.SuspendLayout();
            this.tableSetupContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelBranding)).BeginInit();
            this.panelBranding.SuspendLayout();
            this.tableBranding.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBrandLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // kryptonTableLayoutPanel1
            // 
            this.kryptonTableLayoutPanel1.ColumnCount = 2;
            this.kryptonTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.kryptonTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.kryptonTableLayoutPanel1.Controls.Add(this.panelSetup, 1, 0);
            this.kryptonTableLayoutPanel1.Controls.Add(this.panelBranding, 0, 0);
            this.kryptonTableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kryptonTableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.kryptonTableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.kryptonTableLayoutPanel1.Name = "kryptonTableLayoutPanel1";
            this.kryptonTableLayoutPanel1.RowCount = 1;
            this.kryptonTableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.kryptonTableLayoutPanel1.Size = new System.Drawing.Size(984, 611);
            this.kryptonTableLayoutPanel1.TabIndex = 0;
            // 
            // panelSetup
            // 
            this.panelSetup.Controls.Add(this.tableSetupCenter);
            this.panelSetup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelSetup.Location = new System.Drawing.Point(393, 0);
            this.panelSetup.Margin = new System.Windows.Forms.Padding(0);
            this.panelSetup.Name = "panelSetup";
            this.panelSetup.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.panelSetup.Size = new System.Drawing.Size(591, 611);
            this.panelSetup.TabIndex = 1;
            // 
            // tableSetupCenter
            // 
            this.tableSetupCenter.ColumnCount = 3;
            this.tableSetupCenter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableSetupCenter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 380F));
            this.tableSetupCenter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableSetupCenter.Controls.Add(this.tableSetupContent, 1, 1);
            this.tableSetupCenter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableSetupCenter.Location = new System.Drawing.Point(0, 0);
            this.tableSetupCenter.Margin = new System.Windows.Forms.Padding(0);
            this.tableSetupCenter.Name = "tableSetupCenter";
            this.tableSetupCenter.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.tableSetupCenter.RowCount = 3;
            this.tableSetupCenter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableSetupCenter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 480F));
            this.tableSetupCenter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableSetupCenter.Size = new System.Drawing.Size(591, 611);
            this.tableSetupCenter.TabIndex = 0;
            // 
            // tableSetupContent
            // 
            this.tableSetupContent.ColumnCount = 1;
            this.tableSetupContent.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableSetupContent.Controls.Add(this.lblSubtitle, 0, 1);
            this.tableSetupContent.Controls.Add(this.lblTitle, 0, 0);
            this.tableSetupContent.Controls.Add(this.lblUsername, 0, 5);
            this.tableSetupContent.Controls.Add(this.lblPassword, 0, 7);
            this.tableSetupContent.Controls.Add(this.lblConfirmPassword, 0, 9);
            this.tableSetupContent.Controls.Add(this.lblFooter, 0, 12);
            this.tableSetupContent.Controls.Add(this.tableNameParts, 0, 3);
            this.tableSetupContent.SetRowSpan(this.tableNameParts, 2);
            this.tableSetupContent.Controls.Add(this.txtUsername, 0, 6);
            this.tableSetupContent.Controls.Add(this.txtPassword, 0, 8);
            this.tableSetupContent.Controls.Add(this.txtConfirmPassword, 0, 10);
            this.tableSetupContent.Controls.Add(this.btnCreateAdmin, 0, 11);
            this.tableSetupContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableSetupContent.Location = new System.Drawing.Point(105, 65);
            this.tableSetupContent.Margin = new System.Windows.Forms.Padding(0);
            this.tableSetupContent.Name = "tableSetupContent";
            this.tableSetupContent.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.tableSetupContent.RowCount = 13;
            this.tableSetupContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tableSetupContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableSetupContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 15F));
            this.tableSetupContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableSetupContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableSetupContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableSetupContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableSetupContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableSetupContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableSetupContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableSetupContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableSetupContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tableSetupContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableSetupContent.Size = new System.Drawing.Size(380, 480);
            this.tableSetupContent.TabIndex = 0;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblSubtitle.Location = new System.Drawing.Point(3, 48);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(223, 20);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Values.Text = "Set up your first administrator account.\t";
            // 
            // lblTitle
            // 
            this.lblTitle.LabelStyle = Krypton.Toolkit.LabelStyle.TitlePanel;
            this.lblTitle.Location = new System.Drawing.Point(3, 3);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(196, 29);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Values.Text = "Create Administrator";
            // 
            // tableNameParts
            // 
            this.tableNameParts.ColumnCount = 3;
            this.tableNameParts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tableNameParts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tableNameParts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
            this.tableNameParts.RowCount = 2;
            this.tableNameParts.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableNameParts.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableNameParts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableNameParts.Margin = new System.Windows.Forms.Padding(0);
            this.tableNameParts.Name = "tableNameParts";
            this.tableNameParts.Controls.Add(this.lblFirstName, 0, 0);
            this.tableNameParts.Controls.Add(this.lblMiddleName, 1, 0);
            this.tableNameParts.Controls.Add(this.lblLastName, 2, 0);
            this.tableNameParts.Controls.Add(this.txtFirstName, 0, 1);
            this.tableNameParts.Controls.Add(this.txtMiddleName, 1, 1);
            this.tableNameParts.Controls.Add(this.txtLastName, 2, 1);
            this.lblFirstName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.TabIndex = 2;
            this.lblFirstName.Values.Text = "First Name *";
            this.lblMiddleName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMiddleName.Name = "lblMiddleName";
            this.lblMiddleName.TabIndex = 3;
            this.lblMiddleName.Values.Text = "Middle (optional)";
            this.lblLastName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.TabIndex = 4;
            this.lblLastName.Values.Text = "Last Name *";
            // 
            // lblUsername
            // 
            this.lblUsername.Location = new System.Drawing.Point(3, 158);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(65, 20);
            this.lblUsername.TabIndex = 3;
            this.lblUsername.Values.Text = "Username";
            // 
            // lblPassword
            // 
            this.lblPassword.Location = new System.Drawing.Point(3, 223);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(62, 20);
            this.lblPassword.TabIndex = 4;
            this.lblPassword.Values.Text = "Password";
            // 
            // lblConfirmPassword
            // 
            this.lblConfirmPassword.Location = new System.Drawing.Point(3, 288);
            this.lblConfirmPassword.Name = "lblConfirmPassword";
            this.lblConfirmPassword.Size = new System.Drawing.Size(109, 20);
            this.lblConfirmPassword.TabIndex = 5;
            this.lblConfirmPassword.Values.Text = "Confirm Password";
            // 
            // lblFooter
            // 
            this.lblFooter.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblFooter.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblFooter.Location = new System.Drawing.Point(103, 413);
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.Size = new System.Drawing.Size(173, 20);
            this.lblFooter.TabIndex = 6;
            this.lblFooter.Values.Text = "One-time system initialization";
            // 
            // Name input fields
            // 
            this.txtFirstName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtFirstName.Margin = new System.Windows.Forms.Padding(0, 3, 4, 3);
            this.txtFirstName.MaxLength = 75;
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.TabIndex = 0;
            this.txtMiddleName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMiddleName.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtMiddleName.MaxLength = 75;
            this.txtMiddleName.Name = "txtMiddleName";
            this.txtMiddleName.TabIndex = 1;
            this.txtLastName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLastName.Margin = new System.Windows.Forms.Padding(4, 3, 0, 3);
            this.txtLastName.MaxLength = 75;
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.TabIndex = 2;
            // 
            // txtUsername
            // 
            this.txtUsername.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtUsername.Location = new System.Drawing.Point(0, 183);
            this.txtUsername.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(380, 23);
            this.txtUsername.TabIndex = 3;
            // 
            // txtPassword
            // 
            this.txtPassword.ButtonSpecs.Add(this.btnTogglPassword);
            this.txtPassword.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPassword.Location = new System.Drawing.Point(0, 248);
            this.txtPassword.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '●';
            this.txtPassword.Size = new System.Drawing.Size(380, 23);
            this.txtPassword.TabIndex = 4;
            this.txtPassword.UseSystemPasswordChar = true;
            // 
            // btnTogglPassword
            // 
            this.btnTogglPassword.Edge = Krypton.Toolkit.PaletteRelativeEdgeAlign.Far;
            this.btnTogglPassword.Image = ((System.Drawing.Image)(resources.GetObject("btnTogglPassword.Image")));
            this.btnTogglPassword.ToolTipTitle = "Show Password";
            this.btnTogglPassword.UniqueName = "5a28fdb7e4c54e558ad982291d6d06da";
            this.btnTogglPassword.Click += new System.EventHandler(this.btnTogglPassword_Click);
            // 
            // txtConfirmPassword
            // 
            this.txtConfirmPassword.ButtonSpecs.Add(this.btnToggleConfirmPassword);
            this.txtConfirmPassword.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtConfirmPassword.Location = new System.Drawing.Point(0, 313);
            this.txtConfirmPassword.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.PasswordChar = '●';
            this.txtConfirmPassword.Size = new System.Drawing.Size(380, 23);
            this.txtConfirmPassword.TabIndex = 5;
            this.txtConfirmPassword.UseSystemPasswordChar = true;
            // 
            // btnToggleConfirmPassword
            // 
            this.btnToggleConfirmPassword.Edge = Krypton.Toolkit.PaletteRelativeEdgeAlign.Far;
            this.btnToggleConfirmPassword.Image = ((System.Drawing.Image)(resources.GetObject("btnToggleConfirmPassword.Image")));
            this.btnToggleConfirmPassword.ToolTipTitle = "Show Password";
            this.btnToggleConfirmPassword.UniqueName = "bea04c082b764a358a36b5151fa97263";
            this.btnToggleConfirmPassword.Click += new System.EventHandler(this.btnToggleConfirmPassword_Click);
            // 
            // btnCreateAdmin
            // 
            this.btnCreateAdmin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCreateAdmin.Location = new System.Drawing.Point(0, 362);
            this.btnCreateAdmin.Margin = new System.Windows.Forms.Padding(0, 12, 0, 8);
            this.btnCreateAdmin.Name = "btnCreateAdmin";
            this.btnCreateAdmin.Size = new System.Drawing.Size(380, 40);
            this.btnCreateAdmin.TabIndex = 4;
            this.btnCreateAdmin.Values.Text = "Create Administrator";
            this.btnCreateAdmin.Click += new System.EventHandler(this.btnCreateAdmin_Click);
            // 
            // panelBranding
            // 
            this.panelBranding.Controls.Add(this.tableBranding);
            this.panelBranding.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBranding.Location = new System.Drawing.Point(0, 0);
            this.panelBranding.Margin = new System.Windows.Forms.Padding(0);
            this.panelBranding.Name = "panelBranding";
            this.panelBranding.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.HeaderCustom1;
            this.panelBranding.Size = new System.Drawing.Size(393, 611);
            this.panelBranding.TabIndex = 0;
            // 
            // tableBranding
            // 
            this.tableBranding.ColumnCount = 1;
            this.tableBranding.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableBranding.Controls.Add(this.lblBrandTitle, 0, 2);
            this.tableBranding.Controls.Add(this.lblBrandDescription, 0, 3);
            this.tableBranding.Controls.Add(this.picBrandLogo, 0, 1);
            this.tableBranding.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableBranding.Location = new System.Drawing.Point(0, 0);
            this.tableBranding.Margin = new System.Windows.Forms.Padding(0);
            this.tableBranding.Name = "tableBranding";
            this.tableBranding.Padding = new System.Windows.Forms.Padding(30, 0, 30, 0);
            this.tableBranding.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelCustom1;
            this.tableBranding.RowCount = 5;
            this.tableBranding.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableBranding.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.tableBranding.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableBranding.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tableBranding.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableBranding.Size = new System.Drawing.Size(393, 611);
            this.tableBranding.TabIndex = 2;
            // 
            // lblBrandTitle
            // 
            this.lblBrandTitle.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblBrandTitle.LabelStyle = Krypton.Toolkit.LabelStyle.TitleControl;
            this.lblBrandTitle.Location = new System.Drawing.Point(121, 300);
            this.lblBrandTitle.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.lblBrandTitle.Name = "lblBrandTitle";
            this.lblBrandTitle.Size = new System.Drawing.Size(151, 29);
            this.lblBrandTitle.TabIndex = 1;
            this.lblBrandTitle.Values.Text = "Lending System";
            // 
            // lblBrandDescription
            // 
            this.lblBrandDescription.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblBrandDescription.LabelStyle = Krypton.Toolkit.LabelStyle.Custom3;
            this.lblBrandDescription.Location = new System.Drawing.Point(112, 360);
            this.lblBrandDescription.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.lblBrandDescription.Name = "lblBrandDescription";
            this.lblBrandDescription.Size = new System.Drawing.Size(168, 20);
            this.lblBrandDescription.TabIndex = 2;
            this.lblBrandDescription.Values.Text = "Loan Origination && Servicing";
            // 
            // picBrandLogo
            // 
            this.picBrandLogo.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.picBrandLogo.Image = ((System.Drawing.Image)(resources.GetObject("picBrandLogo.Image")));
            this.picBrandLogo.Location = new System.Drawing.Point(156, 213);
            this.picBrandLogo.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.picBrandLogo.Name = "picBrandLogo";
            this.picBrandLogo.Size = new System.Drawing.Size(80, 74);
            this.picBrandLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBrandLogo.TabIndex = 0;
            this.picBrandLogo.TabStop = false;
            // 
            // InitialAdminSetupForm
            // 
            this.AcceptButton = this.btnCreateAdmin;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 611);
            this.Controls.Add(this.kryptonTableLayoutPanel1);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "InitialAdminSetupForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "\tLending System — Administrator Setup";
            this.kryptonTableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelSetup)).EndInit();
            this.panelSetup.ResumeLayout(false);
            this.tableSetupCenter.ResumeLayout(false);
            this.tableSetupContent.ResumeLayout(false);
            this.tableSetupContent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelBranding)).EndInit();
            this.panelBranding.ResumeLayout(false);
            this.tableBranding.ResumeLayout(false);
            this.tableBranding.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBrandLogo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Krypton.Toolkit.KryptonTableLayoutPanel kryptonTableLayoutPanel1;
        private Krypton.Toolkit.KryptonPanel panelSetup;
        private Krypton.Toolkit.KryptonPanel panelBranding;
        private Krypton.Toolkit.KryptonTableLayoutPanel tableSetupCenter;
        private Krypton.Toolkit.KryptonTableLayoutPanel tableBranding;
        private Krypton.Toolkit.KryptonLabel lblBrandTitle;
        private Krypton.Toolkit.KryptonLabel lblBrandDescription;
        private Krypton.Toolkit.KryptonPictureBox picBrandLogo;
        private Krypton.Toolkit.KryptonTableLayoutPanel tableSetupContent;
        private Krypton.Toolkit.KryptonLabel lblFooter;
        private Krypton.Toolkit.KryptonLabel lblSubtitle;
        private Krypton.Toolkit.KryptonLabel lblTitle;
        private Krypton.Toolkit.KryptonTableLayoutPanel tableNameParts;
        private Krypton.Toolkit.KryptonLabel lblFirstName;
        private Krypton.Toolkit.KryptonLabel lblMiddleName;
        private Krypton.Toolkit.KryptonLabel lblLastName;
        private Krypton.Toolkit.KryptonLabel lblUsername;
        private Krypton.Toolkit.KryptonLabel lblPassword;
        private Krypton.Toolkit.KryptonLabel lblConfirmPassword;
        private Krypton.Toolkit.KryptonTextBox txtFirstName;
        private Krypton.Toolkit.KryptonTextBox txtMiddleName;
        private Krypton.Toolkit.KryptonTextBox txtLastName;
        private Krypton.Toolkit.KryptonTextBox txtUsername;
        private Krypton.Toolkit.KryptonTextBox txtPassword;
        private Krypton.Toolkit.KryptonTextBox txtConfirmPassword;
        private Krypton.Toolkit.KryptonButton btnCreateAdmin;
        private Krypton.Toolkit.ButtonSpecAny btnToggleConfirmPassword;
        private Krypton.Toolkit.ButtonSpecAny btnTogglPassword;
    }
}

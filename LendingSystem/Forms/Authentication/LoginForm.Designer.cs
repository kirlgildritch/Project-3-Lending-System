namespace LendingSystem.Forms.Authentication
{
    partial class LoginForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            this.tableMain = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.panelBranding = new Krypton.Toolkit.KryptonPanel();
            this.tableBranding = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.lblBrandTitle = new Krypton.Toolkit.KryptonLabel();
            this.lblBrandDescription = new Krypton.Toolkit.KryptonLabel();
            this.picBrandLogo = new Krypton.Toolkit.KryptonPictureBox();
            this.panelLogin = new Krypton.Toolkit.KryptonPanel();
            this.tableLoginCenter = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.tableLoginContent = new Krypton.Toolkit.KryptonTableLayoutPanel();
            this.lblWelcome = new Krypton.Toolkit.KryptonLabel();
            this.txtUsername = new Krypton.Toolkit.KryptonTextBox();
            this.txtPassword = new Krypton.Toolkit.KryptonTextBox();
            this.btnTogglePassword = new Krypton.Toolkit.ButtonSpecAny();
            this.lblSubtitle = new Krypton.Toolkit.KryptonLabel();
            this.lblUsername = new Krypton.Toolkit.KryptonLabel();
            this.lblPassword = new Krypton.Toolkit.KryptonLabel();
            this.btnLogin = new Krypton.Toolkit.KryptonButton();
            this.lblFooter = new Krypton.Toolkit.KryptonLabel();
            this.tableMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelBranding)).BeginInit();
            this.panelBranding.SuspendLayout();
            this.tableBranding.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBrandLogo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelLogin)).BeginInit();
            this.panelLogin.SuspendLayout();
            this.tableLoginCenter.SuspendLayout();
            this.tableLoginContent.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableMain
            // 
            this.tableMain.ColumnCount = 2;
            this.tableMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tableMain.Controls.Add(this.panelBranding, 0, 0);
            this.tableMain.Controls.Add(this.panelLogin, 1, 0);
            this.tableMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableMain.Location = new System.Drawing.Point(0, 0);
            this.tableMain.Margin = new System.Windows.Forms.Padding(0);
            this.tableMain.Name = "tableMain";
            this.tableMain.RowCount = 1;
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableMain.Size = new System.Drawing.Size(1148, 749);
            this.tableMain.TabIndex = 0;
            // 
            // panelBranding
            // 
            this.panelBranding.Controls.Add(this.tableBranding);
            this.panelBranding.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBranding.Location = new System.Drawing.Point(0, 0);
            this.panelBranding.Margin = new System.Windows.Forms.Padding(0);
            this.panelBranding.Name = "panelBranding";
            this.panelBranding.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelCustom1;
            this.panelBranding.Size = new System.Drawing.Size(459, 749);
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
            this.tableBranding.Size = new System.Drawing.Size(459, 749);
            this.tableBranding.TabIndex = 0;
            // 
            // lblBrandTitle
            // 
            this.lblBrandTitle.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblBrandTitle.LabelStyle = Krypton.Toolkit.LabelStyle.TitleControl;
            this.lblBrandTitle.Location = new System.Drawing.Point(154, 369);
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
            this.lblBrandDescription.Location = new System.Drawing.Point(145, 429);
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
            this.picBrandLogo.Location = new System.Drawing.Point(189, 282);
            this.picBrandLogo.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.picBrandLogo.Name = "picBrandLogo";
            this.picBrandLogo.Size = new System.Drawing.Size(80, 74);
            this.picBrandLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBrandLogo.TabIndex = 0;
            this.picBrandLogo.TabStop = false;
            // 
            // panelLogin
            // 
            this.panelLogin.Controls.Add(this.tableLoginCenter);
            this.panelLogin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelLogin.Location = new System.Drawing.Point(463, 3);
            this.panelLogin.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.panelLogin.Name = "panelLogin";
            this.panelLogin.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.panelLogin.Size = new System.Drawing.Size(681, 743);
            this.panelLogin.TabIndex = 1;
            // 
            // tableLoginCenter
            // 
            this.tableLoginCenter.ColumnCount = 3;
            this.tableLoginCenter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLoginCenter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 360F));
            this.tableLoginCenter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLoginCenter.Controls.Add(this.tableLoginContent, 1, 1);
            this.tableLoginCenter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLoginCenter.Location = new System.Drawing.Point(0, 0);
            this.tableLoginCenter.Margin = new System.Windows.Forms.Padding(0);
            this.tableLoginCenter.Name = "tableLoginCenter";
            this.tableLoginCenter.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.tableLoginCenter.RowCount = 3;
            this.tableLoginCenter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLoginCenter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 381F));
            this.tableLoginCenter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLoginCenter.Size = new System.Drawing.Size(681, 743);
            this.tableLoginCenter.TabIndex = 0;
            // 
            // tableLoginContent
            // 
            this.tableLoginContent.ColumnCount = 1;
            this.tableLoginContent.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLoginContent.Controls.Add(this.lblWelcome, 0, 0);
            this.tableLoginContent.Controls.Add(this.txtUsername, 0, 4);
            this.tableLoginContent.Controls.Add(this.txtPassword, 0, 6);
            this.tableLoginContent.Controls.Add(this.lblSubtitle, 0, 1);
            this.tableLoginContent.Controls.Add(this.lblUsername, 0, 3);
            this.tableLoginContent.Controls.Add(this.lblPassword, 0, 5);
            this.tableLoginContent.Controls.Add(this.btnLogin, 0, 7);
            this.tableLoginContent.Controls.Add(this.lblFooter, 0, 8);
            this.tableLoginContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLoginContent.Location = new System.Drawing.Point(160, 181);
            this.tableLoginContent.Margin = new System.Windows.Forms.Padding(0);
            this.tableLoginContent.Name = "tableLoginContent";
            this.tableLoginContent.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelAlternate;
            this.tableLoginContent.RowCount = 9;
            this.tableLoginContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tableLoginContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLoginContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLoginContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLoginContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tableLoginContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLoginContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tableLoginContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 65F));
            this.tableLoginContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLoginContent.Size = new System.Drawing.Size(360, 381);
            this.tableLoginContent.TabIndex = 0;
            // 
            // lblWelcome
            // 
            this.lblWelcome.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblWelcome.LabelStyle = Krypton.Toolkit.LabelStyle.TitlePanel;
            this.lblWelcome.Location = new System.Drawing.Point(4, 7);
            this.lblWelcome.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(140, 29);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Values.Text = "Welcome Back";
            // 
            // txtUsername
            // 
            this.txtUsername.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtUsername.Location = new System.Drawing.Point(4, 122);
            this.txtUsername.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(352, 23);
            this.txtUsername.TabIndex = 0;
            // 
            // txtPassword
            // 
            this.txtPassword.AllowButtonSpecToolTips = true;
            this.txtPassword.ButtonSpecs.Add(this.btnTogglePassword);
            this.txtPassword.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPassword.Location = new System.Drawing.Point(4, 191);
            this.txtPassword.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '●';
            this.txtPassword.Size = new System.Drawing.Size(352, 23);
            this.txtPassword.TabIndex = 1;
            this.txtPassword.UseSystemPasswordChar = true;
            // 
            // btnTogglePassword
            // 
            this.btnTogglePassword.Edge = Krypton.Toolkit.PaletteRelativeEdgeAlign.Far;
            this.btnTogglePassword.Image = ((System.Drawing.Image)(resources.GetObject("btnTogglePassword.Image")));
            this.btnTogglePassword.ToolTipTitle = "Show password";
            this.btnTogglePassword.UniqueName = "a3bfbcd842d642029fb4ccf01f2c1c6e";
            this.btnTogglePassword.Click += new System.EventHandler(this.btnTogglePassword_Click);
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblSubtitle.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblSubtitle.Location = new System.Drawing.Point(4, 49);
            this.lblSubtitle.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(178, 20);
            this.lblSubtitle.TabIndex = 2;
            this.lblSubtitle.Values.Text = "Sign in to access your account.";
            // 
            // lblUsername
            // 
            this.lblUsername.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblUsername.Location = new System.Drawing.Point(4, 97);
            this.lblUsername.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(65, 20);
            this.lblUsername.TabIndex = 3;
            this.lblUsername.Values.Text = "Username";
            // 
            // lblPassword
            // 
            this.lblPassword.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblPassword.Location = new System.Drawing.Point(4, 166);
            this.lblPassword.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(62, 20);
            this.lblPassword.TabIndex = 4;
            this.lblPassword.Values.Text = "Password";
            // 
            // btnLogin
            // 
            this.btnLogin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnLogin.Location = new System.Drawing.Point(0, 244);
            this.btnLogin.Margin = new System.Windows.Forms.Padding(0, 12, 0, 8);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(360, 45);
            this.btnLogin.TabIndex = 2;
            this.btnLogin.Values.Text = "Sign In";
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // lblFooter
            // 
            this.lblFooter.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblFooter.LabelStyle = Krypton.Toolkit.LabelStyle.Custom2;
            this.lblFooter.Location = new System.Drawing.Point(103, 300);
            this.lblFooter.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.Size = new System.Drawing.Size(154, 20);
            this.lblFooter.TabIndex = 1;
            this.lblFooter.Values.Text = "Authorized personnel only";
            // 
            // LoginForm
            // 
            this.AcceptButton = this.btnLogin;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1148, 749);
            this.Controls.Add(this.tableMain);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(1047, 766);
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Lending System — Sign In";
            this.tableMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelBranding)).EndInit();
            this.panelBranding.ResumeLayout(false);
            this.tableBranding.ResumeLayout(false);
            this.tableBranding.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBrandLogo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelLogin)).EndInit();
            this.panelLogin.ResumeLayout(false);
            this.tableLoginCenter.ResumeLayout(false);
            this.tableLoginContent.ResumeLayout(false);
            this.tableLoginContent.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Krypton.Toolkit.KryptonTableLayoutPanel tableMain;
        private Krypton.Toolkit.KryptonPanel panelBranding;
        private Krypton.Toolkit.KryptonPanel panelLogin;
        private Krypton.Toolkit.KryptonTableLayoutPanel tableBranding;
        private Krypton.Toolkit.KryptonPictureBox picBrandLogo;
        private Krypton.Toolkit.KryptonLabel lblBrandTitle;
        private Krypton.Toolkit.KryptonLabel lblBrandDescription;
        private Krypton.Toolkit.KryptonTableLayoutPanel tableLoginCenter;
        private Krypton.Toolkit.KryptonTableLayoutPanel tableLoginContent;
        private Krypton.Toolkit.KryptonLabel lblFooter;
        private Krypton.Toolkit.KryptonLabel lblWelcome;
        private Krypton.Toolkit.KryptonLabel lblSubtitle;
        private Krypton.Toolkit.KryptonLabel lblPassword;
        private Krypton.Toolkit.KryptonLabel lblUsername;
        private Krypton.Toolkit.KryptonTextBox txtUsername;
        private Krypton.Toolkit.KryptonTextBox txtPassword;
        private Krypton.Toolkit.KryptonButton btnLogin;
        private Krypton.Toolkit.ButtonSpecAny btnTogglePassword;
    }
}
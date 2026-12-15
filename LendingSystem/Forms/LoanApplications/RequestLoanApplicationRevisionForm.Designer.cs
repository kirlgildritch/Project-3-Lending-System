using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;
using LendingSystem.Theme;

namespace LendingSystem.Forms.LoanApplications
{
    partial class RequestLoanApplicationRevisionForm
    {
        private KryptonTableLayoutPanel tableMain;
        private KryptonLabel lblTitle;
        private KryptonLabel lblApplicationReference;
        private KryptonLabel lblInstructions;
        private KryptonTextBox txtRevisionRemarks;
        private KryptonTableLayoutPanel tableActions;
        private KryptonButton btnCancel;
        private KryptonButton btnSendRequest;

        private void InitializeComponent()
        {
            tableMain = new KryptonTableLayoutPanel();
            lblTitle = new KryptonLabel();
            lblApplicationReference = new KryptonLabel();
            lblInstructions = new KryptonLabel();
            txtRevisionRemarks = new KryptonTextBox();
            tableActions = new KryptonTableLayoutPanel();
            btnCancel = new KryptonButton();
            btnSendRequest = new KryptonButton();
            tableMain.SuspendLayout();
            tableActions.SuspendLayout();
            SuspendLayout();

            tableMain.ColumnCount = 1;
            tableMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableMain.Controls.Add(lblTitle, 0, 0);
            tableMain.Controls.Add(lblApplicationReference, 0, 1);
            tableMain.Controls.Add(lblInstructions, 0, 2);
            tableMain.Controls.Add(txtRevisionRemarks, 0, 3);
            tableMain.Controls.Add(tableActions, 0, 4);
            tableMain.Dock = DockStyle.Fill;
            tableMain.Padding = new Padding(22);
            tableMain.RowCount = 5;
            tableMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            tableMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            tableMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tableMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));

            lblTitle.Dock = DockStyle.Fill;
            lblTitle.LabelStyle = LabelStyle.TitlePanel;
            lblTitle.Values.Text = "Request Borrower Revision";
            lblApplicationReference.Dock = DockStyle.Fill;
            lblApplicationReference.LabelStyle = LabelStyle.Custom2;
            lblInstructions.Dock = DockStyle.Fill;
            lblInstructions.Values.Text = "Describe the corrections or documents needed (up to 500 characters).";

            txtRevisionRemarks.Dock = DockStyle.Fill;
            txtRevisionRemarks.Multiline = true;
            txtRevisionRemarks.MaxLength = 500;
            txtRevisionRemarks.ScrollBars = ScrollBars.Vertical;
            txtRevisionRemarks.StateCommon.Border.Rounding = 5;
            txtRevisionRemarks.StateCommon.Border.Width = 1;
            txtRevisionRemarks.StateCommon.Border.Color1 = ThemeColors.Border;
            txtRevisionRemarks.StateCommon.Content.Font = new Font("Segoe UI", 10F);

            tableActions.ColumnCount = 3;
            tableActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableActions.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            tableActions.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170F));
            tableActions.Controls.Add(btnCancel, 1, 0);
            tableActions.Controls.Add(btnSendRequest, 2, 0);
            tableActions.Dock = DockStyle.Fill;
            tableActions.RowCount = 1;
            tableActions.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            btnCancel.Anchor = AnchorStyles.Right;
            btnCancel.ButtonStyle = ButtonStyle.Alternate;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Size = new Size(100, 36);
            btnCancel.Values.Text = "Cancel";

            btnSendRequest.Anchor = AnchorStyles.Right;
            btnSendRequest.ButtonStyle = ButtonStyle.Custom2;
            btnSendRequest.Size = new Size(160, 36);
            btnSendRequest.Values.Text = "Request Revision";

            AcceptButton = btnSendRequest;
            CancelButton = btnCancel;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(620, 390);
            Controls.Add(tableMain);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "RequestLoanApplicationRevisionForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Request Borrower Revision";

            tableActions.ResumeLayout(false);
            tableMain.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}

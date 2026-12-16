using System.Drawing;
using System.Windows.Forms;
using Krypton.Toolkit;

namespace LendingSystem.Forms.Customers
{
    partial class PortalProfileComparisonForm
    {
        private KryptonLabel lblTitle;
        private KryptonLabel lblNote;
        private KryptonDataGridView dgvComparison;
        private KryptonButton btnClose;
        private KryptonButton btnAcceptChanges;

        private void InitializeComponent()
        {
            lblTitle = new KryptonLabel(); lblNote = new KryptonLabel();
            dgvComparison = new KryptonDataGridView(); btnClose = new KryptonButton(); btnAcceptChanges = new KryptonButton();
            ((System.ComponentModel.ISupportInitialize)dgvComparison).BeginInit(); SuspendLayout();
            Text = "Borrower Portal Profile"; StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(820, 480); MinimumSize = new Size(720, 420); Font = new Font("Segoe UI", 9.75F);
            lblTitle.Location = new Point(20, 16); lblTitle.Size = new Size(760, 28); lblTitle.LabelStyle = LabelStyle.TitlePanel;
            lblNote.Location = new Point(20, 52); lblNote.Size = new Size(770, 42); lblNote.AutoSize = false;
            dgvComparison.Location = new Point(20, 104); dgvComparison.Size = new Size(780, 300);
            dgvComparison.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvComparison.ReadOnly = false; dgvComparison.AllowUserToAddRows = false; dgvComparison.AllowUserToDeleteRows = false;
            dgvComparison.MultiSelect = false; dgvComparison.RowHeadersVisible = false; dgvComparison.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvComparison.DefaultCellStyle.WrapMode = DataGridViewTriState.True; dgvComparison.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvComparison.Columns.Add(new KryptonDataGridViewCheckBoxColumn { HeaderText = "Accept", Name = "colAccept", Width = 65 });
            dgvComparison.Columns.Add(new KryptonDataGridViewTextBoxColumn { HeaderText = "Field", Name = "colField", FillWeight = 24, ReadOnly = true });
            dgvComparison.Columns.Add(new KryptonDataGridViewTextBoxColumn { HeaderText = "Borrower Portal", Name = "colPortal", FillWeight = 38, ReadOnly = true });
            dgvComparison.Columns.Add(new KryptonDataGridViewTextBoxColumn { HeaderText = "Customer Record", Name = "colCustomer", FillWeight = 38, ReadOnly = true });
            dgvComparison.CurrentCellDirtyStateChanged += dgvComparison_CurrentCellDirtyStateChanged;
            dgvComparison.CellValueChanged += dgvComparison_CellValueChanged;
            btnAcceptChanges.Location = new Point(492, 426); btnAcceptChanges.Size = new Size(180, 36); btnAcceptChanges.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnAcceptChanges.Values.Text = "Accept Selected Changes"; btnAcceptChanges.Enabled = false; btnAcceptChanges.Click += btnAcceptChanges_Click;
            btnClose.Location = new Point(680, 426); btnClose.Size = new Size(120, 36); btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnClose.Values.Text = "Close"; btnClose.DialogResult = DialogResult.Cancel;
            Controls.AddRange(new Control[] { lblTitle, lblNote, dgvComparison, btnAcceptChanges, btnClose });
            CancelButton = btnClose; ((System.ComponentModel.ISupportInitialize)dgvComparison).EndInit(); ResumeLayout(false);
        }
    }
}

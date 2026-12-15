using LendingSystem.Models;
using System.Windows.Forms;

namespace LendingSystem.Forms.Administration
{
    public partial class AuditLogDetailsForm : LendingSystem.Forms.Base.AppForm
    {
        public AuditLogDetailsForm()
        {
            InitializeComponent();
        }

        internal AuditLogDetailsForm(AuditLog record) : this()
        {
            if (!UserFormSupport.IsAdmin)
                return;

            lblAuditLogId.Values.Text = $"Audit record #{record.Id}";
            lblUsername.Values.Text = record.Username;
            lblRole.Values.Text = record.Role;
            lblAction.Values.Text = record.Action;
            lblModule.Values.Text = record.Module;
            lblDateTime.Values.Text = record.OccurredAt.ToString("MMM dd, yyyy hh:mm:ss tt");
            lblAffectedRecord.Values.Text = record.Record;
            lblResult.Values.Text = record.Result;
            txtDescription.Text = record.Result == "Failed"
                ? "Sign-in attempt failed. Entered credentials are never recorded."
                : $"{record.Username} · {record.Action} · {record.Record}";

            foreach (var change in record.Changes)
                dgvChanges.Rows.Add(change.Field, change.Previous, change.Current);
            dgvChanges.ClearSelection();
            if (record.Changes.Count == 0)
                lblChangesDescription.Values.Text = "No field values recorded for this activity.";
        }

        protected override void SetVisibleCore(bool value)
        {
            if (value && !DesignMode && !UserFormSupport.IsAdmin)
            {
                DialogResult = DialogResult.Cancel;
                return;
            }

            base.SetVisibleCore(value);
        }
    }
}

using System.Data;
using System.Windows.Forms;

namespace LendingSystem.Forms.LoanApplications
{
    public partial class SubmissionHistoryForm : LendingSystem.Forms.Base.AppForm
    {
        public SubmissionHistoryForm()
        {
            InitializeComponent();
            dgvHistory.AutoGenerateColumns = false;
        }

        public SubmissionHistoryForm(string reference, DataTable history) : this()
        {
            Text = $"Submission History - {reference}";
            lblReference.Values.Text = $"{reference}  ·  Latest changes first";
            dgvHistory.DataSource = history;
            int count = history.Rows.Count;
            lblCount.Values.Text = count == 0 ? "No history recorded for this submission."
                : count == 1 ? "1 activity recorded" : $"{count} activities recorded";
        }
    }
}

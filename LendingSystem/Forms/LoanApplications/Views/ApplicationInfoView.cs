using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace LendingSystem.Forms.LoanApplications.Views
{
    public partial class ApplicationInfoView : UserControl
    {
        private sealed class DetailRow
        {
            public string Field { get; set; }
            public string Value { get; set; }
        }

        public ApplicationInfoView()
        {
            InitializeComponent();
        }

        public void Display(string heading, IEnumerable<KeyValuePair<string, string>> values)
        {
            lblHeading.Values.Text = heading ?? string.Empty;
            dgvDetails.DataSource = (values ?? Enumerable.Empty<KeyValuePair<string, string>>())
                .Select(item => new DetailRow
                {
                    Field = item.Key,
                    Value = string.IsNullOrWhiteSpace(item.Value) ? "—" : item.Value
                })
                .ToList();
            dgvDetails.ClearSelection();
        }
    }
}

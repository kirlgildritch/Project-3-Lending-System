using System.Windows.Forms;

namespace LendingSystem.Theme
{
    public partial class ThemePreviewForm : LendingSystem.Forms.Base.AppForm
    {
        public ThemePreviewForm()
        {
            InitializeComponent();

            kryptonDataGridView1.Columns.Add("CustomerId", "Customer ID");
            kryptonDataGridView1.Columns.Add("FullName", "Full Name");

            kryptonDataGridView1.Rows.Add("CUS-001", "Juan Dela Cruz");
            kryptonDataGridView1.Rows.Add("CUS-002", "Maria Santos");
            kryptonDataGridView1.Rows.Add("CUS-003", "Pedro Garcia");
        }

        private void kryptonDataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}

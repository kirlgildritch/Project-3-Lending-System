using LendingSystem.Controls;
using LendingSystem.Managers;
using LendingSystem.Models;
using LendingSystem.Security;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LendingSystem.Forms.Administration
{
    public partial class AuditLogForm : LendingSystem.Forms.Base.AppForm
    {
        private readonly AuditLogManager _manager = new AuditLogManager();
        private AuditFilter _applied;
        private AuditPage _page;
        private bool _busy;

        public AuditLogForm()
        {
            InitializeComponent();
            Load += async (s, e) => await LoadPage(new AuditFilter(), reloadOptions: true);
            btnRefresh.Click += async (s, e) => await LoadPage(_applied ?? new AuditFilter(), reloadOptions: true);
            btnClearFilters.Click += async (s, e) => await LoadPage(new AuditFilter(), reloadOptions: true);
            btnApplyFilters.Click += async (s, e) => await ApplyFilters();
            txtSearch.KeyDown += SearchKeyDown;
            btnPreviousPage.Click += async (s, e) => await LoadPage(_applied, _page.Number - 1, _page.SnapshotId);
            btnNextPage.Click += async (s, e) => await LoadPage(_applied, _page.Number + 1, _page.SnapshotId);
            dgvAuditLogs.SelectionChanged += (s, e) => UpdateActions();
            dgvAuditLogs.CellDoubleClick += async (s, e) =>
            {
                if (e.RowIndex >= 0)
                    await ViewDetails();
            };
            btnViewDetails.Click += async (s, e) => await ViewDetails();
            btnExport.Click += Export;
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

        private async void SearchKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;

            e.SuppressKeyPress = true;
            await ApplyFilters();
        }

        private Task ApplyFilters()
        {
            if (dtpFromDate.Value.Date > dtpToDate.Value.Date)
            {
                MessageBox.Show(this, "The start date must be on or before the end date.", Text);
                return Task.CompletedTask;
            }

            return LoadPage(new AuditFilter
            {
                Search = txtSearch.Text.Trim(),
                Username = SelectedFilter(cmbUser),
                Action = SelectedFilter(cmbAction),
                Module = SelectedFilter(cmbModule),
                From = dtpFromDate.Value.Date,
                To = dtpToDate.Value.Date
            });
        }

        private static string SelectedFilter(AppComboBox combo) =>
            combo.SelectedIndex > 0 ? combo.SelectedItem as string : null;

        private static void SetOptions(AppComboBox combo, string[] options, string selected)
        {
            object all = combo.Items[0];
            combo.Items.Clear();
            combo.Items.Add(all);
            combo.Items.AddRange(options);
            combo.SelectedIndex = selected == null ? 0 : Array.IndexOf(options, selected) + 1;
        }

        private async Task LoadPage(AuditFilter filter, int number = 1, long? snapshot = null, bool reloadOptions = false)
        {
            await RunAsync(() => _manager.GetPage(filter, number, snapshot, reloadOptions), page =>
            {
                _page = page;
                _applied = filter;
                if (reloadOptions)
                {
                    txtSearch.Text = filter.Search ?? "";
                    SetOptions(cmbUser, page.Users, filter.Username);
                    SetOptions(cmbAction, page.Actions, filter.Action);
                    SetOptions(cmbModule, page.Modules, filter.Module);
                    dtpFromDate.Value = filter.From ?? page.FirstDate;
                    dtpToDate.Value = filter.To ?? page.Today;
                }

                lblActivitiesToday.Values.Text = page.ActivitiesToday.ToString("N0");
                lblActiveUsersToday.Values.Text = page.ActiveUsersToday.ToString("N0");
                lblFailedLoginsToday.Values.Text = page.FailedLoginsToday.ToString("N0");
                dgvAuditLogs.Rows.Clear();
                foreach (var log in page.Records)
                    dgvAuditLogs.Rows.Add(log.Id, log.OccurredAt, log.Username, log.Action, log.Module, log.Result);

                dgvAuditLogs.ClearSelection();
                dgvAuditLogs.CurrentCell = null;
                long first = (number - 1L) * AuditPage.PageSize + 1;
                lblRecordCount.Values.Text = page.Total == 0
                    ? "No matching activities."
                    : $"{first:N0}–{first + page.Records.Count - 1:N0} of {page.Total:N0} activities";
                lblPageNumber.Values.Text = page.Total == 0 ? "Page —" : $"{number} / {page.Pages}";
            });
        }

        private long? SelectedId => dgvAuditLogs.SelectedRows.Count == 0
            ? null : dgvAuditLogs.SelectedRows[0].Cells[colAuditLogId.Index].Value as long?;

        private void UpdateActions()
        {
            long? id = SelectedId;
            lblSelectedRecord.Values.Text = id.HasValue
                ? $"Audit record #{id}" : "Select an activity to view details.";
            btnViewDetails.Enabled = !_busy && id.HasValue;
            btnPreviousPage.Enabled = !_busy && _page?.Number > 1;
            btnNextPage.Enabled = !_busy && _page != null && _page.Number < _page.Pages;
            btnExport.Enabled = !_busy && _page?.Total > 0;
        }

        private async Task ViewDetails()
        {
            long? id = SelectedId;
            if (!id.HasValue)
                return;

            await RunAsync(() => _manager.GetDetails(id.Value), record =>
            {
                using (var dialog = new AuditLogDetailsForm(record))
                    dialog.ShowDialog(this);
            });
        }

        private async void Export(object sender, EventArgs e)
        {
            if (_busy || _page == null || !UserFormSupport.IsAdmin)
                return;

            using (var dialog = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv",
                FileName = $"AuditLogs-{_page.Today:yyyyMMdd}.csv",
                OverwritePrompt = true
            })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                string path = dialog.FileName;
                var page = _page;
                var filter = _applied;
                await RunAsync(() =>
                {
                    _manager.Export(filter, page.SnapshotId, path);
                    return page.Total;
                }, count => MessageBox.Show(this, $"Exported {count:N0} activities.", Text));
            }
        }

        private async Task RunAsync<T>(Func<T> work, Action<T> display)
        {
            if (_busy || !UserFormSupport.IsAdmin)
                return;

            var admin = UserSession.CurrentUser;
            SetBusy(true);
            try
            {
                T result = await Task.Run(work);
                if (!IsDisposed && UserSession.CurrentUser == admin && UserFormSupport.IsAdmin)
                    display(result);
            }
            catch (Exception)
            {
                if (IsDisposed)
                    return;
                _page = null;
                dgvAuditLogs.Rows.Clear();
                lblRecordCount.Values.Text = "Audit records unavailable. Click Refresh to retry.";
                lblPageNumber.Values.Text = "Page —";
                lblActivitiesToday.Values.Text = lblActiveUsersToday.Values.Text =
                    lblFailedLoginsToday.Values.Text = "Unavailable";
                MessageBox.Show(this, "Unable to complete the audit request. Check your access and try again.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                if (!IsDisposed)
                    SetBusy(false);
            }
        }

        private void SetBusy(bool busy)
        {
            _busy = busy;
            btnRefresh.Enabled = tableSearchFilters.Enabled = tableDateFilters.Enabled = !busy;
            UpdateActions();
        }
    }
}

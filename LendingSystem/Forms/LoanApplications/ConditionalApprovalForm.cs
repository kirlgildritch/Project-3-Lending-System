using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace LendingSystem.Forms
{
    public partial class ConditionalApprovalForm : LendingSystem.Forms.Base.AppForm
    {
        public List<string> Conditions { get; private set; }

        public string DecisionRemarks { get; private set; }

        public ConditionalApprovalForm()
        {
            InitializeComponent();
            Conditions = new List<string>();
        }

        public ConditionalApprovalForm(
            int applicationId,
            string borrowerName,
            decimal requestedAmount,
            decimal approvedAmount,
            string initialRemarks)
            : this()
        {
            lblApplicationDescription.Values.Text =
                "Application #" + applicationId + " · " + borrowerName;
            lblRequestedAmount.Values.Text = FormatPeso(requestedAmount);
            lblApprovedAmount.Values.Text = FormatPeso(approvedAmount);
            txtRemarks.Text = initialRemarks ?? string.Empty;

            btnConfirm.Click += btnConfirm_Click;
            AcceptButton = btnConfirm;
            CancelButton = btnCancel;
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            List<string> conditions = txtConditions.Lines
                .Select(condition => condition.Trim())
                .Where(condition => condition.Length > 0)
                .ToList();

            if (conditions.Count == 0)
            {
                MessageBox.Show(
                    "Enter at least one approval condition, one per line.",
                    "Approval Conditions Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtConditions.Focus();
                return;
            }

            if (conditions.Any(condition => condition.Length > 255))
            {
                MessageBox.Show(
                    "Each approval condition must contain no more than 255 characters.",
                    "Condition Too Long",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtConditions.Focus();
                return;
            }

            Conditions = conditions;
            DecisionRemarks = txtRemarks.Text.Trim();
            DialogResult = DialogResult.OK;
            Close();
        }

        private static string FormatPeso(decimal amount)
        {
            return amount.ToString("C2", CultureInfo.GetCultureInfo("en-PH"));
        }

        private void lblApprovedAmount_Click(object sender, EventArgs e)
        {

        }
    }
}

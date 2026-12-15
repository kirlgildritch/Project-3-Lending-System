using LendingSystem.Controls;
using LendingSystem.Managers;
using LendingSystem.Models;
using LendingSystem.Security;
using System;
using System.Globalization;
using System.Windows.Forms;

namespace LendingSystem.Forms.Administration
{
    internal static class UserFormSupport
    {
        internal static bool IsAdmin => UserSession.IsActiveAdmin;

        internal static string GetInitials(string name)
        {
            string[] words = name.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 0)
                return "—";

            string initials = words[0].Substring(0, 1);
            if (words.Length > 1)
                initials += words[words.Length - 1][0];

            return initials.ToUpperInvariant();
        }

        internal static void InitializeRoles(AppComboBox roles, AppTextBox limit)
        {
            foreach (string role in UserManager.AllowedRoles)
                roles.Items.Add(role);

            roles.SelectedIndex = -1;
            limit.Text = 0m.ToString("N2");
            roles.SelectedIndexChanged += (sender, args) =>
            {
                limit.Enabled = roles.SelectedItem as string == "Loan Officer";
                if (!limit.Enabled)
                    limit.Text = 0m.ToString("N2");
            };
        }

        internal static User ReadAccount(string firstName, string middleName, string lastName,
            string username, string role,
            string approvalLimit, bool active)
        {
            if (!IsAdmin)
                throw new UnauthorizedAccessException("Only active administrators can manage accounts.");

            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName) ||
                string.IsNullOrWhiteSpace(username)
                || string.IsNullOrEmpty(role))
                throw new ArgumentException("Enter first and last name, a username, and select a role.");

            firstName = firstName.Trim();
            middleName = string.IsNullOrWhiteSpace(middleName) ? null : middleName.Trim();
            lastName = lastName.Trim();
            if (firstName.Length > 75 || (middleName != null && middleName.Length > 75) || lastName.Length > 75 ||
                PersonNameFormatter.Format(firstName, middleName, lastName).Length > 150)
                throw new ArgumentException("Each name field must be 75 characters or fewer and the combined name cannot exceed 150 characters.");

            decimal limit = 0m;
            if (role == "Loan Officer" &&
                (!decimal.TryParse(approvalLimit, NumberStyles.Number, CultureInfo.CurrentCulture, out limit)
                || limit < 0m || limit > 9999999999999999.99m || decimal.Round(limit, 2) != limit))
                throw new ArgumentException("Enter a non-negative approval limit with up to two decimal places.");

            return new User
            {
                FirstName = firstName,
                MiddleName = middleName,
                LastName = lastName,
                Username = username.Trim(),
                Role = role,
                MaxApprovalAmount = limit,
                IsActive = active
            };
        }

        internal static void ValidatePassword(string password, string confirmation)
        {
            if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(confirmation))
                throw new ArgumentException("Enter and confirm the new password.");

            if (password != confirmation)
                throw new ArgumentException("Passwords do not match.");
        }

        internal static void Save(Form dialog, Func<bool> save, string successMessage)
        {
            try
            {
                if (!save())
                    throw new InvalidOperationException("The account could not be saved. Refresh and try again.");
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException ||
                                       ex is UnauthorizedAccessException)
            {
                MessageBox.Show(dialog, ex.Message, dialog.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            catch (Exception)
            {
                MessageBox.Show(dialog, "Unable to save the changes. Refresh and try again.",
                    dialog.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(dialog, successMessage, dialog.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            dialog.DialogResult = DialogResult.OK;
        }
    }
}

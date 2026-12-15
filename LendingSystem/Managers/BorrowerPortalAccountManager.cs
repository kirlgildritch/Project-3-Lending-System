using LendingSystem.Data;
using LendingSystem.Models;
using LendingSystem.Security;
using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;

namespace LendingSystem.Managers
{
    public class BorrowerPortalAccountManager
    {
        // Random, unusable bcrypt hash. verify-email.php recognizes it and replaces it on activation.
        private const string InvitationPasswordHash = "$2y$12$jOAQVHeUiZM//XRKooJluOlAw.OhducEs5K8yfr/bWmN.UV3T0S5e";
        private readonly BorrowerPortalAccountRepository repository =
            new BorrowerPortalAccountRepository();

        public void Invite(int customerId, string email)
        {
            EnsureAuthorized();
            Customer customer = new CustomerManager().GetCustomerById(customerId);
            if (customer == null || !customer.IsActive)
                throw new InvalidOperationException("Customer does not exist or is inactive.");
            if (repository.GetLinkedAccount(customerId) != null)
                throw new InvalidOperationException("This customer already has a portal account. Use the existing account or its invitation status.");
            string normalizedEmail = ValidateEmail(email);
            string token = CreateToken();
            repository.CreateInvitation(customerId, normalizedEmail, HashToken(token), InvitationPasswordHash);
            SendInvitation(normalizedEmail, customer.Fullname, token);
        }

        public void ResendInvitation(int customerId)
        {
            EnsureAuthorized();
            BorrowerPortalAccount account = repository.GetLinkedAccount(customerId);
            if (account == null || !account.IsActive || account.EmailVerifiedAt.HasValue)
                throw new InvalidOperationException("There is no pending portal invitation to resend.");
            string token = CreateToken();
            repository.AddInvitationToken(account.BorrowerAccountId, HashToken(token));
            SendInvitation(account.Email, account.FullName, token);
        }

        private static string ValidateEmail(string email)
        {
            try
            {
                string normalized = new MailAddress(email?.Trim() ?? string.Empty).Address;
                if (normalized.Length > 254 || !string.Equals(normalized, email?.Trim(), StringComparison.OrdinalIgnoreCase))
                    throw new FormatException();
                return normalized;
            }
            catch (FormatException)
            {
                throw new ArgumentException("Enter a valid email address.", nameof(email));
            }
        }

        private static string CreateToken()
        {
            byte[] bytes = new byte[32];
            using (var random = RandomNumberGenerator.Create()) random.GetBytes(bytes);
            var builder = new StringBuilder(64);
            foreach (byte value in bytes) builder.Append(value.ToString("x2"));
            return builder.ToString();
        }

        private static string HashToken(string token)
        {
            using (var sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(token));
                var builder = new StringBuilder(hash.Length * 2);
                foreach (byte value in hash) builder.Append(value.ToString("x2"));
                return builder.ToString();
            }
        }

        private static void SendInvitation(string email, string name, string token)
        {
            string link = "http://localhost/BorrowerPortal/verify-email.php?token=" + Uri.EscapeDataString(token);
            using (var message = new MailMessage("noreply@lending.test", email))
            using (var client = new SmtpClient("127.0.0.1", 1025))
            {
                message.Subject = "Set up your Borrower Portal account";
                message.Body = "Hello " + name + ",\r\n\r\n" +
                    "Your borrower portal account has been prepared. Use the link below within 30 minutes to verify your email and complete account setup. If staff prepared your account, you will be asked to set your password:\r\n\r\n" +
                    link + "\r\n\r\nIf you did not expect this invitation, contact the lending office.";
                client.DeliveryMethod = SmtpDeliveryMethod.Network;
                client.Send(message);
            }
        }

        public BorrowerPortalAccount GetProfile(int accountId)
        {
            EnsureAuthorized();
            if (accountId <= 0) throw new ArgumentException("Select a valid portal account.");
            return repository.GetProfile(accountId)
                ?? throw new InvalidOperationException("Portal account was not found.");
        }

        public BorrowerPortalAccount GetLinkedAccount(int customerId)
        {
            EnsureAuthorized();
            if (customerId <= 0) throw new ArgumentException("Select a valid customer.");
            return repository.GetLinkedAccount(customerId);
        }

        public List<BorrowerPortalAccount> Search(int customerId, string search)
        {
            EnsureAuthorized();
            if (customerId <= 0) throw new ArgumentException("Select a valid customer.");
            if (string.IsNullOrWhiteSpace(search) || search.Trim().Length < 2)
                throw new ArgumentException("Enter at least two characters to search.");
            if (search.Trim().Length > 200)
                throw new ArgumentException("Search text must be 200 characters or fewer.");
            return repository.Search(customerId, search.Trim());
        }

        public List<BorrowerPortalAccount> SearchUnlinkedAccounts(string search)
        {
            EnsureAuthorized();
            if (string.IsNullOrWhiteSpace(search) || search.Trim().Length < 2)
                throw new ArgumentException("Enter at least two characters to search.");
            if (search.Trim().Length > 200)
                throw new ArgumentException("Search text must be 200 characters or fewer.");

            try
            {
                return repository.SearchUnlinked(search.Trim());
            }
            catch (ArgumentException)
            {
                throw;
            }
            catch (Exception)
            {
                throw new InvalidOperationException(
                    "Unable to search borrower portal accounts. Please try again.");
            }
        }

        public void CreateCustomerFromAccount(
            int accountId,
            Customer customer,
            bool identityVerified)
        {
            EnsureAuthorized();
            if (!identityVerified)
                throw new InvalidOperationException(
                    "Verify the borrower’s identity before importing the account.");
            if (accountId <= 0 || customer == null)
                throw new ArgumentException("Select a valid borrower account and complete the customer details.");

            BorrowerPortalAccount account = repository.GetProfile(accountId);
            if (account == null || !account.IsActive ||
                !account.EmailVerifiedAt.HasValue || account.CustomerId.HasValue)
                throw new InvalidOperationException(
                    "This portal account is already linked or is no longer eligible. Search again.");

            new CustomerManager().AddCustomerFromPortalAccount(customer, accountId);
        }

        public void Link(int accountId, int customerId, bool identityVerified)
        {
            EnsureAuthorized();
            if (!identityVerified)
                throw new InvalidOperationException(
                    "Verify the borrower’s identity before linking the account.");

            if (accountId <= 0 || customerId <= 0)
                throw new ArgumentException(
                    "Select a valid portal account and customer.");

            BorrowerPortalAccount account = repository.GetProfile(accountId);
            if (account == null)
                throw new InvalidOperationException("Portal account was not found.");
            if (account.CustomerId.HasValue)
                throw new InvalidOperationException(
                    "This portal account is already linked to a customer.");

            repository.Link(accountId, customerId);
        }

        private static void EnsureAuthorized()
        {
            string role = UserSession.CurrentUser?.Role?.Trim();
            if (!UserSession.IsAuthenticated ||
                UserSession.CurrentUser?.IsActive != true ||
                !(string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase) ||
                  string.Equals(role, "Loan Officer", StringComparison.OrdinalIgnoreCase)))
                throw new UnauthorizedAccessException(
                    "Customer account linking is restricted to administrators and loan officers.");
        }
    }
}

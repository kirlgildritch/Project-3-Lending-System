
using LendingSystem.Data;
using LendingSystem.Models;
using LendingSystem.Security;
using System;
using System.Collections.Generic;
namespace LendingSystem.Managers
{
    public class OnlineLoanSubmissionManager
    {
        private readonly OnlineLoanSubmissionRepository repository;

        public OnlineLoanSubmissionManager(
    OnlineLoanSubmissionRepository repository)
        {
            this.repository = repository
                ?? throw new ArgumentNullException(nameof(repository));
        }
        private static readonly HashSet<string> AllowedStatuses =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "All Statuses",
                "Submitted",
                "Under Review",
                "Needs Revision",
                "Converted",
                "Rejected",
                "Cancelled"
            };

        public void StartReview(int submissionId)
        {
            EnsureAuthorized();

            bool updated = repository.StartReview(
                submissionId,
                UserSession.CurrentUser.UserId);

            if (!updated)
            {
                throw new InvalidOperationException(
                    "This submission is no longer available for review.");
            }
        }

        private void EnsureAuthorized()
        {
            if (!UserSession.IsAuthenticated ||
                UserSession.CurrentUser == null || !UserSession.CurrentUser.IsActive)
            {
                throw new UnauthorizedAccessException(
                    "Please sign in first.");
            }

            string role = UserSession.CurrentUser.Role?.Trim();

            bool isAdmin = string.Equals(
                role,
                "Admin",
                StringComparison.OrdinalIgnoreCase);

            bool isLoanOfficer = string.Equals(
                role,
                "Loan Officer",
                StringComparison.OrdinalIgnoreCase);

            if (!isAdmin && !isLoanOfficer)
            {
                throw new UnauthorizedAccessException(
                    "You are not authorized to access online loan submissions.");
            }
        }

        public List<OnlineLoanSubmission> GetAll(
            string status = null)
        {
            EnsureAuthorized();

            status = string.IsNullOrWhiteSpace(status)
                ? "All Statuses"
                : status.Trim();

            if (!AllowedStatuses.Contains(status))
            {
                throw new ArgumentException(
                    "Invalid submission status.");
            }

            return repository.GetAll(
                string.Equals(
                    status,
                    "All Statuses",
                    StringComparison.OrdinalIgnoreCase)
                    ? null
                    : status);
        }

        internal List<Customer> FindCustomers(int submissionId, string search)
        {
            EnsureAuthorized();
            if (submissionId <= 0)
                throw new ArgumentException("Invalid submission ID.");

            return repository.FindCustomers(submissionId, search?.Trim() ?? string.Empty);
        }

        internal static bool MatchesIdentity(string accountName, string accountPhone,
            string customerName, string customerPhone)
        {
            if (string.IsNullOrWhiteSpace(accountName) ||
                !string.Equals(CustomerManager.NormalizeWhitespace(accountName),
                    CustomerManager.NormalizeWhitespace(customerName), StringComparison.OrdinalIgnoreCase))
                return false;

            return MatchesMobile(accountPhone, customerPhone);
        }

        internal static bool MatchesMobile(string accountPhone, string customerPhone)
        {
            try
            {
                return CustomerManager.NormalizePhilippineMobileNumber(accountPhone) ==
                       CustomerManager.NormalizePhilippineMobileNumber(customerPhone);
            }
            catch (ArgumentException)
            {
                return false;
            }
        }

        public CustomerComparison FindCustomer(int submissionId, int customerId)
        {
            EnsureAuthorized();

            if (submissionId <= 0 || customerId <= 0)
                throw new ArgumentException("Invalid ID.");

            return repository.FindCustomer(submissionId, customerId);
        }

        public int ConvertToApplication(
            int submissionId,
            int customerId,
            bool identityVerified,
            string remarks)
        {
            EnsureAuthorized();

            if (!identityVerified)
            {
                throw new InvalidOperationException(
                    "Borrower identity must be verified first.");
            }

            if (submissionId <= 0 || customerId <= 0)
            {
                throw new ArgumentException(
                    "Invalid submission or customer ID.");
            }

            if (string.IsNullOrWhiteSpace(remarks))
            {
                throw new ArgumentException(
                    "Verification remarks are required.");
            }

            return repository.ConvertToApplication(
                submissionId,
                customerId,
                UserSession.CurrentUser.UserId,
                remarks.Trim());
        }



        public void RejectSubmission(
            int submissionId,
            string remarks)
        {
            EnsureAuthorized();

            if (submissionId <= 0)
                throw new ArgumentException("Invalid submission ID.");

            remarks = (remarks ?? string.Empty).Trim();

            if (remarks.Length == 0 || remarks.Length > 500)
            {
                throw new ArgumentException(
                    "Provide a rejection reason of up to 500 characters.");
            }

            bool updated = repository.RejectSubmission(
                submissionId,
                UserSession.CurrentUser.UserId,
                remarks);

            if (!updated)
            {
                throw new InvalidOperationException(
                    "This submission can no longer be rejected.");
            }
        }


        public void RequestRevision(
            int submissionId,
            string remarks)
        {
            EnsureAuthorized();

            if (submissionId <= 0)
                throw new ArgumentException("Invalid submission ID.");

            remarks = (remarks ?? string.Empty).Trim();

            if (remarks.Length == 0 || remarks.Length > 500)
            {
                throw new ArgumentException(
                    "Provide revision instructions of up to 500 characters.");
            }

            bool updated = repository.RequestRevision(
                submissionId,
                UserSession.CurrentUser.UserId,
                remarks);

            if (!updated)
            {
                throw new InvalidOperationException(
                    "This submission is no longer eligible for revision.");
            }
        }
        public System.Data.DataTable GetHistory(int submissionId)
        {
            EnsureAuthorized();

            if (submissionId <= 0)
                throw new ArgumentException("Invalid submission ID.");

            return repository.GetHistory(submissionId);
        }
    }
}

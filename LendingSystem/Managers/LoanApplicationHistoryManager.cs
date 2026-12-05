
using System;
using System.Collections.Generic;
using LendingSystem.Interfaces;
using LendingSystem.Models;

namespace LendingSystem.Managers
{
    public class LoanApplicationHistoryManager
    {
        private readonly ILoanApplicationHistoryRepository _historyRepository;

        public LoanApplicationHistoryManager(
            ILoanApplicationHistoryRepository historyRepository)
        {
            _historyRepository = historyRepository
                ?? throw new ArgumentNullException(nameof(historyRepository));
        }

        public List<LoanApplicationHistory> GetByApplicationId(int applicationId)
        {
            if (applicationId <= 0)
                throw new ArgumentException("Invalid application ID.");

            return _historyRepository.GetByApplicationId(applicationId);
        }

        public int Add(LoanApplicationHistory history)
        {
            ValidateHistory(history);

            return _historyRepository.Add(history);
        }

        private void ValidateHistory(LoanApplicationHistory history)
        {
            if (history == null)
                throw new ArgumentNullException(nameof(history));

            if (history.ApplicationId <= 0)
                throw new ArgumentException("Please select a valid loan application.");

            if (string.IsNullOrWhiteSpace(history.NewStatus))
                throw new ArgumentException("New application status is required.");

            if (history.NewStatus.Length > 30)
                throw new ArgumentException("Application status cannot exceed 30 characters.");

            if (history.PreviousStatus != null &&
                history.PreviousStatus.Length > 30)
                throw new ArgumentException("Previous status cannot exceed 30 characters.");

            if (history.Remarks != null && history.Remarks.Length > 255)
                throw new ArgumentException("History remarks cannot exceed 255 characters.");

            if (history.ChangedBy.HasValue && history.ChangedBy.Value <= 0)
                throw new ArgumentException("Invalid user ID.");
        }
    }
}


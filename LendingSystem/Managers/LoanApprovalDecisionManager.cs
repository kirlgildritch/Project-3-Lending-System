using LendingSystem.Interfaces;
using LendingSystem.Models;
using System;
using System.Collections.Generic;

namespace LendingSystem.Managers
{
    public class LoanApprovalDecisionManager
    {
        private readonly ILoanApprovalDecisionRepository _repository;

        public LoanApprovalDecisionManager(
            ILoanApprovalDecisionRepository repository)
        {
            _repository = repository ??
                throw new ArgumentNullException(nameof(repository));
        }

        public List<LoanApprovalDecision> GetByApplicationId(int applicationId)
        {
            if (applicationId <= 0)
                throw new ArgumentException("Invalid application ID.");

            return _repository.GetByApplicationId(applicationId);
        }

        public List<LoanApprovalHistoryItem> GetAllHistory()
        {
            return _repository.GetAllHistory();
        }

        public int Add(LoanApprovalDecision decision)
        {
            ValidateDecision(decision);

            return _repository.Add(decision);
        }

        private void ValidateDecision(LoanApprovalDecision decision)
        {
            if (decision == null)
                throw new ArgumentNullException(nameof(decision));

            if (decision.ApplicationId <= 0)
                throw new ArgumentException("Invalid application ID.");

            if (decision.ApprovalLevel <= 0)
                throw new ArgumentException("Approval level must be greater than zero.");

            if (decision.ApproverId <= 0)
                throw new ArgumentException("Invalid approver ID.");

            if (string.IsNullOrWhiteSpace(decision.Decision))
                throw new ArgumentException("Decision is required.");

            string[] allowedDecisions =
            {
                "Approved",
                "Rejected",
                "Conditional Approval",
                "Recommended for Next Level"
            };

            if (Array.IndexOf(allowedDecisions, decision.Decision) < 0)
                throw new ArgumentException("Invalid approval decision.");

            if (decision.ApprovedAmount.HasValue &&
                decision.ApprovedAmount.Value < 0)
            {
                throw new ArgumentException("Approved amount cannot be negative.");
            }

            if (decision.Decision == "Recommended for Next Level" &&
    decision.ApprovedAmount.HasValue)
            {
                throw new ArgumentException(
                    "A recommendation cannot have an approved amount.");
            }

            if ((decision.Decision == "Approved" ||
                decision.Decision == "Conditional Approval") &&
                (!decision.ApprovedAmount.HasValue ||
                decision.ApprovedAmount.Value <= 0))
            {
                throw new ArgumentException(
                    "A valid approved amount greater than zero is required.");
            }

            if (decision.Remarks != null &&
                decision.Remarks.Length > 1000)
            {
                throw new ArgumentException(
                    "Remarks cannot exceed 1000 characters.");
            }
        }
    }
}

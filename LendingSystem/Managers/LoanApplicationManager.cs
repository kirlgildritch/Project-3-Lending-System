
using LendingSystem.Interfaces;
using LendingSystem.Models;
using System;
using System.Collections.Generic;

namespace LendingSystem.Managers
{
    public class LoanApplicationManager
    {
        private readonly ILoanApplicationRepository _loanApplicationRepository;

        public LoanApplicationManager(
            ILoanApplicationRepository loanApplicationRepository)
        {
            _loanApplicationRepository = loanApplicationRepository
                ?? throw new ArgumentNullException(nameof(loanApplicationRepository));
        }

        public List<LoanApplication> GetAll()
        {
            return _loanApplicationRepository.GetAll();
        }

        public LoanApplication GetById(int applicationId)
        {
            if (applicationId <= 0)
            {
                throw new ArgumentException("Invalid loan application ID.");
            }

            return _loanApplicationRepository.GetById(applicationId);
        }

        public int Add(LoanApplication application)
        {
            ValidateApplication(application);

            return _loanApplicationRepository.Add(application);
        }

        public void Update(LoanApplication application)
        {
            ValidateApplication(application);

            if (application.ApplicationId <= 0)
            {
                throw new ArgumentException("Invalid loan application ID.");
            }

            LoanApplication existingApplication =
                _loanApplicationRepository.GetById(application.ApplicationId);

            if (existingApplication == null)
            {
                throw new ArgumentException("Loan application not found.");
            }

            _loanApplicationRepository.Update(application);
        }

        public List<LoanApplication> GetByCustomerId(int customerId)
        {
            if (customerId <= 0)
            {
                throw new ArgumentException("Invalid customer ID.");
            }

            return _loanApplicationRepository.GetByCustomerId(customerId);
        }

        public List<LoanApplication> GetByStatus(string status)
        {
            if (string.IsNullOrWhiteSpace(status))
            {
                throw new ArgumentException("Application status is required.");
            }

            string[] validStatuses =
            {
                "Pending",
                "Under Review",
                "Approved",
                "Rejected",
                "Cancelled",
                "Released"
            };

            bool isValidStatus = false;

            foreach (string validStatus in validStatuses)
            {
                if (status == validStatus)
                {
                    isValidStatus = true;
                    break;
                }
            }

            if (!isValidStatus)
            {
                throw new ArgumentException("Invalid application status.");
            }

            return _loanApplicationRepository.GetByStatus(status);
        }

        private void ValidateApplication(LoanApplication application)
        {
            if (application == null)
            {
                throw new ArgumentNullException(nameof(application));
            }

            if (application.CustomerId <= 0)
            {
                throw new ArgumentException("Please select a valid customer.");
            }

            if (application.LoanProductTermId <= 0)
            {
                throw new ArgumentException("Please select a valid loan product term.");
            }

            if (application.RequestedAmount <= 0)
            {
                throw new ArgumentException("Requested loan amount must be greater than zero.");
            }

            if (string.IsNullOrWhiteSpace(application.LoanPurpose))
            {
                throw new ArgumentException("Loan purpose is required.");
            }

            if (application.LoanPurpose.Length > 255)
            {
                throw new ArgumentException("Loan purpose cannot exceed 255 characters.");
            }

            if (application.CoMakerCustomerId.HasValue &&
                application.CoMakerCustomerId.Value <= 0)
            {
                throw new ArgumentException("Invalid co-maker customer ID.");
            }

            if (application.CollateralDescription != null &&
                application.CollateralDescription.Length > 255)
            {
                throw new ArgumentException("Collateral description cannot exceed 255 characters.");
            }

            if (application.CollateralEstimatedValue.HasValue &&
                application.CollateralEstimatedValue.Value < 0)
            {
                throw new ArgumentException("Collateral estimated value cannot be negative.");
            }

            if (application.CollateralOwner != null &&
                application.CollateralOwner.Length > 150)
            {
                throw new ArgumentException("Collateral owner cannot exceed 150 characters.");
            }
        }

public bool RecordEvaluation(int applicationId, int? evaluatedBy)
{
    if (applicationId <= 0)
        throw new ArgumentException("Invalid application ID.");

    if (evaluatedBy.HasValue && evaluatedBy.Value <= 0)
        throw new ArgumentException("Invalid evaluator ID.");

    return _loanApplicationRepository.RecordEvaluation(
        applicationId,
        evaluatedBy);
}

    public bool Approve(
    int applicationId,
    decimal approvedAmount,
    int approvedBy,
    string approvalRemarks)
{
    if (applicationId <= 0)
        throw new ArgumentException("Invalid application ID.");

    if (approvedBy <= 0)
        throw new ArgumentException("Invalid approver ID.");

    if (approvedAmount <= 0)
        throw new ArgumentException("Approved amount must be greater than zero.");

    LoanApplication application = GetById(applicationId);

    if (application == null)
        throw new ArgumentException("Loan application not found.");

    if (approvedAmount > application.RequestedAmount)
        throw new ArgumentException(
            "Approved amount cannot exceed the requested amount.");

    if (approvalRemarks != null && approvalRemarks.Length > 500)
        throw new ArgumentException("Approval remarks cannot exceed 500 characters.");

    return _loanApplicationRepository.Approve(
        applicationId,
        approvedAmount,
        approvedBy,
        approvalRemarks);
}

public bool Reject(
    int applicationId,
    int rejectedBy,
    string rejectionReason)
{
    if (applicationId <= 0)
        throw new ArgumentException("Invalid application ID.");

    if (rejectedBy <= 0)
        throw new ArgumentException("Invalid rejector ID.");

    if (string.IsNullOrWhiteSpace(rejectionReason))
        throw new ArgumentException("Rejection reason is required.");

    if (rejectionReason.Length > 500)
        throw new ArgumentException("Rejection reason cannot exceed 500 characters.");

    LoanApplication application = GetById(applicationId);

    if (application == null)
        throw new ArgumentException("Loan application not found.");

    return _loanApplicationRepository.Reject(
        applicationId,
        rejectedBy,
        rejectionReason);
}

public bool ApproveWithDecision(
    LoanApprovalDecision decision,
    string approvalRemarks)
{
    if (decision == null)
        throw new ArgumentNullException(nameof(decision));

    if (decision.ApplicationId <= 0)
        throw new ArgumentException("Invalid application ID.");

    if (decision.ApprovalLevel <= 0)
        throw new ArgumentException("Invalid approval level.");

    if (decision.ApproverId <= 0)
        throw new ArgumentException("Invalid approver ID.");

    if (decision.Decision != "Approved")
        throw new ArgumentException("Invalid approval decision.");

    if (!decision.ApprovedAmount.HasValue ||
        decision.ApprovedAmount.Value <= 0)
    {
        throw new ArgumentException(
            "Approved amount must be greater than zero.");
    }

    if (approvalRemarks != null && approvalRemarks.Length > 1000)
        throw new ArgumentException(
            "Approval remarks cannot exceed 1000 characters.");

    LoanApplication application = GetById(decision.ApplicationId);

    if (application == null)
        throw new ArgumentException("Loan application not found.");

    if (decision.ApprovedAmount.Value > application.RequestedAmount)
        throw new ArgumentException(
            "Approved amount cannot exceed the requested amount.");

    return _loanApplicationRepository.ApproveWithDecision(
        decision,
        approvalRemarks);
}

public int RejectWithDecision(
    LoanApprovalDecision decision,
    string rejectionReason)
{
    if (decision == null)
        throw new ArgumentNullException(nameof(decision));

    if (decision.ApplicationId <= 0)
        throw new ArgumentException("Invalid application ID.");

    if (decision.ApprovalLevel <= 0)
        throw new ArgumentException("Invalid approval level.");

    if (decision.ApproverId <= 0)
        throw new ArgumentException("Invalid approver ID.");

    if (decision.Decision != "Rejected")
        throw new ArgumentException("Invalid rejection decision.");

    if (string.IsNullOrWhiteSpace(rejectionReason))
        throw new ArgumentException("Rejection reason is required.");

    if (rejectionReason.Length > 1000)
        throw new ArgumentException(
            "Rejection reason cannot exceed 1000 characters.");

    LoanApplication application = GetById(decision.ApplicationId);

    if (application == null)
        throw new ArgumentException("Loan application not found.");

    return _loanApplicationRepository.RejectWithDecision(
        decision,
        rejectionReason);
}
public int ConditionallyApproveWithConditions(
    LoanApprovalDecision decision,
    List<LoanApprovalCondition> conditions)
{
    if (decision == null)
        throw new ArgumentNullException(nameof(decision));

    if (decision.ApplicationId <= 0)
        throw new ArgumentException("Invalid application ID.");

    if (decision.ApprovalLevel <= 0)
        throw new ArgumentException("Invalid approval level.");

    if (decision.ApproverId <= 0)
        throw new ArgumentException("Invalid approver ID.");

    if (decision.Decision != "Conditional Approval")
        throw new ArgumentException("Invalid approval decision.");

    if (!decision.ApprovedAmount.HasValue ||
        decision.ApprovedAmount.Value <= 0)
    {
        throw new ArgumentException(
            "Approved amount must be greater than zero.");
    }

    if (conditions == null || conditions.Count == 0)
        throw new ArgumentException(
            "At least one approval condition is required.");

    LoanApplication application = GetById(decision.ApplicationId);

    if (application == null)
        throw new ArgumentException("Loan application not found.");

    if (decision.ApprovedAmount.Value > application.RequestedAmount)
        throw new ArgumentException(
            "Approved amount cannot exceed the requested amount.");

    foreach (LoanApprovalCondition condition in conditions)
    {
        if (condition == null ||
            string.IsNullOrWhiteSpace(condition.ConditionDescription))
        {
            throw new ArgumentException(
                "Every approval condition must have a description.");
        }

        if (condition.ConditionDescription.Trim().Length > 255)
        {
            throw new ArgumentException(
                "Condition descriptions cannot exceed 255 characters.");
        }
    }

    return _loanApplicationRepository.ConditionallyApproveWithConditions(
        decision,
        conditions);
}

    }
}

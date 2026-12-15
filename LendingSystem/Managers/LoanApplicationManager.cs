
using LendingSystem.Interfaces;
using LendingSystem.Models;
using LendingSystem.Security;
using System;
using System.Collections.Generic;
namespace LendingSystem.Managers
{
    public class LoanApplicationManager
    {
        private readonly ILoanApplicationRepository _loanApplicationRepository;
        private readonly UserManager _userManager;
        private readonly ILoanApprovalDecisionRepository _loanApprovalDecisionRepository;
        private readonly LoanApprovalConditionManager _loanApprovalConditionManager;
        private readonly ILoanProductRepository _loanProductRepository;
        public LoanApplicationManager(
    ILoanApplicationRepository loanApplicationRepository,
    UserManager userManager,
    ILoanApprovalDecisionRepository loanApprovalDecisionRepository,
    LoanApprovalConditionManager loanApprovalConditionManager,
    ILoanProductRepository loanProductRepository)
        {
            _loanApplicationRepository = loanApplicationRepository
                ?? throw new ArgumentNullException(nameof(loanApplicationRepository));

            _userManager = userManager
                ?? throw new ArgumentNullException(nameof(userManager));

            _loanApprovalDecisionRepository = loanApprovalDecisionRepository
                ?? throw new ArgumentNullException(nameof(loanApprovalDecisionRepository));

            _loanApprovalConditionManager = loanApprovalConditionManager
                ?? throw new ArgumentNullException(nameof(loanApprovalConditionManager));

            _loanProductRepository = loanProductRepository
                ?? throw new ArgumentNullException(nameof(loanProductRepository));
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
            ValidateAmountWithinProductLimits(
                application.LoanProductTermId,
                application.RequestedAmount,
                "Requested amount");

            return _loanApplicationRepository.Add(application);
        }

        public void Update(LoanApplication application)
        {
            if (application == null)
            {
                throw new ArgumentNullException(nameof(application));
            }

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

            if (!string.Equals(
                existingApplication.ApplicationStatus,
                "Pending",
                StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "Only Pending loan applications can be edited. Current status: " +
                    existingApplication.ApplicationStatus + ".");
            }

            ValidateApplication(application);
            ValidateAmountWithinProductLimits(
                application.LoanProductTermId,
                application.RequestedAmount,
                "Requested amount");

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
            ValidateStatus(status);

            return _loanApplicationRepository.GetByStatus(status);
        }

        public int GetCountByStatus(string status)
        {
            ValidateStatus(status);

            return _loanApplicationRepository.GetCountByStatus(status);
        }

        public List<LoanApprovalQueueItem> GetApprovalQueue()
        {
            return _loanApplicationRepository.GetApprovalQueue();
        }

        public int GetApprovedCountOn(DateTime date)
        {
            return _loanApplicationRepository.GetApprovedCountOn(date.Date);
        }

        public void RequestRevision(int applicationId, string remarks)
        {
            User user = UserSession.CurrentUser;
            if (!UserSession.IsAuthenticated || user == null || !user.IsActive ||
                (user.Role != "Admin" && user.Role != "Loan Officer"))
            {
                throw new UnauthorizedAccessException(
                    "Only an active Admin or Loan Officer can request borrower revisions.");
            }

            if (applicationId <= 0)
                throw new ArgumentException("Invalid application ID.");

            remarks = (remarks ?? string.Empty).Trim();
            if (remarks.Length == 0 || remarks.Length > 500)
            {
                throw new ArgumentException(
                    "Provide revision instructions of up to 500 characters.");
            }

            if (!_loanApplicationRepository.RequestRevision(
                applicationId, user.UserId, remarks))
            {
                throw new InvalidOperationException(
                    "This application can no longer be returned for revision. It may already have been evaluated or approved.");
            }
        }

        private static void ValidateStatus(string status)
        {
            if (string.IsNullOrWhiteSpace(status))
            {
                throw new ArgumentException("Application status is required.");
            }

            string[] validStatuses =
            {
                "Pending",
                "Under Review",
                "Needs Revision",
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
        }

        internal static void ValidateApplication(LoanApplication application)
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

        private void ValidateAmountWithinProductLimits(
            int loanProductTermId,
            decimal amount,
            string amountName)
        {
            LoanProductTerm term =
                _loanProductRepository.GetTermById(loanProductTermId);

            if (term == null)
            {
                throw new InvalidOperationException(
                    "The selected loan product term does not exist.");
            }

            LoanProduct product =
                _loanProductRepository.GetById(term.LoanProductId);

            if (product == null)
            {
                throw new InvalidOperationException(
                    "The selected loan product does not exist.");
            }

            if (product.MinimumAmount <= 0m ||
                product.MaximumAmount < product.MinimumAmount)
            {
                throw new InvalidOperationException(
                    "The selected loan product has invalid minimum and maximum amount limits.");
            }

            if (amount < product.MinimumAmount || amount > product.MaximumAmount)
            {
                throw new ArgumentOutOfRangeException(
                    amountName,
                    amountName + " must be between ₱" +
                    product.MinimumAmount.ToString("N2") + " and ₱" +
                    product.MaximumAmount.ToString("N2") +
                    " for the selected loan product.");
            }
        }



        public int ApproveWithDecision(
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

            User approver =
                _userManager.GetActiveApproverById(decision.ApproverId);

            int authorizedLevel =
                _userManager.GetApprovalLevel(decision.ApproverId);

            if (decision.ApprovalLevel != authorizedLevel)
            {
                throw new InvalidOperationException(
                    "The assigned approval level does not match the approver's authorized level.");
            }

            decision.IsOverride = approver.Role == "Admin";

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

            LoanApplication application =
                GetById(decision.ApplicationId);

            if (application == null)
                throw new ArgumentException("Loan application not found.");

            if (decision.ApprovedAmount.Value > application.RequestedAmount)
                throw new ArgumentException(
                    "Approved amount cannot exceed the requested amount.");

            ValidateAmountWithinProductLimits(
                application.LoanProductTermId,
                decision.ApprovedAmount.Value,
                "Approved amount");


            List<LoanApprovalDecision> previousDecisions =
    _loanApprovalDecisionRepository.GetByApplicationId(
        decision.ApplicationId);

            bool hasConditionalApproval = false;

            foreach (LoanApprovalDecision previousDecision in previousDecisions)
            {
                if (previousDecision.Decision == "Conditional Approval")
                {
                    hasConditionalApproval = true;
                    break;
                }
            }

            if (hasConditionalApproval &&
                !_loanApprovalConditionManager.AreAllConditionsSatisfied(
                    decision.ApplicationId))
            {
                throw new InvalidOperationException(
                    "All approval conditions must be satisfied before final approval.");
            }



            // Validate sequential approval for non-Admin approvers.
            if (!decision.IsOverride)
            {


                int expectedApprovalLevel = 1;

                foreach (LoanApprovalDecision previousDecision in previousDecisions)
                {
                    if (previousDecision.Decision == "Recommended for Next Level" &&
                        previousDecision.ApprovalLevel >= expectedApprovalLevel)
                    {
                        expectedApprovalLevel =
                            previousDecision.ApprovalLevel + 1;
                    }
                }

                if (authorizedLevel != expectedApprovalLevel)
                {
                    throw new InvalidOperationException(
                        "The application must be recommended through the previous approval level first.");
                }

                if (!_userManager.HasApprovalAuthority(
                    decision.ApproverId,
                    decision.ApprovedAmount.Value))
                {
                    throw new InvalidOperationException(
                        "The approver does not have sufficient authority to approve this amount. " +
                        "The application must be forwarded to a higher approval level.");
                }
            }



            return _loanApplicationRepository.ApproveWithDecision(
                decision,
                approvalRemarks);
        }

        public int RecommendForNextLevel(
            LoanApprovalDecision decision)
        {
            if (decision == null)
                throw new ArgumentNullException(nameof(decision));

            if (decision.ApplicationId <= 0)
                throw new ArgumentException("Invalid application ID.");

            if (decision.ApproverId <= 0)
                throw new ArgumentException("Invalid approver ID.");

            if (decision.ApprovalLevel <= 0)
                throw new ArgumentException(
                    "Only Loan Officers can recommend applications to the next approval level.");

            LoanApplication application =
                _loanApplicationRepository.GetById(decision.ApplicationId);

            if (application == null)
                throw new InvalidOperationException("Loan application not found.");

            int currentApprovalLevel =
                _userManager.GetApprovalLevel(decision.ApproverId);

            if (decision.ApprovalLevel != currentApprovalLevel)
            {
                throw new InvalidOperationException(
                    "The assigned approval level does not match the approver's authorized level.");
            }

            // Retrieve previous approval decisions.
            List<LoanApprovalDecision> previousDecisions =
                _loanApprovalDecisionRepository.GetByApplicationId(
                    decision.ApplicationId);

            // Determine the next expected approval level.
            int expectedApprovalLevel = 1;

            foreach (LoanApprovalDecision previousDecision in previousDecisions)
            {
                if (previousDecision.Decision == "Recommended for Next Level" &&
                    previousDecision.ApprovalLevel >= expectedApprovalLevel)
                {
                    expectedApprovalLevel =
                        previousDecision.ApprovalLevel + 1;
                }
            }

            if (currentApprovalLevel != expectedApprovalLevel)
            {
                throw new InvalidOperationException(
                    "The application must be recommended through the previous approval level first.");
            }

            if (_userManager.HasApprovalAuthority(
                    decision.ApproverId,
                    application.RequestedAmount))
            {
                throw new InvalidOperationException(
                    "The current approver has sufficient authority to approve this application. " +
                    "A recommendation to the next level is not necessary.");
            }

            User currentApprover =
                _userManager.GetActiveApproverById(decision.ApproverId);

            if (!_userManager.HasHigherAuthorityApprover(
                    application.RequestedAmount,
                    currentApprover.MaxApprovalAmount))
            {
                throw new InvalidOperationException(
                    "No active higher-authority approver is available for this application.");
            }

            decision.Decision = "Recommended for Next Level";
            decision.ApprovedAmount = null;
            decision.IsOverride = false;

            return _loanApplicationRepository.RecommendForNextLevel(decision);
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

            User approver =
                _userManager.GetActiveApproverById(decision.ApproverId);

            int authorizedLevel =
                _userManager.GetApprovalLevel(decision.ApproverId);

            if (decision.ApprovalLevel != authorizedLevel)
            {
                throw new InvalidOperationException(
                    "The assigned approval level does not match the approver's authorized level.");
            }

            decision.IsOverride = approver.Role == "Admin";

            if (decision.Decision != "Rejected")
                throw new ArgumentException("Invalid rejection decision.");

            if (string.IsNullOrWhiteSpace(rejectionReason))
                throw new ArgumentException("Rejection reason is required.");

            if (rejectionReason.Length > 1000)
                throw new ArgumentException(
                    "Rejection reason cannot exceed 1000 characters.");

            LoanApplication application =
                GetById(decision.ApplicationId);

            if (application == null)
                throw new ArgumentException("Loan application not found.");

            // Validate sequential approval for non-Admin approvers.
            if (!decision.IsOverride)
            {
                List<LoanApprovalDecision> previousDecisions =
                    _loanApprovalDecisionRepository.GetByApplicationId(
                        decision.ApplicationId);

                int expectedApprovalLevel = 1;

                foreach (LoanApprovalDecision previousDecision in previousDecisions)
                {
                    if (previousDecision.Decision == "Recommended for Next Level" &&
                        previousDecision.ApprovalLevel >= expectedApprovalLevel)
                    {
                        expectedApprovalLevel =
                            previousDecision.ApprovalLevel + 1;
                    }
                }

                if (authorizedLevel != expectedApprovalLevel)
                {
                    throw new InvalidOperationException(
                        "The application must be recommended through the previous approval level first.");
                }
            }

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

            User approver =
                _userManager.GetActiveApproverById(decision.ApproverId);

            int authorizedLevel =
                _userManager.GetApprovalLevel(decision.ApproverId);

            if (decision.ApprovalLevel != authorizedLevel)
            {
                throw new InvalidOperationException(
                    "The assigned approval level does not match the approver's authorized level.");
            }

            decision.IsOverride = approver.Role == "Admin";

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

            LoanApplication application =
                GetById(decision.ApplicationId);

            if (application == null)
                throw new ArgumentException("Loan application not found.");

            if (decision.ApprovedAmount.Value > application.RequestedAmount)
                throw new ArgumentException(
                    "Approved amount cannot exceed the requested amount.");

            ValidateAmountWithinProductLimits(
                application.LoanProductTermId,
                decision.ApprovedAmount.Value,
                "Approved amount");

            if (decision.Remarks != null && decision.Remarks.Length > 1000)
            {
                throw new ArgumentException(
                    "Approval remarks cannot exceed 1000 characters.");
            }

            // Validate sequential approval for non-Admin approvers.
            if (!decision.IsOverride)
            {
                List<LoanApprovalDecision> previousDecisions =
                    _loanApprovalDecisionRepository.GetByApplicationId(
                        decision.ApplicationId);

                int expectedApprovalLevel = 1;

                foreach (LoanApprovalDecision previousDecision in previousDecisions)
                {
                    if (previousDecision.Decision == "Recommended for Next Level" &&
                        previousDecision.ApprovalLevel >= expectedApprovalLevel)
                    {
                        expectedApprovalLevel =
                            previousDecision.ApprovalLevel + 1;
                    }
                }

                if (authorizedLevel != expectedApprovalLevel)
                {
                    throw new InvalidOperationException(
                        "The application must be recommended through the previous approval level first.");
                }

                if (!_userManager.HasApprovalAuthority(
                    decision.ApproverId,
                    decision.ApprovedAmount.Value))
                {
                    throw new InvalidOperationException(
                        "The approver does not have sufficient authority to approve this amount. " +
                        "The application must be forwarded to a higher approval level.");
                }
            }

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

using LendingSystem.Models;
using System;
using System.Collections.Generic;

namespace LendingSystem.Managers
{
    public class LoanApprovalManager
    {
        private readonly UserManager _userManager;
        private readonly LoanApplicationManager _applicationManager;
        private readonly LoanApprovalDecisionManager _decisionManager;
        private readonly LoanApprovalConditionManager _conditionManager;


        public LoanApprovalManager(
            UserManager userManager,
            LoanApplicationManager applicationManager,
            LoanApprovalDecisionManager decisionManager,
            LoanApprovalConditionManager conditionManager
            )
        {
            _userManager = userManager ??
                throw new ArgumentNullException(nameof(userManager));

            _applicationManager = applicationManager ??
                throw new ArgumentNullException(nameof(applicationManager));

            _decisionManager = decisionManager ??
                throw new ArgumentNullException(nameof(decisionManager));

            _conditionManager = conditionManager ??
                throw new ArgumentNullException(nameof(conditionManager));


        }
        public int RecommendForNextLevel(
       int applicationId,
       int approverId,
       string remarks)
        {
            if (string.IsNullOrWhiteSpace(remarks))
            {
                throw new ArgumentException(
                    "Remarks are required when recommending an application to the next approval level.");
            }

            if (remarks.Length > 1000)
            {
                throw new ArgumentException(
                    "Remarks cannot exceed 1000 characters.");
            }

            User approver =
                _userManager.GetActiveApproverById(approverId);

            if (approver.Role != "Loan Officer")
            {
                throw new InvalidOperationException(
                    "Only Loan Officers can recommend applications to the next level.");
            }

            LoanApplication application =
                _applicationManager.GetById(applicationId);

            if (application == null)
                throw new ArgumentException("Loan application not found.");

            int approvalLevel =
                _userManager.GetApprovalLevel(approverId);

            LoanApprovalDecision decision = new LoanApprovalDecision
            {
                ApplicationId = applicationId,
                ApprovalLevel = approvalLevel,
                ApproverId = approverId,
                Decision = "Recommended for Next Level",
                ApprovedAmount = null,
                IsOverride = false,
                Remarks = remarks,
                DecidedAt = DateTime.Now
            };

            return _applicationManager.RecommendForNextLevel(decision);
        }
        public int ApproveApplication(
    int applicationId,
    int approverId,
    decimal approvedAmount,
    string remarks)
        {
            LoanApplication application =
                _applicationManager.GetById(applicationId);

            if (application == null)
                throw new ArgumentException("Loan application not found.");

            if (application.ApplicationStatus != "Under Review")
                throw new InvalidOperationException(
                    "Only applications under review can be approved.");

            if (approvedAmount <= 0 ||
                approvedAmount > application.RequestedAmount)
            {
                throw new ArgumentException(
                    "Approved amount must be greater than zero and cannot exceed the requested amount.");
            }

            User approver =
                _userManager.GetActiveApproverById(approverId);


            if (approver.Role == "Admin" &&
            string.IsNullOrWhiteSpace(remarks))
            {
                throw new ArgumentException(
                    "Remarks are required when an Admin uses override authority.");
            }
            List<LoanApprovalDecision> decisions =
                _decisionManager.GetByApplicationId(applicationId);

            int approvalLevel =
     _userManager.GetApprovalLevel(approverId);

            if (decisions.Count > 0)
            {
                LoanApprovalDecision previousDecision =
                    decisions[decisions.Count - 1];

                if (previousDecision.Decision != "Recommended for Next Level")
                {
                    throw new InvalidOperationException(
                        "The previous approval level has not recommended this application.");
                }

                if (previousDecision.ApproverId == approverId)
                {
                    throw new InvalidOperationException(
                        "The same user cannot approve an application at multiple approval levels.");
                }
            }

            if (!_userManager.HasApprovalAuthority(
                approverId, approvedAmount))
            {
                throw new InvalidOperationException(
                    "This user does not have sufficient approval authority.");
            }

            if (approvalLevel == 1 &&
                approver.Role == "Loan Officer" &&
                !_userManager.HasApprovalAuthority(
                    approverId, application.RequestedAmount))
            {
                throw new InvalidOperationException(
                    "This application must be recommended to the next approval level.");
            }

            LoanApprovalDecision decision = new LoanApprovalDecision
            {
                ApplicationId = applicationId,
                ApprovalLevel = approvalLevel,
                ApproverId = approverId,
                Decision = "Approved",
                ApprovedAmount = approvedAmount,
                IsOverride = approver.Role == "Admin",
                Remarks = remarks,
                DecidedAt = DateTime.Now
            };

            int decisionId = _applicationManager.ApproveWithDecision(
                decision,
                remarks);

            if (decisionId == 0)
            {
                throw new InvalidOperationException(
                    "The application could not be approved.");
            }

            return decisionId;
        }
        public int ConditionallyApproveApplication(
            int applicationId,
            int approverId,
            decimal approvedAmount,
            List<string> conditions,
            string remarks)
        {
            LoanApplication application =
                _applicationManager.GetById(applicationId);

            if (application == null)
                throw new ArgumentException("Loan application not found.");

            if (application.ApplicationStatus != "Under Review")
                throw new InvalidOperationException(
                    "Only applications under review can receive conditional approval.");

            if (approvedAmount <= 0 ||
                approvedAmount > application.RequestedAmount)
            {
                throw new ArgumentException(
                    "Approved amount must be greater than zero and cannot exceed the requested amount.");
            }

            if (conditions == null || conditions.Count == 0)
                throw new ArgumentException(
                    "At least one approval condition is required.");

            foreach (string condition in conditions)
            {
                if (string.IsNullOrWhiteSpace(condition) ||
                    condition.Trim().Length > 255)
                {
                    throw new ArgumentException(
                        "Each condition must contain 1 to 255 characters.");
                }
            }

            User approver = _userManager.GetActiveApproverById(approverId);
            if (approver.Role == "Admin" &&
            string.IsNullOrWhiteSpace(remarks))
            {
                throw new ArgumentException(
                    "Remarks are required when an Admin uses override authority.");
            }
            List<LoanApprovalDecision> decisions =
                _decisionManager.GetByApplicationId(applicationId);

            int approvalLevel =
    _userManager.GetApprovalLevel(approverId);

            if (decisions.Count > 0)
            {
                LoanApprovalDecision previousDecision =
                    decisions[decisions.Count - 1];

                if (previousDecision.Decision != "Recommended for Next Level")
                    throw new InvalidOperationException(
                        "The previous approval level has not recommended this application.");

                if (previousDecision.ApproverId == approverId)
                    throw new InvalidOperationException(
                        "The same user cannot make decisions at multiple approval levels.");
            }

            if (!_userManager.HasApprovalAuthority(approverId, approvedAmount))
                throw new InvalidOperationException(
                    "This user does not have sufficient approval authority.");

            if (approvalLevel == 1 &&
                approver.Role == "Loan Officer" &&
                !_userManager.HasApprovalAuthority(
                    approverId, application.RequestedAmount))
            {
                throw new InvalidOperationException(
                    "This application must be recommended to the next approval level.");
            }

            LoanApprovalDecision decision = new LoanApprovalDecision
            {
                ApplicationId = applicationId,
                ApprovalLevel = approvalLevel,
                ApproverId = approverId,
                Decision = "Conditional Approval",
                ApprovedAmount = approvedAmount,
                IsOverride = approver.Role == "Admin",
                Remarks = remarks,
                DecidedAt = DateTime.Now
            };

            List<LoanApprovalCondition> approvalConditions =
            new List<LoanApprovalCondition>();

            foreach (string condition in conditions)
            {
                approvalConditions.Add(
                    new LoanApprovalCondition
                    {
                        ApplicationId = applicationId,
                        ConditionDescription = condition.Trim(),
                        IsSatisfied = false
                    });
            }

            int decisionId =
                _applicationManager.ConditionallyApproveWithConditions(
                    decision,
                    approvalConditions);

            if (decisionId == 0)
            {
                throw new InvalidOperationException(
                    "The conditional approval could not be saved.");
            }

            return decisionId;
        }
        public int FinalizeConditionalApproval(
            int applicationId,
            int approverId,
            string remarks)
        {
            LoanApplication application =
                _applicationManager.GetById(applicationId);

            if (application == null)
                throw new ArgumentException("Loan application not found.");

            if (application.ApplicationStatus != "Under Review")
                throw new InvalidOperationException(
                    "Only applications under review can be finalized.");

            List<LoanApprovalDecision> decisions =
                _decisionManager.GetByApplicationId(applicationId);

            if (decisions.Count == 0)
                throw new InvalidOperationException(
                    "No approval decision was found.");

            LoanApprovalDecision previousDecision =
                decisions[decisions.Count - 1];

            if (previousDecision.Decision != "Conditional Approval" ||
                !previousDecision.ApprovedAmount.HasValue)
            {
                throw new InvalidOperationException(
                    "The application does not have a pending conditional approval.");
            }
            if (previousDecision.ApproverId == approverId)
            {
                throw new InvalidOperationException(
                    "A different authorized approver must finalize a conditional approval.");
            }
            if (!_conditionManager.AreAllConditionsSatisfied(applicationId))
                throw new InvalidOperationException(
                    "All approval conditions must be satisfied first.");

            User approver = _userManager.GetActiveApproverById(approverId);

            if (approver.Role == "Admin" &&
                string.IsNullOrWhiteSpace(remarks))
            {
                throw new ArgumentException(
                    "Remarks are required when an Admin uses override authority.");
            }
            decimal approvedAmount = previousDecision.ApprovedAmount.Value;

            if (!_userManager.HasApprovalAuthority(approverId, approvedAmount))
                throw new InvalidOperationException(
                    "This user does not have sufficient approval authority.");

            LoanApprovalDecision finalDecision = new LoanApprovalDecision
            {
                ApplicationId = applicationId,
                ApprovalLevel = _userManager.GetApprovalLevel(approverId),
                ApproverId = approverId,
                Decision = "Approved",
                ApprovedAmount = approvedAmount,
                IsOverride = approver.Role == "Admin",
                Remarks = remarks,
                DecidedAt = DateTime.Now
            };

            int decisionId = _applicationManager.ApproveWithDecision(
            finalDecision,
            remarks);

            if (decisionId == 0)
            {
                throw new InvalidOperationException(
                    "The conditional approval could not be finalized.");
            }

            return decisionId;
        }
        public int RejectApplication(
            int applicationId,
            int approverId,
            string rejectionReason)
        {
            LoanApplication application =
                _applicationManager.GetById(applicationId);

            if (application == null)
                throw new ArgumentException("Loan application not found.");

            if (application.ApplicationStatus != "Under Review")
                throw new InvalidOperationException(
                    "Only applications under review can be rejected.");

            if (string.IsNullOrWhiteSpace(rejectionReason))
                throw new ArgumentException("Rejection reason is required.");

            if (rejectionReason.Length > 1000)
                throw new ArgumentException(
                    "Rejection reason cannot exceed 1000 characters.");

            _userManager.GetActiveApproverById(approverId);

            List<LoanApprovalDecision> decisions =
                _decisionManager.GetByApplicationId(applicationId);

            int approvalLevel =
     _userManager.GetApprovalLevel(approverId);

            if (decisions.Count > 0)
            {
                LoanApprovalDecision previousDecision =
                    decisions[decisions.Count - 1];

                if (previousDecision.Decision != "Recommended for Next Level")
                {
                    throw new InvalidOperationException(
                        "The previous approval level has not recommended this application.");
                }

                if (previousDecision.ApproverId == approverId)
                {
                    throw new InvalidOperationException(
                        "The same user cannot make decisions at multiple approval levels.");
                }
            }

            LoanApprovalDecision decision = new LoanApprovalDecision
            {
                ApplicationId = applicationId,
                ApprovalLevel = approvalLevel,
                ApproverId = approverId,
                Decision = "Rejected",
                Remarks = rejectionReason,
                DecidedAt = DateTime.Now
            };

            int decisionId = _applicationManager.RejectWithDecision(
                decision,
                rejectionReason);

            if (decisionId == 0)
            {
                throw new InvalidOperationException(
                    "The application could not be rejected.");
            }

            return decisionId;
        }
    }
}
using System;
using System.Collections.Generic;
using LendingSystem.Interfaces;
using LendingSystem.Models;

namespace LendingSystem.Managers
{
    public class LoanApprovalConditionManager
    {
        private readonly ILoanApprovalConditionRepository _conditionRepository;

        public LoanApprovalConditionManager(
            ILoanApprovalConditionRepository conditionRepository)
        {
            _conditionRepository = conditionRepository;
        }

        public List<LoanApprovalCondition> GetByApplicationId(int applicationId)
        {
            if (applicationId <= 0)
                throw new ArgumentException("Invalid application ID.");

            return _conditionRepository.GetByApplicationId(applicationId);
        }
        public bool AreAllConditionsSatisfied(int applicationId)
{
    if (applicationId <= 0)
        throw new ArgumentException("Invalid application ID.");

    List<LoanApprovalCondition> conditions =
        _conditionRepository.GetByApplicationId(applicationId);

    if (conditions.Count == 0)
        return false;

    foreach (LoanApprovalCondition condition in conditions)
    {
        if (!condition.IsSatisfied)
            return false;
    }

    return true;
}
        public int Add(LoanApprovalCondition condition)
        {
            ValidateCondition(condition);

            return _conditionRepository.Add(condition);
        }

        public bool Update(LoanApprovalCondition condition)
        {
            if (condition == null)
                throw new ArgumentNullException(nameof(condition));

            if (condition.ConditionId <= 0)
                throw new ArgumentException("Invalid condition ID.");

            ValidateCondition(condition);

            return _conditionRepository.Update(condition);
        }

        public bool Delete(int conditionId)
        {
            if (conditionId <= 0)
                throw new ArgumentException("Invalid condition ID.");

            return _conditionRepository.Delete(conditionId);
        }

        private void ValidateCondition(LoanApprovalCondition condition)
        {
            if (condition == null)
                throw new ArgumentNullException(nameof(condition));

            if (condition.ApplicationId <= 0)
                throw new ArgumentException("Please select a valid loan application.");

            if (string.IsNullOrWhiteSpace(condition.ConditionDescription))
                throw new ArgumentException("Please enter a condition description.");

            if (condition.ConditionDescription.Length > 255)
                throw new ArgumentException("Condition description cannot exceed 255 characters.");

            if (condition.IsSatisfied && !condition.SatisfiedAt.HasValue)
                condition.SatisfiedAt = DateTime.Now;

            if (!condition.IsSatisfied)
                condition.SatisfiedAt = null;
        }
    }
}
using System.Collections.Generic;
using LendingSystem.Models;

namespace LendingSystem.Interfaces
{
    public interface ILoanEvaluationRepository
    {
        LoanEvaluation GetByApplicationId(int applicationId);

        List<LoanEvaluation> GetAll();

        int Add(LoanEvaluation evaluation);

        bool Update(LoanEvaluation evaluation);
        int AddAndRecordEvaluation(LoanEvaluation evaluation);
    }
}
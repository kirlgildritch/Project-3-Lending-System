using System.Collections.Generic;
using LendingSystem.Models;

namespace LendingSystem.Interfaces
{
    public interface ILoanApplicationRepository
    {
        List<LoanApplication> GetAll();

        LoanApplication GetById(int applicationId);

        void Add(LoanApplication application);

        void Update(LoanApplication application);

        List<LoanApplication> GetByCustomerId(int customerId);

        List<LoanApplication> GetByStatus(string status);

        bool RecordEvaluation(int applicationId, int evaluatedBy);

        bool Approve(int applicationId, decimal approvedAmount,
            int approvedBy, string approvalRemarks);

        bool Reject(int applicationId, int rejectedBy,
            string rejectionReason);
    }
}
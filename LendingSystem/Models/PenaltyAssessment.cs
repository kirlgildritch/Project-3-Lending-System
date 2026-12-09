using System;

namespace LendingSystem.Models
{
    public class PenaltyAssessment
    {
        public int LoanId { get; private set; }
        public int ScheduleId { get; private set; }
        public DateTime PenaltyDate { get; private set; }
        public decimal CalculationBase { get; private set; }
        public decimal PenaltyAmount { get; private set; }

        public PenaltyAssessment(
            int loanId,
            int scheduleId,
            DateTime penaltyDate,
            decimal calculationBase,
            decimal penaltyAmount)
        {
            LoanId = loanId;
            ScheduleId = scheduleId;
            PenaltyDate = penaltyDate.Date;
            CalculationBase = calculationBase;
            PenaltyAmount = penaltyAmount;
        }
    }
}

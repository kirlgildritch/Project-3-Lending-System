using LendingSystem.Managers;
using System;
using System.Collections.Generic;
using LendingSystem.Exceptions;
using LendingSystem.Models;
namespace LendingSystem.Managers
{
    public class CreditAssessmentManager
    {
        private readonly PaymentHistoryManager _paymentHistoryManager;
        private readonly CustomerCreditHistoryManager _customerCreditHistoryManager;
        private readonly IncomeStabilityManager _incomeStabilityManager;
        private readonly CreditScoreManager _creditScoreManager;

        public CreditAssessmentManager(
            PaymentHistoryManager paymentHistoryManager,
            CustomerCreditHistoryManager customerCreditHistoryManager,
            IncomeStabilityManager incomeStabilityManager,
            CreditScoreManager creditScoreManager)
        {
            _paymentHistoryManager = paymentHistoryManager;
            _customerCreditHistoryManager = customerCreditHistoryManager;
            _incomeStabilityManager = incomeStabilityManager;
            _creditScoreManager = creditScoreManager;
        }

      private int? TryAssessComponent(
    Func<int> assessmentFunction,
    string componentName,
    List<string> notAssessedComponents)
{
    try
    {
        return assessmentFunction();
    }
    catch (NotAssessedException)
    {
        notAssessedComponents.Add(componentName);
        return null;
    }
}

public CreditScore AssessCustomer(int customerId)
{
    if (customerId <= 0)
        throw new ArgumentException("Invalid customer ID.");

    List<string> notAssessedComponents =
        new List<string>();

    CreditScore creditScore = new CreditScore
    {
        CustomerId = customerId,
        AssessmentDate = DateTime.Today,

        PaymentHistoryScore = TryAssessComponent(
            () => _paymentHistoryManager.CalculatePaymentHistoryScore(customerId),
            "Payment History",
            notAssessedComponents),

        CreditUtilizationScore = TryAssessComponent(
            () => _customerCreditHistoryManager.CalculateCreditUtilizationScore(customerId),
            "Credit Utilization",
            notAssessedComponents),

        CreditHistoryLengthScore = TryAssessComponent(
            () => _customerCreditHistoryManager.CalculateCreditHistoryLengthScore(customerId),
            "Credit History Length",
            notAssessedComponents),

        IncomeStabilityScore = TryAssessComponent(
            () => _incomeStabilityManager.CalculateIncomeStabilityScore(customerId),
            "Income Stability",
            notAssessedComponents)
    };

    if (notAssessedComponents.Count > 0)
    {
        creditScore.Remarks =
            "Not Assessed: " +
            string.Join(", ", notAssessedComponents);
    }

    int assessmentId = _creditScoreManager.Add(creditScore);

    creditScore.CreditScoreId = assessmentId;

    return creditScore;
}

    }
}
using System;
using System.Collections.Generic;
using LendingSystem.Data;
using LendingSystem.Calculators;
using LendingSystem.Interfaces;
using LendingSystem.Models;
using LendingSystem.Security;

namespace LendingSystem.Managers
{
    public class LoanManager
    {
        private readonly ILoanRepository _loanRepository;
        private readonly CustomerManager _customerManager;
        private readonly LoanApplicationManager _loanApplicationManager;
        private readonly LoanProductManager _loanProductManager;
        private readonly LoanFinancialCalculator _loanFinancialCalculator;

        public LoanManager(CustomerManager customerManager)
            : this(new LoanRepository(), customerManager)
        {
        }

        public LoanManager(
            ILoanRepository loanRepository,
            CustomerManager customerManager)
            : this(loanRepository, customerManager, null, null)
        {
        }

        public LoanManager(
            ILoanRepository loanRepository,
            CustomerManager customerManager,
            LoanApplicationManager loanApplicationManager,
            LoanProductManager loanProductManager)
        {
            _loanRepository = loanRepository
                ?? throw new ArgumentNullException(nameof(loanRepository));
            _customerManager = customerManager
                ?? throw new ArgumentNullException(nameof(customerManager));
            _loanApplicationManager = loanApplicationManager;
            _loanProductManager = loanProductManager;
            _loanFinancialCalculator = new LoanFinancialCalculator();
        }

        public int GetExistingLoanCount(int customerId)
        {
            if (customerId <= 0)
                throw new ArgumentException("Invalid customer ID.");

            if (_customerManager.GetCustomerById(customerId) == null)
                throw new InvalidOperationException("Customer does not exist.");

            return _loanRepository.GetExistingLoanCount(customerId);
        }
        public bool HasLoanWithStatus(int customerId, string loanStatus)
        {
            if (customerId <= 0)
                throw new ArgumentException("Invalid customer ID.");

            if (string.IsNullOrWhiteSpace(loanStatus))
                throw new ArgumentException("Loan status is required.");

            if (_customerManager.GetCustomerById(customerId) == null)
                throw new InvalidOperationException("Customer does not exist.");

            return _loanRepository.HasLoanWithStatus(customerId, loanStatus);
        }

        public List<Loan> GetPendingLoans()
        {
            return _loanRepository.GetPendingLoans();
        }

        public List<Loan> GetActiveLoans()
        {
            return _loanRepository.GetAll().FindAll(
                loan => loan != null && loan.LoanStatus == "Active");
        }

        public Loan CreateLoanFromApprovedApplication(int applicationId)
        {
            if (applicationId <= 0)
                throw new ArgumentException("Invalid loan application ID.");

            if (!UserSession.IsAuthenticated ||
                (UserSession.CurrentUser.Role != "Admin" &&
                 UserSession.CurrentUser.Role != "Loan Officer"))
            {
                throw new UnauthorizedAccessException(
                    "Only an authenticated Admin or Loan Officer can create a loan.");
            }

            if (_loanApplicationManager == null || _loanProductManager == null)
            {
                throw new InvalidOperationException(
                    "Loan creation dependencies were not configured.");
            }

            LoanApplication application = _loanApplicationManager.GetById(applicationId);

            if (application == null)
                throw new InvalidOperationException("Loan application does not exist.");

            if (application.ApplicationStatus != "Approved")
                throw new InvalidOperationException("Only approved applications can be converted into loans.");

            if (!application.ApprovedAmount.HasValue || application.ApprovedAmount.Value <= 0)
                throw new InvalidOperationException("The approved amount must be greater than zero.");

            if (_customerManager.GetCustomerById(application.CustomerId) == null)
                throw new InvalidOperationException("The application customer does not exist.");

            LoanProductTerm term = _loanProductManager.GetTermById(application.LoanProductTermId);

            if (term == null)
                throw new InvalidOperationException("The selected loan product term does not exist.");

            if (term.TermMonths <= 0 || term.TermMonths != application.TermMonths)
                throw new InvalidOperationException("The selected loan product term is invalid.");

            LoanProduct product = _loanProductManager.GetById(term.LoanProductId);

            if (product == null)
                throw new InvalidOperationException("The selected loan product does not exist.");

            ValidateProductTerms(product);

            if (application.ApprovedAmount.Value < product.MinimumAmount ||
                application.ApprovedAmount.Value > product.MaximumAmount)
            {
                throw new ArgumentOutOfRangeException(
                    "ApprovedAmount",
                    "Approved amount must be between ₱" +
                    product.MinimumAmount.ToString("N2") + " and ₱" +
                    product.MaximumAmount.ToString("N2") +
                    " for the selected loan product.");
            }

            if (_loanRepository.GetByApplicationId(applicationId) != null)
                throw new InvalidOperationException("A loan record already exists for this application.");

            LoanFinancialCalculator.CalculationResult calculation =
                _loanFinancialCalculator.Calculate(
                    application.ApprovedAmount.Value,
                    product.InterestRate,
                    product.InterestMethod,
                    product.InterestType,
                    term.TermMonths,
                    product.ServiceCharge);

            int loanId = _loanRepository.CreateFromApprovedApplication(
                applicationId,
                calculation.TotalInterest,
                calculation.TotalPayable,
                calculation.MonthlyAmortization,
                application.ApprovedAmount.Value,
                product.InterestRate,
                product.InterestMethod,
                product.InterestType,
                term.TermMonths,
                product.ServiceCharge,
                application.LoanProductTermId,
                term.LoanProductId,
                application.CustomerId);

            if (loanId <= 0)
            {
                throw new InvalidOperationException(
                    "The application, selected loan term, or product settings changed during loan creation. Refresh and try again.");
            }

            return _loanRepository.GetById(loanId);
        }

        public void DisburseLoan(int loanId)
        {
            if (loanId <= 0)
                throw new ArgumentException("Invalid loan ID.", nameof(loanId));

            if (!UserSession.IsAuthenticated ||
                UserSession.CurrentUser == null ||
                (UserSession.CurrentUser.Role != "Admin" &&
                 UserSession.CurrentUser.Role != "Loan Officer"))
            {
                throw new UnauthorizedAccessException(
                    "Only an authenticated Admin or Loan Officer can disburse a loan.");
            }

            int disbursedBy = UserSession.CurrentUser.UserId;
            if (disbursedBy <= 0)
                throw new InvalidOperationException(
                    "The authenticated user does not have a valid user ID.");

            Loan loan = _loanRepository.GetById(loanId);
            if (loan == null)
                throw new InvalidOperationException("Loan does not exist.");

            if (loan.LoanStatus != "Pending")
            {
                throw new InvalidOperationException(
                    "Only Pending loans can be disbursed. Current status: " +
                    loan.LoanStatus + ".");
            }

            if (loan.DisbursementDate.HasValue || loan.DisbursedBy.HasValue)
            {
                throw new InvalidOperationException(
                    "This Pending loan already has disbursement details and cannot be disbursed again.");
            }

            if (loan.TotalPayable <= 0m)
                throw new InvalidOperationException(
                    "Total payable must be greater than zero before disbursement.");

            LoanFinancialCalculator.CalculationResult calculation =
                _loanFinancialCalculator.Calculate(
                    loan.LoanAmount,
                    loan.InterestRate,
                    loan.InterestMethod,
                    loan.InterestType,
                    loan.TermMonths,
                    loan.ServiceCharge ?? 0m);

            if (calculation.TotalInterest != loan.TotalInterest ||
                calculation.TotalPayable != loan.TotalPayable ||
                calculation.MonthlyAmortization != loan.MonthlyAmortization)
            {
                throw new InvalidOperationException(
                    "The stored loan totals do not match the financial calculation. Disbursement was cancelled.");
            }

            _loanRepository.DisburseLoan(
                loanId,
                disbursedBy,
                loan,
                calculation);
        }

        private void ValidateProductTerms(LoanProduct product)
        {
            if (product.MinimumAmount <= 0m ||
                product.MaximumAmount < product.MinimumAmount ||
                product.InterestRate < 0 || product.ServiceCharge < 0 ||
                product.GracePeriodDays < 0 || product.PenaltyRate < 0)
            {
                throw new InvalidOperationException("The loan product contains invalid financial terms.");
            }

            if (product.InterestType != "Fixed" && product.InterestType != "Variable")
                throw new InvalidOperationException("The loan product has an invalid interest type.");

            if (product.InterestMethod != "Diminishing Balance" &&
                product.InterestMethod != "Flat Rate" &&
                product.InterestMethod != "Add-On Rate" &&
                product.InterestMethod != "Compound Interest")
            {
                throw new InvalidOperationException("The loan product has an invalid interest method.");
            }
        }
    }
}

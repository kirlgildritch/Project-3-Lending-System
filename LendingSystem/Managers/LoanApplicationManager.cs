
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


    }
}

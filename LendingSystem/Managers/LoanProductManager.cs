using LendingSystem.Interfaces;
using LendingSystem.Models;
using System;
using System.Collections.Generic;

namespace LendingSystem.Managers
{
    public class LoanProductManager
    {
        private readonly ILoanProductRepository _loanProductRepository;

        public LoanProductManager(ILoanProductRepository loanProductRepository)
        {
            _loanProductRepository = loanProductRepository
                ?? throw new ArgumentNullException(nameof(loanProductRepository));
        }
        public List<LoanProduct> GetAll()
        {
            return _loanProductRepository.GetAll();
        }

        public LoanProduct GetById(int loanProductId)
        {
            if (loanProductId <= 0)
            {
                throw new ArgumentException("Invalid loan product ID.");
            }

            return _loanProductRepository.GetById(loanProductId);
        }

        public void Add(LoanProduct loanProduct)
        {
            if (loanProduct == null)
            {
                throw new ArgumentNullException(nameof(loanProduct));
            }

            if (string.IsNullOrWhiteSpace(loanProduct.ProductName))
            {
                throw new ArgumentException("Product name is required.");
            }

            if (loanProduct.ProductName.Length > 100)
            {
                throw new ArgumentException("Product name cannot exceed 100 characters.");
            }

            if (loanProduct.InterestRate < 0)
            {
                throw new ArgumentException("Interest rate cannot be negative.");
            }

            if (loanProduct.ServiceCharge < 0)
            {
                throw new ArgumentException("Service charge cannot be negative.");
            }

            if (loanProduct.MinimumAmount <= 0)
            {
                throw new ArgumentException("Minimum loan amount must be greater than zero.");
            }

            if (loanProduct.MaximumAmount < loanProduct.MinimumAmount)
            {
                throw new ArgumentException("Maximum amount cannot be lower than minimum amount.");
            }

            if (loanProduct.GracePeriodDays < 0)
            {
                throw new ArgumentException("Grace period cannot be negative.");
            }

            if (loanProduct.PenaltyRate < 0)
            {
                throw new ArgumentException("Penalty rate cannot be negative.");
            }

            if (loanProduct.InterestType != "Fixed" &&
                loanProduct.InterestType != "Variable")
            {
                throw new ArgumentException("Invalid interest type.");
            }

            if (loanProduct.InterestMethod != "Diminishing Balance" &&
                loanProduct.InterestMethod != "Flat Rate" &&
                loanProduct.InterestMethod != "Add-On Rate" &&
                loanProduct.InterestMethod != "Compound Interest")
            {
                throw new ArgumentException("Invalid interest method.");
            }

            if (loanProduct.RequiresCollateral &&
                string.IsNullOrWhiteSpace(loanProduct.CollateralDescription))
            {
                throw new ArgumentException("Collateral description is required.");
            }

            if (_loanProductRepository.ProductNameExists(loanProduct.ProductName))
            {
                throw new ArgumentException("Loan product name already exists.");
            }


            _loanProductRepository.Add(loanProduct);
        }

        public void Update(LoanProduct loanProduct)
        {
            if (loanProduct == null)
            {
                throw new ArgumentNullException(nameof(loanProduct));
            }

            if (loanProduct.LoanProductId <= 0)
            {
                throw new ArgumentException("Invalid loan product ID.");
            }

            if (string.IsNullOrWhiteSpace(loanProduct.ProductName))
            {
                throw new ArgumentException("Product name is required.");
            }

            if (loanProduct.ProductName.Length > 100)
            {
                throw new ArgumentException("Product name cannot exceed 100 characters.");
            }

            if (loanProduct.InterestRate < 0)
            {
                throw new ArgumentException("Interest rate cannot be negative.");
            }

            if (loanProduct.ServiceCharge < 0)
            {
                throw new ArgumentException("Service charge cannot be negative.");
            }

            if (loanProduct.MinimumAmount <= 0)
            {
                throw new ArgumentException("Minimum loan amount must be greater than zero.");
            }

            if (loanProduct.MaximumAmount < loanProduct.MinimumAmount)
            {
                throw new ArgumentException("Maximum amount cannot be lower than minimum amount.");
            }

            if (loanProduct.GracePeriodDays < 0)
            {
                throw new ArgumentException("Grace period cannot be negative.");
            }

            if (loanProduct.PenaltyRate < 0)
            {
                throw new ArgumentException("Penalty rate cannot be negative.");
            }

            if (loanProduct.InterestType != "Fixed" &&
                loanProduct.InterestType != "Variable")
            {
                throw new ArgumentException("Invalid interest type.");
            }

            if (loanProduct.InterestMethod != "Diminishing Balance" &&
                loanProduct.InterestMethod != "Flat Rate" &&
                loanProduct.InterestMethod != "Add-On Rate" &&
                loanProduct.InterestMethod != "Compound Interest")
            {
                throw new ArgumentException("Invalid interest method.");
            }

            if (loanProduct.RequiresCollateral &&
                string.IsNullOrWhiteSpace(loanProduct.CollateralDescription))
            {
                throw new ArgumentException("Collateral description is required.");
            }

            if (_loanProductRepository.ProductNameExists(
                loanProduct.ProductName,
                loanProduct.LoanProductId))
            {
                throw new ArgumentException("Loan product name already exists.");
            }

            _loanProductRepository.Update(loanProduct);
        }



        public void Deactivate(int loanProductId)
        {
            if (loanProductId <= 0)
            {
                throw new ArgumentException("Invalid loan product ID.");
            }

            LoanProduct loanProduct = _loanProductRepository.GetById(loanProductId);

            if (loanProduct == null)
            {
                throw new ArgumentException("Loan product not found.");
            }

            if (!loanProduct.IsActive)
            {
                throw new InvalidOperationException("Loan product is already inactive.");
            }

            _loanProductRepository.Deactivate(loanProductId);
        }

        public void Activate(int loanProductId)
        {
            if (loanProductId <= 0)
            {
                throw new ArgumentException("Invalid loan product ID.");
            }

            LoanProduct loanProduct = _loanProductRepository.GetById(loanProductId);

            if (loanProduct == null)
            {
                throw new ArgumentException("Loan product not found.");
            }

            if (loanProduct.IsActive)
            {
                throw new InvalidOperationException("Loan product is already active.");
            }

            _loanProductRepository.Activate(loanProductId);
            var terms = _loanProductRepository
    .GetTermsByProductId(loanProductId);

            if (terms == null || terms.Count == 0)
            {
                throw new InvalidOperationException(
                    "Cannot activate a loan product without at least one loan term.");
            }
        }
        public List<LoanProduct> SearchByName(string name, bool isActive)
        {
            if (name == null)
            {
                name = string.Empty;
            }

            return _loanProductRepository.SearchByName(name.Trim(), isActive);
        }

        public List<LoanProduct> GetByStatus(bool isActive)
        {
            return _loanProductRepository.GetByStatus(isActive);
        }
        public List<LoanProductTerm> GetTermsByProductId(int loanProductId)
        {
            if (loanProductId <= 0)
            {
                throw new ArgumentException("Invalid loan product ID.");
            }

            return _loanProductRepository.GetTermsByProductId(loanProductId);
        }

        public LoanProductTerm GetTermById(int loanProductTermId)
        {
            if (loanProductTermId <= 0)
            {
                throw new ArgumentException("Invalid loan product term ID.");
            }

            return _loanProductRepository.GetTermById(loanProductTermId);
        }

        public void AddTerm(LoanProductTerm term)
        {
            if (term == null)
            {
                throw new ArgumentNullException("term");
            }

            if (term.LoanProductId <= 0)
            {
                throw new ArgumentException("Invalid loan product ID.");
            }

            if (term.TermMonths <= 0)
            {
                throw new ArgumentException("Term must be greater than zero.");
            }
            if (_loanProductRepository.TermExists(term.LoanProductId, term.TermMonths))
            {
                throw new ArgumentException("This loan product already has that term.");
            }


            _loanProductRepository.AddTerm(term);
        }
        public void UpdateTerm(LoanProductTerm term)
        {
            if (term == null)
            {
                throw new ArgumentNullException("term");
            }

            if (term.LoanProductTermId <= 0)
            {
                throw new ArgumentException("Invalid loan product term ID.");
            }

            if (term.LoanProductId <= 0)
            {
                throw new ArgumentException("Invalid loan product ID.");
            }

            if (term.TermMonths <= 0)
            {
                throw new ArgumentException("Term must be greater than zero.");
            }
            if (_loanProductRepository.TermExists(
                term.LoanProductId,
                term.TermMonths,
                term.LoanProductTermId))
            {
                throw new ArgumentException("This loan product already has that term.");
            }
            _loanProductRepository.UpdateTerm(term);
        }
        public void DeleteTerm(int loanProductTermId)
        {
            if (loanProductTermId <= 0)
            {
                throw new ArgumentException("Invalid loan product term ID.");
            }

            var term = _loanProductRepository.GetTermById(loanProductTermId);

            if (term == null)
            {
                throw new InvalidOperationException("Loan term not found.");
            }

            var product = _loanProductRepository.GetById(term.LoanProductId);

            if (product == null)
            {
                throw new InvalidOperationException("Loan product not found.");
            }

            var terms = _loanProductRepository
                .GetTermsByProductId(term.LoanProductId);

            if (product.IsActive && terms.Count <= 1)
            {
                throw new InvalidOperationException(
                    "Cannot delete the last loan term of an active product. " +
                    "Deactivate the product first.");
            }

            _loanProductRepository.DeleteTerm(loanProductTermId);
        }



    }

}

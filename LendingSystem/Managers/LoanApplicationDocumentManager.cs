using LendingSystem.Interfaces;
using LendingSystem.Models;
using System;
using System.Collections.Generic;

namespace LendingSystem.Managers
{
    public class LoanApplicationDocumentManager
    {
        private readonly ILoanApplicationDocumentRepository _documentRepository;

        public LoanApplicationDocumentManager(
            ILoanApplicationDocumentRepository documentRepository)
        {
            _documentRepository = documentRepository;
        }

        public List<LoanApplicationDocument> GetByApplicationId(int applicationId)
        {
            if (applicationId <= 0)
            {
                throw new ArgumentException("Invalid application ID.");
            }

            return _documentRepository.GetByApplicationId(applicationId);
        }

        public void Add(LoanApplicationDocument document)
        {
            ValidateDocument(document);
            NormalizeReviewStatus(document);

            bool alreadyExists = _documentRepository
                .GetByApplicationId(document.ApplicationId)
                .Exists(existing => existing.LoanProductDocumentId == document.LoanProductDocumentId);

            if (alreadyExists)
            {
                throw new ArgumentException(
                    "This document already exists for this loan application.");
            }

            _documentRepository.Add(document);
        }

        public void Update(LoanApplicationDocument document)
        {
            if (document == null)
            {
                throw new ArgumentNullException(nameof(document));
            }

            if (document.LoanApplicationDocumentId <= 0)
            {
                throw new ArgumentException("Invalid application document ID.");
            }

            ValidateRemarks(document);
            NormalizeRemarks(document);
            NormalizeReviewStatus(document);

            _documentRepository.Update(document);
        }

        public void Delete(int loanApplicationDocumentId)
        {
            if (loanApplicationDocumentId <= 0)
            {
                throw new ArgumentException("Invalid application document ID.");
            }

            _documentRepository.Delete(loanApplicationDocumentId);
        }

        private static void ValidateDocument(LoanApplicationDocument document)
        {
            if (document == null)
            {
                throw new ArgumentNullException(nameof(document));
            }

            if (document.ApplicationId <= 0)
            {
                throw new ArgumentException("Invalid application ID.");
            }

            if (document.LoanProductDocumentId <= 0)
            {
                throw new ArgumentException("Invalid loan product document ID.");
            }

            ValidateRemarks(document);
            NormalizeRemarks(document);
        }

        private static void ValidateRemarks(LoanApplicationDocument document)
        {
            if (document.Remarks != null && document.Remarks.Length > 255)
            {
                throw new ArgumentException("Remarks cannot exceed 255 characters.");
            }
        }

        private static void NormalizeRemarks(LoanApplicationDocument document)
        {
            document.Remarks = string.IsNullOrWhiteSpace(document.Remarks)
                ? null
                : document.Remarks.Trim();
        }

        private static void NormalizeReviewStatus(LoanApplicationDocument document)
        {
            if (string.IsNullOrWhiteSpace(document.ReviewStatus))
            {
                document.ReviewStatus = document.IsSubmitted
                    ? LoanApplicationDocumentReviewStatuses.Submitted
                    : LoanApplicationDocumentReviewStatuses.NotSubmitted;
            }

            if (!LoanApplicationDocumentReviewStatuses.IsValid(document.ReviewStatus))
            {
                throw new ArgumentException("Select a valid document review status.");
            }

            document.IsSubmitted = document.ReviewStatus !=
                LoanApplicationDocumentReviewStatuses.NotSubmitted;

            if (document.IsSubmitted)
            {
                document.SubmittedAt = document.SubmittedAt ?? DateTime.Now;
            }
            else
            {
                document.SubmittedAt = null;
            }
        }
    }
}

using LendingSystem.Interfaces;
using LendingSystem.Models;
using System;
using System.Collections.Generic;

namespace LendingSystem.Managers
{
    public class LoanProductDocumentManager
    {
        private readonly ILoanProductDocumentRepository _documentRepository;

        public LoanProductDocumentManager(ILoanProductDocumentRepository documentRepository)
        {
            _documentRepository = documentRepository;
        }


        public List<LoanProductDocument> GetByLoanProductId(int loanProductId)
        {
            if (loanProductId <= 0)
            {
                throw new ArgumentException("Invalid loan product ID.");
            }

            return _documentRepository.GetByLoanProductId(loanProductId);
        }

        public void Add(LoanProductDocument document)
{
    if (document == null)
    {
        throw new ArgumentNullException("document");
    }

    if (document.LoanProductId <= 0)
    {
        throw new ArgumentException("Invalid loan product ID.");
    }

    if (string.IsNullOrWhiteSpace(document.DocumentName))
    {
        throw new ArgumentException("Document name is required.");
    }

    document.DocumentName = document.DocumentName.Trim();

    if (document.DocumentName.Length > 150)
    {
        throw new ArgumentException("Document name cannot exceed 150 characters.");
    }

    if (_documentRepository.DocumentNameExists(
        document.LoanProductId,
        document.DocumentName))
    {
        throw new ArgumentException("This document already exists for this loan product.");
    }

    _documentRepository.Add(document);
}

public void Update(LoanProductDocument document)
{
    if (document == null)
    {
        throw new ArgumentNullException("document");
    }

    if (document.LoanProductDocumentId <= 0)
    {
        throw new ArgumentException("Invalid loan product document ID.");
    }

    if (document.LoanProductId <= 0)
    {
        throw new ArgumentException("Invalid loan product ID.");
    }

    if (string.IsNullOrWhiteSpace(document.DocumentName))
    {
        throw new ArgumentException("Document name is required.");
    }

    document.DocumentName = document.DocumentName.Trim();

    if (document.DocumentName.Length > 150)
    {
        throw new ArgumentException("Document name cannot exceed 150 characters.");
    }

    if (_documentRepository.DocumentNameExists(
        document.LoanProductId,
        document.DocumentName,
        document.LoanProductDocumentId))
    {
        throw new ArgumentException("This document already exists for this loan product.");
    }

    _documentRepository.Update(document);
}

public void Delete(int loanProductDocumentId)
{
    if (loanProductDocumentId <= 0)
    {
        throw new ArgumentException("Invalid loan product document ID.");
    }

    _documentRepository.Delete(loanProductDocumentId);
}


    }
}

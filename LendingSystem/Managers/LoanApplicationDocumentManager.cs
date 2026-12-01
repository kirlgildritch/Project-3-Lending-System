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
    if (document == null)
    {
        throw new ArgumentNullException("document");
    }

    if (document.ApplicationId <= 0)
    {
        throw new ArgumentException("Invalid application ID.");
    }

    if (document.LoanProductDocumentId <= 0)
    {
        throw new ArgumentException("Invalid loan product document ID.");
    }

    if (document.Remarks != null && document.Remarks.Length > 255)
    {
        throw new ArgumentException("Remarks cannot exceed 255 characters.");
    }

    document.Remarks = string.IsNullOrWhiteSpace(document.Remarks)
        ? null
        : document.Remarks.Trim();

    if (document.IsSubmitted)
    {
        document.SubmittedAt = document.SubmittedAt ?? DateTime.Now;
    }
    else
    {
        document.SubmittedAt = null;
    }

    bool alreadyExists = _documentRepository
        .GetByApplicationId(document.ApplicationId)
        .Exists(d => d.LoanProductDocumentId == document.LoanProductDocumentId);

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
        throw new ArgumentNullException("document");
    }

    if (document.LoanApplicationDocumentId <= 0)
    {
        throw new ArgumentException("Invalid application document ID.");
    }

    if (document.Remarks != null && document.Remarks.Length > 255)
    {
        throw new ArgumentException("Remarks cannot exceed 255 characters.");
    }

    document.Remarks = string.IsNullOrWhiteSpace(document.Remarks)
        ? null
        : document.Remarks.Trim();

    if (document.IsSubmitted)
    {
        document.SubmittedAt = document.SubmittedAt ?? DateTime.Now;
    }
    else
    {
        document.SubmittedAt = null;
    }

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
    }
}
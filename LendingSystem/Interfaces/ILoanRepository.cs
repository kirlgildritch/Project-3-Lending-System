namespace LendingSystem.Interfaces
{
    public interface ILoanRepository
    {
        int GetExistingLoanCount(int customerId);
        bool HasLoanWithStatus(int customerId, string loanStatus);
    }
}
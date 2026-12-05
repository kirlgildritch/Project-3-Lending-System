namespace LendingSystem.Interfaces
{
    public interface ILoanRepository
    {
        int GetExistingLoanCount(int customerId);
    }
}
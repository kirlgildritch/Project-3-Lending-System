using LendingSystem.Models;

namespace LendingSystem.Interfaces
{
    public interface IPaymentProcessingRepository
    {
        int ProcessPayment(Payment payment);
    }
}

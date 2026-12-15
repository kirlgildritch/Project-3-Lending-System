using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LendingSystem.Models;

namespace LendingSystem.Interfaces
{
    public interface ICustomerRepository
    {
        int GetTotalCustomerCount();

        List<Customer> GetAll();

        Customer GetById(int customerId);

        void Add(Customer customer);

        void AddFromPortalAccount(Customer customer, int borrowerAccountId);

        void Update(Customer customer);

        void UpdatePersonalInformation(Customer customer);

        void UpdateEmploymentInformation(Customer customer);

        void UpdatePortalProfileFields(Customer customer, System.Collections.Generic.ICollection<CustomerPortalField> fields);

        void Deactivate(int customerId);

        void Activate(int customerId);

        List<Customer> SearchByName(string name, bool isActive);

        bool ContactNumberExists(string contactNumber);

        bool ContactNumberExists(string contactNumber, int excludeCustomerId);

        bool IdentificationExists(
            string identificationType,
            string normalizedIdentificationNumber,
            int? excludeCustomerId);

        List<Customer> GetByStatus(bool isActive);

    }
}

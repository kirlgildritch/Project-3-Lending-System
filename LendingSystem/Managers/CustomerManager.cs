
using System;
using System.Collections.Generic;
using LendingSystem.Data;
using LendingSystem.Interfaces;
using LendingSystem.Models;

namespace LendingSystem.Managers
{
    public class CustomerManager
    {
        private readonly ICustomerRepository customerRepository;

        public CustomerManager()
        {
            customerRepository = new CustomerRepository();
        }

        public List<Customer> GetAllCustomers()
        {
            return customerRepository.GetAll();
        }

        public Customer GetCustomerById(int customerId)
        {
            if (customerId <= 0)
            {
                throw new ArgumentException("Invalid customer ID.");
            }

            return customerRepository.GetById(customerId);
        }

        public void AddCustomer(Customer customer)
        {
            if (customer == null)
            {
                throw new ArgumentNullException(nameof(customer));
            }

            if (string.IsNullOrWhiteSpace(customer.Fullname))
            {
                throw new ArgumentException("Customer name is required.");
            }

            if (string.IsNullOrWhiteSpace(customer.Address))
            {
                throw new ArgumentException("Customer address is required.");
            }

            if (string.IsNullOrWhiteSpace(customer.ContactNumber))
            {
                throw new ArgumentException("Contact number is required.");
            }
            if (string.IsNullOrWhiteSpace(customer.EmploymentStatus))
            {
                throw new ArgumentException("Please select an employment status.");
            }
            if (customerRepository.ContactNumberExists(customer.ContactNumber))
            {
                throw new ArgumentException("This contact number is already registered.");
            }
            if (string.IsNullOrWhiteSpace(customer.CustomerClassification))
            {
                customer.CustomerClassification = "Regular";
            }

            if (customer.CustomerClassification != "Regular" &&
                customer.CustomerClassification != "VIP" &&
                customer.CustomerClassification != "Blacklisted")
            {
                throw new ArgumentException("Invalid customer classification.");
            }
            customerRepository.Add(customer);
        }

        public void UpdateCustomer(Customer customer)
        {
            if (customer == null)
            {
                throw new ArgumentNullException(nameof(customer));
            }

            if (customer.CustomerId <= 0)
            {
                throw new ArgumentException("Invalid customer ID.");
            }

            if (string.IsNullOrWhiteSpace(customer.Fullname))
            {
                throw new ArgumentException("Customer name is required.");
            }

            if (string.IsNullOrWhiteSpace(customer.Address))
            {
                throw new ArgumentException("Customer address is required.");
            }

            if (string.IsNullOrWhiteSpace(customer.ContactNumber))
            {
                throw new ArgumentException("Contact number is required.");
            }
            if (string.IsNullOrWhiteSpace(customer.EmploymentStatus))
            {
                throw new ArgumentException("Please select an employment status.");
            }
            if (customerRepository.ContactNumberExists(
                customer.ContactNumber,
                customer.CustomerId))
            {
                throw new ArgumentException("This contact number is already registered to another customer.");
            }
            if (string.IsNullOrWhiteSpace(customer.CustomerClassification))
            {
                customer.CustomerClassification = "Regular";
            }

            if (customer.CustomerClassification != "Regular" &&
                customer.CustomerClassification != "VIP" &&
                customer.CustomerClassification != "Blacklisted")
            {
                throw new ArgumentException("Invalid customer classification.");
            }
            customerRepository.Update(customer);
        }

        public void DeactivateCustomer(int customerId)
        {
            if (customerId <= 0)
            {
                throw new ArgumentException("Invalid customer ID.");
            }

            Customer customer = customerRepository.GetById(customerId);

            if (customer == null)
            {
                throw new Exception("Customer does not exist.");
            }

            if (!customer.IsActive)
            {
                throw new Exception("Customer is already inactive.");
            }

            customerRepository.Deactivate(customerId);
        }

        public void ActivateCustomer(int customerId)
        {
            if (customerId <= 0)
                throw new ArgumentException("Invalid customer ID.");

            Customer customer = customerRepository.GetById(customerId);

            if (customer == null)
                throw new Exception("Customer does not exist.");

            if (customer.IsActive)
                throw new Exception("Customer is already active.");

            customerRepository.Activate(customerId);
        }
        public List<Customer> SearchCustomersByName(string name, bool isActive)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Please enter a customer name to search.");
            }

            return customerRepository.SearchByName(name.Trim(), isActive);
        }
        public List<Customer> GetCustomersByStatus(bool isActive)
        {
            return customerRepository.GetByStatus(isActive);
        }


    }
}

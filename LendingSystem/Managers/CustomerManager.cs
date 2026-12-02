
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
            ValidateLength(customer.Fullname, 150, "Customer name");

            if (string.IsNullOrWhiteSpace(customer.Address))
            {
                throw new ArgumentException("Customer address is required.");
            }
            ValidateLength(customer.Address, 150, "Customer address");

            if (string.IsNullOrWhiteSpace(customer.ContactNumber))
            {
                throw new ArgumentException("Contact number is required.");
            }
            ValidateLength(customer.ContactNumber, 20, "Contact number");
            if (string.IsNullOrWhiteSpace(customer.EmploymentStatus))
            {
                throw new ArgumentException("Please select an employment status.");
            }
            ValidateLength(customer.EmploymentStatus, 50, "Employment status");
            ValidateOptionalLength(customer.IdentificationType, 50, "Identification type");
            ValidateOptionalLength(customer.IdentificationNumber, 100, "Identification number");
            ValidateOptionalLength(customer.EmployerName, 150, "Employer name");
            ValidateOptionalLength(customer.Occupation, 100, "Occupation");
            ValidateMonthlyIncome(customer.MonthlyIncome);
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
            ValidateLength(customer.CustomerClassification, 30, "Customer classification");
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
            ValidateLength(customer.Fullname, 150, "Customer name");

            if (string.IsNullOrWhiteSpace(customer.Address))
            {
                throw new ArgumentException("Customer address is required.");
            }
            ValidateLength(customer.Address, 150, "Customer address");

            if (string.IsNullOrWhiteSpace(customer.ContactNumber))
            {
                throw new ArgumentException("Contact number is required.");
            }
            ValidateLength(customer.ContactNumber, 20, "Contact number");
            if (string.IsNullOrWhiteSpace(customer.EmploymentStatus))
            {
                throw new ArgumentException("Please select an employment status.");
            }
            ValidateLength(customer.EmploymentStatus, 50, "Employment status");
            ValidateOptionalLength(customer.IdentificationType, 50, "Identification type");
            ValidateOptionalLength(customer.IdentificationNumber, 100, "Identification number");
            ValidateOptionalLength(customer.EmployerName, 150, "Employer name");
            ValidateOptionalLength(customer.Occupation, 100, "Occupation");
            ValidateMonthlyIncome(customer.MonthlyIncome);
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
            ValidateLength(customer.CustomerClassification, 30, "Customer classification");
            customerRepository.Update(customer);
        }

        private static void ValidateOptionalLength(string value, int maxLength, string fieldName)
        {
            if (!string.IsNullOrEmpty(value))
            {
                ValidateLength(value, maxLength, fieldName);
            }
        }

        private static void ValidateLength(string value, int maxLength, string fieldName)
        {
            if (value != null && value.Length > maxLength)
            {
                throw new ArgumentException($"{fieldName} cannot exceed {maxLength} characters.");
            }
        }

        private static void ValidateMonthlyIncome(decimal? monthlyIncome)
        {
            if (monthlyIncome.HasValue && monthlyIncome.Value < 0)
            {
                throw new ArgumentException("Monthly income cannot be negative.");
            }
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

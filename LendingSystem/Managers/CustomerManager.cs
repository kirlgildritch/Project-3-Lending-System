
using LendingSystem.Data;
using LendingSystem.Interfaces;
using LendingSystem.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Linq;
using LendingSystem.Security;

namespace LendingSystem.Managers
{
    public class CustomerManager
    {
        public const decimal MinimumPositiveMonthlyIncome = 1000m;
        public const decimal MaximumMonthlyIncome = 10000000m;

        private readonly ICustomerRepository customerRepository;

        public CustomerManager()
        {
            customerRepository = new CustomerRepository();
        }

        public List<Customer> GetAllCustomers()
        {
            return customerRepository.GetAll();
        }

        public int GetTotalCustomerCount()
        {
            return customerRepository.GetTotalCustomerCount();
        }

        public Customer GetCustomerById(int customerId)
        {
            if (customerId <= 0)
            {
                throw new ArgumentException("Invalid customer ID.");
            }

            try
            {
                return customerRepository.GetById(customerId);
            }
            catch (Exception)
            {
                throw new InvalidOperationException(
                    "Unable to load customer details. Please try again.");
            }
        }

        public void AddCustomer(Customer customer)
        {
            try
            {
                ValidateCustomerDetails(customer);
                ValidateCustomerClassification(customer, useDefault: true);
                ValidateUniquePersonalInformation(customer, null);

                customerRepository.Add(customer);
            }
            catch (ArgumentException)
            {
                throw;
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (Exception)
            {
                throw new InvalidOperationException(
                    "Unable to save customer information. Please try again.");
            }
        }

        internal void AddCustomerFromPortalAccount(Customer customer, int borrowerAccountId)
        {
            try
            {
                ValidateCustomerDetails(customer);
                ValidateCustomerClassification(customer, useDefault: true);
                ValidateUniquePersonalInformation(customer, null);
                customerRepository.AddFromPortalAccount(customer, borrowerAccountId);
            }
            catch (ArgumentException)
            {
                throw;
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (Exception)
            {
                throw new InvalidOperationException(
                    "Unable to create the customer and link the portal account. Please try again.");
            }
        }

        public void UpdateCustomer(Customer customer)
        {
            if (customer == null)
            {
                throw new ArgumentNullException(nameof(customer));
            }

            ValidateCustomerId(customer);

            try
            {
                PreserveClassificationWhenMissing(customer);
                ValidateCustomerDetails(customer);
                ValidateCustomerClassification(customer, useDefault: false);
                ValidateUniquePersonalInformation(customer, customer.CustomerId);

                customerRepository.Update(customer);
            }
            catch (ArgumentException)
            {
                throw;
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (Exception)
            {
                throw new InvalidOperationException(
                    "Unable to update customer information. Please try again.");
            }
        }

        public void UpdatePersonalInformation(Customer customer)
        {
            ValidateCustomerId(customer);

            try
            {
                PreserveClassificationWhenMissing(customer);
                ValidatePersonalInformation(customer);
                ValidateCustomerClassification(customer, useDefault: false);
                ValidateUniquePersonalInformation(customer, customer.CustomerId);
                customerRepository.UpdatePersonalInformation(customer);
            }
            catch (ArgumentException)
            {
                throw;
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (Exception)
            {
                throw new InvalidOperationException(
                    "Unable to update personal information. Please try again.");
            }
        }

        public void UpdateEmploymentInformation(Customer customer)
        {
            ValidateCustomerId(customer);

            try
            {
                ValidateEmploymentDetails(customer);
                customerRepository.UpdateEmploymentInformation(customer);
            }
            catch (ArgumentException)
            {
                throw;
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (Exception)
            {
                throw new InvalidOperationException(
                    "Unable to update employment information. Please try again.");
            }
        }

        public void ApplyPortalProfileChanges(
            int customerId,
            Customer portalValues,
            ICollection<CustomerPortalField> acceptedFields)
        {
            string role = UserSession.CurrentUser?.Role?.Trim();
            if (!UserSession.IsAuthenticated || UserSession.CurrentUser?.IsActive != true ||
                !(string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase) ||
                  string.Equals(role, "Loan Officer", StringComparison.OrdinalIgnoreCase)))
                throw new UnauthorizedAccessException(
                    "Only an administrator or loan officer can accept portal profile changes.");

            if (customerId <= 0 || portalValues == null || acceptedFields == null)
                throw new ArgumentException("Customer profile information is invalid.");

            Customer current = customerRepository.GetById(customerId);
            if (current == null || !current.IsActive)
                throw new InvalidOperationException("Customer does not exist or is inactive.");

            var fields = acceptedFields.Distinct().ToList();
            if (fields.Count == 0)
                throw new ArgumentException("Select at least one portal change to accept.");

            foreach (CustomerPortalField field in fields)
            {
                switch (field)
                {
                    case CustomerPortalField.FirstName: current.FirstName = portalValues.FirstName; break;
                    case CustomerPortalField.MiddleName: current.MiddleName = portalValues.MiddleName; break;
                    case CustomerPortalField.LastName: current.LastName = portalValues.LastName; break;
                    case CustomerPortalField.ContactNumber: current.ContactNumber = portalValues.ContactNumber; break;
                    case CustomerPortalField.Address: current.Address = portalValues.Address; break;
                    case CustomerPortalField.EmploymentStatus: current.EmploymentStatus = portalValues.EmploymentStatus; break;
                    case CustomerPortalField.EmployerName: current.EmployerName = portalValues.EmployerName; break;
                    case CustomerPortalField.Occupation: current.Occupation = portalValues.Occupation; break;
                    case CustomerPortalField.MonthlyIncome: current.MonthlyIncome = portalValues.MonthlyIncome; break;
                    case CustomerPortalField.EmploymentStartDate: current.EmploymentStartDate = portalValues.EmploymentStartDate; break;
                    default: throw new ArgumentException("A selected portal field cannot be updated.");
                }
            }

            ValidateAcceptedPersonalFields(current, fields, customerId);

            if (fields.Any(IsEmploymentField))
                ValidateEmploymentDetails(current);

            try
            {
                customerRepository.UpdatePortalProfileFields(current, fields);
            }
            catch (ArgumentException) { throw; }
            catch (InvalidOperationException) { throw; }
            catch (Exception)
            {
                throw new InvalidOperationException(
                    "Unable to accept the selected portal profile changes. Please try again.");
            }
        }

        private void ValidateAcceptedPersonalFields(
            Customer customer,
            ICollection<CustomerPortalField> fields,
            int customerId)
        {
            if (fields.Contains(CustomerPortalField.FirstName))
                customer.FirstName = NormalizeWhitespace(customer.FirstName);
            if (fields.Contains(CustomerPortalField.MiddleName))
                customer.MiddleName = NormalizeWhitespace(customer.MiddleName);
            if (fields.Contains(CustomerPortalField.LastName))
                customer.LastName = NormalizeWhitespace(customer.LastName);

            ValidateNamePart(customer.FirstName, fields.Contains(CustomerPortalField.FirstName), "First name", nameof(Customer.FirstName));
            ValidateNamePart(customer.MiddleName, fields.Contains(CustomerPortalField.MiddleName), "Middle name", nameof(Customer.MiddleName), optional: true);
            ValidateNamePart(customer.LastName, fields.Contains(CustomerPortalField.LastName), "Last name", nameof(Customer.LastName));
            if (fields.Any(field => field == CustomerPortalField.FirstName ||
                                    field == CustomerPortalField.MiddleName ||
                                    field == CustomerPortalField.LastName))
                ValidateLength(customer.Fullname, 150, "Full name", nameof(Customer.FirstName));

            if (fields.Contains(CustomerPortalField.ContactNumber))
            {
                customer.ContactNumber = NormalizePhilippineMobileNumber(customer.ContactNumber);
                ValidateLength(customer.ContactNumber, 20, "Contact number", nameof(Customer.ContactNumber));
                if (customerRepository.ContactNumberExists(customer.ContactNumber, customerId))
                    throw new ArgumentException("This contact number is already registered to another customer.", nameof(Customer.ContactNumber));
            }

            if (fields.Contains(CustomerPortalField.Address))
            {
                customer.Address = NormalizeWhitespace(customer.Address);
                if (string.IsNullOrWhiteSpace(customer.Address) || customer.Address.Length < 5 ||
                    !ContainsOnlyAddressCharacters(customer.Address))
                    throw new ArgumentException("Enter a valid customer address.", nameof(Customer.Address));
                ValidateLength(customer.Address, 150, "Address", nameof(Customer.Address));
            }
        }

        private static bool IsEmploymentField(CustomerPortalField field)
        {
            return field == CustomerPortalField.EmploymentStatus ||
                   field == CustomerPortalField.EmployerName ||
                   field == CustomerPortalField.Occupation ||
                   field == CustomerPortalField.MonthlyIncome ||
                   field == CustomerPortalField.EmploymentStartDate;
        }

        private void ValidateUniquePersonalInformation(Customer customer, int? excludeCustomerId)
        {
            bool contactExists = excludeCustomerId.HasValue
                ? customerRepository.ContactNumberExists(customer.ContactNumber, excludeCustomerId.Value)
                : customerRepository.ContactNumberExists(customer.ContactNumber);

            if (contactExists)
            {
                throw new ArgumentException(
                    excludeCustomerId.HasValue
                        ? "This contact number is already registered to another customer."
                        : "This contact number is already registered.",
                    nameof(Customer.ContactNumber));
            }

            if (customer.IdentificationType != null &&
                customerRepository.IdentificationExists(
                    customer.IdentificationType.ToUpperInvariant(),
                    GetIdentificationComparisonValue(customer.IdentificationNumber),
                    excludeCustomerId))
            {
                throw new ArgumentException(
                    excludeCustomerId.HasValue
                        ? "This identification type and number are already registered to another customer."
                        : "This identification type and number are already registered.",
                    nameof(Customer.IdentificationNumber));
            }
        }

        private void PreserveClassificationWhenMissing(Customer customer)
        {
            if (!string.IsNullOrWhiteSpace(customer.CustomerClassification))
            {
                return;
            }

            Customer existing = customerRepository.GetById(customer.CustomerId);
            if (existing == null)
            {
                throw new InvalidOperationException("Customer does not exist.");
            }

            customer.CustomerClassification = existing.CustomerClassification;
        }

        private static void ValidateCustomerId(Customer customer)
        {
            if (customer == null)
            {
                throw new ArgumentNullException(nameof(customer));
            }

            if (customer.CustomerId <= 0)
            {
                throw new ArgumentException("Invalid customer ID.", nameof(Customer.CustomerId));
            }
        }

        public static void ValidateCustomerDetails(Customer customer)
        {
            ValidatePersonalInformation(customer);
            ValidateEmploymentDetails(customer);
        }

        public static void ValidatePersonalInformation(Customer customer)
        {
            if (customer == null)
            {
                throw new ArgumentNullException(nameof(customer));
            }

            customer.FirstName = NormalizeWhitespace(customer.FirstName);
            customer.MiddleName = NormalizeWhitespace(customer.MiddleName);
            customer.LastName = NormalizeWhitespace(customer.LastName);
            ValidateNamePart(customer.FirstName, true, "First name", nameof(Customer.FirstName));
            ValidateNamePart(customer.MiddleName, true, "Middle name", nameof(Customer.MiddleName), optional: true);
            ValidateNamePart(customer.LastName, true, "Last name", nameof(Customer.LastName));
            ValidateLength(customer.Fullname, 150, "Combined name", nameof(Customer.FirstName));

            customer.ContactNumber = NormalizePhilippineMobileNumber(customer.ContactNumber);
            ValidateLength(
                customer.ContactNumber,
                20,
                "Contact number",
                nameof(Customer.ContactNumber));

            customer.Address = NormalizeWhitespace(customer.Address);
            if (string.IsNullOrWhiteSpace(customer.Address))
            {
                throw new ArgumentException("Address is required.", nameof(Customer.Address));
            }

            if (customer.Address.Length < 5)
            {
                throw new ArgumentException(
                    "Address must contain at least 5 characters.",
                    nameof(Customer.Address));
            }

            ValidateLength(customer.Address, 150, "Address", nameof(Customer.Address));
            if (!ContainsOnlyAddressCharacters(customer.Address))
            {
                throw new ArgumentException(
                    "Address contains unsupported characters.",
                    nameof(Customer.Address));
            }

            customer.IdentificationType = NormalizeWhitespace(customer.IdentificationType);
            customer.IdentificationNumber = NormalizeWhitespace(customer.IdentificationNumber);
            ValidateIdentificationDetails(customer);
        }

        private static void ValidateNamePart(
            string value,
            bool validate,
            string fieldName,
            string parameterName,
            bool optional = false)
        {
            if (!validate)
                return;

            if (string.IsNullOrWhiteSpace(value))
            {
                if (optional)
                    return;

                throw new ArgumentException(fieldName + " is required.", parameterName);
            }

            if (!ContainsOnlyNameCharacters(value))
                throw new ArgumentException(fieldName + " may contain letters, spaces, hyphens, apostrophes, and periods only.", parameterName);

            ValidateLength(value, 75, fieldName, parameterName);
        }

        private static void ValidateIdentificationDetails(Customer customer)
        {
            bool hasType = !string.IsNullOrWhiteSpace(customer.IdentificationType);
            bool hasNumber = !string.IsNullOrWhiteSpace(customer.IdentificationNumber);

            if (string.Equals(customer.IdentificationType, "Other", StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(
                    "Specify the identification type selected as Other.",
                    nameof(Customer.IdentificationType));
            }

            if (!hasType && !hasNumber)
            {
                return;
            }

            if (!hasType)
            {
                throw new ArgumentException(
                    "Select an identification type when providing an identification number.",
                    nameof(Customer.IdentificationType));
            }

            if (!hasNumber)
            {
                throw new ArgumentException(
                    "Identification number is required when an identification type is selected.",
                    nameof(Customer.IdentificationNumber));
            }

            ValidateLength(
                customer.IdentificationType,
                50,
                "Identification type",
                nameof(Customer.IdentificationType));
            ValidateLength(
                customer.IdentificationNumber,
                100,
                "Identification number",
                nameof(Customer.IdentificationNumber));

            if (!ContainsOnlyIdentificationCharacters(customer.IdentificationNumber))
            {
                throw new ArgumentException(
                    "Identification number may contain letters, numbers, spaces, hyphens, slashes, and periods only.",
                    nameof(Customer.IdentificationNumber));
            }
        }

        private static void ValidateCustomerClassification(Customer customer, bool useDefault)
        {
            if (string.IsNullOrWhiteSpace(customer.CustomerClassification) && useDefault)
            {
                customer.CustomerClassification = "Regular";
            }

            if (string.IsNullOrWhiteSpace(customer.CustomerClassification))
            {
                throw new ArgumentException(
                    "Customer classification is required.",
                    nameof(Customer.CustomerClassification));
            }

            customer.CustomerClassification = customer.CustomerClassification.Trim();
            if (!string.Equals(customer.CustomerClassification, "Regular", StringComparison.Ordinal) &&
                !string.Equals(customer.CustomerClassification, "VIP", StringComparison.Ordinal) &&
                !string.Equals(customer.CustomerClassification, "Blacklisted", StringComparison.Ordinal))
            {
                throw new ArgumentException(
                    "Customer classification must be Regular, VIP, or Blacklisted.",
                    nameof(Customer.CustomerClassification));
            }

            ValidateLength(
                customer.CustomerClassification,
                30,
                "Customer classification",
                nameof(Customer.CustomerClassification));
        }

        internal static string NormalizePhilippineMobileNumber(string contactNumber)
        {
            if (string.IsNullOrWhiteSpace(contactNumber))
            {
                throw new ArgumentException("Contact number is required.", nameof(Customer.ContactNumber));
            }

            StringBuilder compact = new StringBuilder(contactNumber.Length);
            bool encounteredContent = false;
            foreach (char character in contactNumber.Trim())
            {
                if (char.IsWhiteSpace(character) || character == '-')
                {
                    continue;
                }

                if (character == '+' && !encounteredContent)
                {
                    compact.Append(character);
                    encounteredContent = true;
                    continue;
                }

                if (character < '0' || character > '9')
                {
                    throw new ArgumentException(
                        "Enter a Philippine mobile number such as 09123456789 or +639123456789.",
                        nameof(Customer.ContactNumber));
                }

                compact.Append(character);
                encounteredContent = true;
            }

            string normalized = compact.ToString();
            if (normalized.StartsWith("+63", StringComparison.Ordinal))
            {
                normalized = "0" + normalized.Substring(3);
            }

            if (normalized.Length != 11 ||
                !normalized.StartsWith("09", StringComparison.Ordinal) ||
                !AllAsciiDigits(normalized))
            {
                throw new ArgumentException(
                    "Enter a valid 11-digit Philippine mobile number starting with 09.",
                    nameof(Customer.ContactNumber));
            }

            return normalized;
        }

        internal static string NormalizeWhitespace(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            StringBuilder normalized = new StringBuilder(value.Length);
            bool pendingSpace = false;
            foreach (char character in value.Normalize(NormalizationForm.FormC))
            {
                if (char.IsWhiteSpace(character))
                {
                    pendingSpace = normalized.Length > 0;
                    continue;
                }

                if (pendingSpace)
                {
                    normalized.Append(' ');
                    pendingSpace = false;
                }

                normalized.Append(character);
            }

            return normalized.ToString();
        }

        private static string GetIdentificationComparisonValue(string identificationNumber)
        {
            StringBuilder comparisonValue = new StringBuilder(identificationNumber.Length);
            foreach (char character in identificationNumber)
            {
                if (char.IsLetterOrDigit(character))
                {
                    comparisonValue.Append(char.ToUpperInvariant(character));
                }
            }

            return comparisonValue.ToString();
        }

        private static bool ContainsOnlyNameCharacters(string value)
        {
            bool containsLetter = false;
            foreach (char character in value)
            {
                if (char.IsLetter(character))
                {
                    containsLetter = true;
                    continue;
                }

                UnicodeCategory category = char.GetUnicodeCategory(character);
                if (category == UnicodeCategory.NonSpacingMark ||
                    category == UnicodeCategory.SpacingCombiningMark ||
                    category == UnicodeCategory.EnclosingMark ||
                    character == ' ' || character == '-' || character == '\'' ||
                    character == '\u2019' || character == '.')
                {
                    continue;
                }

                return false;
            }

            return containsLetter;
        }

        private static bool ContainsOnlyAddressCharacters(string value)
        {
            bool containsLetterOrDigit = false;
            const string punctuation = ",.-/#'’&()";
            foreach (char character in value)
            {
                if (char.IsLetterOrDigit(character))
                {
                    containsLetterOrDigit = true;
                    continue;
                }

                UnicodeCategory category = char.GetUnicodeCategory(character);
                if (category == UnicodeCategory.NonSpacingMark ||
                    category == UnicodeCategory.SpacingCombiningMark ||
                    category == UnicodeCategory.EnclosingMark ||
                    character == ' ' || punctuation.IndexOf(character) >= 0)
                {
                    continue;
                }

                return false;
            }

            return containsLetterOrDigit;
        }

        private static bool ContainsOnlyIdentificationCharacters(string value)
        {
            bool containsLetterOrDigit = false;
            foreach (char character in value)
            {
                if (char.IsLetterOrDigit(character))
                {
                    containsLetterOrDigit = true;
                    continue;
                }

                if (character == ' ' || character == '-' || character == '/' || character == '.')
                {
                    continue;
                }

                return false;
            }

            return containsLetterOrDigit;
        }

        private static bool AllAsciiDigits(string value)
        {
            foreach (char character in value)
            {
                if (character < '0' || character > '9')
                {
                    return false;
                }
            }

            return true;
        }

        public static void ValidateEmploymentDetails(Customer customer)
        {
            if (customer == null)
            {
                throw new ArgumentNullException(nameof(customer));
            }

            if (string.IsNullOrWhiteSpace(customer.EmploymentStatus))
            {
                throw new ArgumentException("Please select an employment status.");
            }

            customer.EmploymentStatus = customer.EmploymentStatus.Trim();
            ValidateLength(
                customer.EmploymentStatus,
                50,
                "Employment status",
                nameof(Customer.EmploymentStatus));
            customer.EmployerName = NormalizeWhitespace(customer.EmployerName);
            customer.Occupation = NormalizeWhitespace(customer.Occupation);
            ValidateOptionalLength(
                customer.EmployerName,
                150,
                "Employer name",
                nameof(Customer.EmployerName));
            ValidateOptionalLength(
                customer.Occupation,
                100,
                "Occupation",
                nameof(Customer.Occupation));
            ValidateMonthlyIncome(customer.MonthlyIncome);

            bool isEmployed = string.Equals(
                customer.EmploymentStatus, "Employed", StringComparison.OrdinalIgnoreCase);
            bool isSelfEmployed = string.Equals(
                customer.EmploymentStatus, "Self-Employed", StringComparison.OrdinalIgnoreCase);
            bool isUnemployed = string.Equals(
                customer.EmploymentStatus, "Unemployed", StringComparison.OrdinalIgnoreCase);
            bool isRetired = string.Equals(
                customer.EmploymentStatus, "Retired", StringComparison.OrdinalIgnoreCase);

            if (!isEmployed && !isSelfEmployed && !isUnemployed && !isRetired)
            {
                throw new ArgumentException(
                    "Select Employed, Self-Employed, Unemployed, or Retired.",
                    nameof(Customer.EmploymentStatus));
            }

            if (isEmployed && string.IsNullOrWhiteSpace(customer.EmployerName))
            {
                throw new ArgumentException(
                    "Employer name is required for employed customers.",
                    nameof(Customer.EmployerName));
            }

            if ((isEmployed || isSelfEmployed) &&
                string.IsNullOrWhiteSpace(customer.Occupation))
            {
                throw new ArgumentException(
                    "Occupation is required for employed and self-employed customers.",
                    nameof(Customer.Occupation));
            }

            if ((isEmployed || isSelfEmployed) &&
                (!customer.MonthlyIncome.HasValue || customer.MonthlyIncome.Value <= 0m))
            {
                throw new ArgumentException(
                    "Enter a positive monthly income for employed and self-employed customers.",
                    nameof(Customer.MonthlyIncome));
            }

            if (isEmployed && !customer.EmploymentStartDate.HasValue)
            {
                throw new ArgumentException(
                    "Employment start date is required for employed customers.",
                    nameof(Customer.EmploymentStartDate));
            }

            if ((isUnemployed || isRetired) &&
                !string.IsNullOrWhiteSpace(customer.EmployerName))
            {
                throw new ArgumentException(
                    "Employer name is not applicable to unemployed or retired customers.",
                    nameof(Customer.EmployerName));
            }

            if (isUnemployed && !string.IsNullOrWhiteSpace(customer.Occupation))
            {
                throw new ArgumentException(
                    "Occupation is not applicable to unemployed customers.",
                    nameof(Customer.Occupation));
            }

            if ((isUnemployed || isRetired) && customer.EmploymentStartDate.HasValue)
            {
                throw new ArgumentException(
                    "Employment start date is not applicable to unemployed or retired customers.",
                    nameof(Customer.EmploymentStartDate));
            }

            if (customer.EmploymentStartDate.HasValue &&
                customer.EmploymentStartDate.Value.Date > DateTime.Today)
            {
                throw new ArgumentException(
                    "Employment start date cannot be in the future.",
                    nameof(Customer.EmploymentStartDate));
            }
        }

        private static void ValidateOptionalLength(
            string value,
            int maxLength,
            string fieldName,
            string parameterName)
        {
            if (!string.IsNullOrEmpty(value))
            {
                ValidateLength(value, maxLength, fieldName, parameterName);
            }
        }

        private static void ValidateLength(
            string value,
            int maxLength,
            string fieldName,
            string parameterName)
        {
            if (value != null && value.Length > maxLength)
            {
                throw new ArgumentException(
                    $"{fieldName} cannot exceed {maxLength} characters.",
                    parameterName);
            }
        }

        private static void ValidateMonthlyIncome(decimal? monthlyIncome)
        {
            if (monthlyIncome.HasValue && monthlyIncome.Value < 0)
            {
                throw new ArgumentException(
                    "Monthly income cannot be negative.",
                    nameof(Customer.MonthlyIncome));
            }

            if (!monthlyIncome.HasValue)
            {
                return;
            }

            int decimalScale = (decimal.GetBits(monthlyIncome.Value)[3] >> 16) & 0xFF;
            if (decimalScale > 2)
            {
                throw new ArgumentException(
                    "Monthly income cannot have more than two decimal places.",
                    nameof(Customer.MonthlyIncome));
            }

            if (monthlyIncome.Value > MaximumMonthlyIncome)
            {
                throw new ArgumentException(
                    "Monthly income cannot exceed ₱10,000,000.00.",
                    nameof(Customer.MonthlyIncome));
            }

            if (monthlyIncome.Value > 0m &&
                monthlyIncome.Value < MinimumPositiveMonthlyIncome)
            {
                throw new ArgumentException(
                    "A positive monthly income must be at least ₱1,000.00.",
                    nameof(Customer.MonthlyIncome));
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

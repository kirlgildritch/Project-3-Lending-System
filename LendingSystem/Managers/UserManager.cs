using System;
using System.Collections.Generic;
using LendingSystem.Interfaces;
using LendingSystem.Models;

namespace LendingSystem.Managers
{
    public class UserManager
    {
        private readonly IUserRepository _repository;

        public UserManager(IUserRepository repository)
        {
            _repository = repository ??
                throw new ArgumentNullException(nameof(repository));
        }

        public User GetById(int userId)
        {
            if (userId <= 0)
                throw new ArgumentException("Invalid user ID.");

            return _repository.GetById(userId);
        }

        public User GetByUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username is required.");

            return _repository.GetByUsername(username.Trim());
        }

        public List<User> GetAll()
        {
            return _repository.GetAll();
        }

        public int Add(User user)
        {
            ValidateUser(user, true);

            if (GetByUsername(user.Username) != null)
                throw new InvalidOperationException("Username already exists.");

            return _repository.Add(user);
        }

        public bool Update(User user)
        {
            ValidateUser(user, false);

            User existingUser = GetByUsername(user.Username);

            if (existingUser != null &&
                existingUser.UserId != user.UserId)
            {
                throw new InvalidOperationException("Username already exists.");
            }

            return _repository.Update(user);
        }

        public bool UpdateLastLogin(int userId)
        {
            if (userId <= 0)
                throw new ArgumentException("Invalid user ID.");

            return _repository.UpdateLastLogin(userId);
        }

        private void ValidateUser(User user, bool isNew)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            if (!isNew && user.UserId <= 0)
                throw new ArgumentException("Invalid user ID.");

            if (string.IsNullOrWhiteSpace(user.FullName))
                throw new ArgumentException("Full name is required.");

            if (user.FullName.Length > 150)
                throw new ArgumentException("Full name cannot exceed 150 characters.");

            if (string.IsNullOrWhiteSpace(user.Username))
                throw new ArgumentException("Username is required.");

            if (user.Username.Length > 50)
                throw new ArgumentException("Username cannot exceed 50 characters.");

            if (string.IsNullOrWhiteSpace(user.PasswordHash))
                throw new ArgumentException("Password hash is required.");

            if (user.PasswordHash.Length > 255)
                throw new ArgumentException("Password hash cannot exceed 255 characters.");

            string[] allowedRoles =
            {
                "Admin",
                "Loan Officer",
                "Cashier/Teller",
                "Borrower"
            };

            if (Array.IndexOf(allowedRoles, user.Role) < 0)
                throw new ArgumentException("Invalid user role.");

            if (user.MaxApprovalAmount < 0)
                throw new ArgumentException("Approval amount cannot be negative.");

            if ((user.Role == "Cashier/Teller" ||
                 user.Role == "Borrower") &&
                user.MaxApprovalAmount > 0)
            {
                throw new ArgumentException(
                    "Cashiers and borrowers cannot have approval authority.");
            }
        }
        public List<User> GetActiveApprovers()
        {
            return _repository.GetActiveApprovers();
        }
        public User GetActiveApproverById(int userId)
{
    if (userId <= 0)
        throw new ArgumentException("Invalid user ID.");

    User user = _repository.GetById(userId);

    if (user == null)
        throw new ArgumentException("User not found.");

    if (!user.IsActive)
        throw new InvalidOperationException(
            "Inactive users cannot approve loan applications.");

    if (user.Role != "Loan Officer" && user.Role != "Admin")
        throw new InvalidOperationException(
            "This user does not have loan approval authority.");

    return user;
}
public bool HasApprovalAuthority(int userId, decimal amount)
{
    if (amount <= 0)
        throw new ArgumentException("Loan amount must be greater than zero.");

    User user = GetActiveApproverById(userId);

    if (user.Role == "Admin")
        return true;

    return user.MaxApprovalAmount >= amount;
}
    }
}
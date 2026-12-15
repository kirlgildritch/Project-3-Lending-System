using LendingSystem.Interfaces;
using LendingSystem.Models;
using LendingSystem.Security;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
namespace LendingSystem.Managers
{
    public class UserManager
    {
        public static ReadOnlyCollection<string> AllowedRoles { get; } =
            Array.AsReadOnly(new[] { "Admin", "Loan Officer", "Cashier/Teller", "Borrower" });

        private readonly IUserRepository _repository;
        private readonly PasswordHasher _passwordHasher;

        public UserManager(IUserRepository repository)
        {
            _repository = repository ??
                throw new ArgumentNullException(nameof(repository));

            _passwordHasher = new PasswordHasher();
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

        public User Authenticate(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrEmpty(password))
            {
                return null;
            }

            User user = _repository.GetByUsername(username.Trim());

            if (user == null || !user.IsActive ||
                !_passwordHasher.VerifyPassword(password, user.PasswordHash))
            {
                _repository.RecordFailedLogin();
                return null;
            }

            if (!_repository.UpdateLastLogin(user.UserId))
                return null;

            user.PasswordHash = null;

            return user;
        }


        public void RecordSignOut(int userId)
        {
            _repository.RecordSignOut(userId);
        }

        public bool ChangePassword(
            int userId,
            string currentPassword,
            string newPassword)
        {
            if (userId <= 0)
                throw new ArgumentException("Invalid user ID.");

            if (string.IsNullOrEmpty(currentPassword))
                throw new ArgumentException("Current password is required.");

            if (string.IsNullOrEmpty(newPassword))
                throw new ArgumentException("New password is required.");

            User user = _repository.GetById(userId);

            if (user == null)
                throw new InvalidOperationException("User not found.");

            if (!user.IsActive)
                throw new InvalidOperationException("Inactive users cannot change passwords.");

            if (!_passwordHasher.VerifyPassword(
                currentPassword, user.PasswordHash))
            {
                throw new InvalidOperationException("Current password is incorrect.");
            }

            if (currentPassword == newPassword)
                throw new ArgumentException(
                    "New password must be different from the current password.");

            user.PasswordHash = _passwordHasher.HashPassword(newPassword);

            ValidateUser(user, false);

            return _repository.UpdatePassword(userId, user.PasswordHash, userId);
        }



        public List<User> GetAll()
        {
            return _repository.GetAll();
        }


        public int Add(User user, string password, int requestingUserId)
        {
            if (requestingUserId <= 0)
                throw new ArgumentException("Invalid administrator ID.");

            User requestingUser = _repository.GetById(requestingUserId);

            if (requestingUser == null ||
                !requestingUser.IsActive ||
                requestingUser.Role != "Admin")
            {
                throw new UnauthorizedAccessException(
                    "Only active administrators can create user accounts.");
            }

            if (user == null)
                throw new ArgumentNullException(nameof(user));

            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password is required.");

            user.PasswordHash = _passwordHasher.HashPassword(password);

            ValidateUser(user, true);

            if (GetByUsername(user.Username) != null)
                throw new InvalidOperationException("Username already exists.");

            return _repository.Add(user);
        }

        public int CreateInitialAdmin(User user, string password)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            if (GetAll().Count > 0)
                throw new InvalidOperationException(
                    "Initial administrator has already been created.");

            if (user.Role != "Admin")
                throw new ArgumentException(
                    "The initial account must have the Admin role.");

            if (user.MaxApprovalAmount != 0)
                throw new ArgumentException(
                    "The initial administrator must start with zero approval authority.");

            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password is required.");

            user.PasswordHash = _passwordHasher.HashPassword(password);

            ValidateUser(user, true);

            if (GetByUsername(user.Username) != null)
                throw new InvalidOperationException("Username already exists.");

            return _repository.CreateInitialAdmin(user);
        }




        public bool Update(User user, int requestingUserId)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            if (requestingUserId <= 0)
                throw new ArgumentException("Invalid administrator ID.");

            if (user.UserId <= 0)
                throw new ArgumentException("Invalid user ID.");

            User existingUser = _repository.GetById(user.UserId);

            if (existingUser == null)
                throw new InvalidOperationException("User not found.");

            User requestingUser = _repository.GetById(requestingUserId);

            if (requestingUser == null ||
                !requestingUser.IsActive ||
                requestingUser.Role != "Admin")
            {
                throw new UnauthorizedAccessException(
                    "Only active administrators can update user accounts.");
            }

            User usernameUser = GetByUsername(user.Username);

            if (requestingUserId == user.UserId &&
                existingUser.Role == "Admin" &&
                existingUser.IsActive &&
                !user.IsActive)
            {
                throw new InvalidOperationException(
                    "You cannot deactivate your own administrator account.");
            }

            if (usernameUser != null &&
                usernameUser.UserId != user.UserId)
            {
                throw new InvalidOperationException("Username already exists.");
            }

            // Preserve the existing password hash.
            user.PasswordHash = existingUser.PasswordHash;

            ValidateUser(user, false);

            if (existingUser.Role == "Admin" &&
                existingUser.IsActive &&
                (user.Role != "Admin" || !user.IsActive))
            {
                List<User> allUsers = _repository.GetAll();

                int activeAdminCount = allUsers.FindAll(
                    u => u.Role == "Admin" && u.IsActive
                ).Count;

                if (activeAdminCount <= 1)
                {
                    throw new InvalidOperationException(
                        "The last active administrator cannot be deactivated or have their role changed.");
                }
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

            user.FirstName = CustomerManager.NormalizeWhitespace(user.FirstName);
            user.MiddleName = CustomerManager.NormalizeWhitespace(user.MiddleName);
            user.LastName = CustomerManager.NormalizeWhitespace(user.LastName);

            if (string.IsNullOrWhiteSpace(user.FirstName) ||
                string.IsNullOrWhiteSpace(user.LastName))
                throw new ArgumentException("First name and last name are required.");

            if (user.FirstName.Length > 75 || (user.MiddleName != null && user.MiddleName.Length > 75) || user.LastName.Length > 75 ||
                user.FullName.Length > 150)
                throw new ArgumentException("Each name field must be 75 characters or fewer and the combined name cannot exceed 150 characters.");

            if (string.IsNullOrWhiteSpace(user.Username))
                throw new ArgumentException("Username is required.");

            if (user.Username.Length > 50)
                throw new ArgumentException("Username cannot exceed 50 characters.");

            if (string.IsNullOrWhiteSpace(user.PasswordHash))
                throw new ArgumentException("Password hash is required.");

            if (user.PasswordHash.Length > 255)
                throw new ArgumentException("Password hash cannot exceed 255 characters.");

            if (string.IsNullOrWhiteSpace(user.Role))
                throw new ArgumentException("User role is required.");

            if (user.Role.Length > 30)
                throw new ArgumentException("User role cannot exceed 30 characters.");

            if (!AllowedRoles.Contains(user.Role))
                throw new ArgumentException("Invalid user role.");

            if (user.MaxApprovalAmount < 0)
                throw new ArgumentException("Approval amount cannot be negative.");

            if ((user.Role == "Admin" ||
      user.Role == "Cashier/Teller" ||
      user.Role == "Borrower") &&
     user.MaxApprovalAmount > 0)
            {
                throw new ArgumentException(
                    "Only Loan Officers can have a maximum approval amount greater than zero.");
            }
        }
        public List<User> GetActiveApprovers()
        {
            return _repository.GetActiveApprovers();
        }
        public bool HasHigherAuthorityApprover(
    decimal requestedAmount,
    decimal currentAuthority)
        {
            if (requestedAmount <= 0)
                throw new ArgumentException("Requested amount must be greater than zero.");

            List<User> approvers = GetActiveApprovers();

            foreach (User approver in approvers)
            {
                if (approver.Role == "Admin" ||
                    (approver.Role == "Loan Officer" &&
                     approver.MaxApprovalAmount > currentAuthority &&
                     approver.MaxApprovalAmount >= requestedAmount))
                {
                    return true;
                }
            }

            return false;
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
        public int GetApprovalLevel(int userId)
        {
            User user = GetActiveApproverById(userId);

            List<User> approvers = GetActiveApprovers();

            List<decimal> authorityLevels = new List<decimal>();

            foreach (User approver in approvers)
            {
                if (approver.Role == "Loan Officer" &&
                    approver.MaxApprovalAmount > 0 &&
                    !authorityLevels.Contains(approver.MaxApprovalAmount))
                {
                    authorityLevels.Add(approver.MaxApprovalAmount);
                }
            }

            authorityLevels.Sort();

            if (user.Role == "Admin")
                return authorityLevels.Count + 1;

            if (user.MaxApprovalAmount <= 0)
                throw new InvalidOperationException(
                    "This Loan Officer has no approval authority assigned.");

            int approvalLevel =
                authorityLevels.IndexOf(user.MaxApprovalAmount) + 1;

            if (approvalLevel <= 0)
                throw new InvalidOperationException(
                    "Unable to determine the approver's approval level.");

            return approvalLevel;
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

        public bool ResetPasswordByAdmin(
    int adminUserId,
    int targetUserId,
    string newPassword)
        {
            if (adminUserId <= 0)
                throw new ArgumentException("Invalid administrator ID.");

            if (targetUserId <= 0)
                throw new ArgumentException("Invalid target user ID.");

            if (string.IsNullOrWhiteSpace(newPassword))
                throw new ArgumentException("New password is required.");

            User admin = _repository.GetById(adminUserId);

            if (admin == null ||
                !admin.IsActive ||
                admin.Role != "Admin")
            {
                throw new UnauthorizedAccessException(
                    "Only active administrators can reset passwords.");
            }

            User targetUser = _repository.GetById(targetUserId);

            if (targetUser == null)
                throw new InvalidOperationException("User not found.");

            targetUser.PasswordHash =
                _passwordHasher.HashPassword(newPassword);

            ValidateUser(targetUser, false);

            return _repository.UpdatePassword(targetUserId, targetUser.PasswordHash, adminUserId);
        }
    }
}

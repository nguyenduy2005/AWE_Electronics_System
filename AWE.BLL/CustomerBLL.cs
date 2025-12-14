using System.Data;
using System.Text.RegularExpressions;
using AWE.DAL;

namespace AWE.BLL
{
    /// <summary>
    /// Business Logic Layer for Customer management (B2C).
    /// Handles customer registration, authentication, and profile management.
    /// </summary>
    public class CustomerBLL
    {
        private readonly CustomerDAL _dal = new CustomerDAL();

        /// <summary>
        /// Registers a new customer with validation.
        /// FR-01: Customer Registration
        /// </summary>
        public (bool Success, string Message) RegisterCustomer(string email, string password, string confirmPassword, string fullName, string? phone = null, string? address = null)
        {
            // Validate email
            if (string.IsNullOrWhiteSpace(email))
                return (false, "Email is required.");
            
            if (!IsValidEmail(email))
                return (false, "Invalid email format.");

            // Validate password
            if (string.IsNullOrEmpty(password))
                return (false, "Password is required.");

            if (password.Length < 6)
                return (false, "Password must be at least 6 characters.");

            if (password != confirmPassword)
                return (false, "Passwords do not match.");

            // Validate name
            if (string.IsNullOrWhiteSpace(fullName))
                return (false, "Full name is required.");

            // Register
            bool success = _dal.RegisterCustomer(email, password, fullName, phone, address);
            
            if (success)
                return (true, "Registration successful! Please login.");
            else
                return (false, "Email already exists. Please use another email.");
        }

        /// <summary>
        /// Authenticates a customer.
        /// FR-01: Customer Login
        /// </summary>
        public (bool Success, string Message) Login(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email))
                return (false, "Email is required.");

            if (string.IsNullOrEmpty(password))
                return (false, "Password is required.");

            bool authenticated = _dal.AuthenticateCustomer(email, password);
            
            if (authenticated)
                return (true, "Login successful!");
            else
                return (false, "Invalid email or password.");
        }

        /// <summary>
        /// Gets customer by email.
        /// </summary>
        public DataRow? GetCustomerByEmail(string email) => _dal.GetCustomerByEmail(email);

        /// <summary>
        /// Gets customer by ID.
        /// </summary>
        public DataRow? GetCustomerById(int customerId) => _dal.GetCustomerById(customerId);

        /// <summary>
        /// Updates customer profile.
        /// </summary>
        public (bool Success, string Message) UpdateProfile(int customerId, string fullName, string? phone, string? address)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                return (false, "Full name is required.");

            bool success = _dal.UpdateCustomerProfile(customerId, fullName, phone, address);
            
            if (success)
                return (true, "Profile updated successfully!");
            else
                return (false, "Failed to update profile.");
        }

        /// <summary>
        /// Validates email format.
        /// </summary>
        public bool IsValidEmail(string? email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                // Basic email regex
                var regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase);
                return regex.IsMatch(email);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Validates password strength.
        /// </summary>
        public bool IsValidPassword(string? password)
        {
            return !string.IsNullOrEmpty(password) && password.Length >= 6;
        }
    }
}

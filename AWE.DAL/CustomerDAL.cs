using System;
using System.Data;
using System.Security.Cryptography;
using Microsoft.Data.SqlClient;

namespace AWE.DAL
{
    /// <summary>
    /// Data Access Layer for Customer management (B2C).
    /// Handles customer registration, authentication, and profile management.
    /// </summary>
    public class CustomerDAL
    {
        private const int SaltSize = 16;
        private const int KeySize = 32;
        private const int Iterations = 100_000;

        /// <summary>
        /// Registers a new customer account.
        /// </summary>
        public bool RegisterCustomer(string email, string password, string fullName, string? phone = null, string? address = null)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(password) || string.IsNullOrWhiteSpace(fullName))
                return false;

            byte[] salt = GenerateSalt(SaltSize);
            byte[] hash = HashPassword(password, salt, Iterations, KeySize);

            const string sql = @"INSERT INTO Customers (Email, PasswordHash, PasswordSalt, FullName, Phone, Address, CreatedAt, IsActive)
                                VALUES (@email, @hash, @salt, @name, @phone, @addr, @created, 1)";

            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@email", SqlDbType.NVarChar, 200).Value = email.ToLower().Trim();
                cmd.Parameters.Add("@hash", SqlDbType.VarBinary, -1).Value = hash;
                cmd.Parameters.Add("@salt", SqlDbType.VarBinary, -1).Value = salt;
                cmd.Parameters.Add("@name", SqlDbType.NVarChar, 200).Value = fullName;
                cmd.Parameters.Add("@phone", SqlDbType.NVarChar, 50).Value = string.IsNullOrEmpty(phone) ? (object)DBNull.Value : phone;
                cmd.Parameters.Add("@addr", SqlDbType.NVarChar, 500).Value = string.IsNullOrEmpty(address) ? (object)DBNull.Value : address;
                cmd.Parameters.Add("@created", SqlDbType.DateTime).Value = DateTime.Now;

                conn.Open();
                try
                {
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch (SqlException ex) when (ex.Number == 2627)
                {
                    // Email already exists
                    return false;
                }
            }
        }

        /// <summary>
        /// Authenticates a customer by email and password.
        /// </summary>
        public bool AuthenticateCustomer(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(password))
                return false;

            const string sql = "SELECT PasswordHash, PasswordSalt, IsActive FROM Customers WHERE Email = @email";

            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@email", SqlDbType.NVarChar, 200).Value = email.ToLower().Trim();

                conn.Open();
                using (var reader = cmd.ExecuteReader(CommandBehavior.SingleRow))
                {
                    if (!reader.Read())
                        return false;

                    bool isActive = reader["IsActive"] != DBNull.Value && Convert.ToBoolean(reader["IsActive"]);
                    if (!isActive)
                        return false;

                    byte[] storedHash = reader["PasswordHash"] as byte[] ?? Array.Empty<byte>();
                    byte[] storedSalt = reader["PasswordSalt"] as byte[] ?? Array.Empty<byte>();

                    if (storedHash.Length == 0 || storedSalt.Length == 0)
                        return false;

                    byte[] computed = HashPassword(password, storedSalt, Iterations, storedHash.Length);
                    return CryptographicOperations.FixedTimeEquals(computed, storedHash);
                }
            }
        }

        /// <summary>
        /// Gets customer by email.
        /// </summary>
        public DataRow GetCustomerByEmail(string email)
        {
            const string sql = "SELECT Id, Email, FullName, Phone, Address, CreatedAt FROM Customers WHERE Email = @email AND IsActive = 1";
            var dt = new DataTable();
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            using (var da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@email", SqlDbType.NVarChar, 200).Value = email.ToLower().Trim();
                conn.Open();
                da.Fill(dt);
            }
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        /// <summary>
        /// Gets customer by ID.
        /// </summary>
        public DataRow GetCustomerById(int customerId)
        {
            const string sql = "SELECT Id, Email, FullName, Phone, Address, CreatedAt FROM Customers WHERE Id = @id AND IsActive = 1";
            var dt = new DataTable();
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            using (var da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@id", customerId);
                conn.Open();
                da.Fill(dt);
            }
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        /// <summary>
        /// Updates customer profile.
        /// </summary>
        public bool UpdateCustomerProfile(int customerId, string fullName, string phone, string address)
        {
            const string sql = "UPDATE Customers SET FullName = @name, Phone = @phone, Address = @addr WHERE Id = @id";
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@name", fullName);
                cmd.Parameters.AddWithValue("@phone", string.IsNullOrEmpty(phone) ? (object)DBNull.Value : phone);
                cmd.Parameters.AddWithValue("@addr", string.IsNullOrEmpty(address) ? (object)DBNull.Value : address);
                cmd.Parameters.AddWithValue("@id", customerId);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private static byte[] GenerateSalt(int size)
        {
            byte[] salt = new byte[size];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }
            return salt;
        }

        private static byte[] HashPassword(string password, byte[] salt, int iterations, int keySize)
        {
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256))
            {
                return pbkdf2.GetBytes(keySize);
            }
        }
    }
}

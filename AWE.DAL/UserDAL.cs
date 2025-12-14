using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Security.Cryptography;

namespace AWE.DAL
{
    public class UserDAL
    {
        private const int SaltSize = 16; // 128 bit
        private const int KeySize = 32;  // 256 bit
        private const int Iterations = 100_000; // PBKDF2 iterations

        // Create a new user with a salted PBKDF2 password hash
        public bool CreateUser(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
                return false;

            byte[] salt = GenerateSalt(SaltSize);
            byte[] hash = HashPassword(password, salt, Iterations, KeySize);

            const string sql = @"INSERT INTO Users (Username, PasswordHash, PasswordSalt)
VALUES (@user, @hash, @salt)";

            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@user", SqlDbType.NVarChar, 100).Value = username;
                cmd.Parameters.Add("@hash", SqlDbType.VarBinary, -1).Value = hash;
                cmd.Parameters.Add("@salt", SqlDbType.VarBinary, -1).Value = salt;

                conn.Open();
                try
                {
                    int rows = cmd.ExecuteNonQuery();
                    return rows > 0;
                }
                catch (SqlException ex) when (ex.Number == 2627) // unique constraint violation
                {
                    // Username already exists
                    return false;
                }
            }
        }

        // Update an existing user's password (replace salt+hash)
        public bool UpdatePassword(string username, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(newPassword))
                return false;

            byte[] salt = GenerateSalt(SaltSize);
            byte[] hash = HashPassword(newPassword, salt, Iterations, KeySize);

            const string sql = "UPDATE Users SET PasswordHash = @hash, PasswordSalt = @salt WHERE Username = @user";

            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@hash", SqlDbType.VarBinary, -1).Value = hash;
                cmd.Parameters.Add("@salt", SqlDbType.VarBinary, -1).Value = salt;
                cmd.Parameters.Add("@user", SqlDbType.NVarChar, 100).Value = username;

                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                return rows > 0;
            }
        }

        // Authenticate user by verifying the stored salted hash
        public bool AuthenticateUser(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
                return false;

            const string sql = "SELECT PasswordHash, PasswordSalt FROM Users WHERE Username = @user";

            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@user", SqlDbType.NVarChar, 100).Value = username;

                conn.Open();
                using (var reader = cmd.ExecuteReader(CommandBehavior.SingleRow))
                {
                    if (!reader.Read())
                    {
                        return false; // user not found
                    }

                    byte[] storedHash = reader[0] as byte[] ?? Array.Empty<byte>();
                    byte[] storedSalt = reader[1] as byte[] ?? Array.Empty<byte>();

                    if (storedHash.Length == 0 || storedSalt.Length == 0)
                        return false;

                    byte[] computed = HashPassword(password, storedSalt, Iterations, storedHash.Length);

                    // Use constant-time comparison
                    return CryptographicOperations.FixedTimeEquals(computed, storedHash);
                }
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
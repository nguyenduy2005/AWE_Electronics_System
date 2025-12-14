using System;
using Microsoft.Data.SqlClient;

namespace AWE.DAL
{
    /// <summary>
    /// Manages database connections for the application.
    /// Supports configuration from environment variables or fallback to LocalDB.
    /// </summary>
    public static class DBConnection
    {
        private static string? _connectionString;
        private static readonly object _lock = new object();

        /// <summary>
        /// Gets or sets the connection string. Can be set from Program.cs during startup.
        /// </summary>
        public static string ConnectionString
        {
            get
            {
                if (_connectionString == null)
                {
                    lock (_lock)
                    {
                        _connectionString ??= GetDefaultConnectionString();
                    }
                }
                return _connectionString;
            }
            set
            {
                lock (_lock)
                {
                    _connectionString = value;
                }
            }
        }

        /// <summary>
        /// Returns a new SqlConnection using the configured connection string.
        /// </summary>
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        /// <summary>
        /// Gets the default connection string from environment or fallback.
        /// </summary>
        private static string GetDefaultConnectionString()
        {
            // Try environment variable first
            string? conn = Environment.GetEnvironmentVariable("AWE_DB_CONNECTION");
            
            if (!string.IsNullOrWhiteSpace(conn))
            {
                return conn;
            }

            // Fallback to LocalDB
            return "Server=(localdb)\\MSSQLLocalDB;Database=AWE_Electronics_DB;Trusted_Connection=True;TrustServerCertificate=True;";
        }

        /// <summary>
        /// Tests the database connection.
        /// </summary>
        public static bool TestConnection()
        {
            try
            {
                using var conn = GetConnection();
                conn.Open();
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Sets the connection string from a configuration value.
        /// </summary>
        public static void SetConnectionString(string? connectionString)
        {
            if (!string.IsNullOrWhiteSpace(connectionString))
            {
                ConnectionString = connectionString;
            }
        }
    }
}

using System;
using System.IO;
using System.Reflection;
using Microsoft.Data.SqlClient;
using AWE.DAL;
using AWE.BLL;

class Program
{
    static int Main(string[] args)
    {
        try
        {
            Console.WriteLine("Running setup...");

            // Check for password update argument
            string setPassword = null;
            for (int i = 0; i < args.Length; i++)
            {
                if ((args[i] == "--set-password" || args[i] == "--update-admin-password") && i + 1 < args.Length)
                {
                    setPassword = args[i + 1];
                    break;
                }
            }

            // Determine connection string (from env or DBConnection fallback)
            string conn = Environment.GetEnvironmentVariable("AWE_DB_CONNECTION");
            if (string.IsNullOrWhiteSpace(conn))
            {
                // Use same fallback as DBConnection
                conn = "Server=(localdb)\\MSSQLLocalDB;Database=AWE_Electronics_DB;Trusted_Connection=True;";
            }

            // Ensure database exists
            EnsureDatabaseExists(conn);

            // Locate repo root by walking parent directories from assembly location
            var baseDir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? Directory.GetCurrentDirectory();
            string repoRoot = FindRepoRoot(baseDir);
            if (repoRoot == null)
            {
                Console.WriteLine("Repository root (containing AWE.DAL) not found starting from: " + baseDir);
            }
            else
            {
                var scriptsDir = Path.Combine(repoRoot, "AWE.DAL", "Scripts");

                if (!Directory.Exists(scriptsDir))
                {
                    Console.WriteLine("Scripts folder not found: " + scriptsDir);
                }
                else
                {
                    foreach (var file in Directory.GetFiles(scriptsDir, "*.sql"))
                    {
                        Console.WriteLine("Executing: " + Path.GetFileName(file));
                        var sql = File.ReadAllText(file);
                        try
                        {
                            ExecuteSqlOnTargetDb(sql, conn);
                            Console.WriteLine("Executed successfully.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Failed: " + ex.Message);
                        }
                    }
                }
            }

            var userBll = new UserBLL();

            // If password update requested, perform it and exit
            if (!string.IsNullOrEmpty(setPassword))
            {
                bool updated = userBll.UpdateUserPassword("admin", setPassword);
                Console.WriteLine(updated ? "Admin password updated." : "Failed to update admin password.");
                return 0;
            }

            // Create test user via BLL (no-op if exists)
            bool created = userBll.CreateUser("admin", "123");
            Console.WriteLine(created ? "Admin user created." : "Admin user not created or already exists.");

            return 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Setup failed: " + ex.Message);
            return 1;
        }
    }

    static string FindRepoRoot(string start)
    {
        var dir = new DirectoryInfo(start);
        while (dir != null)
        {
            var candidate = Path.Combine(dir.FullName, "AWE.DAL");
            if (Directory.Exists(candidate)) return dir.FullName;
            dir = dir.Parent;
        }
        return null;
    }

    static void EnsureDatabaseExists(string targetConnection)
    {
        try
        {
            var builder = new SqlConnectionStringBuilder(targetConnection);
            string targetDb = builder.InitialCatalog;
            if (string.IsNullOrWhiteSpace(targetDb)) targetDb = "AWE_Electronics_DB";

            // Connect to master
            builder.InitialCatalog = "master";
            using (var conn = new SqlConnection(builder.ConnectionString))
            using (var cmd = conn.CreateCommand())
            {
                conn.Open();
                cmd.CommandText = $"IF DB_ID(N'{targetDb}') IS NULL CREATE DATABASE [{targetDb}];";
                cmd.ExecuteNonQuery();
            }
            Console.WriteLine($"Database '{targetDb}' ensured.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("EnsureDatabaseExists failed: " + ex.Message);
            throw;
        }
    }

    static void ExecuteSqlOnTargetDb(string sql, string targetConnection)
    {
        using (var conn = new SqlConnection(targetConnection))
        using (var cmd = conn.CreateCommand())
        {
            conn.Open();
            cmd.CommandText = sql;
            cmd.ExecuteNonQuery();
        }
    }
}

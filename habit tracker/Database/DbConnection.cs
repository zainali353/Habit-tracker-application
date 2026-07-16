using System;
using Microsoft.Data.SqlClient;

namespace habit_tracker.Database
{
    public static class DbConnection
    {
        // Change ZAINS-PC to your SQL Server name if different
        private const string MasterConnectionString =
            "Server=ZAINS-PC;Database=master;Integrated Security=True;TrustServerCertificate=True;";

        private const string DbConnectionString =
            "Server=ZAINS-PC;Database=HabitTrackerDB;Integrated Security=True;TrustServerCertificate=True;";

        public static string ConnectionString => DbConnectionString;

        public static void InitializeDatabase()
        {
            try
            {
                // Create Database if it doesn't exist
                using (SqlConnection masterConn = new SqlConnection(MasterConnectionString))
                {
                    masterConn.Open();

                    string query =
                    @"IF DB_ID('HabitTrackerDB') IS NULL
                      CREATE DATABASE HabitTrackerDB";

                    SqlCommand cmd = new SqlCommand(query, masterConn);
                    cmd.ExecuteNonQuery();
                }

                // Create Habits table if it doesn't exist
                using (SqlConnection dbConn = new SqlConnection(DbConnectionString))
                {
                    dbConn.Open();

                    string query =
                    @"IF OBJECT_ID('Habits','U') IS NULL
                    CREATE TABLE Habits
                    (
                        HabitID INT IDENTITY(1,1) PRIMARY KEY,
                        HabitName NVARCHAR(100) NOT NULL,
                        Category NVARCHAR(50) NOT NULL,
                        Priority NVARCHAR(20) NOT NULL,
                        DailyGoal NVARCHAR(100) NOT NULL,
                        ReminderTime TIME NOT NULL,
                        StartDate DATE NOT NULL,
                        Notes NVARCHAR(500),
                        Color NVARCHAR(20),
                        Status NVARCHAR(20),
                        Progress INT,
                        CreatedDate DATETIME DEFAULT GETDATE()
                    )";

                    SqlCommand cmd = new SqlCommand(query, dbConn);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(ex.Message);
            }
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(DbConnectionString);
        }
    }
}
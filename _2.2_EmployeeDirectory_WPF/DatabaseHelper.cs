using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Data.SQLite;

namespace _2._2_EmployeeDirectory_WPF
{
    internal class DatabaseHelper
    {
        // The connection string tells C# where the file is and how to talk to it
        private const string ConnectionString = "Data Source=employee_directory.db;Version=3;";

        public static void InitializeDatabase()
        {
            // Only create the file and table if they don't already exist
            if (!File.Exists("employee_directory.db"))
            {
                SQLiteConnection.CreateFile("employee_directory.db");

                // 'using' blocks automatically close the connection when the code finishes, preventing memory leaks
                using (var connection = new SQLiteConnection(ConnectionString))
                {
                    connection.Open();

                    // Raw SQL to create the table
                    string createTableQuery = @"
                        CREATE TABLE Employees (
                            Id TEXT PRIMARY KEY,
                            FirstName TEXT NOT NULL,
                            LastName TEXT NOT NULL,
                            Department TEXT,
                            Email TEXT
                        )";

                    using (var command = new SQLiteCommand(createTableQuery, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}

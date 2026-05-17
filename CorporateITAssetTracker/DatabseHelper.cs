using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorporateITAssetTracker
{
    internal class DatabaseHelper
    {
        // The connection string tells C# where the file is and how to talk to it
        public static readonly string ConnectionString = "Data Source=corporateItAssetDB.db;Version=3;";

        public static void InitializeDatabase()
        {
            // Only create the file and table if they don't already exist
            if (!File.Exists("corporateItAssetDB.db"))
            {
                SQLiteConnection.CreateFile("corporateItAssetDB.db");

                // 'using' blocks automatically close the connection when the code finishes, preventing memory leaks
                using (var connection = new SQLiteConnection(ConnectionString))
                {
                    connection.Open();

                    // Raw SQL to create the table
                    string createTableQuery = @"
                    CREATE TABLE IF NOT EXISTS Personnel (
                        Id TEXT PRIMARY KEY,
                        FullName TEXT NOT NULL,
                        Department TEXT,
                        Email TEXT
                    )";


                    using (var command = new SQLiteCommand(createTableQuery, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    string createTableQuery2 = @"
                    CREATE TABLE IF NOT EXISTS Assets (
                        Id TEXT PRIMARY KEY,
                        OwnerId TEXT NOT NULL,
                        Category TEXT,
                        AssetName TEXT,
                        SerialNumber TEXT,
                        IssueDate TEXT,
                        ExpirationDate TEXT
                    )";
                    using(var command = new SQLiteCommand(createTableQuery2, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }
            }
        }
        public static void AddPersonnel(Personnel person)
        {
            using(var  connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();

                string createPersonnelQuery = @"
                INSERT INTO Personnel (Id, FullName, Department, Email) VALUES (@id, @fullName, @department, @email)";
                using(var command = new SQLiteCommand(createPersonnelQuery, connection))
                {
                    command.Parameters.AddWithValue("@id", person.Id);
                    command.Parameters.AddWithValue("@fullName", person.FullName);
                    command.Parameters.AddWithValue("@department", person.Department);
                    command.Parameters.AddWithValue("@email", person.Email);

                    command.ExecuteNonQuery();
                }
            }
        }
        public static List<Personnel> GetAllPersonnel()
        {
            List<Personnel> personnelList = new List<Personnel>();
            using(var connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();

                string fetchPersonnelQuerry = @"
                SELECT * FROM Personnel";
                using(SQLiteCommand command = new SQLiteCommand(fetchPersonnelQuerry, connection))
                {
                    using (SQLiteDataReader reader = command.ExecuteReader())
                    {
                        while(reader.Read())
                        {
                            string id = reader["Id"].ToString();
                            string fullName = reader["FullName"].ToString();
                            string dept = reader["Department"].ToString();
                            string email = reader["Email"].ToString();
                            Personnel personnel = new Personnel(id, fullName, dept, email);
                            personnelList.Add(personnel);
                        }
                    }
                }
            }
            return personnelList;
        }
        public static List<Personnel> GetSomePersonnel(string searchParam)
        {
            List<Personnel> personnelList = new List<Personnel>();
            using (var connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();

                string fetchPersonnelQuerry = @"
                SELECT * FROM Personnel WHERE FullName LIKE @param OR Department LIKE @param";
                using (SQLiteCommand command = new SQLiteCommand(fetchPersonnelQuerry, connection))
                {
                    command.Parameters.AddWithValue("@param", "%" + searchParam + "%");
                    using (SQLiteDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string id = reader["Id"].ToString();
                            string fullName = reader["FullName"].ToString();
                            string dept = reader["Department"].ToString();
                            string email = reader["Email"].ToString();
                            Personnel personnel = new Personnel(id, fullName, dept, email);
                            personnelList.Add(personnel);
                        }
                    }
                }
            }
            return personnelList;
        }
        public static void AddAsset(Asset asset)
        {
            List<string> personnelIds = new List<string>();
            using(var connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();
                string getAllIds = @"
                SELECT Id FROM Personnel";
                using(SQLiteCommand command = new SQLiteCommand(getAllIds, connection))
                {
                    using(SQLiteDataReader reader = command.ExecuteReader())
                    {
                        while(reader.Read())
                        {
                            string id = reader["Id"].ToString();
                            personnelIds.Add(id);
                        }
                    }
                }

                if (personnelIds.Contains(asset.OwnerId))
                {
                    string createAsset = @"
                    INSERT INTO Assets (Id, OwnerId, Category, AssetName, SerialNumber, IssueDate, ExpirationDate) VALUES (@id, @owner, @category, @name, @number, @date, @expire)";

                    using(SQLiteCommand command = new SQLiteCommand(createAsset, connection))
                    {
                        command.Parameters.AddWithValue("@id", asset.Id);
                        command.Parameters.AddWithValue("@owner", asset.OwnerId);
                        command.Parameters.AddWithValue("@category", asset.Category);
                        command.Parameters.AddWithValue("@name", asset.AssetName);
                        command.Parameters.AddWithValue("@number", asset.SerialNumber);
                        command.Parameters.AddWithValue("@date", asset.IssueDate);
                        command.Parameters.AddWithValue("@expire", asset.ExpirationDate);

                        command.ExecuteNonQuery();
                    }
                }
                else
                {
                    throw new Exception("Owner Id not found!");
                }
            }

        }
        public static List<Asset> GetAssetsByOwner(string ownerId)
        {
            List<Asset> assetList = new List<Asset>();
            using (var connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();

                string fetchPersonnelQuerry = @"
                SELECT * FROM Assets WHERE OwnerId = @ownerId";
                using (SQLiteCommand command = new SQLiteCommand(fetchPersonnelQuerry, connection))
                {
                    command.Parameters.AddWithValue("@ownerId", ownerId);
                    using (SQLiteDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string id = reader["Id"].ToString();
                            string _ownerId = reader["OwnerId"].ToString();
                            string category = reader["Category"].ToString();
                            string assetName = reader["AssetName"].ToString();
                            string serialNumber = reader["SerialNumber"].ToString();
                            string issue = reader["IssueDate"].ToString();
                            string expiry = reader["ExpirationDate"].ToString();
                            Asset asset = new Asset(id, _ownerId, category, assetName, serialNumber, issue, expiry);
                            assetList.Add(asset);
                        }
                    }
                }
            }
            return assetList;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace _2._2_EmployeeDirectory_WPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DatabaseHelper.InitializeDatabase();
            LoadEmployees();
            
        }

        private void AddEmployeeButton_Click(object sender, RoutedEventArgs e)
        {
            string fName, LName, department, email = string.Empty;
            fName = FirstNameTextBox.Text;
            LName = LastNameTextBox.Text;
            department = DepartmentTextBox.Text;
            email = EmailTextBox.Text;
            Employee newEmployee = new Employee(fName, LName, department, email);
            FirstNameTextBox.Clear();
            LastNameTextBox.Clear();
            DepartmentTextBox.Clear();
            EmailTextBox.Clear();
            // 1. Establish the connection
            using (var connection = new SQLiteConnection("Data Source=employee_directory.db;Version=3;"))
            {
                connection.Open();

                // 2. Write the parameterized SQL query
                string insertQuery = @"
        INSERT INTO Employees (Id, FirstName, LastName, Department, Email) 
        VALUES (@id, @firstName, @lastName, @department, @email)";

                // 3. Prepare the command
                using (var command = new SQLiteCommand(insertQuery, connection))
                {
                    // 4. Bind the C# variables to the SQL parameters safely
                    command.Parameters.AddWithValue("@id", newEmployee.Id);
                    command.Parameters.AddWithValue("@firstName", newEmployee.FirstName);
                    // ... add the rest of the parameters ...
                    command.Parameters.AddWithValue("@lastName", newEmployee.LastName);
                    command.Parameters.AddWithValue("@department", newEmployee.Department);
                    command.Parameters.AddWithValue("@email", newEmployee.Email);
                    // 5. Execute the insert
                    command.ExecuteNonQuery();
                }
            }
            LoadEmployees();
        }
        private void LoadEmployees(string searchTerm = "")
        {
            List<Employee> employees = new List<Employee>();
            string searchQuery = "SELECT * FROM Employees WHERE FirstName LIKE @search OR LastName LIKE @search OR Department LIKE @search";
            using (var connection = new SQLiteConnection("Data Source=employee_directory.db;Version=3;"))
            {
                connection.Open();
                using (var command = new SQLiteCommand(searchQuery, connection))
                {
                    // The '%' symbols are SQL wildcards. It means "find this text anywhere in the name"
                    command.Parameters.AddWithValue("@search", "%" + searchTerm + "%");

                    using (SQLiteDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // reader["ColumnName"] grabs the data from the current row
                            string id = reader["Id"].ToString();
                            string fName = reader["FirstName"].ToString();
                            // ... grab the rest, create an Employee object, and add to your list
                            string lName = reader["LastName"].ToString();
                            string department = reader["Department"].ToString();
                            string email = reader["Email"].ToString();
                            Employee emp = new Employee(id, fName, lName, department, email);
                            employees.Add(emp);
                        }
                    }
                }
                EmployeeGrid.ItemsSource = null;
                EmployeeGrid.ItemsSource = employees;
            }
        }
        private void SearchBar_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadEmployees(SearchBar.Text);
        }
        private void TextValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex(@"[\d.]+");
            e.Handled = regex.IsMatch(e.Text);
        }
    }
}

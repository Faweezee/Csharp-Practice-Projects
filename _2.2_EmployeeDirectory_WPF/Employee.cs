using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2._2_EmployeeDirectory_WPF
{
    internal class Employee
    {
        public string Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Department { get; set; }
        public string Email { get; set; }

        // Constructor 1: For NEW employees being added from the UI
        public Employee(string firstName, string lastName, string department, string email)
        {
            Id = Guid.NewGuid().ToString().Substring(0, 4);
            FirstName = firstName;
            LastName = lastName;
            Department = department;
            Email = email;
        }

        // Constructor 2: For EXISTING employees loaded from the SQLite Database
        public Employee(string id, string firstName, string lastName, string department, string email)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            Department = department;
            Email = email;
        }
    }
}

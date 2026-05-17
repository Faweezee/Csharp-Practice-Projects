using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorporateITAssetTracker
{
    internal class Personnel
    {
        public string Id { get; set; }
        public string FullName { get; set; }
        public string Department { get; set; }
        public string Email { get; set; }

        public Personnel(string fullName, string department, string email)
        {
            Id = Guid.NewGuid().ToString().Substring(0,4);
            FullName = fullName;
            Department = department;
            Email = email;
        }
        public Personnel(string id, string fullName, string department, string email)
        {
            Id = id;
            FullName = fullName;
            Department = department;
            Email = email;
        }
    }
}

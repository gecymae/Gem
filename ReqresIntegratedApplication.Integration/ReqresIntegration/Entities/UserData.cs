using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReqresIntegratedApplication.Integration.ReqresIntegration.Entities
{
    public class UserData
    {
        public int Id { get; set; }
        public string? Email { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Avatar { get; set; }

        public UserData(int id, string email, string first_name, string last_name, string avatar)
        {
            Id = id;
            Email = email;
            FirstName = first_name;
            LastName = last_name;
            Avatar = avatar;
        }
    }
}


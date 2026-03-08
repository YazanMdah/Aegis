using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Aegis.Core.Models
{
    public class User
    {
        public int UserId { get; }
        public string Name { get; }
        public int ClearanceLevel { get; }
        public Role Role { get; } 

        public User(int userId, string name, int clearanceLevel, Role role)
        {
            if(name ==null) throw new ArgumentNullException(nameof(name));

            UserId = userId;
            Name = name;
            ClearanceLevel = clearanceLevel;
            Role = role;
        }

    }
}

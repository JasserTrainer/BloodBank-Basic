using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace BloodBank.Models
{
    public partial class User
    {
        public User()
        {
            Operation = new HashSet<Operation>();
            Posts = new HashSet<Posts>();
        }

        public int UserId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Password { get; set; }
        public string Ssn { get; set; }
        public int? RoleId { get; set; }

        public virtual Role Role { get; set; }
        public virtual ICollection<Operation> Operation { get; set; }
        public virtual ICollection<Posts> Posts { get; set; }
    }
}

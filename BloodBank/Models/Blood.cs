using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace BloodBank.Models
{
    public partial class Blood
    {
        public Blood()
        {
            Posts = new HashSet<Posts>();
        }

        public int BloodId { get; set; }
        public string Name { get; set; }
        public string Sign { get; set; }
        public int? Quantity { get; set; }

        public virtual ICollection<Posts> Posts { get; set; }
    }
}

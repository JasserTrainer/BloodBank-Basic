using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace BloodBank.Models
{
    public partial class Posts
    {
        public int PostId { get; set; }
        public string Note { get; set; }
        public int? RequiredQuantity { get; set; }
        public int? BloodId { get; set; }
        public int? UserId { get; set; }

        public virtual Blood Blood { get; set; }
        public virtual User User { get; set; }
    }
}

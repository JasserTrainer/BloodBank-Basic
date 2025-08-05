using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace BloodBank.Models
{
    public partial class Operation
    {
        public int OperationId { get; set; }
        public string Name { get; set; }
        public string Note { get; set; }
        public DateTime? Date { get; set; }
        public int? Type { get; set; }
        public bool? IsApproved { get; set; }
        public int? UserId { get; set; }
        public int? Quantity { get; set; }

        public virtual User User { get; set; }
    }
}

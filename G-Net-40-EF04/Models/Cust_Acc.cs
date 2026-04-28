using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_40_EF04.Models
{
    internal class Cust_Acc
    {
        public Customer? Customer { get; set; }
        public int custId { get; set; }
        public Account? account { get; set; }
        public int accID { get; set; }
        public string? OwnershipType { get; set; }
        public string? AccountStatus { get; set; }
        public DateTime? OwnershipStartData { get; set; }

    }
}

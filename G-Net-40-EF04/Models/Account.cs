using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_40_EF04.Models
{
    internal class Account
    {
        [Key]
        public int AccountNumber { get; set; }

        public decimal currentBalance { get; set; }
        public string? AccountType { get; set; }
        public DateTime OpeningDate { get; set; }
        public ICollection<Transaction> transaction { get; set; } = new HashSet<Transaction>();
        public Branch? branch { get; set; }
        public int BranchId { get; set; }
        public string? OwnerShipRole { get; set; }
        public ICollection<Cust_Acc> cust_Accs { get; set; }= new HashSet<Cust_Acc>();
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_40_EF04.Models
{
    internal class Customer
    {
        public int Id { get; set; }
        [Required]
        public string FullName { get; set; } = default!;
        public string? Address { get; set; }
        public DateTime DateOfBirth { get; set; }
        public int NationalId { get; set; }
        [Phone]
        public string? PhoneNumber { get; set; }
        [EmailAddress]
        public string? Email { get; set; }
        public string? CustomerType { get; set; }
        public ICollection<Cust_Acc> cust_Accs { get; set; } = new HashSet<Cust_Acc>();

    }
}

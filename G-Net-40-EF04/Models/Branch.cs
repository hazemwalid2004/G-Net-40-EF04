using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_40_EF04.Models
{
    internal class Branch
    {
        [Key]
        public int Code { get; set; }
        public string Name { get; set; } = default!;
        public string? Address { get; set; }
        [Phone]
        public string? PhoneNumber { get; set; }
        public Manager? manager { get; set; } 
        public ICollection<Account> accounts { get; set; }= new HashSet<Account>();
    }
}

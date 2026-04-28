using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_40_EF04.Models
{
    internal class Manager
    {
        public int Id { get; set; }
        public string FullName { get; set; } = default!;
        [EmailAddress]
        public string? Email { get; set; }
        [Phone]
        public string? PhoneNumber { get; set; }
        public DateTime HireDate { get; set; }
        public Branch? Branch { get; set; }
        public int BranchId { get; set; }
    }
}

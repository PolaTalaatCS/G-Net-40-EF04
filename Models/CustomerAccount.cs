using G_Net_40_EF04.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_40_EF04.Models
{
    public class CustomerAccount
    {
        public int CustomerId { get; set; }
        public int AccountNumber { get; set; }
        public DateTime OwnershipStartDate { get; set; }
        public OwnershipType OwnershipType { get; set; }
        public AccountStatus AccountStatus { get; set; }

        public Customer Customer { get; set; } = default!;
        public Account Account { get; set; } = default!;
    }
}

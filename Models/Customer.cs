using G_Net_40_EF04.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_40_EF04.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }=default!;
        public string Address { get; set; }=default!;
        public string Phonenumber { get; set; }=default!;
        public string Nationalid {  get; set; } = default!;
        public string Email { get; set; }=default!;
        public DateTime DateofBrith {  get; set; }
        public CustomerType customerType { get; set; }
        public ICollection<Account> AccountList { get; set; } = new List<Account>();
        public ICollection<CustomerAccount> CustomerAccounts { get; set; } = new List<CustomerAccount>();

 

    }
}

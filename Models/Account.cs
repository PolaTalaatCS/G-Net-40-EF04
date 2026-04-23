using G_Net_40_EF04.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_40_EF04.Models
{
    public class Account
    {
        [Key] public int AccountNumber { get; set; }
        
        public decimal Currentbalance { get; set; }
        public   AccountType accounttype {  get; set; }
        public DateTime Openingdate {  get; set; }
        public Branch Branch { get; set; } = default!;
        [ForeignKey(nameof(Branch))]
        public int Branchcode { get; set; }
        public ICollection<Transaction> Transactions { get; set; } = new HashSet<Transaction>();
        public ICollection<CustomerAccount> CustomerAccounts { get; set; } = new List<CustomerAccount>();

    }
}

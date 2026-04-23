using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using G_Net_40_EF04.Enums;

namespace G_Net_40_EF04.Models
{
   public class Transaction
    {
        [Key] public int TransactionNumber { get; set; }
        public DateTime TransactionDate { get; set; }
        public decimal TransactionAmount { get; set; }

        public TransactionType transactionType { get; set; } = default!;  
        public string Note { get; set; } = default!; 
        public  int AccountNumber { get; set; }
        public Account Account { get; set; } = default!;
    }
}

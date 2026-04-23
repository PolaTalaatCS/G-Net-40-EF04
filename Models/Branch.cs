using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace G_Net_40_EF04.Models
{
   public class Branch
    {
        [Key] public int Code { get; set; }
        public string Name { get; set; }=default!;
        public string Address { get; set; } = default!;
        public string Phonenumber { get; set; } = default!;
       
        public int ManagerID { get; set; }
        public Manager Manager { get; set; } = default!;
        public ICollection<Account> Accounts { get; set; } = new HashSet<Account>();
        

    }
}

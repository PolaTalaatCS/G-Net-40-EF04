using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_40_EF04.Models
{
    public class Manager
    {
        public int Id { get; set; }
        public string FullName { get; set; } = default!;
        public  string email { get; set; } = default!;
        public  string phonenumber { get; set; } = default!;
        public DateTime Hiredate { get; set; }
        
        public Branch branch { get; set; } = default!;

    }
}

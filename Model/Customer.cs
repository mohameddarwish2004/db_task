using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace db_task.Model
{
    internal class Customer
    {
        public int CustomerId { get; set; }

        public int CreditCardNumber { get; set; }
        [Required]
        [MaxLength(80)]
        [Unicode(false)]
        public string Email { get; set; }
        [Required]
        [MaxLength(100)]
        [Unicode(true)]
        public string Name { get; set; }
        public List<Store> Stores { get; set; }

    }
}

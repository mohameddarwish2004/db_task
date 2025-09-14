using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace db_task.Model
{
    internal class Store
    {
        public int StoreId { get; set; }
        [MaxLength(80)]
        [Unicode(true)]
        public string Name { get; set; }

        public List<Store> Stores { get; set;}
    }
}

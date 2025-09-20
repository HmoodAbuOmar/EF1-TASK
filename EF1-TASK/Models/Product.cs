using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF1_TASK.Models
{
    internal class Product
    {
      
        public int Id { get; set; }
        [Column(TypeName = "varchar(50)")]
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        
        public decimal?  rate { get; set; }

    }
}

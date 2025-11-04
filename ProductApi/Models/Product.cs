using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace ProductApi.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Des { get; set; } = null!;

        [ForeignKey("Category")]
        public string CatId { get; set; } = null!;
        public Category Category { get; set; } = null!;
    }
}
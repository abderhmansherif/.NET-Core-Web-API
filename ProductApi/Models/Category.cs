using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ProductApi.Models
{
    public class Category
    {
        public string Id { get; set;}

        public Category()
        {
            Id = Guid.NewGuid().ToString();
        }

        [Required]
        public string Name { get; set; } = null!;

        [Required]
        public string Des { get; set; } = null!;

        [NotMapped]
        public List<Product>? Products { get; set; }
    }
}
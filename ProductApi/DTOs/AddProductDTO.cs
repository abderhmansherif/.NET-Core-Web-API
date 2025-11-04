using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ProductApi.DTOs
{
    public class AddProductDTO
    {
        [Required(ErrorMessage = "Product Name required")]
        [MaxLength(30)]
        [MinLength(4)]
        public string Name { get; set; }

        [Required(ErrorMessage = "Des Name required")]
        [MaxLength(100)]
        [MinLength(4)]
        public string Des { get; set; }

        [Required]
        public string CatId { get; set; }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductApi.DTOs
{
    public class GetProductDTO
    {
        public string Name { get; set; }
        public string Des { get; set; }
        public string  CatName { get; set; }  
    }
}
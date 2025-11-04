using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ProductApi.DTOs;
using ProductApi.Models;

namespace ProductApi.Services
{
    public interface IProductService
    {
        List<Product> GetAllProducts();
        void CreateProduct(Product product);
        void DeleteProduct(int id);
        void UpdateProduct(Product product);
        Product GetProductById(int id);
        Product GetProductByName(string name);
    }
}
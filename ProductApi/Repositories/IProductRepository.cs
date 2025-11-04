using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ProductApi.DTOs;
using ProductApi.Models;

namespace ProductApi.Repositories
{
    public interface IProductRepository
    {
        void Add(Product product);
        Product FindById(int id);
        Product FindByName(string name);
        void Update(Product product);
        List<Product> GetAll();
        void Delete(int id);
    }
}
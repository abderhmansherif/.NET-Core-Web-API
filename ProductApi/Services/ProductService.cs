using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ProductApi.DTOs;
using ProductApi.Models;
using ProductApi.Repositories;

namespace ProductApi.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        public void CreateProduct(Product product) => _repository.Add(product);

        public void DeleteProduct(int id) => _repository.Delete(id);
        
        public List<Product> GetAllProducts() => _repository.GetAll();

        public Product GetProductById(int id) => _repository.FindById(id);

        public Product GetProductByName(string name) => _repository.FindByName(name);

        public void UpdateProduct(Product product) => _repository.Update(product);
    }
}
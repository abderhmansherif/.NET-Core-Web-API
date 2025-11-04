using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ProductApi.DTOs;
using ProductApi.Models;

namespace ProductApi.Repositories
{
    public class ProductRepository : IProductRepository
    {

        private readonly AppDbContext _context;

        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }

        public void Add(Product product)
        {
            _context.products.Add(product);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var product = FindById(id);

            if (product != null)
            {
                _context.products.Remove(product);
                _context.SaveChanges();
            }
        }

        public Product? FindById(int id)
        {
            Product product = _context.products.Include(p => p.Category).FirstOrDefault(p => p.Id == id);

            if (product != null)
                return product;
            
            return null;
        }

        public Product? FindByName(string name)
        {
            Product product = _context.products.FirstOrDefault(p => p.Name.ToUpper() == name.ToUpper());
            if (product is not null)
                return product;

            return null;
        }

        public List<Product>? GetAll()
        {
            return _context.products.Include(p => p.Category).ToList();
        }

        public void Update(Product product)
        {
            var existProduct = _context.products.FirstOrDefault(p => p.Id == product.Id);
            if (existProduct is not null)
            {
               _context.Update(existProduct);
                _context.SaveChanges();
            }
        }
    }
}
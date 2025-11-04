using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Razor.TagHelpers;
using ProductApi.DTOs;
using ProductApi.Models;
using ProductApi.Services;

namespace ProductApi.Controllers
{
    [ApiController]
    [Route("api/{controller}")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public IActionResult GetProducts()
        {
            List<Product> products = _productService.GetAllProducts();
            List<GetProductDTO> productsDto = new List<GetProductDTO>();

            foreach (var product in products)
            {
                GetProductDTO getProductDTO = new GetProductDTO
                {
                    Name = product.Name,
                    Des = product.Des,
                    CatName = product.Category.Name
                };
                productsDto.Add(getProductDTO);
            }
            return Ok(productsDto);
        }


        [HttpPost]
        public IActionResult AddProduct([FromBody] AddProductDTO productDto)
        {
            Product product = new Product
            {
                Name = productDto.Name,
                Des = productDto.Des,
                CatId = productDto.CatId,
            };


            _productService.CreateProduct(product);
            return CreatedAtAction("FindById", new { id = product.Id }, product);
        }

        [HttpGet("{id:int}")]
        public IActionResult FindById(int id)
        {
            var product = _productService.GetProductById(id);

            if (product is null)
                return NotFound();

            GetProductDTO getProductDTO = new GetProductDTO
            {
                Name = product.Name,
                Des = product.Des,
                CatName =  product.Category.Name
            };

            return Ok(getProductDTO);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateProduct([FromRoute] int id, [FromBody] UpdateProductDTO product)
        {
            var existProduct = _productService.GetProductById(id);

            if (existProduct is null)
                return NotFound();

            existProduct.Name = product.Name;
            existProduct.Des = product.Des;

            _productService.UpdateProduct(existProduct);

            return NoContent();
        }

        [HttpGet("{name:alpha}")]
        public IActionResult FindByName(string name)
        {
            var product = _productService.GetProductByName(name);

            if (product is null)
                return NotFound();

            return Ok(product);
        }
        
        [HttpDelete("{id:int}")]
        public IActionResult DeleteProduct(int id)
        {
            var existProduct = _productService.GetProductById(id);

            if (existProduct is null)
                return NotFound();

            _productService.DeleteProduct(id);

            return NoContent();
        }

    }
}
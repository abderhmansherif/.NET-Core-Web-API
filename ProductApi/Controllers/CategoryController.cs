using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ProductApi.Models;
using ProductApi.DTOs;

namespace ProductApi.Controllers
{
    [Route("api/Category")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CategoryController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult AddCategory(CategoryDTO CategoryDTO)
        {
            Category category = new Category()
            {
                Name = CategoryDTO.Name,
                Des = CategoryDTO.Des,
            };

            try
            {
                _context.categories.Add(category);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                return BadRequest();
            }

            return Created();
        }


        [HttpGet]
        public IActionResult GetAll()
        {
            List<Category> categories = _context.categories.ToList();

            List<CategoryDTO> categoryDTOs = new List<CategoryDTO>();

            foreach (var category in categories)
            {
                CategoryDTO categoryDTO = new CategoryDTO()
                {
                    Id = category.Id,
                    Name = category.Name,
                    Des = category.Des,
                };
                categoryDTOs.Add(categoryDTO);
            }

            return Ok(categoryDTOs);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteCategory([FromRoute]string Id)
        {
            var category = _context.categories.FirstOrDefault(x => x.Id == Id);

            if (category is null)
                return BadRequest();

            _context.categories.Remove(category);
            _context.SaveChanges(true);

            return NoContent();
        }

    }
}
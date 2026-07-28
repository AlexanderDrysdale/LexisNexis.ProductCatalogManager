using LexisNexis.ProductCatalogManagementSystem.API.Dtos;
using LexisNexis.ProductCatalogManagementSystem.API.Models;
using LexisNexis.ProductCatalogManagementSystem.API.Repository.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LexisNexis.ProductCatalogManagementSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryRepository _repo;

        public CategoriesController(ICategoryRepository repo)
        {
            _repo = repo;
        }

        // GET /api/categories
        // Returns a flat list of categories
        [HttpGet]
        public IActionResult GetCategories()
        {
            var categories = _repo.GetAll();
            var result = new List<CategoryDto>();

            foreach (var c in categories)
            {
                result.Add(new CategoryDto(
                    c.Id,
                    c.Name,
                    c.Description,
                    c.ParentCategoryId
                ));
            }

            return Ok(result);
        }

        // GET /api/categories/tree
        // Returns hierarchical tree structure
        [HttpGet("tree")]
        public IActionResult GetCategoryTree()
        {
            var tree = _repo.GetTree();
            return Ok(tree);
        }

        // POST /api/categories
        // Creates a new category
        [HttpPost]
        public IActionResult CreateCategory([FromBody] CreateCategoryDto dto)
        {
            var category = new Category
            {
                Name = dto.Name,
                Description = dto.Description,
                ParentCategoryId = dto.ParentCategoryId
            };

            _repo.Add(category);

            var result = new CategoryDto(
                category.Id,
                category.Name,
                category.Description,
                category.ParentCategoryId
            );

            return CreatedAtAction(nameof(GetCategories), new { id = category.Id }, result);
        }
    }
}

using LexisNexis.ProductCatalogManagementSystem.API.Dtos;
using LexisNexis.ProductCatalogManagementSystem.API.Models;
using LexisNexis.ProductCatalogManagementSystem.API.Repository.Interfaces;
using LexisNexis.ProductCatalogManagementSystem.API.Services;
using LexisNexis.ProductCatalogManagementSystem.API.Utilities;
using Microsoft.AspNetCore.Mvc;

namespace LexisNexis.ProductCatalogManagementSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductRepository _repo;
        private readonly SearchCacheService _cache;
        private readonly IProductSearchEngine _searchEngine;

        public ProductsController(
            IProductRepository repo, 
            SearchCacheService cache, 
            IProductSearchEngine searchEngine)
        {
            _repo = repo;
            _cache = cache;
            _searchEngine = searchEngine;
        }

        // GET /api/products?name=xyz&pageNumber=1&pageSize=10&categoryId=5
        [HttpGet]
        public IActionResult GetProducts([FromQuery] SearchProductDto dto)
        {
            string cacheKey = $"{dto.Name}-{dto.CategoryId}-{dto.PageNumber}-{dto.PageSize}";

            // Try cache first
            if (_cache.TryGet(cacheKey, out var cached))
            {
                return Ok(cached);
            }

            var query = _repo.GetAll().AsQueryable();

            if (!string.IsNullOrWhiteSpace(dto.Name))
            {
                var productNames = query.Select(p => p.Name).ToList();

                var matchedNames = _searchEngine.SearchOption(
                    productNames.Select(n => n.ToLowerInvariant()).ToList(),
                    dto.Name.ToLowerInvariant()
                );

                query = query.Where(p => matchedNames.Any(m =>
                    p.Name.Contains(m, StringComparison.OrdinalIgnoreCase)));
            }

            if (dto.CategoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == dto.CategoryId.Value);
            }

            var skip = (dto.PageNumber - 1) * dto.PageSize;
            var products = query.Skip(skip).Take(dto.PageSize).ToList();

            var result = products.Select(p => new ProductDto(
                p.Id,
                p.Name,
                p.Description,
                p.SKU,
                p.Price,
                p.Quantity,
                p.CategoryId,
                p.CreatedAt,
                p.UpdatedAt
            )).ToList();

            // Store in cache
            _cache.Set(cacheKey, result);

            return Ok(new
            {
                Items = result,
                TotalCount = query.Count()
            });
        }

        // GET /api/products/{id}
        [HttpGet("{id}")]
        public IActionResult GetProductById(int id)
        {
            var product = _repo.GetById(id);
            if (product == null) return NotFound();

            var dto = new ProductDto(
                product.Id,
                product.Name,
                product.Description,
                product.SKU,
                product.Price,
                product.Quantity,
                product.CategoryId,
                product.CreatedAt,
                product.UpdatedAt
            );

            return Ok(dto);
        }

        // POST /api/products
        [HttpPost]
        public IActionResult CreateProduct([FromBody] CreateProductDto dto)
        {
            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                SKU = dto.SKU,
                Price = dto.Price,
                Quantity = dto.Quantity,
                CategoryId = dto.CategoryId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _repo.Add(product);

            var result = new ProductDto(
                product.Id,
                product.Name,
                product.Description,
                product.SKU,
                product.Price,
                product.Quantity,
                product.CategoryId,
                product.CreatedAt,
                product.UpdatedAt
            );

            return CreatedAtAction(nameof(GetProductById), new { id = product.Id }, result);
        }

        // PUT /api/products/{id}
        [HttpPut("{id}")]
        public IActionResult UpdateProduct(int id, [FromBody] UpdateProductDto dto)
        {
            var product = _repo.GetById(id);
            if (product == null) return NotFound();

            product.Name = dto.Name;
            product.Description = dto.Description;
            product.SKU = dto.SKU;
            product.Price = dto.Price;
            product.Quantity = dto.Quantity;
            product.CategoryId = dto.CategoryId;
            product.UpdatedAt = DateTime.UtcNow;

            _repo.Update(product);

            return NoContent();
        }

        // DELETE /api/products/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteProduct(int id)
        {
            var product = _repo.GetById(id);
            if (product == null) return NotFound();

            _repo.Delete(id);
            return NoContent();
        }
    }
}

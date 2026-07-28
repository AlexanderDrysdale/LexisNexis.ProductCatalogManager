using LexisNexis.ProductCatalogManagementSystem.API.Dtos;
using LexisNexis.ProductCatalogManagementSystem.API.Models;
using LexisNexis.ProductCatalogManagementSystem.API.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LexisNexis.ProductCatalogManagementSystem.API.Repository.Implementations
{
    public class CategoryRepository : Repository<Category>, ICategoryRepository
    {
        private readonly AppDbContext _context;
        private readonly DbSet<Category> _dbSet;

        public CategoryRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
            _dbSet = _context.Set<Category>();
        }

        // Build hierarchical tree
        public IEnumerable<CategoryNodeDto> GetTree()
        {
            return BuildTree(null);
        }

        private List<CategoryNodeDto> BuildTree(int? parentId)
        {
            return _dbSet
                .Where(c => c.ParentCategoryId == parentId)
                .Select(c => new CategoryNodeDto(
                    c.Id,
                    c.Name,
                    c.Description,
                    BuildTree(c.Id)
                ))
                .ToList();
        }
    }
}

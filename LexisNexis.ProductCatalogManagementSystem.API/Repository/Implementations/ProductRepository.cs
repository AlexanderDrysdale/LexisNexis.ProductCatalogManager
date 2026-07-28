using LexisNexis.ProductCatalogManagementSystem.API.Models;
using LexisNexis.ProductCatalogManagementSystem.API.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LexisNexis.ProductCatalogManagementSystem.API.Repository.Implementations
{
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        private readonly AppDbContext _context;
        private readonly DbSet<Product> _dbSet;

        public ProductRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
            _dbSet = _context.Set<Product>();
        }

        public IEnumerable<Product> SearchByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return Enumerable.Empty<Product>();

            return _dbSet
                .Where(p => EF.Functions.Like(p.Name, $"%{name}%"))
                .ToList();
        }
    }
}

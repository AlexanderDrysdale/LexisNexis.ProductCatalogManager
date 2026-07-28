using LexisNexis.ProductCatalogManagementSystem.API.Models;

namespace LexisNexis.ProductCatalogManagementSystem.API.Repository.Interfaces
{
    public interface IProductRepository : IRepository<Product>
    {
        IEnumerable<Product> SearchByName(string name);
    }
}

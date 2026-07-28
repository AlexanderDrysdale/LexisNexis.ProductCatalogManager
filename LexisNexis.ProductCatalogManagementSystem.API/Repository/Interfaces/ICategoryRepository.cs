using LexisNexis.ProductCatalogManagementSystem.API.Dtos;
using LexisNexis.ProductCatalogManagementSystem.API.Models;

namespace LexisNexis.ProductCatalogManagementSystem.API.Repository.Interfaces
{
    public interface ICategoryRepository : IRepository<Category>
    {
        IEnumerable<CategoryNodeDto> GetTree();
    }
}

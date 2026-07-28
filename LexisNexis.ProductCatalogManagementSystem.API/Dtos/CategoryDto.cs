namespace LexisNexis.ProductCatalogManagementSystem.API.Dtos
{
    // Returned in GET /api/categories (flat list)
    public record CategoryDto(
        int Id,
        string Name,
        string Description,
        int? ParentCategoryId
    );
}

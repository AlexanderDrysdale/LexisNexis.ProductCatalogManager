namespace LexisNexis.ProductCatalogManagementSystem.API.Dtos
{
    // Returned in GET /api/categories/tree (hierarchical structure)
    public record CategoryNodeDto(
        int Id,
        string Name,
        string Description,
        List<CategoryNodeDto> Children
    );
}

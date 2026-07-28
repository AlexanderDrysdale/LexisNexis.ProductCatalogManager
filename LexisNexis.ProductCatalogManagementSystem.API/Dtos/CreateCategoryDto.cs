namespace LexisNexis.ProductCatalogManagementSystem.API.Dtos
{
    // Used in POST /api/categories
    public record CreateCategoryDto(
        string Name,
        string Description,
        int? ParentCategoryId
    );
}

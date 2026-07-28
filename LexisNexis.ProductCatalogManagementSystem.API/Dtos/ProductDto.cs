namespace LexisNexis.ProductCatalogManagementSystem.API.Dtos
{
    // Returned in GET endpoints
    public record ProductDto(
        int Id,
        string Name,
        string Description,
        string SKU,
        decimal Price,
        int Quantity,
        int CategoryId,
        DateTime CreatedAt,
        DateTime UpdatedAt
    );
}

namespace LexisNexis.ProductCatalogManagementSystem.API.Dtos
{
    // Used in PUT /api/products/{id}
    public record UpdateProductDto(
        string Name,
        string Description,
        string SKU,
        decimal Price,
        int Quantity,
        int CategoryId
    );
}

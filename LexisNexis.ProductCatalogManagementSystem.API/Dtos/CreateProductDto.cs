namespace LexisNexis.ProductCatalogManagementSystem.API.Dtos
{
    // Used in POST /api/products
    public record CreateProductDto(
        string Name,
        string Description,
        string SKU,
        decimal Price,
        int Quantity,
        int CategoryId
    );
}

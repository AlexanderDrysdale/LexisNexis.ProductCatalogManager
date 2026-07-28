namespace LexisNexis.ProductCatalogManagementSystem.API.Dtos
{
    public class SearchProductDto
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? Name { get; set; }
        public int? CategoryId { get; set; }
    }
}

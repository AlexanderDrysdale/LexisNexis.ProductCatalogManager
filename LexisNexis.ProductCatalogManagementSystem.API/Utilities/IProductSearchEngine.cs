namespace LexisNexis.ProductCatalogManagementSystem.API.Utilities
{
    public interface IProductSearchEngine
    {
        List<string> SearchOption(List<string> words, string query);
    }
}

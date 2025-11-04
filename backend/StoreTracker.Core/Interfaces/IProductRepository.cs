using StoreTracker.Core.Entities;

namespace StoreTracker.Core.Interfaces;

public interface IProductRepository : IRepository<Product>
{
    Task<IEnumerable<Product>> GetActiveProductsAsync();
    Task<IEnumerable<Product>> GetProductsByCategoryAsync(string category);
    Task<IEnumerable<Product>> GetProductsByBrandAsync(string brand);
    Task<IEnumerable<Product>> GetLowStockProductsAsync();
    Task<Product?> GetBySkuAsync(string sku);
}
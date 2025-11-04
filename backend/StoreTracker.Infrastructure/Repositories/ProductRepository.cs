using Microsoft.EntityFrameworkCore;
using StoreTracker.Core.Entities;
using StoreTracker.Core.Interfaces;
using StoreTracker.Infrastructure.Data;

namespace StoreTracker.Infrastructure.Repositories;

public class ProductRepository : Repository<Product>, IProductRepository
{
    public ProductRepository(StoreTrackerDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Product>> GetActiveProductsAsync()
    {
        return await _dbSet.Where(p => p.IsActive).ToListAsync();
    }

    public async Task<IEnumerable<Product>> GetProductsByCategoryAsync(string category)
    {
        return await _dbSet.Where(p => p.Category == category && p.IsActive).ToListAsync();
    }

    public async Task<IEnumerable<Product>> GetProductsByBrandAsync(string brand)
    {
        return await _dbSet.Where(p => p.Brand == brand && p.IsActive).ToListAsync();
    }

    public async Task<IEnumerable<Product>> GetLowStockProductsAsync()
    {
        return await _dbSet.Where(p => p.StockQuantity <= p.ReorderLevel && p.IsActive).ToListAsync();
    }

    public async Task<Product?> GetBySkuAsync(string sku)
    {
        return await _dbSet.FirstOrDefaultAsync(p => p.SKU == sku);
    }
}
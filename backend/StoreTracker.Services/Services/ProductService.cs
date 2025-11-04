using StoreTracker.Core.Entities;
using StoreTracker.Core.Interfaces;
using StoreTracker.Services.Interfaces;

namespace StoreTracker.Services.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;

    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<Product?> GetProductByIdAsync(int id)
    {
        return await _productRepository.GetByIdAsync(id);
    }

    public async Task<IEnumerable<Product>> GetAllProductsAsync()
    {
        return await _productRepository.GetAllAsync();
    }

    public async Task<IEnumerable<Product>> GetActiveProductsAsync()
    {
        return await _productRepository.GetActiveProductsAsync();
    }

    public async Task<IEnumerable<Product>> GetProductsByCategoryAsync(string category)
    {
        return await _productRepository.GetProductsByCategoryAsync(category);
    }

    public async Task<IEnumerable<Product>> GetProductsByBrandAsync(string brand)
    {
        return await _productRepository.GetProductsByBrandAsync(brand);
    }

    public async Task<IEnumerable<Product>> GetLowStockProductsAsync()
    {
        return await _productRepository.GetLowStockProductsAsync();
    }

    public async Task<Product?> GetProductBySkuAsync(string sku)
    {
        return await _productRepository.GetBySkuAsync(sku);
    }

    public async Task<Product> CreateProductAsync(Product product)
    {
        if (await SkuExistsAsync(product.SKU))
        {
            throw new InvalidOperationException($"A product with SKU '{product.SKU}' already exists.");
        }

        product.CreatedDate = DateTime.UtcNow;
        product.UpdatedDate = DateTime.UtcNow;
        
        return await _productRepository.AddAsync(product);
    }

    public async Task<Product?> UpdateProductAsync(int id, Product product)
    {
        var existingProduct = await _productRepository.GetByIdAsync(id);
        if (existingProduct == null)
        {
            return null;
        }

        if (product.SKU != existingProduct.SKU && await SkuExistsAsync(product.SKU))
        {
            throw new InvalidOperationException($"A product with SKU '{product.SKU}' already exists.");
        }

        existingProduct.Name = product.Name;
        existingProduct.Description = product.Description;
        existingProduct.SKU = product.SKU;
        existingProduct.SourcedPrice = product.SourcedPrice;
        existingProduct.SellingPrice = product.SellingPrice;
        existingProduct.Category = product.Category;
        existingProduct.Brand = product.Brand;
        existingProduct.Supplier = product.Supplier;
        existingProduct.StockQuantity = product.StockQuantity;
        existingProduct.ReorderLevel = product.ReorderLevel;
        existingProduct.IsActive = product.IsActive;
        existingProduct.UpdatedDate = DateTime.UtcNow;

        await _productRepository.UpdateAsync(existingProduct);
        return existingProduct;
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);
        if (product == null)
        {
            return false;
        }

        product.IsActive = false;
        product.UpdatedDate = DateTime.UtcNow;
        await _productRepository.UpdateAsync(product);
        return true;
    }

    public async Task<bool> ProductExistsAsync(int id)
    {
        return await _productRepository.ExistsAsync(id);
    }

    public async Task<bool> SkuExistsAsync(string sku)
    {
        var product = await _productRepository.GetBySkuAsync(sku);
        return product != null;
    }
}
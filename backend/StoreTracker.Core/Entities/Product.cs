using System.ComponentModel.DataAnnotations;

namespace StoreTracker.Core.Entities;

public class Product
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;
    
    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(100)]
    public string SKU { get; set; } = string.Empty;
    
    [Required]
    public decimal SourcedPrice { get; set; }
    
    [Required]
    public decimal SellingPrice { get; set; }
    
    public decimal ProfitMargin => SellingPrice - SourcedPrice;
    
    [MaxLength(100)]
    public string Category { get; set; } = string.Empty;
    
    [MaxLength(100)]
    public string Brand { get; set; } = string.Empty;
    
    [MaxLength(200)]
    public string Supplier { get; set; } = string.Empty;
    
    public int StockQuantity { get; set; }
    
    public int ReorderLevel { get; set; }
    
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    
    public DateTime UpdatedDate { get; set; } = DateTime.UtcNow;
    
    public bool IsActive { get; set; } = true;
}
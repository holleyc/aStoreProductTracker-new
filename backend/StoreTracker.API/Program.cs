using Microsoft.EntityFrameworkCore;
using StoreTracker.Core.Interfaces;
using StoreTracker.Infrastructure.Data;
using StoreTracker.Infrastructure.Repositories;
using StoreTracker.Services.Interfaces;
using StoreTracker.Services.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Configure Entity Framework - Using In-Memory Database for demo with singleton pattern
builder.Services.AddDbContext<StoreTrackerDbContext>(options =>
    options.UseInMemoryDatabase("StoreTrackerDemo")
           .EnableServiceProviderCaching()
           .EnableSensitiveDataLogging(), ServiceLifetime.Singleton);

// Register repositories as singleton to work with singleton DbContext
builder.Services.AddSingleton<IProductRepository, ProductRepository>();

// Register services as singleton
builder.Services.AddSingleton<IProductService, ProductService>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp",
        policy =>
        {
            policy.WithOrigins("http://localhost:4200")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAngularApp");
app.UseAuthorization();
app.MapControllers();

// Seed sample data for demo
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<StoreTrackerDbContext>();
    if (!context.Products.Any())
    {
        context.Products.AddRange(
            new StoreTracker.Core.Entities.Product
            {
                Name = "MacBook Pro 14\"",
                Description = "Apple MacBook Pro with M3 Pro chip, 14-inch display",
                SKU = "MBP-14-M3-512",
                SourcedPrice = 1800.00m,
                SellingPrice = 2199.00m,
                Category = "Laptops",
                Brand = "Apple",
                Supplier = "Apple Inc.",
                StockQuantity = 15,
                ReorderLevel = 5,
                IsActive = true
            },
            new StoreTracker.Core.Entities.Product
            {
                Name = "Wireless Mouse",
                Description = "Ergonomic wireless mouse with precision tracking",
                SKU = "WM-ERG-001",
                SourcedPrice = 25.00m,
                SellingPrice = 45.00m,
                Category = "Accessories",
                Brand = "Logitech",
                Supplier = "Tech Distributors",
                StockQuantity = 50,
                ReorderLevel = 10,
                IsActive = true
            },
            new StoreTracker.Core.Entities.Product
            {
                Name = "Gaming Keyboard",
                Description = "Mechanical gaming keyboard with RGB lighting",
                SKU = "GK-RGB-MECH",
                SourcedPrice = 65.00m,
                SellingPrice = 99.00m,
                Category = "Accessories",
                Brand = "Corsair",
                Supplier = "Gaming Gear Co.",
                StockQuantity = 2,
                ReorderLevel = 5,
                IsActive = true
            }
        );
        context.SaveChanges();
    }
}

app.Run();

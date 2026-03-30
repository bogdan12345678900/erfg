using Shop.Domain;
using Shop.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Reflection;
var configurationBuilder = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddUserSecrets(Assembly.GetExecutingAssembly())
    .Build();
var connectionString = configurationBuilder.GetConnectionString("ShopDbConnection")
        ?? throw new InvalidOperationException("Connection string not found");
var options = new DbContextOptionsBuilder<ApplicationDbContext>()
    .UseSqlServer(connectionString)
    .LogTo(Console.WriteLine, LogLevel.Information)
    .EnableSensitiveDataLogging()
    .Options;
using var context = new ApplicationDbContext(options);
var firstProduct = context.Products.FirstOrDefault(p => p.IsAvailable);
var productById = context.Products.Find(10); 
string customerEmail = "Customer@example.com";
var order = context.Orders.SingleOrDefault(o => EF.Functions.Like(o.ContactEmail, customerEmail));
string searchName = "Laptop";
var expensiveLaptops = context.Products
    .Where(p => p.Price > 1000)
    .Where(p => EF.Functions.Like(p.Name, $"%{searchName}%"))
    .ToList();
var maxPrice = context.Products.Max(p => p.Price);
var minPrice = context.Products.Min(p => p.Price);
var avgPrice = context.Products.Average(p => p.Price);
var outOfStockCount = context.Products.Count(p => p.StockQuantity == 0);
var totalInventoryValue = context.Products.Sum(p => p.Price * p.StockQuantity);
var topProducts = context.Products
    .OrderByDescending(p => p.Price)
    .Take(5)
    .ToList();
int pageSize = 10;
int pageNumber = 1;
var pagedProducts = context.Products
    .OrderBy(p => p.Id)
    .Skip(pageNumber * pageSize)
    .Take(pageSize)
    .AsNoTracking()
    .ToList();
var productDTOs = context.Products
    .Select(p => new ProductShortInfo(p.Name, p.Price))
    .ToList();
var productsByCategory = context.Products
    .GroupBy(p => p.CategoryId)
    .ToList();

foreach (var group in productsByCategory)
{
    Console.WriteLine($"Category ID: {group.Key}, Products Count: {group.Count()}");
    foreach (var item in group.Take(2))
    {
        Console.WriteLine($" - {item.Name}");
    }
}
record ProductShortInfo(string Name, decimal Price);
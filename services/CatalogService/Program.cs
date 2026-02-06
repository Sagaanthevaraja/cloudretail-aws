using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using CatalogService.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<CatalogDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SqlServer")));

// Add JWT Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["JWT:Issuer"],
            ValidAudience = builder.Configuration["JWT:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["JWT:Secret"] ?? "SuperSecretKeyForJWTAuthentication123456789")),
            RoleClaimType = "http://schemas.microsoft.com/ws/2008/06/identity/claims/role"
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// Initialize database in background to avoid blocking startup
_ = Task.Run(async () =>
{
    await Task.Delay(2000); // Wait for SQL Server to be ready
    using var scope = app.Services.CreateScope();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
        
        // Drop and recreate database to ensure clean state
        await db.Database.EnsureDeletedAsync();
        await db.Database.EnsureCreatedAsync();
        logger.LogInformation("Database schema created");
        
        // Seed data
        var products = new List<Product>
        {
            new Product { Name = "Laptop", Description = "High-performance laptop with 16GB RAM and 512GB SSD", Category = "Electronics", Brand = "TechPro", Price = 999.99m, Stock = 50, SKU = "LAP-001", ImageUrl = "https://images.unsplash.com/photo-1496181133206-80ce9b88a853?w=400" },
            new Product { Name = "Smartphone", Description = "Latest model smartphone with 5G connectivity", Category = "Electronics", Brand = "SmartTech", Price = 699.99m, Stock = 100, SKU = "PHN-001", ImageUrl = "https://images.unsplash.com/photo-1511707171634-5f897ff02aa9?w=400" },
            new Product { Name = "Wireless Headphones", Description = "Premium wireless headphones with noise cancellation", Category = "Electronics", Brand = "AudioMax", Price = 149.99m, Stock = 200, SKU = "AUD-001", ImageUrl = "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=400" },
            new Product { Name = "Coffee Maker", Description = "Automatic coffee maker with programmable timer", Category = "Appliances", Brand = "BrewMaster", Price = 79.99m, Stock = 30, SKU = "APP-001", ImageUrl = "https://images.unsplash.com/photo-1517668808822-9ebb02f2a0e6?w=400" },
            new Product { Name = "Ergonomic Desk Chair", Description = "Comfortable ergonomic office chair with lumbar support", Category = "Furniture", Brand = "ComfortPro", Price = 299.99m, Stock = 25, SKU = "FUR-001", ImageUrl = "https://images.unsplash.com/photo-1580480055273-228ff5388ef8?w=400" },
            new Product { Name = "Smart Watch", Description = "Fitness tracker with heart rate monitor and GPS", Category = "Electronics", Brand = "FitTech", Price = 249.99m, Stock = 75, SKU = "WAT-001", ImageUrl = "https://images.unsplash.com/photo-1523275335684-37898b6baf30?w=400" },
            new Product { Name = "Wireless Keyboard", Description = "Slim wireless keyboard with backlit keys", Category = "Electronics", Brand = "TypePro", Price = 89.99m, Stock = 150, SKU = "KEY-001", ImageUrl = "https://images.unsplash.com/photo-1587829741301-dc798b83add3?w=400" },
            new Product { Name = "4K Monitor", Description = "27-inch 4K UHD monitor for professionals", Category = "Electronics", Brand = "ViewMax", Price = 449.99m, Stock = 40, SKU = "MON-001", ImageUrl = "https://images.unsplash.com/photo-1527443224154-c4a3942d3acf?w=400" }
        };
        db.Products.AddRange(products);
        await db.SaveChangesAsync();
        logger.LogInformation("Seeded {Count} products", products.Count);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error initializing database");
    }
});

app.Run();

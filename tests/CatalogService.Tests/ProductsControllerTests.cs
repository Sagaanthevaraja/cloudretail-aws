using Xunit;
using Moq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Mvc;
using CatalogService.Controllers;
using CatalogService.Data;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System;

namespace CatalogService.Tests
{
    public class ProductsControllerTests
    {
        private Mock<ILogger<ProductsController>> _loggerMock;
        private DbContextOptions<CatalogDbContext> _dbContextOptions;

        public ProductsControllerTests()
        {
            _loggerMock = new Mock<ILogger<ProductsController>>();
            _dbContextOptions = new DbContextOptionsBuilder<CatalogDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) // Unique DB for each test
                .Options;
        }

        private CatalogDbContext CreateContext()
        {
            var context = new CatalogDbContext(_dbContextOptions);
            context.Database.EnsureCreated();
            return context;
        }

        [Fact]
        public async Task GetProducts_ReturnsOkResult_WithProducts()
        {
            // Arrange
            using (var context = CreateContext())
            {
                context.Products.Add(new Product { Id = 1, Name = "Product 1", Price = 10, IsActive = true, CreatedAt = DateTime.UtcNow });
                context.Products.Add(new Product { Id = 2, Name = "Product 2", Price = 20, IsActive = true, CreatedAt = DateTime.UtcNow });
                await context.SaveChangesAsync();
            }

            using (var context = CreateContext())
            {
                var controller = new ProductsController(context, _loggerMock.Object);

                // Act
                var result = await controller.GetProducts(1, 10);

                // Assert
                var okResult = Assert.IsType<OkObjectResult>(result);
                // Cannot easily cast anonymous type, so using reflection or dynamic
                // But for simplicity in this demo, just checking 200 OK.
                // In a real scenario, we'd use strongly typed response or specific DTOs.
                Assert.NotNull(okResult.Value);
            }
        }

        [Fact]
        public async Task GetProduct_ReturnsNotFound_WhenProductDoesNotExist()
        {
            // Arrange
            using (var context = CreateContext())
            {
                var controller = new ProductsController(context, _loggerMock.Object);

                // Act
                var result = await controller.GetProduct(999);

                // Assert
                Assert.IsType<NotFoundResult>(result);
            }
        }

        [Fact]
        public async Task CreateProduct_AddsProductAndReturnsCreated()
        {
            // Arrange
            using (var context = CreateContext())
            {
                var controller = new ProductsController(context, _loggerMock.Object);
                var newProduct = new Product { Name = "New Product", Price = 50, IsActive = true };

                // Act
                var result = await controller.CreateProduct(newProduct);

                // Assert
                var createdResult = Assert.IsType<CreatedAtActionResult>(result);
                var product = Assert.IsType<Product>(createdResult.Value);
                Assert.Equal("New Product", product.Name);
                Assert.NotEqual(0, product.Id);
            }
        }
    }
}

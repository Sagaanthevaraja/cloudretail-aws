using Xunit;
using Moq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TransactionService.Services;
using TransactionService.Data;
using TransactionService.Saga;
using TransactionService.Models;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;

namespace TransactionService.Tests
{
    public class OrderServiceTests
    {
        private Mock<IOrderSagaOrchestrator> _sagaMock;
        private Mock<ILogger<OrderService>> _loggerMock;
        private DbContextOptions<TransactionDbContext> _dbContextOptions;

        public OrderServiceTests()
        {
            _sagaMock = new Mock<IOrderSagaOrchestrator>();
            _loggerMock = new Mock<ILogger<OrderService>>();
            _dbContextOptions = new DbContextOptionsBuilder<TransactionDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
        }

        private TransactionDbContext CreateContext()
        {
            var context = new TransactionDbContext(_dbContextOptions);
            context.Database.EnsureCreated();
            return context;
        }

        [Fact]
        public async Task CreateOrderAsync_CalculatesTotalsCorrectly()
        {
            // Arrange
            using var context = CreateContext();
            
            // Setup Mock to return the order passed to it
            _sagaMock.Setup(s => s.ExecuteSagaAsync(It.IsAny<Order>(), It.IsAny<System.Threading.CancellationToken>()))
                     .ReturnsAsync((Order o, System.Threading.CancellationToken t) => o);

            var service = new OrderService(context, _sagaMock.Object, _loggerMock.Object);

            var request = new CreateOrderRequest
            {
                Items = new List<OrderItemRequest>
                {
                    new OrderItemRequest { ProductId = "1", ProductName = "Item 1", UnitPrice = 10, Quantity = 2 }, // 20
                    new OrderItemRequest { ProductId = "2", ProductName = "Item 2", UnitPrice = 50, Quantity = 1 }  // 50
                },
                ShippingAddress = new ShippingAddressRequest
                {
                    FullName = "John Doe",
                    AddressLine1 = "123 Main St",
                    City = "New York",
                    State = "NY",
                    PostalCode = "10001",
                    Country = "US"
                }
            };

            // Act
            var order = await service.CreateOrderAsync("user123", request);

            // Assert
            // Subtotal = 20 + 50 = 70
            // Tax (8%) = 70 * 0.08 = 5.60
            // Shipping (< 100) = 9.99
            // Total = 70 + 5.60 + 9.99 = 85.59
            
            Assert.Equal(70m, order.Subtotal);
            Assert.Equal(5.60m, order.Tax);
            Assert.Equal(9.99m, order.ShippingCost);
            Assert.Equal(85.59m, order.Total);
            Assert.Equal("user123", order.UserId);
        }

        [Fact]
        public async Task CreateOrderAsync_AppliesFreeShipping_WhenSubtotalOver100()
        {
            // Arrange
            using var context = CreateContext();

            // Setup Mock
            _sagaMock.Setup(s => s.ExecuteSagaAsync(It.IsAny<Order>(), It.IsAny<System.Threading.CancellationToken>()))
                     .ReturnsAsync((Order o, System.Threading.CancellationToken t) => o);

            var service = new OrderService(context, _sagaMock.Object, _loggerMock.Object);

            var request = new CreateOrderRequest
            {
                Items = new List<OrderItemRequest>
                {
                    new OrderItemRequest { ProductId = "1", ProductName = "Expensive Item", UnitPrice = 101, Quantity = 1 }
                },
                ShippingAddress = new ShippingAddressRequest()
            };

            // Act
            var order = await service.CreateOrderAsync("user123", request);

            // Assert
            Assert.Equal(0m, order.ShippingCost);
        }
    }
}

using Microsoft.EntityFrameworkCore;
using TransactionService.Data;
using TransactionService.Models;
using TransactionService.Saga;

namespace TransactionService.Services;

public interface IOrderService
{
    Task<Order> CreateOrderAsync(string userId, CreateOrderRequest request);
    Task<Order?> GetOrderAsync(Guid orderId, string userId);
    Task<List<Order>> GetUserOrdersAsync(string userId, int page = 1, int pageSize = 10);
    Task<List<Order>> GetAllOrdersAsync(string? status = null, int page = 1, int pageSize = 50);
    Task<Order?> UpdateOrderStatusAsync(Guid orderId, OrderStatus status);
    Task<Order?> CancelOrderAsync(Guid orderId, string userId);
    Task<OrderStats> GetOrderStatsAsync(string? userId = null);
}

public class OrderService : IOrderService
{
    private readonly TransactionDbContext _dbContext;
    private readonly IOrderSagaOrchestrator _sagaOrchestrator;
    private readonly ILogger<OrderService> _logger;

    public OrderService(
        TransactionDbContext dbContext,
        IOrderSagaOrchestrator sagaOrchestrator,
        ILogger<OrderService> logger)
    {
        _dbContext = dbContext;
        _sagaOrchestrator = sagaOrchestrator;
        _logger = logger;
    }

    public async Task<Order> CreateOrderAsync(string userId, CreateOrderRequest request)
    {
        // Generate order number
        var orderNumber = GenerateOrderNumber();
        
        // Calculate totals
        var subtotal = request.Items.Sum(i => i.UnitPrice * i.Quantity);
        var taxRate = 0.08m;
        var tax = Math.Round(subtotal * taxRate, 2);
        var shippingCost = subtotal >= 100 ? 0 : 9.99m;
        var discount = 0m;
        
        // Apply promo code discount
        if (!string.IsNullOrEmpty(request.PromoCode))
        {
            discount = CalculatePromoDiscount(request.PromoCode, subtotal);
        }
        
        var total = subtotal + tax + shippingCost - discount;

        var order = new Order
        {
            UserId = userId,
            OrderNumber = orderNumber,
            Status = OrderStatus.Pending,
            Subtotal = subtotal,
            Tax = tax,
            ShippingCost = shippingCost,
            Discount = discount,
            Total = total,
            PromoCode = request.PromoCode,
            ShippingAddress = new ShippingAddress
            {
                FullName = request.ShippingAddress.FullName,
                AddressLine1 = request.ShippingAddress.AddressLine1,
                AddressLine2 = request.ShippingAddress.AddressLine2,
                City = request.ShippingAddress.City,
                State = request.ShippingAddress.State,
                PostalCode = request.ShippingAddress.PostalCode,
                Country = request.ShippingAddress.Country,
                Phone = request.ShippingAddress.Phone
            },
            PaymentInfo = new PaymentInfo
            {
                PaymentMethod = request.PaymentInfo.PaymentMethod,
                CardLast4 = request.PaymentInfo.CardLast4,
                CardBrand = request.PaymentInfo.CardBrand
            },
            Items = request.Items.Select(i => new OrderItem
            {
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                ProductImage = i.ProductImage,
                VariantId = i.VariantId,
                VariantName = i.VariantName,
                UnitPrice = i.UnitPrice,
                Quantity = i.Quantity,
                TotalPrice = i.UnitPrice * i.Quantity
            }).ToList()
        };

        // Save order to database first
        _dbContext.Orders.Add(order);
        await _dbContext.SaveChangesAsync();

        _logger.LogInformation("Created order {OrderNumber} for user {UserId}", orderNumber, userId);

        try
        {
            // Execute saga to process the order
            order = await _sagaOrchestrator.ExecuteSagaAsync(order);
            
            // Update order in database
            _dbContext.Orders.Update(order);
            await _dbContext.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Order saga failed for {OrderNumber}", orderNumber);
            
            // Order is already saved with failed status from saga
            _dbContext.Orders.Update(order);
            await _dbContext.SaveChangesAsync();
            
            throw;
        }

        return order;
    }

    public async Task<Order?> GetOrderAsync(Guid orderId, string userId)
    {
        return await _dbContext.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);
    }

    public async Task<List<Order>> GetUserOrdersAsync(string userId, int page = 1, int pageSize = 10)
    {
        return await _dbContext.Orders
            .Include(o => o.Items)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<List<Order>> GetAllOrdersAsync(string? status = null, int page = 1, int pageSize = 50)
    {
        var query = _dbContext.Orders
            .Include(o => o.Items)
            .AsQueryable();

        if (!string.IsNullOrEmpty(status) && Enum.TryParse<OrderStatus>(status, true, out var orderStatus))
        {
            query = query.Where(o => o.Status == orderStatus);
        }

        return await query
            .OrderByDescending(o => o.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<Order?> UpdateOrderStatusAsync(Guid orderId, OrderStatus status)
    {
        var order = await _dbContext.Orders.FindAsync(orderId);
        if (order == null) return null;

        order.Status = status;
        order.UpdatedAt = DateTime.UtcNow;
        
        if (status == OrderStatus.Delivered)
        {
            order.CompletedAt = DateTime.UtcNow;
        }

        await _dbContext.SaveChangesAsync();
        
        _logger.LogInformation("Order {OrderId} status updated to {Status}", orderId, status);
        
        return order;
    }

    public async Task<Order?> CancelOrderAsync(Guid orderId, string userId)
    {
        var order = await _dbContext.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);

        if (order == null) return null;

        // Can only cancel pending or confirmed orders
        if (order.Status != OrderStatus.Pending && order.Status != OrderStatus.Confirmed)
        {
            throw new InvalidOperationException($"Cannot cancel order in {order.Status} status");
        }

        // Run compensation saga
        await _sagaOrchestrator.CompensateAsync(order);
        
        order.Status = OrderStatus.Cancelled;
        order.UpdatedAt = DateTime.UtcNow;
        
        await _dbContext.SaveChangesAsync();
        
        _logger.LogInformation("Order {OrderNumber} cancelled by user {UserId}", order.OrderNumber, userId);
        
        return order;
    }

    public async Task<OrderStats> GetOrderStatsAsync(string? userId = null)
    {
        var query = _dbContext.Orders.AsQueryable();
        
        if (!string.IsNullOrEmpty(userId))
        {
            query = query.Where(o => o.UserId == userId);
        }

        var stats = await query.GroupBy(_ => 1)
            .Select(g => new OrderStats
            {
                TotalOrders = g.Count(),
                TotalRevenue = g.Sum(o => o.Total),
                AverageOrderValue = g.Average(o => o.Total),
                PendingOrders = g.Count(o => o.Status == OrderStatus.Pending),
                ProcessingOrders = g.Count(o => o.Status == OrderStatus.Processing),
                ShippedOrders = g.Count(o => o.Status == OrderStatus.Shipped),
                DeliveredOrders = g.Count(o => o.Status == OrderStatus.Delivered),
                CancelledOrders = g.Count(o => o.Status == OrderStatus.Cancelled)
            })
            .FirstOrDefaultAsync();

        return stats ?? new OrderStats();
    }

    private string GenerateOrderNumber()
    {
        var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmm");
        var random = new Random().Next(1000, 9999);
        return $"ORD-{timestamp}-{random}";
    }

    private decimal CalculatePromoDiscount(string promoCode, decimal subtotal)
    {
        var promoCodes = new Dictionary<string, decimal>
        {
            { "WELCOME10", 0.10m },
            { "SAVE20", 0.20m },
            { "VIP25", 0.25m }
        };

        if (promoCodes.TryGetValue(promoCode.ToUpperInvariant(), out var rate))
        {
            return Math.Round(subtotal * rate, 2);
        }

        return 0;
    }
}

public class OrderStats
{
    public int TotalOrders { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal AverageOrderValue { get; set; }
    public int PendingOrders { get; set; }
    public int ProcessingOrders { get; set; }
    public int ShippedOrders { get; set; }
    public int DeliveredOrders { get; set; }
    public int CancelledOrders { get; set; }
}

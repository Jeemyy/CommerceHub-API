using AutoMapper;
using Ecommerce.Api.Data;
using Ecommerce.Api.DTOs.Common;
using Ecommerce.Api.DTOs.Orders;
using Ecommerce.Api.Models;
using Ecommerce.Api.Models.Enums;
using Ecommerce.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Api.Services.Implementations;
public class OrderService : IOrderService
{
    private readonly AppDbContext _ctx;
    private readonly IMapper _map;
    private readonly ICouponService _coupons;
    private readonly IPaymentService _payments;
    public OrderService(AppDbContext ctx, IMapper map, ICouponService coupons, IPaymentService payments)
    { _ctx = ctx; _map = map; _coupons = coupons; _payments = payments; }

    public async Task<OrderDto> CreateFromCartAsync(string userId, CreateOrderDto dto)
    {
        var cart = await _ctx.Carts.Include(c => c.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.UserId == userId)
            ?? throw new InvalidOperationException("Cart empty");
        if (!cart.Items.Any()) throw new InvalidOperationException("Cart empty");

        var address = await _ctx.Addresses.FirstOrDefaultAsync(a => a.Id == dto.ShippingAddressId && a.UserId == userId)
            ?? throw new KeyNotFoundException("Address not found");
        var shipping = await _ctx.ShippingMethods.FindAsync(dto.ShippingMethodId)
            ?? throw new KeyNotFoundException("Shipping method not found");

        decimal subtotal = cart.Items.Sum(i => i.UnitPrice * i.Quantity);
        decimal discount = 0;
        Coupon? coupon = null;
        if (!string.IsNullOrWhiteSpace(dto.CouponCode))
        {
            var (ok, msg, c, disc) = await _coupons.ValidateAsync(dto.CouponCode, subtotal, userId);
            if (!ok) throw new InvalidOperationException(msg);
            coupon = c; discount = disc;
        }

        var order = new Order
        {
            OrderNumber = "ORD-" + DateTime.UtcNow.Ticks,
            UserId = userId,
            ShippingAddressId = address.Id,
            ShippingMethodId = shipping.Id,
            CouponId = coupon?.Id,
            Subtotal = subtotal,
            ShippingCost = shipping.Cost,
            Discount = discount,
            Total = subtotal + shipping.Cost - discount,
            Status = OrderStatus.Pending,
            Items = cart.Items.Select(i => new OrderItem
            {
                ProductId = i.ProductId,
                ProductName = i.Product?.Name ?? "",
                UnitPrice = i.UnitPrice,
                Quantity = i.Quantity,
                Subtotal = i.UnitPrice * i.Quantity
            }).ToList()
        };

        // decrement stock
        foreach (var i in cart.Items)
        {
            var p = await _ctx.Products.FindAsync(i.ProductId);
            if (p != null)
            {
                if (p.Stock < i.Quantity) throw new InvalidOperationException($"Insufficient stock for {p.Name}");
                p.Stock -= i.Quantity;
            }
        }

        _ctx.Orders.Add(order);
        if (coupon != null) coupon.UsageCount += 1;
        await _ctx.SaveChangesAsync();

        var payment = await _payments.ProcessAsync(order, dto.PaymentProvider);
        order.Status = OrderStatus.Processing;
        await _ctx.SaveChangesAsync();

        _ctx.CartItems.RemoveRange(cart.Items);
        await _ctx.SaveChangesAsync();

        return await GetAsync(order.Id, userId) ?? _map.Map<OrderDto>(order);
    }

    public async Task<PagedResult<OrderDto>> ListMineAsync(string userId, int page, int pageSize)
        => await PageAsync(_ctx.Orders.Where(o => o.UserId == userId), page, pageSize);

    public async Task<PagedResult<OrderDto>> ListAllAsync(int page, int pageSize)
        => await PageAsync(_ctx.Orders, page, pageSize);

    private async Task<PagedResult<OrderDto>> PageAsync(IQueryable<Order> q, int page, int pageSize)
    {
        var query = q.Include(o => o.Items).Include(o => o.Payment).OrderByDescending(o => o.CreatedAt);
        var total = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return new PagedResult<OrderDto> { Items = items.Select(_map.Map<OrderDto>), Page = page, PageSize = pageSize, TotalItems = total };
    }

    public async Task<OrderDto?> GetAsync(int id, string? userId = null)
    {
        var q = _ctx.Orders.Include(o => o.Items).Include(o => o.Payment).AsQueryable();
        if (userId != null) q = q.Where(o => o.UserId == userId);
        var o = await q.FirstOrDefaultAsync(x => x.Id == id);
        return o == null ? null : _map.Map<OrderDto>(o);
    }

    public async Task<OrderDto?> UpdateStatusAsync(int id, OrderStatus status)
    {
        var o = await _ctx.Orders.Include(x => x.Items).Include(x => x.Payment).FirstOrDefaultAsync(x => x.Id == id);
        if (o == null) return null;
        o.Status = status;
        await _ctx.SaveChangesAsync();
        return _map.Map<OrderDto>(o);
    }

    public async Task<object?> InvoiceAsync(int id, string? userId = null)
    {
        var q = _ctx.Orders.Include(o => o.Items).Include(o => o.Payment).Include(o => o.ShippingAddress).Include(o => o.User).AsQueryable();
        if (userId != null) q = q.Where(o => o.UserId == userId);
        var o = await q.FirstOrDefaultAsync(x => x.Id == id);
        if (o == null) return null;
        return new
        {
            invoiceNumber = "INV-" + o.OrderNumber,
            issuedAt = DateTime.UtcNow,
            customer = new { o.User?.FullName, o.User?.Email },
            shippingAddress = o.ShippingAddress,
            items = o.Items.Select(i => new { i.ProductName, i.Quantity, i.UnitPrice, i.Subtotal }),
            o.Subtotal, o.ShippingCost, o.Discount, o.Total,
            paymentStatus = o.Payment?.Status.ToString()
        };
    }
}

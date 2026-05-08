using Ecommerce.Api.Data;
using Ecommerce.Api.Models;
using Ecommerce.Api.Models.Enums;
using Ecommerce.Api.Services.Interfaces;
namespace Ecommerce.Api.Services.Implementations;
public class PaymentService : IPaymentService
{
    private readonly AppDbContext _ctx;
    public PaymentService(AppDbContext ctx) { _ctx = ctx; }
    public async Task<Payment> ProcessAsync(Order order, string provider)
    {
        // Mock payment — replace with Stripe PaymentIntents in production.
        var p = new Payment {
            OrderId = order.Id, Provider = provider, Amount = order.Total,
            TransactionId = "mock_" + Guid.NewGuid().ToString("N")[..12],
            Status = PaymentStatus.Paid
        };
        _ctx.Payments.Add(p);
        await _ctx.SaveChangesAsync();
        return p;
    }
}

using Ecommerce.Api.Models;
namespace Ecommerce.Api.Services.Interfaces;
public interface IPaymentService { Task<Payment> ProcessAsync(Order order, string provider); }

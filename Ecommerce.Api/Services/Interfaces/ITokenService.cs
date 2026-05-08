using Ecommerce.Api.Models;
namespace Ecommerce.Api.Services.Interfaces;
public interface ITokenService { (string token, DateTime expires) CreateToken(ApplicationUser user, IList<string> roles); }

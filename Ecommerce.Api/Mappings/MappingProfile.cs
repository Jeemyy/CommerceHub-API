using AutoMapper;
using Ecommerce.Api.DTOs.Categories;
using Ecommerce.Api.DTOs.Coupons;
using Ecommerce.Api.DTOs.Orders;
using Ecommerce.Api.DTOs.Products;
using Ecommerce.Api.DTOs.Users;
using Ecommerce.Api.DTOs.Cart;
using Ecommerce.Api.Models;

namespace Ecommerce.Api.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Address, AddressDto>().ReverseMap();
        CreateMap<CreateAddressDto, Address>();

        CreateMap<Category, CategoryDto>();
        CreateMap<CreateCategoryDto, Category>();

        CreateMap<ProductImage, ProductImageDto>();
        CreateMap<ProductVariant, ProductVariantDto>().ReverseMap();
        CreateMap<Product, ProductDto>()
            .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category != null ? s.Category.Name : null));
        CreateMap<CreateProductDto, Product>();

        CreateMap<Cart, CartDto>();
        CreateMap<CartItem, CartItemDto>()
            .ForMember(d => d.ProductName, o => o.MapFrom(s => s.Product != null ? s.Product.Name : ""));

        CreateMap<Order, OrderDto>()
            .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()))
            .ForMember(d => d.PaymentStatus, o => o.MapFrom(s => s.Payment != null ? s.Payment.Status.ToString() : null));
        CreateMap<OrderItem, OrderItemDto>();

        CreateMap<Coupon, CouponDto>();
        CreateMap<CreateCouponDto, Coupon>();
    }
}

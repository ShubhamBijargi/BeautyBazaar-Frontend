using AutoMapper;
using BeautyBazaar.DTO.Product;
using BeautyBazaar.DTO.User;
using BeautyBazaar.DTO.Category;
using BeautyBazaar.Models;

namespace BeautyBazaar.Mappings;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        // ---------------- USER ----------------
        CreateMap<RegisterDto, User>()
        .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
        .ForMember(dest => dest.PasswordSalt, opt => opt.Ignore())
        .ForMember(dest => dest.RefreshToken, opt => opt.Ignore())
        .ForMember(dest => dest.RefreshTokenExpiryTime, opt => opt.Ignore())
        .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow));

        CreateMap<User, UserResponseDto>();


        // ---------------- CATEGORY ----------------
        CreateMap<CreateCategoryDto, Category>()
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow));

        CreateMap<UpdateCategoryDto, Category>()
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow));

        CreateMap<Category, CategoryResponseDto>();


        // ---------------- PRODUCT ----------------
        CreateMap<CreateProductDto, Product>()
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow));

        CreateMap<UpdateProductDto, Product>()
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow));

        CreateMap<Product, ProductResponseDto>();
    }
}

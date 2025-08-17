using AutoMapper;
using ShopHubBackend.Core.Entities;
using ShopHubBackend.Core.DTOs;

namespace ShopHubBackend.API.Mapping
{
    public class ProductMapping : Profile
    {
        public ProductMapping()
        {
            CreateMap<Product, ProductDTO>()
            .ForMember(dest => dest.CategoryName, options => options.MapFrom(src => src.Category.Name))
            .ForMember(dest => dest.ImagesUrls, options => options.MapFrom(src => src.Images.Select(i => i.Url)))
            .ReverseMap();

            CreateMap<AddProductDTO, Product>()
            .ForMember(dest => dest.Images, options => options.Ignore())
            .ReverseMap();
        }
    }
}

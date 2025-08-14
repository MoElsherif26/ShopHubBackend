using AutoMapper;
using ShopHubBackend.Core.Entities;
using ShopHubBackend.Core.DTOs;

namespace ShopHubBackend.API.Mapping
{
    public class ImageMapping : Profile
    {
        public ImageMapping()
        {
            CreateMap<Image, ImageDTO>().ReverseMap();
        }
    }
}

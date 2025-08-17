using ShopHubBackend.Core.DTOs;
using ShopHubBackend.Core.Entities;
using ShopHubBackend.Core.Interfaces;
using ShopHubBackend.Infrastructure.Data;
using ShopHubBackend.Core.Services;
using AutoMapper;

namespace ShopHubBackend.Infrastructure.Repositories
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        private readonly IImageManagementService _imageManagementService;
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        public ProductRepository(AppDbContext context, IImageManagementService imageManagementService, IMapper mapper) : base(context)
        {
            _imageManagementService = imageManagementService;
            _mapper = mapper;
            _context = context;
        }

        public async Task<bool> AddAsync(AddProductDTO addProductDTO)
        {
            if (addProductDTO == null)
            {
                return false;
            }
            var product = _mapper.Map<Product>(addProductDTO);
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
            var imagesPaths = await _imageManagementService.AddImagesAsync(addProductDTO.Images, product.Name);
            var images = imagesPaths.Select(image => new Image { Url = image, ProductId = product.Id }).ToList();
            await _context.Images.AddRangeAsync(images);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}

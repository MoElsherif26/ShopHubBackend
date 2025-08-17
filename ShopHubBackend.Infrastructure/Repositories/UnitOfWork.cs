using ShopHubBackend.Core.Interfaces;
using ShopHubBackend.Infrastructure.Data;
using ShopHubBackend.Core.Services;
using AutoMapper;

namespace ShopHubBackend.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private readonly IImageManagementService _imageManagementService;
        private readonly IMapper _mapper;
        public ICategoryRepository CategoryRepository { get; }
        public IProductRepository ProductRepository { get; }
        public IImageRepository ImageRepository { get; }

        public UnitOfWork(AppDbContext context, IImageManagementService imageManagementService, IMapper mapper)
        {
            _context = context;
            _imageManagementService = imageManagementService;
            _mapper = mapper;
            CategoryRepository = new CategoryRepository(_context);
            ProductRepository = new ProductRepository(_context, _imageManagementService, _mapper);
            ImageRepository = new ImageRepository(_context);
        }
    }
}

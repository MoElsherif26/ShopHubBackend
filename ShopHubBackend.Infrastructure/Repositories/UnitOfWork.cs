using ShopHubBackend.Core.Interfaces;
using ShopHubBackend.Infrastructure.Data;

namespace ShopHubBackend.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        public ICategoryRepository CategoryRepository { get; }
        public IProductRepository ProductRepository { get; }
        public IImageRepository ImageRepository { get; }

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            CategoryRepository = new CategoryRepository(_context);
            ProductRepository = new ProductRepository(_context);
            ImageRepository = new ImageRepository(_context);
        }
    }
}

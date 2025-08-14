using ShopHubBackend.Core.Entities;
using ShopHubBackend.Core.Interfaces;
using ShopHubBackend.Infrastructure.Data;

namespace ShopHubBackend.Infrastructure.Repositories
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(AppDbContext context) : base(context)
        {
        }
    }
}

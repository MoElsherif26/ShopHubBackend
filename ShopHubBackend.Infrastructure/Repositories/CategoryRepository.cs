using ShopHubBackend.Core.Entities;
using ShopHubBackend.Core.Interfaces;
using ShopHubBackend.Infrastructure.Data;

namespace ShopHubBackend.Infrastructure.Repositories
{
    public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(AppDbContext context) : base(context)
        {
        }
    }
}

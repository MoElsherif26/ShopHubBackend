using ShopHubBackend.Core.Entities;
using ShopHubBackend.Core.Interfaces;
using ShopHubBackend.Infrastructure.Data;

namespace ShopHubBackend.Infrastructure.Repositories
{
    public class ImageRepository : GenericRepository<Image>, IImageRepository
    {
        public ImageRepository(AppDbContext context) : base(context)
        {
        }
    }
}

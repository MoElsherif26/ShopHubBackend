using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopHubBackend.Core.Entities;

namespace ShopHubBackend.Infrastructure.Data.Configuration
{
    internal class ImageConfiguration : IEntityTypeConfiguration<Image>
    {
        public void Configure(EntityTypeBuilder<Image> builder)
        {
            builder.HasData(
                new Image { Id = 1, Url = "https://via.placeholder.com/150", ProductId = 1 },
                new Image { Id = 2, Url = "https://via.placeholder.com/150", ProductId = 2 },
                new Image { Id = 3, Url = "https://via.placeholder.com/150", ProductId = 3 }
            );
        }
    }
}

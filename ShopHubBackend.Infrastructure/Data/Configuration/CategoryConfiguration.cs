using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopHubBackend.Core.Entities;

namespace ShopHubBackend.Infrastructure.Data.Configuration
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.Property(c => c.Name).IsRequired().HasMaxLength(100);
            builder.Property(c => c.Description).IsRequired().HasMaxLength(2500);
            builder.HasData(new Category { Id = 1, Name = "Labtops", Description = "Labtops category" },
                new Category { Id = 2, Name = "Phones", Description = "Phones category" },
                new Category { Id = 3, Name = "Tablets", Description = "Tablets category" });
        }
    }
}

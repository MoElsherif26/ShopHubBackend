using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopHubBackend.Core.Entities;

namespace ShopHubBackend.Infrastructure.Data.Configuration
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property(p => p.Name).IsRequired().HasMaxLength(250);
            builder.Property(p => p.Description).IsRequired().HasMaxLength(2500);
            builder.Property(p => p.NewPrice).IsRequired().HasColumnType("decimal(18,2)");
            builder.Property(p => p.OldPrice).IsRequired().HasColumnType("decimal(18,2)");
            builder.HasData(new Product { Id = 1, Name = "Laptop", Description = "Laptop description", NewPrice = 1000, OldPrice = 1000, CategoryId = 1 },
                new Product { Id = 2, Name = "Phone", Description = "Phone description", NewPrice = 500, OldPrice = 500, CategoryId = 2 },
                new Product { Id = 3, Name = "Tablet", Description = "Tablet description", NewPrice = 300, OldPrice = 300, CategoryId = 3 });
        }
    }
}

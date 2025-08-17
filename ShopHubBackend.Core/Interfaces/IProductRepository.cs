using ShopHubBackend.Core.DTOs;
using ShopHubBackend.Core.Entities;

namespace ShopHubBackend.Core.Interfaces
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        Task<bool> AddAsync(AddProductDTO addProductDTO);
    }
}

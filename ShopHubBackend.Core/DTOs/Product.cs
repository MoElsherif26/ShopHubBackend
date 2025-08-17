using Microsoft.AspNetCore.Http;

namespace ShopHubBackend.Core.DTOs
{
    public class ProductDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal NewPrice { get; set; } = 0;
        public decimal OldPrice { get; set; } = 0;
        public string CategoryName { get; set; } = string.Empty;
        public List<string> ImagesUrls { get; set; } = new List<string>();
    }
    public class AddProductDTO
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal NewPrice { get; set; } = 0;
        public decimal OldPrice { get; set; } = 0;
        public int CategoryId { get; set; } = 0;
        public List<IFormFile> Images { get; set; } = new List<IFormFile>();
    }
}

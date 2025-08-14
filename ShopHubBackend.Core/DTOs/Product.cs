namespace ShopHubBackend.Core.DTOs
{
    public class ProductDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; } = 0;
        public string CategoryName { get; set; } = string.Empty;
        public List<string> ImagesUrls { get; set; } = new List<string>();
    }
}

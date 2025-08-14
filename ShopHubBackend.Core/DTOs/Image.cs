namespace ShopHubBackend.Core.DTOs
{
    public class ImageDTO
    {
        public int Id { get; set; }
        public string Url { get; set; } = string.Empty;
        public int ProductId { get; set; } = 0;
    }
}

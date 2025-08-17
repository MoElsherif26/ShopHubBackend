namespace ShopHubBackend.Core.Entities
{
    public class Product : BaseEntity<int>
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal OldPrice { get; set; } = 0;
        public decimal NewPrice { get; set; } = 0;
        public int CategoryId { get; set; } = 0;
        public virtual Category Category { get; set; } = default!;

        public virtual List<Image> Images { get; set; } = default!;
    }
}

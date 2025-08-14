namespace ShopHubBackend.Core.Interfaces
{
    public interface IUnitOfWork
    {
        ICategoryRepository CategoryRepository { get; }
        IProductRepository ProductRepository { get; }
        IImageRepository ImageRepository { get; }
    }
}

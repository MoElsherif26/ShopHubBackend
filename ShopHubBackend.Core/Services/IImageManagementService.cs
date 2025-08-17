using Microsoft.AspNetCore.Http;
namespace ShopHubBackend.Core.Services
{
    public interface IImageManagementService
    {
        public Task<List<string>> AddImagesAsync(List<IFormFile> images, string src);
        public void DeleteImageAsync(string src);
    }
}

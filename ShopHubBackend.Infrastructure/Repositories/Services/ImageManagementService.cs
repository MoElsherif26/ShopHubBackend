using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.FileProviders;
using ShopHubBackend.Core.Services;

namespace ShopHubBackend.Infrastructure.Repositories.Services
{
    public class ImageManagementService : IImageManagementService
    {
        private readonly IFileProvider _fileProvider;
        public ImageManagementService(IFileProvider fileProvider)
        {
            _fileProvider = fileProvider;
        }
        public async Task<List<string>> AddImagesAsync(List<IFormFile> images, string src)
        {
            var saveImagesSrc = new List<string>();
            var imageDirectory = Path.Combine("wwwroot", "Images", src);
            if (!Directory.Exists(imageDirectory))
            {
                Directory.CreateDirectory(imageDirectory);
            }
            foreach (var image in images)
            {
                if (image.Length > 0)
                {

                    string imagePath = Path.Combine(imageDirectory, image.FileName);

                    using (var stream = new FileStream(imagePath, FileMode.Create))
                    {
                        await image.CopyToAsync(stream);
                        saveImagesSrc.Add(imagePath);
                    }
                }
            }
            return saveImagesSrc;
        }

        public void DeleteImageAsync(string src)
        {
            var info = _fileProvider.GetFileInfo(src);
            string? root = info.PhysicalPath;
            if (root != null)
            {
                File.Delete(root);
            }
        }
    }
}

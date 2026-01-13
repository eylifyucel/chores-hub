using ChoresHub.Application.Interfaces;
using ChoresHub.Infrastructure.Options;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.Extensions.Options;

namespace ChoresHub.Infrastructure.Services
{
    public class CloudinaryProfileImageStore : IProfileImageStore
    {
        private readonly Cloudinary _cloudinary;

        public CloudinaryProfileImageStore(IOptions<CloudinarySettings> options)
        {
            var settings = options.Value;
            _cloudinary = new Cloudinary(new Account(
                settings.CloudName, settings.ApiKey, settings.ApiSecret));
        }

        public async Task<string?> UploadAsync(Stream fileStream, string fileName)
        {
            var uploadParams = new ImageUploadParams
            {
                File = new FileDescription(fileName, fileStream),
                Folder = "chores_hub"
            };
            var result = await _cloudinary.UploadAsync(uploadParams);
            return result.SecureUrl?.ToString();
        }
    }

}
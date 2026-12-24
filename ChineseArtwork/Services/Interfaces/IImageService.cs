using ChineseArtwork.Models;

namespace ChineseArtwork.Services.Interfaces
{
    public interface IImageService
    {
        Task<ImageResponseModel> SaveImageAsync(ImageUploadRequest request);
    }
}

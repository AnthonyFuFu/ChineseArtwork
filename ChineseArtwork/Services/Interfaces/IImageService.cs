using ChineseArtwork.Models;

namespace ChineseArtwork.Services.Interfaces
{
    public interface IImageService
    {
        /// <summary>檢查上傳的檔案能不能當圖片使用；可以時回傳 null，否則回傳原因</summary>
        Task<string?> FindProblemAsync(IFormFile file);

        /// <summary>存到 /upload/images/{folder}/{name}{副檔名}，回傳網址路徑；不會覆蓋既有檔案</summary>
        Task<string> StoreAsync(IFormFile file, string folder, string name);

        Task<ImageResponseModel> SaveImageAsync(ImageUploadRequest request);
    }
}

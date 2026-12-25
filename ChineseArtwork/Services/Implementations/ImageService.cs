using Microsoft.AspNetCore.Hosting;
using ChineseArtwork.Models;
using ChineseArtwork.Utils;
using ChineseArtwork.Services.Interfaces;
using SixLabors.ImageSharp;

namespace ChineseArtwork.Services.Implementations
{

    public class ImageService : IImageService
    {
        private const long MaxBytes = 5 * 1024 * 1024;
        private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".gif", ".webp"];

        private readonly IWebHostEnvironment _environment;

        public ImageService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public async Task<string?> FindProblemAsync(IFormFile file)
        {
            if (file.Length == 0) return "檔案是空的";
            if (file.Length > MaxBytes) return "圖片不能超過 5 MB";
            if (!AllowedExtensions.Contains(Path.GetExtension(file.FileName).ToLowerInvariant()))
                return "只接受 JPG、PNG、GIF 與 WebP 圖片";
            try
            {
                await using var stream = file.OpenReadStream();
                return await Image.IdentifyAsync(stream) == null ? "檔案內容不是圖片" : null;
            }
            catch (ImageFormatException)
            {
                return "檔案內容不是圖片";
            }
        }

        public async Task<string> StoreAsync(IFormFile file, string folder, string name)
        {
            var directory = Path.Combine(_environment.WebRootPath, "upload", "images", folder);
            Directory.CreateDirectory(directory);
            var fileName = name + Path.GetExtension(file.FileName).ToLowerInvariant();
            await using var stream = new FileStream(Path.Combine(directory, fileName), FileMode.CreateNew);
            await file.CopyToAsync(stream);
            return $"/upload/images/{folder}/{fileName}";
        }

        public async Task<ImageResponseModel> SaveImageAsync(ImageUploadRequest request)
        {
            var tableName = request.TableName; // 例如: artwork、user
            var uploadFolder = Path.Combine(_environment.WebRootPath, "upload", "images", tableName);
            var cacheFolder = Path.Combine(_environment.WebRootPath, "upload", "images", "cache", tableName);

            // 確保目錄存在
            Directory.CreateDirectory(uploadFolder);
            Directory.CreateDirectory(cacheFolder);

            // 原圖路徑
            var originalFilePath = Path.Combine(uploadFolder, request.File.FileName);

            // 保存原圖
            using (var stream = new FileStream(originalFilePath, FileMode.Create))
            {
                await request.File.CopyToAsync(stream);
            }

            // 壓縮圖路徑
            var compressedFileName = Path.GetFileNameWithoutExtension(request.File.FileName) + "_compressed.jpg";
            var compressedFilePath = Path.Combine(cacheFolder, compressedFileName);

            // 壓縮圖片並保存
            ImageUtils.CompressImage(originalFilePath, compressedFilePath);

            // 組合路徑
            var originalUrl = $"/upload/images/{tableName}/{request.File.FileName}";
            var compressedUrl = $"/upload/images/cache/{tableName}/{compressedFileName}";

            return new ImageResponseModel
            {
                OriginalUrl = originalUrl,
                CompressedUrl = compressedUrl
            };
        }
    }
}

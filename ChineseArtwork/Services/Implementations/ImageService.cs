using Microsoft.AspNetCore.Hosting;
using ChineseArtwork.Models;
using ChineseArtwork.Utils;
using ChineseArtwork.Services.Interfaces;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.Processing;
using System.Text.RegularExpressions;

namespace ChineseArtwork.Services.Implementations
{

    public class ImageService : IImageService
    {
        private const long MaxBytes = 5 * 1024 * 1024;

        /// <summary>解壓縮後的上限（約 2500 萬像素），避免很小的檔案撐爆記憶體</summary>
        private const long MaxPixels = 25_000_000;
        private const int ResizedSide = 600;
        private const int PhotoSide = 1600;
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
                var info = await Image.IdentifyAsync(ImageUtils.UploadFormats, stream);
                if (info == null) return "檔案內容不是圖片";
                return (long)info.Width * info.Height > MaxPixels ? "圖片的尺寸太大，請先縮小" : null;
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

        public Task<string> StoreResizedAsync(IFormFile file, string folder) =>
            StoreCleanAsync(file, folder, ResizedSide, new PngEncoder(), "png");

        public Task<string> StorePhotoAsync(IFormFile file, string folder) =>
            StoreCleanAsync(file, folder, PhotoSide, new JpegEncoder { Quality = 86 }, "jpg");

        private async Task<string> StoreCleanAsync(IFormFile file, string folder, int side, IImageEncoder encoder, string extension)
        {
            await using var stream = file.OpenReadStream();
            using var image = await Image.LoadAsync(ImageUtils.UploadFormats, stream);
            image.Mutate(context => context.AutoOrient());
            if (Math.Max(image.Width, image.Height) > side)
                image.Mutate(context => context.Resize(new ResizeOptions { Mode = ResizeMode.Max, Size = new Size(side) }));
            image.Metadata.ExifProfile = null; // 手機照片可能帶有拍攝地點
            image.Metadata.XmpProfile = null;

            var directory = Path.Combine(_environment.WebRootPath, "upload", "images", folder);
            Directory.CreateDirectory(directory);
            var fileName = $"{Guid.NewGuid():N}.{extension}";
            if (extension == "jpg") image.Mutate(context => context.BackgroundColor(Color.White)); // JPEG 沒有透明
            await image.SaveAsync(Path.Combine(directory, fileName), encoder);
            return $"/upload/images/{folder}/{fileName}";
        }

        public void DeleteResized(string? path, string folder)
        {
            if (path == null || !Regex.IsMatch(path, $@"\A/upload/images/{folder}/[0-9a-f]{{32}}\.png\z")) return;
            File.Delete(Path.Combine(_environment.WebRootPath, path.TrimStart('/')));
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

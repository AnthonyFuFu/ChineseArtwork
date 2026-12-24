using System.Text.RegularExpressions;
using ChineseArtwork.Models;
using ChineseArtwork.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SixLabors.ImageSharp;

namespace ChineseArtwork.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // 須先登入後台
    public class ImageController : ControllerBase
    {
        private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".gif", ".webp"];

        private readonly IImageService _imageService;

        public ImageController(IImageService imageService)
        {
            _imageService = imageService;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> UploadImage([FromForm] ImageUploadRequest request)
        {
            if (request.File == null || request.File.Length == 0)
                return BadRequest("A file must be provided.");

            // TableName 與檔名會組成存檔路徑，不允許跳到其他資料夾
            if (!Regex.IsMatch(request.TableName, @"\A[A-Za-z0-9_]+\z"))
                return BadRequest("Invalid table name.");
            var fileName = request.File.FileName;
            if (fileName.IndexOfAny(['/', '\\']) >= 0
                || !AllowedExtensions.Contains(Path.GetExtension(fileName).ToLowerInvariant()))
                return BadRequest("Only jpg, png, gif and webp images are allowed.");

            try
            {
                await using var stream = request.File.OpenReadStream();
                if (await Image.IdentifyAsync(stream) == null) // 確認內容真的是圖片
                    return BadRequest("The file is not a valid image.");
            }
            catch (ImageFormatException)
            {
                return BadRequest("The file is not a valid image.");
            }

            var result = await _imageService.SaveImageAsync(request);
            return Ok(result); // 回傳圖片的壓縮圖片 URL 和原圖 URL
        }
    }
}

using System.Text.RegularExpressions;
using ChineseArtwork.Models;
using ChineseArtwork.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChineseArtwork.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // 須先登入後台
    public class ImageController : ControllerBase
    {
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
            if (request.File.FileName.IndexOfAny(['/', '\\']) >= 0)
                return BadRequest("Invalid file name.");
            if (await _imageService.FindProblemAsync(request.File) is { } problem)
                return BadRequest(problem);

            var result = await _imageService.SaveImageAsync(request);
            return Ok(result); // 回傳圖片的壓縮圖片 URL 和原圖 URL
        }
    }
}

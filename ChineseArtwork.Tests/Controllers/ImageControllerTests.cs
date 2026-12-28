using System.Net;
using ChineseArtwork.Controllers;
using ChineseArtwork.Models;
using ChineseArtwork.Services.Interfaces;
using ChineseArtwork.Tests.Support;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace ChineseArtwork.Tests.Controllers;

public class ImageControllerTests : ApiTest
{
    private readonly Mock<IImageService> _images = new();

    private Task<IActionResult> UploadAsync(IFormFile file, string table = "artwork") =>
        new ImageController(_images.Object).UploadImage(new ImageUploadRequest { TableName = table, File = file });

    [Fact(DisplayName = "沒有登入後台時回 401；前台會員的 Token 也不能使用")]
    public async Task Upload_NotAdmin_ReturnsUnauthorized()
    {
        Assert.Equal(HttpStatusCode.Unauthorized, (await CreateClient().PostAsync("/api/image/upload", null)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await CreateClient(Add(TestData.Member())).PostAsync("/api/image/upload", null)).StatusCode);
    }

    [Theory(DisplayName = "資料夾或檔名想跳到其他位置時拒絕，不寫入檔案")]
    [InlineData("../secret", "a.png")]
    [InlineData("artwork", "../a.png")]
    [InlineData("artwork", "a\\b.png")]
    public async Task Upload_PathTraversal_IsRejected(string table, string fileName)
    {
        Assert.IsType<BadRequestObjectResult>(await UploadAsync(TestData.File(TestData.Png(), fileName), table));
        _images.Verify(i => i.SaveImageAsync(It.IsAny<ImageUploadRequest>()), Times.Never);
    }

    [Fact(DisplayName = "空檔案或不是圖片時說明原因")]
    public async Task Upload_InvalidFile_IsRejected()
    {
        _images.Setup(i => i.FindProblemAsync(It.IsAny<IFormFile>())).ReturnsAsync("檔案內容不是圖片");

        Assert.IsType<BadRequestObjectResult>(await UploadAsync(TestData.File([])));
        Assert.Equal("檔案內容不是圖片", Assert.IsType<BadRequestObjectResult>(await UploadAsync(TestData.File([1, 2, 3]))).Value);
    }

    [Fact(DisplayName = "成功時回傳原圖與縮圖的網址")]
    public async Task Upload_Valid_ReturnsUrls()
    {
        var saved = new ImageResponseModel { OriginalUrl = "/a.png", CompressedUrl = "/a.jpg" };
        _images.Setup(i => i.SaveImageAsync(It.IsAny<ImageUploadRequest>())).ReturnsAsync(saved);

        Assert.Same(saved, Assert.IsType<OkObjectResult>(await UploadAsync(TestData.File(TestData.Png()))).Value);
    }
}

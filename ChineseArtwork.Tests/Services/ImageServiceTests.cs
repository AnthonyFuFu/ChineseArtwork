using ChineseArtwork.Models;
using ChineseArtwork.Services.Implementations;
using ChineseArtwork.Tests.Support;
using ChineseArtwork.Utils;
using Microsoft.AspNetCore.Hosting;
using Moq;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace ChineseArtwork.Tests.Services;

public sealed class ImageServiceTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("image-service-tests-").FullName;
    private readonly ImageService _images;

    public ImageServiceTests()
    {
        var environment = new Mock<IWebHostEnvironment>();
        environment.Setup(e => e.WebRootPath).Returns(_root);
        _images = new ImageService(environment.Object);
    }

    public void Dispose() => Directory.Delete(_root, true);

    private string PathOf(string url) => Path.Combine(_root, url.TrimStart('/'));

    [Fact(DisplayName = "正常的圖片沒有問題")]
    public async Task FindProblem_Valid_ReturnsNull() => Assert.Null(await _images.FindProblemAsync(TestData.File(TestData.Png())));

    [Fact(DisplayName = "空檔案、太大、格式不對或內容不是圖片時說明原因")]
    public async Task FindProblem_Invalid_ReturnsReason()
    {
        Assert.Contains("空的", await _images.FindProblemAsync(TestData.File([])));
        Assert.Contains("5 MB", await _images.FindProblemAsync(TestData.File(new byte[5 * 1024 * 1024 + 1])));
        Assert.Contains("只接受", await _images.FindProblemAsync(TestData.File(TestData.Png(), "page.html")));
        Assert.Contains("不是圖片", await _images.FindProblemAsync(TestData.File("<script>"u8.ToArray())));
        Assert.Contains("尺寸太大", await _images.FindProblemAsync(TestData.File(TestData.Png(5001, 5000))));
    }

    [Theory(DisplayName = "JPG、PNG、GIF 與 WebP 都可以上傳")]
    [InlineData("photo.jpg")]
    [InlineData("photo.png")]
    [InlineData("photo.gif")]
    [InlineData("photo.webp")]
    public async Task AllowedFormats_CanBeStored(string name)
    {
        var file = TestData.File(Encode(name), name);

        Assert.Null(await _images.FindProblemAsync(file));
        Assert.True(File.Exists(PathOf(await _images.StorePhotoAsync(file, "artwork"))));
    }

    [Theory(DisplayName = "其他格式改了副檔名也不會被解讀")]
    [InlineData("photo.tiff")]
    [InlineData("photo.bmp")]
    [InlineData("photo.tga")]
    public async Task OtherFormats_RenamedToJpg_AreRejected(string actual)
    {
        var content = Encode(actual);

        Assert.Contains("不是圖片", await _images.FindProblemAsync(TestData.File(content, "photo.jpg")));
        await Assert.ThrowsAsync<UnknownImageFormatException>(() => _images.StorePhotoAsync(TestData.File(content, "photo.jpg"), "artwork"));
    }

    private static byte[] Encode(string name)
    {
        using var image = new Image<Rgba32>(20, 10);
        using var stream = new MemoryStream();
        image.Save(stream, Configuration.Default.ImageFormatsManager.FindEncoder(Configuration.Default.ImageFormatsManager.FindFormatByFileExtension(Path.GetExtension(name))));
        return stream.ToArray();
    }

    [Fact(DisplayName = "依指定的名稱存檔，不覆蓋已有的檔案")]
    public async Task Store_ExistingName_Throws()
    {
        var url = await _images.StoreAsync(TestData.File(TestData.Png(), "photo.PNG"), "news", "banner");

        Assert.Equal("/upload/images/news/banner.png", url);
        Assert.True(File.Exists(PathOf(url)));
        await Assert.ThrowsAsync<IOException>(() => _images.StoreAsync(TestData.File(TestData.Png()), "news", "banner"));
    }

    [Theory(DisplayName = "太大的圖片等比例縮小，小圖維持原尺寸")]
    [InlineData(1200, 600, 600, 300)]
    [InlineData(20, 10, 20, 10)]
    public async Task StoreResized_KeepsRatio(int width, int height, int expectedWidth, int expectedHeight)
    {
        var url = await _images.StoreResizedAsync(TestData.File(TestData.Png(width, height)), "account");

        using var saved = Image.Load(PathOf(url));
        Assert.Equal((expectedWidth, expectedHeight), (saved.Width, saved.Height));
        Assert.EndsWith(".png", url);
    }

    [Fact(DisplayName = "照片存成 JPG，最長邊 1600")]
    public async Task StorePhoto_SavesJpeg()
    {
        var url = await _images.StorePhotoAsync(TestData.File(TestData.Png(2000, 1000)), "artwork");

        using var saved = Image.Load(PathOf(url));
        Assert.Equal((1600, 800), (saved.Width, saved.Height));
        Assert.EndsWith(".jpg", url);
    }

    [Fact(DisplayName = "只刪除自己產生的檔案，其他路徑一律不動")]
    public async Task DeleteResized_OnlyGeneratedFiles()
    {
        var url = await _images.StoreResizedAsync(TestData.File(TestData.Png()), "account");
        var other = await _images.StoreAsync(TestData.File(TestData.Png()), "account", "keep");

        _images.DeleteResized(null, "account");
        _images.DeleteResized(other, "account");
        _images.DeleteResized("/upload/images/account/../account/keep.png", "account");
        _images.DeleteResized(url, "account");

        Assert.True(File.Exists(PathOf(other)));
        Assert.False(File.Exists(PathOf(url)));
    }

    [Fact(DisplayName = "後台上傳：保存原圖並產生寬 300 的縮圖")]
    public async Task SaveImage_CreatesCompressedCopy()
    {
        var result = await _images.SaveImageAsync(new ImageUploadRequest { TableName = "artwork", File = TestData.File(TestData.Png(900, 300), "a.png") });

        Assert.Equal("/upload/images/artwork/a.png", result.OriginalUrl);
        using var compressed = Image.Load(PathOf(result.CompressedUrl));
        Assert.Equal((300, 100), (compressed.Width, compressed.Height));
    }

    [Theory(DisplayName = "縮圖的寬度與品質要在範圍內")]
    [InlineData(0, 75)]
    [InlineData(300, 0)]
    [InlineData(300, 101)]
    public void CompressImage_InvalidArguments_Throws(int width, int quality) =>
        Assert.Throws<ArgumentException>(() => ImageUtils.CompressImage("in.png", "out.jpg", width, quality));
}

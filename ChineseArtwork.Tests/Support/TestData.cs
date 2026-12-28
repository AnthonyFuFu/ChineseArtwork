using ChineseArtwork.Models;
using ChineseArtwork.Services.Implementations;
using Microsoft.AspNetCore.Http;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace ChineseArtwork.Tests.Support;

/// <summary>填好必填欄位的測試資料</summary>
public static class TestData
{
    public const string Password = "correct-horse";

    private static readonly string PasswordHash = new PasswordService().HashPassword(Password);

    public static Member Member(string account = "amy_01") => new()
    {
        MemAccount = account, MemPassword = PasswordHash, MemName = "林小晴", MemEmail = $"{account}@example.com", MemStatus = 1, MemVerificationStatus = 1
    };

    public static Artist Artist(string account = "artist_01") => new()
    {
        ArtAccount = account, ArtPassword = PasswordHash, ArtName = "王墨", ArtPhone = "0912345678", ArtEmail = $"{account}@example.com", ArtStatus = 1, ArtIsPublic = 1
    };

    public static Category Category(string name = "書法", string code = "calligraphy") => new() { CatName = name, CatKeyword = name, CatCode = code, CatStatus = 1 };

    public static Style Style(Category category, string name = "楷書") => new() { Cat = category, StyleName = name, StyleKeyword = name, StyleStatus = 1 };

    public static Artwork Artwork(Artist artist, Style style, string title = "蘭亭序") => new()
    {
        ArtId = artist.ArtId, Cat = style.Cat, Style = style, AwTitle = title, AwDescription = "說明", AwPrice = 3000, AwStatus = 1, AwIsForSale = 1
    };

    public static byte[] Png(int width = 20, int height = 10)
    {
        using var image = new Image<Rgba32>(width, height);
        using var stream = new MemoryStream();
        image.SaveAsPng(stream);
        return stream.ToArray();
    }

    public static IFormFile File(byte[] content, string name = "photo.png") =>
        new FormFile(new MemoryStream(content), 0, content.Length, "file", name) { Headers = new HeaderDictionary() };
}

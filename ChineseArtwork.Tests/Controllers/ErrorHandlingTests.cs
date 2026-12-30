using System.Net;
using ChineseArtwork.Tests.Support;
using Microsoft.EntityFrameworkCore;

namespace ChineseArtwork.Tests.Controllers;

/// <summary>未預期的錯誤：API 回傳固定格式的 JSON</summary>
public class ErrorHandlingTests : ApiTest
{
    private const string Origin = "https://front.example";

    [Fact(DisplayName = "API 出現未預期的錯誤：回 500 與 message，不透露原因，跨網域的前端也讀得到")]
    public async Task Api_ReturnsMessage()
    {
        Factory.Settings["Cors:AllowedOrigins"] = Origin;
        BreakDatabase();
        var client = CreateClient();
        client.DefaultRequestHeaders.Add("Origin", Origin);

        var response = await client.GetAsync("/api/news");

        var body = await ReadAsync(response, HttpStatusCode.InternalServerError);
        Assert.Equal("系統忙碌中，請稍後再試", MessageOf(body));
        Assert.Single(body.EnumerateObject());
        Assert.Equal([Origin], response.Headers.GetValues("Access-Control-Allow-Origin"));
    }

    private void BreakDatabase()
    {
        using var context = Factory.CreateContext();
        context.Database.ExecuteSqlRaw("DROP TABLE news");
    }
}

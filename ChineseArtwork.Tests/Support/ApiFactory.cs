using ChineseArtwork.Models;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace ChineseArtwork.Tests.Support;

/// <summary>在記憶體中啟動整個網站：資料庫換成 SQLite，圖片存到暫存資料夾，對外的 HTTP 請求交給 OutgoingHttp</summary>
public class ApiFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection = TestContext.OpenConnection();

    public ApiFactory()
    {
        using var context = CreateContext();
        context.Database.EnsureCreated();
    }

    /// <summary>額外的設定；要在第一次建立 Client 之前加入</summary>
    public Dictionary<string, string> Settings { get; } = [];

    public string WebRoot { get; } = Directory.CreateTempSubdirectory("chinese-artwork-tests-").FullName;

    /// <summary>取代對外的 HTTP 連線（例如向 Google 換取身分）</summary>
    public Func<HttpRequestMessage, HttpResponseMessage> OutgoingHttp { get; set; } =
        _ => throw new InvalidOperationException("測試不應該連線到外部網站");

    public ChineseArtworkContext CreateContext() => TestContext.Create(_connection);

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseWebRoot(WebRoot);
        foreach (var (key, value) in Settings) builder.UseSetting(key, value);
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<ChineseArtworkContext>>();
            services.RemoveAll<ChineseArtworkContext>();
            services.AddScoped(_ => CreateContext());
            services.AddDataProtection().UseEphemeralDataProtectionProvider();
            services.ConfigureHttpClientDefaults(http => http.ConfigurePrimaryHttpMessageHandler(() => new StubHandler(this)));
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (!disposing) return;
        _connection.Dispose();
        if (Directory.Exists(WebRoot)) Directory.Delete(WebRoot, true);
    }

    private class StubHandler(ApiFactory factory) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(factory.OutgoingHttp(request));
    }
}

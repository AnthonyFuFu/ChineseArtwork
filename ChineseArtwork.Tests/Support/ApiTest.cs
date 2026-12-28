using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using ChineseArtwork.Models;
using ChineseArtwork.Services;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace ChineseArtwork.Tests.Support;

/// <summary>API 測試的共用部分；每個測試都有自己的網站與資料庫，互不影響</summary>
public abstract class ApiTest : IDisposable
{
    protected ApiFactory Factory { get; } = new();

    /// <summary>沒有登入的 Client；不會自動跟隨轉址</summary>
    protected HttpClient CreateClient() => Factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

    /// <summary>已經登入的 Client</summary>
    protected HttpClient CreateClient(ISiteAccount account)
    {
        var client = CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Factory.Services.GetRequiredService<SiteTokens>().Issue(account));
        return client;
    }

    /// <summary>存入測試資料並原樣回傳，存檔後主鍵會有值</summary>
    protected T Add<T>(T entity) where T : class
    {
        using var context = Factory.CreateContext();
        context.Add(entity);
        context.SaveChanges();
        return entity;
    }

    protected T Query<T>(Func<ChineseArtworkContext, T> query)
    {
        using var context = Factory.CreateContext();
        return query(context);
    }

    protected static async Task<JsonElement> GetJsonAsync(HttpClient client, string url) => await client.GetFromJsonAsync<JsonElement>(url);

    /// <summary>確認狀態碼並讀取回應內容</summary>
    protected static async Task<JsonElement> ReadAsync(HttpResponseMessage response, HttpStatusCode expected = HttpStatusCode.OK)
    {
        var body = await response.Content.ReadAsStringAsync();
        Assert.True(expected == response.StatusCode, $"預期 {expected}，實際 {response.StatusCode}：{body}");
        return JsonDocument.Parse(body).RootElement;
    }

    protected static string? MessageOf(JsonElement body) => body.GetProperty("message").GetString();

    public void Dispose()
    {
        Factory.Dispose();
        GC.SuppressFinalize(this);
    }
}

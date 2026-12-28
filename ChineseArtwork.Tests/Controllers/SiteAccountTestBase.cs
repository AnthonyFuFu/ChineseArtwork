using System.Net.Http.Json;
using System.Text.RegularExpressions;
using ChineseArtwork.Tests.Support;

namespace ChineseArtwork.Tests.Controllers;

/// <summary>帳號 API 測試的共用部分：使用只在本機收信的 SMTP 伺服器</summary>
public abstract class SiteAccountTestBase : ApiTest, IDisposable
{
    protected FakeSmtpServer Smtp { get; } = new();

    protected SiteAccountTestBase()
    {
        Factory.Settings["Mail:Host"] = "127.0.0.1";
        Factory.Settings["Mail:Port"] = Smtp.Port.ToString();
        Factory.Settings["Mail:User"] = "noreply@example.com";
        Factory.Settings["Mail:Password"] = "test";
        Factory.Settings["Mail:Ssl"] = "false";
    }

    protected Task<HttpResponseMessage> PostAsync(string path, object body) => CreateClient().PostAsJsonAsync("/api/account/" + path, body);

    protected async Task<string> ReceiveCodeAsync() => Regex.Match((await Smtp.NextAsync()).Body, "[0-9]{6}").Value;

    protected static string WrongCode(string code) => code == "000000" ? "000001" : "000000";

    void IDisposable.Dispose()
    {
        Smtp.Dispose();
        Dispose();
        GC.SuppressFinalize(this);
    }
}

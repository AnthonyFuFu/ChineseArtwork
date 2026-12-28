using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using ChineseArtwork.Tests.Support;
using Microsoft.AspNetCore.WebUtilities;

namespace ChineseArtwork.Tests.Controllers;

/// <summary>Google 登入（OAuth 2.0）；向 Google 換取身分的請求由測試回應，不會真的連線</summary>
public class SiteAccountGoogleTests : ApiTest
{
    private const string Verifier = "verifier-generated-by-the-front-end";
    private static readonly string Challenge = WebEncoders.Base64UrlEncode(SHA256.HashData(Encoding.UTF8.GetBytes(Verifier)));

    private readonly Dictionary<string, object> _claims = new()
    {
        ["aud"] = "client-id", ["iss"] = "https://accounts.google.com", ["sub"] = "google-1", ["email"] = "amy@example.com",
        ["email_verified"] = true, ["name"] = "Amy", ["exp"] = DateTimeOffset.UtcNow.AddMinutes(5).ToUnixTimeSeconds()
    };

    public SiteAccountGoogleTests()
    {
        Factory.Settings["Google:ClientId"] = "client-id";
        Factory.Settings["Google:ClientSecret"] = "client-secret";
        Factory.Settings["Site:Url"] = "https://site.example";
        Factory.OutgoingHttp = _ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = JsonContent.Create(new { id_token = $"header.{WebEncoders.Base64UrlEncode(JsonSerializer.SerializeToUtf8Bytes(_claims))}.signature" })
        };
    }

    private static string? QueryOf(string url, string name) =>
        QueryHelpers.ParseQuery(url[(url.IndexOf('?') + 1)..]).TryGetValue(name, out var value) ? value.ToString() : null;

    /// <summary>走完開始登入到 Google 返回，回傳最後要前往的前台網址</summary>
    private async Task<string> SignInAtGoogleAsync(string client = "web", string code = "code")
    {
        var http = CreateClient();
        var start = await http.GetAsync($"/api/account/google/start?client={client}&challenge={Challenge}");
        Assert.Equal(HttpStatusCode.Redirect, start.StatusCode);
        var google = start.Headers.Location!.OriginalString;
        _claims.TryAdd("nonce", QueryOf(google, "nonce")!);
        var back = await http.GetAsync($"/api/account/google/callback?code={code}&state={Uri.EscapeDataString(QueryOf(google, "state")!)}");
        Assert.Equal(HttpStatusCode.Redirect, back.StatusCode);
        return back.Headers.Location!.OriginalString;
    }

    private async Task<string> TicketAsync() => QueryOf(await SignInAtGoogleAsync(), "google")!;

    private Task<HttpResponseMessage> PostAsync(string path, object body) => CreateClient().PostAsJsonAsync("/api/account/" + path, body);

    private static object Form(string ticket, string verifier = Verifier, string password = TestData.Password) => new
    {
        ticket, verifier, account = "amy_01", password, name = "林小晴", gender = "f", phone = "0912345678", birthday = "1990-01-01", email = "ignored@example.com"
    };

    [Fact(DisplayName = "第一次使用：帶回 Google 的資料，註冊後直接登入，信箱以 Google 的為準")]
    public async Task NewUser_CanRegister()
    {
        var ticket = await TicketAsync();
        var user = await ReadAsync(await PostAsync("google", new { ticket, verifier = Verifier }));
        Assert.Equal("Amy", user.GetProperty("name").GetString());
        Assert.False(user.TryGetProperty("token", out _));

        var body = await ReadAsync(await PostAsync("google/register", Form(ticket)));

        Assert.NotEmpty(body.GetProperty("token").GetString()!);
        var member = Query(db => db.Members.Single());
        Assert.Equal(("amy@example.com", "google-1", 1), (member.MemEmail, member.MemGoogleUid, member.MemVerificationStatus));
        await ReadAsync(await PostAsync("google/register", Form(ticket)), HttpStatusCode.Conflict);
    }

    [Theory(DisplayName = "已經註冊過：直接登入，停用的帳號不行")]
    [InlineData(1, HttpStatusCode.OK)]
    [InlineData(0, HttpStatusCode.Forbidden)]
    public async Task ExistingUser_SignsIn(int status, HttpStatusCode expected)
    {
        var member = TestData.Member();
        member.MemGoogleUid = "google-1";
        member.MemStatus = status;
        Add(member);

        await ReadAsync(await PostAsync("google", new { ticket = await TicketAsync(), verifier = Verifier }), expected);
    }

    [Fact(DisplayName = "信箱已經用密碼註冊過時，不能用 Google 接手帳號")]
    public async Task EmailAlreadyRegistered_ReturnsConflict()
    {
        var member = TestData.Member();
        member.MemEmail = "amy@example.com";
        Add(member);

        await ReadAsync(await PostAsync("google", new { ticket = await TicketAsync(), verifier = Verifier }), HttpStatusCode.Conflict);
    }

    [Fact(DisplayName = "只攔到 ticket、沒有 verifier 時不能使用")]
    public async Task StolenTicket_IsRejected()
    {
        var ticket = await TicketAsync();

        await ReadAsync(await PostAsync("google", new { ticket, verifier = "other" }), HttpStatusCode.BadRequest);
        await ReadAsync(await PostAsync("google", new { ticket = "forged", verifier = Verifier }), HttpStatusCode.BadRequest);
        await ReadAsync(await PostAsync("google/register", Form(ticket, "other")), HttpStatusCode.BadRequest);
        await ReadAsync(await PostAsync("google/register", Form(ticket, password: "short")), HttpStatusCode.BadRequest);
    }

    [Theory(DisplayName = "Google 回傳的身分不可信時登入失敗")]
    [InlineData("aud", "other-client")]
    [InlineData("iss", "https://evil.example")]
    [InlineData("nonce", "replayed")]
    [InlineData("exp", 1)]
    [InlineData("email_verified", false)]
    public async Task UntrustedClaims_AreRejected(string claim, object value)
    {
        _claims[claim] = value;

        Assert.Equal("failed", QueryOf(await SignInAtGoogleAsync(), "google_error"));
    }

    [Fact(DisplayName = "完成後回到網站或 App；使用者取消或 Google 拒絕時帶回原因")]
    public async Task Callback_ReturnsToClient()
    {
        Assert.StartsWith("https://site.example/register?google=", await SignInAtGoogleAsync());
        Assert.StartsWith("com.anthonyfu.moshanhe://google?google_error=cancelled", await SignInAtGoogleAsync("app", code: ""));

        Factory.OutgoingHttp = _ => new HttpResponseMessage(HttpStatusCode.BadRequest);
        Assert.Equal("failed", QueryOf(await SignInAtGoogleAsync(), "google_error"));
    }

    [Fact(DisplayName = "開始登入時沒有 challenge，或返回時的 state 不是我們發出的")]
    public async Task InvalidStartOrState_ReturnsBadRequest()
    {
        Assert.Equal(HttpStatusCode.BadRequest, (await CreateClient().GetAsync("/api/account/google/start?client=web")).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await CreateClient().GetAsync("/api/account/google/callback?code=c&state=forged")).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await CreateClient().GetAsync("/api/account/google/callback?code=c")).StatusCode);
    }

    [Fact(DisplayName = "只開放已經設定好的註冊方式")]
    public async Task Options_DependOnSettings()
    {
        var options = await GetJsonAsync(CreateClient(), "/api/account/options");
        Assert.True(options.GetProperty("google").GetBoolean());
        Assert.False(options.GetProperty("email").GetBoolean());
    }

    [Fact(DisplayName = "沒有設定 Google 時回 503")]
    public async Task NotConfigured_ReturnsUnavailable()
    {
        Factory.Settings.Remove("Google:ClientSecret");

        Assert.Equal(HttpStatusCode.ServiceUnavailable, (await CreateClient().GetAsync($"/api/account/google/start?challenge={Challenge}")).StatusCode);
    }
}

using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using ChineseArtwork.Models;
using ChineseArtwork.Tests.Support;

namespace ChineseArtwork.Tests.Controllers;

/// <summary>登入、個人資料與圖片</summary>
public class SiteAccountLoginTests : SiteAccountTestBase
{
    private Task<HttpResponseMessage> LoginAsync(string account, string password) => PostAsync("login", new { account, password });

    [Theory(DisplayName = "會員與藝術家都可以登入，拿到的 Token 可以讀取自己的資料")]
    [InlineData("member")]
    [InlineData("artist")]
    public async Task Login_Correct_ReturnsUsableToken(string kind)
    {
        ISiteAccount account = kind == "member" ? Add(TestData.Member()) : Add(TestData.Artist());

        var body = await ReadAsync(await LoginAsync($" {account.Account} ", TestData.Password));

        Assert.Equal(kind, body.GetProperty("profile").GetProperty("kind").GetString());
        Assert.False(body.GetProperty("profile").TryGetProperty("password", out _));
        var client = CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", body.GetProperty("token").GetString());
        Assert.Equal(account.Account, (await GetJsonAsync(client, "/api/account")).GetProperty("account").GetString());
    }

    [Fact(DisplayName = "帳號不存在、密碼錯誤與停用的帳號都回同樣的訊息")]
    public async Task Login_Wrong_ReturnsUnauthorized()
    {
        Add(TestData.Member());
        var disabled = TestData.Member("disabled");
        disabled.MemStatus = 0;
        Add(disabled);

        foreach (var (account, password) in new[] { ("nobody", TestData.Password), ("amy_01", "wrong"), ("disabled", TestData.Password) })
            Assert.Equal("帳號或密碼錯誤", MessageOf(await ReadAsync(await LoginAsync(account, password), HttpStatusCode.Unauthorized)));
    }

    [Fact(DisplayName = "還沒有驗證信箱時回 403，並提示要驗證")]
    public async Task Login_Unverified_ReturnsForbidden()
    {
        var member = TestData.Member();
        member.MemVerificationStatus = 0;
        Add(member);

        var body = await ReadAsync(await LoginAsync("amy_01", TestData.Password), HttpStatusCode.Forbidden);

        Assert.True(body.GetProperty("needsVerification").GetBoolean());
    }

    [Fact(DisplayName = "連續輸錯 10 次後，密碼正確也要等一段時間")]
    public async Task Login_TooManyFailures_ReturnsTooManyRequests()
    {
        Add(TestData.Member());
        for (var i = 0; i < 10; i++) await ReadAsync(await LoginAsync("amy_01", "wrong"), HttpStatusCode.Unauthorized);

        await ReadAsync(await LoginAsync("AMY_01", TestData.Password), HttpStatusCode.TooManyRequests);
    }

    [Fact(DisplayName = "早期的明文密碼在登入後改存雜湊")]
    public async Task Login_PlainTextPassword_IsUpgraded()
    {
        var member = TestData.Member();
        member.MemPassword = "old-plain";
        Add(member);

        await ReadAsync(await LoginAsync("amy_01", "old-plain"));

        Assert.Contains(':', Query(db => db.Members.Single().MemPassword));
        await ReadAsync(await LoginAsync("amy_01", "old-plain"));
    }

    [Fact(DisplayName = "沒有登入、Token 不正確、停用或換過密碼時回 401")]
    public async Task Get_InvalidToken_ReturnsUnauthorized()
    {
        var member = Add(TestData.Member());
        var client = CreateClient(member);
        var forged = CreateClient();
        forged.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "forged");
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/account")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await CreateClient().GetAsync("/api/account")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await forged.GetAsync("/api/account")).StatusCode);

        using (var db = Factory.CreateContext())
        {
            db.Members.Single().MemPassword = "changed";
            db.SaveChanges();
        }

        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/account")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PutAsJsonAsync("/api/account", new { name = "新名字", email = "a@b.co" })).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.DeleteAsync("/api/account/images/avatar")).StatusCode);
    }

    [Fact(DisplayName = "會員可以改姓名與信箱，舊的驗證碼會作廢")]
    public async Task Update_Member_ChangesNameAndEmail()
    {
        var member = TestData.Member();
        member.MemVerificationCode = "1|hash";
        Add(member);

        var body = await ReadAsync(await CreateClient(member).PutAsJsonAsync("/api/account", new { name = " 新名字 ", email = "new@example.com" }));

        Assert.Equal("新名字", body.GetProperty("name").GetString());
        Assert.Equal("new@example.com", body.GetProperty("email").GetString());
        Assert.Null(Query(db => db.Members.Single().MemVerificationCode));
    }

    [Fact(DisplayName = "藝術家的姓名不能自己改")]
    public async Task Update_Artist_KeepsName()
    {
        var artist = Add(TestData.Artist());

        var body = await ReadAsync(await CreateClient(artist).PutAsJsonAsync("/api/account", new { name = "別的名字", email = "new@example.com" }));

        Assert.Equal("王墨", body.GetProperty("name").GetString());
    }

    [Theory(DisplayName = "個人資料不正確時拒絕")]
    [InlineData("", "a@b.co", HttpStatusCode.BadRequest)]
    [InlineData("林小晴", "not-mail", HttpStatusCode.BadRequest)]
    [InlineData("林小晴", "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa@example.com", HttpStatusCode.BadRequest)]
    [InlineData("林小晴", "other@example.com", HttpStatusCode.Conflict)]
    public async Task Update_Invalid_IsRejected(string name, string email, HttpStatusCode expected)
    {
        var member = Add(TestData.Member());
        Add(TestData.Member("other"));

        await ReadAsync(await CreateClient(member).PutAsJsonAsync("/api/account", new { name, email }), expected);
    }

    private static MultipartFormDataContent Upload(byte[] content, string name = "photo.png") => new() { { new ByteArrayContent(content), "file", name } };

    [Fact(DisplayName = "上傳頭像會取代並刪除舊的檔案，移除後欄位清空")]
    public async Task Images_ReplaceAndRemove()
    {
        var client = CreateClient(Add(TestData.Member()));

        var first = (await ReadAsync(await client.PutAsync("/api/account/images/avatar", Upload(TestData.Png())))).GetProperty("avatarUrl").GetString()!;
        var second = (await ReadAsync(await client.PutAsync("/api/account/images/avatar", Upload(TestData.Png())))).GetProperty("avatarUrl").GetString()!;

        Assert.False(File.Exists(Path.Combine(Factory.WebRoot, first.TrimStart('/'))));
        Assert.True(File.Exists(Path.Combine(Factory.WebRoot, second.TrimStart('/'))));
        var removed = await ReadAsync(await client.DeleteAsync("/api/account/images/avatar"));
        Assert.Null(removed.GetProperty("avatarUrl").GetString());
        Assert.False(File.Exists(Path.Combine(Factory.WebRoot, second.TrimStart('/'))));
    }

    [Theory(DisplayName = "四種印章各自存到自己的欄位，會員與藝術家都可以使用")]
    [InlineData("opening")]
    [InlineData("corner")]
    [InlineData("studio")]
    [InlineData("name")]
    public async Task Images_Seals_AreSeparate(string slot)
    {
        foreach (var account in new ISiteAccount[] { Add(TestData.Member()), Add(TestData.Artist()) })
        {
            var body = await ReadAsync(await CreateClient(account).PutAsync($"/api/account/images/{slot}", Upload(TestData.Png())));

            var filled = body.GetProperty("seals").EnumerateObject().Where(s => s.Value.GetString() != null).Select(s => s.Name);
            Assert.Equal([slot], filled);
        }
    }

    [Fact(DisplayName = "不是圖片的檔案與不存在的欄位")]
    public async Task Images_Invalid_IsRejected()
    {
        var client = CreateClient(Add(TestData.Member()));

        await ReadAsync(await client.PutAsync("/api/account/images/avatar", Upload("<script>"u8.ToArray())), HttpStatusCode.BadRequest);
        Assert.Equal(HttpStatusCode.NotFound, (await client.PutAsync("/api/account/images/unknown", Upload(TestData.Png()))).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.DeleteAsync("/api/account/images/unknown")).StatusCode);
    }
}

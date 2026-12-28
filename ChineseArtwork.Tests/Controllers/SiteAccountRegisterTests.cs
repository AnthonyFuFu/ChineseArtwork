using System.Net;
using ChineseArtwork.Models;
using ChineseArtwork.Tests.Support;

namespace ChineseArtwork.Tests.Controllers;

/// <summary>以信箱註冊、驗證與忘記密碼</summary>
public class SiteAccountRegisterTests : SiteAccountTestBase
{
    private static object Form(string account = "amy_01", string email = "amy@example.com", string password = TestData.Password) => new
    {
        account, password, email, name = "林小晴", gender = "f", phone = "0912345678", birthday = "1990-01-01"
    };

    private static object Code(string code, string account = "amy_01") => new { account, password = TestData.Password, code };

    [Fact(DisplayName = "註冊、收到驗證碼、驗證後開通並登入")]
    public async Task Register_ThenVerify_SignsIn()
    {
        Assert.Equal("amy@example.com", (await ReadAsync(await PostAsync("register", Form()))).GetProperty("email").GetString());
        var code = await ReceiveCodeAsync();

        Assert.Equal("驗證碼不正確", MessageOf(await ReadAsync(await PostAsync("verify", Code(WrongCode(code))), HttpStatusCode.BadRequest)));
        var body = await ReadAsync(await PostAsync("verify", Code(code)));

        Assert.NotEmpty(body.GetProperty("token").GetString()!);
        var member = Query(db => db.Members.Single());
        Assert.Equal(1, member.MemVerificationStatus);
        Assert.Null(member.MemVerificationCode);
        await ReadAsync(await PostAsync("login", new { account = "amy_01", password = TestData.Password }));
    }

    [Fact(DisplayName = "資料不正確時說明原因，不寄信也不建立會員")]
    public async Task Register_Invalid_ReturnsBadRequest()
    {
        await ReadAsync(await PostAsync("register", Form(password: "short")), HttpStatusCode.BadRequest);

        Assert.Equal(0, Query(db => db.Members.Count()));
        Assert.Equal(0, Smtp.WaitingCount);
    }

    [Fact(DisplayName = "帳號或信箱已經有人使用（包含藝術家的帳號）")]
    public async Task Register_Taken_ReturnsConflict()
    {
        Add(TestData.Member());
        Add(TestData.Artist());

        await ReadAsync(await PostAsync("register", Form("amy_01", "new@example.com")), HttpStatusCode.Conflict);
        await ReadAsync(await PostAsync("register", Form("artist_01", "new@example.com")), HttpStatusCode.Conflict);
        var body = await ReadAsync(await PostAsync("register", Form("new_account", "amy_01@example.com")), HttpStatusCode.Conflict);
        Assert.Contains("電子郵件已經註冊過", MessageOf(body));
    }

    [Fact(DisplayName = "還沒開通的註冊：同一個人改填信箱可以取代，其他人不行")]
    public async Task Register_Pending_OnlySamePersonCanReplace()
    {
        await ReadAsync(await PostAsync("register", Form(email: "typo@example.com")));

        await ReadAsync(await PostAsync("register", Form(email: "other@example.com", password: "someone-else")), HttpStatusCode.Conflict);
        await ReadAsync(await PostAsync("register", Form(email: "amy@example.com")));

        Assert.Equal("amy@example.com", Query(db => db.Members.Single().MemEmail));
    }

    [Fact(DisplayName = "寄信失敗時不建立會員")]
    public async Task Register_MailFails_CreatesNothing()
    {
        Smtp.Rejects = true;

        await ReadAsync(await PostAsync("register", Form()), HttpStatusCode.ServiceUnavailable);

        Assert.Equal(0, Query(db => db.Members.Count()));
    }

    private Member AddPending(string? code)
    {
        var member = TestData.Member();
        member.MemVerificationStatus = 0;
        member.MemVerificationCode = code;
        return Add(member);
    }

    [Fact(DisplayName = "驗證碼過期，或猜錯太多次")]
    public async Task Verify_ExpiredOrTooManyTries_IsRejected()
    {
        AddPending("1|hash");

        Assert.Contains("過期", MessageOf(await ReadAsync(await PostAsync("verify", Code("123456")), HttpStatusCode.BadRequest)));
        for (var i = 0; i < 9; i++) await PostAsync("verify", Code("123456"));
        await ReadAsync(await PostAsync("verify", Code("123456")), HttpStatusCode.TooManyRequests);
    }

    [Fact(DisplayName = "密碼錯誤時不能驗證，也不能要求重寄")]
    public async Task VerifyAndResend_WrongPassword_ReturnsUnauthorized()
    {
        AddPending(null);

        await ReadAsync(await PostAsync("verify", new { account = "amy_01", password = "wrong", code = "123456" }), HttpStatusCode.Unauthorized);
        await ReadAsync(await PostAsync("verify/resend", new { account = "amy_01", password = "wrong" }), HttpStatusCode.Unauthorized);
    }

    [Fact(DisplayName = "重寄驗證碼：新的可以使用，一分鐘內不能再寄")]
    public async Task Resend_SendsNewCode()
    {
        AddPending("1|hash");
        var login = new { account = "amy_01", password = TestData.Password };

        await ReadAsync(await PostAsync("verify/resend", login));
        await ReadAsync(await PostAsync("verify/resend", login), HttpStatusCode.TooManyRequests);
        await ReadAsync(await PostAsync("verify", Code(await ReceiveCodeAsync())));

        Assert.Contains("已經開通", MessageOf(await ReadAsync(await PostAsync("verify/resend", login), HttpStatusCode.BadRequest)));
    }

    [Fact(DisplayName = "忘記密碼：以驗證碼設定新密碼，舊密碼與其他裝置的登入都失效")]
    public async Task Reset_CorrectCode_ChangesPassword()
    {
        var member = Add(TestData.Member());
        var otherDevice = CreateClient(member);

        await ReadAsync(await PostAsync("password/forgot", new { email = member.MemEmail }));
        var code = await ReceiveCodeAsync();
        await ReadAsync(await PostAsync("password/reset", new { email = member.MemEmail, code = WrongCode(code), password = "new-password" }), HttpStatusCode.BadRequest);
        await ReadAsync(await PostAsync("password/reset", new { email = member.MemEmail, code, password = "new-password" }));

        Assert.Equal(HttpStatusCode.Unauthorized, (await otherDevice.GetAsync("/api/account")).StatusCode);
        await ReadAsync(await PostAsync("login", new { account = "amy_01", password = TestData.Password }), HttpStatusCode.Unauthorized);
        await ReadAsync(await PostAsync("login", new { account = "amy_01", password = "new-password" }));
        // 驗證碼只能用一次
        await ReadAsync(await PostAsync("password/reset", new { email = member.MemEmail, code, password = "another-one" }), HttpStatusCode.BadRequest);
    }

    [Fact(DisplayName = "忘記密碼：藝術家與沒有註冊的信箱不能使用，新密碼太短也不行")]
    public async Task Reset_NotAllowed_IsRejected()
    {
        var artist = Add(TestData.Artist());

        await ReadAsync(await PostAsync("password/forgot", new { email = artist.ArtEmail }), HttpStatusCode.NotFound);
        await ReadAsync(await PostAsync("password/reset", new { email = artist.ArtEmail, code = "123456", password = "new-password" }), HttpStatusCode.NotFound);
        await ReadAsync(await PostAsync("password/reset", new { email = artist.ArtEmail, code = "123456", password = "short" }), HttpStatusCode.BadRequest);
    }
}

using System.Text.RegularExpressions;
using ChineseArtwork.Services;
using ChineseArtwork.Services.Implementations;
using ChineseArtwork.Tests.Support;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;

namespace ChineseArtwork.Tests.Services;

public sealed class EmailVerificationTests : IDisposable
{
    private readonly FakeSmtpServer _smtp = new();
    private readonly PasswordService _passwords = new();

    public void Dispose() => _smtp.Dispose();

    private EmailVerification Create(bool isMailReady = true)
    {
        var settings = new Dictionary<string, string?>
        {
            ["Mail:Host"] = isMailReady ? "127.0.0.1" : null, ["Mail:Port"] = _smtp.Port.ToString(),
            ["Mail:User"] = "noreply@example.com", ["Mail:Password"] = "test", ["Mail:Ssl"] = "false"
        };
        var mailer = new Mailer(new ConfigurationBuilder().AddInMemoryCollection(settings).Build());
        return new EmailVerification(_passwords, mailer, new AttemptLimiter(new MemoryCache(new MemoryCacheOptions())), NullLogger<EmailVerification>.Instance);
    }

    [Fact(DisplayName = "寄出六位數驗證碼，資料庫只存雜湊")]
    public async Task Send_StoresHashedCode()
    {
        var verification = Create();
        var member = TestData.Member();

        Assert.Null(await verification.SendAsync(member, "10.0.0.1", default));

        var mail = await _smtp.NextAsync();
        var code = Regex.Match(mail.Body, "[0-9]{6}").Value;
        Assert.Equal(member.MemEmail, mail.To);
        Assert.DoesNotContain(code, member.MemVerificationCode!.Split(':')[^1]);
        Assert.True(verification.Matches(member, $" {code} "));
        Assert.False(verification.Matches(member, code == "000000" ? "000001" : "000000"));
        Assert.False(verification.Matches(member, null));
    }

    [Theory(DisplayName = "信的內容依用途不同")]
    [InlineData(0, "帳號就會開通")]
    [InlineData(1, "就能設定新的密碼")]
    public async Task Send_BodyDependsOnPurpose(int verificationStatus, string expected)
    {
        var member = TestData.Member();
        member.MemVerificationStatus = verificationStatus;

        await Create().SendAsync(member, null, default);

        Assert.Contains(expected, (await _smtp.NextAsync()).Body);
    }

    [Fact(DisplayName = "同一個信箱一分鐘內不能重寄")]
    public async Task Send_TooSoon_ReturnsTooManyRequests()
    {
        var verification = Create();
        await verification.SendAsync(TestData.Member(), null, default);

        Assert.Equal(429, (await verification.SendAsync(TestData.Member(), null, default))?.Status);
    }

    [Fact(DisplayName = "同一個 IP 一小時最多寄 10 封")]
    public async Task Send_SameIp_IsLimited()
    {
        var verification = Create();
        for (var i = 0; i < 10; i++) Assert.Null(await verification.SendAsync(TestData.Member($"user_{i}"), "10.0.0.1", default));

        Assert.Equal(429, (await verification.SendAsync(TestData.Member("user_10"), "10.0.0.1", default))?.Status);
        Assert.Null(await verification.SendAsync(TestData.Member("user_11"), "10.0.0.2", default));
    }

    [Fact(DisplayName = "還沒有設定寄信時回 503")]
    public async Task Send_NotConfigured_ReturnsUnavailable() =>
        Assert.Equal(503, (await Create(isMailReady: false).SendAsync(TestData.Member(), null, default))?.Status);

    [Fact(DisplayName = "寄送失敗時不留下驗證碼，修正後可以立刻重試")]
    public async Task Send_Rejected_CanRetry()
    {
        var verification = Create();
        var member = TestData.Member();
        _smtp.Rejects = true;
        Assert.Equal(503, (await verification.SendAsync(member, null, default))?.Status);
        Assert.Null(member.MemVerificationCode);

        _smtp.Rejects = false;
        Assert.Null(await verification.SendAsync(member, null, default));
    }

    [Fact(DisplayName = "過期或沒有驗證碼時不通過")]
    public void Matches_Expired_ReturnsFalse()
    {
        var verification = Create();
        var member = TestData.Member();
        Assert.True(verification.IsExpired(member));

        member.MemVerificationCode = $"{DateTimeOffset.UtcNow.AddSeconds(-5).ToUnixTimeSeconds()}|{_passwords.HashPassword("123456")}";
        Assert.False(verification.Matches(member, "123456"));
    }
}

using ChineseArtwork.Services.Implementations;

namespace ChineseArtwork.Tests.Services;

public class PasswordServiceTests
{
    private readonly PasswordService _passwords = new();

    [Fact(DisplayName = "雜湊後可以驗證，而且看不出原本的密碼")]
    public void HashPassword_CanBeVerified()
    {
        var hash = _passwords.HashPassword("secret-123");

        Assert.DoesNotContain("secret-123", hash);
        Assert.True(_passwords.VerifyPassword(hash, "secret-123"));
        Assert.False(_passwords.VerifyPassword(hash, "Secret-123"));
    }

    [Fact(DisplayName = "同樣的密碼每次的雜湊都不同")]
    public void HashPassword_UsesRandomSalt() => Assert.NotEqual(_passwords.HashPassword("secret-123"), _passwords.HashPassword("secret-123"));

    [Theory(DisplayName = "早期的明文資料可以比對，空白的一律不通過")]
    [InlineData("plain", "plain", true)]
    [InlineData("plain", "other", false)]
    [InlineData("", "", false)]
    [InlineData(null, "", false)]
    public void VerifyPassword_LegacyData(string? stored, string password, bool expected) => Assert.Equal(expected, _passwords.VerifyPassword(stored!, password));
}

using ChineseArtwork.Services;

namespace ChineseArtwork.Tests.Services;

public class RegistrationTests
{
    private static Registration Valid() => new()
    {
        Account = " amy_01 ", Password = "correct-horse", Name = "林小晴", Gender = "f", Phone = "0912-345-678",
        Email = "amy@example.com", Birthday = new DateOnly(1990, 1, 1), Address = "  "
    };

    [Fact(DisplayName = "資料正確時沒有問題，並去除前後空白")]
    public void FindProblem_Valid_ReturnsNull()
    {
        var form = Valid();

        Assert.Null(form.FindProblem());
        Assert.Equal("amy_01", form.Account);
        Assert.Null(form.Address);
    }

    public static TheoryData<string, Action<Registration>> Invalid => new()
    {
        { "帳號", f => f.Account = null },
        { "帳號", f => f.Account = "amy" },
        { "帳號", f => f.Account = "林小晴晴" },
        { "密碼至少", f => f.Password = "short" },
        { "密碼最多", f => f.Password = new string('a', 101) },
        { "請輸入姓名", f => f.Name = " " },
        { "姓名最多", f => f.Name = new string('林', 46) },
        { "性別", f => f.Gender = "x" },
        { "生日", f => f.Birthday = null },
        { "生日", f => f.Birthday = DateOnly.FromDateTime(DateTime.Now).AddDays(1) },
        { "生日", f => f.Birthday = new DateOnly(1800, 1, 1) },
        { "電話", f => f.Phone = "abc" },
        { "有效的電子郵件", f => f.Email = "not-mail" },
        { "有效的電子郵件", f => f.Email = "a@b.co\nBcc: x@y.co" },
        { "電子郵件最多", f => f.Email = new string('a', 50) + "@example.com" },
        { "地址", f => f.Address = new string('路', 101) }
    };

    [Theory(DisplayName = "有問題時說明是哪一欄")]
    [MemberData(nameof(Invalid))]
    public void FindProblem_Invalid_ReturnsReason(string expected, Action<Registration> change)
    {
        var form = Valid();
        change(form);

        Assert.Contains(expected, form.FindProblem());
    }

    [Fact(DisplayName = "轉成會員：存的是雜湊，信箱預設還沒驗證")]
    public void ToMember_CopiesFields()
    {
        var form = Valid();
        form.FindProblem();

        var member = form.ToMember("hash");

        Assert.Equal(("amy_01", "hash", "amy@example.com"), (member.MemAccount, member.MemPassword, member.MemEmail));
        Assert.Equal((1, 0), (member.MemStatus, member.MemVerificationStatus));
    }
}

using ChineseArtwork.Utils;

namespace ChineseArtwork.Tests.Utils;

public class TextUtilsTests
{
    [Theory(DisplayName = "農曆月份的寫法")]
    [InlineData(1, "一月")]
    [InlineData(10, "十月")]
    [InlineData(11, "十一月")]
    [InlineData(12, "十二月")]
    public void Month_ReturnsChineseName(int month, string expected) => Assert.Equal(expected, LunarDate.Month(month));

    [Theory(DisplayName = "農曆日期的寫法")]
    [InlineData(1, "初一")]
    [InlineData(10, "初十")]
    [InlineData(15, "十五")]
    [InlineData(20, "二十")]
    [InlineData(24, "廿四")]
    [InlineData(30, "三十")]
    public void Day_ReturnsChineseName(int day, string expected) => Assert.Equal(expected, LunarDate.Day(day));

    [Theory(DisplayName = "只取出漢字，包含擴充區的罕用字")]
    [InlineData("山河，abc 123！", "山|河")]
    [InlineData("〇𠀀", "〇|𠀀")]
    [InlineData("", "")]
    [InlineData(null, "")]
    public void Characters_ReturnsHanOnly(string? text, string expected) => Assert.Equal(expected, string.Join('|', HanText.Characters(text)));
}

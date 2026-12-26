namespace ChineseArtwork.Utils
{
    /// <summary>農曆日期的寫法</summary>
    public static class LunarDate
    {
        private const string Digits = "一二三四五六七八九十";

        /// <summary>1 → 一月，12 → 十二月</summary>
        public static string Month(int month) => (month <= 10 ? $"{Digits[month - 1]}" : $"十{Digits[month - 11]}") + "月";

        /// <summary>1 → 初一，15 → 十五，24 → 廿四</summary>
        public static string Day(int day) => day switch
        {
            <= 10 => $"初{Digits[day - 1]}",
            < 20 => $"十{Digits[day - 11]}",
            20 => "二十",
            < 30 => $"廿{Digits[day - 21]}",
            _ => "三十"
        };
    }
}

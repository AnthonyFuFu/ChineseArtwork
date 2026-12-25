using System.Text;

namespace ChineseArtwork.Utils
{
    /// <summary>從一段文字取出漢字；標點、英數與空白不算</summary>
    public static class HanText
    {
        public static IEnumerable<string> Characters(string? text) =>
            (text ?? "").EnumerateRunes().Where(IsHan).Select(rune => rune.ToString());

        private static bool IsHan(Rune rune) => rune.Value is
            0x3007 or (>= 0x3400 and <= 0x9FFF) or (>= 0xF900 and <= 0xFAFF) or (>= 0x20000 and <= 0x323AF);
    }
}

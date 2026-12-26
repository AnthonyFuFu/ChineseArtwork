using System.Net.Mail;
using System.Text.RegularExpressions;
using ChineseArtwork.Models;

namespace ChineseArtwork.Services
{
    /// <summary>註冊表單。除了地址都是必填；頭像在開通後到個人資料頁上傳。</summary>
    public partial class Registration
    {
        public const int MinPassword = 8;

        public string? Account { get; set; }
        public string? Password { get; set; }
        public string? Name { get; set; }
        /// <summary>m 或 f</summary>
        public string? Gender { get; set; }
        public string? Phone { get; set; }
        /// <summary>用 Google 註冊時不看這一欄，以 Google 確認過的為準</summary>
        public string? Email { get; set; }
        public DateOnly? Birthday { get; set; }
        public string? Address { get; set; }

        /// <summary>第一個有問題的欄位的說明；都沒問題時為 null</summary>
        public string? FindProblem()
        {
            Account = Account?.Trim();
            Name = Name?.Trim();
            Phone = Phone?.Trim();
            Email = Email?.Trim();
            Address = string.IsNullOrWhiteSpace(Address) ? null : Address.Trim();
            var today = DateOnly.FromDateTime(DateTime.Now);
            if (Account == null || !AccountPattern().IsMatch(Account)) return "帳號請用 4 到 30 個英文、數字、底線或小數點";
            if (FindPasswordProblem(Password) is { } problem) return problem;
            if (string.IsNullOrEmpty(Name)) return "請輸入姓名";
            if (Name.Length > 45) return "姓名最多 45 個字";
            if (Gender is not ("m" or "f")) return "請選擇性別";
            if (Birthday == null || Birthday > today || Birthday < today.AddYears(-120)) return "請輸入正確的生日";
            if (Phone == null || !PhonePattern().IsMatch(Phone)) return "請輸入正確的電話";
            if (!IsEmail(Email)) return "請輸入有效的電子郵件";
            if (Email!.Length > 50) return "電子郵件最多 50 個字";
            if (Address?.Length > 100) return "地址最多 100 個字";
            return null;
        }

        public static string? FindPasswordProblem(string? password) =>
            password == null || password.Length < MinPassword ? $"密碼至少 {MinPassword} 個字"
            : password.Length > 100 ? "密碼最多 100 個字"
            : null;

        public Member ToMember(string passwordHash) => new()
        {
            MemAccount = Account!,
            MemPassword = passwordHash,
            MemName = Name!,
            MemGender = Gender,
            MemPhone = Phone,
            MemEmail = Email!,
            MemBirthday = Birthday,
            MemAddress = Address,
            MemStatus = 1
        };

        private static bool IsEmail(string? value) =>
            value != null && EmailPattern().IsMatch(value) && MailAddress.TryCreate(value, out var address) && address.Address == value;

        [GeneratedRegex(@"^[A-Za-z0-9_.]{4,30}\z")]
        private static partial Regex AccountPattern();

        [GeneratedRegex(@"^\+?[0-9][0-9() -]{6,17}[0-9]\z")]
        private static partial Regex PhonePattern();

        [GeneratedRegex(@"^[!-~]+@[A-Za-z0-9-]+(\.[A-Za-z0-9-]+)+\z")]
        private static partial Regex EmailPattern();
    }
}

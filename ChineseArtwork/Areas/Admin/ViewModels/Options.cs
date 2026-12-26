using ChineseArtwork.Utils;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ChineseArtwork.Areas.Admin.ViewModels
{
    /// <summary>代碼欄位的選項；下拉選單與列表的文字都從這裡取</summary>
    public static class Options
    {
        public static readonly SelectListItem[] Gender = [new("男", "m"), new("女", "f")];
        public static readonly SelectListItem[] Enabled = [new("啟用", "1"), new("停用", "0")];
        public static readonly SelectListItem[] Verified = [new("已驗證", "1"), new("還沒驗證", "0")];
        public static readonly SelectListItem[] Published = [new("上架", "1"), new("下架", "0")];
        public static readonly SelectListItem[] Sale = [new("販售中", "1"), new("只展示", "0"), new("已售出", "2")];
        public static readonly SelectListItem[] Resident = [new("不公開", "0"), new("公開，會員可以聯絡我", "1")];
        public static readonly SelectListItem[] Handled = [new("還沒處理", "0"), new("已處理", "1")];
        public static readonly SelectListItem[] FeedbackType = [new("問題", "problem"), new("建議", "suggestion"), new("帳號", "account"), new("其他", "other")];
        public static readonly SelectListItem[] Source = [new("網站", "web"), new("iOS App", "ios"), new("Android App", "android")];
        public static readonly SelectListItem[] Period = [new("古代", "ancient"), new("近現代", "modern"), new("當代", "contemporary")];
        public static readonly SelectListItem[] NewsType = [new("消息", "news"), new("活動", "event"), new("展覽", "exhibition"), new("更新", "update")];
        public static readonly SelectListItem[] Alignment = [new("靠左", "left"), new("置中", "center"), new("靠右", "right")];
        public static readonly SelectListItem[] AliasType = [new("月份", "月份"), new("季節", "季節"), new("紀日", "紀日"), new("節氣", "節氣"), new("其他", "其他")];
        public static readonly SelectListItem[] Months = [.. Enumerable.Range(1, 12).Select(m => new SelectListItem(LunarDate.Month(m), m.ToString()))];

        public static string Label(this SelectListItem[] options, object? value) =>
            options.FirstOrDefault(o => string.Equals(o.Value, value?.ToString(), StringComparison.OrdinalIgnoreCase))?.Text ?? "—";
    }
}

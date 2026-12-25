using System.ComponentModel.DataAnnotations;

namespace ChineseArtwork.Areas.Admin.ViewModels
{
    public class PasswordViewModel
    {
        [Required(ErrorMessage = "請輸入目前的密碼")]
        public string Current { get; set; } = "";

        [Required(ErrorMessage = "請輸入新密碼"), MinLength(10, ErrorMessage = "至少 10 個字")]
        public string New { get; set; } = "";

        [Compare(nameof(New), ErrorMessage = "兩次輸入的新密碼不一樣")]
        public string Confirm { get; set; } = "";
    }
}

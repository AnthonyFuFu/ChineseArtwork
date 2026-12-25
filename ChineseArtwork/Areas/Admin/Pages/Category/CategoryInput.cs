using System.ComponentModel.DataAnnotations;

namespace ChineseArtwork.Areas.Admin.Pages.Categories
{
    /// <summary>表單可以填的欄位；不直接繫結 Category，表單就改不到其他欄位</summary>
    public class CategoryInput
    {
        [Display(Name = "名稱"), Required(ErrorMessage = "必填"), StringLength(30, ErrorMessage = "最多 30 個字")]
        public string Name { get; set; } = "";
    }

    /// <summary>代碼用在前台網址，只有新增時能填</summary>
    public class NewCategoryInput : CategoryInput
    {
        [Display(Name = "代碼"), Required(ErrorMessage = "必填"), StringLength(20, ErrorMessage = "最多 20 個字")]
        [RegularExpression("^[a-z][a-z-]*$", ErrorMessage = "請用小寫英文，例如 painting")]
        public string Code { get; set; } = "";
    }
}

using ChineseArtwork.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.TagHelpers;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.EntityFrameworkCore;

namespace ChineseArtwork.Areas.Admin.TagHelpers
{
    /// <summary>
    /// 表單的一列：標題、輸入框、說明與錯誤訊息。必填與長度取自資料庫欄位的定義，畫面不必再寫一次。
    /// </summary>
    /// <example>&lt;field for="PoetryTitle" label="標題" /&gt;</example>
    [HtmlTargetElement("field", Attributes = "for", TagStructure = TagStructure.WithoutEndTag)]
    public class FieldTagHelper(ChineseArtworkContext context, IHtmlGenerator html) : TagHelper
    {
        public required ModelExpression For { get; set; }
        public required string Label { get; set; }
        public string? Hint { get; set; }
        public string? Placeholder { get; set; }
        /// <summary>text、textarea、number、email、date、datetime-local；有 Items 時為下拉選單</summary>
        public string Type { get; set; } = "text";
        public int Rows { get; set; } = 5;
        public IEnumerable<SelectListItem>? Items { get; set; }
        /// <summary>下拉選單第一個空白選項的文字</summary>
        public string? Empty { get; set; }

        [ViewContext, HtmlAttributeNotBound]
        public ViewContext ViewContext { get; set; } = null!;

        public override void Process(TagHelperContext tag, TagHelperOutput output)
        {
            var name = For.Metadata.PropertyName!; // 模型可能包在別的物件裡，表單欄位只用屬性名稱
            var column = context.Model.FindEntityType(For.Metadata.ContainerType!)?.FindProperty(name);
            var isRequired = column is { IsNullable: false };
            var attributes = new Dictionary<string, object?>();
            if (isRequired) attributes["required"] = "required";
            if (column?.GetMaxLength() is { } max && Items == null) attributes["maxlength"] = max;
            if (column?.ClrType == typeof(decimal)) attributes["step"] = "any"; // 金額可以有小數
            if (Placeholder != null) attributes["placeholder"] = Placeholder;
            if (Hint != null) attributes["aria-describedby"] = name + "-hint";

            TagBuilder input;
            if (Items != null)
            {
                input = html.GenerateSelect(ViewContext, For.ModelExplorer, Empty, name, Items, false, attributes);
            }
            else if (Type == "textarea")
            {
                input = html.GenerateTextArea(ViewContext, For.ModelExplorer, name, Rows, 0, attributes);
                input.Attributes.Remove("cols");
            }
            else
            {
                attributes["type"] = Type;
                var format = Type switch { "date" => "{0:yyyy-MM-dd}", "datetime-local" => "{0:yyyy-MM-ddTHH:mm}", _ => null };
                input = html.GenerateTextBox(ViewContext, For.ModelExplorer, name, For.Model, format, attributes);
            }

            output.TagName = "div";
            output.TagMode = TagMode.StartTagAndEndTag;
            output.AddClass("field", System.Text.Encodings.Web.HtmlEncoder.Default);
            var label = new TagBuilder("label");
            label.Attributes["for"] = name;
            label.InnerHtml.Append(Label);
            if (isRequired) label.InnerHtml.AppendHtml("<span class=\"required\" title=\"必填\">*</span>");
            output.Content.AppendHtml(label).AppendHtml(input);
            if (Hint != null)
            {
                var hint = new TagBuilder("p");
                hint.AddCssClass("hint");
                hint.Attributes["id"] = name + "-hint";
                hint.InnerHtml.Append(Hint);
                output.Content.AppendHtml(hint);
            }
            output.Content.AppendHtml(html.GenerateValidationMessage(ViewContext, For.ModelExplorer, name, null, "p", new { @class = "error" }));
        }
    }
}

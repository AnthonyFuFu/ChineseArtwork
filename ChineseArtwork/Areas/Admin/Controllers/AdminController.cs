using ChineseArtwork.Areas.Admin.ViewModels;
using ChineseArtwork.Models;
using ChineseArtwork.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;

namespace ChineseArtwork.Areas.Admin.Controllers
{
    /// <summary>後台各頁共用：登入檢查、表單繫結、分頁與圖片上傳</summary>
    [Area("Admin")]
    [Authorize]
    [AutoValidateAntiforgeryToken]
    public abstract class AdminController(ChineseArtworkContext context) : Controller
    {
        private const int PageSize = 20;

        protected ChineseArtworkContext Db { get; } = context;

        protected string UserName => User.Identity?.Name ?? "admin";

        /// <summary>下一個畫面上方顯示的訊息</summary>
        protected void Notify(string message) => TempData["Message"] = message;

        protected void Warn(string message) => TempData["Warning"] = message;

        /// <summary>
        /// 只把 fields 列出的欄位從表單填進 entity，並依資料庫欄位的定義檢查必填與長度。
        /// </summary>
        protected async Task<bool> BindAsync<T>(T entity, params string[] fields) where T : class
        {
            var values = await CompositeValueProvider.CreateAsync(ControllerContext);
            await TryUpdateModelAsync(entity, "", values, property => fields.Contains(property.PropertyName));
            foreach (var key in ModelState.Keys.Except(fields).ToList()) ModelState.Remove(key);

            var columns = Db.Model.FindEntityType(typeof(T))!;
            foreach (var field in fields)
            {
                var column = columns.FindProperty(field)!;
                var value = column.PropertyInfo!.GetValue(entity);
                if (value is string text)
                {
                    text = text.Replace("\r\n", "\n"); // 瀏覽器送出的換行是 CRLF，資料庫一律存 LF
                    column.PropertyInfo.SetValue(entity, text);
                    if (column.GetMaxLength() is { } max && text.Length > max) ReplaceError(field, $"最多 {max} 個字");
                }
                else if (value is null && !column.IsNullable)
                {
                    ReplaceError(field, "必填");
                }
            }
            return ModelState.IsValid;
        }

        private void ReplaceError(string field, string message)
        {
            ModelState.Remove(field);
            ModelState.AddModelError(field, message);
        }

        protected static async Task<Paged<T>> PageAsync<T>(IQueryable<T> query, int page)
        {
            var total = await query.CountAsync();
            var pages = Math.Max(1, (total + PageSize - 1) / PageSize);
            page = Math.Clamp(page, 1, pages);
            return new(await query.Skip((page - 1) * PageSize).Take(PageSize).ToListAsync(), total, page, pages);
        }

        /// <summary>存下表單的圖片並回傳路徑；沒有選新圖時沿用 current，勾選移除時為 null</summary>
        /// <param name="field">表單欄位名稱，與 _ImageField 的 Name 相同</param>
        protected async Task<string?> StoreImageAsync(IImageService images, string folder, string? current, string field = "image")
        {
            if (Request.Form.Files[field] is not { } file)
                return Request.Form["remove-" + field] == "true" ? null : current;
            if (await images.FindProblemAsync(file) is { } problem)
            {
                ModelState.AddModelError(field, problem);
                return current;
            }
            // 有其他欄位要修正時先不存檔，避免留下用不到的圖片
            return ModelState.IsValid ? await images.StoreAsync(file, folder, Guid.NewGuid().ToString("N")) : current;
        }
    }
}

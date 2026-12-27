using System.Security.Claims;
using ChineseArtwork.Models;
using ChineseArtwork.Services;
using Microsoft.AspNetCore.Mvc;

namespace ChineseArtwork.Areas.Admin.Controllers
{
    /// <summary>登入者自己和會員的對話，與前台的訊息頁是同一份；畫面由 js/admin/messages.js 更新</summary>
    [ResponseCache(NoStore = true)]
    public class MessagesController(ChineseArtworkContext context, ChatService chat) : AdminController(context)
    {
        /// <summary>?room= 開啟指定的對話</summary>
        [HttpGet]
        public async Task<IActionResult> Index() => View(await MeAsync());

        [HttpGet]
        public async Task<IActionResult> Unread() => Json(await chat.UnreadAsync(await MeAsync()));

        [HttpGet]
        public async Task<IActionResult> Rooms() => Json(await chat.RoomsAsync(await MeAsync()));

        [HttpGet]
        public async Task<IActionResult> Room(int id, int? after, int? before) =>
            await chat.MessagesAsync(await MeAsync(), id, after, before) is { } messages ? Json(messages) : NotFound();

        [HttpPost]
        public async Task<IActionResult> Send(int id, string? text)
        {
            var result = await chat.ReplyAsync(await MeAsync(), id, text);
            Response.StatusCode = result.Status;
            return result.Sent != null ? Json(result.Sent) : Json(new { Message = result.Problem });
        }

        /// <summary>帳號停用時，登入檢查（SignedInArtist）已經先擋下</summary>
        private async Task<Artist> MeAsync() => (await Db.Artists.FindAsync(int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!)))!;
    }
}

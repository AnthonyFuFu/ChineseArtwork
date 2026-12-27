using System.ComponentModel.DataAnnotations;
using ChineseArtwork.Models;
using ChineseArtwork.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChineseArtwork.Controllers;

public record ChatMessageRequest(
    [Required(ErrorMessage = "請輸入訊息"), MaxLength(ChatService.MaxText, ErrorMessage = "訊息最多 1000 個字")] string Text, int? ArtworkId);

/// <summary>網站與 App 的對話 API；規則在 ChatService，後台的訊息頁也用同一份</summary>
[Route("api/chat")]
[ApiController]
[Authorize(AuthenticationSchemes = SiteTokens.Scheme)]
[ResponseCache(NoStore = true)]
public class ChatController(ChineseArtworkContext context, ChatService chat) : ControllerBase
{
    [HttpGet("rooms")]
    public async Task<IActionResult> Rooms() =>
        await SiteTokens.FindAsync(context, User) is { } me ? Ok(await chat.RoomsAsync(me)) : Unauthorized();

    [HttpGet("rooms/{id:int}/messages")]
    public async Task<IActionResult> Messages(int id, int? after, int? before)
    {
        if (await SiteTokens.FindAsync(context, User) is not { } me) return Unauthorized();
        return await chat.MessagesAsync(me, id, after, before) is { } messages ? Ok(messages) : NotFound();
    }

    [HttpPost("rooms/{id:int}/messages")]
    public async Task<IActionResult> Reply(int id, ChatMessageRequest request) =>
        await SiteTokens.FindAsync(context, User) is { } me ? Respond(await chat.ReplyAsync(me, id, request.Text, request.ArtworkId)) : Unauthorized();

    [HttpPost("artists/{artistId:int}/messages")]
    public async Task<IActionResult> Contact(int artistId, ChatMessageRequest request) =>
        await SiteTokens.FindAsync(context, User) is { } me ? Respond(await chat.ContactAsync(me, artistId, request.Text, request.ArtworkId)) : Unauthorized();

    private ObjectResult Respond(ChatResult result) =>
        result.Sent != null ? Ok(result.Sent) : StatusCode(result.Status, new { Message = result.Problem });
}

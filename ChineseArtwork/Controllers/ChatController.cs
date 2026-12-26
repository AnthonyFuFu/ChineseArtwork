using System.ComponentModel.DataAnnotations;
using ChineseArtwork.Models;
using ChineseArtwork.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChineseArtwork.Controllers;

public record ChatMessageRequest([Required(ErrorMessage = "請輸入訊息"), MaxLength(1000, ErrorMessage = "訊息最多 1000 個字")] string Text, int? ArtworkId);

/// <summary>會員與駐站藝術家的對話；由會員開始，雙方都在前台閱讀與回覆</summary>
[Route("api/chat")]
[ApiController]
[Authorize(AuthenticationSchemes = SiteTokens.Scheme)]
[ResponseCache(NoStore = true)]
public class ChatController(ChineseArtworkContext context, AttemptLimiter limiter, ChatNotifier notifier) : ControllerBase
{
    private const int FromArtist = 0;
    private const int FromMember = 1;

    /// <summary>一次最多取得的訊息數</summary>
    private const int PageSize = 100;

    /// <summary>自己的所有對話，最近有訊息的在前</summary>
    [HttpGet("rooms")]
    public async Task<IActionResult> Rooms()
    {
        if (await SiteTokens.FindAsync(context, User) is not { } me) return Unauthorized();
        var isArtist = me is Artist;
        var theirs = isArtist ? FromMember : FromArtist;
        var rooms = await RoomsOf(me).Where(r => r.Messages.Any())
            .OrderByDescending(r => r.RoomLastUpdate)
            .Select(r => new
            {
                r.RoomId,
                r.ArtId,
                Name = isArtist ? r.Mem!.MemName : r.Art!.ArtName,
                Avatar = isArtist ? r.Mem!.MemPicture : r.Art!.ArtPicture,
                Last = r.Messages.OrderByDescending(m => m.MsgId).First(),
                Unread = r.Messages.Count(m => m.MsgDirection == theirs && m.MsgId > (isArtist ? r.RoomArtRead : r.RoomMemRead))
            })
            .ToListAsync();
        return Ok(rooms.Select(r => new
        {
            Id = r.RoomId,
            ArtistId = r.ArtId,
            r.Name,
            AvatarUrl = r.Avatar,
            LastText = r.Last.MsgContent,
            LastTime = Milliseconds(r.Last.MsgTime),
            r.Unread
        }));
    }

    /// <summary>取得訊息並標示為已讀</summary>
    /// <param name="after">只要這一則之後的；沒有給時為最近的訊息</param>
    /// <param name="before">只要這一則之前的，用來往前翻</param>
    [HttpGet("rooms/{id:int}/messages")]
    public async Task<IActionResult> Messages(int id, int? after, int? before)
    {
        if (await SiteTokens.FindAsync(context, User) is not { } me) return Unauthorized();
        if (await RoomsOf(me).FirstOrDefaultAsync(r => r.RoomId == id) is not { } room) return NotFound();

        var query = context.Messages.AsNoTracking().Include(m => m.Aw).Where(m => m.RoomId == id);
        var messages = after != null
            ? await query.Where(m => m.MsgId > after).OrderBy(m => m.MsgId).Take(PageSize).ToListAsync()
            : await query.Where(m => before == null || m.MsgId < before).OrderByDescending(m => m.MsgId).Take(PageSize).ToListAsync();
        messages = [.. messages.OrderBy(m => m.MsgId)];
        if (messages.Count > 0) await MarkReadAsync(room, me, messages[^1].MsgId);
        return Ok(messages.Select(m => View(m, me)));
    }

    [HttpPost("rooms/{id:int}/messages")]
    public async Task<IActionResult> Reply(int id, ChatMessageRequest request)
    {
        if (await SiteTokens.FindAsync(context, User) is not { } me) return Unauthorized();
        if (await RoomsOf(me).Include(r => r.Art).Include(r => r.Mem).FirstOrDefaultAsync(r => r.RoomId == id) is not { } room) return NotFound();
        return await SendAsync(room, me, request);
    }

    /// <summary>會員傳訊息給駐站藝術家；第一次會建立對話</summary>
    [HttpPost("artists/{artistId:int}/messages")]
    public async Task<IActionResult> Contact(int artistId, ChatMessageRequest request)
    {
        if (await SiteTokens.FindAsync(context, User) is not { } me) return Unauthorized();
        if (me is not Member member) return Fail(StatusCodes.Status403Forbidden, "請用會員帳號聯絡藝術家");
        var artist = await context.Artists.FirstOrDefaultAsync(a => a.ArtId == artistId && a.ArtStatus == 1);
        if (artist == null) return Fail(StatusCodes.Status404NotFound, "找不到這位藝術家");

        var room = await FindPairAsync(artistId, member.MemId);
        if (room == null)
        {
            if (artist.ArtIsPublic != 1) return Fail(StatusCodes.Status404NotFound, "這位藝術家目前不接受新的訊息");
            if (FindProblem(me, request) is { } problem) return problem;
            room = new ChatRoom { ArtId = artistId, MemId = member.MemId, RoomStatus = 1, RoomLastUpdate = DateTime.Now, Art = artist, Mem = member };
            context.ChatRooms.Add(room);
            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateException) // 同時送出兩次時，對話已經由另一次建立
            {
                context.Entry(room).State = EntityState.Detached;
                room = await FindPairAsync(artistId, member.MemId);
                if (room == null) throw;
            }
            return await StoreAsync(room, me, request);
        }
        return await SendAsync(room, me, request);
    }

    private Task<ChatRoom?> FindPairAsync(int artistId, int memberId) =>
        context.ChatRooms.Include(r => r.Art).Include(r => r.Mem).FirstOrDefaultAsync(r => r.ArtId == artistId && r.MemId == memberId);

    private IQueryable<ChatRoom> RoomsOf(ISiteAccount me) => me is Artist
        ? context.ChatRooms.Where(r => r.ArtId == me.Id && r.MemId != null)
        : context.ChatRooms.Where(r => r.MemId == me.Id && r.ArtId != null);

    private async Task<IActionResult> SendAsync(ChatRoom room, ISiteAccount me, ChatMessageRequest request) =>
        FindProblem(me, request) ?? await StoreAsync(room, me, request);

    private ObjectResult? FindProblem(ISiteAccount me, ChatMessageRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Text)) return Fail(StatusCodes.Status400BadRequest, "請輸入訊息");
        return limiter.TryTake($"chat:{me.Kind}:{me.Id}", 20, TimeSpan.FromMinutes(1))
            ? null
            : Fail(StatusCodes.Status429TooManyRequests, "傳得太快了，請一分鐘後再試");
    }

    private async Task<IActionResult> StoreAsync(ChatRoom room, ISiteAccount me, ChatMessageRequest request)
    {
        var artwork = request.ArtworkId == null ? null : await context.Artworks.FirstOrDefaultAsync(
            w => w.AwId == request.ArtworkId && w.ArtId == room.ArtId && w.AwStatus == 1 && w.AwIsDel == 0);
        if (request.ArtworkId != null && artwork == null) return Fail(StatusCodes.Status404NotFound, "這件作品已經不在展示中");

        var direction = me is Artist ? FromArtist : FromMember;
        var read = me is Artist ? room.RoomMemRead : room.RoomArtRead;
        var isFirstUnread = !await context.Messages.AnyAsync(m => m.RoomId == room.RoomId && m.MsgDirection == direction && m.MsgId > read);
        var message = new Message
        {
            ArtId = room.ArtId!.Value,
            MemId = room.MemId!.Value,
            RoomId = room.RoomId,
            MsgContent = request.Text.Trim(),
            MsgTime = DateTime.Now,
            MsgDirection = direction,
            Aw = artwork
        };
        context.Messages.Add(message);
        room.RoomLastUpdate = message.MsgTime;
        await context.SaveChangesAsync();

        if (isFirstUnread) notifier.Notify(room.RoomId, me.Name, me is Artist ? room.Mem! : room.Art!);
        return Ok(new { RoomId = room.RoomId, Message = View(message, me) });
    }

    private Task MarkReadAsync(ChatRoom room, ISiteAccount me, int last) => me is Artist
        ? context.ChatRooms.Where(r => r.RoomId == room.RoomId && r.RoomArtRead < last).ExecuteUpdateAsync(s => s.SetProperty(r => r.RoomArtRead, last))
        : context.ChatRooms.Where(r => r.RoomId == room.RoomId && r.RoomMemRead < last).ExecuteUpdateAsync(s => s.SetProperty(r => r.RoomMemRead, last));

    private static object View(Message message, ISiteAccount me) => new
    {
        Id = message.MsgId,
        Text = message.MsgContent,
        Time = Milliseconds(message.MsgTime),
        IsMine = message.MsgDirection == (me is Artist ? FromArtist : FromMember),
        Artwork = message.Aw?.AwTitle
    };

    /// <summary>1970 年起的毫秒數，網站與兩個 App 都能直接轉成當地時間</summary>
    private static long Milliseconds(DateTime? time) => new DateTimeOffset(time ?? DateTime.UnixEpoch).ToUnixTimeMilliseconds();

    private ObjectResult Fail(int status, string message) => StatusCode(status, new { Message = message });
}

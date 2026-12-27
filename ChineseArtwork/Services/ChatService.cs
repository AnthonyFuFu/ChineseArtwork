using ChineseArtwork.Models;
using Microsoft.EntityFrameworkCore;

namespace ChineseArtwork.Services
{
    /// <summary>對話清單的一列；Name 與 AvatarUrl 是對方的，LastTime 是 1970 年起的毫秒數</summary>
    public record ChatRoomView(int Id, int? ArtistId, string Name, string? AvatarUrl, string LastText, long LastTime, int Unread);

    /// <summary>一則訊息；Artwork 是詢問的作品名稱，沒有時為 null</summary>
    public record ChatMessageView(int Id, string Text, long Time, bool IsMine, string? Artwork);

    public record ChatSent(int RoomId, ChatMessageView Message);

    /// <summary>送出的結果；沒有成功時 Sent 為 null，Problem 是可以給使用者看的原因</summary>
    public record ChatResult(int Status, string? Problem, ChatSent? Sent = null);

    /// <summary>會員與駐站藝術家的對話，由會員開始；前台的 API 與後台的訊息頁共用</summary>
    public class ChatService(ChineseArtworkContext context, AttemptLimiter limiter, ChatNotifier notifier)
    {
        public const int MaxText = 1000;

        /// <summary>一次最多取得的訊息數</summary>
        public const int PageSize = 100;

        private const int FromArtist = 0;
        private const int FromMember = 1;

        /// <summary>自己的所有對話，最近有訊息的在前</summary>
        public async Task<List<ChatRoomView>> RoomsAsync(ISiteAccount me)
        {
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
            return [.. rooms.Select(r => new ChatRoomView(r.RoomId, r.ArtId, r.Name, r.Avatar, r.Last.MsgContent, Milliseconds(r.Last.MsgTime), r.Unread))];
        }

        /// <summary>所有對話的未讀訊息數</summary>
        public Task<int> UnreadAsync(ISiteAccount me)
        {
            var isArtist = me is Artist;
            var theirs = isArtist ? FromMember : FromArtist;
            return RoomsOf(me).SelectMany(r => r.Messages.Where(m => m.MsgDirection == theirs && m.MsgId > (isArtist ? r.RoomArtRead : r.RoomMemRead))).CountAsync();
        }

        /// <summary>取得訊息並標示為已讀，由舊到新；不是自己的對話時為 null</summary>
        /// <param name="after">只要這一則之後的；沒有給時為最近的訊息</param>
        /// <param name="before">只要這一則之前的，用來往前翻</param>
        public async Task<List<ChatMessageView>?> MessagesAsync(ISiteAccount me, int roomId, int? after, int? before)
        {
            if (!await RoomsOf(me).AnyAsync(r => r.RoomId == roomId)) return null;

            var query = context.Messages.AsNoTracking().Include(m => m.Aw).Where(m => m.RoomId == roomId);
            var messages = after != null
                ? await query.Where(m => m.MsgId > after).OrderBy(m => m.MsgId).Take(PageSize).ToListAsync()
                : await query.Where(m => before == null || m.MsgId < before).OrderByDescending(m => m.MsgId).Take(PageSize).ToListAsync();
            messages = [.. messages.OrderBy(m => m.MsgId)];
            if (messages.Count > 0) await MarkReadAsync(roomId, me, messages[^1].MsgId);
            return [.. messages.Select(m => View(m, me))];
        }

        public async Task<ChatResult> ReplyAsync(ISiteAccount me, int roomId, string? text, int? artworkId = null)
        {
            var room = await RoomsOf(me).Include(r => r.Art).Include(r => r.Mem).FirstOrDefaultAsync(r => r.RoomId == roomId);
            if (room == null) return new(StatusCodes.Status404NotFound, "找不到這個對話");
            return FindProblem(me, text) ?? await StoreAsync(room, me, text!, artworkId);
        }

        /// <summary>會員傳訊息給駐站藝術家；第一次會建立對話</summary>
        public async Task<ChatResult> ContactAsync(ISiteAccount me, int artistId, string? text, int? artworkId)
        {
            if (me is not Member member) return new(StatusCodes.Status403Forbidden, "請用會員帳號聯絡藝術家");
            var artist = await context.Artists.FirstOrDefaultAsync(a => a.ArtId == artistId && a.ArtStatus == 1);
            if (artist == null) return new(StatusCodes.Status404NotFound, "找不到這位藝術家");

            var room = await FindPairAsync(artistId, member.MemId);
            if (room == null && artist.ArtIsPublic != 1) return new(StatusCodes.Status404NotFound, "這位藝術家目前不接受新的訊息");
            if (FindProblem(me, text) is { } problem) return problem;
            if (room == null)
            {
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
            }
            return await StoreAsync(room, me, text!, artworkId);
        }

        private Task<ChatRoom?> FindPairAsync(int artistId, int memberId) =>
            context.ChatRooms.Include(r => r.Art).Include(r => r.Mem).FirstOrDefaultAsync(r => r.ArtId == artistId && r.MemId == memberId);

        private IQueryable<ChatRoom> RoomsOf(ISiteAccount me) => me is Artist
            ? context.ChatRooms.Where(r => r.ArtId == me.Id && r.MemId != null)
            : context.ChatRooms.Where(r => r.MemId == me.Id && r.ArtId != null);

        private ChatResult? FindProblem(ISiteAccount me, string? text)
        {
            if (string.IsNullOrWhiteSpace(text)) return new(StatusCodes.Status400BadRequest, "請輸入訊息");
            if (text.Length > MaxText) return new(StatusCodes.Status400BadRequest, $"訊息最多 {MaxText} 個字");
            return limiter.TryTake($"chat:{me.Kind}:{me.Id}", 20, TimeSpan.FromMinutes(1))
                ? null
                : new(StatusCodes.Status429TooManyRequests, "傳得太快了，請一分鐘後再試");
        }

        private async Task<ChatResult> StoreAsync(ChatRoom room, ISiteAccount me, string text, int? artworkId)
        {
            var artwork = artworkId == null ? null : await context.Artworks.FirstOrDefaultAsync(
                w => w.AwId == artworkId && w.ArtId == room.ArtId && w.AwStatus == 1 && w.AwIsDel == 0);
            if (artworkId != null && artwork == null) return new(StatusCodes.Status404NotFound, "這件作品已經不在展示中");

            var direction = me is Artist ? FromArtist : FromMember;
            var read = me is Artist ? room.RoomMemRead : room.RoomArtRead;
            var isFirstUnread = !await context.Messages.AnyAsync(m => m.RoomId == room.RoomId && m.MsgDirection == direction && m.MsgId > read);
            var message = new Message
            {
                ArtId = room.ArtId!.Value,
                MemId = room.MemId!.Value,
                RoomId = room.RoomId,
                MsgContent = text.Trim().ReplaceLineEndings("\n"),
                MsgTime = DateTime.Now,
                MsgDirection = direction,
                Aw = artwork
            };
            context.Messages.Add(message);
            room.RoomLastUpdate = message.MsgTime;
            await context.SaveChangesAsync();

            if (isFirstUnread) notifier.Notify(room.RoomId, me.Name, me is Artist ? room.Mem! : room.Art!);
            return new(StatusCodes.Status200OK, null, new ChatSent(room.RoomId, View(message, me)));
        }

        private Task MarkReadAsync(int roomId, ISiteAccount me, int last) => me is Artist
            ? context.ChatRooms.Where(r => r.RoomId == roomId && r.RoomArtRead < last).ExecuteUpdateAsync(s => s.SetProperty(r => r.RoomArtRead, last))
            : context.ChatRooms.Where(r => r.RoomId == roomId && r.RoomMemRead < last).ExecuteUpdateAsync(s => s.SetProperty(r => r.RoomMemRead, last));

        private static ChatMessageView View(Message message, ISiteAccount me) => new(
            message.MsgId, message.MsgContent, Milliseconds(message.MsgTime),
            message.MsgDirection == (me is Artist ? FromArtist : FromMember), message.Aw?.AwTitle);

        /// <summary>1970 年起的毫秒數，網站與兩個 App 都能直接轉成當地時間</summary>
        private static long Milliseconds(DateTime? time) => new DateTimeOffset(time ?? DateTime.UnixEpoch).ToUnixTimeMilliseconds();
    }
}

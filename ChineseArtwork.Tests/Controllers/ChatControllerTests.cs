using System.Net;
using System.Net.Http.Json;
using ChineseArtwork.Models;
using ChineseArtwork.Services;
using ChineseArtwork.Tests.Support;

namespace ChineseArtwork.Tests.Controllers;

/// <summary>會員與駐站藝術家的對話</summary>
public class ChatControllerTests : SiteAccountTestBase
{
    private readonly Member _member;
    private readonly Artist _artist;
    private readonly HttpClient _asMember;
    private readonly HttpClient _asArtist;

    public ChatControllerTests()
    {
        _member = Add(TestData.Member());
        _artist = Add(TestData.Artist());
        _asMember = CreateClient(_member);
        _asArtist = CreateClient(_artist);
    }

    private Task<HttpResponseMessage> ContactAsync(string text, int? artworkId = null) =>
        _asMember.PostAsJsonAsync($"/api/chat/artists/{_artist.ArtId}/messages", new { text, artworkId });

    private async Task<int> StartAsync(string text = "您好") => (await ReadAsync(await ContactAsync(text))).GetProperty("roomId").GetInt32();

    [Fact(DisplayName = "會員傳訊息、藝術家回覆，雙方都看得到對方的名字與未讀數")]
    public async Task Conversation_IsVisibleToBoth()
    {
        var room = await StartAsync("  您好\r\n想詢問作品 ");
        Assert.Equal(room, await StartAsync("第二則")); // 同一位藝術家只有一個對話

        var artistRooms = await GetJsonAsync(_asArtist, "/api/chat/rooms");
        Assert.Equal("林小晴", artistRooms[0].GetProperty("name").GetString());
        Assert.Equal(2, artistRooms[0].GetProperty("unread").GetInt32());
        var messages = await GetJsonAsync(_asArtist, $"/api/chat/rooms/{room}/messages");
        Assert.Equal("您好\n想詢問作品", messages[0].GetProperty("text").GetString());
        Assert.False(messages[0].GetProperty("isMine").GetBoolean());
        Assert.Equal(0, (await GetJsonAsync(_asArtist, "/api/chat/rooms"))[0].GetProperty("unread").GetInt32());

        await ReadAsync(await _asArtist.PostAsJsonAsync($"/api/chat/rooms/{room}/messages", new { text = "歡迎詢問" }));
        var memberRooms = await GetJsonAsync(_asMember, "/api/chat/rooms");
        Assert.Equal("王墨", memberRooms[0].GetProperty("name").GetString());
        Assert.Equal("歡迎詢問", memberRooms[0].GetProperty("lastText").GetString());
        Assert.Equal(1, memberRooms[0].GetProperty("unread").GetInt32());
    }

    [Fact(DisplayName = "可以只取某一則之後或之前的訊息")]
    public async Task Messages_AfterAndBefore()
    {
        var room = await StartAsync("一");
        await StartAsync("二");
        await StartAsync("三");
        var ids = (await GetJsonAsync(_asMember, $"/api/chat/rooms/{room}/messages")).EnumerateArray().Select(m => m.GetProperty("id").GetInt32()).ToArray();

        var after = await GetJsonAsync(_asMember, $"/api/chat/rooms/{room}/messages?after={ids[1]}");
        var before = await GetJsonAsync(_asMember, $"/api/chat/rooms/{room}/messages?before={ids[1]}");

        Assert.Equal(["三"], after.EnumerateArray().Select(m => m.GetProperty("text").GetString()!));
        Assert.Equal(["一"], before.EnumerateArray().Select(m => m.GetProperty("text").GetString()!));
    }

    [Fact(DisplayName = "不能讀取或回覆別人的對話")]
    public async Task OtherPeople_CannotAccessRoom()
    {
        var room = await StartAsync();
        var stranger = CreateClient(Add(TestData.Member("stranger")));

        Assert.Equal(HttpStatusCode.NotFound, (await stranger.GetAsync($"/api/chat/rooms/{room}/messages")).StatusCode);
        await ReadAsync(await stranger.PostAsJsonAsync($"/api/chat/rooms/{room}/messages", new { text = "插話" }), HttpStatusCode.NotFound);
        Assert.Equal(0, (await GetJsonAsync(stranger, "/api/chat/rooms")).GetArrayLength());
    }

    [Fact(DisplayName = "沒有登入時回 401")]
    public async Task Anonymous_ReturnsUnauthorized()
    {
        Assert.Equal(HttpStatusCode.Unauthorized, (await CreateClient().GetAsync("/api/chat/rooms")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await CreateClient().PostAsJsonAsync($"/api/chat/artists/{_artist.ArtId}/messages", new { text = "您好" })).StatusCode);
    }

    [Fact(DisplayName = "藝術家不能主動聯絡，也不能傳給不存在或不公開的藝術家")]
    public async Task Contact_NotAllowed_IsRejected()
    {
        var hidden = TestData.Artist("hidden");
        hidden.ArtIsPublic = 0;
        Add(hidden);

        await ReadAsync(await _asArtist.PostAsJsonAsync($"/api/chat/artists/{_artist.ArtId}/messages", new { text = "您好" }), HttpStatusCode.Forbidden);
        await ReadAsync(await _asMember.PostAsJsonAsync("/api/chat/artists/999/messages", new { text = "您好" }), HttpStatusCode.NotFound);
        await ReadAsync(await _asMember.PostAsJsonAsync($"/api/chat/artists/{hidden.ArtId}/messages", new { text = "您好" }), HttpStatusCode.NotFound);
    }

    [Fact(DisplayName = "空白、太長或傳得太快時拒絕")]
    public async Task Contact_InvalidText_IsRejected()
    {
        await ReadAsync(await ContactAsync("   "), HttpStatusCode.BadRequest);
        await ReadAsync(await ContactAsync(new string('字', ChatService.MaxText + 1)), HttpStatusCode.BadRequest);

        for (var i = 0; i < 20; i++) await ReadAsync(await ContactAsync("您好"));
        await ReadAsync(await ContactAsync("您好"), HttpStatusCode.TooManyRequests);
    }

    [Fact(DisplayName = "可以附上這位藝術家展示中的作品，下架的不行")]
    public async Task Contact_WithArtwork()
    {
        var artwork = Add(TestData.Artwork(_artist, TestData.Style(TestData.Category())));

        var sent = await ReadAsync(await ContactAsync("請問這件還有嗎", artwork.AwId));
        Assert.Equal("蘭亭序", sent.GetProperty("message").GetProperty("artwork").GetString());

        using (var db = Factory.CreateContext())
        {
            db.Artworks.Single().AwStatus = 0;
            db.SaveChanges();
        }
        await ReadAsync(await ContactAsync("請問這件還有嗎", artwork.AwId), HttpStatusCode.NotFound);
    }

    [Fact(DisplayName = "對方還沒讀之前只寄一次提醒信，信裡沒有訊息內容")]
    public async Task Contact_NotifiesReceiverOnce()
    {
        await StartAsync("私人的內容");
        var mail = await Smtp.NextAsync();
        await StartAsync("第二則");
        await Task.Delay(300);

        Assert.Equal(_artist.ArtEmail, mail.To);
        Assert.Contains("林小晴", mail.Body);
        Assert.DoesNotContain("私人的內容", mail.Body);
        Assert.Equal(0, Smtp.WaitingCount);
    }

    [Fact(DisplayName = "提醒信寄不出去時不影響訊息")]
    public async Task Contact_MailFails_StillSends()
    {
        Smtp.Rejects = true;

        await StartAsync();

        Assert.Equal(1, Query(db => db.Messages.Count()));
    }
}

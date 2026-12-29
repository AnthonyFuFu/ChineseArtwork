using System.Net;
using System.Net.Http.Json;
using ChineseArtwork.Tests.Support;

namespace ChineseArtwork.Tests.Controllers;

public class FeedbackControllerTests : ApiTest
{
    private static object Form(string content = "圖片打不開", string? email = null, string type = "problem", string source = "web") => new { type, content, email, source };

    private static Task<HttpResponseMessage> SendAsync(HttpClient client, object form) => client.PostAsJsonAsync("/api/feedback", form);

    [Fact(DisplayName = "不必登入就能回報")]
    public async Task Send_Anonymous_IsSaved()
    {
        await ReadAsync(await SendAsync(CreateClient(), Form(" 第一行\r\n第二行 ", " a@b.co ")));

        var saved = Query(db => db.Feedbacks.Single());
        Assert.Equal(("第一行\n第二行", "a@b.co"), (saved.FbContent, saved.FbEmail));
        Assert.Null(saved.FbAccount);
    }

    [Fact(DisplayName = "有登入時記下帳號與身分")]
    public async Task Send_SignedIn_RecordsAccount()
    {
        await ReadAsync(await SendAsync(CreateClient(Add(TestData.Member())), Form()));
        await ReadAsync(await SendAsync(CreateClient(Add(TestData.Artist())), Form()));

        Assert.Equal(["amy_01（會員）", "artist_01（藝術家）"], Query(db => db.Feedbacks.OrderBy(f => f.FbId).Select(f => f.FbAccount!).ToArray()));
    }

    [Fact(DisplayName = "內容空白、信箱或類型不正確時拒絕")]
    public async Task Send_Invalid_ReturnsBadRequest()
    {
        foreach (var form in new[] { Form("  "), Form(email: "not-mail"), Form(type: "hack"), Form(source: "unknown") })
            await ReadAsync(await SendAsync(CreateClient(), form), HttpStatusCode.BadRequest);
        Assert.Equal(0, Query(db => db.Feedbacks.Count()));
    }

    [Fact(DisplayName = "同一個來源一小時最多 5 次")]
    public async Task Send_TooMany_ReturnsTooManyRequests()
    {
        for (var i = 0; i < 5; i++) await ReadAsync(await SendAsync(CreateClient(), Form()));

        await ReadAsync(await SendAsync(CreateClient(), Form()), HttpStatusCode.TooManyRequests);
    }
}

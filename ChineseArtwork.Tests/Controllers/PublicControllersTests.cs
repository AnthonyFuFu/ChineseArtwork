using System.Net;
using System.Text.Json;
using ChineseArtwork.Models;
using ChineseArtwork.Tests.Support;

namespace ChineseArtwork.Tests.Controllers;

/// <summary>不必登入的查詢：字典、名家與作品、消息、詩詞、春聯、雅稱與駐站藝術家</summary>
public class PublicControllersTests : ApiTest
{
    private Task<JsonElement> GetAsync(string path) => GetJsonAsync(CreateClient(), "/api/" + path);

    private static string?[] Values(JsonElement list, string name) => [.. list.EnumerateArray().Select(item => item.GetProperty(name).GetString())];

    // ---- 字典 ----

    private void AddDictionary()
    {
        var category = TestData.Category();
        Style kai = TestData.Style(category), oracle = TestData.Style(category, "甲骨");
        var water = new Radical { RadicalWord = "水,氵,氺", RadicalStrokes = 4, RadicalSort = 1 };
        var river = Word(water, "河", 5, 8);
        river.DictionaryPics.Add(Pic(kai, 3, "/kai.png"));
        river.DictionaryPics.Add(Pic(oracle, 1, "/oracle-1.png"));
        river.DictionaryPics.Add(Pic(oracle, 2, "/oracle-2.png"));
        river.DictionaryPics.Add(Pic(kai, 4, null));
        Add(river);
        Add(Word(new Radical { RadicalWord = "一", RadicalStrokes = 1, RadicalSort = 1 }, "一", 0, 1));
    }

    private static Dictionary Word(Radical radical, string word, int strokes, int total) =>
        new() { Radical = radical, DictWord = word, DictStrokes = strokes, DictTatolStrokes = total };

    private static DictionaryPic Pic(Style style, int sort, string? picture) =>
        new() { Style = style, DictPicSort = sort, DictPicture = picture, DictCreateBy = "test", DictUpdateBy = "test" };

    [Fact(DisplayName = "字典：回傳有收錄的字，同一書體的多張圖加上編號")]
    public async Task Characters_ReturnsFonts()
    {
        AddDictionary();

        var result = await GetAsync("dictionary/characters?q=" + Uri.EscapeDataString("河河龘"));

        Assert.Equal(["河"], Values(result, "character"));
        Assert.Equal(["甲骨 1", "甲骨 2", "楷書 1"], Values(result[0].GetProperty("fonts"), "fontName"));
        Assert.Equal(8, result[0].GetProperty("strokes").GetInt32());
    }

    [Fact(DisplayName = "字典：沒有文字時為空，一次最多 300 個字")]
    public async Task Characters_Limits()
    {
        Assert.Equal(0, (await GetAsync("dictionary/characters")).GetArrayLength());

        var tooMany = string.Concat(Enumerable.Range(0x4E00, 301).Select(c => (char)c));
        Assert.Equal(HttpStatusCode.BadRequest, (await CreateClient().GetAsync("/api/dictionary/characters?q=" + Uri.EscapeDataString(tooMany))).StatusCode);
    }

    [Fact(DisplayName = "字典：書體依時代排列，部首附上變形與所屬的字")]
    public async Task StylesAndRadicals()
    {
        AddDictionary();

        var styles = await GetAsync("dictionary/styles");
        Assert.Equal(["甲骨", "楷書"], styles.EnumerateArray().Select(s => s.GetString()));
        var radicals = await GetAsync("dictionary/radicals");
        Assert.Equal(["一", "水"], Values(radicals, "radical"));
        Assert.Equal("氵氺", radicals[1].GetProperty("variants").GetString());
        Assert.Equal("河", radicals[1].GetProperty("groups")[0].GetProperty("characters")[0].GetString());
    }

    // ---- 名家與作品 ----

    [Fact(DisplayName = "名家：先依時期、再依生年排列，沒有年份的排在最後")]
    public async Task FamousArtists_AreOrdered()
    {
        Add(new FamousArtist { FmsArtName = "近代名家", FmsArtPeriod = "modern", FmsArtEra = "1863–1957" });
        Add(new FamousArtist { FmsArtName = "年代不詳", FmsArtPeriod = "ancient" });
        Add(new FamousArtist { FmsArtName = "顏真卿", FmsArtPeriod = "ancient", FmsArtEra = "唐・709–785", FmsArtWorks = "多寶塔碑、 祭姪文稿" });
        Add(new FamousArtist { FmsArtName = "王羲之", FmsArtPeriod = "ancient", FmsArtEra = "東晉・303–361" });

        var artists = await GetAsync("famousArtist");

        Assert.Equal(["王羲之", "顏真卿", "年代不詳", "近代名家"], Values(artists, "name"));
        Assert.Equal(["多寶塔碑", "祭姪文稿"], artists[1].GetProperty("works").EnumerateArray().Select(w => w.GetString()));
    }

    [Fact(DisplayName = "作品：只列出展示中的，沒有作者時顯示佚名")]
    public async Task FamousArtworks_OnlyVisible()
    {
        var style = TestData.Style(TestData.Category());
        FamousArtwork Work(string title, int status) =>
            new() { FmsAwTitle = title, FmsAwStatus = status, Cat = style.Cat, Style = style, FmsAwCreateBy = "test", FmsAwUpdateBy = "test" };
        var visible = Work("快雪時晴帖", 1);
        visible.FmsArt = new FamousArtist { FmsArtName = "王羲之" };
        visible.FamousArtworkPics.Add(new FamousArtworkPic { FmsAwPicSort = 2, FmsAwPicture = "/2.jpg", FmsAwPicCreateBy = "test", FmsAwPicUpdateBy = "test" });
        visible.FamousArtworkPics.Add(new FamousArtworkPic { FmsAwPicSort = 1, FmsAwPicture = "/1.jpg", FmsAwPicCreateBy = "test", FmsAwPicUpdateBy = "test" });
        using (var db = Factory.CreateContext())
        {
            db.AddRange(visible, Work("無名碑", 1), Work("下架的作品", 0));
            db.SaveChanges();
        }

        var artworks = (await GetAsync("famousArtwork")).EnumerateArray().OrderBy(a => a.GetProperty("creator").GetString() == "佚名").ToArray();

        Assert.Equal(["王羲之", "佚名"], artworks.Select(a => a.GetProperty("creator").GetString()));
        Assert.Equal("/1.jpg", artworks[0].GetProperty("imageUrl").GetString());
    }

    [Fact(DisplayName = "駐站藝術家：只列出公開的，非賣品不顯示價格")]
    public async Task ResidentArtists_HidesPrivateData()
    {
        var artist = Add(TestData.Artist());
        var hidden = TestData.Artist("hidden");
        hidden.ArtIsPublic = 0;
        Add(hidden);
        var style = TestData.Style(TestData.Category());
        Artwork sale = TestData.Artwork(artist, style, "可購買"), display = TestData.Artwork(artist, style, "只展示"), deleted = TestData.Artwork(artist, style, "已刪除");
        display.AwIsForSale = 0;
        deleted.AwIsDel = 1;
        using (var db = Factory.CreateContext())
        {
            db.AddRange(sale, display, deleted);
            db.SaveChanges();
        }

        var artists = await GetAsync("resident-artist");

        Assert.Equal(1, artists.GetArrayLength());
        Assert.False(artists[0].TryGetProperty("password", out _));
        var works = artists[0].GetProperty("works");
        Assert.Equal(["可購買", "只展示"], Values(works, "title"));
        Assert.Equal(3000, works[0].GetProperty("price").GetDecimal());
        Assert.Equal(JsonValueKind.Null, works[1].GetProperty("price").ValueKind);
    }

    // ---- 消息、詩詞、春聯與雅稱 ----

    private static News NewsItem(string name, int status = 1, int? startDays = null, int? endDays = null) => new()
    {
        NewsName = name, NewsContent = "第一段\r\n\r\n 第二段 ", NewsStatus = status, NewsCreateBy = "test", NewsUpdateBy = "test",
        NewsStart = startDays is { } start ? DateTime.Now.AddDays(start) : null, NewsEnd = endDays is { } end ? DateTime.Now.AddDays(end) : null
    };

    [Fact(DisplayName = "消息與橫幅：只顯示上架中而且在期間內的")]
    public async Task News_OnlyPublished()
    {
        var current = NewsItem("進行中", startDays: -1, endDays: 1);
        current.Banners.Add(new Banner { BanPicture = "/banner.jpg" });
        var expired = NewsItem("已結束", endDays: -1);
        expired.Banners.Add(new Banner { BanTitle = "不該出現" });
        Add(current);
        Add(expired);
        Add(NewsItem("還沒開始", startDays: 1));
        Add(NewsItem("下架", status: 0));

        var news = await GetAsync("news");
        var banners = await GetAsync("news/banners");

        Assert.Equal(["進行中"], Values(news, "title"));
        Assert.Equal(["第一段", "第二段"], news[0].GetProperty("body").EnumerateArray().Select(p => p.GetString()));
        Assert.Equal(["進行中"], Values(banners, "title")); // 沒有標題時用消息的標題
    }

    [Fact(DisplayName = "詩詞：依朝代與作者分組，沒有作品的不列出")]
    public async Task Poetry_IsGrouped()
    {
        Dynasty tang = new() { DynastyName = "唐", DynastySort = 2 }, han = new() { DynastyName = "漢", DynastySort = 1 };
        var poet = new Author { AuthorName = "李白", Dynasty = tang };
        poet.Poetries.Add(new Poetry { PoetryTitle = "靜夜思", PoetryContent = "床前明月光", PoetryCreateBy = "test", PoetryUpdateBy = "test" });
        Add(poet);
        Add(new Author { AuthorName = "沒有作品", Dynasty = han });

        var dynasties = await GetAsync("poetry");

        Assert.Equal(["唐"], Values(dynasties, "name"));
        Assert.Equal("靜夜思", dynasties[0].GetProperty("authors")[0].GetProperty("poems")[0].GetProperty("title").GetString());
    }

    [Fact(DisplayName = "春聯：只列出上架中的")]
    public async Task Couplets_OnlyActive()
    {
        Add(new Couplet { CoupletType = "春聯", CoupletUpper = "天增歲月人增壽", CoupletLower = "春滿乾坤福滿門", CoupletStatus = 1, CoupletCreateBy = "test", CoupletUpdateBy = "test" });
        Add(new Couplet { CoupletType = "吉語", CoupletUpper = "下架", CoupletStatus = 0, CoupletCreateBy = "test", CoupletUpdateBy = "test" });

        Assert.Equal(["天增歲月人增壽"], Values(await GetAsync("couplet"), "upper"));
    }

    [Fact(DisplayName = "雅稱：依月份與類別分組排列")]
    public async Task MonthAliases_AreGrouped()
    {
        void Alias(string type, int? month, string target, string name, int status = 1) =>
            Add(new MonthAlias { AliasType = type, AliasMonth = month, AliasTarget = target, AliasName = name, AliasStatus = status });
        Alias("季節", null, "春", "青陽");
        Alias("節氣", 1, "立春", "春始");
        Alias("月份", 1, "正月", "端月");
        Alias("月份", 1, "正月", "孟春");
        Alias("月份", 1, "正月", "停用", 0);

        var aliases = await GetAsync("month-alias");

        Assert.Equal(["正月", "立春節氣", "春"], Values(aliases, "title"));
        Assert.Equal(["一月", "一月", "季節"], Values(aliases, "period"));
        Assert.Equal(["端月", "孟春"], Values(aliases[0].GetProperty("names"), "name"));
    }
}

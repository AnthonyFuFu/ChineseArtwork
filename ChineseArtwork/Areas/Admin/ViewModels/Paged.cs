namespace ChineseArtwork.Areas.Admin.ViewModels
{
    /// <summary>列表目前這一頁的資料</summary>
    public record Paged<T>(IReadOnlyList<T> Items, int Total, int Page, int Pages) : Pager(Total, Page, Pages);

    public record Pager(int Total, int Page, int Pages);
}

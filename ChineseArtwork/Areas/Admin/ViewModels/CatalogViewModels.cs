namespace ChineseArtwork.Areas.Admin.ViewModels
{
    public record StyleRow(int Id, string Name, string Category, string? Description, int Glyphs, int Artworks, int Status);

    public record DynastyRow(int Id, string Name, int? Sort, string? Description, int Authors, int Poems);
}

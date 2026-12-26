using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace ChineseArtwork.Models;

public partial class ChineseArtworkContext
{
    /// <summary>
    /// 狀態欄位的資料庫預設值是 1，EF 會把 0（停用、下架）當成「沒有給值」而存成 1；改成一律寫入程式給的值。
    /// </summary>
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        foreach (var property in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetProperties()))
        {
            if (property.Name.EndsWith("Status") || property.Name == nameof(Artwork.AwIsForSale)) property.ValueGenerated = ValueGenerated.Never;
        }
    }
}

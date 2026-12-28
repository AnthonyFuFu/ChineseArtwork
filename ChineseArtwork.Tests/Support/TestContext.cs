using ChineseArtwork.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ChineseArtwork.Tests.Support;

/// <summary>測試用的資料庫：以記憶體中的 SQLite 取代 SQL Server，並拿掉 SQL Server 專用的型別與預設值</summary>
public class TestContext(DbContextOptions<ChineseArtworkContext> options) : ChineseArtworkContext(options)
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // 正式的 Context 會在這裡讀取 SQL Server 連線設定，測試時不需要
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        foreach (var property in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetProperties()))
        {
            property.SetColumnType(null);
            if (property.GetDefaultValueSql() != null) property.SetDefaultValueSql(null);
        }
    }

    /// <summary>資料只存在這個連線裡，連線關閉就消失</summary>
    public static SqliteConnection OpenConnection()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();
        connection.CreateCollation("Latin1_General_BIN2", string.CompareOrdinal); // 字典比對用的 SQL Server 定序
        return connection;
    }

    public static TestContext Create(SqliteConnection connection) =>
        new(new DbContextOptionsBuilder<ChineseArtworkContext>().UseSqlite(connection).Options);
}

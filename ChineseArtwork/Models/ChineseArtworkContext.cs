using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ChineseArtwork.Models;

public partial class ChineseArtworkContext : DbContext
{
    public ChineseArtworkContext()
    {
    }

    public ChineseArtworkContext(DbContextOptions<ChineseArtworkContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Artist> Artists { get; set; }

    public virtual DbSet<Artwork> Artworks { get; set; }

    public virtual DbSet<ArtworkPic> ArtworkPics { get; set; }

    public virtual DbSet<Association> Associations { get; set; }

    public virtual DbSet<Author> Authors { get; set; }

    public virtual DbSet<Authority> Authorities { get; set; }

    public virtual DbSet<Banner> Banners { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<ChatRoom> ChatRooms { get; set; }

    public virtual DbSet<Feedback> Feedbacks { get; set; }

    public virtual DbSet<Couplet> Couplets { get; set; }

    public virtual DbSet<Dictionary> Dictionaries { get; set; }

    public virtual DbSet<DictionaryPic> DictionaryPics { get; set; }

    public virtual DbSet<Dynasty> Dynasties { get; set; }

    public virtual DbSet<FamousArtist> FamousArtists { get; set; }

    public virtual DbSet<FamousArtwork> FamousArtworks { get; set; }

    public virtual DbSet<FamousArtworkPic> FamousArtworkPics { get; set; }

    public virtual DbSet<Function> Functions { get; set; }

    public virtual DbSet<GroupInfo> GroupInfos { get; set; }

    public virtual DbSet<Member> Members { get; set; }

    public virtual DbSet<Message> Messages { get; set; }

    public virtual DbSet<MonthAlias> MonthAliases { get; set; }

    public virtual DbSet<News> News { get; set; }

    public virtual DbSet<Poetry> Poetries { get; set; }

    public virtual DbSet<Radical> Radicals { get; set; }

    public virtual DbSet<RadicalPic> RadicalPics { get; set; }

    public virtual DbSet<Style> Styles { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=ConnectionStrings:ChineseArtwork");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Artist>(entity =>
        {
            entity.HasKey(e => e.ArtId).HasName("PK__artist__FCD63107367D90C5");

            entity.ToTable("artist");

            entity.HasIndex(e => e.ArtAccount, "UQ_ART_ACCOUNT").IsUnique();

            entity.HasIndex(e => e.ArtAccount, "idx_artist_account");

            entity.HasIndex(e => e.ArtPhone, "idx_artist_phone");

            entity.Property(e => e.ArtId).HasColumnName("ART_ID");
            entity.Property(e => e.ArtAccount)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ART_ACCOUNT");
            entity.Property(e => e.ArtBirthday).HasColumnName("ART_BIRTHDAY");
            entity.Property(e => e.ArtCourtesyName)
                .HasMaxLength(10)
                .HasColumnName("ART_COURTESY_NAME");
            entity.Property(e => e.ArtDescription)
                .HasMaxLength(500)
                .HasColumnName("ART_DESCRIPTION");
            entity.Property(e => e.ArtEmail)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("ART_EMAIL");
            entity.Property(e => e.ArtGender)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ART_GENDER");
            entity.Property(e => e.ArtGivenName)
                .HasMaxLength(10)
                .HasColumnName("ART_GIVEN_NAME");
            entity.Property(e => e.ArtImage)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ART_IMAGE");
            entity.Property(e => e.ArtName)
                .HasMaxLength(20)
                .HasColumnName("ART_NAME");
            entity.Property(e => e.ArtPassword)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ART_PASSWORD");
            entity.Property(e => e.ArtPhone)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ART_PHONE");
            entity.Property(e => e.ArtOpeningSeal)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasColumnName("ART_OPENING_SEAL");
            entity.Property(e => e.ArtCornerSeal)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasColumnName("ART_CORNER_SEAL");
            entity.Property(e => e.ArtStudioSeal)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasColumnName("ART_STUDIO_SEAL");
            entity.Property(e => e.ArtNameSeal)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasColumnName("ART_NAME_SEAL");
            entity.Property(e => e.ArtPicture)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasColumnName("ART_PICTURE");
            entity.Property(e => e.ArtPseudonymName)
                .HasMaxLength(10)
                .HasColumnName("ART_PSEUDONYM_NAME");
            entity.Property(e => e.ArtStatus)
                .HasDefaultValue(1)
                .HasColumnName("ART_STATUS");
            entity.Property(e => e.ArtIsPublic).HasColumnName("ART_IS_PUBLIC");
        });

        modelBuilder.Entity<Artwork>(entity =>
        {
            entity.HasKey(e => e.AwId).HasName("PK__artwork__64D812B2790DE0EB");

            entity.ToTable("artwork");

            entity.HasIndex(e => e.ArtId, "idx_artwork_artist_id");

            entity.HasIndex(e => e.CatId, "idx_artwork_category_id");

            entity.HasIndex(e => e.StyleId, "idx_artwork_style_id");

            entity.Property(e => e.AwId).HasColumnName("AW_ID");
            entity.Property(e => e.ArtId).HasColumnName("ART_ID");
            entity.Property(e => e.AwCreateDate)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysdatetime())")
                .HasColumnName("AW_CREATE_DATE");
            entity.Property(e => e.AwCreated)
                .HasPrecision(3)
                .HasColumnName("AW_CREATED");
            entity.Property(e => e.AwDescription)
                .HasMaxLength(500)
                .HasColumnName("AW_DESCRIPTION");
            entity.Property(e => e.AwDimension)
                .HasMaxLength(100)
                .HasColumnName("AW_DIMENSION");
            entity.Property(e => e.AwIsDel).HasColumnName("AW_IS_DEL");
            entity.Property(e => e.AwIsForSale)
                .HasDefaultValue(1)
                .HasColumnName("AW_IS_FOR_SALE");
            entity.Property(e => e.AwPrice)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("AW_PRICE");
            entity.Property(e => e.AwSoldDate)
                .HasPrecision(3)
                .HasColumnName("AW_SOLD_DATE");
            entity.Property(e => e.AwStatus)
                .HasDefaultValue(1)
                .HasColumnName("AW_STATUS");
            entity.Property(e => e.AwTitle)
                .HasMaxLength(100)
                .HasColumnName("AW_TITLE");
            entity.Property(e => e.AwUpdateDate)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysdatetime())")
                .HasColumnName("AW_UPDATE_DATE");
            entity.Property(e => e.CatId).HasColumnName("CAT_ID");
            entity.Property(e => e.StyleId).HasColumnName("STYLE_ID");

            entity.HasOne(d => d.Art).WithMany(p => p.Artworks)
                .HasForeignKey(d => d.ArtId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("artwork_artist_fk");

            entity.HasOne(d => d.Cat).WithMany(p => p.Artworks)
                .HasForeignKey(d => d.CatId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("artwork_category_fk");

            entity.HasOne(d => d.Style).WithMany(p => p.Artworks)
                .HasForeignKey(d => d.StyleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("artwork_style_fk");
        });

        modelBuilder.Entity<ArtworkPic>(entity =>
        {
            entity.HasKey(e => e.AwPicId).HasName("PK__artwork___02B3E5F8B8F208E0");

            entity.ToTable("artwork_pic");

            entity.Property(e => e.AwPicId).HasColumnName("AW_PIC_ID");
            entity.Property(e => e.AwCachePicture)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasColumnName("AW_CACHE_PICTURE");
            entity.Property(e => e.AwId).HasColumnName("AW_ID");
            entity.Property(e => e.AwImage)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("AW_IMAGE");
            entity.Property(e => e.AwPicSort).HasColumnName("AW_PIC_SORT");
            entity.Property(e => e.AwPicture)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasColumnName("AW_PICTURE");

            entity.HasOne(d => d.Aw).WithMany(p => p.ArtworkPics)
                .HasForeignKey(d => d.AwId)
                .HasConstraintName("artwork_pic_artwork_fk");
        });

        modelBuilder.Entity<Association>(entity =>
        {
            entity.HasKey(e => e.AssocId).HasName("PK__associat__E84AB27FB95AED43");

            entity.ToTable("association");

            entity.Property(e => e.AssocId).HasColumnName("ASSOC_ID");
            entity.Property(e => e.ArtId).HasColumnName("ART_ID");
            entity.Property(e => e.AssocJoinDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("ASSOC_JOIN_DATE");
            entity.Property(e => e.AssocPaymentDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("ASSOC_PAYMENT_DATE");
            entity.Property(e => e.AssocRemark)
                .HasMaxLength(500)
                .HasColumnName("ASSOC_REMARK");
            entity.Property(e => e.AssocRole)
                .HasMaxLength(50)
                .HasColumnName("ASSOC_ROLE");
            entity.Property(e => e.AssocStatus)
                .HasDefaultValue(1)
                .HasColumnName("ASSOC_STATUS");
            entity.Property(e => e.AssocValidUntil).HasColumnName("ASSOC_VALID_UNTIL");
            entity.Property(e => e.GroupId).HasColumnName("GROUP_ID");

            entity.HasOne(d => d.Art).WithMany(p => p.Associations)
                .HasForeignKey(d => d.ArtId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("association_artist_fk");

            entity.HasOne(d => d.Group).WithMany(p => p.Associations)
                .HasForeignKey(d => d.GroupId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("association_group_info_fk");
        });

        modelBuilder.Entity<Author>(entity =>
        {
            entity.HasKey(e => e.AuthorId).HasName("PK__author__A8398145CC613A12");

            entity.ToTable("author");

            entity.HasIndex(e => e.DynastyId, "idx_author_dynasty_id");

            entity.Property(e => e.AuthorId).HasColumnName("AUTHOR_ID");
            entity.Property(e => e.AuthorCourtesyName)
                .HasMaxLength(50)
                .HasColumnName("AUTHOR_COURTESY_NAME");
            entity.Property(e => e.AuthorDescription)
                .HasMaxLength(1000)
                .HasColumnName("AUTHOR_DESCRIPTION");
            entity.Property(e => e.AuthorGivenName)
                .HasMaxLength(50)
                .HasColumnName("AUTHOR_GIVEN_NAME");
            entity.Property(e => e.AuthorName)
                .HasMaxLength(100)
                .HasColumnName("AUTHOR_NAME");
            entity.Property(e => e.AuthorPseudonymName)
                .HasMaxLength(50)
                .HasColumnName("AUTHOR_PSEUDONYM_NAME");
            entity.Property(e => e.DynastyId).HasColumnName("DYNASTY_ID");

            entity.HasOne(d => d.Dynasty).WithMany(p => p.Authors)
                .HasForeignKey(d => d.DynastyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("author_dynasty_fk");
        });

        modelBuilder.Entity<Authority>(entity =>
        {
            entity.HasKey(e => new { e.ArtId, e.FuncId }).HasName("authority_ART_ID_FUNC_ID_pk");

            entity.ToTable("authority");

            entity.Property(e => e.ArtId).HasColumnName("ART_ID");
            entity.Property(e => e.FuncId).HasColumnName("FUNC_ID");
            entity.Property(e => e.AuthStatus)
                .HasDefaultValue(1)
                .HasColumnName("AUTH_STATUS");

            entity.HasOne(d => d.Art).WithMany(p => p.Authorities)
                .HasForeignKey(d => d.ArtId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("authority_artist_fk");

            entity.HasOne(d => d.Func).WithMany(p => p.Authorities)
                .HasForeignKey(d => d.FuncId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("authority_function_fk");
        });

        modelBuilder.Entity<Banner>(entity =>
        {
            entity.HasKey(e => e.BanId).HasName("PK__banner__DA9979A1A3D5011C");

            entity.ToTable("banner");

            entity.Property(e => e.BanTitle)
                .HasMaxLength(50)
                .HasColumnName("BAN_TITLE");
            entity.Property(e => e.BanSubtitle)
                .HasMaxLength(50)
                .HasColumnName("BAN_SUBTITLE");
            entity.Property(e => e.BanDescription)
                .HasMaxLength(200)
                .HasColumnName("BAN_DESCRIPTION");
            entity.Property(e => e.BanButtonText)
                .HasMaxLength(20)
                .HasColumnName("BAN_BUTTON_TEXT");
            entity.Property(e => e.BanAlignment)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("BAN_ALIGNMENT");
            entity.Property(e => e.BanId).HasColumnName("BAN_ID");
            entity.Property(e => e.BanImage)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("BAN_IMAGE");
            entity.Property(e => e.BanPicture)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasColumnName("BAN_PICTURE");
            entity.Property(e => e.NewsId).HasColumnName("NEWS_ID");

            entity.HasOne(d => d.News).WithMany(p => p.Banners)
                .HasForeignKey(d => d.NewsId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("banner_news_fk");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.CatId).HasName("PK__category__5F8323A87CC67194");

            entity.ToTable("category");

            entity.Property(e => e.CatCode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CAT_CODE");
            entity.Property(e => e.CatId).HasColumnName("CAT_ID");
            entity.Property(e => e.CatKeyword)
                .HasMaxLength(200)
                .HasColumnName("CAT_KEYWORD");
            entity.Property(e => e.CatName)
                .HasMaxLength(30)
                .HasColumnName("CAT_NAME");
            entity.Property(e => e.CatStatus)
                .HasDefaultValue(1)
                .HasColumnName("CAT_STATUS");
        });

        modelBuilder.Entity<ChatRoom>(entity =>
        {
            entity.HasKey(e => e.RoomId).HasName("PK__chat_roo__2F3DD482D6650A1C");

            entity.ToTable("chat_room");

            entity.Property(e => e.RoomId).HasColumnName("ROOM_ID");
            entity.Property(e => e.RoomLastUpdate)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysdatetime())")
                .HasColumnName("ROOM_LAST_UPDATE");
            entity.Property(e => e.RoomStatus)
                .HasDefaultValue(1)
                .HasColumnName("ROOM_STATUS");
            entity.Property(e => e.RoomUpdateStatus)
                .HasDefaultValue(1)
                .HasColumnName("ROOM_UPDATE_STATUS");
            entity.Property(e => e.RoomUrl)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasColumnName("ROOM_URL");
            entity.Property(e => e.ArtId).HasColumnName("ART_ID");
            entity.Property(e => e.MemId).HasColumnName("MEM_ID");
            entity.Property(e => e.RoomArtRead).HasColumnName("ROOM_ART_READ");
            entity.Property(e => e.RoomMemRead).HasColumnName("ROOM_MEM_READ");

            entity.HasIndex(e => new { e.ArtId, e.MemId }, "UQ_CHAT_ROOM_PAIR").IsUnique()
                .HasFilter("([ART_ID] IS NOT NULL AND [MEM_ID] IS NOT NULL)");

            entity.HasOne(d => d.Art).WithMany(p => p.ChatRooms)
                .HasForeignKey(d => d.ArtId)
                .HasConstraintName("chat_room_artist_fk");

            entity.HasOne(d => d.Mem).WithMany(p => p.ChatRooms)
                .HasForeignKey(d => d.MemId)
                .HasConstraintName("chat_room_member_fk");
        });

        modelBuilder.Entity<Couplet>(entity =>
        {
            entity.HasKey(e => e.CoupletId);

            entity.ToTable("couplet");

            entity.Property(e => e.CoupletId).HasColumnName("COUPLET_ID");
            entity.Property(e => e.CoupletBanner)
                .HasMaxLength(20)
                .HasColumnName("COUPLET_BANNER");
            entity.Property(e => e.CoupletCreateBy)
                .HasMaxLength(100)
                .HasColumnName("COUPLET_CREATE_BY");
            entity.Property(e => e.CoupletCreateDate)
                .HasDefaultValueSql("(sysdatetime())")
                .HasColumnType("datetime")
                .HasColumnName("COUPLET_CREATE_DATE");
            entity.Property(e => e.CoupletLower)
                .HasMaxLength(50)
                .HasColumnName("COUPLET_LOWER");
            entity.Property(e => e.CoupletNote)
                .HasMaxLength(200)
                .HasColumnName("COUPLET_NOTE");
            entity.Property(e => e.CoupletSource)
                .HasMaxLength(50)
                .HasColumnName("COUPLET_SOURCE");
            entity.Property(e => e.CoupletStatus)
                .HasDefaultValue(1)
                .HasColumnName("COUPLET_STATUS");
            entity.Property(e => e.CoupletType)
                .HasMaxLength(20)
                .HasColumnName("COUPLET_TYPE");
            entity.Property(e => e.CoupletUpdateBy)
                .HasMaxLength(100)
                .HasColumnName("COUPLET_UPDATE_BY");
            entity.Property(e => e.CoupletUpdateDate)
                .HasDefaultValueSql("(sysdatetime())")
                .HasColumnType("datetime")
                .HasColumnName("COUPLET_UPDATE_DATE");
            entity.Property(e => e.CoupletUpper)
                .HasMaxLength(50)
                .HasColumnName("COUPLET_UPPER");
        });

        modelBuilder.Entity<Dictionary>(entity =>
        {
            entity.HasKey(e => e.DictId).HasName("PK__dictiona__CB0CC840519A3FAF");

            entity.ToTable("dictionary");

            entity.HasIndex(e => e.RadicalId, "idx_dictionary_radical_id");

            entity.Property(e => e.DictId).HasColumnName("DICT_ID");
            entity.Property(e => e.DictDescription)
                .HasMaxLength(500)
                .HasColumnName("DICT_DESCRIPTION");
            entity.Property(e => e.DictStrokes).HasColumnName("DICT_STROKES");
            entity.Property(e => e.DictTatolStrokes).HasColumnName("DICT_TATOL_STROKES");
            entity.Property(e => e.DictWord)
                .HasMaxLength(20)
                .HasColumnName("DICT_WORD");
            entity.Property(e => e.RadicalId).HasColumnName("RADICAL_ID");

            entity.HasOne(d => d.Radical).WithMany(p => p.Dictionaries)
                .HasForeignKey(d => d.RadicalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("dictionary_radical_fk");
        });

        modelBuilder.Entity<DictionaryPic>(entity =>
        {
            entity.HasKey(e => e.DictPicId).HasName("PK__dictiona__1E22D66AC4DBC2DF");

            entity.ToTable("dictionary_pic");

            entity.HasIndex(e => e.DictId, "idx_dictionary_pic_dict_id");

            entity.Property(e => e.DictPicId).HasColumnName("DICT_PIC_ID");
            entity.Property(e => e.DictCachePicture)
                .HasMaxLength(300)
                .HasColumnName("DICT_CACHE_PICTURE");
            entity.Property(e => e.DictCreateBy)
                .HasMaxLength(100)
                .HasColumnName("DICT_CREATE_BY");
            entity.Property(e => e.DictCreateDate)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysdatetime())")
                .HasColumnName("DICT_CREATE_DATE");
            entity.Property(e => e.DictId).HasColumnName("DICT_ID");
            entity.Property(e => e.DictImage)
                .HasMaxLength(100)
                .HasColumnName("DICT_IMAGE");
            entity.Property(e => e.DictName)
                .HasMaxLength(100)
                .HasColumnName("DICT_NAME");
            entity.Property(e => e.DictPicSort).HasColumnName("DICT_PIC_SORT");
            entity.Property(e => e.DictPicture)
                .HasMaxLength(300)
                .HasColumnName("DICT_PICTURE");
            entity.Property(e => e.DictUpdateBy)
                .HasMaxLength(100)
                .HasColumnName("DICT_UPDATE_BY");
            entity.Property(e => e.DictUpdateDate)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysdatetime())")
                .HasColumnName("DICT_UPDATE_DATE");
            entity.Property(e => e.StyleId).HasColumnName("STYLE_ID");

            entity.HasOne(d => d.Dict).WithMany(p => p.DictionaryPics)
                .HasForeignKey(d => d.DictId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("dictionary_pic_dictionary_fk");

            entity.HasOne(d => d.Style).WithMany(p => p.DictionaryPics)
                .HasForeignKey(d => d.StyleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("dictionary_pic_style_fk");
        });

        modelBuilder.Entity<Dynasty>(entity =>
        {
            entity.HasKey(e => e.DynastyId).HasName("PK__dynasty__FD5182555401FE2E");

            entity.ToTable("dynasty");

            entity.Property(e => e.DynastyId).HasColumnName("DYNASTY_ID");
            entity.Property(e => e.DynastyDescription)
                .HasMaxLength(500)
                .HasColumnName("DYNASTY_DESCRIPTION");
            entity.Property(e => e.DynastyName)
                .HasMaxLength(50)
                .HasColumnName("DYNASTY_NAME");
            entity.Property(e => e.DynastySort).HasColumnName("DYNASTY_SORT");
        });

        modelBuilder.Entity<FamousArtist>(entity =>
        {
            entity.HasKey(e => e.FmsArtId).HasName("PK__famous_a__ACBD812DB07E36B6");

            entity.ToTable("famous_artist");

            entity.Property(e => e.FmsArtPeriod)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FMS_ART_PERIOD");
            entity.Property(e => e.FmsArtEra)
                .HasMaxLength(50)
                .HasColumnName("FMS_ART_ERA");
            entity.Property(e => e.FmsArtField)
                .HasMaxLength(50)
                .HasColumnName("FMS_ART_FIELD");
            entity.Property(e => e.FmsArtWorks)
                .HasMaxLength(200)
                .HasColumnName("FMS_ART_WORKS");
            entity.Property(e => e.FmsArtId).HasColumnName("FMS_ART_ID");
            entity.Property(e => e.FmsArtCourtesyName)
                .HasMaxLength(10)
                .HasColumnName("FMS_ART_COURTESY_NAME");
            entity.Property(e => e.FmsArtDescription)
                .HasMaxLength(500)
                .HasColumnName("FMS_ART_DESCRIPTION");
            entity.Property(e => e.FmsArtGender)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("FMS_ART_GENDER");
            entity.Property(e => e.FmsArtGivenName)
                .HasMaxLength(10)
                .HasColumnName("FMS_ART_GIVEN_NAME");
            entity.Property(e => e.FmsArtImage)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("FMS_ART_IMAGE");
            entity.Property(e => e.FmsArtName)
                .HasMaxLength(20)
                .HasColumnName("FMS_ART_NAME");
            entity.Property(e => e.FmsArtPicture)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasColumnName("FMS_ART_PICTURE");
            entity.Property(e => e.FmsArtPseudonymName)
                .HasMaxLength(10)
                .HasColumnName("FMS_ART_PSEUDONYM_NAME");
        });

        modelBuilder.Entity<FamousArtwork>(entity =>
        {
            entity.HasKey(e => e.FmsAwId).HasName("PK__famous_a__1F642E32C61BDD82");

            entity.ToTable("famous_artwork");

            entity.HasIndex(e => e.FmsArtId, "idx_famous_artwork_famous_artist_id");

            entity.HasIndex(e => e.FmsAwStatus, "idx_famous_artwork_status");

            entity.Property(e => e.FmsAwCreator)
                .HasMaxLength(50)
                .HasColumnName("FMS_AW_CREATOR");
            entity.Property(e => e.FmsAwEra)
                .HasMaxLength(50)
                .HasColumnName("FMS_AW_ERA");
            entity.Property(e => e.FmsAwMedium)
                .HasMaxLength(50)
                .HasColumnName("FMS_AW_MEDIUM");
            entity.Property(e => e.FmsAwCollection)
                .HasMaxLength(50)
                .HasColumnName("FMS_AW_COLLECTION");
            entity.Property(e => e.FmsAwId).HasColumnName("FMS_AW_ID");
            entity.Property(e => e.CatId).HasColumnName("CAT_ID");
            entity.Property(e => e.FmsArtId).HasColumnName("FMS_ART_ID");
            entity.Property(e => e.FmsAwCreateBy)
                .HasMaxLength(100)
                .HasColumnName("FMS_AW_CREATE_BY");
            entity.Property(e => e.FmsAwCreateDate)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysdatetime())")
                .HasColumnName("FMS_AW_CREATE_DATE");
            entity.Property(e => e.FmsAwDimension)
                .HasMaxLength(100)
                .HasColumnName("FMS_AW_DIMENSION");
            entity.Property(e => e.FmsAwStatus)
                .HasDefaultValue(1)
                .HasColumnName("FMS_AW_STATUS");
            entity.Property(e => e.FmsAwTitle)
                .HasMaxLength(100)
                .HasColumnName("FMS_AW_TITLE");
            entity.Property(e => e.FmsAwUpdateBy)
                .HasMaxLength(100)
                .HasColumnName("FMS_AW_UPDATE_BY");
            entity.Property(e => e.FmsAwUpdateDate)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysdatetime())")
                .HasColumnName("FMS_AW_UPDATE_DATE");
            entity.Property(e => e.StyleId).HasColumnName("STYLE_ID");

            entity.HasOne(d => d.Cat).WithMany(p => p.FamousArtworks)
                .HasForeignKey(d => d.CatId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("famous_artwork_category_fk");

            entity.HasOne(d => d.FmsArt).WithMany(p => p.FamousArtworks)
                .HasForeignKey(d => d.FmsArtId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("famous_artwork_famous_artist_fk");

            entity.HasOne(d => d.Style).WithMany(p => p.FamousArtworks)
                .HasForeignKey(d => d.StyleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("famous_artwork_style_fk");
        });

        modelBuilder.Entity<FamousArtworkPic>(entity =>
        {
            entity.HasKey(e => e.FmsAwPicId).HasName("PK__famous_a__3F07386745A8C7DA");

            entity.ToTable("famous_artwork_pic");

            entity.Property(e => e.FmsAwPicId).HasColumnName("FMS_AW_PIC_ID");
            entity.Property(e => e.FmsAwCachePicture)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasColumnName("FMS_AW_CACHE_PICTURE");
            entity.Property(e => e.FmsAwId).HasColumnName("FMS_AW_ID");
            entity.Property(e => e.FmsAwImage)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("FMS_AW_IMAGE");
            entity.Property(e => e.FmsAwPicCreateBy)
                .HasMaxLength(100)
                .HasColumnName("FMS_AW_PIC_CREATE_BY");
            entity.Property(e => e.FmsAwPicCreateDate)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysdatetime())")
                .HasColumnName("FMS_AW_PIC_CREATE_DATE");
            entity.Property(e => e.FmsAwPicSort).HasColumnName("FMS_AW_PIC_SORT");
            entity.Property(e => e.FmsAwPicUpdateBy)
                .HasMaxLength(100)
                .HasColumnName("FMS_AW_PIC_UPDATE_BY");
            entity.Property(e => e.FmsAwPicUpdateDate)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysdatetime())")
                .HasColumnName("FMS_AW_PIC_UPDATE_DATE");
            entity.Property(e => e.FmsAwPicture)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasColumnName("FMS_AW_PICTURE");

            entity.HasOne(d => d.FmsAw).WithMany(p => p.FamousArtworkPics)
                .HasForeignKey(d => d.FmsAwId)
                .HasConstraintName("famous_artwork_pic_famous_artwork_fk");
        });

        modelBuilder.Entity<Function>(entity =>
        {
            entity.HasKey(e => e.FuncId).HasName("PK__function__68DC74263031725A");

            entity.ToTable("function");

            entity.Property(e => e.FuncId).HasColumnName("FUNC_ID");
            entity.Property(e => e.FuncIcon)
                .HasMaxLength(50)
                .HasDefaultValueSql("((1))")
                .HasColumnName("FUNC_ICON");
            entity.Property(e => e.FuncLayer)
                .HasMaxLength(5)
                .HasColumnName("FUNC_LAYER");
            entity.Property(e => e.FuncLink)
                .HasMaxLength(100)
                .HasColumnName("FUNC_LINK");
            entity.Property(e => e.FuncName)
                .HasMaxLength(20)
                .HasColumnName("FUNC_NAME");
            entity.Property(e => e.FuncParentId)
                .HasMaxLength(5)
                .HasColumnName("FUNC_PARENT_ID");
            entity.Property(e => e.FuncStatus)
                .HasDefaultValue(1)
                .HasColumnName("FUNC_STATUS");
        });

        modelBuilder.Entity<GroupInfo>(entity =>
        {
            entity.HasKey(e => e.GroupId).HasName("PK__group_in__3EFEA3DE4C8BCAE1");

            entity.ToTable("group_info");

            entity.Property(e => e.GroupId).HasColumnName("GROUP_ID");
            entity.Property(e => e.GroupAddress)
                .HasMaxLength(200)
                .HasColumnName("GROUP_ADDRESS");
            entity.Property(e => e.GroupDescription)
                .HasMaxLength(500)
                .HasColumnName("GROUP_DESCRIPTION");
            entity.Property(e => e.GroupEmail)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("GROUP_EMAIL");
            entity.Property(e => e.GroupEstablishedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("GROUP_ESTABLISHED_DATE");
            entity.Property(e => e.GroupName)
                .HasMaxLength(100)
                .HasColumnName("GROUP_NAME");
            entity.Property(e => e.GroupOwner)
                .HasMaxLength(100)
                .HasColumnName("GROUP_OWNER");
            entity.Property(e => e.GroupPhone)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("GROUP_PHONE");
            entity.Property(e => e.GroupStatus)
                .HasDefaultValue(1)
                .HasColumnName("GROUP_STATUS");
        });

        modelBuilder.Entity<Member>(entity =>
        {
            entity.HasKey(e => e.MemId).HasName("PK__member__1B42917C1A4A1737");

            entity.ToTable("member");

            entity.HasIndex(e => e.MemAccount, "UQ_MEMBER_ACCOUNT").IsUnique();

            entity.HasIndex(e => e.MemAccount, "idx_member_account");

            entity.Property(e => e.MemId).HasColumnName("MEM_ID");
            entity.Property(e => e.MemAccount)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MEM_ACCOUNT");
            entity.Property(e => e.MemAddress)
                .HasMaxLength(100)
                .HasColumnName("MEM_ADDRESS");
            entity.Property(e => e.MemBirthday).HasColumnName("MEM_BIRTHDAY");
            entity.Property(e => e.MemEmail)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MEM_EMAIL");
            entity.Property(e => e.MemGender)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("MEM_GENDER");
            entity.Property(e => e.MemGoogleUid)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MEM_GOOGLE_UID");
            entity.Property(e => e.MemImage)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MEM_IMAGE");
            entity.Property(e => e.MemName)
                .HasMaxLength(45)
                .HasColumnName("MEM_NAME");
            entity.Property(e => e.MemPassword)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MEM_PASSWORD");
            entity.Property(e => e.MemPhone)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MEM_PHONE");
            entity.Property(e => e.MemOpeningSeal)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasColumnName("MEM_OPENING_SEAL");
            entity.Property(e => e.MemCornerSeal)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasColumnName("MEM_CORNER_SEAL");
            entity.Property(e => e.MemStudioSeal)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasColumnName("MEM_STUDIO_SEAL");
            entity.Property(e => e.MemNameSeal)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasColumnName("MEM_NAME_SEAL");
            entity.Property(e => e.MemPicture)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasColumnName("MEM_PICTURE");
            entity.Property(e => e.MemStatus)
                .HasDefaultValue(1)
                .HasColumnName("MEM_STATUS");
            entity.Property(e => e.MemVerificationCode)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MEM_VERIFICATION_CODE");
            entity.Property(e => e.MemVerificationStatus).HasColumnName("MEM_VERIFICATION_STATUS");
        });

        modelBuilder.Entity<Feedback>(entity =>
        {
            entity.HasKey(e => e.FbId);

            entity.ToTable("feedback");

            entity.Property(e => e.FbId).HasColumnName("FB_ID");
            entity.Property(e => e.FbType)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FB_TYPE");
            entity.Property(e => e.FbContent)
                .HasMaxLength(2000)
                .HasColumnName("FB_CONTENT");
            entity.Property(e => e.FbEmail)
                .HasMaxLength(100)
                .HasColumnName("FB_EMAIL");
            entity.Property(e => e.FbSource)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FB_SOURCE");
            entity.Property(e => e.FbAccount)
                .HasMaxLength(60)
                .HasColumnName("FB_ACCOUNT");
            entity.Property(e => e.FbStatus).HasColumnName("FB_STATUS");
            entity.Property(e => e.FbNote)
                .HasMaxLength(500)
                .HasColumnName("FB_NOTE");
            entity.Property(e => e.FbCreateDate)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysdatetime())")
                .HasColumnName("FB_CREATE_DATE");
            entity.Property(e => e.FbUpdateBy)
                .HasMaxLength(100)
                .HasColumnName("FB_UPDATE_BY");
            entity.Property(e => e.FbUpdateDate)
                .HasPrecision(3)
                .HasColumnName("FB_UPDATE_DATE");
        });

        modelBuilder.Entity<Message>(entity =>
        {
            entity.HasKey(e => e.MsgId).HasName("PK__message__825DA51C24C10638");

            entity.ToTable("message");

            entity.Property(e => e.MsgId).HasColumnName("MSG_ID");
            entity.Property(e => e.ArtId).HasColumnName("ART_ID");
            entity.Property(e => e.MemId).HasColumnName("MEM_ID");
            entity.Property(e => e.MsgContent)
                .HasMaxLength(3000)
                .HasColumnName("MSG_CONTENT");
            entity.Property(e => e.MsgDirection).HasColumnName("MSG_DIRECTION");
            entity.Property(e => e.MsgImage)
                .HasMaxLength(100)
                .HasColumnName("MSG_IMAGE");
            entity.Property(e => e.MsgPicture)
                .HasMaxLength(300)
                .HasColumnName("MSG_PICTURE");
            entity.Property(e => e.MsgTime)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysdatetime())")
                .HasColumnName("MSG_TIME");
            entity.Property(e => e.RoomId).HasColumnName("ROOM_ID");
            entity.Property(e => e.AwId).HasColumnName("AW_ID");

            entity.HasIndex(e => new { e.RoomId, e.MsgId }, "idx_message_room_id");

            entity.HasOne(d => d.Aw).WithMany()
                .HasForeignKey(d => d.AwId)
                .HasConstraintName("message_artwork_fk");

            entity.HasOne(d => d.Art).WithMany(p => p.Messages)
                .HasForeignKey(d => d.ArtId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("message_artist_fk");

            entity.HasOne(d => d.Mem).WithMany(p => p.Messages)
                .HasForeignKey(d => d.MemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("message_member_fk");

            entity.HasOne(d => d.Room).WithMany(p => p.Messages)
                .HasForeignKey(d => d.RoomId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("message_chat_room_fk");
        });

        modelBuilder.Entity<MonthAlias>(entity =>
        {
            entity.HasKey(e => e.AliasId);

            entity.ToTable("month_alias");

            entity.HasIndex(e => new { e.AliasType, e.AliasTarget, e.AliasName }, "UQ_MONTH_ALIAS").IsUnique();

            entity.Property(e => e.AliasId).HasColumnName("ALIAS_ID");
            entity.Property(e => e.AliasDay).HasColumnName("ALIAS_DAY");
            entity.Property(e => e.AliasMonth).HasColumnName("ALIAS_MONTH");
            entity.Property(e => e.AliasName)
                .HasMaxLength(20)
                .HasColumnName("ALIAS_NAME");
            entity.Property(e => e.AliasNote)
                .HasMaxLength(200)
                .HasColumnName("ALIAS_NOTE");
            entity.Property(e => e.AliasStatus)
                .HasDefaultValue(1)
                .HasColumnName("ALIAS_STATUS");
            entity.Property(e => e.AliasTarget)
                .HasMaxLength(20)
                .HasColumnName("ALIAS_TARGET");
            entity.Property(e => e.AliasType)
                .HasMaxLength(10)
                .HasColumnName("ALIAS_TYPE");
        });

        modelBuilder.Entity<News>(entity =>
        {
            entity.HasKey(e => e.NewsId).HasName("PK__news__D55D99085766E53F");

            entity.ToTable("news");

            entity.Property(e => e.NewsType)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("NEWS_TYPE");
            entity.Property(e => e.NewsSummary)
                .HasMaxLength(300)
                .HasColumnName("NEWS_SUMMARY");
            entity.Property(e => e.NewsPicture)
                .HasMaxLength(300)
                .HasColumnName("NEWS_PICTURE");
            entity.Property(e => e.NewsLinkText)
                .HasMaxLength(20)
                .HasColumnName("NEWS_LINK_TEXT");
            entity.Property(e => e.NewsId).HasColumnName("NEWS_ID");
            entity.Property(e => e.NewsContent)
                .HasMaxLength(3000)
                .HasColumnName("NEWS_CONTENT");
            entity.Property(e => e.NewsCreateBy)
                .HasMaxLength(100)
                .HasColumnName("NEWS_CREATE_BY");
            entity.Property(e => e.NewsCreateDate)
                .HasDefaultValueSql("(sysdatetime())")
                .HasColumnType("datetime")
                .HasColumnName("NEWS_CREATE_DATE");
            entity.Property(e => e.NewsEnd)
                .HasColumnType("datetime")
                .HasColumnName("NEWS_END");
            entity.Property(e => e.NewsName)
                .HasMaxLength(50)
                .HasColumnName("NEWS_NAME");
            entity.Property(e => e.NewsStart)
                .HasColumnType("datetime")
                .HasColumnName("NEWS_START");
            entity.Property(e => e.NewsStatus)
                .HasDefaultValue(1)
                .HasColumnName("NEWS_STATUS");
            entity.Property(e => e.NewsUpdateBy)
                .HasMaxLength(100)
                .HasColumnName("NEWS_UPDATE_BY");
            entity.Property(e => e.NewsUpdateDate)
                .HasDefaultValueSql("(sysdatetime())")
                .HasColumnType("datetime")
                .HasColumnName("NEWS_UPDATE_DATE");
        });

        modelBuilder.Entity<Poetry>(entity =>
        {
            entity.HasKey(e => e.PoetryId).HasName("PK__poetry__0575DE224419093C");

            entity.ToTable("poetry");

            entity.HasIndex(e => e.AuthorId, "idx_poetry_author_id");

            entity.HasIndex(e => e.PoetryCreateBy, "idx_poetry_create_by");

            entity.Property(e => e.PoetryId).HasColumnName("POETRY_ID");
            entity.Property(e => e.AuthorId).HasColumnName("AUTHOR_ID");
            entity.Property(e => e.PoetryAnalysis)
                .HasColumnType("ntext")
                .HasColumnName("POETRY_ANALYSIS");
            entity.Property(e => e.PoetryCategory)
                .HasMaxLength(100)
                .HasColumnName("POETRY_CATEGORY");
            entity.Property(e => e.PoetryContent)
                .HasColumnType("ntext")
                .HasColumnName("POETRY_CONTENT");
            entity.Property(e => e.PoetryCreateBy)
                .HasMaxLength(100)
                .HasColumnName("POETRY_CREATE_BY");
            entity.Property(e => e.PoetryCreateDate)
                .HasDefaultValueSql("(sysdatetime())")
                .HasColumnType("datetime")
                .HasColumnName("POETRY_CREATE_DATE");
            entity.Property(e => e.PoetryKeywords)
                .HasMaxLength(500)
                .HasColumnName("POETRY_KEYWORDS");
            entity.Property(e => e.PoetryTitle)
                .HasMaxLength(255)
                .HasColumnName("POETRY_TITLE");
            entity.Property(e => e.PoetryTranslation)
                .HasColumnType("ntext")
                .HasColumnName("POETRY_TRANSLATION");
            entity.Property(e => e.PoetryUpdateBy)
                .HasMaxLength(100)
                .HasColumnName("POETRY_UPDATE_BY");
            entity.Property(e => e.PoetryUpdateDate)
                .HasDefaultValueSql("(sysdatetime())")
                .HasColumnType("datetime")
                .HasColumnName("POETRY_UPDATE_DATE");
            entity.Property(e => e.PoetryWordCount).HasColumnName("POETRY_WORD_COUNT");

            entity.HasOne(d => d.Author).WithMany(p => p.Poetries)
                .HasForeignKey(d => d.AuthorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("poetry_author_fk");
        });

        modelBuilder.Entity<Radical>(entity =>
        {
            entity.HasKey(e => e.RadicalId).HasName("PK__radical__901454227CC0E244");

            entity.ToTable("radical");

            entity.Property(e => e.RadicalId).HasColumnName("RADICAL_ID");
            entity.Property(e => e.RadicalSort).HasColumnName("RADICAL_SORT");
            entity.Property(e => e.RadicalStrokes).HasColumnName("RADICAL_STROKES");
            entity.Property(e => e.RadicalWord)
                .HasMaxLength(100)
                .HasColumnName("RADICAL_WORD");
        });

        modelBuilder.Entity<RadicalPic>(entity =>
        {
            entity.HasKey(e => e.RadicalPicId).HasName("PK__radical___45A6F3BB82A18532");

            entity.ToTable("radical_pic");

            entity.HasIndex(e => e.RadicalId, "idx_radical_pic_radical_id");

            entity.Property(e => e.RadicalPicId).HasColumnName("RADICAL_PIC_ID");
            entity.Property(e => e.RadicalCachePicture)
                .HasMaxLength(300)
                .HasColumnName("RADICAL_CACHE_PICTURE");
            entity.Property(e => e.RadicalCreateBy)
                .HasMaxLength(100)
                .HasColumnName("RADICAL_CREATE_BY");
            entity.Property(e => e.RadicalCreateDate)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysdatetime())")
                .HasColumnName("RADICAL_CREATE_DATE");
            entity.Property(e => e.RadicalId).HasColumnName("RADICAL_ID");
            entity.Property(e => e.RadicalImage)
                .HasMaxLength(100)
                .HasColumnName("RADICAL_IMAGE");
            entity.Property(e => e.RadicalName)
                .HasMaxLength(100)
                .HasColumnName("RADICAL_NAME");
            entity.Property(e => e.RadicalPicSort).HasColumnName("RADICAL_PIC_SORT");
            entity.Property(e => e.RadicalPicture)
                .HasMaxLength(300)
                .HasColumnName("RADICAL_PICTURE");
            entity.Property(e => e.RadicalUpdateBy)
                .HasMaxLength(100)
                .HasColumnName("RADICAL_UPDATE_BY");
            entity.Property(e => e.RadicalUpdateDate)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysdatetime())")
                .HasColumnName("RADICAL_UPDATE_DATE");
            entity.Property(e => e.StyleId).HasColumnName("STYLE_ID");

            entity.HasOne(d => d.Radical).WithMany(p => p.RadicalPics)
                .HasForeignKey(d => d.RadicalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("radical_pic_radical_fk");

            entity.HasOne(d => d.Style).WithMany(p => p.RadicalPics)
                .HasForeignKey(d => d.StyleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("radical_pic_style_fk");
        });

        modelBuilder.Entity<Style>(entity =>
        {
            entity.HasKey(e => e.StyleId).HasName("PK__style__056BC21C93493067");

            entity.ToTable("style");

            entity.Property(e => e.StyleId).HasColumnName("STYLE_ID");
            entity.Property(e => e.CatId).HasColumnName("CAT_ID");
            entity.Property(e => e.StyleDescription)
                .HasMaxLength(500)
                .HasColumnName("STYLE_DESCRIPTION");
            entity.Property(e => e.StyleKeyword)
                .HasMaxLength(200)
                .HasColumnName("STYLE_KEYWORD");
            entity.Property(e => e.StyleName)
                .HasMaxLength(30)
                .HasColumnName("STYLE_NAME");
            entity.Property(e => e.StyleStatus)
                .HasDefaultValue(1)
                .HasColumnName("STYLE_STATUS");

            entity.HasOne(d => d.Cat).WithMany(p => p.Styles)
                .HasForeignKey(d => d.CatId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("style_category_fk");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

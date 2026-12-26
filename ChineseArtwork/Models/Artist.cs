using System;
using System.Collections.Generic;

namespace ChineseArtwork.Models;

public partial class Artist
{
    public int ArtId { get; set; }

    public string ArtName { get; set; } = null!;

    public string ArtPhone { get; set; } = null!;

    public string? ArtGender { get; set; }

    public string? ArtGivenName { get; set; }

    public string? ArtCourtesyName { get; set; }

    public string? ArtPseudonymName { get; set; }

    public DateOnly? ArtBirthday { get; set; }

    public string? ArtPicture { get; set; }

    public string? ArtImage { get; set; }

    /// <summary>引首章的圖片路徑</summary>
    public string? ArtOpeningSeal { get; set; }

    /// <summary>壓角章的圖片路徑</summary>
    public string? ArtCornerSeal { get; set; }

    /// <summary>落款章（齋號、字號）的圖片路徑</summary>
    public string? ArtStudioSeal { get; set; }

    /// <summary>姓名章的圖片路徑</summary>
    public string? ArtNameSeal { get; set; }

    public string ArtAccount { get; set; } = null!;

    public string ArtPassword { get; set; } = null!;

    public string ArtEmail { get; set; } = null!;

    public string? ArtDescription { get; set; }

    public int ArtStatus { get; set; }

    /// <summary>1 時列在前台的駐站藝術家，會員可以聯絡；由本人決定</summary>
    public int ArtIsPublic { get; set; }

    public virtual ICollection<Artwork> Artworks { get; set; } = new List<Artwork>();

    public virtual ICollection<Association> Associations { get; set; } = new List<Association>();

    public virtual ICollection<Authority> Authorities { get; set; } = new List<Authority>();

    public virtual ICollection<ChatRoom> ChatRooms { get; set; } = new List<ChatRoom>();

    public virtual ICollection<Message> Messages { get; set; } = new List<Message>();
}

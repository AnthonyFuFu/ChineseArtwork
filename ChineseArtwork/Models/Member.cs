using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ChineseArtwork.Models;

public partial class Member
{
    public int MemId { get; set; }

    public string MemName { get; set; } = null!;

    public string MemAccount { get; set; } = null!;

    [JsonIgnore]
    public string MemPassword { get; set; } = null!;

    public string? MemGender { get; set; }

    public string? MemPhone { get; set; }

    public string MemEmail { get; set; } = null!;

    public string? MemAddress { get; set; }

    public DateOnly? MemBirthday { get; set; }

    public string? MemPicture { get; set; }

    public string? MemImage { get; set; }

    /// <summary>引首章的圖片路徑</summary>
    public string? MemOpeningSeal { get; set; }

    /// <summary>壓角章的圖片路徑</summary>
    public string? MemCornerSeal { get; set; }

    /// <summary>落款章（齋號、字號）的圖片路徑</summary>
    public string? MemStudioSeal { get; set; }

    /// <summary>姓名章的圖片路徑</summary>
    public string? MemNameSeal { get; set; }

    public int MemStatus { get; set; }

    public int MemVerificationStatus { get; set; }

    [JsonIgnore]
    public string? MemVerificationCode { get; set; }

    public string? MemGoogleUid { get; set; }

    public virtual ICollection<ChatRoom> ChatRooms { get; set; } = new List<ChatRoom>();

    public virtual ICollection<Message> Messages { get; set; } = new List<Message>();
}

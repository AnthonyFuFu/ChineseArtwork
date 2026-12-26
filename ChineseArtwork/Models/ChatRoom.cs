using System;
using System.Collections.Generic;

namespace ChineseArtwork.Models;

public partial class ChatRoom
{
    public int RoomId { get; set; }

    public string? RoomUrl { get; set; }

    public int RoomStatus { get; set; }

    public int RoomUpdateStatus { get; set; }

    public DateTime? RoomLastUpdate { get; set; }

    /// <summary>對話的藝術家；早期的資料可能沒有</summary>
    public int? ArtId { get; set; }

    /// <summary>對話的會員；早期的資料可能沒有</summary>
    public int? MemId { get; set; }

    /// <summary>藝術家讀到的最後一則訊息</summary>
    public int RoomArtRead { get; set; }

    /// <summary>會員讀到的最後一則訊息</summary>
    public int RoomMemRead { get; set; }

    public virtual Artist? Art { get; set; }

    public virtual Member? Mem { get; set; }

    public virtual ICollection<Message> Messages { get; set; } = new List<Message>();
}

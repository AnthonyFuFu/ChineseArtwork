using System;
using System.Collections.Generic;

namespace ChineseArtwork.Models;

public partial class Banner
{
    public int BanId { get; set; }

    public int NewsId { get; set; }

    public string? BanPicture { get; set; }

    public string? BanImage { get; set; }

    public string? BanTitle { get; set; }

    public string? BanSubtitle { get; set; }

    public string? BanDescription { get; set; }

    public string? BanButtonText { get; set; }

    public string? BanAlignment { get; set; }

    public virtual News News { get; set; } = null!;
}

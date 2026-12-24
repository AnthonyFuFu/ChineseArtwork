using System;
using System.Collections.Generic;

namespace ChineseArtwork.Models;

public partial class FamousArtwork
{
    public int FmsAwId { get; set; }

    public int? FmsArtId { get; set; }

    public int CatId { get; set; }

    public int StyleId { get; set; }

    public string FmsAwTitle { get; set; } = null!;

    public string? FmsAwDimension { get; set; }

    public int FmsAwStatus { get; set; }

    public string FmsAwCreateBy { get; set; } = null!;

    public DateTime? FmsAwCreateDate { get; set; }

    public string FmsAwUpdateBy { get; set; } = null!;

    public DateTime? FmsAwUpdateDate { get; set; }

    public string? FmsAwCreator { get; set; }

    public string? FmsAwEra { get; set; }

    public string? FmsAwMedium { get; set; }

    public string? FmsAwCollection { get; set; }

    public virtual Category Cat { get; set; } = null!;

    public virtual ICollection<FamousArtworkPic> FamousArtworkPics { get; set; } = new List<FamousArtworkPic>();

    public virtual FamousArtist? FmsArt { get; set; }

    public virtual Style Style { get; set; } = null!;
}

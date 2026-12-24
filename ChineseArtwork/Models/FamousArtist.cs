using System;
using System.Collections.Generic;

namespace ChineseArtwork.Models;

public partial class FamousArtist
{
    public int FmsArtId { get; set; }

    public string FmsArtName { get; set; } = null!;

    public string? FmsArtGender { get; set; }

    public string? FmsArtGivenName { get; set; }

    public string? FmsArtCourtesyName { get; set; }

    public string? FmsArtPseudonymName { get; set; }

    public string? FmsArtDescription { get; set; }

    public string? FmsArtPicture { get; set; }

    public string? FmsArtImage { get; set; }

    public string? FmsArtPeriod { get; set; }

    public string? FmsArtEra { get; set; }

    public string? FmsArtField { get; set; }

    public string? FmsArtWorks { get; set; }

    public virtual ICollection<FamousArtwork> FamousArtworks { get; set; } = new List<FamousArtwork>();
}

using System;
using System.Collections.Generic;

namespace ChineseArtwork.Models;

public partial class Couplet
{
    public int CoupletId { get; set; }

    public string CoupletType { get; set; } = null!;

    public string CoupletUpper { get; set; } = null!;

    public string? CoupletLower { get; set; }

    public string? CoupletBanner { get; set; }

    public string? CoupletNote { get; set; }

    public string? CoupletSource { get; set; }

    public int CoupletStatus { get; set; }

    public string CoupletCreateBy { get; set; } = null!;

    public DateTime? CoupletCreateDate { get; set; }

    public string CoupletUpdateBy { get; set; } = null!;

    public DateTime? CoupletUpdateDate { get; set; }
}

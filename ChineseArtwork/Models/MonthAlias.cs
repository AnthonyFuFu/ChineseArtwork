using System;
using System.Collections.Generic;

namespace ChineseArtwork.Models;

public partial class MonthAlias
{
    public int AliasId { get; set; }

    public string AliasType { get; set; } = null!;

    public int? AliasMonth { get; set; }

    public int? AliasDay { get; set; }

    public string AliasTarget { get; set; } = null!;

    public string AliasName { get; set; } = null!;

    public string? AliasNote { get; set; }

    public int AliasStatus { get; set; }
}

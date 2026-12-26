namespace ChineseArtwork.Models;

/// <summary>前台寄給管理員的意見回報</summary>
public partial class Feedback
{
    public int FbId { get; set; }

    /// <summary>problem、suggestion、account 或 other</summary>
    public string FbType { get; set; } = null!;

    public string FbContent { get; set; } = null!;

    /// <summary>希望收到回覆時留的信箱</summary>
    public string? FbEmail { get; set; }

    /// <summary>web、ios 或 android</summary>
    public string FbSource { get; set; } = null!;

    /// <summary>登入時送出的帳號；沒有登入為 null</summary>
    public string? FbAccount { get; set; }

    /// <summary>0:還沒處理 1:已處理</summary>
    public int FbStatus { get; set; }

    /// <summary>管理員的處理紀錄，不會顯示在前台</summary>
    public string? FbNote { get; set; }

    public DateTime? FbCreateDate { get; set; }

    public string? FbUpdateBy { get; set; }

    public DateTime? FbUpdateDate { get; set; }
}

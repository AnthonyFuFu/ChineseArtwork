namespace ChineseArtwork.Models;

/// <summary>可以登入前台的帳號；會員與藝術家欄位名稱不同，前台功能以這個介面共用</summary>
public interface ISiteAccount
{
    /// <summary>member 或 artist</summary>
    string Kind { get; }
    int Id { get; }
    string Account { get; }
    string Password { get; set; }
    string Name { get; set; }
    string Email { get; set; }

    /// <summary>後台的貢獻以姓名統計，藝術家不能自行改名</summary>
    bool CanRename { get; }

    string? Avatar { get; set; }
    string? OpeningSeal { get; set; }
    string? CornerSeal { get; set; }
    string? StudioSeal { get; set; }
    string? NameSeal { get; set; }
}

public partial class Member : ISiteAccount
{
    public const string AccountKind = "member";

    string ISiteAccount.Kind => AccountKind;
    int ISiteAccount.Id => MemId;
    string ISiteAccount.Account => MemAccount;
    string ISiteAccount.Password { get => MemPassword; set => MemPassword = value; }
    string ISiteAccount.Name { get => MemName; set => MemName = value; }
    string ISiteAccount.Email { get => MemEmail; set => MemEmail = value; }
    bool ISiteAccount.CanRename => true;
    string? ISiteAccount.Avatar { get => MemPicture; set => (MemPicture, MemImage) = (value, Path.GetFileName(value)); }
    string? ISiteAccount.OpeningSeal { get => MemOpeningSeal; set => MemOpeningSeal = value; }
    string? ISiteAccount.CornerSeal { get => MemCornerSeal; set => MemCornerSeal = value; }
    string? ISiteAccount.StudioSeal { get => MemStudioSeal; set => MemStudioSeal = value; }
    string? ISiteAccount.NameSeal { get => MemNameSeal; set => MemNameSeal = value; }
}

public partial class Artist : ISiteAccount
{
    public const string AccountKind = "artist";

    string ISiteAccount.Kind => AccountKind;
    int ISiteAccount.Id => ArtId;
    string ISiteAccount.Account => ArtAccount;
    string ISiteAccount.Password { get => ArtPassword; set => ArtPassword = value; }
    string ISiteAccount.Name { get => ArtName; set => ArtName = value; }
    string ISiteAccount.Email { get => ArtEmail; set => ArtEmail = value; }
    bool ISiteAccount.CanRename => false;
    string? ISiteAccount.Avatar { get => ArtPicture; set => (ArtPicture, ArtImage) = (value, Path.GetFileName(value)); }
    string? ISiteAccount.OpeningSeal { get => ArtOpeningSeal; set => ArtOpeningSeal = value; }
    string? ISiteAccount.CornerSeal { get => ArtCornerSeal; set => ArtCornerSeal = value; }
    string? ISiteAccount.StudioSeal { get => ArtStudioSeal; set => ArtStudioSeal = value; }
    string? ISiteAccount.NameSeal { get => ArtNameSeal; set => ArtNameSeal = value; }
}

using ChineseArtwork.Models;

namespace ChineseArtwork.Services.Interfaces
{
    public interface IMemberService
    {
        IEnumerable<Member> GetAllMembers();
        Member GetMemberById(int id);
    }
}

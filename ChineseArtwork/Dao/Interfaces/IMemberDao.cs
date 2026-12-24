using ChineseArtwork.Models;

namespace ChineseArtwork.Dao.Interfaces
{
    public interface IMemberDao
    {
        IEnumerable<Member> GetAll();
        Member GetById(int id);
    }
}

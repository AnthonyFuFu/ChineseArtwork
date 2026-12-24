using ChineseArtwork.Dao.Interfaces;
using ChineseArtwork.Models;
using ChineseArtwork.Services.Interfaces;

namespace ChineseArtwork.Services.Implementations
{
    public class MemberService : IMemberService
    {
        private readonly IMemberDao _memberDao;

        public MemberService(IMemberDao memberDao)
        {
            _memberDao = memberDao;
        }

        public IEnumerable<Member> GetAllMembers()
        {
            return _memberDao.GetAll();
        }

        public Member GetMemberById(int id)
        {
            return _memberDao.GetById(id);
        }
    }
}

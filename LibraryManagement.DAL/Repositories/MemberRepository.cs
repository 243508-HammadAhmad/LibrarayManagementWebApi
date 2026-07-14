using DAL.Data;
using DAL.Interfaces;
using DAL.Interfaces.Generaic;

using DAL.Models;

namespace DAL.Repositories
{
    public class MemberRepository : GeneraicRepository<Member>, IMemberRepository
    {
        public MemberRepository(APPDbContext context)
            : base(context)
        {
        }
    }
}
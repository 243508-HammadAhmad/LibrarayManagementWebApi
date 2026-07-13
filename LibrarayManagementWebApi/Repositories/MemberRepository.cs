
using LibrarayManagementWebApi.Data;
using LibrarayManagementWebApi.Interfaces;
using LibrarayManagementWebApi.Models;

namespace LibrarayManagementWebApi.Repositories
{
    public class MemberRepository : GeneraicRepository<Member>, IMemberRepository
    {
        public MemberRepository(LiraryManagementWebApiContext context)
            : base(context)
        {
        }
    }
}
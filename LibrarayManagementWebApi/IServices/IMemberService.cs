using LibrarayManagementWebApi.DTOs.MemberDTOs;

namespace LibraryManagement.API.IServices
{
    public interface IMemberService
    {
        IEnumerable<MemberDto> GetAll();
        MemberDto? GetById(int id);
        void Add(CreateMemberDTOs dto);
        void Update(UpdateMemberDTOs dto);
        void Delete(int id);

    }
}

using Shared.DTO.MemberDTOs;

namespace BAL.IServices
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberDto>> GetAllAsync();
        Task<MemberDto?> GetByIdAsync(int id);
        Task Add(CreateMemberDTOs dto);
        Task Update(UpdateMemberDTOs dto);
        Task Delete(int id);

    }
}

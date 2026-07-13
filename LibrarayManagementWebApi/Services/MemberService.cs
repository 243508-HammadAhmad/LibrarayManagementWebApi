using LibrarayManagementWebApi.Interfaces.IServices;
using LibrarayManagementWebApi.DTOs.MemberDTOs;
using LibrarayManagementWebApi.Interfaces;
using LibrarayManagementWebApi.Models;

namespace LibrarayManagementWebApi.Services
{
    public class MembersService : IMemberService
    {
        protected readonly IUnitOfWork _unitOfWork;

        public MembersService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<MemberDto> GetAll()
        {
            var members = _unitOfWork.Member.GetAll();

            return members.Select(m => new MemberDto
            {
                MemberId = m.MemberId,
                FullName = m.FullName,
                Email = m.Email,
                Phone = m.Phone,
                Address = m.Address
            });
        }

        public MemberDto? GetById(int id)
        {
            var member = _unitOfWork.Member.GetById(id);

            if (member == null)
                return null;

            return new MemberDto
            {
                MemberId = member.MemberId,
                FullName = member.FullName,
                Email = member.Email,
                Phone = member.Phone,
                Address = member.Address
            };
        }

        public void Add(CreateMemberDTOs dto)
        {
            var member = new Member
            {
                FullName = dto.FullName,
                Email = dto.Email,
                Phone = dto.Phone,
                Address = dto.Address
            };

            _unitOfWork.Member.Add(member);
            _unitOfWork.SaveChanges();
        }

        public void Update(UpdateMemberDTOs dto)
        {
            var member = _unitOfWork.Member.GetById(dto.MemberId);

           
            if (member == null)
                return;

            member.FullName = dto.FullName;
            member.Email = dto.Email;
            member.Phone = dto.Phone;
            member.Address = dto.Address;

            _unitOfWork.Member.Update(member);
            _unitOfWork.SaveChanges();
        }

        public void Delete(int id)
        {
            var member = _unitOfWork.Member.GetById(id);

            if (member == null)
                return;

            _unitOfWork.Member.Delete(member);
            _unitOfWork.SaveChanges();
        }
    }
}

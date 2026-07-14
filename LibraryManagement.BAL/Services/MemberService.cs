using Shared.DTO.MemberDTOs;
using DAL.Models;
using DAL.Interfaces;
using BAL.IServices;
using System.Runtime.CompilerServices;
using BAL.Mappings;
using AutoMapper;

namespace BAL.Services
{
    public class MembersService : IMemberService
    {
        protected readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public MembersService(IUnitOfWork unitOfWork,IMapper mapper)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<MemberDto> GetAll()
        {
            var members = _unitOfWork.Repository<IMemberRepository>().GetAll();

            return _mapper.Map<IEnumerable<MemberDto>>(members);
        }

        public MemberDto? GetById(int id)
        {
            var member = _unitOfWork.Repository<IMemberRepository>().GetById(id);

            if (member == null)
                return null;

            return _mapper.Map<MemberDto>(member);
        }

        public void Add(CreateMemberDTOs dto)
        {
           Member member= _mapper.Map<Member>(dto);

            _unitOfWork.Repository<IMemberRepository>().Add(member);
            _unitOfWork.SaveChanges();
        }

        public void Update(UpdateMemberDTOs dto)
        {
            var member = _unitOfWork.Repository<IMemberRepository>().GetById(dto.MemberId);

           
            if (member == null)
                return;

            _mapper.Map(dto, member);
            _unitOfWork.Repository<IMemberRepository>().Update(member);
            _unitOfWork.SaveChanges();
        }

        public void Delete(int id)
        {
            var member = _unitOfWork.Repository<IMemberRepository>().GetById(id);

            if (member == null)
                return;

            _unitOfWork.Repository<IMemberRepository>().Delete(member);
            _unitOfWork.SaveChanges();
        }
    }
}

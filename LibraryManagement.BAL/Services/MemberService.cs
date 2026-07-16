using AutoMapper;
using BAL.Exceptions;
using BAL.IServices;
using BAL.Mappings;
using DAL.Interfaces;
using DAL.Models;
using Shared.DTO.MemberDTOs;
using System.Runtime.CompilerServices;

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

        public async Task<IEnumerable<MemberDto>> GetAllAsync()
        {
            var members =await _unitOfWork.Repository<IMemberRepository>().GetAllAsync();

            return _mapper.Map<IEnumerable<MemberDto>>(members);
        }

        public async Task<MemberDto?> GetByIdAsync(int id)
        {
            var member =await _unitOfWork.Repository<IMemberRepository>().GetByIdAsync(id);

            if (member == null)
                throw new NotFoundException("Not Found");

            return _mapper.Map<MemberDto>(member);
        }

        public async Task Add(CreateMemberDTOs dto)
        {
           Member member= _mapper.Map<Member>(dto);

            await _unitOfWork.Repository<IMemberRepository>().Add(member);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task Update(UpdateMemberDTOs dto)
        {
            var member =await _unitOfWork.Repository<IMemberRepository>().GetByIdAsync(dto.MemberId);

           
            if (member == null)
                throw new NotFoundException("Not Found");
            _mapper.Map(dto, member);
            _unitOfWork.Repository<IMemberRepository>().Update(member);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task Delete(int id)
        {
            var member =await _unitOfWork.Repository<IMemberRepository>().GetByIdAsync(id);

            if (member == null)
                throw new NotFoundException("Not Found");

            _unitOfWork.Repository<IMemberRepository>().Delete(member);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}

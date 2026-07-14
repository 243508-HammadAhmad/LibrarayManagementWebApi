using AutoMapper;
using DAL.Models;
using Shared.DTO.MemberDTOs;

namespace BAL.Mappings
{
    public class MemberProfile:Profile
    {

        public MemberProfile(){
            CreateMap<Member,MemberDto>();
            CreateMap<CreateMemberDTOs, Member>();
            CreateMap< Member,UpdateMemberDTOs>().ReverseMap();

        }


    }



}

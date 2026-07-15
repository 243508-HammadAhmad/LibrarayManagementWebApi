using Shared.DTO.AuthorDTOs;
using AutoMapper;
using DAL.Models;
using Microsoft.Data.SqlClient;

namespace BAL.Mappings
{
    public class AuthorProfile:Profile
    {

        public AuthorProfile() {

             CreateMap<Author, AuthorDto>()
                .ForMember(dest => dest.Id,
                    opt => opt.MapFrom(src => src.AuthorId))
                .ForMember(dest => dest.FullName,
                    opt => opt.MapFrom(src => src.Name));

            CreateMap<CreateAuthorDTO, Author>()
                .ForMember(dest => dest.Name,
                o => o.MapFrom(src => src.FullName));


            CreateMap<UpdateAuthorDTO, Author>()
    .ForMember(dest => dest.AuthorId,
        opt => opt.MapFrom(src => src.Id))
    .ForMember(dest => dest.Name,
        opt => opt.MapFrom(src => src.FullName));

            CreateMap<Author, UpdateAuthorDTO>()
                .ForMember(dest => dest.Id,
                    opt => opt.MapFrom(src => src.AuthorId))
                .ForMember(dest => dest.FullName,
                    opt => opt.MapFrom(src => src.Name));



        }

    }
}

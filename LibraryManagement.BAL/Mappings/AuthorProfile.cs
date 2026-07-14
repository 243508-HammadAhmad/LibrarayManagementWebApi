using Shared.DTO.AuthorDTOs;
using AutoMapper;
using DAL.Models;

namespace BAL.Mappings
{
    public class AuthorProfile:Profile
    {

        public AuthorProfile() {
        
            CreateMap<Author, AuthorDto>();

            CreateMap<CreateAuthorDTO, Author>();
            CreateMap<UpdateAuthorDTO, Author>().ReverseMap();




        }

    }
}

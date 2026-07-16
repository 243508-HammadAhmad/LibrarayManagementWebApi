using AutoMapper;
using DAL.Models;
using Shared.DTO.CategoryDTOs.PublisherDTOs;
namespace BAL.Mappings
{
    public class PublisherProfile:Profile
    {

        public PublisherProfile() {
            CreateMap<Publisher, PublisherDto>();

            CreateMap<CreatePublisherDTOs, Publisher>();

            CreateMap<Publisher, UpdatePublisherDTOs>()
                .ReverseMap();

        }



    }
}

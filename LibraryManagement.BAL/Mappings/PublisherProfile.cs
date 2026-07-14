using AutoMapper;
using Shared.DTO.PublisherDTOs;
using DAL.Models;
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

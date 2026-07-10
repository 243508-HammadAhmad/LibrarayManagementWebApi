using LibrarayManagementWebApi.DTOs.AuthorDTOs;
using LibrarayManagementWebApi.DTOs.PublisherDTOs;

namespace LibrarayManagementWebApi.Interfaces.IServices
{
    public interface IPublisherService
    {
        IEnumerable<PublisherDto> GetAll();
        PublisherDto? GetById(int id);
        void Add(CreatePublisherDTOs dto);
        void Update(UpdatePublisherDTOs dto);
        void Delete(int id);

    }
}

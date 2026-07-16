using Shared.DTO.CategoryDTOs.PublisherDTOs;

namespace BAL.IServices
{
    public interface IPublisherService
    {
        Task<IEnumerable<PublisherDto>> GetAllAsync();
        Task<PublisherDto?> GetByIdAsync(int id);
        Task Add(CreatePublisherDTOs dto);
        Task Update(UpdatePublisherDTOs dto);
        Task Delete(int id);

    }
}

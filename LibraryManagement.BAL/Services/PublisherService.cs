using Shared.DTO.PublisherDTOs;
using DAL.Models;
using DAL.Interfaces;
using BAL.IServices;
using BAL.Mappings;
using AutoMapper;

namespace BAL.Services
{
    public class PublisherService :IPublisherService
    {
        protected IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public PublisherService(IUnitOfWork unitOfWork,IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<IEnumerable<PublisherDto>> GetAllAsync()
        {
            var publishers = await _unitOfWork.Repository<IPublisherRepository>().GetAllAsync();

            return _mapper.Map<IEnumerable<PublisherDto>>(publishers);
        }


        public async Task<PublisherDto?> GetByIdAsync(int id)
        {
            var publishers =await _unitOfWork.Repository<IPublisherRepository>().GetByIdAsync(id);

            if (publishers == null)
                return null;

            return _mapper.Map<PublisherDto>(publishers);
                 
                }

        public async Task Add(CreatePublisherDTOs dto)
        {

            Publisher publisher = _mapper.Map<Publisher>(dto);

            await _unitOfWork.Repository<IPublisherRepository>().Add(publisher);
            await _unitOfWork.SaveChangesAsync();


        }

        public async Task Update(UpdatePublisherDTOs dto)
        {
            var publisher =await _unitOfWork.Repository<IPublisherRepository>().GetByIdAsync(dto.PublisherId);

            _mapper.Map(dto, publisher);

            _unitOfWork.Repository<IPublisherRepository>().Update(publisher);
            await _unitOfWork.SaveChangesAsync();

        }

        public async Task Delete(int id)
        {

            var publisher =await  _unitOfWork.Repository<IPublisherRepository>().GetByIdAsync(id);
            if (publisher == null)
                return;


            _unitOfWork.Repository<IPublisherRepository>().Delete(publisher);
            await _unitOfWork.SaveChangesAsync();

        }

    }
}

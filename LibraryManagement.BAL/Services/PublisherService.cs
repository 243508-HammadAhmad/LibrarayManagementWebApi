using AutoMapper;
using BAL.Exceptions;
using BAL.IServices;
using BAL.Mappings;
using DAL.Interfaces;
using DAL.Models;
using Shared.DTO.CategoryDTOs.PublisherDTOs;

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
                throw new NotFoundException("Not Found");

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
            if(publisher == null)
                throw new NotFoundException("Not Found");
            _mapper.Map(dto, publisher);

            _unitOfWork.Repository<IPublisherRepository>().Update(publisher);
            await _unitOfWork.SaveChangesAsync();

        }

        public async Task Delete(int id)
        {

            var publisher =await  _unitOfWork.Repository<IPublisherRepository>().GetByIdAsync(id);
            if (publisher == null)
                throw new NotFoundException("Not Found");


            _unitOfWork.Repository<IPublisherRepository>().Delete(publisher);
            await _unitOfWork.SaveChangesAsync();

        }

    }
}

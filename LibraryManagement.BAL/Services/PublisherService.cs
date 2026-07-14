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
        public IEnumerable<PublisherDto> GetAll()
        {
            var publishers = _unitOfWork.Repository<IPublisherRepository>().GetAll();

            return _mapper.Map<IEnumerable<PublisherDto>>(publishers);
        }


        public PublisherDto? GetById(int id)
        {
            var publishers = _unitOfWork.Repository<IPublisherRepository>().GetById(id);

            if (publishers == null)
                return null;

            return _mapper.Map<PublisherDto>(publishers);
                 
                }

        public void Add(CreatePublisherDTOs dto)
        {

            Publisher publisher = _mapper.Map<Publisher>(dto);

            _unitOfWork.Repository<IPublisherRepository>().Add(publisher);
            _unitOfWork.SaveChanges();


        }

        public void Update(UpdatePublisherDTOs dto)
        {
            var publisher = _unitOfWork.Repository<IPublisherRepository>().GetById(dto.PublisherId);

            _mapper.Map(dto, publisher);

            _unitOfWork.Repository<IPublisherRepository>().Update(publisher);
            _unitOfWork.SaveChanges();

        }

        public void Delete(int id)
        {

            var publisher = _unitOfWork.Repository<IPublisherRepository>().GetById(id);
            if (publisher == null)
                return;


            _unitOfWork.Repository<IPublisherRepository>().Delete(publisher);
            _unitOfWork.SaveChanges();

        }

    }
}

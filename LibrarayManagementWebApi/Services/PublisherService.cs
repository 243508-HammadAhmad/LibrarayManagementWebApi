using LibrarayManagementWebApi.DTOs.AuthorDTOs;
using LibrarayManagementWebApi.Interfaces;

using LibrarayManagementWebApi.Models;
using LibrarayManagementWebApi.DTOs.PublisherDTOs;
using LibrarayManagementWebApi.Interfaces.IServices;

namespace LibrarayManagementWebApi.Services
{
    public class PublisherService :IPublisherService
    {
        protected IUnitOfWork _unitOfWork;
        public PublisherService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public IEnumerable<PublisherDto> GetAll()
        {
            var publishers = _unitOfWork.Repository<IPublisherRepository>().GetAll();

            return publishers.Select(a => new PublisherDto
            {
                PublisherId = a.PublisherId,
                PublisherName = a.PublisherName,
                City = a.City
            });
        }


        public PublisherDto? GetById(int id)
        {
            var publishers = _unitOfWork.Repository<IPublisherRepository>().GetById(id);

            if (publishers == null)
                return null;

            return new PublisherDto
            {
                PublisherId = publishers.PublisherId,
                PublisherName = publishers.PublisherName,
                City = publishers.City,
            };
        }

        public void Add(CreatePublisherDTOs dto)
        {

            var publisher = new Publisher
            {
                PublisherName = dto.PublisherName,
                City = dto.City
            };
            _unitOfWork.Repository<IPublisherRepository>().Add(publisher);
            _unitOfWork.SaveChanges();


        }

        public void Update(UpdatePublisherDTOs dto)
        {
            var publisher = _unitOfWork.Repository<IPublisherRepository>().GetById(dto.PublisherId);

            publisher.PublisherName = dto.PublisherName;
            publisher.City = dto.City;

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

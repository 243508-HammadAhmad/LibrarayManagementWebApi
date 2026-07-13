using LibrarayManagementWebApi.DTOs.AuthorDTOs;



using LibrarayManagementWebApi.Models;
using LibrarayManagementWebApi.Interfaces;
using LibrarayManagementWebApi.Interfaces.IServices;

namespace LibrarayManagementWebApi.Services
{
    public class AuthorService:IAuthorService
    {
        protected IUnitOfWork _unitOfWork;
        public AuthorService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public IEnumerable<AuthorDto> GetAll()
        {
            var authors = _unitOfWork.Repository<IAuthorRepository>().GetAll();

            return authors.Select(a => new AuthorDto
            {
                AuthorId = a.AuthorId,
                Name = a.Name,
                Country=a.Country
            });
        }


        public AuthorDto? GetById(int id)
        {
            var author = _unitOfWork.Repository<IAuthorRepository>().GetById(id);

            if (author == null)
                return null;

            return new AuthorDto
            {
                AuthorId = author.AuthorId,
                Name = author.Name,
                Country = author.Country
            };
        }

        public void Add(CreateAuthorDTOs dto) {

            var author=new Author
            {
                Name = dto.Name,
                Country = dto.Country
            };
            _unitOfWork.Repository<IAuthorRepository>().Add(author);
            _unitOfWork.SaveChanges();


        }

        public void Update(UpdateAuthorDTOs dto)
        {var author=_unitOfWork.Repository<IAuthorRepository>().GetById(dto.AuthorId);

            author.Name = dto.Name;
            author.Country = dto.Country;

            _unitOfWork.Repository<IAuthorRepository>().Update(author);
            _unitOfWork.SaveChanges();
            
        }

        public void Delete(int id)
        { 

            var author = _unitOfWork.Repository<IAuthorRepository>().GetById(id);
            if(author == null)
           return; 

            
            _unitOfWork.Repository<IAuthorRepository>().Delete(author);
            _unitOfWork.SaveChanges();
            
                            }

        }
}

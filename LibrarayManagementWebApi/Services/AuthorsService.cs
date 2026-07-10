using LibrarayManagementWebApi.Interfaces.IServices;
using LibrarayManagementWebApi.DTOs.AuthorDTOs;
using LibrarayManagementWebApi.Interfaces;

using LibrarayManagementWebApi.Models;

namespace LibrarayManagementWebApi.Services
{
    public class AuthorsService:IAuthorService
    {
        protected IUnitOfWork _unitOfWork;
        public AuthorsService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public IEnumerable<AuthorDto> GetAll()
        {
            var authors = _unitOfWork.Author.GetAll();

            return authors.Select(a => new AuthorDto
            {
                AuthorId = a.AuthorId,
                Name = a.Name,
                Country=a.Country
            });
        }


        public AuthorDto? GetById(int id)
        {
            var author = _unitOfWork.Author.GetById(id);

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
            _unitOfWork.Author.Add(author);
            _unitOfWork.SaveChanges();


        }

        public void Update(UpdateAuthorDTOs dto)
        {var author=_unitOfWork.Author.GetById(dto.AuthorId);

            author.Name = dto.Name;
            author.Country = dto.Country;

            _unitOfWork.Author.Update(author);
            _unitOfWork.SaveChanges();
            
        }

        public void Delete(int id)
        { 

            var author = _unitOfWork.Author.GetById(id);
            if(author == null)
           return; 

            
            _unitOfWork.Author.Delete(author);
            _unitOfWork.SaveChanges();
            
                            }

        }
}

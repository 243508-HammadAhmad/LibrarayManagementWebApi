using AutoMapper;
using BAL.IServices;
using BAL.Mappings;
using DAL.Interfaces;
using DAL.Models;
using Shared.DTO.AuthorDTOs;

namespace BAL.Services
{
    public class AuthorService:IAuthorService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public AuthorService(IUnitOfWork unitOfWork,IMapper mappings)
        {
            _unitOfWork = unitOfWork;
            _mapper = mappings;
        }
        public IEnumerable<AuthorDto> GetAll()
        {
            var authors = _unitOfWork.Repository<IAuthorRepository>().GetAll();

            return _mapper.Map<IEnumerable<AuthorDto>>(authors);
        }


        public AuthorDto? GetById(int id)
        {
            var author = _unitOfWork.Repository<IAuthorRepository>().GetById(id);

            if (author == null)
                return null;

            return _mapper.Map<AuthorDto>(author);
        }

        public void Add(CreateAuthorDTO dto) {

            Author author = _mapper.Map<Author>(dto);
            _unitOfWork.Repository<IAuthorRepository>().Add(author);
            _unitOfWork.SaveChanges();


        }

        public void Update(UpdateAuthorDTO dto)
        {var author=_unitOfWork.Repository<IAuthorRepository>().GetById(dto.AuthorId);

            _mapper.Map(dto, author);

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

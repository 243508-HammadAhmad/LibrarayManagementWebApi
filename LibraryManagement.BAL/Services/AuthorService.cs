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
        public async Task<IEnumerable<AuthorDto>> GetAllAsync()
        {
            var authors = await _unitOfWork.Repository<IAuthorRepository>().GetAllAsync();

            return _mapper.Map<IEnumerable<AuthorDto>>(authors);
        }


        public async Task< AuthorDto?> GetByIdAsync(int id)
        {
            var author = await _unitOfWork.Repository<IAuthorRepository>().GetByIdAsync(id);

            if (author == null)
                return null;

            return _mapper.Map<AuthorDto>(author);
        }

        public async  Task Add(CreateAuthorDTO dto) {

            Author author = _mapper.Map<Author>(dto);
            await _unitOfWork.Repository<IAuthorRepository>().Add(author);
           await _unitOfWork.SaveChangesAsync();


        }

        public async Task Update(UpdateAuthorDTO dto)
        {var author=await _unitOfWork.Repository<IAuthorRepository>().GetByIdAsync(dto.Id);

            _mapper.Map(dto, author);
         

            _unitOfWork.Repository<IAuthorRepository>().Update(author);
            await _unitOfWork.SaveChangesAsync();

        }

        public async Task Delete(int id)
        { 

            var author =await _unitOfWork.Repository<IAuthorRepository>().GetByIdAsync(id);
            if(author == null)
           return; 

            
            _unitOfWork.Repository<IAuthorRepository>().Delete(author);
            await _unitOfWork.SaveChangesAsync();

        }

        }
}

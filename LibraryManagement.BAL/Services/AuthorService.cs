using AutoMapper;
using BAL.IServices;
using BAL.Mappings;
using DAL.Interfaces;
using DAL.Models;
using Shared.DTO.AuthorDTOs;
using BAL.Exceptions;
using Microsoft.Extensions.Logging;
using Shared.Results;

namespace BAL.Services
{
    public class AuthorService:IAuthorService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<AuthorService> _logger;
        public AuthorService(IUnitOfWork unitOfWork,IMapper mappings,ILogger<AuthorService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mappings;
            _logger = logger;
        }
        public async Task<IEnumerable<AuthorDto>> GetAllAsync()
        {
            _logger.LogInformation("Fetching All Books");
            var authors = await _unitOfWork.Repository<IAuthorRepository>().GetAllAsync();
            _logger.LogInformation("Fetched books "+ authors.Count());

            return _mapper.Map<IEnumerable<AuthorDto>>(authors);
        }


        public async Task<Result< AuthorDto?>> GetByIdAsync(int id)
        {

            _logger.LogInformation("Fetching Book By Its Id");
            var author = await _unitOfWork.Repository<IAuthorRepository>().GetByIdAsync(id);
            _logger.LogInformation("Book Fetched");

            if (author == null)
            {
                return Result<AuthorDto>.Failure(new Error("Author.Notfound","Notfound"));
            }
                
            var dto = _mapper.Map<AuthorDto>(author);

            return Result<AuthorDto>.Success(dto);
        }

        public async  Task<Result> Add(CreateAuthorDTO dto) {

            var author = Author.Create(dto.FullName,dto.Country);
            await _unitOfWork.Repository<IAuthorRepository>().Add(author);
           await _unitOfWork.SaveChangesAsync();
            return Result.Success();

        }

        public async Task Update(UpdateAuthorDTO dto)
        {var author=await _unitOfWork.Repository<IAuthorRepository>().GetByIdAsync(dto.Id);
            if(author == null)
            {
                throw new NotFoundException("Not found");
            }
            author.Update(dto.FullName,dto.Country);
            
         
            
            _unitOfWork.Repository<IAuthorRepository>().Update(author);
            await _unitOfWork.SaveChangesAsync();

        }

        public async Task <Result >Delete(int id)
        { 

            var author =await _unitOfWork.Repository<IAuthorRepository>().GetByIdAsync(id);
            if (author == null)
                return Result.Failure(new Error("Author.not Found", "Not Found"));

            
            _unitOfWork.Repository<IAuthorRepository>().Delete(author);
            await _unitOfWork.SaveChangesAsync();
            return Result.Success();

        }

        }
}

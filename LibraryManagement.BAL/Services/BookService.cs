using Shared.DTO.BookDTOs;
using DAL.Models;
using DAL.Interfaces;
using BAL.IServices;
using AutoMapper;

namespace BAL.Services
{
    public class BookService : IBookService
    {
        protected readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public BookService(IUnitOfWork unitOfWork,IMapper mapper)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<BookDto>> GetAllAsync()
        {
            var books = await _unitOfWork.Repository<IBookRepository>().GetAllAsync();

            return _mapper.Map<IEnumerable<BookDto>>(books);
        }
        public async Task<BookDto?> GetByIdAsync(int id)
        {
            var book = await _unitOfWork.Repository<IBookRepository>().GetByIdAsync(id);

            if (book == null)
                return null;

            return _mapper.Map<BookDto>(book);
        }

        public async Task Add(CreateBookDTOs dto)
        {
            Book book = _mapper.Map<Book>(dto);

            await _unitOfWork.Repository<IBookRepository>().Add(book);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task Update(UpdateBookDTOs dto)
        {
            var book =await _unitOfWork.Repository<IBookRepository>().GetByIdAsync(dto.BookId);

            
            if (book == null)
                return;

            _mapper.Map(dto, book);

            _unitOfWork.Repository<IBookRepository>().Update(book);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task Delete(int id)
        {
            var book = await _unitOfWork.Repository<IBookRepository>().GetByIdAsync(id);

            if (book == null)
                return;

            _unitOfWork.Repository<IBookRepository>().Delete(book);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}

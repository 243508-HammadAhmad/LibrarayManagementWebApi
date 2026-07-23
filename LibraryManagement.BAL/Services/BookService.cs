using AutoMapper;
using BAL.Exceptions;
using BAL.IServices;
using DAL.Interfaces;
using DAL.Models;
using Microsoft.Extensions.Logging;
using Shared.DTO.BookDTOs;

namespace BAL.Services
{
    public class BookService : IBookService
    {
        protected readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<BookService> _logger;

        public BookService(IUnitOfWork unitOfWork,IMapper mapper,ILogger<BookService> logger)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _logger = logger;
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
                throw new NotFoundException("Not Found");
            return _mapper.Map<BookDto>(book);
        }

        public async Task Add(CreateBookDTOs dto)
        {
            var book = Book.Create(dto.Title, dto.Isbn, dto.Price, dto.PublishedYear,
                dto.Stock, dto.AuthorId, dto.CategoryId, dto.PublisherId);

            await _unitOfWork.Repository<IBookRepository>().Add(book);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task Update(UpdateBookDTOs dto)
        {
            var book =await _unitOfWork.Repository<IBookRepository>().GetByIdAsync(dto.BookId);

            
            if (book == null)
                throw new NotFoundException("Not Found");

            book.UpdateStock(dto.Stock);
            book.UpdatePrice(dto.Price);
            book.UpdateTitile(dto.Title);

            _unitOfWork.Repository<IBookRepository>().Update(book);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task Delete(int id)
        {
            var book = await _unitOfWork.Repository<IBookRepository>().GetByIdAsync(id);

            if (book == null)
                throw new NotFoundException("Not Found");

            _unitOfWork.Repository<IBookRepository>().Delete(book);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}

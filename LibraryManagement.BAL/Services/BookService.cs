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

        public IEnumerable<BookDto> GetAll()
        {
            var books = _unitOfWork.Repository<IBookRepository>().GetAll();

            return _mapper.Map<IEnumerable<BookDto>>(books);
        }
        public BookDto? GetById(int id)
        {
            var book = _unitOfWork.Repository<IBookRepository>().GetById(id);

            if (book == null)
                return null;

            return _mapper.Map<BookDto>(book);
        }

        public void Add(CreateBookDTOs dto)
        {
            Book book = _mapper.Map<Book>(dto);

            _unitOfWork.Repository<IBookRepository>().Add(book);
            _unitOfWork.SaveChanges();
        }

        public void Update(UpdateBookDTOs dto)
        {
            var book = _unitOfWork.Repository<IBookRepository>().GetById(dto.BookId);

            
            if (book == null)
                return;

            _mapper.Map(dto, book);

            _unitOfWork.Repository<IBookRepository>().Update(book);
            _unitOfWork.SaveChanges();
        }

        public void Delete(int id)
        {
            var book = _unitOfWork.Repository<IBookRepository>().GetById(id);

            if (book == null)
                return;

            _unitOfWork.Repository<IBookRepository>().Delete(book);
            _unitOfWork.SaveChanges();
        }
    }
}

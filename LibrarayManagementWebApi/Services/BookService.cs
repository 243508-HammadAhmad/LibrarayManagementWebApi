using LibrarayManagementWebApi.DTOs.BookDTOs;
using LibrarayManagementWebApi.Interfaces;
using LibrarayManagementWebApi.Models;
using LibrarayManagementWebApi.Interfaces.IServices;

namespace LibrarayManagementWebApi.Services
{
    public class BookService : IBookService
    {
        protected readonly IUnitOfWork _unitOfWork;

        public BookService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<BookDto> GetAll()
        {
            var books = _unitOfWork.Repository<IBookRepository>().GetAll();

            return books.Select(b => new BookDto
            {
                BookId = b.BookId,
                 Title = b.Title,
               Isbn = b.Isbn,
                Price = b.Price,
                PublishedYear = b.PublishedYear,
                Stock = b.Stock,
                AuthorId = b.AuthorId,
                CategoryId = b.CategoryId,
                PublisherId = b.PublisherId
            });
        }

        public BookDto? GetById(int id)
        {
            var book = _unitOfWork.Repository<IBookRepository>().GetById(id);

            if (book == null)
                return null;

            return new BookDto
            {
                BookId = book.BookId,
                Title = book.Title,
                Isbn = book.Isbn,
                Price = book.Price,
                PublishedYear = book.PublishedYear,
                Stock = book.Stock,
                AuthorId = book.AuthorId,
                CategoryId = book.CategoryId,
                PublisherId = book.PublisherId
            };
        }

        public void Add(CreateBookDTOs dto)
        {
            var book = new Book
            {
                Title = dto.Title,
                Isbn = dto.Isbn,
                Price = dto.Price,
                PublishedYear = dto.PublishedYear,
                Stock = dto.Stock,
                AuthorId = dto.AuthorId,
                CategoryId = dto.CategoryId,
                PublisherId = dto.PublisherId
            };

            _unitOfWork.Repository<IBookRepository>().Add(book);
            _unitOfWork.SaveChanges();
        }

        public void Update(UpdateBookDTOs dto)
        {
            var book = _unitOfWork.Repository<IBookRepository>().GetById(dto.BookId);

            
            if (book == null)
                return;

            book.Title = dto.Title;
            book.Price = dto.Price;
            book.Stock = dto.Stock;

           
            book.AuthorId = dto.Name;
            book.CategoryId = dto.CategoryName;
            book.PublisherId = dto.PublisherName;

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

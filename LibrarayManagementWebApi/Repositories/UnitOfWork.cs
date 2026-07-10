using LibrarayManagementWebApi.Interfaces;
using LibrarayManagementWebApi.Interfaces.Generaic;
using LibrarayManagementWebApi.Models;
namespace LibrarayManagementWebApi.Repositories
{
    public class UnitOfWork:IUnitOfWork
    {
        
        private readonly LiraryManagementWebApiContext _context;

        
        public IBookRepository Book { get; }
        public IAuthorRepository Author { get; }
        public ICategoryRepository Category { get; }
        public IPublisherRepository Publisher { get; } 
        public IMemberRepository Member { get; }
        public IBorrowRecordRepository BorrowRecord { get; }

        public UnitOfWork(
     LiraryManagementWebApiContext context,
     IBookRepository bookRepository,
     ICategoryRepository categoryRepository,
     IMemberRepository memberRepository,
     IPublisherRepository publisherRepository,
     IAuthorRepository authorRepository,
     IBorrowRecordRepository borrowRecordRepository)
        {
            _context = context;

            Book = bookRepository;
            Category = categoryRepository;
            Member = memberRepository;
            Publisher = publisherRepository;
            Author = authorRepository;
            BorrowRecord = borrowRecordRepository;
        }

        public void SaveChanges()
        {
            _context.SaveChanges();
        }
    }
}

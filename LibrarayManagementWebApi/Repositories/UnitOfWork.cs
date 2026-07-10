using LibrarayManagementWebApi.Interfaces;
using LibrarayManagementWebApi.Interfaces.Generaic;
using LibrarayManagementWebApi.Models;
namespace LibrarayManagementWebApi.Repositories
{
    public class UnitOfWork:IUnitOfWork
    {
        
        private readonly LiraryManagementWebApiContext _context;

        
        public IBookRepository BookRepository { get; }
        public IAuthorRepository AuthorRepository { get; }
        public ICategoryRepository CategoryRepository { get; }
        public IPublisherRepository PublisherRepository { get; } 
        public IMemberRepository MemberRepository { get; }
        public IBorrowRecordRepository BorrowRecordRepository { get; }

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

            BookRepository = bookRepository;
            CategoryRepository = categoryRepository;
            MemberRepository = memberRepository;
            PublisherRepository = publisherRepository;
            AuthorRepository = authorRepository;
            BorrowRecordRepository = borrowRecordRepository;
        }

        public void SaveChanges()
        {
            _context.SaveChanges();
        }
    }
}

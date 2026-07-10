using LibrarayManagementWebApi.Interfaces;

public interface IUnitOfWork
{
    IBookRepository BookRepository { get; }

    IAuthorRepository AuthorRepository { get; }

    ICategoryRepository CategoryRepository { get; }

    IPublisherRepository PublisherRepository { get; }

    IMemberRepository MemberRepository { get; }

    IBorrowRecordRepository BorrowRecordRepository { get; }

    void SaveChanges();
}
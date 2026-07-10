using LibrarayManagementWebApi.Interfaces;

public interface IUnitOfWork
{
    IBookRepository Book { get; }

    IAuthorRepository Author { get; }

    ICategoryRepository Category { get; }

    IPublisherRepository Publisher { get; }

    IMemberRepository Member { get; }

    IBorrowRecordRepository BorrowRecord { get; }

    void SaveChanges();
}
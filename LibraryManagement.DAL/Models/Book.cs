using DAL.ValueObjects;
using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class Book
{
    public int BookId { get; private init; }

    public string Title { get; private set; } = null!;

    public string? Isbn { get; private set; }

    public Money Price { get; private set; }

    public int? PublishedYear { get; private set; }

    public int Stock { get; private set; }

    public int AuthorId { get; private set; }

    public int CategoryId { get; private set; }

    public int PublisherId { get; private set; }

    public virtual Author Author { get; private set; } = null!;

    public virtual ICollection<BorrowRecord> BorrowRecords { get; set; } = new List<BorrowRecord>();

    public virtual Category Category { get; private set; } = null!;

    public virtual Publisher Publisher { get; private set; } = null!;

    public static Book Create(
        string title, string Isbn, decimal price, int publishedYear,
        int stock,int authorId,int categoryId, int publisherId)
    {
        var book = new Book();
        book.Title = title;
        book.Isbn = Isbn;
        book.Price= new Money(price);
        book.PublishedYear= publishedYear;
        book.Stock= stock;
        book.AuthorId= authorId;
        book.CategoryId= categoryId;
        book.PublisherId = publisherId;
        return book;

    }

    public void UpdatePrice(decimal price)
    {
        if (price <= 0)
        {
            throw new Exception("Price Cannot be negative");
        }
        Price=new Money(price);
    }
    public void UpdateTitile(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new Exception("Title cannot be negative");
        }
        this.Title=title;
    }

    public void UpdateStock(int stock)
    {
        if (stock < 0)
        {
            throw new Exception("Stock cannot be negative");
        }
        this.Stock =stock;
    }

}

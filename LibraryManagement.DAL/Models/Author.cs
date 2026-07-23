using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class Author
{
     public int AuthorId { get; private set; }

    public string Name { get; private set; } = null!;

    public string? Country { get; private set; }

    public virtual ICollection<Book> Books { get; private set; } = new List<Book>();
    private Author()
    {
    }

    public static Author Create(string name,string country)
    {
        var author = new Author();
        author.Name= name;
        author.Country = country;

        return author;
    }
public void  Update (string name, string country)
    {
       
        this.Name = name;
        this.Country = country;
    }
    
}
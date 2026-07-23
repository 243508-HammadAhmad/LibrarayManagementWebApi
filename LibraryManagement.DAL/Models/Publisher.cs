using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

public partial class Publisher
{
    [Key]
    public int PublisherId { get; set; }

    [StringLength(100)]
    public string PublisherName { get; set; } = null!;

    [StringLength(100)]
    public string? City { get; set; }

    [InverseProperty("Publisher")]
    public virtual ICollection<Book> Books { get; set; } = new List<Book>();
}

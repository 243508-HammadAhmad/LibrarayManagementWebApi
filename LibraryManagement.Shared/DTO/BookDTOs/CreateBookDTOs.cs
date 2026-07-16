using System.ComponentModel.DataAnnotations;
using Shared.Validations;
namespace Shared.DTO.BookDTOs;
    

    public class CreateBookDTOs
    {

    [RequiredFields]
    [StringLength(20)]
    public string Title { get; set; } = null!;

    [RequiredFields]
    public string? Isbn { get; set; }

    [RequiredFields]
    [Positive_No]
    public decimal Price { get; set; }

    [Required]
    [OnlyDigits]
     public int? PublishedYear { get; set; }
    [RequiredFields]
    [Positive_No]
    public int Stock { get; set; }
    [RequiredFields]
    [OnlyDigits]
    public int AuthorId { get; set; }
    [RequiredFields]
    [OnlyDigits]
    public int CategoryId { get; set; }
     [RequiredFields]
    public int PublisherId { get; set; }
    }


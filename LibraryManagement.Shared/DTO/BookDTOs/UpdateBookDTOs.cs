using System.ComponentModel.DataAnnotations;
using Shared.Validations;
namespace Shared.DTO.BookDTOs
{
    public class UpdateBookDTOs
    {
        [RequiredFields]
        public int BookId { get; set; }
        [RequiredFields]
        [StringLength(30)]
        public string Title { get; set; } = null!;
        [Positive_No]
        public decimal Price { get; set; }
        [RequiredFields]
        [Positive_No]
        public int Stock { get; set; }

        [RequiredFields]
        [MaxLength(30)]
        public int CategoryName { get; set; }

        
    }
}

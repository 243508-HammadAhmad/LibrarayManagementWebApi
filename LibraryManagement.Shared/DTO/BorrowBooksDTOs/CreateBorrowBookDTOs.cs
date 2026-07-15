using Shared.Validations;
namespace Shared.DTO.BorrowBooksDTOs
{
    public class CreateBorrowBookDTOs
    {
        [RequiredFields]
        [OnlyDigits]
        public int BookId { get; set; }
        [RequiredFields]
        [OnlyDigits]
        public int MemberId { get; set; }
        [RequiredFields]
        [valid_Date]
        public DateOnly BorrowDate { get; set; }
        [RequiredFields]
        [valid_Date]
        public DateOnly ReturnDate { get; set; }
    }
}

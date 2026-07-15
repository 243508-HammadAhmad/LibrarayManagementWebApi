using System.ComponentModel;
using Shared.Validations;
namespace Shared.DTO.BorrowBooksDTOs
{
    public class UpdateBorrowBookDTOs
    {
        [RequiredFields]
        [OnlyDigits]
        public int BorrowRecordId { get; set; }
        [RequiredFields]
        [OnlyDigits]
        public int BookId { get; set; }
        [RequiredFields]
        public int MemberId { get; set; }
        [RequiredFields]
        public DateOnly BorrowDate { get; set; }
        [RequiredFields]
        public DateOnly ReturnDate { get; set; }
    }
}

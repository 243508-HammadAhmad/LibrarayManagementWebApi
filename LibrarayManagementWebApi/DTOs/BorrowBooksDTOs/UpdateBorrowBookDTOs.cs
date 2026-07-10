namespace LibrarayManagementWebApi.DTOs.BorrowBooksDTOs
{
    public class UpdateBorrowBookDTOs
    {
        public int BorrowRecordId { get; set; }
        public int BookId { get; set; }

        public int MemberId { get; set; }

        public DateOnly BorrowDate { get; set; }

        public DateOnly ReturnDate { get; set; }
    }
}

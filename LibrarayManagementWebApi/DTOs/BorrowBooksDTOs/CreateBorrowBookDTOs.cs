namespace LibrarayManagementWebApi.DTOs.BorrowBooksDTOs
{
    public class CreateBorrowBookDTOs
    {
        public int BookId { get; set; }

        public int MemberId { get; set; }

        public DateOnly BorrowDate { get; set; }

        public DateOnly ReturnDate { get; set; }
    }
}

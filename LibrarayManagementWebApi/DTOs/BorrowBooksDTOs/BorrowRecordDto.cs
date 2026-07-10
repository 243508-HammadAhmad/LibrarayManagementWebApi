namespace LibrarayManagementWebApi.DTOs.BorrowBooksDTOs
{
    public class BorrowRecordDto
    {
        public int BorrowId { get; set; }

        public int FullName { get; set; }

        public int BookId { get; set; }

        public DateOnly BorrowDate { get; set; }

        

        public DateOnly? ReturnDate
        {
            get; set;
        }
    }
}

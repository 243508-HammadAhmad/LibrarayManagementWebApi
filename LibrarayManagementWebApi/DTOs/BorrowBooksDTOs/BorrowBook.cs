namespace LibrarayManagementWebApi.DTOs.BorrowBooksDTOs
{
    public class BorrowBook
    {
        public int memberId { get; set; }



        public int BookId { get; set; }

        public DateOnly BorrowDate { get; set; }

        

        public DateOnly? ReturnDate
        {
            get; set;
        }
    }
}

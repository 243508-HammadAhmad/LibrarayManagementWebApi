namespace LibrarayManagementWebApi.DTOs.BookDTOs
{
    public class UpdateBookDTOs
    {
        public int BookId { get; set; }

        public string Title { get; set; } = null!;

    

        public decimal Price { get; set; }

      

        public int Stock { get; set; }

        public int Name { get; set; }

        public int CategoryName { get; set; }

        public int PublisherName { get; set; }
    }
}

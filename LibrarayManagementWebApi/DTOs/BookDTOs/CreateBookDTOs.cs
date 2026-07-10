namespace LibrarayManagementWebApi.DTOs.BookDTOs
{
    public class CreateBookDTOs
    {
        public int BookId { get; set; }

        public string Title { get; set; } = null!;

        public string? Isbn { get; set; }

        public decimal Price { get; set; }

        public int? PublishedYear { get; set; }

        public int Stock { get; set; }

        public int AuthorId { get; set; }

        public int CategoryId { get; set; }

        public int PublisherId { get; set; }
    }
}

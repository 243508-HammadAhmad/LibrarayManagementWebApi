namespace LibrarayManagementWebApi.DTOs.PublisherDTOs
{
    public class PublisherDto
    {
        public int PublisherId { get; set; }

        
        public string PublisherName { get; set; } = null!;

        public string? City { get; set; }
    }
}

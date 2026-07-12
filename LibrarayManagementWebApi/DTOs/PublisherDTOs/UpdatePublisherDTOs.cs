namespace LibrarayManagementWebApi.DTOs.PublisherDTOs
{
    public class UpdatePublisherDTOs
    {
        public int PublisherId { get; set; }

        public string PublisherName { get; set; } = null!;
        
        public string? City { get; set; }
    }
}

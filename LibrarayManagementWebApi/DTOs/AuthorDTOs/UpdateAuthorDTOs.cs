namespace LibrarayManagementWebApi.DTOs.AuthorDTOs
{
    public class UpdateAuthorDTOs
    {
        public int AuthorId { get; set; }

        public string Name { get; set; } = null!;

        public string? Country { get; set; }

    }
}

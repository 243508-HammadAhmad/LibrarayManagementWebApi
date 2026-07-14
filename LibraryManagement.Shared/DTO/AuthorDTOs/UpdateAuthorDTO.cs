namespace Shared.DTO.AuthorDTOs
{
    public class UpdateAuthorDTO
    {
        public int AuthorId { get; set; }

        public string Name { get; set; } = null!;

        public string? Country { get; set; }

    }
}

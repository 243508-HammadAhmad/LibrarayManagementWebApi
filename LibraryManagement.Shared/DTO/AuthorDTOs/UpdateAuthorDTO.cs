using Shared.Validations;
using System.ComponentModel.DataAnnotations;

namespace Shared.DTO.AuthorDTOs
{
    public class UpdateAuthorDTO
    {
        [RequiredFields]
        public int Id { get; set; }
        [RequiredFields]
        [StringLength(30)]
        [Only_Letters]
        public string FullName { get; set; } = null!;
        [RequiredFields]
        [StringLength(25)]
        [Only_Letters]
        public string? Country { get; set; }

    }
}

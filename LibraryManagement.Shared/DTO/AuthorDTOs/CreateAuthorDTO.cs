using System.ComponentModel.DataAnnotations;
using Shared.Validations;

namespace Shared.DTO.AuthorDTOs
{
    public class CreateAuthorDTO
    {

        [RequiredFields]
        [StringLength(20)]
        [Only_Letters]
        public string FullName { get; set; } = null!;


        [RequiredFields]
        public string? Country { get; set; }


    }
}

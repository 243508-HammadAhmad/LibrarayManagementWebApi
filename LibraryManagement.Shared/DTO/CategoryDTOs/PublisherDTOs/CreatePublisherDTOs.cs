using Shared.Validations;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Shared.DTO.CategoryDTOs.PublisherDTOs
{
    public class CreatePublisherDTOs
    {
    [Only_Letters]
        [RequiredFields]
        public string PublisherName { get; set; } = null!;
        [Only_Letters]
        [RequiredFields]
        [MaxLength(100)]
        public string? City { get; set; }
    }
}

using Shared.Validations;
using System.ComponentModel.DataAnnotations;
namespace Shared.DTO.CategoryDTOs.PublisherDTOs
{
    public class UpdatePublisherDTOs
    {
        [OnlyDigits]
        [RequiredFields]
        public int PublisherId { get; set; }
        [Only_Letters]
        [RequiredFields]

        public string PublisherName { get; set; } = null!;
        [RequiredFields]
        public string? City { get; set; }
    }
}

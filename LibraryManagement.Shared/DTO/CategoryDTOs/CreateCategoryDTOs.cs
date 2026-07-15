using Shared.Validations;
using System.ComponentModel.DataAnnotations;

namespace Shared.DTO.CategoryDTOs
{
    public class CreateCategoryDTOs
    {
        [Required(ErrorMessage ="Cannot Be Null")]
        [StringLength(100)]
        [Only_Letters]

        public string CategoryName { get; set; } = null!;
    }
}

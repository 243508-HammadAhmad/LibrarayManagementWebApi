using Shared.Validations;

namespace Shared.DTO.CategoryDTOs
{
    public class UpdateCategoryDTOs
    {
        [RequiredFields]
        [OnlyDigits]
        public int CategoryId { get; set; }
        [Only_Letters]
        public string CategoryName { get; set; } = null!;
    }
}

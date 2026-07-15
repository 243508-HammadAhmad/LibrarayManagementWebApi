using System.ComponentModel.DataAnnotations;

namespace Shared.DTO.MemberDTOs
{
    public class CreateMemberDTOs
    {
        [Required]
        [StringLength(30)]
        [RegularExpression(@"^[a-zA-Z]+$", ErrorMessage = "Name Should Have Alphabets")]
        public string FullName { get; set; } = null!;
        [EmailAddress]
        public string? Email { get; set; }
        [Phone]
        [RegularExpression(@"^03\d{9}$", ErrorMessage = "Phone number must be exactly 11 digits long and start with 03.")]
        public string? Phone { get; set; }
        [Required]
        public string? Address { get; set; }
    }
}

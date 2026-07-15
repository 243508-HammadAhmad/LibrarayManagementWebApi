
using Shared.Validations;
using System.ComponentModel.DataAnnotations;
namespace Shared.DTO.MemberDTOs

{
    public class UpdateMemberDTOs
    {
        [OnlyDigits]
        public int MemberId { get; set; }
        [Only_Letters]
        [Required]
        [MaxLength(30)]
        public string FullName { get; set; } = null!;
        [EmailAddress]
        public string? Email { get; set; }
        [Phone]
        public string? Phone { get; set; }
        [Required]
        public string? Address { get; set; }
    }
}

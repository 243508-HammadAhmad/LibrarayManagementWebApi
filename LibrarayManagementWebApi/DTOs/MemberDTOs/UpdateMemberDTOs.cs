namespace LibrarayManagementWebApi.DTOs.MemberDTOs
{
    public class UpdateMemberDTOs
    {
        public int MemberId { get; set; }

        public string FullName { get; set; } = null!;

        public string? Email { get; set; }

        public string? Phone { get; set; }

        public string? Address { get; set; }
    }
}

namespace PharmacyAPI.DTOs
{
    public class UpdateUserRoleDto
    {
        public string Email { get; set; } = string.Empty;
        public string NewRole { get; set; } = string.Empty;
    }
}

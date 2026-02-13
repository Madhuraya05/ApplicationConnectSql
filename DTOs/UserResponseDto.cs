namespace ApplicationConnectSql.DTOs
{
    public class UserResponseDto
    {
        public int? Id { get; set; }

        public string Email { get; set; } = null!;

        public string? Role { get; set; } = "User";

        public string? photoUrl { get; set; }
    }
}

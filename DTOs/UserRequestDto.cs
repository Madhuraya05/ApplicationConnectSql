namespace ApplicationConnectSql.DTOs
{
    public class UserRequestDto
    {
        public string Email { get; set; } = null!;

        public string? Role { get; set; }
    }
}

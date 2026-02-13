namespace ApplicationConnectSql.Models
{
    public class User
    {
        public int Id { get; set; }

        public string Email { get; set; } = null!;

        public string? PasswordHash { get; set; }

        public string Role { get; set; } = "User";

        public string? PhotoUrl { get; set; }
    }
}

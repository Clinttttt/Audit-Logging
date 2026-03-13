namespace AuditLogging.Entity
{
    public class User
    {
        public Guid Id { get; set; }
        public string? UserName { get; set; }
        public string? PasswordHash { get; set; }
        public string? RefreshToken { get; set; }
        public DateTime RefreshtokenExpiry { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? Role { get; set; }
    }

}
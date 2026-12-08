namespace MixFlowWebApp.Models
{
    public class Organizer
    {
        public int OrganizerId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        // PBKDF2 hash of the organizer's password (see PasswordHashService) — never
        // the plain password. Null for accounts that predate password auth (created
        // via Google sign-in, or via the now-fixed email-only flows); those accounts
        // sign in with Google instead of email + password.
        public string? PasswordHash { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Session> Sessions { get; set; } = new List<Session>();
    }
}

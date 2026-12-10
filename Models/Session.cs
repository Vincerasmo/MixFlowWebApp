using System.Text.RegularExpressions;

namespace MixFlowWebApp.Models
{
    public class Session
    {
        public int SessionId { get; set; }
        public int OrganizerId { get; set; }
        public string SessionName { get; set; } = string.Empty;
        public DateTime SessionDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public int NumberOfCourts { get; set; } = 4;
        public string Status { get; set; } = "Active";

        // Random, unguessable code used in public /watch and /report links instead of
        // the sequential SessionId primary key — 32 hex chars from a GUID (122 bits
        // of entropy), so changing a link's code can't enumerate other sessions.
        public string PublicCode { get; set; } = Guid.NewGuid().ToString("N");

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public Organizer Organizer { get; set; } = null!;
        public ICollection<SessionPlayer> SessionPlayers { get; set; } = new List<SessionPlayer>();
        public ICollection<Match> Matches { get; set; } = new List<Match>();
    }
}

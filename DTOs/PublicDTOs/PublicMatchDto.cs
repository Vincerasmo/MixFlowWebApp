namespace MixFlowWebApp.DTOs.PublicDTOs
{
    // Public (unauthenticated) shapes deliberately carry NO internal IDs
    // (matchId / sessionId / playerId) — spectators only ever see names and
    // scores, and nothing in these payloads can be used to guess or enumerate
    // other sessions, matches, or players.
    public class PublicMatchPlayerDto
    {
        public string FullName { get; set; } = string.Empty;
        public int TeamNumber { get; set; }
        public bool? IsWinner { get; set; }
    }

    public class PublicMatchDto
    {
        public int? CourtNumber { get; set; }
        public string Status { get; set; } = string.Empty;
        public string RotationMode { get; set; } = string.Empty;
        public List<PublicMatchPlayerDto> Team1 { get; set; } = new();
        public List<PublicMatchPlayerDto> Team2 { get; set; } = new();
        public int? Team1Score { get; set; }
        public int? Team2Score { get; set; }
        public bool IsCompleted { get; set; }
    }
}

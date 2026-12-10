namespace MixFlowWebApp.DTOs.PublicDTOs
{
    // Public standings shape — no playerId (see PublicMatchDto). The frontend
    // matches standings rows to matches by player name for its tap-to-filter.
    public class PublicLeaderboardPlayerDto
    {
        public string FullName { get; set; } = string.Empty;
        public decimal WinPercentage { get; set; }
        public int GamesPlayed { get; set; }
        public decimal SkillLevel { get; set; }
        public int Wins { get; set; }
        public int Losses { get; set; }
        public int Rank { get; set; }
        public int Streak { get; set; }
    }
}

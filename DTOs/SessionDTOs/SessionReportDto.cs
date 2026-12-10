using MixFlowWebApp.DTOs.LeaderboardDTOs;
using MixFlowWebApp.DTOs.MatchDTOs;
// (LeaderboardPlayerDto / MatchDto are the authenticated shapes; the public report
// below uses the ID-free Public* shapes from this namespace instead.)

namespace MixFlowWebApp.DTOs.PublicDTOs
{
    // Everything the public /report/:publicCode page needs in one call — session info,
    // totals, full final standings (same data GetSessionLeaderboardAsync already
    // produces), the #1-ranked player as MVP, and the largest-margin completed match
    // as a highlight.
    public class SessionReportDto
    {
        // No SessionId — public payloads never expose internal primary keys.
        public string SessionName { get; set; } = string.Empty;
        public DateTime SessionDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public int NumberOfCourts { get; set; }
        public string Status { get; set; } = string.Empty;

        public int TotalMatchesPlayed { get; set; }
        public int TotalDistinctPlayers { get; set; }

        // Same ranked list GetSessionLeaderboardAsync already computes (same win-loss
        // ordering and numbers), projected onto the ID-free public shape — no separate
        // standings logic to keep in sync.
        public List<PublicLeaderboardPlayerDto> FinalStandings { get; set; } = new();

        // The Rank == 1 entry from FinalStandings, pulled out separately so the report
        // page can style it as a callout without re-deriving "rank 1 means index 0".
        // Null if no matches were played.
        public PublicLeaderboardPlayerDto? Mvp { get; set; }

        // The completed match with the largest |Team1Score - Team2Score|. Null if no
        // matches were played. Uses the public match shape so the report page can
        // render it with the same team/score layout as the Watch page.
        public PublicMatchDto? BiggestWin { get; set; }
        public int BiggestWinMargin { get; set; }
    }
}
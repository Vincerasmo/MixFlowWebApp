using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MixFlowWebApp.DTOs.LeaderboardDTOs;
using MixFlowWebApp.DTOs.MatchDTOs;
using MixFlowWebApp.DTOs.PublicDTOs;
using MixFlowWebApp.DTOs.QueueEntryDTOs;
using MixFlowWebApp.Interfaces.Services;
using MixFlowWebApp.Models;

namespace MixFlowWebApp.Controllers
{
    // No [Authorize] anywhere in this controller — every action here is intentionally
    // public and read-only, for the spectator "watch" link players open with no login
    // (see WatchPage.tsx / /watch/:publicCode on the frontend). Never add a write action
    // to this controller; if it needs a POST/PUT/DELETE, it belongs in an authenticated
    // controller instead.
    //
    // Sessions are addressed ONLY by their random PublicCode (32 hex chars) — never by
    // the sequential SessionId primary key — so guessing/incrementing a link can't open
    // another session. Responses likewise use the Public* DTOs, which carry no internal
    // IDs (sessionId / matchId / playerId / queueId). The numeric SessionId is used
    // internally to call the existing services, but never leaves this controller.
    [ApiController]
    [Route("api/public/sessions")]
    public class PublicController : ControllerBase
    {
        private readonly ISessionService _sessionService;
        private readonly IMatchService _matchService;
        private readonly ILeaderboardService _leaderboardService;
        private readonly IMapper _mapper;

        public PublicController(
            ISessionService sessionService,
            IMatchService matchService,
            ILeaderboardService leaderboardService,
            IMapper mapper)
        {
            _sessionService = sessionService;
            _matchService = matchService;
            _leaderboardService = leaderboardService;
            _mapper = mapper;
        }

        private async Task<Session?> ResolveSessionAsync(string publicCode)
            => await _sessionService.GetSessionByPublicCodeAsync(publicCode);

        private static PublicMatchPlayerDto ToPublicPlayer(MatchPlayerDto p) => new()
        {
            FullName = p.FullName,
            TeamNumber = p.TeamNumber,
            IsWinner = p.IsWinner
        };

        private static PublicMatchDto ToPublicMatch(MatchDto m) => new()
        {
            CourtNumber = m.CourtNumber,
            Status = m.Status,
            RotationMode = m.RotationMode,
            Team1 = m.Team1.Select(ToPublicPlayer).ToList(),
            Team2 = m.Team2.Select(ToPublicPlayer).ToList(),
            Team1Score = m.Team1Score,
            Team2Score = m.Team2Score,
            IsCompleted = m.IsCompleted
        };

        private static PublicQueueEntryDto ToPublicQueueEntry(QueueEntryDto q) => new()
        {
            FullName = q.FullName,
            SkillCategory = q.SkillCategory,
            SkillLevel = q.SkillLevel,
            PriorityScore = q.PriorityScore,
            Position = q.Position,
            CheckInTime = q.CheckInTime
        };

        private static PublicLeaderboardPlayerDto ToPublicLeaderboardPlayer(LeaderboardPlayerDto p) => new()
        {
            FullName = p.FullName,
            WinPercentage = p.WinPercentage,
            GamesPlayed = p.GamesPlayed,
            SkillLevel = p.SkillLevel,
            Wins = p.Wins,
            Losses = p.Losses,
            Rank = p.Rank,
            Streak = p.Streak
        };

        // Deliberately NOT mapping the full SessionDto here — only the fields a spectator
        // actually needs. SessionDto may carry organizer-facing fields over time that
        // shouldn't be exposed on a link anyone can open without logging in.
        [HttpGet("{publicCode}")]
        public async Task<ActionResult> GetSession(string publicCode)
        {
            var session = await ResolveSessionAsync(publicCode);
            if (session == null) return NotFound(new { error = "Session not found." });

            return Ok(new
            {
                sessionName = session.SessionName,
                numberOfCourts = session.NumberOfCourts,
                status = session.Status,
                startTime = session.StartTime,
                endTime = session.EndTime
            });
        }

        [HttpGet("{publicCode}/queue")]
        public async Task<ActionResult<List<PublicQueueEntryDto>>> GetQueue(string publicCode)
        {
            var session = await ResolveSessionAsync(publicCode);
            if (session == null) return NotFound(new { error = "Session not found." });

            var queue = await _matchService.GetCurrentQueueAsync(session.SessionId);
            return Ok(_mapper.Map<List<QueueEntryDto>>(queue).Select(ToPublicQueueEntry).ToList());
        }

        [HttpGet("{publicCode}/matches/active")]
        public async Task<ActionResult<List<PublicMatchDto>>> GetActiveMatches(string publicCode)
        {
            var session = await ResolveSessionAsync(publicCode);
            if (session == null) return NotFound(new { error = "Session not found." });

            var matches = await _matchService.GetActiveMatchesAsync(session.SessionId);
            return Ok(_mapper.Map<List<MatchDto>>(matches).Select(ToPublicMatch).ToList());
        }

        // NEW: the prepared, not-yet-started "next up" matches (target: 2) — same data
        // the organizer's Queue page shows, just read-only here.
        [HttpGet("{publicCode}/matches/next-up")]
        public async Task<ActionResult<List<PublicMatchDto>>> GetNextUpMatches(string publicCode)
        {
            var session = await ResolveSessionAsync(publicCode);
            if (session == null) return NotFound(new { error = "Session not found." });

            var matches = await _matchService.GetNextUpMatchesAsync(session.SessionId);
            return Ok(_mapper.Map<List<MatchDto>>(matches).Select(ToPublicMatch).ToList());
        }

        [HttpGet("{publicCode}/matches/completed")]
        public async Task<ActionResult<List<PublicMatchDto>>> GetCompletedMatches(string publicCode)
        {
            var session = await ResolveSessionAsync(publicCode);
            if (session == null) return NotFound(new { error = "Session not found." });

            var matches = await _matchService.GetSessionMatchesAsync(session.SessionId);
            return Ok(_mapper.Map<List<MatchDto>>(matches).Select(ToPublicMatch).ToList());
        }

        [HttpGet("{publicCode}/leaderboard")]
        public async Task<ActionResult<List<PublicLeaderboardPlayerDto>>> GetLeaderboard(string publicCode)
        {
            var session = await ResolveSessionAsync(publicCode);
            if (session == null) return NotFound(new { error = "Session not found." });

            var leaderboard = await _leaderboardService.GetSessionLeaderboardAsync(session.SessionId);
            return Ok(leaderboard.Select(ToPublicLeaderboardPlayer).ToList());
        }

        // Post-session wrap-up for the public /report/:publicCode page — a richer,
        // shareable summary distinct from the live Watch page: MVP callout, final
        // standings, and a "biggest win" highlight, on top of the same match list
        // Watch already shows once a session ends.
        [HttpGet("{publicCode}/report")]
        public async Task<ActionResult<SessionReportDto>> GetSessionReport(string publicCode)
        {
            var session = await ResolveSessionAsync(publicCode);
            if (session == null) return NotFound(new { error = "Session not found." });

            var completedMatches = await _matchService.GetSessionMatchesAsync(session.SessionId);
            var standings = await _leaderboardService.GetSessionLeaderboardAsync(session.SessionId);
            var publicStandings = standings.Select(ToPublicLeaderboardPlayer).ToList();

            var totalDistinctPlayers = completedMatches
                .SelectMany(m => m.MatchPlayers)
                .Select(mp => mp.PlayerId)
                .Distinct()
                .Count();

            // Largest |Team1Score - Team2Score| among completed matches with both scores
            // recorded. Ties broken by whichever match comes first in the already-applied
            // "most recent first" ordering from GetSessionMatchesAsync.
            var biggestWinMatch = completedMatches
                .Where(m => m.Team1Score.HasValue && m.Team2Score.HasValue)
                .OrderByDescending(m => Math.Abs(m.Team1Score!.Value - m.Team2Score!.Value))
                .FirstOrDefault();

            var report = new SessionReportDto
            {
                SessionName = session.SessionName,
                SessionDate = session.SessionDate,
                StartTime = session.StartTime,
                EndTime = session.EndTime,
                NumberOfCourts = session.NumberOfCourts,
                Status = session.Status,
                TotalMatchesPlayed = completedMatches.Count,
                TotalDistinctPlayers = totalDistinctPlayers,
                FinalStandings = publicStandings,
                Mvp = publicStandings.FirstOrDefault(p => p.Rank == 1),
                BiggestWin = biggestWinMatch != null ? ToPublicMatch(_mapper.Map<MatchDto>(biggestWinMatch)) : null,
                BiggestWinMargin = biggestWinMatch != null
                    ? Math.Abs(biggestWinMatch.Team1Score!.Value - biggestWinMatch.Team2Score!.Value)
                    : 0
            };

            return Ok(report);
        }
    }
}

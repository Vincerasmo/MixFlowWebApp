namespace MixFlowWebApp.DTOs.PublicDTOs
{
    // Public queue shape — no queueId / playerId (see PublicMatchDto).
    public class PublicQueueEntryDto
    {
        public string FullName { get; set; } = string.Empty;
        public string SkillCategory { get; set; } = string.Empty;
        public decimal SkillLevel { get; set; }
        public decimal? PriorityScore { get; set; }
        public int? Position { get; set; }
        public DateTime CheckInTime { get; set; }
    }
}

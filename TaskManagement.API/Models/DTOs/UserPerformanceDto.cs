namespace TaskManagement.API.Models.DTOs
{
    public class UserPerformanceDto
    {
        public string UserId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int TotalTasks { get; set; }
        public int CompletedCount { get; set; }
        public int InProgressCount { get; set; }
        public int PendingCount { get; set; }
        public double CompletionRatePercent { get; set; }
    }
}

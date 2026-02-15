namespace TaskManagement.API.Models.DTOs
{
    public class AnalyticsOverviewDto
    {
        public int TotalTasks { get; set; }
        public int TotalUsers { get; set; }
        public int PendingCount { get; set; }
        public int InProgressCount { get; set; }
        public int CompletedCount { get; set; }
        public int LowPriorityCount { get; set; }
        public int MediumPriorityCount { get; set; }
        public int HighPriorityCount { get; set; }
    }
}

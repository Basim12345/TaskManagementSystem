namespace TaskManagement.API.Models.DTOs
{
    public class TaskStatisticsDto
    {
        public int CompletedCount { get; set; }
        public int InProgressCount { get; set; }
        public int PendingCount { get; set; }
        public int TotalCount { get; set; }
    }
}
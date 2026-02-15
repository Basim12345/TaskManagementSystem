namespace TaskManagement.API.Models.DTOs
{
    public class TaskTrendDto
    {
        public string Date { get; set; } = string.Empty; // yyyy-MM-dd
        public int CreatedCount { get; set; }
        public int CompletedCount { get; set; }
    }
}

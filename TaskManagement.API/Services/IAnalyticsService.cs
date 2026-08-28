using TaskManagement.API.Models.DTOs;

namespace TaskManagement.API.Services
{
    public interface IAnalyticsService
    {
        Task<List<UserPerformanceDto>> GetUserPerformanceAsync();
        Task<List<TaskTrendDto>> GetTaskTrendAsync(DateTime fromDate, DateTime toDate);
        Task<AnalyticsOverviewDto> GetOverviewAsync();
        Task<AnalyticsChartsDto> GetChartsAsync();
    }
}

using TaskManagement.API.Models.DTOs;

namespace TaskManagement.API.Services
{
    public interface IAnalyticsService
    {
        Task<List<UserPerformanceDto>> GetUserPerformanceAsync();
        Task<List<TaskTrendDto>> GetTaskTrendAsync(int lastDays);
        Task<AnalyticsOverviewDto> GetOverviewAsync();
    }
}

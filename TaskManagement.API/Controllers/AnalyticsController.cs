using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.API.Services;

namespace TaskManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AnalyticsController : ControllerBase
    {
        private readonly IAnalyticsService _analyticsService;
        private readonly ILogger<AnalyticsController> _logger;

        public AnalyticsController(IAnalyticsService analyticsService, ILogger<AnalyticsController> logger)
        {
            _analyticsService = analyticsService;
            _logger = logger;
        }

        [HttpGet("overview")]
        public async Task<IActionResult> GetOverview()
        {
            var overview = await _analyticsService.GetOverviewAsync();
            return Ok(overview);
        }

        [HttpGet("user-performance")]
        public async Task<IActionResult> GetUserPerformance()
        {
            var data = await _analyticsService.GetUserPerformanceAsync();
            return Ok(data);
        }

        [HttpGet("task-trend")]
        public async Task<IActionResult> GetTaskTrend([FromQuery] int days = 30)
        {
            if (days <= 0 || days > 365) days = 30;
            var data = await _analyticsService.GetTaskTrendAsync(days);
            return Ok(data);
        }
    }
}

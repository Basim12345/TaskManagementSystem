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
        public async Task<IActionResult> GetTaskTrend([FromQuery] DateTime? from, [FromQuery] DateTime? to)
        {
            if (!from.HasValue || !to.HasValue || from.Value.Date > to.Value.Date || (to.Value.Date - from.Value.Date).TotalDays > 365)
            {
                return BadRequest("Invalid date range.");
            }

            var data = await _analyticsService.GetTaskTrendAsync(from.Value.Date, to.Value.Date);
            return Ok(data);
        }

        [HttpGet("charts")]
        public async Task<IActionResult> GetCharts()
        {
            var data = await _analyticsService.GetChartsAsync();
            return Ok(data);
        }
    }
}

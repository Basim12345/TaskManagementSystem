using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using TaskManagement.API.Controllers;
using TaskManagement.API.Models.DTOs;
using TaskManagement.API.Services;
using Xunit;

namespace TaskManagement.Tests;

public class AnalyticsControllerTests
{
    private readonly Mock<IAnalyticsService> _analyticsServiceMock;
    private readonly Mock<ILogger<AnalyticsController>> _loggerMock;
    private readonly AnalyticsController _controller;

    public AnalyticsControllerTests()
    {
        _analyticsServiceMock = new Mock<IAnalyticsService>();
        _loggerMock = new Mock<ILogger<AnalyticsController>>();
        _controller = new AnalyticsController(_analyticsServiceMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task GetOverview_ReturnsOk_WithOverviewDto()
    {
        var overview = new AnalyticsOverviewDto { TotalTasks = 10, TotalUsers = 3, PendingCount = 4, InProgressCount = 3, CompletedCount = 3 };
        _analyticsServiceMock.Setup(s => s.GetOverviewAsync()).ReturnsAsync(overview);

        var result = await _controller.GetOverview();

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Same(overview, ok.Value);
        _analyticsServiceMock.Verify(s => s.GetOverviewAsync(), Times.Once);
    }

    [Fact]
    public async Task GetUserPerformance_ReturnsOk_WithUserPerformanceList()
    {
        var data = new List<UserPerformanceDto>
        {
            new() { UserId = "u1", FullName = "User One", TotalTasks = 5, CompletionRatePercent = 60 }
        };
        _analyticsServiceMock.Setup(s => s.GetUserPerformanceAsync()).ReturnsAsync(data);

        var result = await _controller.GetUserPerformance();

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Same(data, ok.Value);
        _analyticsServiceMock.Verify(s => s.GetUserPerformanceAsync(), Times.Once);
    }

    [Fact]
    public async Task GetTaskTrend_ReturnsOk_WithTaskTrendList()
    {
        var data = new List<TaskTrendDto> { new() { Date = "2025-01-01", CreatedCount = 2, CompletedCount = 1 } };
        var from = new DateTime(2026, 8, 23);
        var to = new DateTime(2026, 9, 23);
        _analyticsServiceMock.Setup(s => s.GetTaskTrendAsync(from, to)).ReturnsAsync(data);

        var result = await _controller.GetTaskTrend(from, to);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Same(data, ok.Value);
        _analyticsServiceMock.Verify(s => s.GetTaskTrendAsync(from, to), Times.Once);
    }

    [Fact]
    public async Task GetTaskTrend_WhenDateRangeIsInvalid_ReturnsBadRequest()
    {
        var result = await _controller.GetTaskTrend(new DateTime(2026, 9, 23), new DateTime(2026, 8, 23));

        Assert.IsType<BadRequestObjectResult>(result);
        _analyticsServiceMock.Verify(s => s.GetTaskTrendAsync(It.IsAny<DateTime>(), It.IsAny<DateTime>()), Times.Never);
    }

    [Fact]
    public async Task GetCharts_ReturnsOk_WithChartsDto()
    {
        var data = new AnalyticsChartsDto
        {
            CategoryCounts = new List<ChartCountDto> { new() { Name = "Work", Count = 2 } }
        };
        _analyticsServiceMock.Setup(s => s.GetChartsAsync()).ReturnsAsync(data);

        var result = await _controller.GetCharts();

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Same(data, ok.Value);
        _analyticsServiceMock.Verify(s => s.GetChartsAsync(), Times.Once);
    }
}

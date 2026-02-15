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
        _analyticsServiceMock.Setup(s => s.GetTaskTrendAsync(30)).ReturnsAsync(data);

        var result = await _controller.GetTaskTrend(days: 30);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Same(data, ok.Value);
        _analyticsServiceMock.Verify(s => s.GetTaskTrendAsync(30), Times.Once);
    }

    [Fact]
    public async Task GetTaskTrend_WhenDaysOutOfRange_DefaultsTo30()
    {
        var data = new List<TaskTrendDto>();
        _analyticsServiceMock.Setup(s => s.GetTaskTrendAsync(30)).ReturnsAsync(data);

        var result = await _controller.GetTaskTrend(days: -5);

        var ok = Assert.IsType<OkObjectResult>(result);
        _analyticsServiceMock.Verify(s => s.GetTaskTrendAsync(30), Times.Once);
    }
}

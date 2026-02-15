using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using TaskManagement.API.Data;
using TaskManagement.API.Models;
using TaskManagement.API.Services;
using Xunit;

namespace TaskManagement.Tests;

public class AnalyticsServiceTests
{
    private static ApplicationDbContext GetInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task GetOverviewAsync_ReturnsCorrectCounts()
    {
        var context = GetInMemoryDbContext();
        var user = new ApplicationUser { Id = "u1", UserName = "u@t.com", Email = "u@t.com", FirstName = "U", LastName = "1" };
        context.Users.Add(user);
        context.Tasks.AddRange(
            new TaskItem { Title = "T1", Status = TaskManagement.API.Models.TaskStatus.Pending, Priority = TaskManagement.API.Models.TaskPriority.Low, AssignedToUserId = "u1", AssignedToUser = user },
            new TaskItem { Title = "T2", Status = TaskManagement.API.Models.TaskStatus.Completed, Priority = TaskManagement.API.Models.TaskPriority.High, AssignedToUserId = "u1", AssignedToUser = user }
        );
        await context.SaveChangesAsync();

        var logger = Mock.Of<ILogger<AnalyticsService>>();
        var service = new AnalyticsService(context, logger);

        var result = await service.GetOverviewAsync();

        Assert.Equal(2, result.TotalTasks);
        Assert.Equal(1, result.TotalUsers);
        Assert.Equal(1, result.PendingCount);
        Assert.Equal(1, result.CompletedCount);
        Assert.Equal(1, result.LowPriorityCount);
        Assert.Equal(1, result.HighPriorityCount);
    }

    [Fact]
    public async Task GetOverviewAsync_ReturnsZeros_WhenNoData()
    {
        var context = GetInMemoryDbContext();
        var logger = Mock.Of<ILogger<AnalyticsService>>();
        var service = new AnalyticsService(context, logger);

        var result = await service.GetOverviewAsync();

        Assert.Equal(0, result.TotalTasks);
        Assert.Equal(0, result.TotalUsers);
        Assert.Equal(0, result.PendingCount);
    }

    [Fact]
    public async Task GetUserPerformanceAsync_ReturnsPerformancePerUser()
    {
        var context = GetInMemoryDbContext();
        var user = new ApplicationUser { Id = "u1", UserName = "u@t.com", Email = "u@t.com", FirstName = "John", LastName = "Doe" };
        context.Users.Add(user);
        context.Tasks.AddRange(
            new TaskItem { Title = "A", Status = TaskManagement.API.Models.TaskStatus.Pending, AssignedToUserId = "u1", AssignedToUser = user },
            new TaskItem { Title = "B", Status = TaskManagement.API.Models.TaskStatus.Completed, AssignedToUserId = "u1", AssignedToUser = user }
        );
        await context.SaveChangesAsync();

        var logger = Mock.Of<ILogger<AnalyticsService>>();
        var service = new AnalyticsService(context, logger);

        var result = await service.GetUserPerformanceAsync();

        Assert.Single(result);
        Assert.Equal("u1", result[0].UserId);
        Assert.Equal("John Doe", result[0].FullName);
        Assert.Equal(2, result[0].TotalTasks);
        Assert.Equal(1, result[0].PendingCount);
        Assert.Equal(1, result[0].CompletedCount);
        Assert.Equal(50.0, result[0].CompletionRatePercent);
    }

    [Fact]
    public async Task GetTaskTrendAsync_ReturnsTrendForLastDays()
    {
        var context = GetInMemoryDbContext();
        var user = new ApplicationUser { Id = "u1", UserName = "u@t.com", Email = "u@t.com", FirstName = "U", LastName = "1" };
        context.Users.Add(user);
        var today = DateTime.UtcNow.Date;
        context.Tasks.Add(new TaskItem
        {
            Title = "T1",
            Status = TaskManagement.API.Models.TaskStatus.Completed,
            AssignedToUserId = "u1",
            AssignedToUser = user,
            CreatedAt = today.AddDays(-2),
            UpdatedAt = today
        });
        await context.SaveChangesAsync();

        var logger = Mock.Of<ILogger<AnalyticsService>>();
        var service = new AnalyticsService(context, logger);

        var result = await service.GetTaskTrendAsync(7);

        Assert.NotEmpty(result);
        Assert.Contains(result, r => r.CreatedCount > 0 || r.CompletedCount > 0);
    }

    [Fact]
    public async Task GetTaskTrendAsync_WhenDaysOutOfRange_DefaultsTo30()
    {
        var context = GetInMemoryDbContext();
        var logger = Mock.Of<ILogger<AnalyticsService>>();
        var service = new AnalyticsService(context, logger);

        var result = await service.GetTaskTrendAsync(-1);

        Assert.Equal(31, result.Count);
    }
}

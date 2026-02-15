using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using TaskManagement.API.Controllers;
using TaskManagement.API.Models.DTOs;
using TaskManagement.API.Services;
using Xunit;

namespace TaskManagement.Tests;

public class TasksControllerTests
{
    private readonly Mock<ITaskService> _taskServiceMock;
    private readonly Mock<ILogger<TasksController>> _loggerMock;
    private readonly TasksController _controller;

    public TasksControllerTests()
    {
        _taskServiceMock = new Mock<ITaskService>();
        _loggerMock = new Mock<ILogger<TasksController>>();
        _controller = new TasksController(_taskServiceMock.Object, _loggerMock.Object);
        ControllerTestHelpers.SetAuthenticatedUser(_controller, "user1", isAdmin: false);
    }

    [Fact]
    public async Task GetTasks_ReturnsOk_WithTaskList()
    {
        var tasks = new List<TaskDto> { new() { Id = 1, Title = "Task 1" } };
        _taskServiceMock.Setup(s => s.GetUserTasksAsync("user1", false)).ReturnsAsync(tasks);

        var result = await _controller.GetTasks();

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Same(tasks, ok.Value);
        _taskServiceMock.Verify(s => s.GetUserTasksAsync("user1", false), Times.Once);
    }

    [Fact]
    public async Task GetTask_ReturnsNotFound_WhenServiceReturnsNull()
    {
        _taskServiceMock.Setup(s => s.GetTaskByIdAsync(999, "user1", false)).ReturnsAsync((TaskDto?)null);

        var result = await _controller.GetTask(999);

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        _taskServiceMock.Verify(s => s.GetTaskByIdAsync(999, "user1", false), Times.Once);
    }

    [Fact]
    public async Task GetTask_ReturnsOk_WhenTaskExists()
    {
        var task = new TaskDto { Id = 1, Title = "Task 1" };
        _taskServiceMock.Setup(s => s.GetTaskByIdAsync(1, "user1", false)).ReturnsAsync(task);

        var result = await _controller.GetTask(1);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Same(task, ok.Value);
    }

    [Fact]
    public async Task CreateTask_ReturnsBadRequest_WhenModelStateInvalid()
    {
        _controller.ModelState.AddModelError("Title", "Required");

        var dto = new CreateTaskDto { Title = "", Description = "D", Status = "Pending", Priority = "Medium" };
        var result = await _controller.CreateTask(dto);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        _taskServiceMock.Verify(s => s.CreateTaskAsync(It.IsAny<CreateTaskDto>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task CreateTask_ReturnsBadRequest_WhenServiceReturnsNull()
    {
        _taskServiceMock.Setup(s => s.CreateTaskAsync(It.IsAny<CreateTaskDto>(), "user1")).ReturnsAsync((TaskDto?)null);

        var dto = new CreateTaskDto { Title = "New Task", Description = "D", Status = "Pending", Priority = "High" };
        var result = await _controller.CreateTask(dto);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        _taskServiceMock.Verify(s => s.CreateTaskAsync(dto, "user1"), Times.Once);
    }

    [Fact]
    public async Task CreateTask_ReturnsCreatedAtAction_WhenServiceReturnsTask()
    {
        var task = new TaskDto { Id = 42, Title = "New Task" };
        _taskServiceMock.Setup(s => s.CreateTaskAsync(It.IsAny<CreateTaskDto>(), "user1")).ReturnsAsync(task);

        var dto = new CreateTaskDto { Title = "New Task", Description = "D", Status = "Pending", Priority = "High" };
        var result = await _controller.CreateTask(dto);

        var created = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(nameof(TasksController.GetTask), created.ActionName);
        Assert.Same(task, created.Value);
    }

    [Fact]
    public async Task UpdateTask_ReturnsNotFound_WhenServiceReturnsNull()
    {
        _taskServiceMock.Setup(s => s.UpdateTaskAsync(999, It.IsAny<CreateTaskDto>(), "user1", false)).ReturnsAsync((TaskDto?)null);

        var dto = new CreateTaskDto { Title = "Updated", Description = "D", Status = "InProgress", Priority = "Medium" };
        var result = await _controller.UpdateTask(999, dto);

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        _taskServiceMock.Verify(s => s.UpdateTaskAsync(999, dto, "user1", false), Times.Once);
    }

    [Fact]
    public async Task DeleteTask_ReturnsNotFound_WhenServiceReturnsFalse()
    {
        _taskServiceMock.Setup(s => s.DeleteTaskAsync(999, "user1", false)).ReturnsAsync(false);

        var result = await _controller.DeleteTask(999);

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        _taskServiceMock.Verify(s => s.DeleteTaskAsync(999, "user1", false), Times.Once);
    }

    [Fact]
    public async Task DeleteTask_ReturnsNoContent_WhenServiceReturnsTrue()
    {
        _taskServiceMock.Setup(s => s.DeleteTaskAsync(1, "user1", false)).ReturnsAsync(true);

        var result = await _controller.DeleteTask(1);

        Assert.IsType<NoContentResult>(result);
        _taskServiceMock.Verify(s => s.DeleteTaskAsync(1, "user1", false), Times.Once);
    }

    [Fact]
    public async Task GetStatistics_ReturnsOk_WithStats()
    {
        var stats = new TaskStatisticsDto { TotalCount = 5, PendingCount = 2, InProgressCount = 1, CompletedCount = 2 };
        _taskServiceMock.Setup(s => s.GetTaskStatisticsAsync("user1", false)).ReturnsAsync(stats);

        var result = await _controller.GetStatistics();

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Same(stats, ok.Value);
    }

    [Fact]
    public async Task GetTasks_WhenAdmin_CallsServiceWithIsAdminTrue()
    {
        ControllerTestHelpers.SetAuthenticatedUser(_controller, "admin1", isAdmin: true);
        var tasks = new List<TaskDto>();
        _taskServiceMock.Setup(s => s.GetUserTasksAsync("admin1", true)).ReturnsAsync(tasks);

        var result = await _controller.GetTasks();

        var ok = Assert.IsType<OkObjectResult>(result);
        _taskServiceMock.Verify(s => s.GetUserTasksAsync("admin1", true), Times.Once);
    }
}

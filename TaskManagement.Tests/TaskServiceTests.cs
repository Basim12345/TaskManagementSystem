
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using TaskManagement.API.Data;
using TaskManagement.API.Hubs;
using TaskManagement.API.Models;
using TaskManagement.API.Models.DTOs;
using TaskManagement.API.Services;
using Xunit;

namespace TaskManagement.Tests
{
    public class TaskServiceTests
    {
        private ApplicationDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task CreateTaskAsync_ShouldCreateTask_WhenValidData()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var logger = Mock.Of<ILogger<TaskService>>();
            var hubContext = new Mock<IHubContext<TaskHub>>();
            var service = new TaskService(context, logger, hubContext.Object);

            var user = new ApplicationUser
            {
                Id = "user1",
                Email = "test@test.com",
                FirstName = "Test",
                LastName = "User"
            };
            context.Users.Add(user);
            await context.SaveChangesAsync();

            var createDto = new CreateTaskDto
            {
                Title = "Test Task",
                Description = "Test Description",
                Status = "Pending",
                Priority = "High"
            };

            // Act
            var result = await service.CreateTaskAsync(createDto, user.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Test Task", result.Title);
        }

        [Fact]
        public async Task GetUserTasksAsync_ShouldReturnUserTasks_WhenNotAdmin()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var logger = Mock.Of<ILogger<TaskService>>();
            var hubContext = new Mock<IHubContext<TaskHub>>();
            var service = new TaskService(context, logger, hubContext.Object);

            var user1 = new ApplicationUser { Id = "user1", FirstName = "User", LastName = "One", Email = "user1@test.com", UserName = "user1@test.com" };
            var user2 = new ApplicationUser { Id = "user2", FirstName = "User", LastName = "Two", Email = "user2@test.com", UserName = "user2@test.com" };
            context.Users.AddRange(user1, user2);

            context.Tasks.AddRange(
                new TaskItem { Title = "Task 1", AssignedToUserId = "user1", AssignedToUser = user1 },
                new TaskItem { Title = "Task 2", AssignedToUserId = "user2", AssignedToUser = user2 }
            );
            await context.SaveChangesAsync();

            // Act
            var result = await service.GetUserTasksAsync("user1", false);

            // Assert
            Assert.Single(result);
            Assert.Equal("Task 1", result[0].Title);
        }

        [Fact]
        public async Task GetTaskStatisticsAsync_ShouldReturnCorrectCounts()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var logger = Mock.Of<ILogger<TaskService>>();
            var hubContext = new Mock<IHubContext<TaskHub>>();
            var service = new TaskService(context, logger, hubContext.Object);

            var user = new ApplicationUser { Id = "user1", FirstName = "Test", LastName = "User", Email = "test@test.com", UserName = "test@test.com" };
            context.Users.Add(user);

            context.Tasks.AddRange(
                new TaskItem { Title = "Task 1", Status = TaskManagement.API.Models.TaskStatus.Pending, AssignedToUserId = "user1", AssignedToUser = user },
                new TaskItem { Title = "Task 2", Status = TaskManagement.API.Models.TaskStatus.InProgress, AssignedToUserId = "user1", AssignedToUser = user },
                new TaskItem { Title = "Task 3", Status = TaskManagement.API.Models.TaskStatus.Completed, AssignedToUserId = "user1", AssignedToUser = user }
            );
            await context.SaveChangesAsync();

            // Act
            var result = await service.GetTaskStatisticsAsync("user1", false);

            // Assert
            Assert.Equal(1, result.PendingCount);
            Assert.Equal(1, result.InProgressCount);
            Assert.Equal(1, result.CompletedCount);
            Assert.Equal(3, result.TotalCount);
        }

        [Fact]
        public async Task DeleteTaskAsync_ShouldReturnFalse_WhenTaskNotFound()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var logger = Mock.Of<ILogger<TaskService>>();
            var hubContext = new Mock<IHubContext<TaskHub>>();
            var service = new TaskService(context, logger, hubContext.Object);

            // Act
            var result = await service.DeleteTaskAsync(999, "user1", false);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task SearchAndFilterTasksAsync_ShouldFilterByStatus()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var logger = Mock.Of<ILogger<TaskService>>();
            var hubContext = new Mock<IHubContext<TaskHub>>();
            var service = new TaskService(context, logger, hubContext.Object);

            var user = new ApplicationUser { Id = "user1", FirstName = "Test", LastName = "User", Email = "test@test.com", UserName = "test@test.com" };
            context.Users.Add(user);

            context.Tasks.AddRange(
                new TaskItem { Title = "Task 1", Status = TaskManagement.API.Models.TaskStatus.Pending, AssignedToUserId = "user1", AssignedToUser = user },
                new TaskItem { Title = "Task 2", Status = TaskManagement.API.Models.TaskStatus.Completed, AssignedToUserId = "user1", AssignedToUser = user }
            );
            await context.SaveChangesAsync();

            // Act
            var result = await service.SearchAndFilterTasksAsync("user1", false, null, "Pending", null, null);

            // Assert
            Assert.Single(result);
            Assert.Equal("Task 1", result[0].Title);
        }

        [Fact]
        public async Task GetTaskByIdAsync_ReturnsNull_WhenTaskNotFound()
        {
            var context = GetInMemoryDbContext();
            var logger = Mock.Of<ILogger<TaskService>>();
            var hubContext = new Mock<IHubContext<TaskHub>>();
            var service = new TaskService(context, logger, hubContext.Object);

            var result = await service.GetTaskByIdAsync(999, "user1", false);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetTaskByIdAsync_ReturnsNull_WhenUserNotAuthorized()
        {
            var context = GetInMemoryDbContext();
            var logger = Mock.Of<ILogger<TaskService>>();
            var hubContext = new Mock<IHubContext<TaskHub>>();
            var service = new TaskService(context, logger, hubContext.Object);

            var user1 = new ApplicationUser { Id = "user1", FirstName = "U", LastName = "1", Email = "u1@t.com", UserName = "u1@t.com" };
            var user2 = new ApplicationUser { Id = "user2", FirstName = "U", LastName = "2", Email = "u2@t.com", UserName = "u2@t.com" };
            context.Users.AddRange(user1, user2);
            context.Tasks.Add(new TaskItem { Title = "Other task", AssignedToUserId = "user2", AssignedToUser = user2 });
            await context.SaveChangesAsync();

            var taskId = context.Tasks.First().Id;
            var result = await service.GetTaskByIdAsync(taskId, "user1", isAdmin: false);

            Assert.Null(result);
        }

        [Fact]
        public async Task UpdateTaskAsync_ReturnsNull_WhenTaskNotFound()
        {
            var context = GetInMemoryDbContext();
            var logger = Mock.Of<ILogger<TaskService>>();
            var hubContext = new Mock<IHubContext<TaskHub>>();
            var service = new TaskService(context, logger, hubContext.Object);

            var dto = new CreateTaskDto { Title = "Updated", Description = "D", Status = "InProgress", Priority = "High" };
            var result = await service.UpdateTaskAsync(999, dto, "user1", false);

            Assert.Null(result);
        }
    }
}
using Microsoft.EntityFrameworkCore;
using TaskManagement.API.Data;
using TaskManagement.API.Models;
using Xunit;

namespace TaskManagement.Tests;

/// <summary>
/// Data access layer tests: ApplicationDbContext and Tasks DbSet.
/// </summary>
public class ApplicationDbContextTests
{
    private static ApplicationDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new ApplicationDbContext(options);
    }

    [Fact]
    public void Tasks_DbSet_IsAvailable()
    {
        using var context = CreateContext();
        Assert.NotNull(context.Tasks);
    }

    [Fact]
    public async Task Tasks_CanAddAndRetrieveTask()
    {
        using var context = CreateContext();
        var user = new ApplicationUser { Id = "u1", UserName = "u@t.com", Email = "u@t.com", FirstName = "U", LastName = "1" };
        context.Users.Add(user);
        await context.SaveChangesAsync();

        var task = new TaskItem
        {
            Title = "Data layer task",
            Description = "Test",
            Status = TaskManagement.API.Models.TaskStatus.Pending,
            Priority = TaskManagement.API.Models.TaskPriority.Medium,
            AssignedToUserId = user.Id,
            AssignedToUser = user
        };
        context.Tasks.Add(task);
        await context.SaveChangesAsync();

        Assert.True(task.Id > 0);

        var retrieved = await context.Tasks.Include(t => t.AssignedToUser).FirstOrDefaultAsync(t => t.Id == task.Id);
        Assert.NotNull(retrieved);
        Assert.Equal("Data layer task", retrieved.Title);
        Assert.NotNull(retrieved.AssignedToUser);
        Assert.Equal("u1", retrieved.AssignedToUser.Id);
    }

    [Fact]
    public async Task Tasks_CanQueryByStatus()
    {
        using var context = CreateContext();
        var user = new ApplicationUser { Id = "u1", UserName = "u@t.com", Email = "u@t.com", FirstName = "U", LastName = "1" };
        context.Users.Add(user);
        context.Tasks.AddRange(
            new TaskItem { Title = "P", Status = TaskManagement.API.Models.TaskStatus.Pending, AssignedToUserId = "u1", AssignedToUser = user },
            new TaskItem { Title = "C", Status = TaskManagement.API.Models.TaskStatus.Completed, AssignedToUserId = "u1", AssignedToUser = user }
        );
        await context.SaveChangesAsync();

        var pending = await context.Tasks.CountAsync(t => t.Status == TaskManagement.API.Models.TaskStatus.Pending);
        var completed = await context.Tasks.CountAsync(t => t.Status == TaskManagement.API.Models.TaskStatus.Completed);

        Assert.Equal(1, pending);
        Assert.Equal(1, completed);
    }

    [Fact]
    public async Task Tasks_CanUpdateAndSave()
    {
        using var context = CreateContext();
        var user = new ApplicationUser { Id = "u1", UserName = "u@t.com", Email = "u@t.com", FirstName = "U", LastName = "1" };
        context.Users.Add(user);
        var task = new TaskItem { Title = "Original", Status = TaskManagement.API.Models.TaskStatus.Pending, AssignedToUserId = "u1", AssignedToUser = user };
        context.Tasks.Add(task);
        await context.SaveChangesAsync();

        task.Title = "Updated";
        task.Status = TaskManagement.API.Models.TaskStatus.InProgress;
        await context.SaveChangesAsync();

        var updated = await context.Tasks.AsNoTracking().FirstAsync(t => t.Id == task.Id);
        Assert.Equal("Updated", updated.Title);
        Assert.Equal(TaskManagement.API.Models.TaskStatus.InProgress, updated.Status);
    }

    [Fact]
    public async Task Tasks_CanDelete()
    {
        using var context = CreateContext();
        var user = new ApplicationUser { Id = "u1", UserName = "u@t.com", Email = "u@t.com", FirstName = "U", LastName = "1" };
        context.Users.Add(user);
        var task = new TaskItem { Title = "ToDelete", Status = TaskManagement.API.Models.TaskStatus.Pending, AssignedToUserId = "u1", AssignedToUser = user };
        context.Tasks.Add(task);
        await context.SaveChangesAsync();
        var id = task.Id;

        context.Tasks.Remove(task);
        await context.SaveChangesAsync();

        var found = await context.Tasks.FindAsync(id);
        Assert.Null(found);
    }
}

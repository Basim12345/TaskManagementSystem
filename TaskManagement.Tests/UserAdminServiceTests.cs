using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using TaskManagement.API.Data;
using TaskManagement.API.Models;
using TaskManagement.API.Services;
using Xunit;

namespace TaskManagement.Tests;

public class UserAdminServiceTests
{
    private static (UserManager<ApplicationUser> UserManager, InMemoryUserStore Store) CreateUserManager()
    {
        var store = new InMemoryUserStore();
        var options = Microsoft.Extensions.Options.Options.Create(new IdentityOptions());
        var userManager = new UserManager<ApplicationUser>(
            store,
            options,
            new PasswordHasher<ApplicationUser>(),
            new List<IUserValidator<ApplicationUser>>(),
            new List<IPasswordValidator<ApplicationUser>>(),
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            null!,
            new Mock<ILogger<UserManager<ApplicationUser>>>().Object);
        return (userManager, store);
    }

    private static ApplicationDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task DeleteUserAsync_ReturnsBadRequest_WhenAdminDeletesSelf()
    {
        var (userManager, _) = CreateUserManager();
        var service = new UserAdminService(userManager, CreateDb(), Mock.Of<ILogger<UserAdminService>>());

        var result = await service.DeleteUserAsync("admin-1", "admin-1");

        Assert.False(result.Success);
        Assert.Equal(400, result.StatusCode);
        Assert.Contains("own account", result.Message);
    }

    [Fact]
    public async Task DeleteUserAsync_ReturnsNotFound_WhenUserMissing()
    {
        var (userManager, _) = CreateUserManager();
        var service = new UserAdminService(userManager, CreateDb(), Mock.Of<ILogger<UserAdminService>>());

        var result = await service.DeleteUserAsync("missing", "admin-1");

        Assert.False(result.Success);
        Assert.Equal(404, result.StatusCode);
    }

    [Fact]
    public async Task DeleteUserAsync_ReturnsBadRequest_WhenTargetIsAdmin()
    {
        var (userManager, _) = CreateUserManager();
        var admin = new ApplicationUser { Id = "admin-2", UserName = "a2@t.com", Email = "a2@t.com", FirstName = "A", LastName = "2" };
        await userManager.CreateAsync(admin);
        await userManager.AddToRoleAsync(admin, "Admin");
        var service = new UserAdminService(userManager, CreateDb(), Mock.Of<ILogger<UserAdminService>>());

        var result = await service.DeleteUserAsync("admin-2", "admin-1");

        Assert.False(result.Success);
        Assert.Equal(400, result.StatusCode);
        Assert.Contains("Admin accounts cannot be deleted", result.Message);
    }

    [Fact]
    public async Task DeleteUserAsync_DeletesRegularUserAndAssignedTasks()
    {
        var (userManager, _) = CreateUserManager();
        var user = new ApplicationUser { Id = "u1", UserName = "u@t.com", Email = "u@t.com", FirstName = "John", LastName = "Doe" };
        await userManager.CreateAsync(user);
        await userManager.AddToRoleAsync(user, "User");

        var db = CreateDb();
        db.Users.Add(new ApplicationUser { Id = "u1", UserName = "u@t.com", Email = "u@t.com", FirstName = "John", LastName = "Doe" });
        db.Tasks.Add(new TaskItem
        {
            Title = "Assigned",
            Status = TaskManagement.API.Models.TaskStatus.Pending,
            AssignedToUserId = "u1"
        });
        await db.SaveChangesAsync();

        var service = new UserAdminService(userManager, db, Mock.Of<ILogger<UserAdminService>>());

        var result = await service.DeleteUserAsync("u1", "admin-1");

        Assert.True(result.Success);
        Assert.Equal(200, result.StatusCode);
        Assert.Null(await userManager.FindByIdAsync("u1"));
        Assert.Empty(db.Tasks.ToList());
    }
}

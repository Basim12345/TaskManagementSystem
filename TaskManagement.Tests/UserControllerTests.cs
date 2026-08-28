using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using System.Security.Claims;
using TaskManagement.API.Controllers;
using TaskManagement.API.Models;
using TaskManagement.API.Models.DTOs;
using TaskManagement.API.Services;
using Xunit;

namespace TaskManagement.Tests;

public class UserControllerTests
{
    private static UserManager<ApplicationUser> CreateUserManager()
    {
        var store = new InMemoryUserStore();
        return new UserManager<ApplicationUser>(
            store,
            Microsoft.Extensions.Options.Options.Create(new IdentityOptions()),
            new PasswordHasher<ApplicationUser>(),
            new List<IUserValidator<ApplicationUser>>(),
            new List<IPasswordValidator<ApplicationUser>>(),
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            null!,
            new Mock<ILogger<UserManager<ApplicationUser>>>().Object);
    }

    private static UserController CreateController(Mock<IUserAdminService> adminService, string adminId = "admin-1")
    {
        var controller = new UserController(
            CreateUserManager(),
            adminService.Object,
            Mock.Of<ILogger<UserController>>());

        var identity = new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, adminId),
            new Claim(ClaimTypes.Role, "Admin")
        }, "Test");
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
        };
        return controller;
    }


    [Fact]
    public async Task DeleteUser_ReturnsOk_WhenServiceSucceeds()
    {
        var adminService = new Mock<IUserAdminService>();
        adminService.Setup(s => s.DeleteUserAsync("u1", "admin-1"))
            .ReturnsAsync(new DeleteUserResultDto { Success = true, StatusCode = 200, Message = "User deleted successfully." });
        var controller = CreateController(adminService);

        var result = await controller.DeleteUser("u1");

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, ok.StatusCode);
        adminService.Verify(s => s.DeleteUserAsync("u1", "admin-1"), Times.Once);
    }

    [Fact]
    public async Task DeleteUser_ReturnsBadRequest_WhenDeletingSelf()
    {
        var adminService = new Mock<IUserAdminService>();
        adminService.Setup(s => s.DeleteUserAsync("admin-1", "admin-1"))
            .ReturnsAsync(new DeleteUserResultDto { Success = false, StatusCode = 400, Message = "You cannot delete your own account." });
        var controller = CreateController(adminService);

        var result = await controller.DeleteUser("admin-1");

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task DeleteUser_ReturnsNotFound_WhenUserMissing()
    {
        var adminService = new Mock<IUserAdminService>();
        adminService.Setup(s => s.DeleteUserAsync("missing", "admin-1"))
            .ReturnsAsync(new DeleteUserResultDto { Success = false, StatusCode = 404, Message = "User not found." });
        var controller = CreateController(adminService);

        var result = await controller.DeleteUser("missing");

        Assert.IsType<NotFoundObjectResult>(result);
    }
}

using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using TaskManagement.API.Models;
using TaskManagement.API.Models.DTOs;
using TaskManagement.API.Services;
using Xunit;

namespace TaskManagement.Tests;

public class AuthServiceTests
{
    private static IConfiguration CreateJwtConfig()
    {
        return new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["JwtSettings:SecretKey"] = "TaskManagementSecretKey2024ForJWTTokenGeneration32CharsMin!",
                ["JwtSettings:Issuer"] = "TaskManagementAPI",
                ["JwtSettings:Audience"] = "TaskManagementClient"
            })
            .Build();
    }

    private static (UserManager<ApplicationUser> UserManager, InMemoryUserStore Store) CreateUserManager()
    {
        var store = new InMemoryUserStore();
        var options = new IdentityOptions();
        var optionsAccessor = Microsoft.Extensions.Options.Options.Create(options);
        var passwordHasher = new PasswordHasher<ApplicationUser>();
        var userValidators = new List<IUserValidator<ApplicationUser>>();
        var passwordValidators = new List<IPasswordValidator<ApplicationUser>>();
        var keyNormalizer = new UpperInvariantLookupNormalizer();
        var errors = new IdentityErrorDescriber();
        var logger = new Mock<ILogger<UserManager<ApplicationUser>>>().Object;

        var userManager = new UserManager<ApplicationUser>(
            store,
            optionsAccessor,
            passwordHasher,
            userValidators,
            passwordValidators,
            keyNormalizer,
            errors,
            null!,
            logger);

        return (userManager, store);
    }

    [Fact]
    public async Task RegisterAsync_ReturnsNull_WhenEmailAlreadyExists()
    {
        var (userManager, _) = CreateUserManager();
        var config = CreateJwtConfig();
        var logger = Mock.Of<ILogger<AuthService>>();
        var service = new AuthService(userManager, config, logger);

        var existingUser = new ApplicationUser { Id = "1", UserName = "existing@test.com", Email = "existing@test.com", EmailConfirmed = true };
        await userManager.CreateAsync(existingUser, "Pass123!");

        var dto = new RegisterDto { Email = "existing@test.com", Password = "OtherPass1!", FirstName = "Test", LastName = "User" };
        var result = await service.RegisterAsync(dto);

        Assert.Null(result);
    }

    [Fact]
    public async Task RegisterAsync_ReturnsAuthResponse_WhenValidNewUser()
    {
        var (userManager, _) = CreateUserManager();
        var config = CreateJwtConfig();
        var logger = Mock.Of<ILogger<AuthService>>();
        var service = new AuthService(userManager, config, logger);

        var dto = new RegisterDto { Email = "newuser@test.com", Password = "Pass123!", FirstName = "New", LastName = "User" };
        var result = await service.RegisterAsync(dto);

        Assert.NotNull(result);
        Assert.Equal("newuser@test.com", result.Email);
        Assert.Equal("New", result.FirstName);
        Assert.Equal("User", result.LastName);
        Assert.False(string.IsNullOrEmpty(result.Token));
        Assert.NotEmpty(result.Roles);
        Assert.Contains(result.Roles, r => string.Equals(r, "User", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task LoginAsync_ReturnsNull_WhenUserNotFound()
    {
        var (userManager, _) = CreateUserManager();
        var config = CreateJwtConfig();
        var logger = Mock.Of<ILogger<AuthService>>();
        var service = new AuthService(userManager, config, logger);

        var dto = new LoginDto { Email = "nobody@test.com", Password = "Pass123!" };
        var result = await service.LoginAsync(dto);

        Assert.Null(result);
    }

    [Fact]
    public async Task LoginAsync_ReturnsNull_WhenPasswordWrong()
    {
        var (userManager, _) = CreateUserManager();
        var config = CreateJwtConfig();
        var logger = Mock.Of<ILogger<AuthService>>();
        var service = new AuthService(userManager, config, logger);

        var user = new ApplicationUser { Id = "1", UserName = "user@test.com", Email = "user@test.com", EmailConfirmed = true };
        await userManager.CreateAsync(user, "CorrectPass1!");
        await userManager.AddToRoleAsync(user, "User");

        var dto = new LoginDto { Email = "user@test.com", Password = "WrongPassword" };
        var result = await service.LoginAsync(dto);

        Assert.Null(result);
    }

    [Fact]
    public async Task LoginAsync_ReturnsAuthResponse_WhenValidCredentials()
    {
        var (userManager, _) = CreateUserManager();
        var config = CreateJwtConfig();
        var logger = Mock.Of<ILogger<AuthService>>();
        var service = new AuthService(userManager, config, logger);

        var user = new ApplicationUser { Id = "1", UserName = "login@test.com", Email = "login@test.com", FirstName = "Login", LastName = "Test", EmailConfirmed = true };
        await userManager.CreateAsync(user, "Pass123!");
        await userManager.AddToRoleAsync(user, "User");

        var dto = new LoginDto { Email = "login@test.com", Password = "Pass123!" };
        var result = await service.LoginAsync(dto);

        Assert.NotNull(result);
        Assert.Equal("login@test.com", result.Email);
        Assert.Equal("Login", result.FirstName);
        Assert.False(string.IsNullOrEmpty(result.Token));
        Assert.NotEmpty(result.Roles);
        Assert.Contains(result.Roles, r => string.Equals(r, "User", StringComparison.OrdinalIgnoreCase));
    }
}

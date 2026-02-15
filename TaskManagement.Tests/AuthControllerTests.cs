using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using TaskManagement.API.Controllers;
using TaskManagement.API.Models.DTOs;
using TaskManagement.API.Services;
using Xunit;

namespace TaskManagement.Tests;

public class AuthControllerTests
{
    private readonly Mock<IAuthService> _authServiceMock;
    private readonly Mock<ILogger<AuthController>> _loggerMock;
    private readonly AuthController _controller;

    public AuthControllerTests()
    {
        _authServiceMock = new Mock<IAuthService>();
        _loggerMock = new Mock<ILogger<AuthController>>();
        _controller = new AuthController(_authServiceMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task Register_ReturnsBadRequest_WhenModelStateInvalid()
    {
        _controller.ModelState.AddModelError("Email", "Invalid");

        var dto = new RegisterDto { Email = "test@test.com", Password = "Pass123!", FirstName = "Test", LastName = "User" };
        var result = await _controller.Register(dto);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.NotNull(badRequest.Value);
        _authServiceMock.Verify(s => s.RegisterAsync(It.IsAny<RegisterDto>()), Times.Never);
    }

    [Fact]
    public async Task Register_ReturnsBadRequest_WhenServiceReturnsNull()
    {
        _authServiceMock.Setup(s => s.RegisterAsync(It.IsAny<RegisterDto>())).ReturnsAsync((AuthResponseDto?)null);

        var dto = new RegisterDto { Email = "existing@test.com", Password = "Pass123!", FirstName = "Test", LastName = "User" };
        var result = await _controller.Register(dto);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        _authServiceMock.Verify(s => s.RegisterAsync(dto), Times.Once);
    }

    [Fact]
    public async Task Register_ReturnsOk_WhenServiceReturnsResponse()
    {
        var response = new AuthResponseDto { Token = "jwt", UserId = "u1", Email = "test@test.com", FirstName = "Test", LastName = "User", Roles = new List<string> { "User" } };
        _authServiceMock.Setup(s => s.RegisterAsync(It.IsAny<RegisterDto>())).ReturnsAsync(response);

        var dto = new RegisterDto { Email = "new@test.com", Password = "Pass123!", FirstName = "Test", LastName = "User" };
        var result = await _controller.Register(dto);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Same(response, ok.Value);
        _authServiceMock.Verify(s => s.RegisterAsync(dto), Times.Once);
    }

    [Fact]
    public async Task Login_ReturnsBadRequest_WhenModelStateInvalid()
    {
        _controller.ModelState.AddModelError("Email", "Invalid");

        var dto = new LoginDto { Email = "test@test.com", Password = "Pass123!" };
        var result = await _controller.Login(dto);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        _authServiceMock.Verify(s => s.LoginAsync(It.IsAny<LoginDto>()), Times.Never);
    }

    [Fact]
    public async Task Login_ReturnsUnauthorized_WhenServiceReturnsNull()
    {
        _authServiceMock.Setup(s => s.LoginAsync(It.IsAny<LoginDto>())).ReturnsAsync((AuthResponseDto?)null);

        var dto = new LoginDto { Email = "wrong@test.com", Password = "Wrong" };
        var result = await _controller.Login(dto);

        var unauthorized = Assert.IsType<UnauthorizedObjectResult>(result);
        _authServiceMock.Verify(s => s.LoginAsync(dto), Times.Once);
    }

    [Fact]
    public async Task Login_ReturnsOk_WhenServiceReturnsResponse()
    {
        var response = new AuthResponseDto { Token = "jwt", UserId = "u1", Email = "test@test.com", FirstName = "Test", LastName = "User", Roles = new List<string> { "User" } };
        _authServiceMock.Setup(s => s.LoginAsync(It.IsAny<LoginDto>())).ReturnsAsync(response);

        var dto = new LoginDto { Email = "test@test.com", Password = "Pass123!" };
        var result = await _controller.Login(dto);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Same(response, ok.Value);
        _authServiceMock.Verify(s => s.LoginAsync(dto), Times.Once);
    }
}

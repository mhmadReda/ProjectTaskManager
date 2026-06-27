using FluentAssertions;
using Moq;
using ProjectTaskManager.Application.Features.Auth.Commands;
using ProjectTaskManager.Application.Features.Auth.Handlers;
using ProjectTaskManager.Application.Interfaces;
using ProjectTaskManager.Domain.Entities;
using ProjectTaskManager.Domain.Interfaces;
using Xunit;

namespace ProjectTaskManager.UnitTests.Features.Auth;

public class AuthHandlersTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IJwtService> _jwtServiceMock;
    private readonly Mock<IPasswordService> _passwordServiceMock;
    private readonly Mock<IUserRepository> _userRepositoryMock;

    public AuthHandlersTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _jwtServiceMock = new Mock<IJwtService>();
        _passwordServiceMock = new Mock<IPasswordService>();
        _userRepositoryMock = new Mock<IUserRepository>();

        _unitOfWorkMock.Setup(u => u.Users).Returns(_userRepositoryMock.Object);
    }

    [Fact]
    public async Task RegisterCommandHandler_ShouldReturnSuccess_WhenEmailIsUnique()
    {
        // Arrange
        _userRepositoryMock.Setup(r => r.EmailExistsAsync(It.IsAny<string>())).ReturnsAsync(false);
        _passwordServiceMock.Setup(p => p.HashPassword(It.IsAny<string>())).Returns("hashedPassword");
        _jwtServiceMock.Setup(j => j.GenerateToken(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns("testToken");

        var handler = new RegisterCommandHandler(_unitOfWorkMock.Object, _jwtServiceMock.Object, _passwordServiceMock.Object);
        var command = new RegisterCommand("test@example.com", "Password123", "John", "Doe");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Email.Should().Be("test@example.com");
        result.Data.Token.Should().Be("testToken");
    }

    [Fact]
    public async Task RegisterCommandHandler_ShouldReturnFailure_WhenEmailExists()
    {
        // Arrange
        _userRepositoryMock.Setup(r => r.EmailExistsAsync(It.IsAny<string>())).ReturnsAsync(true);

        var handler = new RegisterCommandHandler(_unitOfWorkMock.Object, _jwtServiceMock.Object, _passwordServiceMock.Object);
        var command = new RegisterCommand("existing@example.com", "Password123", "John", "Doe");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeFalse();
        result.Message.Should().Contain("Email already exists");
    }

    [Fact]
    public async Task LoginCommandHandler_ShouldReturnSuccess_WhenCredentialsAreValid()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "test@example.com",
            PasswordHash = "hashedPassword",
            FirstName = "John",
            LastName = "Doe",
            Role = "User"
        };

        _userRepositoryMock.Setup(r => r.GetByEmailAsync("test@example.com")).ReturnsAsync(user);
        _passwordServiceMock.Setup(p => p.VerifyPassword("Password123", "hashedPassword")).Returns(true);
        _jwtServiceMock.Setup(j => j.GenerateToken(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns("testToken");

        var handler = new LoginCommandHandler(_unitOfWorkMock.Object, _jwtServiceMock.Object, _passwordServiceMock.Object);
        var command = new LoginCommand("test@example.com", "Password123");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Email.Should().Be("test@example.com");
    }

    [Fact]
    public async Task LoginCommandHandler_ShouldReturnFailure_WhenPasswordIsInvalid()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "test@example.com",
            PasswordHash = "hashedPassword"
        };

        _userRepositoryMock.Setup(r => r.GetByEmailAsync("test@example.com")).ReturnsAsync(user);
        _passwordServiceMock.Setup(p => p.VerifyPassword("WrongPassword", "hashedPassword")).Returns(false);

        var handler = new LoginCommandHandler(_unitOfWorkMock.Object, _jwtServiceMock.Object, _passwordServiceMock.Object);
        var command = new LoginCommand("test@example.com", "WrongPassword");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeFalse();
        result.Message.Should().Contain("Invalid email or password");
    }
}

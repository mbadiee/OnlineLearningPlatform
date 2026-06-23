using FluentAssertions;
using Moq;
using OnlineLearning.Application.Features.Auth.Commands.Login;
using OnlineLearning.Application.Interfaces;
using OnlineLearning.Domain.Entities;
using OnlineLearning.Infrastructure.Features.Auth.Commands.Login;
using OnlineLearning.Infrastructure.Data;
using OnlineLearning.Tests.Helpers;

namespace OnlineLearning.Tests.Features.Auth;

public class LoginHandlerTests
{
    private async Task<(AppDbContext context, Mock<IJwtService> jwtMock)> SeedUser()
    {
        var context = TestDbContextFactory.Create();
        var jwtMock = new Mock<IJwtService>();
        jwtMock.Setup(j => j.GenerateToken(It.IsAny<User>())).Returns("fake-token");

        // یک کاربر از پیش در دیتابیس می‌گذاریم
        context.Users.Add(new User
        {
            FullName = "مریم بدیعی",
            Email = "maryam@test.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
            Role = "Instructor",
            IsActive = true
        });
        await context.SaveChangesAsync();

        return (context, jwtMock);
    }

    [Fact]
    public async Task Handle_CorrectCredentials_ReturnsToken()
    {
        // Arrange
        var (context, jwtMock) = await SeedUser();
        var handler = new LoginHandler(context, jwtMock.Object);
        var command = new LoginCommand("maryam@test.com", "123456");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Token.Should().Be("fake-token");
        result.Role.Should().Be("Instructor");
        result.Email.Should().Be("maryam@test.com");
    }

    [Fact]
    public async Task Handle_WrongPassword_ThrowsException()
    {
        // Arrange
        var (context, jwtMock) = await SeedUser();
        var handler = new LoginHandler(context, jwtMock.Object);
        var command = new LoginCommand("maryam@test.com", "wrong-password");

        // Act + Assert
        var act = async () => await handler.Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<Exception>()
                 .WithMessage("ایمیل یا رمز عبور اشتباه است.");
    }

    [Fact]
    public async Task Handle_WrongEmail_ThrowsException()
    {
        // Arrange
        var (context, jwtMock) = await SeedUser();
        var handler = new LoginHandler(context, jwtMock.Object);
        var command = new LoginCommand("notexist@test.com", "123456");

        // Act + Assert
        var act = async () => await handler.Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<Exception>()
                 .WithMessage("ایمیل یا رمز عبور اشتباه است.");
    }

    [Fact]
    public async Task Handle_InactiveUser_ThrowsException()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        var jwtMock = new Mock<IJwtService>();

        context.Users.Add(new User
        {
            FullName = "کاربر غیرفعال",
            Email = "inactive@test.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
            Role = "Student",
            IsActive = false   // ← غیرفعال
        });
        await context.SaveChangesAsync();

        var handler = new LoginHandler(context, jwtMock.Object);
        var command = new LoginCommand("inactive@test.com", "123456");

        // Act + Assert
        var act = async () => await handler.Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<Exception>()
                 .WithMessage("حساب کاربری غیرفعال است.");
    }
}

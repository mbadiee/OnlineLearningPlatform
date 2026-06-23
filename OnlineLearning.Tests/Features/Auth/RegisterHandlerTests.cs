using FluentAssertions;
using Moq;
using OnlineLearning.Application.Features.Auth.Commands.Register;
using OnlineLearning.Application.Interfaces;
using OnlineLearning.Infrastructure.Features.Auth.Commands.Register;
using OnlineLearning.Tests.Helpers;

namespace OnlineLearning.Tests.Features.Auth;

public class RegisterHandlerTests
{
    // هر تست از این pattern پیروی می‌کند:
    // Arrange → آماده‌سازی
    // Act     → اجرای عملیات
    // Assert  → بررسی نتیجه

    [Fact]
    public async Task Handle_ValidData_ReturnsAuthResult()
    {
        // Arrange
        var context = TestDbContextFactory.Create();

        // Mock برای IJwtService — نمی‌خواهیم توکن واقعی بسازیم
        var jwtMock = new Mock<IJwtService>();
        jwtMock.Setup(j => j.GenerateToken(It.IsAny<OnlineLearning.Domain.Entities.User>()))
               .Returns("fake-jwt-token");

        var handler = new RegisterHandler(context, jwtMock.Object);
        var command = new RegisterCommand("مریم بدیعی", "maryam@test.com", "123456");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert — با FluentAssertions خواناتر است
        result.Should().NotBeNull();
        result.Email.Should().Be("maryam@test.com");
        result.FullName.Should().Be("مریم بدیعی");
        result.Role.Should().Be("Student");
        result.Token.Should().Be("fake-jwt-token");
        result.UserId.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task Handle_DuplicateEmail_ThrowsException()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        var jwtMock = new Mock<IJwtService>();
        jwtMock.Setup(j => j.GenerateToken(It.IsAny<OnlineLearning.Domain.Entities.User>()))
               .Returns("fake-jwt-token");

        var handler = new RegisterHandler(context, jwtMock.Object);
        var command = new RegisterCommand("مریم بدیعی", "maryam@test.com", "123456");

        // اول یک بار ثبت‌نام می‌کنیم
        await handler.Handle(command, CancellationToken.None);

        // Act + Assert — بار دوم باید خطا بدهد
        var act = async () => await handler.Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<Exception>()
                 .WithMessage("این ایمیل قبلاً ثبت شده است.");
    }

    [Fact]
    public async Task Handle_ValidData_SavesUserToDatabase()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        var jwtMock = new Mock<IJwtService>();
        jwtMock.Setup(j => j.GenerateToken(It.IsAny<OnlineLearning.Domain.Entities.User>()))
               .Returns("fake-jwt-token");

        var handler = new RegisterHandler(context, jwtMock.Object);
        var command = new RegisterCommand("مریم بدیعی", "maryam@test.com", "123456");

        // Act
        await handler.Handle(command, CancellationToken.None);

        // Assert — کاربر واقعاً در دیتابیس ذخیره شده باشد
        context.Users.Should().HaveCount(1);
        context.Users.First().Email.Should().Be("maryam@test.com");
        context.Users.First().PasswordHash.Should().NotBe("123456"); // باید هش شده باشد
    }
}

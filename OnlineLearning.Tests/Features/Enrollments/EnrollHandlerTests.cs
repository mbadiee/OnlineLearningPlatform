using FluentAssertions;
using OnlineLearning.Application.Features.Enrollments.Commands.Enroll;
using OnlineLearning.Domain.Entities;
using OnlineLearning.Infrastructure.Features.Enrollments.Commands.Enroll;
using OnlineLearning.Infrastructure.Data;
using OnlineLearning.Tests.Helpers;

namespace OnlineLearning.Tests.Features.Enrollments;

public class EnrollHandlerTests
{
    private async Task<AppDbContext> SeedData()
    {
        var context = TestDbContextFactory.Create();

        context.Users.Add(new User
        {
            Id = 1, FullName = "مریم دانشجو", Email = "s@test.com",
            PasswordHash = "h", Role = "Student", IsActive = true
        });

        context.Courses.Add(new Course
        {
            Id = 1, Title = "آموزش C#", Description = "d",
            Price = 100, Level = "Beginner", IsPublished = true, InstructorId = 99
        });

        await context.SaveChangesAsync();
        return context;
    }

    [Fact]
    public async Task Handle_ValidEnroll_ReturnsEnrollmentDto()
    {
        // Arrange
        var context = await SeedData();
        var handler = new EnrollHandler(context);
        var command = new EnrollCommand(1, 1);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.UserId.Should().Be(1);
        result.CourseId.Should().Be(1);
        result.CourseTitle.Should().Be("آموزش C#");
        result.IsCompleted.Should().BeFalse();
    }

    [Fact]
    public async Task Handle_DuplicateEnroll_ThrowsException()
    {
        // Arrange
        var context = await SeedData();
        var handler = new EnrollHandler(context);
        var command = new EnrollCommand(1, 1);

        // اول بار ثبت‌نام موفق
        await handler.Handle(command, CancellationToken.None);

        // Act + Assert — دوم بار باید خطا بدهد
        var act = async () => await handler.Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<Exception>()
                 .WithMessage("قبلاً در این دوره ثبت‌نام کرده‌اید.");
    }

    [Fact]
    public async Task Handle_UnpublishedCourse_ThrowsException()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        context.Users.Add(new User { Id = 1, FullName = "s", Email = "s@t.com", PasswordHash = "h", Role = "Student", IsActive = true });
        context.Courses.Add(new Course { Id = 1, Title = "پیش‌نویس", Description = "d", Price = 0, Level = "Beginner", IsPublished = false, InstructorId = 99 });
        await context.SaveChangesAsync();

        var handler = new EnrollHandler(context);
        var command = new EnrollCommand(1, 1);

        // Act + Assert
        var act = async () => await handler.Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<Exception>()
                 .WithMessage("دوره یافت نشد یا منتشر نشده است.");
    }

    [Fact]
    public async Task Handle_NonExistentCourse_ThrowsException()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        context.Users.Add(new User { Id = 1, FullName = "s", Email = "s@t.com", PasswordHash = "h", Role = "Student", IsActive = true });
        await context.SaveChangesAsync();

        var handler = new EnrollHandler(context);
        var command = new EnrollCommand(1, 999);   // courseId که وجود ندارد

        // Act + Assert
        var act = async () => await handler.Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<Exception>()
                 .WithMessage("دوره یافت نشد یا منتشر نشده است.");
    }

    [Fact]
    public async Task Handle_ValidEnroll_SavesEnrollmentToDB()
    {
        // Arrange
        var context = await SeedData();
        var handler = new EnrollHandler(context);

        // Act
        await handler.Handle(new EnrollCommand(1, 1), CancellationToken.None);

        // Assert
        context.Enrollments.Should().HaveCount(1);
        context.Enrollments.First().UserId.Should().Be(1);
        context.Enrollments.First().CourseId.Should().Be(1);
    }
}

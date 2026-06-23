using FluentAssertions;
using OnlineLearning.Application.Features.Courses.Commands.CreateCourse;
using OnlineLearning.Infrastructure.Features.Courses.Commands.CreateCourse;
using OnlineLearning.Tests.Helpers;

namespace OnlineLearning.Tests.Features.Courses;

public class CreateCourseHandlerTests
{
    [Fact]
    public async Task Handle_ValidCommand_ReturnsCourseDto()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        var handler = new CreateCourseHandler(context);
        var command = new CreateCourseCommand(1, "آموزش C#", "توضیحات دوره", 500000, "Beginner", null);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().BeGreaterThan(0);
        result.Title.Should().Be("آموزش C#");
        result.Level.Should().Be("Beginner");
        result.IsPublished.Should().BeFalse();
        result.InstructorId.Should().Be(1);
    }

    [Fact]
    public async Task Handle_ValidCommand_SavesCourseToDB()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        var handler = new CreateCourseHandler(context);
        var command = new CreateCourseCommand(1, "آموزش Docker", "توضیحات", 0, "Advanced", null);

        // Act
        await handler.Handle(command, CancellationToken.None);

        // Assert
        context.Courses.Should().HaveCount(1);
        context.Courses.First().Title.Should().Be("آموزش Docker");
        context.Courses.First().IsPublished.Should().BeFalse();
    }

    [Fact]
    public async Task Handle_NewCourse_IsAlwaysUnpublished()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        var handler = new CreateCourseHandler(context);
        var command = new CreateCourseCommand(5, "هر دوره‌ای", "توضیح", 100, "Intermediate", null);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert — دوره جدید هرگز نباید Published باشد
        result.IsPublished.Should().BeFalse("دوره جدید باید مرور مدیر را طی کند");
    }
}

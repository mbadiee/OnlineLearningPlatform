using FluentAssertions;
using OnlineLearning.Application.Features.Courses.Queries.GetAllCourses;
using OnlineLearning.Domain.Entities;
using OnlineLearning.Infrastructure.Features.Courses.Queries.GetAllCourses;
using OnlineLearning.Infrastructure.Data;
using OnlineLearning.Tests.Helpers;

namespace OnlineLearning.Tests.Features.Courses;

public class GetAllCoursesHandlerTests
{
    private async Task<AppDbContext> SeedCourses()
    {
        var context = TestDbContextFactory.Create();

        var instructor = new User
        {
            FullName = "علی مدرس", Email = "i@test.com",
            PasswordHash = "h", Role = "Instructor", IsActive = true
        };
        context.Users.Add(instructor);
        await context.SaveChangesAsync();

        context.Courses.AddRange(
            new Course { Title = "آموزش C#", Description = "desc", Price = 100, Level = "Beginner", IsPublished = true, InstructorId = instructor.Id },
            new Course { Title = "آموزش Docker", Description = "desc", Price = 200, Level = "Advanced", IsPublished = true, InstructorId = instructor.Id },
            new Course { Title = "دوره پیش‌نویس", Description = "desc", Price = 300, Level = "Beginner", IsPublished = false, InstructorId = instructor.Id }
        );
        await context.SaveChangesAsync();
        return context;
    }

    [Fact]
    public async Task Handle_NoFilter_ReturnsOnlyPublishedCourses()
    {
        // Arrange
        var context = await SeedCourses();
        var handler = new GetAllCoursesHandler(context);
        var query = new GetAllCoursesQuery(null, null);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert — فقط ۲ دوره Published
        result.Should().HaveCount(2);
        result.Should().OnlyContain(c => c.IsPublished);
    }

    [Fact]
    public async Task Handle_WithLevelFilter_ReturnsFilteredCourses()
    {
        // Arrange
        var context = await SeedCourses();
        var handler = new GetAllCoursesHandler(context);
        var query = new GetAllCoursesQuery(null, "Beginner");

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().HaveCount(1);
        result.First().Title.Should().Be("آموزش C#");
    }

    [Fact]
    public async Task Handle_WithSearchFilter_ReturnsCoursesByTitle()
    {
        // Arrange
        var context = await SeedCourses();
        var handler = new GetAllCoursesHandler(context);
        var query = new GetAllCoursesQuery("Docker", null);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().HaveCount(1);
        result.First().Title.Should().Be("آموزش Docker");
    }

    [Fact]
    public async Task Handle_EmptyDB_ReturnsEmptyList()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        var handler = new GetAllCoursesHandler(context);
        var query = new GetAllCoursesQuery(null, null);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().BeEmpty();
    }
}

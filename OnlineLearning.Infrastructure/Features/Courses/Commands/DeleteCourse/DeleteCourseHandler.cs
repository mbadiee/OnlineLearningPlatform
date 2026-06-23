using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineLearning.Application.Features.Courses.Commands.DeleteCourse;
using OnlineLearning.Infrastructure.Data;

namespace OnlineLearning.Infrastructure.Features.Courses.Commands.DeleteCourse;

public class DeleteCourseHandler : IRequestHandler<DeleteCourseCommand, bool>
{
    private readonly AppDbContext _context;

    public DeleteCourseHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(DeleteCourseCommand request, CancellationToken cancellationToken)
    {
        var course = await _context.Courses
            .FirstOrDefaultAsync(c => c.Id == request.Id && c.InstructorId == request.InstructorId, cancellationToken);

        if (course == null) return false;

        _context.Courses.Remove(course);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}

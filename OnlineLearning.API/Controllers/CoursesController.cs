using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineLearning.Application.DTOs.Course;
using OnlineLearning.Application.Features.Courses.Commands.CreateCourse;
using OnlineLearning.Application.Features.Courses.Commands.DeleteCourse;
using OnlineLearning.Application.Features.Courses.Commands.UpdateCourse;
using OnlineLearning.Application.Features.Courses.Queries.GetAllCourses;
using OnlineLearning.Application.Features.Courses.Queries.GetCourseById;
using System.Security.Claims;

namespace OnlineLearning.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<CoursesController> _logger;

    public CoursesController(IMediator mediator, ILogger<CoursesController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>دریافت همه دوره‌های منتشر شده — عمومی (بدون Token)</summary>
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll([FromQuery] string? search, [FromQuery] string? level)
    {
        _logger.LogInformation("دریافت لیست دوره‌ها — search: {Search}, level: {Level}", search, level);
        var result = await _mediator.Send(new GetAllCoursesQuery(search, level));
        _logger.LogInformation("{Count} دوره یافت شد", result.Count);
        return Ok(result);
    }

    /// <summary>دریافت یک دوره — عمومی (بدون Token)</summary>
    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _mediator.Send(new GetCourseByIdQuery(id));
        if (result == null)
        {
            _logger.LogWarning("دوره با Id {CourseId} یافت نشد", id);
            return NotFound(new { message = "دوره یافت نشد." });
        }
        return Ok(result);
    }

    /// <summary>ساخت دوره جدید — فقط Instructor (نیاز به Token)</summary>
    [HttpPost]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<IActionResult> Create([FromBody] CreateCourseDto dto)
    {
        var instructorId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        _logger.LogInformation("مدرس {InstructorId} در حال ساخت دوره: {Title}", instructorId, dto.Title);

        var command = new CreateCourseCommand(instructorId, dto.Title, dto.Description, dto.Price, dto.Level, dto.ThumbnailUrl);
        var result = await _mediator.Send(command);

        _logger.LogInformation("دوره با Id {CourseId} توسط مدرس {InstructorId} ساخته شد", result.Id, instructorId);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>ویرایش دوره — فقط مدرس خودش (نیاز به Token)</summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCourseDto dto)
    {
        var instructorId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var command = new UpdateCourseCommand(id, instructorId, dto.Title, dto.Description, dto.Price, dto.Level, dto.IsPublished, dto.ThumbnailUrl);
        var result = await _mediator.Send(command);

        if (result == null)
        {
            _logger.LogWarning("مدرس {InstructorId} سعی کرد دوره {CourseId} را ویرایش کند ولی یافت نشد یا دسترسی ندارد", instructorId, id);
            return NotFound(new { message = "دوره یافت نشد یا دسترسی ندارید." });
        }

        _logger.LogInformation("دوره {CourseId} توسط مدرس {InstructorId} ویرایش شد", id, instructorId);
        return Ok(result);
    }

    /// <summary>حذف دوره — فقط مدرس خودش (نیاز به Token)</summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var instructorId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var result = await _mediator.Send(new DeleteCourseCommand(id, instructorId));
        if (!result)
        {
            _logger.LogWarning("مدرس {InstructorId} سعی کرد دوره {CourseId} را حذف کند ولی یافت نشد یا دسترسی ندارد", instructorId, id);
            return NotFound(new { message = "دوره یافت نشد یا دسترسی ندارید." });
        }

        _logger.LogInformation("دوره {CourseId} توسط مدرس {InstructorId} حذف شد", id, instructorId);
        return NoContent();
    }
}

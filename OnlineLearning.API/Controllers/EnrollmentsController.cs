using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineLearning.Application.Features.Enrollments.Commands.Enroll;
using OnlineLearning.Application.Features.Enrollments.Queries.GetUserEnrollments;
using OnlineLearning.Application.Features.Enrollments.Queries.IsEnrolled;
using System.Security.Claims;

namespace OnlineLearning.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EnrollmentsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<EnrollmentsController> _logger;

    public EnrollmentsController(IMediator mediator, ILogger<EnrollmentsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>ثبت‌نام کاربر در یک دوره — نیاز به Token</summary>
    [HttpPost]
    public async Task<IActionResult> Enroll([FromQuery] int courseId)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        _logger.LogInformation("کاربر {UserId} درخواست ثبت‌نام در دوره {CourseId} را دارد", userId, courseId);

        try
        {
            var result = await _mediator.Send(new EnrollCommand(userId, courseId));
            _logger.LogInformation("کاربر {UserId} با موفقیت در دوره {CourseId} ثبت‌نام کرد", userId, courseId);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("ثبت‌نام کاربر {UserId} در دوره {CourseId} ناموفق: {Message}", userId, courseId, ex.Message);
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>دریافت دوره‌های من — نیاز به Token</summary>
    [HttpGet("my-courses")]
    public async Task<IActionResult> GetMyCourses()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await _mediator.Send(new GetUserEnrollmentsQuery(userId));
        _logger.LogInformation("کاربر {UserId} — {Count} دوره ثبت‌نام شده", userId, result.Count);
        return Ok(result);
    }

    /// <summary>بررسی ثبت‌نام در یک دوره — نیاز به Token</summary>
    [HttpGet("check/{courseId}")]
    public async Task<IActionResult> CheckEnrollment(int courseId)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var isEnrolled = await _mediator.Send(new IsEnrolledQuery(userId, courseId));
        return Ok(new { isEnrolled });
    }
}

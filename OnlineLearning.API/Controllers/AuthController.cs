using MediatR;
using Microsoft.AspNetCore.Mvc;
using OnlineLearning.Application.DTOs.Auth;
using OnlineLearning.Application.Features.Auth.Commands.Login;
using OnlineLearning.Application.Features.Auth.Commands.Register;

namespace OnlineLearning.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IMediator mediator, ILogger<AuthController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>ثبت‌نام کاربر جدید</summary>
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        _logger.LogInformation("درخواست ثبت‌نام برای ایمیل: {Email}", dto.Email);
        try
        {
            var result = await _mediator.Send(new RegisterCommand(dto.FullName, dto.Email, dto.Password));
            _logger.LogInformation("ثبت‌نام موفق — UserId: {UserId}, Email: {Email}", result.UserId, result.Email);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("ثبت‌نام ناموفق برای {Email}: {Message}", dto.Email, ex.Message);
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>ورود به سیستم</summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        _logger.LogInformation("درخواست ورود برای ایمیل: {Email}", dto.Email);
        try
        {
            var result = await _mediator.Send(new LoginCommand(dto.Email, dto.Password));
            _logger.LogInformation("ورود موفق — UserId: {UserId}, Role: {Role}", result.UserId, result.Role);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("ورود ناموفق برای {Email}: {Message}", dto.Email, ex.Message);
            return Unauthorized(new { message = ex.Message });
        }
    }
}

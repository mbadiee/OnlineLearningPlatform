using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineLearning.Application.DTOs.Auth;
using OnlineLearning.Application.Features.Auth.Commands.Login;
using OnlineLearning.Application.Interfaces;
using OnlineLearning.Infrastructure.Data;

namespace OnlineLearning.Infrastructure.Features.Auth.Commands.Login;

public class LoginHandler : IRequestHandler<LoginCommand, AuthResultDto>
{
    private readonly AppDbContext _context;
    private readonly IJwtService _jwtService;

    public LoginHandler(AppDbContext context, IJwtService jwtService)
    {
        _context = context;
        _jwtService = jwtService;
    }

    public async Task<AuthResultDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email, cancellationToken);
        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            throw new Exception("ایمیل یا رمز عبور اشتباه است.");

        if (!user.IsActive)
            throw new Exception("حساب کاربری غیرفعال است.");

        return new AuthResultDto
        {
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role,
            Token = _jwtService.GenerateToken(user)
        };
    }
}

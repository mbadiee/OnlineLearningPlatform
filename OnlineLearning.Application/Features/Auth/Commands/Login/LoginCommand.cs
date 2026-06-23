using MediatR;
using OnlineLearning.Application.DTOs.Auth;

namespace OnlineLearning.Application.Features.Auth.Commands.Login;

public record LoginCommand(string Email, string Password) : IRequest<AuthResultDto>;

using MediatR;
using OnlineLearning.Application.DTOs.Auth;

namespace OnlineLearning.Application.Features.Auth.Commands.Register;

public record RegisterCommand(string FullName, string Email, string Password)
    : IRequest<AuthResultDto>;

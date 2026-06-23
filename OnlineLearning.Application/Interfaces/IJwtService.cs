using OnlineLearning.Domain.Entities;

namespace OnlineLearning.Application.Interfaces;

public interface IJwtService
{
    string GenerateToken(User user);
}

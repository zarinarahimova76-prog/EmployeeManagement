using Domain.Entities;

namespace Application.Interfaces;

public interface IJwtTokenGenerator
{
    (string Token, DateTime ExpiresAtUtc) Generate(Employee employee);
}

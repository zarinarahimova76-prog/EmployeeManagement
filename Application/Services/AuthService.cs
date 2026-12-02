using Application.DTOs.Auth;
using Application.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Application.Services;

public class AuthService : IAuthService
{
    private readonly IEmployeeRepository _employees;
    private readonly IPasswordHasher<Employee> _passwordHasher;
    private readonly IJwtTokenGenerator _tokenGenerator;

    public AuthService(
        IEmployeeRepository employees,
        IPasswordHasher<Employee> passwordHasher,
        IJwtTokenGenerator tokenGenerator)
    {
        _employees = employees;
        _passwordHasher = passwordHasher;
        _tokenGenerator = tokenGenerator;
    }

    public async Task<AuthResponseDto?> RegisterAsync(RegisterRequestDto request)
    {
        var email = request.Email.Trim();
        if (await _employees.AuthenticationEmailExistsAsync(email))
            return null;

        var employee = new Employee
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Email = email,
            Phone = request.Phone?.Trim(),
            HireDate = request.HireDate!.Value,
            Salary = request.Salary,
            DepartmentId = request.DepartmentId,
            PositionId = request.PositionId,
            IsActive = true
        };
        employee.PasswordHash = _passwordHasher.HashPassword(employee, request.Password);
        employee.Id = await _employees.CreateForAuthenticationAsync(employee);
        return CreateResponse(employee);
    }

    public async Task<AuthResponseDto?> LoginAsync(LoginRequestDto request)
    {
        var employee = await _employees.GetByEmailForAuthenticationAsync(request.Email.Trim());
        if (employee is null || !employee.IsActive || string.IsNullOrEmpty(employee.PasswordHash))
            return null;

        var result = _passwordHasher.VerifyHashedPassword(employee, employee.PasswordHash, request.Password);
        if (result == PasswordVerificationResult.Failed)
            return null;

        return CreateResponse(employee);
    }

    private AuthResponseDto CreateResponse(Employee employee)
    {
        var (token, expiresAtUtc) = _tokenGenerator.Generate(employee);
        return new AuthResponseDto
        {
            Token = token,
            ExpiresAtUtc = expiresAtUtc,
            Employee = new AuthEmployeeDto
            {
                Id = employee.Id,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                Email = employee.Email,
                Phone = employee.Phone,
                HireDate = employee.HireDate,
                Salary = employee.Salary,
                IsActive = employee.IsActive,
                DepartmentId = employee.DepartmentId,
                PositionId = employee.PositionId
            }
        };
    }
}

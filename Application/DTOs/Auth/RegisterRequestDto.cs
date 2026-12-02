using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Auth;

public class RegisterRequestDto
{
    [Required, StringLength(100)] public string FirstName { get; set; } = string.Empty;
    [Required, StringLength(100)] public string LastName { get; set; } = string.Empty;
    [Required, EmailAddress, StringLength(150)] public string Email { get; set; } = string.Empty;
    [Phone, StringLength(20)] public string? Phone { get; set; }
    [Required] public DateTime? HireDate { get; set; }
    [Range(typeof(decimal), "0", "999999999")] public decimal Salary { get; set; }
    [Range(1, int.MaxValue)] public int DepartmentId { get; set; }
    [Range(1, int.MaxValue)] public int PositionId { get; set; }
    [Required, MinLength(8)] public string Password { get; set; } = string.Empty;
}

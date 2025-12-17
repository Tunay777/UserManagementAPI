using System.ComponentModel.DataAnnotations;
namespace UserManagementAPI.Dtos;
public class CreateUserDto
{
    [Required, MinLength(1), MaxLength(100)]
    public string FirstName { get; set; } = "";
    [Required, MinLength(1), MaxLength(100)]
    public string LastName { get; set; } = "";
    [Required, EmailAddress, MaxLength(200)]
    public string Email { get; set; } = "";
    [MaxLength(200)]
    public string? Department { get; set; }
}

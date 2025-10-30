using System.ComponentModel.DataAnnotations;

namespace CMS.Service.DTOs.Authentication;

public sealed record RegistrationDTO
{
    [Required(ErrorMessage = "Name is required")]
    [MaxLength(50, ErrorMessage = "Name should not be more then 50")]
    public string Name { get; set; } = string.Empty;
    [Required(ErrorMessage = "Email is required")]
    [MaxLength(100, ErrorMessage = "Email cannot be more then 100")]
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    [Required(ErrorMessage = "Role Id is requied")]
    public int RoleId { get; set; }
    [Required(ErrorMessage = "Password is requied")]
    public string Password { get; set; } = string.Empty;
    [Required(ErrorMessage = "Confirm password is required")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

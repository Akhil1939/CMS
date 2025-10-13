using System.ComponentModel.DataAnnotations;

namespace CMS.Service.DTOs.Authentication;

public sealed class RegistrationDTO
{
    [Required]
    public string Name { get; set; } = string.Empty;
    [Required]
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    [Required]
    public int RoleId { get; set; }
    [Required]
    public string Password { get; set; } = string.Empty;
    [Required]
    public string ConfirmPassword { get; set; } = string.Empty;
}

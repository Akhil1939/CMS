using System.ComponentModel.DataAnnotations;

namespace CMS.Service.DTOs.Authentication;

public sealed record LoginDTO
{
    [Required(ErrorMessage = "Email is required")]
    public string Email { get; set; } = string.Empty;
    [Required(ErrorMessage = "Password is required")]
    public string Password { get; set; } = string.Empty;
    public bool RememberMe { get; set; }
}

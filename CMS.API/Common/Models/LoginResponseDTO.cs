namespace CMS.Common.Models;

public sealed class LoginResponseDTO
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public bool RememberMe { get; set; }
    public string? ResturantName { get; set; }
    public int? ResturantId { get; set; }
    public string? ResturantLogo { get; set; }
}

namespace CMS.Service.DTOs.Authentication;

public sealed class RefreshTokenDTO
{
    public string? RefreshToken { get; set; }
    public bool RememberMe { get; set; }
}

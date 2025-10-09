namespace CMS.Service.DTOs.Authentication;

public sealed class ValidateAccessTokenDTO
{
    public string? AccessToken { get; set; }
    public string? RefreshToken { get; set; }
}

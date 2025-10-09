namespace CMS.Common.Models;

public sealed class LoginResponseDTO
{
    public string AccessToken { get; set; }
    public string RefreshToken { get; set; }
    public bool RememberMe { get; set; }
}

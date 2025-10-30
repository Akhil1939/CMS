namespace CMS.Service.DTOs.Authentication;

public sealed class ValidateTokenResponseDTO
{
    public bool? IsValid { get; set; }
    public bool? IsExpired { get; set; }
    public bool IsRememberMe { get; set; }
    public string? ResturantName { get; set; }
    public int? ResturantId { get; set; }
    public string? ResturantLogo { get; set; }
}

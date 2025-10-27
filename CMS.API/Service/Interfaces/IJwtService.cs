using System.Security.Claims;

namespace CMS.Service.Interfaces;

public interface IJwtService
{
    string GenerateJwtToken(string userName, string userID, bool rememberMe);
    string GenerateRefreshTokenJwt(string userName, string userID, bool rememberMe);
    string GenerateCustomerToken(string customerName, string customerOrderId, string customerEmail);
    public (bool? isValid, bool? isExpired, ClaimsPrincipal principal) ValidateToken(string token);
    public bool IsRefreshTokenValid(string token);
    public ClaimsPrincipal GetClaimsFromToken(string token);
    public string GetClaimValue(string token, string claimType);
}

using CMS.Service.Interfaces;
using Microsoft.AspNetCore.Http;

namespace CMS.Service.Implementations;

public class CookieService(IHttpContextAccessor httpContextAccessor): ICookieService
{
    private HttpContext HttpContext => httpContextAccessor.HttpContext 
        ?? throw new InvalidOperationException("HttpContext is not available");

    public void SetAuthCookies(string accessToken, string refreshToken, bool rememberMe)
    {
        DateTime expirationTime = rememberMe ? DateTime.UtcNow.AddDays(30) : DateTime.UtcNow.AddDays(7);
        
        SetCookie("AccessToken", accessToken, expirationTime);
        SetCookie("RefreshToken", refreshToken, expirationTime);
    }

    public void ClearAuthCookies()
    {
        RemoveCookie("AccessToken");
        RemoveCookie("RefreshToken");
    }

    public void SetCookie(string name, string value, DateTime expiryTime)
    {
        HttpContext.Response.Cookies.Append(name, value, new CookieOptions
        {
            HttpOnly = false,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = expiryTime
        });
    }

    public void RemoveCookie(string name)
    {
        HttpContext.Response.Cookies.Delete(name, new CookieOptions
        {
            Path = "/",
            Secure = true,
            SameSite = SameSiteMode.Strict
        });
    }
}

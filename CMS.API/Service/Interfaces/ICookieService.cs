namespace CMS.Service.Interfaces;

public interface ICookieService
{
    void SetAuthCookies(string accessToken, string refreshToken, bool rememberMe);
    void ClearAuthCookies();
    void SetCookie(string name, string value, DateTime expiryTime);
    void RemoveCookie(string name);
}

using CMS.Common.Models;
using CMS.Service.DTOs.Authentication;
using CMS.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CMS.API.AuthenticationAttribute;

public class CustomAuthenticationAttribute : Attribute, IAsyncAuthorizationFilter
{
    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        HttpContext httpContext = context.HttpContext;
        String? accessToken = httpContext.Request.Headers["AccessToken"].FirstOrDefault();
        String? refreshToken = httpContext.Request.Headers["RefreshToken"].FirstOrDefault();

        IAuthenticationService? authService = httpContext.RequestServices.GetService<IAuthenticationService>();
        IJwtService? jwtService = httpContext.RequestServices.GetService<IJwtService>();

        if(String.IsNullOrEmpty(accessToken) || String.IsNullOrEmpty(refreshToken) || authService is null || jwtService is null)
        {
            SetUnauthorized(context);
            return;
        }
        ValidateAccessTokenDTO dto = new(){AccessToken = accessToken, RefreshToken = refreshToken};
        ApiResponse response = await authService.ValidateToken(dto, new CancellationToken());

        if(!response.Success)
        {
            SetUnauthorized(context);
            return;
        }
        ValidateTokenResponseDTO? validateTokenResponse = (ValidateTokenResponseDTO)response.Data!;
        if(validateTokenResponse.IsExpired ?? false)
        {
            RefreshTokenDTO refreshTokenDTO = new(){
                RefreshToken = refreshToken,
                RememberMe = validateTokenResponse.IsRememberMe
            };
            response = await authService.RefreshTokenAsync(refreshTokenDTO, new CancellationToken());
            if(!response.Success)
            {
                SetUnauthorized(context);
                return;
            }
            LoginResponseDTO loginResponseDTO = (LoginResponseDTO)response.Data!;
            DateTime expirationTime = loginResponseDTO.RememberMe ? DateTime.UtcNow.AddDays(30) : DateTime.UtcNow.AddDays(7);
            httpContext.Response.Cookies.Append("AccessToken", loginResponseDTO.AccessToken, new CookieOptions {
                HttpOnly = false,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = expirationTime
            });

            httpContext.Response.Cookies.Append("RefreshToken", loginResponseDTO.RefreshToken, new CookieOptions {
                HttpOnly = false,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = expirationTime
            });
        }
    }

    private static void SetUnauthorized(AuthorizationFilterContext context)
    {
        HttpContext httpContext = context.HttpContext;
        httpContext.Response.Cookies.Delete("AccessToken");
        httpContext.Response.Cookies.Delete("RefreshToken");

        ApiResponse apiResponse = new()
        {
            Success = false,
            StatusCode = StatusCodes.Status401Unauthorized,
            Message = "Token authentication failed",
            Errors = new { Reason = "Authentication failed or token invalid/expired" }
        };
        context.Result = new ObjectResult(apiResponse)
        {
            StatusCode = apiResponse.StatusCode
        };
    }
}

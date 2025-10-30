using System.Net;
using CMS.Common.Models;
using CMS.Service.DTOs.Authentication;
using CMS.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CMS.API.Controllers;

public class AuthenticationController(IAuthenticationService authenticationService, IJwtService jwtService) : BaseController
{
    #region Register
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegistrationDTO dto, CancellationToken cancellationToken)
    {
        ApiResponse response = await authenticationService.RegisterAsync(dto, cancellationToken);
        return ResponseHandler(response);
    }        
    #endregion

    #region Login
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDTO dto, CancellationToken cancellationToken)
    {
        ApiResponse response = await authenticationService.LoginAsync(dto, cancellationToken);
        if (response.StatusCode == 200)
        {
            LoginResponseDTO loginResponseDTO = (LoginResponseDTO)response.Data!; 
            DateTime expirationTime = loginResponseDTO.RememberMe ? DateTime.UtcNow.AddDays(30) : DateTime.UtcNow.AddDays(7);
            SetCookie("AccessToken", loginResponseDTO.AccessToken, expirationTime);
            SetCookie("RefreshToken", loginResponseDTO.RefreshToken, expirationTime);
        }
        return ResponseHandler(response);
    }        
    #endregion

    #region RefreshToken
    [HttpGet("refresh-token")]
    public async Task<IActionResult> RefreshToken(CancellationToken cancellationToken)
    {
        RefreshTokenDTO refreshTokenDTO = new(){
            RefreshToken = Request.Headers["RefreshToken"].FirstOrDefault(),
            RememberMe = Convert.ToBoolean(jwtService.GetClaimValue(Request.Headers["RefreshToken"].FirstOrDefault()!, "RememberMe"))
        };
        
        ApiResponse response = await authenticationService.RefreshTokenAsync(refreshTokenDTO, cancellationToken);
        if (response.StatusCode == 200)
        {
            LoginResponseDTO loginResponseDTO = (LoginResponseDTO)response.Data!; 
            DateTime expirationTime = loginResponseDTO.RememberMe ? DateTime.UtcNow.AddDays(30) : DateTime.UtcNow.AddDays(7);
            SetCookie("AccessToken", loginResponseDTO.AccessToken, expirationTime);
            SetCookie("RefreshToken", loginResponseDTO.RefreshToken, expirationTime);
        }
        return ResponseHandler(response);
    }        
    #endregion

    #region ValidateToken
    [HttpGet("validate-token")]
    public async Task<IActionResult> ValidateToken(CancellationToken cancellationToken)
    {
        ValidateAccessTokenDTO dto = new(){ AccessToken = Request.Headers["AccessToken"].FirstOrDefault(), RefreshToken = Request.Headers["RefreshToken"].FirstOrDefault() };
        ApiResponse response = await authenticationService.ValidateToken(dto, cancellationToken);
        if (response.StatusCode == (int)HttpStatusCode.Unauthorized)
        {
            RemoveCookie("AccessToken");
            RemoveCookie("RefreshToken");
        }
        return ResponseHandler(response);
    }        
    #endregion

    #region Logout
    [HttpGet("logout")]
    public IActionResult Logout()
    {
        RemoveCookie("AccessToken");
        RemoveCookie("RefreshToken");
        return Ok();
    }        
    #endregion

    private void SetCookie(string name, string value, DateTime expiryTime)
    {
        Response.Cookies.Append(name, value, new CookieOptions
        {
            HttpOnly = false,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = expiryTime
        });
    }

    private void RemoveCookie(string name)
    {
        Response.Cookies.Delete(name, new CookieOptions
        {
            Path = "/",
            Secure = true,
            SameSite = SameSiteMode.Strict
        });
    }

}

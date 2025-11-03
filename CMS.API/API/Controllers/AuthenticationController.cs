using System.Net;
using CMS.Common.Models;
using CMS.Service.DTOs.Authentication;
using CMS.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CMS.API.Controllers;

public class AuthenticationController(IAuthenticationService authenticationService, IJwtService jwtService, ICookieService cookieService) : BaseController
{
    #region Register
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegistrationDTO dto, CancellationToken cancellationToken)
    {
        await authenticationService.RegisterAsync(dto, cancellationToken);
        return ResponseHandler(new ApiResponse { Message = "User registered successfully", Success = true, StatusCode = (int)HttpStatusCode.OK });
    }        
    #endregion

    #region Login
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDTO dto, CancellationToken cancellationToken)
    {
        LoginResponseDTO loginResponseDTO = await authenticationService.LoginAsync(dto, cancellationToken);
        return ResponseHandler(new ApiResponse { Message = "Login successfully", Success = true, StatusCode = (int)HttpStatusCode.OK, Data = loginResponseDTO });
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
        LoginResponseDTO loginResponseDTO = await authenticationService.RefreshTokenAsync(refreshTokenDTO, cancellationToken);
        return ResponseHandler(new ApiResponse
            { Message = "Refresh token successfull", Success = true, StatusCode = (int)HttpStatusCode.OK, Data = loginResponseDTO }
        );
    }        
    #endregion

    #region ValidateToken
    [HttpGet("validate-token")]
    public async Task<IActionResult> ValidateToken(CancellationToken cancellationToken)
    {
        ValidateAccessTokenDTO dto = new(){ AccessToken = Request.Headers["AccessToken"].FirstOrDefault(), RefreshToken = Request.Headers["RefreshToken"].FirstOrDefault() };
        ApiResponse response = await authenticationService.ValidateToken(dto, cancellationToken);
        if (response.StatusCode == (int)HttpStatusCode.Unauthorized) cookieService.ClearAuthCookies();
        return ResponseHandler(response);
    }        
    #endregion

    #region Logout
    [HttpGet("logout")]
    public IActionResult Logout()
    {
        cookieService.ClearAuthCookies();
        return Ok();
    }        
    #endregion
}

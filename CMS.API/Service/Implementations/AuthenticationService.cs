using System.Linq.Expressions;
using System.Net;
using CMS.Common.Models;
using CMS.Repository.Criteria;
using CMS.Repository.Entities;
using CMS.Repository.Interfaces;
using CMS.Service.DTOs.Authentication;
using CMS.Service.Interfaces;
using Microsoft.AspNetCore.Http;
using Service.Common.Mappings;

namespace CMS.Service.Implementations;

public class AuthenticationService(IAuthenticationRepository repository, IJwtService jwtService, IHttpContextAccessor httpaccessor) : GenericService<User, RegistrationDTO>(repository), IAuthenticationService
{
    #region RegisterAsync
    public async Task<ApiResponse> RegisterAsync(RegistrationDTO dto, CancellationToken cancellationToken)
    {
        IEnumerable<User> users = await GetAllAsync(new Filters<User>()
        {
            Filter = x => x.Email.ToLower().Equals(dto.Email.ToLower()) && x.Phone!.Equals(dto.Phone)
        }, cancellationToken);
        if (users.Any())
        {
            return new ApiResponse { Message = "User with this credentials already exists", Success = false, StatusCode = (int)HttpStatusCode.BadRequest };
        }
        string hashPassword = BCrypt.Net.BCrypt.HashPassword(dto.Password);
        dto.Email = dto.Email.ToLower();
        User user = MapperlyMapper.Map<RegistrationDTO, User>(dto);
        user.PasswordHash = hashPassword;
        await AddAsync(user, false, cancellationToken);
        return new ApiResponse { Message = "User registered successfully", Success = true, StatusCode = (int)HttpStatusCode.OK };
    }        
    #endregion

    #region LoginAsync
    public async Task<ApiResponse> LoginAsync(LoginDTO dto, CancellationToken cancellationToken)
    {
        // string email = dto.Email.ToLower();
        User? user = await GetFirstOrDefaultAsync(
            new Filters<User>() { 
                Filter = x => x.Email.ToLower().Equals(dto.Email.ToLower()),
                IncludeExpressions = [ x => x.Restaurant! ]
            }
            , cancellationToken
        );

        if (user is null)
            return new ApiResponse { Message = "User with this email does'nt exists", Success = false, StatusCode = (int)HttpStatusCode.BadRequest };

        if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            return new ApiResponse { Message = "Invalid password", Success = false, StatusCode = (int)HttpStatusCode.BadRequest };

        string accessToken = jwtService.GenerateJwtToken(user.Name, user.Id.ToString(), dto.RememberMe);
        string refreshToken = jwtService.GenerateRefreshTokenJwt(user.Name, user.Id.ToString(), dto.RememberMe);
        string logoUrl = $"{httpaccessor.HttpContext?.Request.Scheme}://{httpaccessor.HttpContext?.Request.Host}/CafeImages/{user.Restaurant?.LogoURL}";
        return new ApiResponse
        {
            Message = "Login successfully",
            Success = true,
            StatusCode = (int)HttpStatusCode.OK,
            Data = new LoginResponseDTO { 
                AccessToken = accessToken, RefreshToken = refreshToken, RememberMe = true, 
                ResturantId = user.RestaurantId, ResturantName = user.Restaurant!.Name, ResturantLogo = logoUrl  
            }
        };
    }        
    #endregion

    #region RefreshTokenAsync
    public async Task<ApiResponse> RefreshTokenAsync(RefreshTokenDTO dto, CancellationToken cancellationToken)
    {
        if (String.IsNullOrEmpty(dto.RefreshToken))
            return new ApiResponse { Message = "Refresh token is empty", Success = false, StatusCode = (int)HttpStatusCode.BadRequest };

        if (jwtService.IsRefreshTokenValid(dto.RefreshToken))
        {
            int userId = Int32.Parse(jwtService.GetClaimValue(dto.RefreshToken, "UserID"));
            User? user = await GetFirstOrDefaultAsync(
                new Filters<User>() { 
                    Filter = x => x.Id == userId,
                    IncludeExpressions = [ x => x.Restaurant! ]
                }
                , cancellationToken
            );
            if (user is not null)
            {
                string accessToken = jwtService.GenerateJwtToken(user.Name, user.Id.ToString(), dto.RememberMe);
                string refreshToken = jwtService.GenerateRefreshTokenJwt(user.Name, user.Id.ToString(), dto.RememberMe);
                string logoUrl = $"{httpaccessor.HttpContext?.Request.Scheme}://{httpaccessor.HttpContext?.Request.Host}/CafeImages/{user.Restaurant?.LogoURL}";
                return new ApiResponse
                {
                    Message = "Refresh token successfull",
                    Success = true,
                    StatusCode = (int)HttpStatusCode.OK,
                    Data = new LoginResponseDTO { 
                        AccessToken = accessToken, RefreshToken = refreshToken, RememberMe = true,
                        ResturantId = user.RestaurantId, ResturantName = user.Restaurant!.Name, ResturantLogo = logoUrl  
                    }
                };
            }
            return new ApiResponse { Message = "No user found", Success = false, StatusCode = (int)HttpStatusCode.Unauthorized };
        }
        return new ApiResponse { Message = "Invalid refresh token", Success = false, StatusCode = (int)HttpStatusCode.Unauthorized };
    }        
    #endregion

    #region ValidateToken
    public async Task<ApiResponse> ValidateToken(ValidateAccessTokenDTO dto, CancellationToken cancellationToken)
    {
        string rememberMeValue = dto.RefreshToken != null ? jwtService.GetClaimValue(dto.RefreshToken!, "RememberMe") : "";
        bool isRememberMe = bool.TryParse(rememberMeValue, out bool parsed) && parsed;
        (bool? isValid, bool? isExpired, _) = jwtService.ValidateToken(dto.AccessToken!);
        if ((bool)!isValid! && isExpired == null)
        {
            return new ApiResponse { Message = "Access token is invalid", Success = false, StatusCode = (int)HttpStatusCode.Unauthorized };
        }
        int userId = Int32.Parse(jwtService.GetClaimValue(dto.RefreshToken!, "UserID"));
        User? user = await GetFirstOrDefaultAsync(
            new Filters<User>() { 
                Filter = x => x.Id == userId,
                IncludeExpressions = [ x => x.Restaurant! ]
            }
            , cancellationToken
        );
        string logoUrl = $"{httpaccessor.HttpContext?.Request.Scheme}://{httpaccessor.HttpContext?.Request.Host}/CafeImages/{user?.Restaurant?.LogoURL}";

        return new ApiResponse { Message = "Access token is valid", Success = true, StatusCode = (int)HttpStatusCode.OK, 
            Data = new ValidateTokenResponseDTO(){ 
                IsValid = isValid, IsExpired = isExpired, IsRememberMe = isRememberMe,
                ResturantId = user.RestaurantId, ResturantName = user.Restaurant!.Name, ResturantLogo = logoUrl  
            }};
    }        
    #endregion
}

using System.Data;
using System.Net;
using CMS.Common.Models;
using CMS.Repository.Criteria;
using CMS.Repository.Entities;
using CMS.Repository.Interfaces;
using CMS.Service.DTOs.Authentication;
using CMS.Service.Interfaces;
using Microsoft.AspNetCore.Http;
using Service.Common.Mappings;
using static CMS.Common.Constants.Constant;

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
            throw new DuplicateNameException(ErrorMessages.RegisteratExistingUser);
        }
        string hashPassword = BCrypt.Net.BCrypt.HashPassword(dto.Password);
        dto.Email = dto.Email.ToLower();
        User user = MapperlyMapper.Map<RegistrationDTO, User>(dto);
        user.PasswordHash = hashPassword;
        user.RoleId = 1;
        user.RestaurantId = 1;
        await AddAsync(user, false, cancellationToken);
        return new ApiResponse { Message = "User registered successfully", Success = true, StatusCode = (int)HttpStatusCode.OK };
    }        
    #endregion

    #region LoginAsync
    public async Task<ApiResponse> LoginAsync(LoginDTO dto, CancellationToken cancellationToken)
    {
        User? user = await GetFirstOrDefaultAsync(
            new Filters<User>() { 
                Filter = x => x.Email.ToLower().Equals(dto.Email.ToLower()),
                IncludeExpressions = [ x => x.Restaurant! ]
            }
            , cancellationToken
        ) ?? throw new NullReferenceException(ErrorMessages.UserDoesntExists);

        if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid password");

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
            throw new NullReferenceException(ErrorMessages.RefreshTokenIsEmpty);

        if (jwtService.IsRefreshTokenValid(dto.RefreshToken))
        {
            int userId = Int32.Parse(jwtService.GetClaimValue(dto.RefreshToken, "UserID"));
            User user = await GetFirstOrDefaultAsync(
                new Filters<User>() { 
                    Filter = x => x.Id == userId,
                    IncludeExpressions = [ x => x.Restaurant! ]
                }
                , cancellationToken
            ) ?? throw new UnauthorizedAccessException(ErrorMessages.UserNotFound);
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
        throw new UnauthorizedAccessException(ErrorMessages.InValidRefreshToken);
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
            throw new UnauthorizedAccessException(ErrorMessages.InValidAccessToken);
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
                ResturantId = user?.RestaurantId, ResturantName = user?.Restaurant!.Name, ResturantLogo = logoUrl  
            }};
    }        
    #endregion
}

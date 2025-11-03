using CMS.Common.Models;
using CMS.Repository.Entities;
using CMS.Service.DTOs.Authentication;

namespace CMS.Service.Interfaces;

public interface IAuthenticationService: IGenericService<User, RegistrationDTO>
{
    Task RegisterAsync(RegistrationDTO dto, CancellationToken cancellationToken);
    Task<LoginResponseDTO> LoginAsync(LoginDTO dto, CancellationToken cancellationToken);
    Task<LoginResponseDTO> RefreshTokenAsync(RefreshTokenDTO dto, CancellationToken cancellationToken);
    Task<ApiResponse> ValidateToken(ValidateAccessTokenDTO dto, CancellationToken cancellationToken);
}

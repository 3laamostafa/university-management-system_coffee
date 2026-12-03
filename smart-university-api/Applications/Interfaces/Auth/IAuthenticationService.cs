using Applications.DTOs.Auth;
using Applications.Shared;

namespace Applications.Interfaces.Auth;

public interface IAuthenticationService
{
    Task<OperationResult<LoginResponse>> LoginAsync(LoginRequest request);
    Task<OperationResult<LoginResponse>> RefreshTokenAsync(RefreshTokenRequest request);
    Task<OperationResult> LogoutAsync(string refreshToken);
}

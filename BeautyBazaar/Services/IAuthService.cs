using BeautyBazaar.DTO.User;

namespace BeautyBazaar.Services;

public interface IAuthService
{
    Task<UserResponseDto> RegisterAsync(RegisterDto dto, int? createdBy = null);
    Task<AuthResponseDto> LoginAsync(LoginDto dto);
    Task<AuthResponseDto> RefreshTokenAsync(string refreshToken);
}

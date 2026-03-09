using Home_Work_3_ASPNET.DTO.Auth_DTOs;

namespace Home_Work_3_ASPNET.Services.Interfaces;

public interface IUserService
{
    Task<AuthReadDto> RegisterAsync(RegisterRequestDto dto);

    Task<AuthReadDto> LoginAsync(LoginRequestDto dto);

    Task<UserProfileDto?> GetProfileAsync(string userId);

    Task<UserProfileDto?> UpdateProfileAsync(string userId, UpdateUserDto dto);

    Task<bool> ChangePasswordAsync(string userId, ChangePasswordDto dto);
}

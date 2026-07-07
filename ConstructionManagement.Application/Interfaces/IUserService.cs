using ConstructionManagement.Application.DTOs;

namespace ConstructionManagement.Application.Interfaces;

/// <summary>
/// User service interface
/// </summary>
public interface IUserService
{
    Task<LoginResponseDto> LoginAsync(LoginDto loginDto);
    Task<LoginResponseDto> RegisterAsync(CreateUserDto createUserDto);
    Task<UserResponseDto> GetByIdAsync(int id);
    Task<IEnumerable<UserResponseDto>> GetAllAsync();
    Task<UserResponseDto> UpdateAsync(int id, UpdateUserDto updateUserDto);
    Task<bool> DeleteAsync(int id);
    Task ChangePasswordAsync(int userId, ChangePasswordDto changePasswordDto);
    Task ResetPasswordAsync(ResetPasswordDto resetPasswordDto);
}

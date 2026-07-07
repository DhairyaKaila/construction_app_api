using BCrypt.Net;
using ConstructionManagement.Application.DTOs;
using ConstructionManagement.Application.Interfaces;
using ConstructionManagement.Domain.Entities;
using ConstructionManagement.Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ConstructionManagement.Application.Services;

/// <summary>
/// User service implementation
/// </summary>
public class UserService : IUserService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IConfiguration _configuration;

    public UserService(IUnitOfWork unitOfWork, IConfiguration configuration)
    {
        _unitOfWork = unitOfWork;
        _configuration = configuration;
    }

    public async Task<LoginResponseDto> LoginAsync(LoginDto loginDto)
    {
        var user = await _unitOfWork.Users.FindAsync(u => u.Username == loginDto.Username && u.IsActive);
        var userEntity = user.FirstOrDefault();

        if (userEntity == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, userEntity.PasswordHash))
        {
            throw new UnauthorizedAccessException("Invalid username or password");
        }

        var token = GenerateJwtToken(userEntity);
        var userDto = MapToDto(userEntity);

        return new LoginResponseDto
        {
            Token = token,
            User = userDto
        };
    }

    public async Task<LoginResponseDto> RegisterAsync(CreateUserDto createUserDto)
    {
        // Check if username already exists
        if (await _unitOfWork.Users.ExistsAsync(u => u.Username == createUserDto.Username))
        {
            throw new InvalidOperationException("Username already exists");
        }

        // Check if email already exists
        if (await _unitOfWork.Users.ExistsAsync(u => u.Email == createUserDto.Email))
        {
            throw new InvalidOperationException("Email already exists");
        }

        // Check if mobile already exists
        if (await _unitOfWork.Users.ExistsAsync(u => u.Mobile == createUserDto.Mobile))
        {
            throw new InvalidOperationException("Mobile number already exists");
        }

        var user = new User
        {
            Username = createUserDto.Username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(createUserDto.Password),
            FullName = createUserDto.FullName,
            Email = createUserDto.Email,
            Mobile = createUserDto.Mobile,
            Role = createUserDto.Role,
            IsActive = true,
            CreatedDate = DateTime.UtcNow
        };

        await _unitOfWork.Users.AddAsync(user);
        
        var token = GenerateJwtToken(user);
        var userDto = MapToDto(user);

        return new LoginResponseDto
        {
            Token = token,
            User = userDto
        };
    }

    public async Task<UserResponseDto> GetByIdAsync(int id)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(id);
        if (user == null)
        {
            throw new KeyNotFoundException($"User with ID {id} not found");
        }
        return MapToDto(user);
    }

    public async Task<IEnumerable<UserResponseDto>> GetAllAsync()
    {
        var users = await _unitOfWork.Users.GetAllAsync();
        return users.Select(MapToDto);
    }

    public async Task<UserResponseDto> UpdateAsync(int id, UpdateUserDto updateUserDto)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(id);
        if (user == null)
        {
            throw new KeyNotFoundException($"User with ID {id} not found");
        }

        // Check if email is being changed and if it already exists
        if (user.Email != updateUserDto.Email && await _unitOfWork.Users.ExistsAsync(u => u.Email == updateUserDto.Email))
        {
            throw new InvalidOperationException("Email already exists");
        }

        // Check if mobile is being changed and if it already exists
        if (user.Mobile != updateUserDto.Mobile && await _unitOfWork.Users.ExistsAsync(u => u.Mobile == updateUserDto.Mobile))
        {
            throw new InvalidOperationException("Mobile number already exists");
        }

        user.FullName = updateUserDto.FullName;
        user.Email = updateUserDto.Email;
        user.Mobile = updateUserDto.Mobile;
        user.Role = updateUserDto.Role;
        user.IsActive = updateUserDto.IsActive;
        user.ModifiedDate = DateTime.UtcNow;

        await _unitOfWork.Users.UpdateAsync(user);
        return MapToDto(user);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(id);
        if (user == null)
        {
            throw new KeyNotFoundException($"User with ID {id} not found");
        }

        await _unitOfWork.Users.DeleteAsync(user);
        return true;
    }

    public async Task ChangePasswordAsync(int userId, ChangePasswordDto changePasswordDto)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        if (user == null)
        {
            throw new KeyNotFoundException($"User with ID {userId} not found");
        }

        if (!BCrypt.Net.BCrypt.Verify(changePasswordDto.CurrentPassword, user.PasswordHash))
        {
            throw new UnauthorizedAccessException("Current password is incorrect");
        }

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(changePasswordDto.NewPassword);
        user.ModifiedDate = DateTime.UtcNow;

        await _unitOfWork.Users.UpdateAsync(user);
    }

    public async Task ResetPasswordAsync(ResetPasswordDto resetPasswordDto)
    {
        var user = (await _unitOfWork.Users.FindAsync(u => u.Email == resetPasswordDto.Email)).FirstOrDefault();
        if (user == null)
        {
            throw new KeyNotFoundException($"User with email {resetPasswordDto.Email} not found");
        }

        // Generate a temporary password
        var tempPassword = GenerateRandomPassword();
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(tempPassword);
        user.ModifiedDate = DateTime.UtcNow;

        await _unitOfWork.Users.UpdateAsync(user);

        // In a real application, you would send an email with the temporary password
        // For now, we'll just return it (this is not secure for production)
        throw new NotImplementedException("Password reset email functionality needs to be implemented");
    }

    private string GenerateJwtToken(User user)
    {
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.UserID.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddHours(double.Parse(_configuration["Jwt:ExpiryInHours"]!)),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private string GenerateRandomPassword()
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*";
        var random = new Random();
        return new string(Enumerable.Repeat(chars, 12).Select(s => s[random.Next(s.Length)]).ToArray());
    }

    private UserResponseDto MapToDto(User user)
    {
        return new UserResponseDto
        {
            UserID = user.UserID,
            Username = user.Username,
            FullName = user.FullName,
            Email = user.Email,
            Mobile = user.Mobile,
            Role = user.Role.ToString(),
            IsActive = user.IsActive,
            CreatedDate = user.CreatedDate,
            ModifiedDate = user.ModifiedDate
        };
    }
}

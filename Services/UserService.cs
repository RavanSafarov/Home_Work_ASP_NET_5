using Home_Work_3_ASPNET.DTO.Auth_DTOs;
using Home_Work_3_ASPNET.Models;
using Home_Work_3_ASPNET.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Home_Work_3_ASPNET.Services;

public class UserService : IUserService
{
    private readonly UserManager<User> _userManager;
    private readonly IConfiguration _configuration;
    public UserService(UserManager<User> userManager, IConfiguration configuration)
    {
        _userManager = userManager;
        _configuration = configuration;
    }
    public async Task<AuthReadDto> RegisterAsync(RegisterRequestDto dto)
    {
        if (dto.Password != dto.ConfirmedPassword)
        {
            throw new InvalidOperationException("Passwords do not match");
        }

        var existingUser = await _userManager.FindByEmailAsync(dto.Email);

        if (existingUser != null)
        {
            throw new InvalidOperationException("User already exists");
        }
           

        var user = new User
        {
            UserName = dto.Email,
            Email = dto.Email,
            Name = dto.Name,
            CreatedAt = DateTimeOffset.UtcNow
        };

        var result = await _userManager.CreateAsync(user, dto.Password);

        if (!result.Succeeded)
        {
            var errors = string.Join(",", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException(errors);
        }

        return await GenerateTokenAsync(user);
    }

    public async Task<AuthReadDto> LoginAsync(LoginRequestDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);

        if (user == null)
        {
            throw new UnauthorizedAccessException("Invalid email or password");
        }
            

        var validPassword = await _userManager.CheckPasswordAsync(user, dto.Password);

        if (!validPassword)
        {
            throw new UnauthorizedAccessException("Invalid email or password");
        }
            

        return await GenerateTokenAsync(user);
    }

    public async Task<UserProfileDto?> GetProfileAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user == null)
        {
            return null;
        }
            

        return new UserProfileDto
        {
            Name = user.Name,
            Email = user.Email!,
            Address = user.Address,
            PhoneNumber = user.PhoneNumber
        };
    }

    public async Task<UserProfileDto?> UpdateProfileAsync(string userId, UpdateUserDto dto)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user == null)
        {
            return null;
        }
           

        user.Name = dto.Name ?? user.Name;
        user.Address = dto.Address ?? user.Address;
        user.PhoneNumber = dto.PhoneNumber ?? user.PhoneNumber;

        user.UpdatedAt = DateTimeOffset.UtcNow;

        await _userManager.UpdateAsync(user);

        return new UserProfileDto
        {
            Name = user.Name,
            Email = user.Email!,
            Address = user.Address,
            PhoneNumber = user.PhoneNumber
        };
    }

    public async Task<bool> ChangePasswordAsync(string userId, ChangePasswordDto dto)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user == null)
            return false;

        var result = await _userManager.ChangePasswordAsync(user, dto.OldPassword, dto.NewPassword);

        return result.Succeeded;
    }

    private async Task<AuthReadDto> GenerateTokenAsync(User user)
    {
        var jwtSettings = _configuration.GetSection("JWTSettings");

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]!)
        );

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256
        );

        var roles = await _userManager.GetRolesAsync(user);

        var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, user.Id),
        new Claim(ClaimTypes.Email, user.Email!),
        new Claim(ClaimTypes.Name, user.Name)
    };

        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var expires = DateTime.UtcNow.AddMinutes(
            int.Parse(jwtSettings["ExpirationInMinutes"]!)
        );

        var token = new JwtSecurityToken(
            jwtSettings["Issuer"],
            jwtSettings["Audience"],
            claims,
            expires: expires,
            signingCredentials: credentials
        );

        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

        return new AuthReadDto
        {
            Email = user.Email!,
            AccessToken = tokenString,
            ExpiredAt = expires,
            Roles = roles
        };
    }
}

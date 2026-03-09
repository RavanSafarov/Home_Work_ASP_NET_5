using Home_Work_3_ASPNET.Common;
using Home_Work_3_ASPNET.DTO.Auth_DTOs;
using Home_Work_3_ASPNET.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Home_Work_3_ASPNET.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost("register")]
    public async Task<ActionResult<ApiResponse<AuthReadDto>>> Register([FromBody] RegisterRequestDto dto)
    {
        var result = await _userService.RegisterAsync(dto);
        return Ok(ApiResponse<AuthReadDto>.SuccessResponse(result, "User registered successfully"));
    }

    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<AuthReadDto>>> Login([FromBody] LoginRequestDto dto)
    {
        var result = await _userService.LoginAsync(dto);
        return Ok(ApiResponse<AuthReadDto>.SuccessResponse(result, "Login successful"));
    }

    [Authorize]
    [HttpGet("profile")]
    public async Task<ActionResult<ApiResponse<UserProfileDto>>> GetProfile()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null) return Unauthorized(ApiResponse<UserProfileDto>.ErrorResponse("Invalid token"));

        var profile = await _userService.GetProfileAsync(userId);
        if (profile == null) return NotFound(ApiResponse<UserProfileDto>.ErrorResponse("User not found"));

        return Ok(ApiResponse<UserProfileDto>.SuccessResponse(profile, "Profile retrieved successfully"));
    }

    [Authorize]
    [HttpPut("profile")]
    public async Task<ActionResult<ApiResponse<UserProfileDto>>> UpdateProfile([FromBody] UpdateUserDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null) return Unauthorized(ApiResponse<UserProfileDto>.ErrorResponse("Invalid token"));

        var updated = await _userService.UpdateProfileAsync(userId, dto);
        if (updated == null) return NotFound(ApiResponse<UserProfileDto>.ErrorResponse("User not found"));

        return Ok(ApiResponse<UserProfileDto>.SuccessResponse(updated, "Profile updated successfully"));
    }

    [Authorize]
    [HttpPost("change-password")]
    public async Task<ActionResult<ApiResponse<string>>> ChangePassword([FromBody] ChangePasswordDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null) return Unauthorized(ApiResponse<string>.ErrorResponse("Invalid token"));

        var result = await _userService.ChangePasswordAsync(userId, dto);
        if (!result) return BadRequest(ApiResponse<string>.ErrorResponse("Password change failed"));

        return Ok(ApiResponse<string>.SuccessResponse("Password changed successfully", "Success"));
    }
}
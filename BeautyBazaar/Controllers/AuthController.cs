using BeautyBazaar.DTO.User;
using BeautyBazaar.Services;
using Microsoft.AspNetCore.Mvc;

namespace BeautyBazaar.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;

    public AuthController(IAuthService auth)
    {
        _auth = auth;
    }

    // --------------- REGISTER ---------------
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        try
        {
            var response = await _auth.RegisterAsync(dto);
            return Ok(new
            {
                message = "User registered successfully",
                user = response
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // --------------- LOGIN ---------------
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var response = await _auth.LoginAsync(dto);

        if (response == null)
            return Unauthorized(new { error = "Invalid email or password" });

        return Ok(response);
    }

    // --------------- REFRESH TOKEN ---------------
    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest dto)
    {
        var response = await _auth.RefreshTokenAsync(dto.RefreshToken);

        if (response == null)
            return Unauthorized(new { error = "Invalid or expired refresh token" });

        return Ok(response);
    }

}

// DTO used for refresh token
public class RefreshTokenRequest
{
    public string RefreshToken { get; set; }
}
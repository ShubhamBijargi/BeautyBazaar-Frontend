using AutoMapper;
using BeautyBazaar.Data;
using BeautyBazaar.DTO.User;
using BeautyBazaar.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace BeautyBazaar.Services;

public class AuthService : IAuthService
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _config;
    private readonly IMapper _mapper;
    private readonly ILogger _logger;

    private readonly string _jwtKey;
    private readonly string _issuer;
    private readonly string _audience;
    private readonly int _accessMinutes;
    private readonly int _refreshDays;

    public AuthService(ApplicationDbContext context, IConfiguration config, IMapper mapper, ILogger<AuthService> logger)
    {
        _context = context;
        _config = config;
        _mapper = mapper;
        _logger = logger;

        var jwt = _config.GetSection("JwtSettings");
        _jwtKey = jwt["Key"] ?? throw new Exception("JWT Key missing");
        _issuer = jwt["Issuer"];
        _audience = jwt["Audience"];
        _accessMinutes = jwt.GetValue<int>("AccessTokenMinutes");
        _refreshDays = jwt.GetValue<int>("RefreshTokenDays");
    }

    // ------------------ REGISTER ------------------
    public async Task<UserResponseDto> RegisterAsync(RegisterDto dto, int? createdBy = null)
    {
        _logger.LogInformation("Register attempt for: {Email}", dto.Email);

        if (await _context.Users.AnyAsync(x => x.Email == dto.Email))
            throw new InvalidOperationException("Email already registered.");

        var user = _mapper.Map<User>(dto);

        CreatePasswordHash(dto.Password, out var hash, out var salt);
        user.PasswordHash = hash;
        user.PasswordSalt = salt;
        user.CreatedBy = createdBy ?? 0;

        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        return _mapper.Map<UserResponseDto>(user);
    }

    // ------------------ LOGIN ------------------
    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        _logger.LogInformation("Login attempt: {Email}", dto.Email);

        var user = await _context.Users
            .FirstOrDefaultAsync(x => x.Email == dto.Email && x.IsActive);

        if (user == null)
            return null;

        if (!VerifyPasswordHash(dto.Password, user.PasswordHash, user.PasswordSalt))
            return null;

        return await IssueTokensAsync(user);
    }

    // ------------------ REFRESH TOKEN ------------------
    public async Task<AuthResponseDto> RefreshTokenAsync(string refreshToken)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.RefreshToken == refreshToken);

        if (user == null || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
            return null;

        return await IssueTokensAsync(user);
    }

    // ------------------ TOKEN GENERATOR ------------------
    private async Task<AuthResponseDto> IssueTokensAsync(User user)
    {
        var accessToken = CreateAccessToken(user);
        var refreshToken = CreateRefreshToken();

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(_refreshDays);

        _context.Users.Update(user);
        await _context.SaveChangesAsync();

        return new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            User = _mapper.Map<UserResponseDto>(user)
        };
    }

    private string CreateAccessToken(User user)
    {
        var key = Encoding.UTF8.GetBytes(_jwtKey);
        var creds = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
    {
        new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
        new Claim(ClaimTypes.Email, user.Email),
        new Claim(ClaimTypes.Name, user.FullName),
        new Claim(ClaimTypes.Role, user.Role)
    };

        var token = new JwtSecurityToken(
            issuer: _issuer,
            audience: _audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_accessMinutes),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private string CreateRefreshToken()
    {
        var bytes = RandomNumberGenerator.GetBytes(64);
        return Convert.ToBase64String(bytes);
    }

    // ------------------ PASSWORD HELPERS ------------------
    private void CreatePasswordHash(string password, out byte[] hash, out byte[] salt)
    {
        using var hmac = new HMACSHA512();
        salt = hmac.Key;
        hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
    }

    private bool VerifyPasswordHash(string password, byte[] hash, byte[] salt)
    {
        using var hmac = new HMACSHA512(salt);
        var computed = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
        return computed.SequenceEqual(hash);
    }

}
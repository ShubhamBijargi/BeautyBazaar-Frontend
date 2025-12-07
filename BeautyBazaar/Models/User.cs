using System.ComponentModel.DataAnnotations;

namespace BeautyBazaar.Models;

public class User
{
    public int Id { get; set; }
    [Required]
    public string FullName { get; set; }
    [Required,EmailAddress]
    public string Email { get; set; }
    [Required]
    public byte[] PasswordHash { get; set; }
    [Required]
    public byte[] PasswordSalt { get; set; }
    public string Role { get; set; } = "User";
    public int? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int? UpdatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiryTime { get; set; }

    public bool IsActive { get; set; } = true;
}

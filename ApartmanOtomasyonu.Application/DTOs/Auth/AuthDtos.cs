using System.ComponentModel.DataAnnotations;
using ApartmanOtomasyonu.Domain.Enums;

namespace ApartmanOtomasyonu.Application.DTOs.Auth
{
    public class LoginDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }

    public class RegisterDto
    {
        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string? Phone { get; set; }
        
        [Required]
        public string Password { get; set; } = string.Empty;

        public Role Role { get; set; } // Using Domain Enum directly
    }

    public class AuthResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public long Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}

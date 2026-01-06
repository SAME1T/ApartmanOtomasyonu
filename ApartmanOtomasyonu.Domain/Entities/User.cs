using System;
using ApartmanOtomasyonu.Domain.Common;
using ApartmanOtomasyonu.Domain.Enums;

namespace ApartmanOtomasyonu.Domain.Entities
{
    public class User : BaseEntity
    {
        // Id, CreatedAt, UpdatedAt inherited from BaseEntity

        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string PasswordHash { get; set; } = string.Empty;
        public Role Role { get; set; }
        public bool IsApproved { get; set; } = false; // Admin onayı gerekli
    }

    public class PasswordResetToken : BaseEntity
    {
        public long UserId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty; // 6 haneli kod
        public DateTime ExpiresAt { get; set; }
        public bool IsUsed { get; set; } = false;
    }
}


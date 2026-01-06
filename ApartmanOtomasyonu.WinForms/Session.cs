using ApartmanOtomasyonu.Application.DTOs.Auth;

namespace ApartmanOtomasyonu.WinForms
{
    public static class Session
    {
        public static string Token { get; set; } = string.Empty;
        public static long UserId { get; set; }
        public static string FullName { get; set; } = string.Empty;
        public static string Email { get; set; } = string.Empty;
        public static string Role { get; set; } = string.Empty;

        public static void Clear()
        {
            Token = string.Empty;
            UserId = 0;
            FullName = string.Empty;
            Email = string.Empty;
            Role = string.Empty;
        }

        public static bool IsLoggedIn => !string.IsNullOrEmpty(Token);
    }
}

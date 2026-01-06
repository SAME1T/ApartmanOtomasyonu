using Microsoft.AspNetCore.Mvc;
using ApartmanOtomasyonu.Application.Interfaces;
using ApartmanOtomasyonu.Application.DTOs.Auth;
using ApartmanOtomasyonu.Domain.Entities;
using ApartmanOtomasyonu.Infrastructure.Services;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using System;
using System.Linq;

namespace ApartmanOtomasyonu.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IUserService _userService;
        private readonly IRepository<User> _userRepo;
        private readonly IRepository<PasswordResetToken> _resetTokenRepo;
        private readonly IEmailService _emailService;

        public AuthController(
            IAuthService authService, 
            IUserService userService,
            IRepository<User> userRepo,
            IRepository<PasswordResetToken> resetTokenRepo,
            IEmailService emailService)
        {
            _authService = authService;
            _userService = userService;
            _userRepo = userRepo;
            _resetTokenRepo = resetTokenRepo;
            _emailService = emailService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            try
            {
                var response = await _authService.LoginAsync(dto);
                return Ok(response);
            }
            catch (System.Exception ex)
            {
                return Unauthorized(new { Message = ex.Message });
            }
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            try
            {
                var user = await _authService.RegisterAsync(dto);
                return Ok(user);
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpGet("me")]
        [Authorize]
        public async Task<IActionResult> Me()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value; 
            
            if (string.IsNullOrEmpty(userIdClaim)) return Unauthorized();
            
            if (!long.TryParse(userIdClaim, out var userId)) return Unauthorized();

            var user = await _userService.GetUserByIdAsync(userId);
            
            if (user == null) return Unauthorized();
            
            return Ok(user);
        }

        // Şifremi Unuttum - Kod Gönder
        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto)
        {
            var user = (await _userRepo.FindAsync(u => u.Email == dto.Email)).FirstOrDefault();
            if (user == null)
            {
                return BadRequest(new { Message = "Bu email ile kayıtlı kullanıcı bulunamadı." });
            }

            // 6 haneli kod oluştur
            var random = new Random();
            var resetCode = random.Next(100000, 999999).ToString();

            // Eski tokenları geçersiz kıl
            var oldTokens = await _resetTokenRepo.FindAsync(t => t.Email == dto.Email && !t.IsUsed);
            foreach (var oldToken in oldTokens)
            {
                oldToken.IsUsed = true;
                await _resetTokenRepo.UpdateAsync(oldToken);
            }

            // Yeni token oluştur
            var token = new PasswordResetToken
            {
                UserId = user.Id,
                Email = dto.Email,
                Token = resetCode,
                ExpiresAt = DateTime.SpecifyKind(DateTime.UtcNow.AddMinutes(10), DateTimeKind.Utc),
                IsUsed = false,
                CreatedAt = DateTimeOffset.UtcNow
            };
            await _resetTokenRepo.AddAsync(token);

            // Email gönder
            var emailSent = await _emailService.SendPasswordResetEmailAsync(dto.Email, resetCode);
            
            if (!emailSent)
            {
                return StatusCode(500, new { Message = "E-posta gönderilemedi. Lütfen tekrar deneyin." });
            }

            return Ok(new { Message = "Şifre sıfırlama kodu e-posta adresinize gönderildi." });
        }

        // Kodu Doğrula
        [HttpPost("verify-reset-code")]
        public async Task<IActionResult> VerifyResetCode([FromBody] VerifyResetCodeDto dto)
        {
            var token = (await _resetTokenRepo.FindAsync(t => 
                t.Email == dto.Email && 
                t.Token == dto.Code && 
                !t.IsUsed)).FirstOrDefault();

            if (token == null)
            {
                return BadRequest(new { Message = "Geçersiz veya kullanılmış kod." });
            }

            if (token.ExpiresAt < DateTime.UtcNow)
            {
                return BadRequest(new { Message = "Kodun süresi dolmuş. Lütfen yeni kod isteyin." });
            }

            return Ok(new { Message = "Kod doğrulandı.", IsValid = true });
        }

        // Şifreyi Sıfırla
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
        {
            var token = (await _resetTokenRepo.FindAsync(t => 
                t.Email == dto.Email && 
                t.Token == dto.Code && 
                !t.IsUsed)).FirstOrDefault();

            if (token == null)
            {
                return BadRequest(new { Message = "Geçersiz veya kullanılmış kod." });
            }

            if (token.ExpiresAt < DateTime.UtcNow)
            {
                return BadRequest(new { Message = "Kodun süresi dolmuş. Lütfen yeni kod isteyin." });
            }

            // Şifreyi güncelle
            var user = (await _userRepo.FindAsync(u => u.Id == token.UserId)).FirstOrDefault();
            if (user == null)
            {
                return BadRequest(new { Message = "Kullanıcı bulunamadı." });
            }

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            await _userRepo.UpdateAsync(user);

            // Token'ı kullanıldı olarak işaretle
            token.IsUsed = true;
            await _resetTokenRepo.UpdateAsync(token);

            return Ok(new { Message = "Şifreniz başarıyla güncellendi." });
        }
    }

    public class ForgotPasswordDto
    {
        public string Email { get; set; } = string.Empty;
    }

    public class VerifyResetCodeDto
    {
        public string Email { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
    }

    public class ResetPasswordDto
    {
        public string Email { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
    }
}

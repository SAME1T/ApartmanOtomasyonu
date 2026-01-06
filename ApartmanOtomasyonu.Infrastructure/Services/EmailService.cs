using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace ApartmanOtomasyonu.Infrastructure.Services
{
    public interface IEmailService
    {
        Task<bool> SendPasswordResetEmailAsync(string toEmail, string resetCode);
        Task<bool> SendEmailAsync(string toEmail, string subject, string body);
    }

    public class EmailService : IEmailService
    {
        private readonly string _smtpHost = "smtp.gmail.com";
        private readonly int _smtpPort = 587;
        private readonly string _senderEmail = "modaduo0@gmail.com";
        private readonly string _senderPassword = "sietookptwlgaiao"; // App Password from working project
        private readonly string _senderName = "Apartman Otomasyonu";

        public async Task<bool> SendPasswordResetEmailAsync(string toEmail, string resetCode)
        {
            var subject = "🔐 Şifre Sıfırlama - Apartman Otomasyonu";
            var body = $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: 'Segoe UI', Arial, sans-serif; background-color: #f5f5f5; padding: 20px; }}
        .container {{ max-width: 500px; margin: 0 auto; background: white; border-radius: 10px; padding: 30px; box-shadow: 0 2px 10px rgba(0,0,0,0.1); }}
        .header {{ text-align: center; color: #2c3e50; }}
        .code {{ font-size: 32px; font-weight: bold; text-align: center; color: #e74c3c; letter-spacing: 5px; padding: 20px; background: #f8f9fa; border-radius: 8px; margin: 20px 0; }}
        .footer {{ text-align: center; color: #7f8c8d; font-size: 12px; margin-top: 30px; }}
    </style>
</head>
<body>
    <div class='container'>
        <h2 class='header'>🏠 Apartman Otomasyonu</h2>
        <h3 class='header'>Şifre Sıfırlama Kodu</h3>
        <p>Merhaba,</p>
        <p>Şifrenizi sıfırlamak için aşağıdaki kodu kullanın:</p>
        <div class='code'>{resetCode}</div>
        <p>Bu kod <strong>10 dakika</strong> içinde geçerliliğini yitirecektir.</p>
        <p>Eğer bu işlemi siz yapmadıysanız, bu e-postayı görmezden gelebilirsiniz.</p>
        <div class='footer'>
            <p>Bu otomatik bir e-postadır, lütfen yanıtlamayın.</p>
            <p>© {DateTime.Now.Year} Apartman Otomasyonu</p>
        </div>
    </div>
</body>
</html>";

            return await SendEmailAsync(toEmail, subject, body);
        }

        public async Task<bool> SendEmailAsync(string toEmail, string subject, string body)
        {
            try
            {
                using var client = new SmtpClient(_smtpHost, _smtpPort)
                {
                    EnableSsl = true,
                    Credentials = new NetworkCredential(_senderEmail, _senderPassword)
                };

                var message = new MailMessage
                {
                    From = new MailAddress(_senderEmail, _senderName),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };
                message.To.Add(toEmail);

                await client.SendMailAsync(message);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Email gönderme hatası: {ex.Message}");
                return false;
            }
        }
    }
}

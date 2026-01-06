using ApartmanOtomasyonu.Domain.Entities;

namespace ApartmanOtomasyonu.Application.Interfaces
{
    public interface IJwtTokenGenerator
    {
        string GenerateToken(User user);
    }
}

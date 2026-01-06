using System.Collections.Generic;
using System.Threading.Tasks;
using ApartmanOtomasyonu.Application.DTOs.Apartment;
using ApartmanOtomasyonu.Application.DTOs.Auth;
using ApartmanOtomasyonu.Application.DTOs.Finance;
using ApartmanOtomasyonu.Application.DTOs.Tickets;
using ApartmanOtomasyonu.Domain.Entities;

namespace ApartmanOtomasyonu.Application.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> LoginAsync(LoginDto loginDto); // Returns Token + User info
        Task<User> RegisterAsync(RegisterDto registerDto);
    }

    public interface IApartmentService
    {
        Task<Apartment> CreateApartmentAsync(CreateApartmentDto dto);
        Task<Unit> CreateUnitAsync(CreateUnitDto dto);
        Task AssignOwnerAsync(long unitId, long userId);
        Task AssignTenantAsync(long unitId, long userId);
        Task<List<Apartment>> GetAllApartmentsAsync();
    }

    public interface IFinanceService
    {
        Task<Charge> CreateChargeAsync(CreateChargeDto dto);
        Task<Payment> CreatePaymentAsync(CreatePaymentDto dto);
        Task<List<Charge>> GetChargesByUnitAsync(long unitId);
        Task<List<Payment>> GetPaymentsByUnitAsync(long unitId);
        Task<bool> ApprovePaymentAsync(long paymentId);
    }

    public interface ITicketService
    {
        Task<Ticket> CreateTicketAsync(CreateTicketDto dto);
        Task<List<Ticket>> GetTicketsByUnitAsync(long unitId);
    }

    public interface IUserService
    {
        Task<User?> GetUserByIdAsync(long userId);
        Task<List<User>> GetAllUsersAsync();
    }
}

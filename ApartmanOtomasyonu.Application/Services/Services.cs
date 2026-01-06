using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ApartmanOtomasyonu.Application.DTOs.Apartment;
using ApartmanOtomasyonu.Application.DTOs.Auth;
using ApartmanOtomasyonu.Application.DTOs.Finance;
using ApartmanOtomasyonu.Application.DTOs.Tickets;
using ApartmanOtomasyonu.Application.Interfaces;
using ApartmanOtomasyonu.Domain.Entities;
using ApartmanOtomasyonu.Domain.Enums;

namespace ApartmanOtomasyonu.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IRepository<User> _userRepo;
        private readonly IJwtTokenGenerator _jwtGenerator;

        public AuthService(IRepository<User> userRepo, IJwtTokenGenerator jwtGenerator)
        {
            _userRepo = userRepo;
            _jwtGenerator = jwtGenerator;
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto loginDto)
        {
            var userList = await _userRepo.FindAsync(u => u.Email == loginDto.Email);
            if (userList.Count == 0) throw new Exception("User not found or invalid credentials");
            
            var user = userList[0];

            if (!BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
            {
                throw new Exception("Invalid credentials");
            }

            // Admin dışındaki kullanıcılar için onay kontrolü
            if (user.Role != Role.Admin && !user.IsApproved)
            {
                throw new Exception("Hesabınız henüz onaylanmamış. Lütfen yönetici onayını bekleyiniz.");
            }
            
            var token = _jwtGenerator.GenerateToken(user);
            
            return new AuthResponseDto
            {
                Token = token,
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role.ToString()
            };
        }

        public async Task<User> RegisterAsync(RegisterDto dto)
        {
            if (dto.Role == Role.Admin)
            {
                throw new Exception("Cannot register as Admin.");
            }

            var existing = await _userRepo.FindAsync(u => u.Email == dto.Email);
            if (existing.Count > 0)
            {
                throw new Exception("Email already exists.");
            }

            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                Phone = dto.Phone,
                Role = dto.Role,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                CreatedAt = DateTimeOffset.UtcNow
            };
            
            await _userRepo.AddAsync(user);
            await _userRepo.SaveChangesAsync();
            return user;
        }
    }
    
    // Kept other services in previous write, assuming they are preserved or we should write full file.
    // To be safe I will write FULL file content again to ensure integrity.
    
    public class ApartmentService : IApartmentService
    {
        private readonly IRepository<Apartment> _aptRepo;
        private readonly IRepository<Unit> _unitRepo;

        public ApartmentService(IRepository<Apartment> aptRepo, IRepository<Unit> unitRepo)
        {
            _aptRepo = aptRepo;
            _unitRepo = unitRepo;
        }

        public async Task<Apartment> CreateApartmentAsync(CreateApartmentDto dto)
        {
            var apt = new Apartment 
            { 
                Name = dto.Name, 
                Address = dto.Address, 
                BlockCount = dto.BlockCount,
                TotalFloors = dto.TotalFloors,
                UnitsPerFloor = dto.UnitsPerFloor
            };
            await _aptRepo.AddAsync(apt);
            await _aptRepo.SaveChangesAsync();
            return apt;
        }

        public async Task<Unit> CreateUnitAsync(CreateUnitDto dto)
        {
            var unit = new Unit
            {
                ApartmentId = dto.ApartmentId,
                Block = dto.Block,
                FloorNumber = int.TryParse(dto.Floor, out var floor) ? floor : 0,
                DoorNo = dto.DoorNo,
                Type = dto.Type
            };
            await _unitRepo.AddAsync(unit);
            await _unitRepo.SaveChangesAsync();
            return unit;
        }

        public async Task AssignOwnerAsync(long unitId, long userId)
        {
            var unit = await _unitRepo.GetByIdAsync(unitId);
            if (unit == null) throw new Exception("Unit not found");
            unit.OwnerId = userId;
            await _unitRepo.UpdateAsync(unit);
            await _unitRepo.SaveChangesAsync();
        }

        public async Task AssignTenantAsync(long unitId, long userId)
        {
            var unit = await _unitRepo.GetByIdAsync(unitId);
            if (unit == null) throw new Exception("Unit not found");
            unit.TenantId = userId;
            await _unitRepo.UpdateAsync(unit);
            await _unitRepo.SaveChangesAsync();
        }

        public async Task<List<Apartment>> GetAllApartmentsAsync()
        {
            return await _aptRepo.GetAllAsync();
        }
    }

    public class FinanceService : IFinanceService
    {
        private readonly IRepository<Charge> _chargeRepo;
        private readonly IRepository<Payment> _paymentRepo;

        public FinanceService(IRepository<Charge> chargeRepo, IRepository<Payment> paymentRepo)
        {
            _chargeRepo = chargeRepo;
            _paymentRepo = paymentRepo;
        }

        public async Task<Charge> CreateChargeAsync(CreateChargeDto dto)
        {
            // Convert to UTC for PostgreSQL
            var dueDateUtc = DateTime.SpecifyKind(dto.DueDate, DateTimeKind.Utc);
            
            var charge = new Charge
            {
                UnitId = dto.UnitId,
                Type = dto.Type,
                Amount = dto.Amount,
                DueDate = dueDateUtc,
                Description = dto.Description,
                IsPaid = false
            };
            await _chargeRepo.AddAsync(charge);
            await _chargeRepo.SaveChangesAsync();
            return charge;
        }

        public async Task<Payment> CreatePaymentAsync(CreatePaymentDto dto)
        {
            // Mükerrer ödeme kontrolü
            if (dto.ChargeId.HasValue)
            {
                var existingPayments = await _paymentRepo.FindAsync(p => p.ChargeId == dto.ChargeId.Value && 
                    (p.Status == PaymentStatus.Pending || p.Status == PaymentStatus.Paid));
                
                if (existingPayments != null && existingPayments.Any())
                {
                    return null; // Zaten ödeme var veya beklemede
                }
            }

            // Convert to UTC for PostgreSQL
            var paymentDateUtc = DateTime.SpecifyKind(dto.PaymentDate, DateTimeKind.Utc);
            
            var payment = new Payment
            {
                UnitId = dto.UnitId,
                ChargeId = dto.ChargeId,
                Amount = dto.Amount,
                PaymentDate = paymentDateUtc,
                Method = dto.Method,
                Status = PaymentStatus.Pending,
                PaidByUserId = dto.PaidByUserId
            };
            
            await _paymentRepo.AddAsync(payment);
            await _paymentRepo.SaveChangesAsync();

            return payment;
        }

        public async Task<bool> ApprovePaymentAsync(long paymentId)
        {
            var payment = await _paymentRepo.GetByIdAsync(paymentId);
            if (payment == null) return false;

            payment.Status = PaymentStatus.Paid;
            await _paymentRepo.UpdateAsync(payment);

            if (payment.ChargeId.HasValue)
            {
                var charge = await _chargeRepo.GetByIdAsync(payment.ChargeId.Value);
                if (charge != null)
                {
                    charge.IsPaid = true;
                    await _chargeRepo.UpdateAsync(charge);
                    await _chargeRepo.SaveChangesAsync();
                }
            }

            await _paymentRepo.SaveChangesAsync();
            return true;
        }

        public async Task<List<Charge>> GetChargesByUnitAsync(long unitId)
        {
            return await _chargeRepo.FindAsync(c => c.UnitId == unitId);
        }

        public async Task<List<Payment>> GetPaymentsByUnitAsync(long unitId)
        {
            return await _paymentRepo.FindAsync(p => p.UnitId == unitId);
        }
    }

    public class TicketService : ITicketService
    {
        private readonly IRepository<Ticket> _ticketRepo;

        public TicketService(IRepository<Ticket> ticketRepo)
        {
            _ticketRepo = ticketRepo;
        }

        public async Task<Ticket> CreateTicketAsync(CreateTicketDto dto)
        {
            var ticket = new Ticket
            {
                UnitId = dto.UnitId,
                Title = dto.Title,
                Description = dto.Description,
                Status = TicketStatus.Open,
                CreatedAt = DateTime.UtcNow
            };
            await _ticketRepo.AddAsync(ticket);
            await _ticketRepo.SaveChangesAsync();
            return ticket;
        }

        public async Task<List<Ticket>> GetTicketsByUnitAsync(long unitId)
        {
            return await _ticketRepo.FindAsync(t => t.UnitId == unitId);
        }
    }

    public class UserService : IUserService
    {
        private readonly IRepository<User> _userRepo;

        public UserService(IRepository<User> userRepo)
        {
            _userRepo = userRepo;
        }

        public async Task<User?> GetUserByIdAsync(long userId)
        {
            return await _userRepo.GetByIdAsync(userId);
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            return await _userRepo.GetAllAsync();
        }
    }
}

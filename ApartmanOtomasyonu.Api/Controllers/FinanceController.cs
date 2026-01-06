using Microsoft.AspNetCore.Mvc;
using ApartmanOtomasyonu.Application.Interfaces;
using ApartmanOtomasyonu.Application.DTOs.Finance;
using System.Threading.Tasks;
using System.Linq;

namespace ApartmanOtomasyonu.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FinanceController : ControllerBase
    {
        private readonly IFinanceService _finService;
        private readonly IRepository<ApartmanOtomasyonu.Domain.Entities.Charge> _chargeRepo;
        private readonly IRepository<ApartmanOtomasyonu.Domain.Entities.Payment> _paymentRepo;
        private readonly IRepository<ApartmanOtomasyonu.Domain.Entities.Unit> _unitRepo;

        private readonly IRepository<ApartmanOtomasyonu.Domain.Entities.User> _userRepo;

        public FinanceController(
            IFinanceService finService,
            IRepository<ApartmanOtomasyonu.Domain.Entities.Charge> chargeRepo,
            IRepository<ApartmanOtomasyonu.Domain.Entities.Payment> paymentRepo,
            IRepository<ApartmanOtomasyonu.Domain.Entities.Unit> unitRepo,
            IRepository<ApartmanOtomasyonu.Domain.Entities.User> userRepo)
        {
            _finService = finService;
            _chargeRepo = chargeRepo;
            _paymentRepo = paymentRepo;
            _unitRepo = unitRepo;
            _userRepo = userRepo;
        }

        // CHARGES
        [HttpGet("charges")]
        public async Task<IActionResult> GetAllCharges()
        {
            var charges = await _chargeRepo.GetAllAsync();
            var units = await _unitRepo.GetAllAsync();

            var result = charges.Select(c => new
            {
                c.Id,
                c.UnitId,
                UnitInfo = units.FirstOrDefault(u => u.Id == c.UnitId) is var unit && unit != null
                    ? $"{unit.Block}-{unit.FloorNumber}-{unit.DoorNo}" : "-",
                Type = (int)c.Type,
                c.Amount,
                c.DueDate,
                c.Description,
                c.IsPaid
            }).ToList();

            return Ok(result);
        }

        [HttpGet("charges/unit/{unitId}")]
        public async Task<IActionResult> GetChargesByUnit(long unitId, [FromQuery] string? type)
        {
            var charges = await _chargeRepo.FindAsync(c => c.UnitId == unitId);
            
            if (!string.IsNullOrEmpty(type) && System.Enum.TryParse<ApartmanOtomasyonu.Domain.Enums.ChargeType>(type, out var typeEnum))
            {
                charges = charges.Where(c => c.Type == typeEnum).ToList();
            }

            var unit = (await _unitRepo.FindAsync(u => u.Id == unitId)).FirstOrDefault();

            var result = charges.Select(c => new
            {
                c.Id,
                c.UnitId,
                UnitInfo = unit != null ? $"{unit.Block}-{unit.FloorNumber}-{unit.DoorNo}" : "-",
                Type = (int)c.Type,
                c.Amount,
                c.DueDate,
                c.Description,
                c.IsPaid
            }).ToList();

            return Ok(result);
        }

        [HttpPost("charges")]
        public async Task<IActionResult> CreateCharge([FromBody] CreateChargeDto dto)
        {
            var charge = await _finService.CreateChargeAsync(dto);
            return Ok(charge);
        }

        // PAYMENTS
        [HttpGet("payments")]
        public async Task<IActionResult> GetAllPayments()
        {
            var payments = await _paymentRepo.GetAllAsync();
            var units = await _unitRepo.GetAllAsync();
            var users = await _userRepo.GetAllAsync();

            var result = payments.Select(p => {
                var unit = units.FirstOrDefault(u => u.Id == p.UnitId);
                var tenant = unit?.TenantId != null ? users.FirstOrDefault(u => u.Id == unit.TenantId) : null;
                return new
                {
                    p.Id,
                    p.UnitId,
                    UnitInfo = unit != null ? $"{unit.Block}-{unit.FloorNumber}-{unit.DoorNo}" : "-",
                    TenantName = tenant?.FullName ?? "-",
                    p.ChargeId,
                    p.Amount,
                    p.PaymentDate,
                    Status = (int)p.Status,
                    p.Method,
                    p.PaidByUserId
                };
            }).ToList();

            return Ok(result);
        }

        [HttpGet("payments/unit/{unitId}")]
        public async Task<IActionResult> GetPaymentsByUnit(long unitId)
        {
            var payments = await _paymentRepo.FindAsync(p => p.UnitId == unitId);
            var unit = (await _unitRepo.FindAsync(u => u.Id == unitId)).FirstOrDefault();
            var tenant = unit?.TenantId != null ? (await _userRepo.FindAsync(u => u.Id == unit.TenantId)).FirstOrDefault() : null;

            var result = payments.Select(p => new
            {
                p.Id,
                p.UnitId,
                UnitInfo = unit != null ? $"{unit.Block}-{unit.FloorNumber}-{unit.DoorNo}" : "-",
                TenantName = tenant?.FullName ?? "-",
                p.ChargeId,
                p.Amount,
                p.PaymentDate,
                Status = (int)p.Status,
                p.Method,
                p.PaidByUserId
            }).ToList();

            return Ok(result);
        }

        [HttpGet("payments/user/{userId}")]
        public async Task<IActionResult> GetPaymentsByUser(long userId)
        {
            var payments = await _paymentRepo.FindAsync(p => p.PaidByUserId == userId);
            var units = await _unitRepo.GetAllAsync();

            var result = payments.Select(p => {
                var unit = units.FirstOrDefault(u => u.Id == p.UnitId);
                return new
                {
                    p.Id,
                    p.UnitId,
                    UnitInfo = unit != null ? $"{unit.Block}-{unit.FloorNumber}-{unit.DoorNo}" : "-",
                    p.ChargeId,
                    p.Amount,
                    p.PaymentDate,
                    Status = (int)p.Status,
                    p.Method,
                    p.PaidByUserId
                };
            }).ToList();

            return Ok(result);
        }

        [HttpPost("payments")]
        public async Task<IActionResult> CreatePayment([FromBody] CreatePaymentDto dto)
        {
            var payment = await _finService.CreatePaymentAsync(dto);
            if (payment == null)
            {
                return BadRequest(new { Message = "Bu borç için zaten bir ödeme işlemi var veya borç zaten ödendi." });
            }
            return Ok(payment);
        }

        [HttpPost("payments/{id}/approve")]
        public async Task<IActionResult> ApprovePayment(long id)
        {
            var result = await _finService.ApprovePaymentAsync(id);
            if (result) return Ok(new { Message = "Ödeme onaylandı ve borç kapatıldı." });
            return BadRequest(new { Message = "Ödeme onaylanamadı." });
        }
    }
}

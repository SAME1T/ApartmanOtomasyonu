using Microsoft.AspNetCore.Mvc;
using ApartmanOtomasyonu.Application.Interfaces;
using ApartmanOtomasyonu.Application.DTOs.Apartment;
using System.Threading.Tasks;
using System.Linq;

namespace ApartmanOtomasyonu.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApartmentsController : ControllerBase
    {
        private readonly IApartmentService _aptService;
        private readonly IRepository<ApartmanOtomasyonu.Domain.Entities.Unit> _unitRepo;
        private readonly IRepository<ApartmanOtomasyonu.Domain.Entities.User> _userRepo;
        private readonly IRepository<ApartmanOtomasyonu.Domain.Entities.Contract> _contractRepo;
        private readonly IRepository<ApartmanOtomasyonu.Domain.Entities.Ticket> _ticketRepo;
        private readonly IRepository<ApartmanOtomasyonu.Domain.Entities.Payment> _paymentRepo;

        public ApartmentsController(
            IApartmentService aptService,
            IRepository<ApartmanOtomasyonu.Domain.Entities.Unit> unitRepo,
            IRepository<ApartmanOtomasyonu.Domain.Entities.User> userRepo,
            IRepository<ApartmanOtomasyonu.Domain.Entities.Contract> contractRepo,
            IRepository<ApartmanOtomasyonu.Domain.Entities.Ticket> ticketRepo,
            IRepository<ApartmanOtomasyonu.Domain.Entities.Payment> paymentRepo)
        {
            _aptService = aptService;
            _unitRepo = unitRepo;
            _userRepo = userRepo;
            _contractRepo = contractRepo;
            _ticketRepo = ticketRepo;
            _paymentRepo = paymentRepo;
        }

        [HttpPost]
        public async Task<IActionResult> CreateApartment([FromBody] CreateApartmentDto dto)
        {
            var apt = await _aptService.CreateApartmentAsync(dto);
            return Ok(apt);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _aptService.GetAllApartmentsAsync();
            return Ok(list);
        }

        // UNITS
        [HttpGet("units")]
        public async Task<IActionResult> GetAllUnits()
        {
            var units = await _unitRepo.GetAllAsync();
            var apartments = await _aptService.GetAllApartmentsAsync();
            var users = await _userRepo.GetAllAsync();
            var contracts = await _contractRepo.FindAsync(c => c.Status == ApartmanOtomasyonu.Domain.Enums.ContractStatus.Active);

            var result = units.Select(u => {
                var activeContract = contracts.FirstOrDefault(c => c.UnitId == u.Id);
                return new
                {
                    u.Id,
                    u.ApartmentId,
                    ApartmentName = apartments.FirstOrDefault(a => a.Id == u.ApartmentId)?.Name ?? "-",
                    u.Block,
                    Floor = u.FloorNumber.ToString(),
                    u.DoorNo,
                    u.Type,
                    u.OwnerId,
                    OwnerName = u.OwnerId.HasValue ? users.FirstOrDefault(x => x.Id == u.OwnerId)?.FullName : null,
                    u.TenantId,
                    TenantName = u.TenantId.HasValue ? users.FirstOrDefault(x => x.Id == u.TenantId)?.FullName : null,
                    TenantPhone = u.TenantId.HasValue ? users.FirstOrDefault(x => x.Id == u.TenantId)?.Phone : null,
                    u.IsEmpty,
                    MonthlyRent = activeContract?.MonthlyRent,
                    ContractStartDate = activeContract?.StartDate,
                    ContractEndDate = activeContract?.EndDate
                };
            }).ToList();

            return Ok(result);
        }

        [HttpGet("units/owner/{userId}")]
        public async Task<IActionResult> GetUnitsByOwner(long userId)
        {
            var units = await _unitRepo.FindAsync(u => u.OwnerId == userId);
            var apartments = await _aptService.GetAllApartmentsAsync();
            var users = await _userRepo.GetAllAsync();
            var contracts = await _contractRepo.FindAsync(c => c.Status == ApartmanOtomasyonu.Domain.Enums.ContractStatus.Active);

            var result = units.Select(u => {
                var activeContract = contracts.FirstOrDefault(c => c.UnitId == u.Id);
                return new
                {
                    u.Id,
                    u.ApartmentId,
                    ApartmentName = apartments.FirstOrDefault(a => a.Id == u.ApartmentId)?.Name ?? "-",
                    u.Block,
                    Floor = u.FloorNumber.ToString(),
                    u.DoorNo,
                    u.Type,
                    u.OwnerId,
                    OwnerName = u.OwnerId.HasValue ? users.FirstOrDefault(x => x.Id == u.OwnerId)?.FullName : null,
                    u.TenantId,
                    TenantName = u.TenantId.HasValue ? users.FirstOrDefault(x => x.Id == u.TenantId)?.FullName : null,
                    TenantPhone = u.TenantId.HasValue ? users.FirstOrDefault(x => x.Id == u.TenantId)?.Phone : null,
                    u.IsEmpty,
                    MonthlyRent = activeContract?.MonthlyRent,
                    ContractStartDate = activeContract?.StartDate,
                    ContractEndDate = activeContract?.EndDate
                };
            }).ToList();

            return Ok(result);
        }

        [HttpGet("units/tenant/{userId}")]
        public async Task<IActionResult> GetUnitsByTenant(long userId)
        {
            var units = await _unitRepo.FindAsync(u => u.TenantId == userId);
            var apartments = await _aptService.GetAllApartmentsAsync();
            var users = await _userRepo.GetAllAsync();
            var contracts = await _contractRepo.FindAsync(c => c.TenantId == userId && c.Status == ApartmanOtomasyonu.Domain.Enums.ContractStatus.Active);

            var result = units.Select(u => {
                var activeContract = contracts.FirstOrDefault(c => c.UnitId == u.Id);
                return new
                {
                    u.Id,
                    u.ApartmentId,
                    ApartmentName = apartments.FirstOrDefault(a => a.Id == u.ApartmentId)?.Name ?? "-",
                    u.Block,
                    Floor = u.FloorNumber.ToString(),
                    u.DoorNo,
                    u.Type,
                    u.OwnerId,
                    OwnerName = u.OwnerId.HasValue ? users.FirstOrDefault(x => x.Id == u.OwnerId)?.FullName : null,
                    u.TenantId,
                    TenantName = u.TenantId.HasValue ? users.FirstOrDefault(x => x.Id == u.TenantId)?.FullName : null,
                    TenantPhone = u.TenantId.HasValue ? users.FirstOrDefault(x => x.Id == u.TenantId)?.Phone : null,
                    u.IsEmpty,
                    MonthlyRent = activeContract?.MonthlyRent,
                    ContractStartDate = activeContract?.StartDate,
                    ContractEndDate = activeContract?.EndDate
                };
            }).ToList();

            return Ok(result);
        }

        [HttpPost("units")]
        public async Task<IActionResult> CreateUnit([FromBody] CreateUnitDto dto)
        {
            var unit = await _aptService.CreateUnitAsync(dto);
            return Ok(unit);
        }

        [HttpPost("units/{id}/owner/{userId}")]
        public async Task<IActionResult> AssignOwner(long id, long userId)
        {
            var unit = (await _unitRepo.FindAsync(u => u.Id == id)).FirstOrDefault();
            if (unit == null) return NotFound("Daire bulunamadı.");

            unit.OwnerId = userId;
            unit.IsEmpty = false;
            await _unitRepo.UpdateAsync(unit);
            return Ok();
        }

        [HttpPost("units/{id}/tenant/{userId}")]
        public async Task<IActionResult> AssignTenant(long id, long userId)
        {
            var unit = (await _unitRepo.FindAsync(u => u.Id == id)).FirstOrDefault();
            if (unit == null) return NotFound("Daire bulunamadı.");

            unit.TenantId = userId;
            unit.IsEmpty = false;
            await _unitRepo.UpdateAsync(unit);

            // İlgili açık "Kiracı Ekleme" taleplerini kapat
            var tickets = await _ticketRepo.FindAsync(t => t.UnitId == id 
                                                        && t.Status == ApartmanOtomasyonu.Domain.Enums.TicketStatus.Open 
                                                        && t.Title.Contains("Kiracı Ekleme"));
            foreach (var t in tickets)
            {
                t.Status = ApartmanOtomasyonu.Domain.Enums.TicketStatus.Resolved;
                await _ticketRepo.UpdateAsync(t);
            }

            return Ok();
        }

        [HttpDelete("units/{id}/owner")]
        public async Task<IActionResult> RemoveOwner(long id)
        {
            var unit = (await _unitRepo.FindAsync(u => u.Id == id)).FirstOrDefault();
            if (unit == null) return NotFound();

            unit.OwnerId = null;
            unit.IsEmpty = unit.TenantId == null;
            await _unitRepo.UpdateAsync(unit);
            return Ok();
        }

        [HttpDelete("units/{id}/tenant")]
        public async Task<IActionResult> RemoveTenant(long id)
        {
            var unit = (await _unitRepo.FindAsync(u => u.Id == id)).FirstOrDefault();
            if (unit == null) return NotFound();

            var tenantId = unit.TenantId; // Kiracı ID'sini kaydet (sözleşme için)

            unit.TenantId = null;
            unit.IsEmpty = unit.OwnerId == null;
            await _unitRepo.UpdateAsync(unit);

            // 1. İlgili aktif sözleşmeleri pasifleştir ve iptal et
            if (tenantId.HasValue)
            {
                var contracts = await _contractRepo.FindAsync(c => c.UnitId == id && c.TenantId == tenantId.Value && c.IsActive);
                foreach (var contract in contracts)
                {
                    contract.IsActive = false;
                    contract.IsApproved = false;
                    contract.Status = ApartmanOtomasyonu.Domain.Enums.ContractStatus.Terminated;
                    await _contractRepo.UpdateAsync(contract);
                }
            }

            // 2. Bu daire için bekleyen ödemeleri iptal et
            var pendingPayments = await _paymentRepo.FindAsync(p => p.UnitId == id && p.Status == ApartmanOtomasyonu.Domain.Enums.PaymentStatus.Pending);
            foreach (var payment in pendingPayments)
            {
                payment.Status = ApartmanOtomasyonu.Domain.Enums.PaymentStatus.Cancelled;
                await _paymentRepo.UpdateAsync(payment);
            }

            // 3. İlgili açık "Kiracı Çıkarma" taleplerini kapat
            var tickets = await _ticketRepo.FindAsync(t => t.UnitId == id 
                                                        && t.Status == ApartmanOtomasyonu.Domain.Enums.TicketStatus.Open 
                                                        && t.Title.Contains("Kiracı Çıkarma"));
            foreach (var t in tickets)
            {
                t.Status = ApartmanOtomasyonu.Domain.Enums.TicketStatus.Resolved;
                await _ticketRepo.UpdateAsync(t);
            }

            return Ok(new { Message = "Kiracı çıkartıldı. Sözleşme pasifleştirildi ve bekleyen ödemeler iptal edildi." });
        }
    }
}


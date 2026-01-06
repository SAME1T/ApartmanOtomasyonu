using Microsoft.AspNetCore.Mvc;
using ApartmanOtomasyonu.Application.Interfaces;
using ApartmanOtomasyonu.Domain.Entities;
using System.Threading.Tasks;
using System.Linq;
using System;
using ApartmanOtomasyonu.Domain.Enums;
using Microsoft.AspNetCore.Authorization;

namespace ApartmanOtomasyonu.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ContractsController : ControllerBase
    {
        private readonly IRepository<Contract> _contractRepo;
        private readonly IRepository<Unit> _unitRepo;
        private readonly IRepository<User> _userRepo;
        private readonly IRepository<Ticket> _ticketRepo;
        private readonly IRepository<Apartment> _aptRepo;
        private readonly IRepository<Charge> _chargeRepo;

        public ContractsController(
            IRepository<Contract> contractRepo,
            IRepository<Unit> unitRepo,
            IRepository<User> userRepo,
            IRepository<Ticket> ticketRepo,
            IRepository<Apartment> aptRepo,
            IRepository<Charge> chargeRepo)
        {
            _contractRepo = contractRepo;
            _unitRepo = unitRepo;
            _userRepo = userRepo;
            _ticketRepo = ticketRepo;
            _aptRepo = aptRepo;
            _chargeRepo = chargeRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var contracts = await _contractRepo.GetAllAsync();
            var units = await _unitRepo.GetAllAsync();
            var users = await _userRepo.GetAllAsync();

            var result = contracts.Select(c => new
            {
                c.Id,
                c.UnitId,
                UnitInfo = units.FirstOrDefault(u => u.Id == c.UnitId) is var unit && unit != null
                    ? $"{unit.Block}-{unit.FloorNumber}-{unit.DoorNo}" : "-",
                c.TenantId,
                TenantName = users.FirstOrDefault(u => u.Id == c.TenantId)?.FullName ?? "-",
                c.StartDate,
                c.EndDate,
                c.MonthlyRent,
                c.MonthlyDues,
                TotalMonthly = c.MonthlyRent + c.MonthlyDues,
                c.Deposit,
                c.Notes,
                Status = (int)c.Status,
                c.IsActive,
                c.IsApproved
            }).ToList();

            return Ok(result);
        }

        [HttpGet("unit/{unitId}")]
        public async Task<IActionResult> GetByUnit(long unitId)
        {
            var contracts = await _contractRepo.FindAsync(c => c.UnitId == unitId);
            var unit = (await _unitRepo.FindAsync(u => u.Id == unitId)).FirstOrDefault();
            var users = await _userRepo.GetAllAsync();

            var result = contracts.Select(c => new
            {
                c.Id,
                c.UnitId,
                UnitInfo = unit != null ? $"{unit.Block}-{unit.FloorNumber}-{unit.DoorNo}" : "-",
                c.TenantId,
                TenantName = users.FirstOrDefault(u => u.Id == c.TenantId)?.FullName ?? "-",
                c.StartDate,
                c.EndDate,
                c.MonthlyRent,
                c.Deposit,
                c.Notes,
                c.IsActive,
                c.IsApproved
            }).ToList();

            return Ok(result);
        }

        [HttpGet("tenant/{tenantId}")]
        public async Task<IActionResult> GetByTenant(long tenantId)
        {
            var contracts = await _contractRepo.FindAsync(c => c.TenantId == tenantId);
            var units = await _unitRepo.GetAllAsync();
            var tenant = (await _userRepo.FindAsync(u => u.Id == tenantId)).FirstOrDefault();

            var result = contracts.Select(c => new
            {
                c.Id,
                c.UnitId,
                UnitInfo = units.FirstOrDefault(u => u.Id == c.UnitId) is var unit && unit != null
                    ? $"{unit.Block}-{unit.FloorNumber}-{unit.DoorNo}" : "-",
                c.TenantId,
                TenantName = tenant?.FullName ?? "-",
                c.StartDate,
                c.EndDate,
                c.MonthlyRent,
                c.MonthlyDues,
                TotalMonthly = c.MonthlyRent + c.MonthlyDues,
                c.Deposit,
                c.Notes,
                c.IsActive,
                c.IsApproved
            }).ToList();

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateContractDto dto)
        {
            var unit = (await _unitRepo.FindAsync(u => u.Id == dto.UnitId)).FirstOrDefault();
            if (unit == null) return BadRequest("Daire bulunamadı.");
            if (!unit.OwnerId.HasValue) return BadRequest("Bu dairenin ev sahibi yok.");

            var tenant = (await _userRepo.FindAsync(u => u.Id == dto.TenantId)).FirstOrDefault();
            if (tenant == null) return BadRequest("Kiracı bulunamadı.");

            // Determine status based on creator role
            var roleClaim = User.Claims.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.Role)?.Value;
            var currentUserIdStr = User.Claims.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            long.TryParse(currentUserIdStr, out long currentUserId);
            
            var status = ContractStatus.PendingTenant; // Default for Owner
            bool isActive = false;
            string ticketTitle = "Sözleşme Daveti";
            string ticketDesc = "Ev sahibi sizinle bir kira sözleşmesi başlatmak istiyor. Lütfen 'Sözleşmelerim' menüsünden daveti inceleyin.";
            long ticketRecipient = tenant.Id;

            if (roleClaim == "Manager" || roleClaim == "Admin" || roleClaim == "Owner")
            {
                status = ContractStatus.PendingTenant;
                isActive = false;
                ticketTitle = "Sözleşme Daveti";
                ticketDesc = "Sizin için bir kira sözleşmesi daveti oluşturuldu. Lütfen 'Davetler' menüsünden onaylayın.";
            }
            else if (roleClaim == "Tenant")
            {
                status = ContractStatus.PendingManager;
                 // Aslında Tenant ise 'PendingOwner' olmalı ama senaryo gereği Tenant -> Manager -> Active olsun dedik (veya Owner onayı?). 
                 // User senaryosunda 'Owner -> Tenant -> Manage' var. Tenant oluşturursa 'PendingManager' diyelim şimdilik.
                 ticketRecipient = unit.OwnerId.Value; // Ev sahibine haber ver? Yada yöneticiye.
                 // Yöneticiye Ticket açalım
                 // TODO: Ticket servisi Recipient mantığına göre güncellenecek, şimdilik UnitId üzerinden yönetici görür.
            }

            var contract = new Contract
            {
                UnitId = dto.UnitId,
                OwnerId = unit.OwnerId.Value,
                TenantId = dto.TenantId,
                StartDate = DateTime.SpecifyKind(dto.StartDate, DateTimeKind.Utc),
                EndDate = DateTime.SpecifyKind(dto.EndDate, DateTimeKind.Utc),
                MonthlyRent = dto.MonthlyRent,
                MonthlyDues = dto.MonthlyDues,
                Deposit = dto.Deposit,
                PaymentDay = dto.PaymentDay,
                Notes = dto.Notes,
                IsActive = isActive,
                Status = status,
                IsApproved = isActive, // Sync for legacy
                CreatedAt = DateTimeOffset.UtcNow
            };

            await _contractRepo.AddAsync(contract);

            if (isActive)
            {
                await ApproveContractInternal(contract, unit, tenant);
            }
            else
            {
                // Bildirim Ticket'ı (Davet veya Talep)
                // Owner oluşturduysa Tenant'a bildirim gitmeli.
                // Tenant'a giden bildirim ticket'ı: 
                // Ticket Recipient mantığı olmadığı için 'UnitId' üzerinden gidiyor. 
                // Tenant o unit'te oturmuyorsa göremez mi? PROBLEM. 
                // ÇÖZÜM: Ticket entity'si 'CreatedByUserId' tutuyor ama 'Recipient' tutmuyor.
                // Bu yüzden Tenant Dashboard'da 'Davetler' sekmesi Contract tablosundan okunacak. Ticket sadece "Log" gibi kalacak veya Yöneticiye gidecek.
                
                // Yöneticiye bilgi verelim (Sadece Owner oluşturduysa da yönetici bilmeli mi? Henüz Tenant kabul etmedi.)
                // Tenant kabul edince yöneticiye düşecek.
                // O yüzden şimdilik Ticket oluşturmuyoruz veya sadece Tenant'a?
                // Tenant Dashboard'u "PendingTenant" olan Contractları çekecek. Ticket'a gerek yok.
            }
            
            // Eğer Owner oluşturduysa, kendi "Taleplerim" sayfasında görünmesi için bir trick yapmıştık. 
            // Ama artık Contract tablosunda statü var. Owner "PendingTenant" olanları "Bekleyen" olarak görebilir.
            
            return Ok(new { contract.Id });
        }

        [HttpPost("{id}/accept")]
        public async Task<IActionResult> AcceptInvite(long id)
        {
            var contract = (await _contractRepo.FindAsync(c => c.Id == id)).FirstOrDefault();
            if (contract == null) return NotFound("Sözleşme bulunamadı.");

            // Current user must be the tenant
            long userId = 0;
            var userIdStr = User.Claims.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            long.TryParse(userIdStr, out userId);

            if (contract.TenantId != userId && userId != 0) return Unauthorized("Bu daveti kabul etme yetkiniz yok.");

            if (contract.Status != ContractStatus.PendingTenant)
            {
                 return BadRequest("Bu sözleşme onaylanabilir durumda değil.");
            }

            contract.Status = ContractStatus.PendingManager;
            await _contractRepo.UpdateAsync(contract);

            return Ok(new { Message = "Davet kabul edildi. Yönetici onayı bekleniyor." });
        }

        [HttpGet("my-invites")]
        public async Task<IActionResult> GetMyInvites()
        {
            long userId = 0;
            var userIdStr = User.Claims.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            long.TryParse(userIdStr, out userId);

            if (userId == 0) return Unauthorized();

            // Status 0: PendingTenant
            var contracts = await _contractRepo.FindAsync(c => c.TenantId == userId && c.Status == ContractStatus.PendingTenant);
            
            // Map result to include Unit info if possible? Or just return contracts.
            // Client side needs Unit info.
            var units = await _unitRepo.GetAllAsync();
            var owners = await _userRepo.GetAllAsync();

            var result = contracts.Select(c => new 
            {
                c.Id,
                c.UnitId,
                UnitInfo = units.FirstOrDefault(u => u.Id == c.UnitId) is var u && u != null ? $"{u.Block}-{u.FloorNumber}-{u.DoorNo}" : "-",
                c.MonthlyRent,
                c.StartDate,
                c.EndDate,
                OwnerName = owners.FirstOrDefault(o => o.Id == c.OwnerId)?.FullName ?? "-"
            });

            return Ok(result);
        }

        [HttpPut("{id}/approve")]
        public async Task<IActionResult> Approve(long id)
        {
            var contract = (await _contractRepo.FindAsync(c => c.Id == id)).FirstOrDefault();
            if (contract == null) return NotFound("Sözleşme bulunamadı.");

            if (contract.Status == ContractStatus.Active) return BadRequest("Sözleşme zaten onaylı ve aktif.");
            if (contract.Status == ContractStatus.PendingTenant) return BadRequest("Kiracı henüz daveti kabul etmedi. Önce kiracı onayı gereklidir.");

            var unit = (await _unitRepo.FindAsync(u => u.Id == contract.UnitId)).FirstOrDefault();
            var tenant = (await _userRepo.FindAsync(u => u.Id == contract.TenantId)).FirstOrDefault();

            contract.Status = ContractStatus.Active;
            contract.IsApproved = true; // Sync
            contract.IsActive = true;
            await _contractRepo.UpdateAsync(contract);

            // Atama ve Bildirim
            if (unit != null && tenant != null)
            {
                await ApproveContractInternal(contract, unit, tenant);
            }

            return Ok(new { Message = "Sözleşme onaylandı." });
        }

        private async Task ApproveContractInternal(Contract contract, Unit unit, User tenant)
        {
             // Assign tenant to unit
            unit.TenantId = contract.TenantId;
            unit.IsEmpty = false;
            await _unitRepo.UpdateAsync(unit);

            // Create initial rent charge (Combined)
            var initialCharge = new Charge
            {
                UnitId = unit.Id,
                Description = $"{DateTime.Now:MMMM yyyy} Kira ve Aidat Tahakkuku",
                Amount = contract.MonthlyRent + contract.MonthlyDues,
                Type = ChargeType.Rent,
                IsPaid = false,
                DueDate = DateTime.SpecifyKind(DateTime.UtcNow.AddDays(7), DateTimeKind.Utc),
                CreatedAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc)
            };
            await _chargeRepo.AddAsync(initialCharge);

            // Bildirim
            var apartment = (await _aptRepo.FindAsync(a => a.Id == unit.ApartmentId)).FirstOrDefault();
            var aptName = apartment?.Name ?? "Apartman";

            var notificationTicket = new Ticket
            {
                UnitId = unit.Id,
                Title = "Yeni Kira Sözleşmesi Bildirimi",
                Description = $"Sayın {tenant.FullName},\n\n" +
                              $"{aptName} sitesindeki, Blok: {unit.Block}, No: {unit.DoorNo} daire için yeni kira sözleşmeniz onaylanmıştır.\n" +
                              $"Kira: {contract.MonthlyRent:C2}\n" +
                              $"Tarih: {contract.StartDate:dd.MM.yyyy} - {contract.EndDate:dd.MM.yyyy}",
                Status = ApartmanOtomasyonu.Domain.Enums.TicketStatus.Resolved,
                CreatedByUserId = contract.TenantId,
                CreatedAt = DateTimeOffset.UtcNow
            };
            await _ticketRepo.AddAsync(notificationTicket);
        }

        [HttpPut("{id}/deactivate")]
        public async Task<IActionResult> Deactivate(long id)
        {
            var contract = (await _contractRepo.FindAsync(c => c.Id == id)).FirstOrDefault();
            if (contract == null) return NotFound();

            contract.IsActive = false;
            await _contractRepo.UpdateAsync(contract);

            // Remove tenant from unit
            var unit = (await _unitRepo.FindAsync(u => u.Id == contract.UnitId)).FirstOrDefault();
            if (unit != null)
            {
                unit.TenantId = null;
                unit.IsEmpty = unit.OwnerId == null;
                await _unitRepo.UpdateAsync(unit);
            }

            return Ok();
        }
    }

    public class CreateContractDto
    {
        public long UnitId { get; set; }
        public long TenantId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal MonthlyRent { get; set; }
        public decimal MonthlyDues { get; set; }
        public decimal Deposit { get; set; }
        public int PaymentDay { get; set; } = 1;
        public string? Notes { get; set; }
        public bool IsApproved { get; set; } = false; // Yeni alan
    }
}


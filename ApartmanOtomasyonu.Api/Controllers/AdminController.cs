using Microsoft.AspNetCore.Mvc;
using ApartmanOtomasyonu.Application.Interfaces;
using ApartmanOtomasyonu.Domain.Entities;
using ApartmanOtomasyonu.Domain.Enums;
using System.Threading.Tasks;
using System.Linq;
using System;

namespace ApartmanOtomasyonu.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : ControllerBase
    {
        private readonly IRepository<User> _userRepo;
        private readonly IRepository<Unit> _unitRepo;
        private readonly IRepository<Contract> _contractRepo;
        private readonly IRepository<SystemLog> _logRepo;

        public AdminController(
            IRepository<User> userRepo,
            IRepository<Unit> unitRepo,
            IRepository<Contract> contractRepo,
            IRepository<SystemLog> logRepo)
        {
            _userRepo = userRepo;
            _unitRepo = unitRepo;
            _contractRepo = contractRepo;
            _logRepo = logRepo;
        }

        #region User Management

        [HttpGet("users")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _userRepo.GetAllAsync();
            var result = users.Select(u => new
            {
                u.Id,
                u.FullName,
                u.Email,
                Role = u.Role.ToString(),
                u.CreatedAt,
                u.UpdatedAt
            }).OrderByDescending(u => u.Id).ToList();

            return Ok(result);
        }

        [HttpPost("users")]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserDto dto)
        {
            // Check email uniqueness
            var existing = await _userRepo.FindAsync(u => u.Email == dto.Email);
            if (existing.Any())
            {
                return BadRequest("Bu email zaten kayıtlı.");
            }

            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                Role = dto.Role,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                CreatedAt = DateTimeOffset.UtcNow
            };

            await _userRepo.AddAsync(user);

            await LogAction(null, "CREATE", "User", user.Id, null, $"Kullanıcı: {user.FullName}, Rol: {user.Role}");

            return Ok(new { user.Id, user.FullName, user.Email, Role = user.Role.ToString() });
        }

        [HttpPut("users/{id}")]
        public async Task<IActionResult> UpdateUser(long id, [FromBody] UpdateUserDto dto)
        {
            var user = (await _userRepo.FindAsync(u => u.Id == id)).FirstOrDefault();
            if (user == null) return NotFound("Kullanıcı bulunamadı.");

            var oldValue = $"Ad: {user.FullName}, Email: {user.Email}, Rol: {user.Role}";

            user.FullName = dto.FullName ?? user.FullName;
            user.Email = dto.Email ?? user.Email;
            
            if (dto.Role.HasValue)
                user.Role = dto.Role.Value;

            if (!string.IsNullOrEmpty(dto.Password))
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            await _userRepo.UpdateAsync(user);

            var newValue = $"Ad: {user.FullName}, Email: {user.Email}, Rol: {user.Role}";
            await LogAction(null, "UPDATE", "User", user.Id, oldValue, newValue);

            return Ok(new { user.Id, user.FullName, user.Email, Role = user.Role.ToString() });
        }

        [HttpDelete("users/{id}")]
        public async Task<IActionResult> DeleteUser(long id)
        {
            var user = (await _userRepo.FindAsync(u => u.Id == id)).FirstOrDefault();
            if (user == null) return NotFound("Kullanıcı bulunamadı.");

            if (user.Role == Role.Admin)
            {
                var adminCount = (await _userRepo.FindAsync(u => u.Role == Role.Admin)).Count;
                if (adminCount <= 1)
                    return BadRequest("Son admin silinemez.");
            }

            // Check if user is assigned to any unit
            var units = await _unitRepo.FindAsync(u => u.OwnerId == id || u.TenantId == id);
            if (units.Any())
            {
                return BadRequest($"Bu kullanıcı {units.Count} daireye atanmış. Önce atamaları kaldırın.");
            }

            await LogAction(null, "DELETE", "User", user.Id, $"Kullanıcı silindi: {user.FullName} ({user.Email})", null);

            await _userRepo.DeleteAsync(user);

            return Ok(new { Message = "Kullanıcı silindi." });
        }

        [HttpPut("users/{id}/role")]
        public async Task<IActionResult> ChangeUserRole(long id, [FromBody] ChangeRoleDto dto)
        {
            var user = (await _userRepo.FindAsync(u => u.Id == id)).FirstOrDefault();
            if (user == null) return NotFound();

            var oldRole = user.Role.ToString();
            user.Role = dto.Role;
            await _userRepo.UpdateAsync(user);

            await LogAction(null, "UPDATE", "User", user.Id, $"Rol: {oldRole}", $"Rol: {dto.Role}");

            return Ok(new { user.Id, user.FullName, Role = user.Role.ToString() });
        }

        #endregion

        #region Contract Management

        [HttpGet("contracts")]
        public async Task<IActionResult> GetAllContracts()
        {
            var contracts = await _contractRepo.GetAllAsync();
            var units = await _unitRepo.GetAllAsync();
            var users = await _userRepo.GetAllAsync();

            var result = contracts.Select(c => new
            {
                c.Id,
                c.UnitId,
                UnitInfo = units.FirstOrDefault(u => u.Id == c.UnitId) is var unit && unit != null
                    ? $"{unit.Block}-Kat{unit.FloorNumber}-No{unit.DoorNo}" : "-",
                c.OwnerId,
                OwnerName = users.FirstOrDefault(u => u.Id == c.OwnerId)?.FullName ?? "-",
                c.TenantId,
                TenantName = users.FirstOrDefault(u => u.Id == c.TenantId)?.FullName ?? "-",
                c.StartDate,
                c.EndDate,
                c.MonthlyRent,
                c.Deposit,
                c.PaymentDay,
                c.Notes,
                c.IsActive
            }).OrderByDescending(c => c.Id).ToList();

            return Ok(result);
        }

        [HttpDelete("contracts/{id}")]
        public async Task<IActionResult> DeleteContract(long id)
        {
            var contract = (await _contractRepo.FindAsync(c => c.Id == id)).FirstOrDefault();
            if (contract == null) return NotFound();

            // Remove tenant from unit
            var unit = (await _unitRepo.FindAsync(u => u.Id == contract.UnitId)).FirstOrDefault();
            if (unit != null && unit.TenantId == contract.TenantId)
            {
                unit.TenantId = null;
                unit.IsEmpty = unit.OwnerId == null;
                await _unitRepo.UpdateAsync(unit);
            }

            await LogAction(null, "DELETE", "Contract", contract.Id, $"Sözleşme silindi: Unit {contract.UnitId}", null);

            await _contractRepo.DeleteAsync(contract);

            return Ok(new { Message = "Sözleşme silindi." });
        }

        #endregion

        #region System Logs

        [HttpGet("logs")]
        public async Task<IActionResult> GetLogs([FromQuery] int take = 100)
        {
            var logs = await _logRepo.GetAllAsync();
            var result = logs.OrderByDescending(l => l.CreatedAt).Take(take).Select(l => new
            {
                l.Id,
                l.UserId,
                l.UserName,
                l.Action,
                l.EntityType,
                l.EntityId,
                l.OldValue,
                l.NewValue,
                l.Description,
                l.IpAddress,
                l.CreatedAt
            }).ToList();

            return Ok(result);
        }

        [HttpGet("logs/user/{userId}")]
        public async Task<IActionResult> GetLogsByUser(long userId)
        {
            var logs = await _logRepo.FindAsync(l => l.UserId == userId);
            var result = logs.OrderByDescending(l => l.CreatedAt).Select(l => new
            {
                l.Id,
                l.Action,
                l.EntityType,
                l.EntityId,
                l.Description,
                l.CreatedAt
            }).ToList();

            return Ok(result);
        }

        #endregion

        #region Statistics

        [HttpGet("stats")]
        public async Task<IActionResult> GetStatistics()
        {
            var users = await _userRepo.GetAllAsync();
            var units = await _unitRepo.GetAllAsync();
            var contracts = await _contractRepo.GetAllAsync();

            return Ok(new
            {
                TotalUsers = users.Count,
                AdminCount = users.Count(u => u.Role == Role.Admin),
                ManagerCount = users.Count(u => u.Role == Role.Manager),
                OwnerCount = users.Count(u => u.Role == Role.Owner),
                TenantCount = users.Count(u => u.Role == Role.Tenant),
                TotalUnits = units.Count,
                OccupiedUnits = units.Count(u => u.OwnerId.HasValue || u.TenantId.HasValue),
                EmptyUnits = units.Count(u => !u.OwnerId.HasValue && !u.TenantId.HasValue),
                ActiveContracts = contracts.Count(c => c.IsActive),
                InactiveContracts = contracts.Count(c => !c.IsActive)
            });
        }

        #endregion

        private async Task LogAction(long? userId, string action, string entityType, long? entityId, string? oldValue, string? newValue)
        {
            var log = new SystemLog
            {
                UserId = userId,
                UserName = "Admin", // TODO: Get from JWT
                Action = action,
                EntityType = entityType,
                EntityId = entityId,
                OldValue = oldValue,
                NewValue = newValue,
                Description = $"{action} on {entityType}",
                CreatedAt = DateTimeOffset.UtcNow
            };

            await _logRepo.AddAsync(log);
        }
    }

    public class CreateUserDto
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public Role Role { get; set; }
    }

    public class UpdateUserDto
    {
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public Role? Role { get; set; }
    }

    public class ChangeRoleDto
    {
        public Role Role { get; set; }
    }
}

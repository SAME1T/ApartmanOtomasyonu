using Microsoft.AspNetCore.Mvc;
using ApartmanOtomasyonu.Application.Interfaces;
using ApartmanOtomasyonu.Application.DTOs.Tickets;
using ApartmanOtomasyonu.Domain.Entities;
using System.Threading.Tasks;
using System.Linq;

namespace ApartmanOtomasyonu.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TicketsController : ControllerBase
    {
        private readonly ITicketService _ticketService;
        private readonly IRepository<Ticket> _ticketRepo;
        private readonly IRepository<Unit> _unitRepo;

        public TicketsController(
            ITicketService ticketService,
            IRepository<Ticket> ticketRepo,
            IRepository<Unit> unitRepo)
        {
            _ticketService = ticketService;
            _ticketRepo = ticketRepo;
            _unitRepo = unitRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTickets()
        {
            var tickets = await _ticketRepo.GetAllAsync();
            var units = await _unitRepo.GetAllAsync();

            var result = tickets.Select(t => new
            {
                t.Id,
                t.UnitId,
                UnitInfo = units.FirstOrDefault(u => u.Id == t.UnitId) is var unit && unit != null
                    ? $"{unit.Block}-{unit.FloorNumber}-{unit.DoorNo}" : "-",
                t.Title,
                t.Description,
                Status = (int)t.Status,
                t.CreatedByUserId,
                t.CreatedAt
            }).OrderByDescending(x => x.CreatedAt).ToList();

            return Ok(result);
        }

        [HttpGet("unit/{unitId}")]
        public async Task<IActionResult> GetTicketsByUnit(long unitId)
        {
            var tickets = await _ticketRepo.FindAsync(t => t.UnitId == unitId);
            var unit = (await _unitRepo.FindAsync(u => u.Id == unitId)).FirstOrDefault();

            var result = tickets.Select(t => new
            {
                t.Id,
                t.UnitId,
                UnitInfo = unit != null ? $"{unit.Block}-{unit.FloorNumber}-{unit.DoorNo}" : "-",
                t.Title,
                t.Description,
                Status = (int)t.Status,
                t.CreatedByUserId,
                t.CreatedAt
            }).OrderByDescending(x => x.CreatedAt).ToList();

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTicket([FromBody] CreateTicketDto dto)
        {
            var t = await _ticketService.CreateTicketAsync(dto);
            // DTO uyumluluğu için Status'u string'e çeviriyoruz
            var unit = (await _unitRepo.FindAsync(u => u.Id == t.UnitId)).FirstOrDefault();
            return Ok(new 
            {
                t.Id,
                t.UnitId,
                UnitInfo = unit != null ? $"{unit.Block}-{unit.FloorNumber}-{unit.DoorNo}" : "-",
                t.Title,
                t.Description,
                Status = (int)t.Status,
                t.CreatedByUserId,
                t.CreatedAt
            });
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateTicketStatus(long id, [FromBody] UpdateTicketStatusDto dto)
        {
            var ticket = (await _ticketRepo.FindAsync(t => t.Id == id)).FirstOrDefault();
            if (ticket == null) return NotFound();

            if (System.Enum.TryParse<ApartmanOtomasyonu.Domain.Enums.TicketStatus>(dto.Status, out var status))
            {
                ticket.Status = status;
                await _ticketRepo.UpdateAsync(ticket);
            }

            return Ok();
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetTicketsByUser(long userId)
        {
            var tickets = await _ticketRepo.FindAsync(t => t.CreatedByUserId == userId);
            var units = await _unitRepo.GetAllAsync();

            var result = tickets.Select(t => new
            {
                t.Id,
                t.UnitId,
                UnitInfo = units.FirstOrDefault(u => u.Id == t.UnitId) is var unit && unit != null
                    ? $"{unit.Block}-{unit.FloorNumber}-{unit.DoorNo}" : "-",
                t.Title,
                t.Description,
                Status = (int)t.Status,
                t.CreatedByUserId,
                t.CreatedAt
            }).OrderByDescending(x => x.CreatedAt).ToList();

            return Ok(result);
        }
    }

    public class UpdateTicketStatusDto
    {
        public string Status { get; set; } = string.Empty;
    }
}

using Microsoft.AspNetCore.Mvc;
using ApartmanOtomasyonu.Application.Interfaces;
using ApartmanOtomasyonu.Domain.Entities;
using System.Threading.Tasks;
using System.Linq;
using System.Security.Claims;

namespace ApartmanOtomasyonu.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AnnouncementsController : ControllerBase
    {
        private readonly IRepository<Announcement> _announcementRepo;

        public AnnouncementsController(IRepository<Announcement> announcementRepo)
        {
            _announcementRepo = announcementRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var announcements = await _announcementRepo.GetAllAsync();

            // Filter logic
            var roleClaim = User.FindFirst(ClaimTypes.Role)?.Value;
            if (roleClaim != "Admin" && roleClaim != "Manager")
            {
                // Enum parsing
                if (Enum.TryParse<ApartmanOtomasyonu.Domain.Enums.Role>(roleClaim, out var userRole))
                {
                    // Şuan basitçe: Global (null) veya Hedefli (TargetRole == userRole)
                    // TargetUnitId logic pas geçildi (karmaşıklık için)
                    announcements = announcements.Where(a => a.TargetRole == null || a.TargetRole == userRole).ToList();
                }
            }

            var result = announcements.OrderByDescending(a => a.CreatedAt).Select(a => new
            {
                a.Id,
                a.Title,
                a.Content,
                a.ApartmentId,
                a.TargetRole,
                a.CreatedByUserId,
                a.CreatedAt
            }).ToList();

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateAnnouncementDto dto)
        {
            long userId = 0;
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (claim != null) long.TryParse(claim.Value, out userId);

            var announcement = new Announcement
            {
                Title = dto.Title,
                Content = dto.Content,
                ApartmentId = dto.ApartmentId,
                TargetRole = dto.TargetRole,
                CreatedByUserId = userId,
                CreatedAt = DateTimeOffset.UtcNow
            };

            await _announcementRepo.AddAsync(announcement);

            return Ok(new
            {
                announcement.Id
            });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var announcement = (await _announcementRepo.FindAsync(a => a.Id == id)).FirstOrDefault();
            if (announcement == null) return NotFound();

            await _announcementRepo.DeleteAsync(announcement);
            return Ok();
        }
    }

    public class CreateAnnouncementDto
    {
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public long? ApartmentId { get; set; }
        public ApartmanOtomasyonu.Domain.Enums.Role? TargetRole { get; set; }
    }
}

using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Linq;
using ApartmanOtomasyonu.Application.Interfaces;
using ApartmanOtomasyonu.Domain.Entities;

namespace ApartmanOtomasyonu.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IRepository<User> _userRepo;

        public UsersController(IUserService userService, IRepository<User> userRepo)
        {
            _userService = userService;
            _userRepo = userRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _userRepo.GetAllAsync();
            var result = users.Select(u => new
            {
                u.Id,
                u.FullName,
                u.Email,
                Role = u.Role.ToString()
            }).ToList();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(long id)
        {
            var user = (await _userRepo.FindAsync(u => u.Id == id)).FirstOrDefault();
            if (user == null) return NotFound();
            return Ok(new
            {
                user.Id,
                user.FullName,
                user.Email,
                Role = user.Role.ToString()
            });
        }

        [HttpGet("role/{role}")]
        public async Task<IActionResult> GetUsersByRole(string role)
        {
            if (!System.Enum.TryParse<ApartmanOtomasyonu.Domain.Enums.Role>(role, true, out var roleEnum))
                return BadRequest("Invalid role");

            var users = await _userRepo.FindAsync(u => u.Role == roleEnum);
            var result = users.Select(u => new
            {
                u.Id,
                u.FullName,
                u.Email,
                u.Phone,
                Role = u.Role.ToString()
            }).ToList();
            return Ok(result);
        }

        [HttpGet("pending")]
        public async Task<IActionResult> GetPendingUsers()
        {
            var users = await _userRepo.FindAsync(u => !u.IsApproved);
            var result = users.Select(u => new
            {
                u.Id,
                u.FullName,
                u.Email,
                u.Phone,
                Role = u.Role.ToString(),
                u.CreatedAt,
                u.IsApproved
            }).ToList();
            return Ok(result);
        }

        [HttpPost("{id}/approve")]
        public async Task<IActionResult> ApproveUser(long id)
        {
            var user = (await _userRepo.FindAsync(u => u.Id == id)).FirstOrDefault();
            if (user == null) return NotFound("Kullanıcı bulunamadı");
            
            user.IsApproved = true;
            await _userRepo.UpdateAsync(user);
            return Ok(new { Message = "Kullanıcı onaylandı", user.FullName });
        }

        [HttpPost("{id}/reject")]
        public async Task<IActionResult> RejectUser(long id)
        {
            var user = (await _userRepo.FindAsync(u => u.Id == id)).FirstOrDefault();
            if (user == null) return NotFound("Kullanıcı bulunamadı");
            
            await _userRepo.DeleteAsync(user);
            return Ok(new { Message = "Kullanıcı reddedildi ve silindi", user.FullName });
        }
    }
}

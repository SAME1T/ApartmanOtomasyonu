using System.ComponentModel.DataAnnotations;

namespace ApartmanOtomasyonu.Application.DTOs.Tickets
{
    public class CreateTicketDto
    {
        [Required]
        public int UnitId { get; set; }
        
        [Required]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        public string Description { get; set; } = string.Empty;
    }
}

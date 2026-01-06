using System.ComponentModel.DataAnnotations;

namespace ApartmanOtomasyonu.Application.DTOs.Apartment
{
    public class CreateApartmentDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        
        public string? Address { get; set; }
        
        public int BlockCount { get; set; }
        
        public int TotalFloors { get; set; }
        
        public int UnitsPerFloor { get; set; }
    }

    public class CreateUnitDto
    {
        [Required]
        public int ApartmentId { get; set; }

        [Required]
        public string Block { get; set; } = string.Empty;
        
        [Required]
        public string Floor { get; set; } = string.Empty;
        
        [Required]
        public string DoorNo { get; set; } = string.Empty;
        
        public string Type { get; set; } = "2+1";
    }
}

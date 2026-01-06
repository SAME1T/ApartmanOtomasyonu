using System;
using System.ComponentModel.DataAnnotations;
using ApartmanOtomasyonu.Domain.Enums;

namespace ApartmanOtomasyonu.Application.DTOs.Finance
{
    public class CreateChargeDto
    {
        [Required]
        public int UnitId { get; set; }
        
        public ChargeType Type { get; set; }
        
        [Required]
        public decimal Amount { get; set; }
        
        [Required]
        public DateTime DueDate { get; set; }
        
        public string Description { get; set; } = string.Empty;
    }

    public class CreatePaymentDto
    {
        [Required]
        public int UnitId { get; set; }
        
        public int? ChargeId { get; set; } // Optional: pay specific charge
        
        [Required]
        public decimal Amount { get; set; }
        
        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
        
        // e.g. "CreditCard", "Cash"
        public string Method { get; set; } = "CreditCard";

        public long? PaidByUserId { get; set; }
    }
}

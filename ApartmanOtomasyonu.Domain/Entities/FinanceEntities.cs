using System;
using System.Collections.Generic;
using ApartmanOtomasyonu.Domain.Common;
using ApartmanOtomasyonu.Domain.Enums;

namespace ApartmanOtomasyonu.Domain.Entities
{
    public class Charge : BaseEntity
    {
        public long UnitId { get; set; }
        public Unit Unit { get; set; } = null!;

        public ChargeType Type { get; set; }
        public decimal Amount { get; set; }
        public DateTime DueDate { get; set; }
        public string Description { get; set; } = string.Empty;

        // Simple status tracking on the charge itself
        public bool IsPaid { get; set; }
        
        // Or via Payments
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }

    public class Payment : BaseEntity
    {
        public long UnitId { get; set; }
        // public Unit Unit { get; set; } // Optional if we link via Charge

        public long? ChargeId { get; set; }
        public Charge? Charge { get; set; }

        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public PaymentStatus Status { get; set; } // Pending approval etc.
        
        public string? ReceiptUrl { get; set; } // Dekont
        public long? PaidByUserId { get; set; }
        
        public string Method { get; set; } = string.Empty; 
    }
}

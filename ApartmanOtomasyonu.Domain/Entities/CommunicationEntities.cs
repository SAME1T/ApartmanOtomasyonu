using System.Collections.Generic;
using ApartmanOtomasyonu.Domain.Common;
using ApartmanOtomasyonu.Domain.Enums;

namespace ApartmanOtomasyonu.Domain.Entities
{
    public class Announcement : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        
        public long? ApartmentId { get; set; } // Null -> Global
        public ApartmanOtomasyonu.Domain.Enums.Role? TargetRole { get; set; } // Null -> All Roles
        public long? TargetUnitId { get; set; } // Null -> General, Value -> Specific Unit
        
        public long CreatedByUserId { get; set; }
    }

    public class Ticket : BaseEntity
    {
        public long UnitId { get; set; }
        // public Unit Unit { get; set; } 

        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        
        public TicketStatus Status { get; set; }
        
        public long CreatedByUserId { get; set; }
        
        // Could add comments/history later
    }
}

using System;
using System.Collections.Generic;
using ApartmanOtomasyonu.Domain.Common;

namespace ApartmanOtomasyonu.Domain.Entities
{
    public class Apartment : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? District { get; set; } // İlçe
        public int BlockCount { get; set; }
        public int TotalFloors { get; set; } // Toplam kat sayısı
        public int UnitsPerFloor { get; set; } // Her kata düşen daire sayısı
        public int YearBuilt { get; set; } // Yapım yılı

        public ICollection<Unit> Units { get; set; } = new List<Unit>();
    }

    public class Unit : BaseEntity
    {
        public long ApartmentId { get; set; }
        public Apartment Apartment { get; set; } = null!;

        // Konum Bilgileri
        public string Block { get; set; } = string.Empty;
        public int FloorNumber { get; set; } // Kat numarası (sayı)
        public string DoorNo { get; set; } = string.Empty;

        // Daire Özellikleri
        public string Type { get; set; } = "2+1"; // 1+1, 2+1, 3+1 vb
        public int RoomCount { get; set; } = 2; // Oda sayısı
        public int BathroomCount { get; set; } = 1; // Banyo sayısı
        public decimal SquareMeters { get; set; } // m² cinsinden
        public bool HasBalcony { get; set; } = false;
        public bool HasParking { get; set; } = false;
        public bool HasElevator { get; set; } = false; // Asansör var mı

        // Residents (Sakinler)
        public long? OwnerId { get; set; }
        public User? Owner { get; set; }

        public long? TenantId { get; set; }
        public User? Tenant { get; set; }

        public bool IsEmpty { get; set; } = true;
        public bool IsForRent { get; set; } = false; // Kiralık mı?
        public bool IsForSale { get; set; } = false; // Satılık mı?
        public decimal? RentPrice { get; set; } // Kira fiyatı
        public decimal? SalePrice { get; set; } // Satış fiyatı

        // Financials
        public ICollection<Charge> Charges { get; set; } = new List<Charge>();
        
        // Contracts
        public ICollection<Contract> Contracts { get; set; } = new List<Contract>();
    }

    // Kiracı Sözleşmesi
    public class Contract : BaseEntity
    {
        public long UnitId { get; set; }
        public Unit Unit { get; set; } = null!;

        public long OwnerId { get; set; } // Ev sahibi (sözleşmeyi yapan)
        public User? ContractOwner { get; set; }

        public long TenantId { get; set; }
        public User Tenant { get; set; } = null!;

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal MonthlyRent { get; set; }
        public decimal MonthlyDues { get; set; } // Aidat miktarı
        public decimal Deposit { get; set; } // Depozito (Opsiyonel/Kaldırıldı)
        public int PaymentDay { get; set; } = 1; // Ödeme günü (ayın kaçı)
        public string? Notes { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsApproved { get; set; } // Deprecated: Use Status instead
        public ApartmanOtomasyonu.Domain.Enums.ContractStatus Status { get; set; } = ApartmanOtomasyonu.Domain.Enums.ContractStatus.PendingTenant;
    }

    // Sistem Log Kaydı
    public class SystemLog : BaseEntity
    {
        public long? UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty; // CREATE, UPDATE, DELETE, LOGIN, LOGOUT etc.
        public string EntityType { get; set; } = string.Empty; // User, Unit, Charge etc.
        public long? EntityId { get; set; }
        public string? OldValue { get; set; } // JSON
        public string? NewValue { get; set; } // JSON
        public string? IpAddress { get; set; }
        public string? Description { get; set; }
    }
}

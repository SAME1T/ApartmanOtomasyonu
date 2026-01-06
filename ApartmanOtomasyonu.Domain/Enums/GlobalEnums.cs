namespace ApartmanOtomasyonu.Domain.Enums
{
    // RoleType deprecated, use Role instead.
    /*
    public enum RoleType
    {
        Admin,
        Yonetici,
        EvSahibi,
        Kiraci
    }
    */

    public enum PaymentStatus
    {
        Pending,
        Paid,
        Partial,
        Cancelled
    }

    public enum TicketStatus
    {
        Open,
        InProgress,
        Resolved,
        Closed
    }

    public enum ChargeType
    {
        Dues = 0,       // Aidat
        Extra = 1,      // Demirbas, vs.
        Rent = 2        // Kira
    }
}

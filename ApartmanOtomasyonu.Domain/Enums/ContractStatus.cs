namespace ApartmanOtomasyonu.Domain.Enums
{
    public enum ContractStatus
    {
        PendingTenant = 0, // Ev sahibi oluşturdu, kiracı onayı bekliyor
        PendingManager = 1, // Kiracı kabul etti, yönetici onayı bekliyor
        Active = 2,         // Yönetici onayladı, sözleşme aktif
        Rejected = 3,       // Kiracı veya Yönetici reddetti
        Terminated = 4      // Sözleşme sonlandırıldı
    }
}

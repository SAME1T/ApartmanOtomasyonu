# 🏢 Apartman Otomasyonu Sistemi

Modern, güvenli ve kullanıcı dostu apartman yönetim sistemi.

---

## 📋 İçindekiler

- [Proje Hakkında](#-proje-hakkında)
- [Teknolojiler](#-teknolojiler)
- [Kurulum](#-kurulum)
- [Çalıştırma](#-çalıştırma)
- [Kullanıcı Rolleri](#-kullanıcı-rolleri)
- [Varsayılan Admin Hesabı](#-varsayılan-admin-hesabı)
- [API Kullanımı](#-api-kullanımı)
- [Veritabanı](#-veritabanı)
- [Proje Yapısı](#-proje-yapısı)

---

## 🎯 Proje Hakkında

Apartman Otomasyonu, apartman yönetimini kolaylaştıran kapsamlı bir yazılımdır. 
Clean Architecture prensiplerine uygun olarak geliştirilmiştir.

### Özellikler
- ✅ Kullanıcı yönetimi (Admin, Yönetici, Ev Sahibi, Kiracı)
- ✅ JWT tabanlı güvenli kimlik doğrulama
- ✅ RESTful API
- ✅ Modern WinForms UI
- ✅ PostgreSQL veritabanı
- ✅ Entity Framework Core ORM
- ✅ Swagger API dokümantasyonu

---

## 🛠 Teknolojiler

### Backend
- **.NET 9.0**
- **ASP.NET Core Web API**
- **Entity Framework Core 9.0**
- **PostgreSQL**
- **JWT Authentication**
- **BCrypt.Net** (Şifre hash)

### Frontend
- **.NET 9.0 WinForms**
- **Modern UI/UX Design**

### Araçlar
- **pgAdmin 4** (PostgreSQL yönetimi)
- **Swagger UI** (API dokümantasyonu)

---

## 📦 Kurulum

### 1. Gereksinimler

- **.NET 9.0 SDK** ([İndir](https://dotnet.microsoft.com/download))
- **PostgreSQL 15+** ([İndir](https://www.postgresql.org/download/))
- **pgAdmin 4** (Opsiyonel)
- **Visual Studio 2022** veya **VS Code**

### 2. Veritabanı Kurulumu

PostgreSQL kurulumundan sonra:

1. **pgAdmin 4** açın
2. Yeni bir veritabanı oluşturun:
   - Database Name: `apartaman_db`
   - Owner: `postgres`
3. Veritabanı şifresi: `postgres` (varsayılan)

### 3. Proje Klonlama

```bash
# Projeyi klonlayın (veya ZIP olarak indirin)
git clone <repo-url>
cd ApartmanOtomasyonu
```

### 4. Paketleri Yükleme

```bash
# Solution restore
dotnet restore ApartmanOtomasyonu.sln
```

### 5. Veritabanı Migration

```bash
# Migration'ları uygula
dotnet ef database update --project ApartmanOtomasyonu.Infrastructure --startup-project ApartmanOtomasyonu.Api
```

Bu komut:
- ✅ `apartman` schema'sını oluşturur
- ✅ Tüm tabloları oluşturur
- ✅ Varsayılan Admin kullanıcısını ekler

---

## 🚀 Çalıştırma

### API Çalıştırma

```bash
# Proje ana dizininde
cd "C:\Users\The Coder Farmer\Desktop\ApartmanOtomasyonu"

# API'yi başlat
dotnet run --project ApartmanOtomasyonu.Api\ApartmanOtomasyonu.Api.csproj
```

**API URL'leri:**
- HTTP: `http://localhost:5148`
- HTTPS: `https://localhost:7117`
- Swagger UI: `http://localhost:5148/swagger`

### WinForms Uygulaması Çalıştırma

Yeni bir PowerShell penceresi açın:

```bash
# Proje ana dizininde
cd "C:\Users\The Coder Farmer\Desktop\ApartmanOtomasyonu"

# WinForms uygulamasını başlat
dotnet run --project ApartmanOtomasyonu.WinForms\ApartmanOtomasyonu.WinForms.csproj
```

**Uygulama otomatik olarak açılacak.**

---

## 👥 Kullanıcı Rolleri

Sistemde 4 farklı kullanıcı rolü bulunmaktadır:

| Rol | Açıklama | Register Edilebilir mi? |
|-----|----------|-------------------------|
| **👑 Admin** | Sistem yöneticisi, tüm yetkiler | ❌ Hayır (Seed ile eklenir) |
| **👔 Yönetici (Manager)** | Site yöneticisi, daire işlemleri | ✅ Evet |
| **🏠 Ev Sahibi (Owner)** | Daire sahibi | ✅ Evet |
| **🔑 Kiracı (Tenant)** | Daire kiracısı | ✅ Evet |

---

## 🔐 Varsayılan Admin Hesabı

Sistem ilk çalıştırıldığında otomatik olarak bir Admin hesabı oluşturulur:

### Admin Giriş Bilgileri

```
📧 E-Posta: admin@apartman.local
🔒 Şifre:    Admin123!
```

**NOT:** İlk girişten sonra şifrenizi değiştirmeniz önerilir.

---

## 📡 API Kullanımı

### Endpoint'ler

#### 🔓 Authentication

**1. Login**
```http
POST /api/Auth/login
Content-Type: application/json

{
  "email": "admin@apartman.local",
  "password": "Admin123!"
}
```

**Response:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIs...",
  "id": 1,
  "fullName": "System Admin",
  "email": "admin@apartman.local",
  "role": "Admin"
}
```

**2. Register**
```http
POST /api/Auth/register
Content-Type: application/json

{
  "fullName": "Ahmet Yılmaz",
  "email": "ahmet@example.com",
  "password": "Sifre123!",
  "role": 2
}
```

**Role Değerleri:**
- `1` = Admin (❌ Register edilemez)
- `2` = Manager
- `3` = Owner
- `4` = Tenant

**3. Me (Kullanıcı Bilgileri)**
```http
GET /api/Auth/me
Authorization: Bearer {token}
```

### Swagger UI ile Test

1. Tarayıcıda `http://localhost:5148/swagger` açın
2. **Authorize** butonuna tıklayın
3. Token'ı şu formatta girin: `Bearer {your_token_here}`
4. Endpoint'leri test edin

---

## 💾 Veritabanı

### Connection String

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=apartaman_db;Username=postgres;Password=postgres"
  }
}
```

**Konum:** `ApartmanOtomasyonu.Api/appsettings.json`

### Schema ve Tablolar

**Schema:** `apartman`

**Tablolar:**
- `apartman."Users"` - Kullanıcılar
- `public."Apartments"` - Apartmanlar
- `public."Units"` - Daireler
- `public."Charges"` - Aidat/Borçlar
- `public."Payments"` - Ödemeler
- `public."Tickets"` - Talepler
- `public."Announcements"` - Duyurular

### pgAdmin Kontrol Sorguları

```sql
-- Tüm kullanıcıları listele
SELECT * FROM apartman."Users";

-- Kullanıcı sayısı
SELECT COUNT(*) FROM apartman."Users";

-- Rollere göre dağılım
SELECT "Role", COUNT(*) 
FROM apartman."Users" 
GROUP BY "Role";
```

---

## 📁 Proje Yapısı

```
ApartmanOtomasyonu/
├── ApartmanOtomasyonu.Domain/          # Domain katmanı (Entities, Enums)
├── ApartmanOtomasyonu.Application/     # Uygulama katmanı (Services, DTOs, Interfaces)
├── ApartmanOtomasyonu.Infrastructure/  # Infrastructure (EF, Repositories, JWT)
│   ├── Migrations/                     # EF Migration'lar
│   ├── Persistence/                    # DbContext, Seeder
│   └── Security/                       # JWT Token Generator
├── ApartmanOtomasyonu.Api/            # Web API
│   ├── Controllers/                    # API Controller'lar
│   ├── Properties/                     # Launch settings
│   └── appsettings.json               # Konfigürasyon
├── ApartmanOtomasyonu.WinForms/       # WinForms UI
│   ├── LoginForm.cs                    # Giriş ekranı
│   ├── RegisterForm.cs                 # Kayıt ekranı
│   ├── *DashboardForm.cs              # Dashboard formları
│   ├── ApiClient.cs                    # API iletişim
│   └── Session.cs                      # Session yönetimi
└── ApartmanOtomasyonu.sln             # Solution dosyası
```

---

## 🎨 Ekran Görüntüleri

### Login Ekranı
- Modern, büyük form (600x700px)
- Emoji ikonlar
- Hover efektleri
- Koyu renk şeması

### Register Ekranı
- Role özel renkler
- Gerçek zamanlı validasyon
- Progress indicator
- 3 adımlı kayıt süreci

### Dashboard'lar
- Role özel renkli header
- Çıkış onay dialog'u
- Modern panel tasarımı
- 1000x700px geniş ekran

---

## 🐛 Sorun Giderme

### 1. Migration Hatası

```bash
# Migration geçmişini temizle
dotnet ef database drop --project ApartmanOtomasyonu.Infrastructure --startup-project ApartmanOtomasyonu.Api

# Yeniden oluştur
dotnet ef database update --project ApartmanOtomasyonu.Infrastructure --startup-project ApartmanOtomasyonu.Api
```

### 2. Build Hatası

```bash
# Clean ve rebuild
dotnet clean ApartmanOtomasyonu.sln
dotnet build ApartmanOtomasyonu.sln
```

### 3. API Bağlantı Hatası

WinForms `ApiClient.cs` dosyasında `baseUrl` kontrol edin:
```csharp
_client = new HttpClient { BaseAddress = new Uri("http://localhost:5148/") };
```

---

## 📝 Geliştirme Notları

### Sprint 1 - Tamamlanan Özellikler
- ✅ Clean Architecture altyapısı
- ✅ JWT Authentication
- ✅ PostgreSQL entegrasyonu
- ✅ Login/Register akışı
- ✅ Role-based authorization
- ✅ Modern WinForms UI
- ✅ API CRUD operations foundation

### Sprint 2 - Tamamlanan Özellikler
- ✅ Daire yönetimi (CRUD)
- ✅ Aidat/borç takibi
- ✅ Ödeme işlemleri
- ✅ Duyuru sistemi
- ✅ Talep/ticket yönetimi
- ✅ Rol bazlı dashboard'lar
- ✅ Kiracı talebi sistemi (Owner)
- ✅ Talep durumu güncelleme (Manager)

---

## 📋 Rol Detayları

### 1. Admin (Sistem Admini)
- Sistemin teknik yönetiminden sorumlu
- Bina/site tanımları, bloklar, daireler oluşturur
- Manager kullanıcılarını oluşturur ve yetki verir
- Tüm kullanıcıları yönetir (CRUD)
- Sistem loglarını görüntüler
- Günlük apartman işleriyle uğraşmaz

### 2. Manager (Apartman/Site Yöneticisi)
- Günlük operasyonun yöneticisi
- Daire-kişi eşleştirmesi yapar (ev sahibi/kiracı ataması)
- Aidat/borç tahakkuk eder
- Gider girişi ve ödeme takibi yapar
- Duyuru yayınlar
- Arıza/şikayet taleplerini yönetir ve durumlarını günceller
- Ödeme kontrolü (dekont onayı) yapar

### 3. Owner (Ev Sahibi / Malik)
- Sadece kendi dairelerini görür ve yönetir
- Dairelerine ait borç/ödeme geçmişini görür
- Aidat ödemesi yapabilir
- Dairesi için kiracı ekleme/çıkarma talebi başlatır
- Duyuruları görür
- Arıza/istek bildirimi açar

### 4. Tenant (Kiracı)
- Sadece oturduğu daireyi görür
- Aidat/borç görüntüleme ve ödeme yapar
- Arıza/istek bildirimi açar
- Duyuruları görür
- Daire sahipliği veya başka kullanıcı ekleme gibi işlemlere erişemez

---

## 👨‍💻 Geliştirici

**Proje:** Apartman Otomasyonu  
**Versiyon:** 1.0 - Sprint 1  
**Tarih:** Aralık 2025  
**Framework:** .NET 9.0  

---

## 📄 Lisans

Bu proje eğitim amaçlı geliştirilmiştir.

---

## 🆘 Hızlı Başlangıç Komutları

```bash
# 1. Veritabanı güncelle
dotnet ef database update --project ApartmanOtomasyonu.Infrastructure --startup-project ApartmanOtomasyonu.Api

# 2. API çalıştır (Terminal 1)
dotnet run --project ApartmanOtomasyonu.Api\ApartmanOtomasyonu.Api.csproj

# 3. WinForms çalıştır (Terminal 2)
dotnet run --project ApartmanOtomasyonu.WinForms\ApartmanOtomasyonu.WinForms.csproj

# 4. Swagger aç (Tarayıcı)
http://localhost:5148/swagger
```

**Admin Login:**
- Email: `admin@apartman.local`
- Şifre: `Admin123!`

---

**🎉 Başarılar Dileriz!**
#   A p a r t m a n O t o m a s y o n u  
 
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using ApartmanOtomasyonu.Application.DTOs.Auth;
using System.Windows.Forms;

namespace ApartmanOtomasyonu.WinForms
{
    public class ApiClient
    {
        private readonly HttpClient _client;
        private const string BaseUrl = "http://localhost:5148/"; // API HTTP Port

        private static ApiClient? _instance;
        public static ApiClient Instance => _instance ??= new ApiClient();

        private ApiClient()
        {
            _client = new HttpClient { BaseAddress = new Uri(BaseUrl) };
            _client.Timeout = TimeSpan.FromSeconds(30);
        }

        public void SetToken(string? token)
        {
            if (!string.IsNullOrEmpty(token))
            {
                _client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }
            else
            {
                _client.DefaultRequestHeaders.Authorization = null;
            }
        }

        #region Auth

        public async Task<AuthResponseDto?> LoginAsync(LoginDto loginDto)
        {
            try
            {
                var response = await _client.PostAsJsonAsync("api/auth/login", loginDto);
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<AuthResponseDto>();
                }
                var error = await response.Content.ReadAsStringAsync();
                MessageBox.Show($"Giriş Başarısız: {error}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Bağlantı Hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public async Task<bool> RegisterAsync(RegisterDto registerDto)
        {
            try
            {
                var response = await _client.PostAsJsonAsync("api/auth/register", registerDto);
                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Kayıt Başarısız: {error}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Bağlantı Hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public async Task<(bool Success, string Message)> ForgotPasswordAsync(string email)
        {
            try
            {
                var response = await _client.PostAsJsonAsync("api/auth/forgot-password", new { Email = email });
                var content = await response.Content.ReadAsStringAsync();
                
                if (response.IsSuccessStatusCode)
                {
                    return (true, "Şifre sıfırlama kodu e-posta adresinize gönderildi.");
                }
                
                return (false, content.Contains("Message") 
                    ? System.Text.Json.JsonDocument.Parse(content).RootElement.GetProperty("Message").GetString() ?? "Hata oluştu"
                    : content);
            }
            catch (Exception ex)
            {
                return (false, $"Bağlantı hatası: {ex.Message}");
            }
        }

        public async Task<(bool Success, string Message)> VerifyResetCodeAsync(string email, string code)
        {
            try
            {
                var response = await _client.PostAsJsonAsync("api/auth/verify-reset-code", new { Email = email, Code = code });
                var content = await response.Content.ReadAsStringAsync();
                
                if (response.IsSuccessStatusCode)
                {
                    return (true, "Kod doğrulandı");
                }
                
                return (false, content.Contains("Message")
                    ? System.Text.Json.JsonDocument.Parse(content).RootElement.GetProperty("Message").GetString() ?? "Hata oluştu"
                    : content);
            }
            catch (Exception ex)
            {
                return (false, $"Bağlantı hatası: {ex.Message}");
            }
        }

        public async Task<(bool Success, string Message)> ResetPasswordAsync(string email, string code, string newPassword)
        {
            try
            {
                var response = await _client.PostAsJsonAsync("api/auth/reset-password", new { Email = email, Code = code, NewPassword = newPassword });
                var content = await response.Content.ReadAsStringAsync();
                
                if (response.IsSuccessStatusCode)
                {
                    return (true, "Şifreniz başarıyla güncellendi.");
                }
                
                return (false, content.Contains("Message")
                    ? System.Text.Json.JsonDocument.Parse(content).RootElement.GetProperty("Message").GetString() ?? "Hata oluştu"
                    : content);
            }
            catch (Exception ex)
            {
                return (false, $"Bağlantı hatası: {ex.Message}");
            }
        }

        #endregion

        #region Apartments

        public async Task<List<ApartmentDto>?> GetApartmentsAsync()
        {
            try
            {
                return await _client.GetFromJsonAsync<List<ApartmentDto>>("api/apartments");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Apartman listesi alınamadı: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public async Task<ApartmentDto?> CreateApartmentAsync(CreateApartmentRequest request)
        {
            try
            {
                var response = await _client.PostAsJsonAsync("api/apartments", request);
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<ApartmentDto>();
                }
                var error = await response.Content.ReadAsStringAsync();
                MessageBox.Show($"Apartman oluşturulamadı: {error}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        #endregion

        #region Units

        public async Task<List<UnitDto>?> GetUnitsAsync()
        {
            try
            {
                return await _client.GetFromJsonAsync<List<UnitDto>>("api/apartments/units");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Daire listesi alınamadı: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public async Task<List<UnitDto>?> GetUnitsByUserIdAsync(long userId, string role)
        {
            try
            {
                string endpoint = role == "Owner" 
                    ? $"api/apartments/units/owner/{userId}" 
                    : $"api/apartments/units/tenant/{userId}";
                return await _client.GetFromJsonAsync<List<UnitDto>>(endpoint);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Daireler alınamadı: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public async Task<UnitDto?> CreateUnitAsync(CreateUnitRequest request)
        {
            try
            {
                var response = await _client.PostAsJsonAsync("api/apartments/units", request);
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<UnitDto>();
                }
                var error = await response.Content.ReadAsStringAsync();
                MessageBox.Show($"Daire oluşturulamadı: {error}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public async Task<bool> AssignUserToUnitAsync(long unitId, long userId, string role)
        {
            try
            {
                string endpoint = role == "Owner"
                    ? $"api/apartments/units/{unitId}/owner/{userId}"
                    : $"api/apartments/units/{unitId}/tenant/{userId}";
                var response = await _client.PostAsync(endpoint, null);
                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Atama yapılamadı: {error}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        #endregion

        #region Charges (Aidat/Borç)

        public async Task<List<ChargeDto>?> GetChargesAsync()
        {
            try
            {
                return await _client.GetFromJsonAsync<List<ChargeDto>>("api/finance/charges");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Aidatlar alınamadı: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public async Task<List<ChargeDto>?> GetChargesByUnitAsync(long unitId, string? type = null)
        {
            try
            {
                string url = $"api/finance/charges/unit/{unitId}";
                if (!string.IsNullOrEmpty(type))
                    url += $"?type={type}";
                    
                return await _client.GetFromJsonAsync<List<ChargeDto>>(url);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Aidatlar alınamadı: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public async Task<ChargeDto?> CreateChargeAsync(CreateChargeRequest request)
        {
            try
            {
                var response = await _client.PostAsJsonAsync("api/finance/charges", request);
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<ChargeDto>();
                }
                var error = await response.Content.ReadAsStringAsync();
                MessageBox.Show($"Aidat oluşturulamadı: {error}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        #endregion

        #region Payments

        public async Task<List<PaymentDto>?> GetPaymentsAsync()
        {
            try
            {
                return await _client.GetFromJsonAsync<List<PaymentDto>>("api/finance/payments");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ödemeler alınamadı: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public async Task<List<PaymentDto>?> GetPaymentsByUnitAsync(long unitId)
        {
            try
            {
                return await _client.GetFromJsonAsync<List<PaymentDto>>($"api/finance/payments/unit/{unitId}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ödemeler alınamadı: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public async Task<List<PaymentDto>?> GetPaymentsByUserAsync(long userId)
        {
            try
            {
                return await _client.GetFromJsonAsync<List<PaymentDto>>($"api/finance/payments/user/{userId}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ödemeler alınamadı: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public async Task<PaymentDto?> CreatePaymentAsync(CreatePaymentRequest request)
        {
            try
            {
                var response = await _client.PostAsJsonAsync("api/finance/payments", request);
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<PaymentDto>();
                }
                var errorJson = await response.Content.ReadAsStringAsync();
                var errorMessage = errorJson;
                try {
                    var errObj = System.Text.Json.JsonSerializer.Deserialize<System.Text.Json.JsonElement>(errorJson);
                    if (errObj.TryGetProperty("message", out var msg)) errorMessage = msg.GetString();
                    else if (errObj.TryGetProperty("Message", out var msg2)) errorMessage = msg2.GetString();
                } catch { }

                MessageBox.Show($"Ödeme kaydedilemedi: {errorMessage}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        #endregion

        #region Announcements

        public async Task<List<AnnouncementDto>?> GetAnnouncementsAsync()
        {
            try
            {
                return await _client.GetFromJsonAsync<List<AnnouncementDto>>("api/announcements");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Duyurular alınamadı: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public async Task<AnnouncementDto?> CreateAnnouncementAsync(CreateAnnouncementRequest request)
        {
            try
            {
                var response = await _client.PostAsJsonAsync("api/announcements", request);
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<AnnouncementDto>();
                }
                var error = await response.Content.ReadAsStringAsync();
                MessageBox.Show($"Duyuru oluşturulamadı: {error}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        #endregion

        #region Tickets

        public async Task<List<TicketDto>?> GetTicketsAsync()
        {
            try
            {
                return await _client.GetFromJsonAsync<List<TicketDto>>("api/tickets");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Talepler alınamadı: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public async Task<List<TicketDto>?> GetTicketsByUnitAsync(long unitId)
        {
            try
            {
                return await _client.GetFromJsonAsync<List<TicketDto>>($"api/tickets/unit/{unitId}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Talepler alınamadı: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public async Task<List<TicketDto>?> GetTicketsByUserAsync(long userId)
        {
            try
            {
                return await _client.GetFromJsonAsync<List<TicketDto>>($"api/tickets/user/{userId}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Talepler alınamadı: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public async Task<TicketDto?> CreateTicketAsync(CreateTicketRequest request)
        {
            try
            {
                var response = await _client.PostAsJsonAsync("api/tickets", request);
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<TicketDto>();
                }
                var error = await response.Content.ReadAsStringAsync();
                MessageBox.Show($"Talep oluşturulamadı: {error}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public async Task<bool> UpdateTicketStatusAsync(long ticketId, string status)
        {
            try
            {
                var response = await _client.PutAsJsonAsync($"api/tickets/{ticketId}/status", new { Status = status });
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        #endregion

        #region Users

        public async Task<List<UserDto>?> GetUsersAsync()
        {
            try
            {
                return await _client.GetFromJsonAsync<List<UserDto>>("api/users");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Kullanıcılar alınamadı: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public async Task<List<UserDto>?> GetUsersByRoleAsync(string role)
        {
            try
            {
                return await _client.GetFromJsonAsync<List<UserDto>>($"api/users/role/{role}");
            }
            catch
            {
                return null;
            }
        }

        #endregion

        #region Contracts (Sözleşmeler)

        public async Task<List<ContractDto>?> GetContractsAsync()
        {
            try
            {
                return await _client.GetFromJsonAsync<List<ContractDto>>("api/contracts");
            }
            catch
            {
                return null;
            }
        }

        public async Task<List<ContractDto>?> GetContractsByUnitAsync(long unitId)
        {
            try
            {
                return await _client.GetFromJsonAsync<List<ContractDto>>($"api/contracts/unit/{unitId}");
            }
            catch
            {
                return null;
            }
        }

        public async Task<ContractDto?> CreateContractAsync(CreateContractRequest request)
        {
            try
            {
                var response = await _client.PostAsJsonAsync("api/contracts", request);
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<ContractDto>();
                }
                var error = await response.Content.ReadAsStringAsync();
                MessageBox.Show($"Sözleşme oluşturulamadı: {error}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public async Task<bool> ApprovePaymentAsync(long paymentId)
        {
            try
            {
                var response = await _client.PostAsync($"api/finance/payments/{paymentId}/approve", null);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ödeme onaylanamadı: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public async Task<bool> ApproveContractAsync(long contractId)
        {
            try
            {
                var response = await _client.PutAsync($"api/contracts/{contractId}/approve", null);
                if (response.IsSuccessStatusCode)
                    return true;

                var error = await response.Content.ReadAsStringAsync();
                MessageBox.Show($"Sözleşme onaylanamadı: {error}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public async Task<bool> DeactivateContractAsync(long contractId)
        {
            try
            {
                var response = await _client.PutAsync($"api/contracts/{contractId}/deactivate", null);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Sözleşme iptal edilemedi: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        #endregion

        #region Unit Assignment

        public async Task<bool> AssignOwnerToUnitAsync(long unitId, long ownerId)
        {
            try
            {
                var response = await _client.PostAsync($"api/apartments/units/{unitId}/owner/{ownerId}", null);
                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Ev sahibi atanamadı: {error}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public async Task<bool> AssignTenantToUnitAsync(long unitId, long tenantId)
        {
            try
            {
                var response = await _client.PostAsync($"api/apartments/units/{unitId}/tenant/{tenantId}", null);
                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Kiracı atanamadı: {error}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public async Task<bool> RemoveOwnerFromUnitAsync(long unitId)
        {
            try
            {
                var response = await _client.DeleteAsync($"api/apartments/units/{unitId}/owner");
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> RemoveTenantFromUnitAsync(long unitId)
        {
            try
            {
                var response = await _client.DeleteAsync($"api/apartments/units/{unitId}/tenant");
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        #endregion

        #region Admin

        public async Task<List<AdminUserDto>?> GetAllUsersAdminAsync()
        {
            try
            {
                return await _client.GetFromJsonAsync<List<AdminUserDto>>("api/admin/users");
            }
            catch
            {
                return null;
            }
        }

        public async Task<AdminUserDto?> CreateUserAsync(CreateAdminUserRequest request)
        {
            try
            {
                var response = await _client.PostAsJsonAsync("api/admin/users", request);
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<AdminUserDto>();
                }
                var error = await response.Content.ReadAsStringAsync();
                MessageBox.Show($"Kullanıcı oluşturulamadı: {error}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public async Task<bool> UpdateUserAsync(long userId, UpdateAdminUserRequest request)
        {
            try
            {
                var response = await _client.PutAsJsonAsync($"api/admin/users/{userId}", request);
                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Kullanıcı güncellenemedi: {error}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public async Task<bool> DeleteUserAsync(long userId)
        {
            try
            {
                var response = await _client.DeleteAsync($"api/admin/users/{userId}");
                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Kullanıcı silinemedi: {error}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public async Task<List<PendingUserDto>?> GetPendingUsersAsync()
        {
            try
            {
                return await _client.GetFromJsonAsync<List<PendingUserDto>>("api/users/pending");
            }
            catch
            {
                return null;
            }
        }

        public async Task<bool> ApproveUserAsync(long userId)
        {
            try
            {
                var response = await _client.PostAsync($"api/users/{userId}/approve", null);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> RejectUserAsync(long userId)
        {
            try
            {
                var response = await _client.PostAsync($"api/users/{userId}/reject", null);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<SystemLogDto>?> GetLogsAsync(int take = 100)
        {
            try
            {
                return await _client.GetFromJsonAsync<List<SystemLogDto>>($"api/admin/logs?take={take}");
            }
            catch
            {
                return null;
            }
        }

        public async Task<AdminStatsDto?> GetAdminStatsAsync()
        {
            try
            {
                return await _client.GetFromJsonAsync<AdminStatsDto>("api/admin/stats");
            }
            catch
            {
                return null;
            }
        }

        public async Task<List<AdminContractDto>?> GetAllContractsAdminAsync()
        {
            try
            {
                return await _client.GetFromJsonAsync<List<AdminContractDto>>("api/admin/contracts");
            }
            catch
            {
                return null;
            }
        }

        public async Task<bool> DeleteContractAsync(long contractId)
        {
            try
            {
                var response = await _client.DeleteAsync($"api/admin/contracts/{contractId}");
                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Sözleşme silinemedi: {error}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public async Task<List<ContractDto>?> GetMyInvitesAsync()
        {
            try
            {
                return await _client.GetFromJsonAsync<List<ContractDto>>("api/contracts/my-invites");
            }
            catch
            {
                return null;
            }
        }

        public async Task<bool> AcceptContractInviteAsync(long contractId)
        {
            try
            {
                var response = await _client.PostAsync($"api/contracts/{contractId}/accept", null);
                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Davet kabul edilemedi: {error}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        #endregion
    }

    #region DTOs

    public class ApartmentDto
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Address { get; set; }
        public int BlockCount { get; set; }
        public int TotalFloors { get; set; }
        public int UnitsPerFloor { get; set; }
    }

    public class CreateApartmentRequest
    {
        public string Name { get; set; } = string.Empty;
        public string? Address { get; set; }
        public int BlockCount { get; set; }
        public int TotalFloors { get; set; }
        public int UnitsPerFloor { get; set; }
    }

    public class UnitDto
    {
        public long Id { get; set; }
        public long ApartmentId { get; set; }
        public string ApartmentName { get; set; } = string.Empty;
        public string Block { get; set; } = string.Empty;
        public string Floor { get; set; } = string.Empty;
        public string DoorNo { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public long? OwnerId { get; set; }
        public string? OwnerName { get; set; }
        public long? TenantId { get; set; }
        public string? TenantName { get; set; }
        public string? TenantPhone { get; set; }
        public bool IsEmpty { get; set; }
        public decimal? MonthlyRent { get; set; }
        public DateTime? ContractStartDate { get; set; }
        public DateTime? ContractEndDate { get; set; }
    }

    public class CreateUnitRequest
    {
        public long ApartmentId { get; set; }
        public string Block { get; set; } = string.Empty;
        public string Floor { get; set; } = string.Empty;
        public string DoorNo { get; set; } = string.Empty;
        public string Type { get; set; } = "2+1";
    }

    public class ChargeDto
    {
        public long Id { get; set; }
        public long UnitId { get; set; }
        public string UnitInfo { get; set; } = string.Empty;
        public int Type { get; set; }
        public decimal Amount { get; set; }
        public DateTime DueDate { get; set; }
        public string Description { get; set; } = string.Empty;
        public bool IsPaid { get; set; }
    }

    public class CreateChargeRequest
    {
        public long UnitId { get; set; }
        public int Type { get; set; }
        public decimal Amount { get; set; }
        public DateTime DueDate { get; set; }
        public string Description { get; set; } = string.Empty;
    }

    public class PaymentDto
    {
        public long Id { get; set; }
        public long UnitId { get; set; }
        public string UnitInfo { get; set; } = string.Empty;
        public string TenantName { get; set; } = string.Empty;
        public long? ChargeId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public int Status { get; set; }
        public string Method { get; set; } = string.Empty;
        public long? PaidByUserId { get; set; }
    }

    public class CreatePaymentRequest
    {
        public long UnitId { get; set; }
        public long? ChargeId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string Method { get; set; } = "Nakit";
        public long? PaidByUserId { get; set; }
    }

    public class AnnouncementDto
    {
        public long Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public long? ApartmentId { get; set; }
        public long CreatedByUserId { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
    }

    public class CreateAnnouncementRequest
    {
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public long? ApartmentId { get; set; }
    }

    public class TicketDto
    {
        public long Id { get; set; }
        public long UnitId { get; set; }
        public string UnitInfo { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Status { get; set; }
        public long CreatedByUserId { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
    }

    public class CreateTicketRequest
    {
        public long UnitId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

    public class UserDto
    {
        public long Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string Role { get; set; } = string.Empty;
    }

    public class ContractDto
    {
        public long Id { get; set; }
        public long UnitId { get; set; }
        public string UnitInfo { get; set; } = string.Empty;
        public long OwnerId { get; set; }
        public string OwnerName { get; set; } = string.Empty;
        public long TenantId { get; set; }
        public string TenantName { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal MonthlyRent { get; set; }
        public decimal MonthlyDues { get; set; }
        public decimal TotalMonthly { get; set; }
        public decimal Deposit { get; set; }
        public int PaymentDay { get; set; }
        public string? Notes { get; set; }
        public int Status { get; set; }
        public bool IsActive { get; set; }
        public bool IsApproved { get; set; }
    }

    public class CreateContractRequest
    {
        public long UnitId { get; set; }
        public long TenantId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal MonthlyRent { get; set; }
        public decimal MonthlyDues { get; set; }
        public decimal Deposit { get; set; }
        public int PaymentDay { get; set; } = 1;
        public string? Notes { get; set; }
        public bool IsApproved { get; set; } = false;
    }

    // Admin DTOs
    public class AdminUserDto
    {
        public long Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset? UpdatedAt { get; set; }
    }

    public class CreateAdminUserRequest
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public int Role { get; set; } // 0=Admin, 1=Manager, 2=Owner, 3=Tenant
    }

    public class UpdateAdminUserRequest
    {
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public int? Role { get; set; }
    }

    public class SystemLogDto
    {
        public long Id { get; set; }
        public long? UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string EntityType { get; set; } = string.Empty;
        public long? EntityId { get; set; }
        public string? OldValue { get; set; }
        public string? NewValue { get; set; }
        public string? Description { get; set; }
        public string? IpAddress { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
    }

    public class AdminStatsDto
    {
        public int TotalUsers { get; set; }
        public int AdminCount { get; set; }
        public int ManagerCount { get; set; }
        public int OwnerCount { get; set; }
        public int TenantCount { get; set; }
        public int TotalUnits { get; set; }
        public int OccupiedUnits { get; set; }
        public int EmptyUnits { get; set; }
        public int ActiveContracts { get; set; }
        public int InactiveContracts { get; set; }
    }

    public class AdminContractDto
    {
        public long Id { get; set; }
        public long UnitId { get; set; }
        public string UnitInfo { get; set; } = string.Empty;
        public long OwnerId { get; set; }
        public string OwnerName { get; set; } = string.Empty;
        public long TenantId { get; set; }
        public string TenantName { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal MonthlyRent { get; set; }
        public decimal MonthlyDues { get; set; }
        public decimal Deposit { get; set; }
        public int PaymentDay { get; set; }
        public string? Notes { get; set; }
        public bool IsActive { get; set; }
        public int Status { get; set; }
        public bool IsApproved { get; set; }
    }

    public class PendingUserDto
    {
        public long Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string Role { get; set; } = string.Empty;
        public DateTimeOffset CreatedAt { get; set; }
        public bool IsApproved { get; set; }
    }

    #endregion
}

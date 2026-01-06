using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace ApartmanOtomasyonu.WinForms.Services
{
    public class ApiService
    {
        private readonly HttpClient _client;
        private string? _token;

        public ApiService()
        {
            _client = new HttpClient { BaseAddress = new Uri("http://localhost:5148/") };
        }

        public async Task<string?> LoginAsync(string email, string password)
        {
            try
            {
                var response = await _client.PostAsJsonAsync("api/Auth/login", new { Email = email, Password = password });
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
                    _token = result?.Token;
                    // Add header for future requests
                    if (_token != null)
                        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _token);
                    
                    return _token;
                }
            }
            catch (Exception ex)
            {
                // Log error
            }
            return null;
        }
        
        public async Task<bool> RegisterAsync(string fullName, string email, string password, string phone, int role)
        {
            var data = new 
            {
                FullName = fullName,
                Email = email,
                Password = password,
                Phone = phone,
                Role = role
            };

            var response = await _client.PostAsJsonAsync("api/Auth/register", data);
            return response.IsSuccessStatusCode;
        }

        // Generic GET
        public async Task<T?> GetAsync<T>(string endpoint)
        {
            return await _client.GetFromJsonAsync<T>(endpoint);
        }

        // Generic POST
        public async Task<bool> PostAsync<T>(string endpoint, T data)
        {
            var response = await _client.PostAsJsonAsync(endpoint, data);
            return response.IsSuccessStatusCode;
        }
        public void SetToken(string token)
        {
            _token = token;
            _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _token);
        }
    }

    public class LoginResponse
    {
        public string Token { get; set; } = string.Empty;
    }
}

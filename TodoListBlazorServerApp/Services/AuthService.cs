using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using TodoList.Models;

namespace TodoListBlazorServerApp.Services
{
    public class AuthService : IAuthService
    {
        public readonly HttpClient _httpClient;

        public readonly ILocalStorageService _localStorage;

        public readonly AuthenticationStateProvider _authenticationStateProvider;

        public AuthService(HttpClient httpClient, AuthenticationStateProvider authenticationStateProvider, ILocalStorageService localStorage) 
        {
            _httpClient = httpClient;
            _authenticationStateProvider = authenticationStateProvider;
            _localStorage = localStorage;
        }

        public async Task<LoginResponse> Login(LoginRequest loginRequest)
        {
            // 1. Gửi request đến API
            var result = await _httpClient.PostAsJsonAsync("/api/login", loginRequest);
            var content = await result.Content.ReadAsStringAsync();
            // 2. Đọc response
            var loginResponse = JsonSerializer.Deserialize<LoginResponse>(content, new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            });

            if (!result.IsSuccessStatusCode)
            {
                return loginResponse;
            }

            // 3. ✅ Lưu Token vào LocalStorage của browser
            await _localStorage.SetItemAsync("authToken", loginResponse.Token);

            // 4. ✅ Báo cho Blazor biết user đã đăng nhập
            ((ApiAuthenticationStateProvider)_authenticationStateProvider).MarkUserAsAuthenticated(loginRequest.UserName);

            // 5. ✅ Gán Token vào HttpClient header cho các request sau
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", loginResponse.Token);
            return loginResponse;
        }

        public async Task Logout()
        {
            await _localStorage.RemoveItemAsync("authToken");
            ((ApiAuthenticationStateProvider)_authenticationStateProvider).MarkUserAsLoggedOut();
            // Xóa Authorization header
            _httpClient.DefaultRequestHeaders.Authorization = null;
        }
    }
}

using System.Net.Http.Json;
using Blazored.LocalStorage;

namespace FocusNest.Components.Services
{
    public class AuthService
    {
        private readonly AuthenticatedHttpClient _httpClient;
        private readonly ILocalStorageService _localStorage;

        public AuthService(AuthenticatedHttpClient httpClient, ILocalStorageService localStorage)
        {
            _httpClient = httpClient;
            _localStorage = localStorage;
        }

        public event Action<bool>? AuthenticationStateChanged;

        public async Task<bool> IsAuthenticatedAsync()
        {
            try
            {
                var token = await _localStorage.GetItemAsync<string>("authToken");
                if (string.IsNullOrEmpty(token))
                {
                    return false;
                }

                // Try to validate the token by making a request to a protected endpoint
                // or check if the token is still valid
                var user = await GetCurrentUserAsync();
                if (user == null)
                {
                    // If no user info, clear the invalid token
                    await ClearInvalidTokenAsync();
                    return false;
                }

                return true;
            }
            catch
            {
                // If any error occurs, clear the invalid token and return false
                await ClearInvalidTokenAsync();
                return false;
            }
        }

        private async Task ClearInvalidTokenAsync()
        {
            await _localStorage.RemoveItemAsync("authToken");
            await _localStorage.RemoveItemAsync("user");
            AuthenticationStateChanged?.Invoke(false);
        }

        public async Task<string?> GetTokenAsync()
        {
            return await _localStorage.GetItemAsync<string>("authToken");
        }

        public async Task<AuthResult> SignUpAsync(string username, string email, string password)
        {
            try
            {
                // Clear any existing authentication state before signing up
                await ForceClearAuthAsync();
                
                var userDto = new { Username = username, Email = email, Password = password };
                var response = await _httpClient.PostAsJsonAsync("/api/auth/signup", userDto);
                
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<SignUpResponse>();
                    if (result?.Token != null)
                    {
                        await _localStorage.SetItemAsync("authToken", result.Token);
                        await _localStorage.SetItemAsync("user", result.User);
                        AuthenticationStateChanged?.Invoke(true);
                        return new AuthResult { Success = true, Message = result.Message };
                    }
                }
                
                var errorContent = await response.Content.ReadAsStringAsync();
                return new AuthResult { Success = false, Message = errorContent };
            }
            catch (Exception ex)
            {
                return new AuthResult { Success = false, Message = $"Error: {ex.Message}" };
            }
        }

        public async Task<AuthResult> LoginAsync(string username, string password)
        {
            try
            {
                // Clear any existing authentication state before logging in
                await ForceClearAuthAsync();
                
                var loginDto = new { Username = username, Password = password };
                var response = await _httpClient.PostAsJsonAsync("/api/auth/login", loginDto);
                
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
                    if (result?.Token != null)
                    {
                        await _localStorage.SetItemAsync("authToken", result.Token);
                        await _localStorage.SetItemAsync("user", result.User);
                        AuthenticationStateChanged?.Invoke(true);
                        return new AuthResult { Success = true, Message = result.Message };
                    }
                }
                
                var errorContent = await response.Content.ReadAsStringAsync();
                return new AuthResult { Success = false, Message = errorContent };
            }
            catch (Exception ex)
            {
                return new AuthResult { Success = false, Message = $"Error: {ex.Message}" };
            }
        }

        public async Task LogoutAsync()
        {
            await _localStorage.RemoveItemAsync("authToken");
            await _localStorage.RemoveItemAsync("user");
            AuthenticationStateChanged?.Invoke(false);
        }

        public async Task<UserInfo?> GetCurrentUserAsync()
        {
            try
            {
                var token = await _localStorage.GetItemAsync<string>("authToken");
                if (string.IsNullOrEmpty(token))
                {
                    return null;
                }

                // Try to get user info from the backend to validate the token
                var response = await _httpClient.GetAsync("/api/auth/profile");
                if (response.IsSuccessStatusCode)
                {
                    var userProfile = await response.Content.ReadFromJsonAsync<UserProfile>();
                    if (userProfile != null)
                    {
                        var userInfo = new UserInfo
                        {
                            Id = userProfile.Id,
                            Username = userProfile.Username,
                            Email = userProfile.Email
                        };
                        // Update the stored user info only if the response is successful
                        await _localStorage.SetItemAsync("user", userInfo);
                        return userInfo;
                    }
                }
                
                // If the request fails, clear the invalid token
                await ClearInvalidTokenAsync();
                return null;
            }
            catch
            {
                await ClearInvalidTokenAsync();
                return null;
            }
        }

        // Add a method to force clear authentication state (useful for debugging)
        public async Task ForceClearAuthAsync()
        {
            await _localStorage.RemoveItemAsync("authToken");
            await _localStorage.RemoveItemAsync("user");
            AuthenticationStateChanged?.Invoke(false);
        }

        // Add a method to validate current session and ensure data integrity
        public async Task<bool> ValidateCurrentSessionAsync()
        {
            try
            {
                var token = await _localStorage.GetItemAsync<string>("authToken");
                var storedUser = await _localStorage.GetItemAsync<UserInfo>("user");
                
                if (string.IsNullOrEmpty(token) || storedUser == null)
                {
                    await ForceClearAuthAsync();
                    return false;
                }

                // Verify the token is still valid by calling the backend
                var response = await _httpClient.GetAsync("/api/auth/profile");
                if (!response.IsSuccessStatusCode)
                {
                    await ForceClearAuthAsync();
                    return false;
                }

                var userProfile = await response.Content.ReadFromJsonAsync<UserProfile>();
                if (userProfile == null || userProfile.Id != storedUser.Id)
                {
                    await ForceClearAuthAsync();
                    return false;
                }

                return true;
            }
            catch
            {
                await ForceClearAuthAsync();
                return false;
            }
        }
    }

    public class AuthResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    public class SignUpResponse
    {
        public string Message { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public UserInfo User { get; set; } = new();
    }

    public class LoginResponse
    {
        public string Message { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public UserInfo User { get; set; } = new();
    }

    public class UserInfo
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }

    public class UserProfile
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}

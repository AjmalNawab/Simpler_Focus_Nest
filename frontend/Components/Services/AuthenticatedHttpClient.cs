using Blazored.LocalStorage;
using System.Net.Http.Headers;

namespace FocusNest.Components.Services
{
    public class AuthenticatedHttpClient : HttpClient
    {
        private readonly ILocalStorageService _localStorage;

        public AuthenticatedHttpClient(ILocalStorageService localStorage)
        {
            _localStorage = localStorage;
        }

        public async Task SetAuthHeaderAsync()
        {
            var token = await _localStorage.GetItemAsync<string>("authToken");
            if (!string.IsNullOrEmpty(token))
            {
                DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
            else
            {
                DefaultRequestHeaders.Authorization = null;
            }
        }

        public new async Task<HttpResponseMessage> GetAsync(string? requestUri)
        {
            await SetAuthHeaderAsync();
            return await base.GetAsync(requestUri);
        }

        public new async Task<HttpResponseMessage> PostAsync(string? requestUri, HttpContent? content)
        {
            await SetAuthHeaderAsync();
            return await base.PostAsync(requestUri, content);
        }

        public new async Task<HttpResponseMessage> PutAsync(string? requestUri, HttpContent? content)
        {
            await SetAuthHeaderAsync();
            return await base.PutAsync(requestUri, content);
        }

        public new async Task<HttpResponseMessage> DeleteAsync(string? requestUri)
        {
            await SetAuthHeaderAsync();
            return await base.DeleteAsync(requestUri);
        }
    }
}

using Blazored.LocalStorage;

namespace FocusNest.Components.Services
{
    public class ThemeService
    {
        private readonly ILocalStorageService _localStorage;
        private bool _isDarkMode = false;

        public event Action<bool>? ThemeChanged;

        public bool IsDarkMode => _isDarkMode;

        public ThemeService(ILocalStorageService localStorage)
        {
            _localStorage = localStorage;
        }

        public async Task InitializeAsync()
        {
            try
            {
                var savedTheme = await _localStorage.GetItemAsync<string>("theme");
                if (!string.IsNullOrEmpty(savedTheme))
                {
                    _isDarkMode = savedTheme == "dark";
                }
                else
                {
                    // Default to light mode
                    _isDarkMode = false;
                    await _localStorage.SetItemAsync("theme", "light");
                }
            }
            catch
            {
                _isDarkMode = false;
            }
        }

        public async Task ToggleThemeAsync()
        {
            _isDarkMode = !_isDarkMode;
            await _localStorage.SetItemAsync("theme", _isDarkMode ? "dark" : "light");
            ThemeChanged?.Invoke(_isDarkMode);
        }

        public async Task SetThemeAsync(bool isDark)
        {
            _isDarkMode = isDark;
            await _localStorage.SetItemAsync("theme", _isDarkMode ? "dark" : "light");
            ThemeChanged?.Invoke(_isDarkMode);
        }

        public string GetThemeClass()
        {
            return _isDarkMode ? "dark-theme" : "light-theme";
        }

        public string GetBodyClass()
        {
            return _isDarkMode ? "dark-body" : "light-body";
        }
    }
}

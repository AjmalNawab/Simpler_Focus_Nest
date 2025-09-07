using FocusNest.Components.Models;
using System.Net.Http.Json;

namespace FocusNest.Components.Services
{
    public class PomodoroService
    {
        private readonly AuthenticatedHttpClient _httpClient;
        private PomodoroSettings? _settings;
        private PomodoroSession? _activeSession;

        public event Action<PomodoroSettings>? SettingsChanged;
        public event Action<PomodoroSession>? SessionChanged;

        public PomodoroService(AuthenticatedHttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public PomodoroSettings? Settings => _settings;
        public PomodoroSession? ActiveSession => _activeSession;

        public async Task<PomodoroSettings> GetSettingsAsync()
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<PomodoroSettingsResponse>("api/pomodoro/settings");
                if (response != null)
                {
                    _settings = new PomodoroSettings
                    {
                        Id = response.Id,
                        WorkDurationMinutes = response.WorkDurationMinutes,
                        ShortBreakMinutes = response.ShortBreakMinutes,
                        LongBreakMinutes = response.LongBreakMinutes,
                        SessionsUntilLongBreak = response.SessionsUntilLongBreak,
                        AutoStartBreaks = response.AutoStartBreaks,
                        AutoStartWork = response.AutoStartWork,
                        PlaySounds = response.PlaySounds,
                        ShowNotifications = response.ShowNotifications,
                        CreatedAt = response.CreatedAt,
                        UpdatedAt = response.UpdatedAt
                    };
                    
                    SettingsChanged?.Invoke(_settings);
                    return _settings;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading Pomodoro settings: {ex.Message}");
            }

            // Return default settings if API call fails
            _settings = new PomodoroSettings
            {
                WorkDurationMinutes = 25,
                ShortBreakMinutes = 5,
                LongBreakMinutes = 15,
                SessionsUntilLongBreak = 4,
                AutoStartBreaks = true,
                AutoStartWork = true,
                PlaySounds = true,
                ShowNotifications = true
            };

            return _settings;
        }

        public async Task<bool> UpdateSettingsAsync(PomodoroSettings settings)
        {
            try
            {
                var request = new PomodoroSettingsRequest
                {
                    WorkDurationMinutes = settings.WorkDurationMinutes,
                    ShortBreakMinutes = settings.ShortBreakMinutes,
                    LongBreakMinutes = settings.LongBreakMinutes,
                    SessionsUntilLongBreak = settings.SessionsUntilLongBreak,
                    AutoStartBreaks = settings.AutoStartBreaks,
                    AutoStartWork = settings.AutoStartWork,
                    PlaySounds = settings.PlaySounds,
                    ShowNotifications = settings.ShowNotifications
                };

                var response = await _httpClient.PutAsJsonAsync("api/pomodoro/settings", request);
                
                if (response.IsSuccessStatusCode)
                {
                    var updatedSettings = await response.Content.ReadFromJsonAsync<PomodoroSettingsResponse>();
                    if (updatedSettings != null)
                    {
                        _settings = new PomodoroSettings
                        {
                            Id = updatedSettings.Id,
                            WorkDurationMinutes = updatedSettings.WorkDurationMinutes,
                            ShortBreakMinutes = updatedSettings.ShortBreakMinutes,
                            LongBreakMinutes = updatedSettings.LongBreakMinutes,
                            SessionsUntilLongBreak = updatedSettings.SessionsUntilLongBreak,
                            AutoStartBreaks = updatedSettings.AutoStartBreaks,
                            AutoStartWork = updatedSettings.AutoStartWork,
                            PlaySounds = updatedSettings.PlaySounds,
                            ShowNotifications = updatedSettings.ShowNotifications,
                            CreatedAt = updatedSettings.CreatedAt,
                            UpdatedAt = updatedSettings.UpdatedAt
                        };
                        
                        SettingsChanged?.Invoke(_settings);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating Pomodoro settings: {ex.Message}");
            }

            return false;
        }

        public async Task<PomodoroSession?> GetActiveSessionAsync()
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<PomodoroSessionResponse>("api/pomodoro/sessions/active");
                if (response != null)
                {
                    _activeSession = MapToSession(response);
                    SessionChanged?.Invoke(_activeSession);
                    return _activeSession;
                }
            }
            catch (HttpRequestException ex) when (ex.Message.Contains("404"))
            {
                // No active session found, which is normal
                _activeSession = null;
                SessionChanged?.Invoke(null!);
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading active Pomodoro session: {ex.Message}");
            }

            return null;
        }

        public async Task<PomodoroSession?> CreateSessionAsync(CreatePomodoroSessionRequest request)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/pomodoro/sessions", request);
                
                if (response.IsSuccessStatusCode)
                {
                    var sessionResponse = await response.Content.ReadFromJsonAsync<PomodoroSessionResponse>();
                    if (sessionResponse != null)
                    {
                        _activeSession = MapToSession(sessionResponse);
                        SessionChanged?.Invoke(_activeSession);
                        return _activeSession;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating Pomodoro session: {ex.Message}");
            }

            return null;
        }

        public async Task<bool> UpdateSessionAsync(int sessionId, UpdatePomodoroSessionRequest request)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync($"api/pomodoro/sessions/{sessionId}", request);
                
                if (response.IsSuccessStatusCode)
                {
                    var sessionResponse = await response.Content.ReadFromJsonAsync<PomodoroSessionResponse>();
                    if (sessionResponse != null)
                    {
                        _activeSession = MapToSession(sessionResponse);
                        SessionChanged?.Invoke(_activeSession);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating Pomodoro session: {ex.Message}");
            }

            return false;
        }

        public async Task<bool> CompleteSessionAsync(int sessionId)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"api/pomodoro/sessions/{sessionId}");
                
                if (response.IsSuccessStatusCode)
                {
                    _activeSession = null;
                    SessionChanged?.Invoke(null!);
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error completing Pomodoro session: {ex.Message}");
            }

            return false;
        }

        public async Task<List<PomodoroSession>> GetSessionHistoryAsync(int page = 1, int pageSize = 20)
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<List<PomodoroSessionResponse>>($"api/pomodoro/sessions/history?page={page}&pageSize={pageSize}");
                
                if (response != null)
                {
                    return response.Select(MapToSession).ToList();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading Pomodoro session history: {ex.Message}");
            }

            return new List<PomodoroSession>();
        }

        public async Task<object?> GetStatisticsAsync(DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                var url = "api/pomodoro/statistics";
                var queryParams = new List<string>();
                
                if (fromDate.HasValue)
                    queryParams.Add($"fromDate={fromDate.Value:yyyy-MM-dd}");
                
                if (toDate.HasValue)
                    queryParams.Add($"toDate={toDate.Value:yyyy-MM-dd}");
                
                if (queryParams.Any())
                    url += "?" + string.Join("&", queryParams);

                var response = await _httpClient.GetFromJsonAsync<object>(url);
                return response;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading Pomodoro statistics: {ex.Message}");
            }

            return null;
        }

        private static PomodoroSession MapToSession(PomodoroSessionResponse response)
        {
            return new PomodoroSession
            {
                Id = response.Id,
                CurrentPhase = response.CurrentPhase,
                WorkDurationMinutes = response.WorkDurationMinutes,
                ShortBreakMinutes = response.ShortBreakMinutes,
                LongBreakMinutes = response.LongBreakMinutes,
                SessionsUntilLongBreak = response.SessionsUntilLongBreak,
                CompletedWorkSessions = response.CompletedWorkSessions,
                IsActive = response.IsActive,
                IsPaused = response.IsPaused,
                StartedAt = response.StartedAt,
                CompletedAt = response.CompletedAt,
                PausedDuration = response.PausedDuration,
                TotalStudyTimeMinutes = response.TotalStudyTimeMinutes,
                TotalBreakTimeMinutes = response.TotalBreakTimeMinutes
            };
        }
    }


}

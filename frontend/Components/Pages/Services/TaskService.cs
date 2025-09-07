using System.Net.Http.Json;
using FocusNest.Components.Pages.Models;
using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components;

namespace FocusNest.Components.Pages.Services
{
    public interface ITaskService
    {
        Task<List<TaskItem>> GetTasksAsync();
        Task<TaskItem> CreateTaskAsync(TaskItem task);
        Task<bool> UpdateTaskAsync(TaskItem task);
        Task<bool> DeleteTaskAsync(int taskId);
        Task<bool> ToggleTaskCompletionAsync(int taskId);
        Task<DailyTaskCount> GetDailyTaskCountAsync();
    }

    public class TaskService : ITaskService
    {
        private readonly HttpClient _httpClient;
        private readonly ILocalStorageService _localStorage;
        private readonly string _baseUrl = "api/Task";

        public TaskService(HttpClient httpClient, ILocalStorageService localStorage)
        {
            _httpClient = httpClient;
            _localStorage = localStorage;
        }

        private async Task SetAuthorizationHeader()
        {
            var token = await _localStorage.GetItemAsync<string>("authToken");
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }
        }

        public async Task<List<TaskItem>> GetTasksAsync()
        {
            try
            {
                await SetAuthorizationHeader();
                var response = await _httpClient.GetAsync(_baseUrl);
                if (response.IsSuccessStatusCode)
                {
                    var tasks = await response.Content.ReadFromJsonAsync<List<TaskItem>>();
                    return tasks ?? new List<TaskItem>();
                }
                return new List<TaskItem>();
            }
            catch
            {
                return new List<TaskItem>();
            }
        }

        public async Task<TaskItem> CreateTaskAsync(TaskItem task)
        {
            try
            {
                await SetAuthorizationHeader();
                var response = await _httpClient.PostAsJsonAsync(_baseUrl, task);
                if (response.IsSuccessStatusCode)
                {
                    var createdTask = await response.Content.ReadFromJsonAsync<TaskItem>();
                    return createdTask ?? task;
                }
                throw new Exception($"Failed to create task: {response.StatusCode}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error creating task: {ex.Message}");
            }
        }

        public async Task<bool> UpdateTaskAsync(TaskItem task)
        {
            try
            {
                await SetAuthorizationHeader();
                var response = await _httpClient.PutAsJsonAsync($"{_baseUrl}/{task.Id}", task);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteTaskAsync(int taskId)
        {
            try
            {
                await SetAuthorizationHeader();
                var response = await _httpClient.DeleteAsync($"{_baseUrl}/{taskId}");
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> ToggleTaskCompletionAsync(int taskId)
        {
            try
            {
                await SetAuthorizationHeader();
                var response = await _httpClient.PatchAsync($"{_baseUrl}/{taskId}/complete", null);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public async Task<DailyTaskCount> GetDailyTaskCountAsync()
        {
            try
            {
                await SetAuthorizationHeader();
                var response = await _httpClient.GetAsync($"{_baseUrl}/daily-count");
                if (response.IsSuccessStatusCode)
                {
                    var count = await response.Content.ReadFromJsonAsync<DailyTaskCount>();
                    return count ?? new DailyTaskCount { TodayTaskCount = 0, RemainingTasks = 5, Limit = 5 };
                }
                return new DailyTaskCount { TodayTaskCount = 0, RemainingTasks = 5, Limit = 5 };
            }
            catch
            {
                return new DailyTaskCount { TodayTaskCount = 0, RemainingTasks = 5, Limit = 5 };
            }
        }
    }

    public class DailyTaskCount
    {
        public int TodayTaskCount { get; set; }
        public int RemainingTasks { get; set; }
        public int Limit { get; set; }
    }
}

using System.Net.Http.Json;
using FocusNest.Components.Pages.Models;
using FocusNest.Components.Services;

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
        private readonly AuthenticatedHttpClient _httpClient;
        private readonly string _baseUrl = "api/Task";

        public TaskService(AuthenticatedHttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<TaskItem>> GetTasksAsync()
        {
            try
            {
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

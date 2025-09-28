using System.Net.Http.Json;
using System.Text.Json;

namespace FocusNest.Components.Services
{
    public interface IFlashCardService
    {
        Task<List<FlashCard>> GetFlashCardsAsync();
        Task<List<FlashCard>> GetFlashCardsByUserAsync(int userId);
        Task<FlashCard?> GetFlashCardAsync(int id);
        Task<FlashCard> CreateFlashCardAsync(FlashCard flashCard);
        Task<bool> UpdateFlashCardAsync(FlashCard flashCard);
        Task<bool> DeleteFlashCardAsync(int id);
        Task<bool> DeleteAllFlashCardsByUserAsync(int userId);
    }

    public class FlashCardService : IFlashCardService
    {
        private readonly AuthenticatedHttpClient _httpClient;
        private readonly string _baseUrl = "api/FlashCard";

        public FlashCardService(AuthenticatedHttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<FlashCard>> GetFlashCardsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync(_baseUrl);
                if (response.IsSuccessStatusCode)
                {
                    var flashCards = await response.Content.ReadFromJsonAsync<List<FlashCard>>();
                    return flashCards ?? new List<FlashCard>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching flash cards: {ex.Message}");
            }
            return new List<FlashCard>();
        }

        public async Task<List<FlashCard>> GetFlashCardsByUserAsync(int userId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_baseUrl}/user/{userId}");
                if (response.IsSuccessStatusCode)
                {
                    var flashCards = await response.Content.ReadFromJsonAsync<List<FlashCard>>();
                    return flashCards ?? new List<FlashCard>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching flash cards for user {userId}: {ex.Message}");
            }
            return new List<FlashCard>();
        }

        public async Task<FlashCard?> GetFlashCardAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_baseUrl}/{id}");
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<FlashCard>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching flash card {id}: {ex.Message}");
            }
            return null;
        }

        public async Task<FlashCard> CreateFlashCardAsync(FlashCard flashCard)
        {
            try
            {
                var createDto = new { Question = flashCard.Question, Answer = flashCard.Answer };
                var response = await _httpClient.PostAsJsonAsync(_baseUrl, createDto);
                if (response.IsSuccessStatusCode)
                {
                    var createdCard = await response.Content.ReadFromJsonAsync<FlashCard>();
                    return createdCard ?? flashCard;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating flash card: {ex.Message}");
            }
            return flashCard;
        }

        public async Task<bool> UpdateFlashCardAsync(FlashCard flashCard)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync($"{_baseUrl}/{flashCard.Id}", flashCard);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating flash card {flashCard.Id}: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteFlashCardAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"{_baseUrl}/{id}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting flash card {id}: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteAllFlashCardsByUserAsync(int userId)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"{_baseUrl}/user/{userId}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting all flash cards for user {userId}: {ex.Message}");
                return false;
            }
        }
    }

    public class FlashCard
    {
        public int Id { get; set; }
        public string Question { get; set; } = string.Empty;
        public string Answer { get; set; } = string.Empty;
        public int UserId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        
        // Frontend-only properties
        public bool IsFlipped { get; set; } = false;
        
        // Navigation property (will be null in frontend)
        public object? User { get; set; }
    }
}

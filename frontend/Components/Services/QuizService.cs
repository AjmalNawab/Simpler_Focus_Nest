using System.Text.Json;
using System.Text;

namespace FocusNest.Components.Services
{
    public interface IQuizService
    {
        Task<List<QuizResponse>> GetQuizzesAsync();
        Task<QuizResponse?> GetQuizAsync(int id);
        Task<QuizResponse?> CreateQuizAsync(CreateQuizRequest request);
        Task<QuizResponse?> UpdateQuizAsync(int id, CreateQuizRequest request);
        Task<bool> DeleteQuizAsync(int id);
        Task<QuizResultResponse?> SubmitQuizAsync(SubmitQuizRequest request);
        Task<QuizCompletionStatus?> GetQuizCompletionStatusAsync(int id);
    }

    public class QuizService : IQuizService
    {
        private readonly AuthenticatedHttpClient _httpClient;
        private readonly JsonSerializerOptions _jsonOptions;

        public QuizService(AuthenticatedHttpClient httpClient)
        {
            _httpClient = httpClient;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

        public async Task<List<QuizResponse>> GetQuizzesAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("api/quiz");
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<List<QuizResponse>>(content, _jsonOptions) ?? new List<QuizResponse>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting quizzes: {ex.Message}");
            }
            return new List<QuizResponse>();
        }

        public async Task<QuizResponse?> GetQuizAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/quiz/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<QuizResponse>(content, _jsonOptions);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting quiz {id}: {ex.Message}");
            }
            return null;
        }

        public async Task<QuizResponse?> CreateQuizAsync(CreateQuizRequest request)
        {
            try
            {
                var json = JsonSerializer.Serialize(request, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PostAsync("api/quiz", content);
                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<QuizResponse>(responseContent, _jsonOptions);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating quiz: {ex.Message}");
            }
            return null;
        }

        public async Task<QuizResultResponse?> SubmitQuizAsync(SubmitQuizRequest request)
        {
            try
            {
                var json = JsonSerializer.Serialize(request, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PostAsync("api/quiz/submit", content);
                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<QuizResultResponse>(responseContent, _jsonOptions);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error submitting quiz: {ex.Message}");
            }
            return null;
        }

        public async Task<bool> DeleteQuizAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"api/quiz/{id}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting quiz: {ex.Message}");
            }
            return false;
        }

        public async Task<QuizResponse?> UpdateQuizAsync(int id, CreateQuizRequest request)
        {
            try
            {
                var json = JsonSerializer.Serialize(request, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PutAsync($"api/quiz/{id}", content);
                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<QuizResponse>(responseContent, _jsonOptions);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating quiz: {ex.Message}");
            }
            return null;
        }

        public async Task<QuizCompletionStatus?> GetQuizCompletionStatusAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/quiz/{id}/completion-status");
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<QuizCompletionStatus>(content, _jsonOptions);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting quiz completion status: {ex.Message}");
            }
            return null;
        }
    }

    // DTOs for API communication
    public class QuizResponse
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public int TimeLimit { get; set; } = 0;
        public int QuestionCount { get; set; } = 0;
        public int TotalPoints { get; set; } = 0;
        public DateTime CreatedAt { get; set; }
        public List<QuestionResponse> Questions { get; set; } = new();
        public bool ShowCorrectAnswers { get; set; } = false;
    }

    public class QuestionResponse
    {
        public int Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public QuestionType Type { get; set; }
        public int Points { get; set; } = 1;
        public int Order { get; set; }
        public string? ImageUrl { get; set; }
        public List<QuestionOptionResponse>? Options { get; set; }
        public List<QuestionAnswerResponse>? Answers { get; set; }
    }

    public class QuestionOptionResponse
    {
        public int Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public int Order { get; set; }
        public bool IsCorrect { get; set; } = false;
    }

    public class QuestionAnswerResponse
    {
        public int Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public bool IsCaseSensitive { get; set; } = false;
        public int FuzzyMatchThreshold { get; set; } = 80;
    }

    public class CreateQuizRequest
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public int TimeLimit { get; set; } = 0;
        public List<CreateQuestionRequest> Questions { get; set; } = new();
    }

    public class CreateQuestionRequest
    {
        public string Text { get; set; } = string.Empty;
        public QuestionType Type { get; set; }
        public int Points { get; set; } = 1;
        public int Order { get; set; }
        public string? ImageUrl { get; set; }
        public List<CreateOptionRequest>? Options { get; set; }
        public List<CreateAnswerRequest>? Answers { get; set; }
        public int CorrectOptionIndex { get; set; } = -1; // For multiple choice questions
    }

    public class CreateOptionRequest
    {
        public string Text { get; set; } = string.Empty;
        public bool IsCorrect { get; set; } = false;
        public int Order { get; set; }
    }

    public class CreateAnswerRequest
    {
        public string Text { get; set; } = string.Empty;
        public bool IsCaseSensitive { get; set; } = false;
        public int FuzzyMatchThreshold { get; set; } = 80;
    }

    public class SubmitQuizRequest
    {
        public int QuizId { get; set; }
        public List<SubmitAnswerRequest> Answers { get; set; } = new();
    }

    public class SubmitAnswerRequest
    {
        public int QuestionId { get; set; }
        public string Answer { get; set; } = string.Empty;
    }

    public class QuizResultResponse
    {
        public int QuizId { get; set; }
        public string QuizTitle { get; set; } = string.Empty;
        public int Score { get; set; } = 0;
        public int TotalPoints { get; set; } = 0;
        public double Percentage { get; set; } = 0.0;
        public DateTime CompletedAt { get; set; }
        public List<AnswerResultResponse> AnswerResults { get; set; } = new();
    }

    public class AnswerResultResponse
    {
        public int QuestionId { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public QuestionType QuestionType { get; set; }
        public string UserAnswer { get; set; } = string.Empty;
        public string CorrectAnswer { get; set; } = string.Empty;
        public bool IsCorrect { get; set; } = false;
        public int PointsEarned { get; set; } = 0;
        public int QuestionPoints { get; set; } = 0;
        public string? Feedback { get; set; }
    }

    public class QuizCompletionStatus
    {
        public int QuizId { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime? LastAttemptDate { get; set; }
        public int BestScore { get; set; }
        public double BestPercentage { get; set; }
    }

    public enum QuestionType
    {
        MultipleChoice = 1,
        Checkbox = 2,
        Matching = 3,
        ShortAnswer = 4
    }
}

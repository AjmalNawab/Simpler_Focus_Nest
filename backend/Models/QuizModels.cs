using System.ComponentModel.DataAnnotations;

namespace backend.Models
{
    public class Quiz
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public int TimeLimit { get; set; } = 0; // 0 means no time limit
        public int UserId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
        
        // Navigation properties
        public User? User { get; set; }
        public List<Question> Questions { get; set; } = new();
        public List<QuizAttempt> Attempts { get; set; } = new();
    }

    public class Question
    {
        public int Id { get; set; }
        public int QuizId { get; set; }
        public string Text { get; set; } = string.Empty;
        public QuestionType Type { get; set; }
        public int Points { get; set; } = 1;
        public int Order { get; set; }
        public string? ImageUrl { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation properties
        public Quiz? Quiz { get; set; }
        public List<QuestionOption> Options { get; set; } = new();
        public List<QuestionAnswer> Answers { get; set; } = new();
    }

    public class QuestionOption
    {
        public int Id { get; set; }
        public int QuestionId { get; set; }
        public string Text { get; set; } = string.Empty;
        public bool IsCorrect { get; set; } = false;
        public int Order { get; set; }
        
        // Navigation property
        public Question? Question { get; set; }
    }

    public class QuestionAnswer
    {
        public int Id { get; set; }
        public int QuestionId { get; set; }
        public string Text { get; set; } = string.Empty;
        public bool IsCaseSensitive { get; set; } = false;
        public int FuzzyMatchThreshold { get; set; } = 80; // Percentage for fuzzy matching
        
        // Navigation property
        public Question? Question { get; set; }
    }

    public class QuizAttempt
    {
        public int Id { get; set; }
        public int QuizId { get; set; }
        public int UserId { get; set; }
        public DateTime StartedAt { get; set; } = DateTime.UtcNow;
        public DateTime? CompletedAt { get; set; }
        public int Score { get; set; } = 0;
        public int TotalPoints { get; set; } = 0;
        public double Percentage { get; set; } = 0.0;
        
        // Navigation properties
        public Quiz? Quiz { get; set; }
        public User? User { get; set; }
        public List<AttemptAnswer> Answers { get; set; } = new();
    }

    public class AttemptAnswer
    {
        public int Id { get; set; }
        public int QuizAttemptId { get; set; }
        public int QuestionId { get; set; }
        public string UserAnswer { get; set; } = string.Empty;
        public bool IsCorrect { get; set; } = false;
        public int PointsEarned { get; set; } = 0;
        public string? Feedback { get; set; }
        public DateTime AnsweredAt { get; set; } = DateTime.UtcNow;
        
        // Navigation properties
        public QuizAttempt? QuizAttempt { get; set; }
        public Question? Question { get; set; }
    }

    public enum QuestionType
    {
        MultipleChoice = 1,
        Checkbox = 2,
        Matching = 3,
        ShortAnswer = 4
    }

    // DTOs for API requests/responses
    public class CreateQuizRequest
    {
        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;
        
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;
        
        [Required]
        [StringLength(50)]
        public string Subject { get; set; } = string.Empty;
        
        public int TimeLimit { get; set; } = 0;
        
        public List<CreateQuestionRequest> Questions { get; set; } = new();
    }

    public class CreateQuestionRequest
    {
        [Required]
        [StringLength(500)]
        public string Text { get; set; } = string.Empty;
        
        [Required]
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
        [Required]
        [StringLength(200)]
        public string Text { get; set; } = string.Empty;
        
        public bool IsCorrect { get; set; } = false;
        
        public int Order { get; set; }
    }

    public class CreateAnswerRequest
    {
        [Required]
        [StringLength(200)]
        public string Text { get; set; } = string.Empty;
        
        public bool IsCaseSensitive { get; set; } = false;
        
        public int FuzzyMatchThreshold { get; set; } = 80;
    }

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
}

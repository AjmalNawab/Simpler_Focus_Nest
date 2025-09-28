using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using backend.Models;
using System.Text.RegularExpressions;
using System.Security.Claims;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class QuizController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<QuizController> _logger;

        public QuizController(AppDbContext context, ILogger<QuizController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/quiz
        [HttpGet]
        public async Task<ActionResult<IEnumerable<QuizResponse>>> GetQuizzes()
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId == null)
                    return Unauthorized();

                var quizzes = await _context.Quizzes
                    .Where(q => q.IsActive && q.UserId == userId)
                    .Include(q => q.Questions)
                        .ThenInclude(question => question.Options)
                    .Include(q => q.Questions)
                        .ThenInclude(question => question.Answers)
                    .OrderByDescending(q => q.CreatedAt)
                    .ToListAsync();

                var responses = quizzes.Select(q => new QuizResponse
                {
                    Id = q.Id,
                    Title = q.Title,
                    Description = q.Description,
                    Subject = q.Subject,
                    TimeLimit = q.TimeLimit,
                    QuestionCount = q.Questions.Count,
                    TotalPoints = q.Questions.Sum(question => question.Points),
                    CreatedAt = q.CreatedAt,
                    Questions = q.Questions.OrderBy(question => question.Order).Select(question => new QuestionResponse
                    {
                        Id = question.Id,
                        Text = question.Text,
                        Type = question.Type,
                        Points = question.Points,
                        Order = question.Order,
                        ImageUrl = question.ImageUrl,
                        Options = question.Options?.OrderBy(opt => opt.Order).Select(opt => new QuestionOptionResponse
                        {
                            Id = opt.Id,
                            Text = opt.Text,
                            Order = opt.Order,
                            IsCorrect = opt.IsCorrect
                        }).ToList(),
                        Answers = question.Answers?.Select(ans => new QuestionAnswerResponse
                        {
                            Id = ans.Id,
                            Text = ans.Text,
                            IsCaseSensitive = ans.IsCaseSensitive,
                            FuzzyMatchThreshold = ans.FuzzyMatchThreshold
                        }).ToList()
                    }).ToList()
                });

                return Ok(responses);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving quizzes");
                return StatusCode(500, "Internal server error");
            }
        }

        // GET: api/quiz/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<QuizResponse>> GetQuiz(int id)
        {
            try
            {
                var quiz = await _context.Quizzes
                    .Where(q => q.Id == id && q.IsActive)
                    .Include(q => q.Questions)
                        .ThenInclude(question => question.Options)
                    .Include(q => q.Questions)
                        .ThenInclude(question => question.Answers)
                    .FirstOrDefaultAsync();

                if (quiz == null)
                {
                    return NotFound("Quiz not found");
                }

                var response = new QuizResponse
                {
                    Id = quiz.Id,
                    Title = quiz.Title,
                    Description = quiz.Description,
                    Subject = quiz.Subject,
                    TimeLimit = quiz.TimeLimit,
                    QuestionCount = quiz.Questions.Count,
                    TotalPoints = quiz.Questions.Sum(question => question.Points),
                    CreatedAt = quiz.CreatedAt,
                    Questions = quiz.Questions.OrderBy(question => question.Order).Select(question => new QuestionResponse
                    {
                        Id = question.Id,
                        Text = question.Text,
                        Type = question.Type,
                        Points = question.Points,
                        Order = question.Order,
                        ImageUrl = question.ImageUrl,
                        Options = question.Options?.OrderBy(opt => opt.Order).Select(opt => new QuestionOptionResponse
                        {
                            Id = opt.Id,
                            Text = opt.Text,
                            Order = opt.Order,
                            IsCorrect = opt.IsCorrect
                        }).ToList(),
                        Answers = question.Answers?.Select(ans => new QuestionAnswerResponse
                        {
                            Id = ans.Id,
                            Text = ans.Text,
                            IsCaseSensitive = ans.IsCaseSensitive,
                            FuzzyMatchThreshold = ans.FuzzyMatchThreshold
                        }).ToList()
                    }).ToList()
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving quiz {QuizId}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // POST: api/quiz
        [HttpPost]
        public async Task<ActionResult<QuizResponse>> CreateQuiz([FromBody] CreateQuizRequest request)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId == null)
                    return Unauthorized();

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var quiz = new Quiz
                {
                    Title = request.Title,
                    Description = request.Description,
                    Subject = request.Subject,
                    TimeLimit = request.TimeLimit,
                    UserId = userId.Value, // Use the authenticated user's ID
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.Quizzes.Add(quiz);
                await _context.SaveChangesAsync();

                // Add questions
                foreach (var questionRequest in request.Questions.OrderBy(q => q.Order))
                {
                    var question = new Question
                    {
                        QuizId = quiz.Id,
                        Text = questionRequest.Text,
                        Type = questionRequest.Type,
                        Points = questionRequest.Points,
                        Order = questionRequest.Order,
                        ImageUrl = questionRequest.ImageUrl,
                        CreatedAt = DateTime.UtcNow
                    };

                    _context.Questions.Add(question);
                    await _context.SaveChangesAsync();

                    // Add options for multiple choice and checkbox questions
                    if (questionRequest.Options != null && (questionRequest.Type == QuestionType.MultipleChoice || questionRequest.Type == QuestionType.Checkbox))
                    {
                        foreach (var optionRequest in questionRequest.Options.OrderBy(o => o.Order))
                        {
                            var option = new QuestionOption
                            {
                                QuestionId = question.Id,
                                Text = optionRequest.Text,
                                IsCorrect = optionRequest.IsCorrect,
                                Order = optionRequest.Order
                            };
                            _context.QuestionOptions.Add(option);
                        }
                    }

                    // Add answers for other question types
                    if (questionRequest.Answers != null && questionRequest.Type != QuestionType.MultipleChoice && questionRequest.Type != QuestionType.Checkbox)
                    {
                        foreach (var answerRequest in questionRequest.Answers)
                        {
                            var answer = new QuestionAnswer
                            {
                                QuestionId = question.Id,
                                Text = answerRequest.Text,
                                IsCaseSensitive = answerRequest.IsCaseSensitive,
                                FuzzyMatchThreshold = answerRequest.FuzzyMatchThreshold
                            };
                            _context.QuestionAnswers.Add(answer);
                        }
                    }
                }

                await _context.SaveChangesAsync();

                // Return the created quiz
                return await GetQuiz(quiz.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating quiz");
                return StatusCode(500, "Internal server error");
            }
        }

        // POST: api/quiz/submit
        [HttpPost("submit")]
        public async Task<ActionResult<QuizResultResponse>> SubmitQuiz([FromBody] SubmitQuizRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // TODO: Get actual user ID from authentication
                var userId = 1; // Placeholder

                var quiz = await _context.Quizzes
                    .Include(q => q.Questions)
                        .ThenInclude(question => question.Options)
                    .Include(q => q.Questions)
                        .ThenInclude(question => question.Answers)
                    .FirstOrDefaultAsync(q => q.Id == request.QuizId);

                if (quiz == null)
                {
                    return NotFound("Quiz not found");
                }

                // Create quiz attempt
                var attempt = new QuizAttempt
                {
                    QuizId = quiz.Id,
                    UserId = userId,
                    StartedAt = DateTime.UtcNow,
                    CompletedAt = DateTime.UtcNow,
                    TotalPoints = quiz.Questions.Sum(q => q.Points)
                };

                _context.QuizAttempts.Add(attempt);
                await _context.SaveChangesAsync();

                var answerResults = new List<AnswerResultResponse>();
                var totalScore = 0;

                foreach (var userAnswer in request.Answers)
                {
                    var question = quiz.Questions.FirstOrDefault(q => q.Id == userAnswer.QuestionId);
                    if (question == null) continue;

                    var isCorrect = false;
                    var pointsEarned = 0;
                    var correctAnswer = "";
                    var feedback = "";

                    switch (question.Type)
                    {
                        case QuestionType.MultipleChoice:
                            var selectedOption = question.Options?.FirstOrDefault(o => o.Id.ToString() == userAnswer.Answer);
                            isCorrect = selectedOption?.IsCorrect ?? false;
                            correctAnswer = question.Options?.FirstOrDefault(o => o.IsCorrect)?.Text ?? "";
                            feedback = isCorrect ? "Correct!" : $"Incorrect. The correct answer is: {correctAnswer}";
                            break;

                        case QuestionType.Checkbox:
                            var userSelectedOptions = userAnswer.Answer.Split(',').ToList();
                            var correctOptions = question.Options?.Where(o => o.IsCorrect).Select(o => o.Id.ToString()).ToList() ?? new List<string>();
                            
                            if (userSelectedOptions.Count == correctOptions.Count)
                            {
                                isCorrect = userSelectedOptions.All(option => correctOptions.Contains(option)) && 
                                           correctOptions.All(option => userSelectedOptions.Contains(option));
                            }
                            
                            correctAnswer = string.Join(", ", question.Options?.Where(o => o.IsCorrect).Select(o => o.Text) ?? new List<string>());
                            feedback = isCorrect ? "Correct!" : $"Incorrect. Expected: {correctAnswer}";
                            break;

                        case QuestionType.ShortAnswer:
                            var correctAnswers = question.Answers ?? new List<QuestionAnswer>();
                            foreach (var answer in correctAnswers)
                            {
                                if (answer.IsCaseSensitive)
                                {
                                    if (userAnswer.Answer.Trim().Equals(answer.Text.Trim(), StringComparison.Ordinal))
                                    {
                                        isCorrect = true;
                                        correctAnswer = answer.Text;
                                        break;
                                    }
                                }
                                else
                                {
                                    if (userAnswer.Answer.Trim().Equals(answer.Text.Trim(), StringComparison.OrdinalIgnoreCase))
                                    {
                                        isCorrect = true;
                                        correctAnswer = answer.Text;
                                        break;
                                    }
                                    else if (CalculateSimilarity(userAnswer.Answer.Trim(), answer.Text.Trim()) >= answer.FuzzyMatchThreshold / 100.0)
                                    {
                                        isCorrect = true;
                                        correctAnswer = answer.Text;
                                        feedback = "Correct (fuzzy match)!";
                                        break;
                                    }
                                }
                            }
                            if (string.IsNullOrEmpty(feedback))
                            {
                                feedback = isCorrect ? "Correct!" : $"Incorrect. Expected: {string.Join(" or ", correctAnswers.Select(a => a.Text))}";
                            }
                            break;

                        case QuestionType.Matching:
                            // For matching questions, we'll need to implement a more complex logic
                            // For now, we'll treat it as a short answer
                            var matchingAnswers = question.Answers ?? new List<QuestionAnswer>();
                            foreach (var answer in matchingAnswers)
                            {
                                if (userAnswer.Answer.Trim().Equals(answer.Text.Trim(), StringComparison.OrdinalIgnoreCase))
                                {
                                    isCorrect = true;
                                    correctAnswer = answer.Text;
                                    break;
                                }
                            }
                            feedback = isCorrect ? "Correct!" : $"Incorrect. Expected: {string.Join(" or ", matchingAnswers.Select(a => a.Text))}";
                            break;
                    }

                    if (isCorrect)
                    {
                        pointsEarned = question.Points;
                        totalScore += pointsEarned;
                    }

                    // Save attempt answer
                    var attemptAnswer = new AttemptAnswer
                    {
                        QuizAttemptId = attempt.Id,
                        QuestionId = question.Id,
                        UserAnswer = userAnswer.Answer,
                        IsCorrect = isCorrect,
                        PointsEarned = pointsEarned,
                        Feedback = feedback,
                        AnsweredAt = DateTime.UtcNow
                    };

                    _context.AttemptAnswers.Add(attemptAnswer);

                    // Add to results
                    answerResults.Add(new AnswerResultResponse
                    {
                        QuestionId = question.Id,
                        QuestionText = question.Text,
                        QuestionType = question.Type,
                        UserAnswer = userAnswer.Answer,
                        CorrectAnswer = correctAnswer,
                        IsCorrect = isCorrect,
                        PointsEarned = pointsEarned,
                        QuestionPoints = question.Points,
                        Feedback = feedback
                    });
                }

                // Update attempt with final score
                attempt.Score = totalScore;
                attempt.Percentage = (double)totalScore / attempt.TotalPoints * 100;

                await _context.SaveChangesAsync();

                var result = new QuizResultResponse
                {
                    QuizId = quiz.Id,
                    QuizTitle = quiz.Title,
                    Score = totalScore,
                    TotalPoints = attempt.TotalPoints,
                    Percentage = attempt.Percentage,
                    CompletedAt = attempt.CompletedAt ?? DateTime.UtcNow,
                    AnswerResults = answerResults
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error submitting quiz");
                return StatusCode(500, "Internal server error");
            }
        }

        // Helper method for fuzzy string matching
        private double CalculateSimilarity(string s1, string s2)
        {
            if (string.IsNullOrEmpty(s1) || string.IsNullOrEmpty(s2))
                return 0.0;

            s1 = s1.ToLower().Trim();
            s2 = s2.ToLower().Trim();

            if (s1 == s2)
                return 1.0;

            var longer = s1.Length > s2.Length ? s1 : s2;
            var shorter = s1.Length > s2.Length ? s2 : s1;

            var distance = LevenshteinDistance(s1, s2);
            return (double)(longer.Length - distance) / longer.Length;
        }

        private int LevenshteinDistance(string s1, string s2)
        {
            var matrix = new int[s1.Length + 1, s2.Length + 1];

            for (int i = 0; i <= s1.Length; i++)
                matrix[i, 0] = i;

            for (int j = 0; j <= s2.Length; j++)
                matrix[0, j] = j;

            for (int i = 1; i <= s1.Length; i++)
            {
                for (int j = 1; j <= s2.Length; j++)
                {
                    var cost = s1[i - 1] == s2[j - 1] ? 0 : 1;
                    matrix[i, j] = Math.Min(
                        Math.Min(matrix[i - 1, j] + 1, matrix[i, j - 1] + 1),
                        matrix[i - 1, j - 1] + cost);
                }
            }

            return matrix[s1.Length, s2.Length];
        }

        // PUT: api/quiz/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult<QuizResponse>> UpdateQuiz(int id, [FromBody] CreateQuizRequest request)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId == null)
                    return Unauthorized();

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var existingQuiz = await _context.Quizzes
                    .Include(q => q.Questions)
                        .ThenInclude(question => question.Options)
                    .Include(q => q.Questions)
                        .ThenInclude(question => question.Answers)
                    .FirstOrDefaultAsync(q => q.Id == id && q.IsActive);

                if (existingQuiz == null)
                {
                    return NotFound("Quiz not found");
                }

                // Check if the quiz belongs to the current user
                if (existingQuiz.UserId != userId)
                {
                    return Forbid("You can only update your own quizzes.");
                }

                // Update quiz properties
                existingQuiz.Title = request.Title;
                existingQuiz.Description = request.Description;
                existingQuiz.Subject = request.Subject;
                existingQuiz.TimeLimit = request.TimeLimit;
                existingQuiz.UpdatedAt = DateTime.UtcNow;

                // Remove existing questions and related data
                _context.QuestionOptions.RemoveRange(existingQuiz.Questions.SelectMany(q => q.Options));
                _context.QuestionAnswers.RemoveRange(existingQuiz.Questions.SelectMany(q => q.Answers));
                _context.Questions.RemoveRange(existingQuiz.Questions);

                // Add new questions
                foreach (var questionRequest in request.Questions.OrderBy(q => q.Order))
                {
                    var question = new Question
                    {
                        QuizId = existingQuiz.Id,
                        Text = questionRequest.Text,
                        Type = questionRequest.Type,
                        Points = questionRequest.Points,
                        Order = questionRequest.Order,
                        ImageUrl = questionRequest.ImageUrl,
                        CreatedAt = DateTime.UtcNow
                    };

                    _context.Questions.Add(question);
                    await _context.SaveChangesAsync();

                    // Add options for multiple choice and checkbox questions
                    if (questionRequest.Options != null && (questionRequest.Type == QuestionType.MultipleChoice || questionRequest.Type == QuestionType.Checkbox))
                    {
                        foreach (var optionRequest in questionRequest.Options.OrderBy(o => o.Order))
                        {
                            var option = new QuestionOption
                            {
                                QuestionId = question.Id,
                                Text = optionRequest.Text,
                                IsCorrect = optionRequest.IsCorrect,
                                Order = optionRequest.Order
                            };
                            _context.QuestionOptions.Add(option);
                        }
                    }

                    // Add answers for other question types
                    if (questionRequest.Answers != null && questionRequest.Type != QuestionType.MultipleChoice && questionRequest.Type != QuestionType.Checkbox)
                    {
                        foreach (var answerRequest in questionRequest.Answers)
                        {
                            var answer = new QuestionAnswer
                            {
                                QuestionId = question.Id,
                                Text = answerRequest.Text,
                                IsCaseSensitive = answerRequest.IsCaseSensitive,
                                FuzzyMatchThreshold = answerRequest.FuzzyMatchThreshold
                            };
                            _context.QuestionAnswers.Add(answer);
                        }
                    }
                }

                await _context.SaveChangesAsync();

                // Return the updated quiz
                return await GetQuiz(existingQuiz.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating quiz {QuizId}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // DELETE: api/quiz/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteQuiz(int id)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId == null)
                    return Unauthorized();

                var quiz = await _context.Quizzes
                    .Include(q => q.Questions)
                        .ThenInclude(question => question.Options)
                    .Include(q => q.Questions)
                        .ThenInclude(question => question.Answers)
                    .FirstOrDefaultAsync(q => q.Id == id && q.IsActive);

                if (quiz == null)
                {
                    return NotFound("Quiz not found");
                }

                // Check if the quiz belongs to the current user
                if (quiz.UserId != userId)
                {
                    return Forbid("You can only delete your own quizzes.");
                }

                // Soft delete - mark as inactive instead of removing
                quiz.IsActive = false;
                quiz.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting quiz {QuizId}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // GET: api/quiz/{id}/completion-status
        [HttpGet("{id}/completion-status")]
        public async Task<ActionResult<QuizCompletionStatus>> GetQuizCompletionStatus(int id)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId == null)
                    return Unauthorized();

                var attempt = await _context.QuizAttempts
                    .Where(a => a.QuizId == id && a.UserId == userId)
                    .OrderByDescending(a => a.CompletedAt)
                    .FirstOrDefaultAsync();

                var status = new QuizCompletionStatus
                {
                    QuizId = id,
                    IsCompleted = attempt != null,
                    LastAttemptDate = attempt?.CompletedAt,
                    BestScore = attempt?.Score ?? 0,
                    BestPercentage = attempt?.Percentage ?? 0
                };

                return Ok(status);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting completion status for quiz {QuizId}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        private int? GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdClaim, out var userId) ? userId : null;
        }
    }

    public class QuizCompletionStatus
    {
        public int QuizId { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime? LastAttemptDate { get; set; }
        public int BestScore { get; set; }
        public double BestPercentage { get; set; }
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using backend;
using System.Security.Claims;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FlashCardController : ControllerBase
    {
        private readonly AppDbContext _context;

        public FlashCardController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/FlashCard
        [HttpGet]
        public async Task<ActionResult<IEnumerable<FlashCard>>> GetFlashCards()
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized();

            return await _context.FlashCards
                .Where(f => f.UserId == userId)
                .OrderByDescending(f => f.CreatedAt)
                .ToListAsync();
        }

        // GET: api/FlashCard/user/{userId}
        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<FlashCard>>> GetFlashCardsByUser(int userId)
        {
            var flashCards = await _context.FlashCards
                .Where(f => f.UserId == userId)
                .OrderByDescending(f => f.CreatedAt)
                .ToListAsync();

            if (!flashCards.Any())
            {
                return NotFound("No flash cards found for this user.");
            }

            return flashCards;
        }

        // GET: api/FlashCard/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<FlashCard>> GetFlashCard(int id)
        {
            var flashCard = await _context.FlashCards
                .Include(f => f.User)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (flashCard == null)
            {
                return NotFound("Flash card not found.");
            }

            return flashCard;
        }

        // POST: api/FlashCard
        [HttpPost]
        public async Task<ActionResult<FlashCardResponseDto>> CreateFlashCard([FromBody] CreateFlashCardDto createDto)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId == null)
                    return Unauthorized();

                if (string.IsNullOrWhiteSpace(createDto.Question) || string.IsNullOrWhiteSpace(createDto.Answer))
                {
                    return BadRequest("Question and Answer are required.");
                }

                // Verify user exists
                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                {
                    return BadRequest("User not found.");
                }

                var flashCard = new FlashCard
                {
                    Question = createDto.Question,
                    Answer = createDto.Answer,
                    UserId = userId.Value, // Use the authenticated user's ID
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.FlashCards.Add(flashCard);
                await _context.SaveChangesAsync();

                var response = new FlashCardResponseDto
                {
                    Id = flashCard.Id,
                    Question = flashCard.Question,
                    Answer = flashCard.Answer,
                    UserId = flashCard.UserId,
                    CreatedAt = flashCard.CreatedAt,
                    UpdatedAt = flashCard.UpdatedAt
                };

                return CreatedAtAction(nameof(GetFlashCard), new { id = flashCard.Id }, response);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error creating flash card: {ex.Message}");
            }
        }

        // Raw endpoint that bypasses all model validation
        [HttpPost("raw")]
        public async Task<ActionResult<FlashCard>> CreateFlashCardRaw()
        {
            try
            {
                using var reader = new StreamReader(Request.Body);
                var body = await reader.ReadToEndAsync();
                
                // Simple JSON parsing without model binding
                if (string.IsNullOrEmpty(body))
                {
                    return BadRequest("Request body is empty");
                }

                // Basic JSON parsing (you might want to use a proper JSON library in production)
                if (!body.Contains("\"question\"") || !body.Contains("\"answer\"") || !body.Contains("\"userId\""))
                {
                    return BadRequest("Missing required fields: question, answer, userId");
                }

                // Extract values using simple string operations (for demo purposes)
                var questionMatch = System.Text.RegularExpressions.Regex.Match(body, "\"question\"\\s*:\\s*\"([^\"]+)\"");
                var answerMatch = System.Text.RegularExpressions.Regex.Match(body, "\"answer\"\\s*:\\s*\"([^\"]+)\"");
                var userIdMatch = System.Text.RegularExpressions.Regex.Match(body, "\"userId\"\\s*:\\s*(\\d+)");

                if (!questionMatch.Success || !answerMatch.Success || !userIdMatch.Success)
                {
                    return BadRequest("Invalid JSON format");
                }

                var question = questionMatch.Groups[1].Value;
                var answer = answerMatch.Groups[1].Value;
                var userId = int.Parse(userIdMatch.Groups[1].Value);

                if (string.IsNullOrWhiteSpace(question) || string.IsNullOrWhiteSpace(answer))
                {
                    return BadRequest("Question and Answer are required.");
                }

                // Verify user exists
                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                {
                    return BadRequest("User not found.");
                }

                var flashCard = new FlashCard
                {
                    Question = question,
                    Answer = answer,
                    UserId = userId,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.FlashCards.Add(flashCard);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetFlashCard), new { id = flashCard.Id }, flashCard);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error creating flash card: {ex.Message}");
            }
        }

        // PUT: api/FlashCard/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateFlashCard(int id, FlashCard flashCard)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized();

            if (id != flashCard.Id)
            {
                return BadRequest("ID mismatch.");
            }

            if (string.IsNullOrWhiteSpace(flashCard.Question) || string.IsNullOrWhiteSpace(flashCard.Answer))
            {
                return BadRequest("Question and Answer are required.");
            }

            var existingCard = await _context.FlashCards.FindAsync(id);
            if (existingCard == null)
            {
                return NotFound("Flash card not found.");
            }

            // Check if the flash card belongs to the current user
            if (existingCard.UserId != userId)
            {
                return Forbid("You can only update your own flash cards.");
            }

            existingCard.Question = flashCard.Question;
            existingCard.Answer = flashCard.Answer;
            existingCard.UpdatedAt = DateTime.UtcNow;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FlashCardExists(id))
                {
                    return NotFound("Flash card not found.");
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/FlashCard/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFlashCard(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized();

            var flashCard = await _context.FlashCards.FindAsync(id);
            if (flashCard == null)
            {
                return NotFound("Flash card not found.");
            }

            // Check if the flash card belongs to the current user
            if (flashCard.UserId != userId)
            {
                return Forbid("You can only delete your own flash cards.");
            }

            _context.FlashCards.Remove(flashCard);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/FlashCard/user/{userId}
        [HttpDelete("user/{userId}")]
        public async Task<IActionResult> DeleteAllFlashCardsByUser(int userId)
        {
            var flashCards = await _context.FlashCards
                .Where(f => f.UserId == userId)
                .ToListAsync();

            if (!flashCards.Any())
            {
                return NotFound("No flash cards found for this user.");
            }

            _context.FlashCards.RemoveRange(flashCards);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool FlashCardExists(int id)
        {
            return _context.FlashCards.Any(e => e.Id == id);
        }

        private int? GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdClaim, out var userId) ? userId : null;
        }
    }

    // DTO for creating FlashCards - completely separate from EF model
    public class CreateFlashCardDto
    {
        public string Question { get; set; } = string.Empty;
        public string Answer { get; set; } = string.Empty;
    }

    // Response DTO to avoid circular references
    public class FlashCardResponseDto
    {
        public int Id { get; set; }
        public string Question { get; set; } = string.Empty;
        public string Answer { get; set; } = string.Empty;
        public int UserId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}

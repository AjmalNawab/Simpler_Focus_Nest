using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using backend.Models;
using System.Security.Claims;
using System.Text.RegularExpressions;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public NotesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<NoteListResponse>>> GetNotes()
        {
            var userId = GetUserId();
            if (userId == null)
                return Unauthorized();

            var notes = await _context.Notes
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.IsPinned)
                .ThenByDescending(n => n.UpdatedAt)
                .Select(n => new NoteListResponse
                {
                    Id = n.Id,
                    Title = n.Title,
                    ContentPreview = n.Content.Length > 100 ? n.Content.Substring(0, 100) + "..." : n.Content,
                    CreatedAt = n.CreatedAt,
                    UpdatedAt = n.UpdatedAt,
                    IsPinned = n.IsPinned,
                    Tags = n.Tags,
                    FontSize = n.FontSize,
                    WordCount = CountWords(n.Content),
                    CharacterCount = n.Content.Length
                })
                .ToListAsync();

            return Ok(notes);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<NoteResponse>> GetNote(int id)
        {
            var userId = GetUserId();
            if (userId == null)
                return Unauthorized();

            var note = await _context.Notes
                .Where(n => n.Id == id && n.UserId == userId)
                .FirstOrDefaultAsync();

            if (note == null)
                return NotFound();

            var response = new NoteResponse
            {
                Id = note.Id,
                Title = note.Title,
                Content = note.Content,
                ContentType = note.ContentType,
                CreatedAt = note.CreatedAt,
                UpdatedAt = note.UpdatedAt,
                IsPinned = note.IsPinned,
                Tags = note.Tags,
                FontSize = note.FontSize,
                WordCount = CountWords(note.Content),
                CharacterCount = note.Content.Length
            };

            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult<NoteResponse>> CreateNote(CreateNoteRequest request)
        {
            var userId = GetUserId();
            if (userId == null)
                return Unauthorized();

            var note = new Note
            {
                Title = request.Title,
                Content = request.Content,
                ContentType = request.ContentType,
                UserId = userId.Value,
                IsPinned = request.IsPinned,
                Tags = request.Tags,
                FontSize = request.FontSize,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Notes.Add(note);
            await _context.SaveChangesAsync();

            var response = new NoteResponse
            {
                Id = note.Id,
                Title = note.Title,
                Content = note.Content,
                ContentType = note.ContentType,
                CreatedAt = note.CreatedAt,
                UpdatedAt = note.UpdatedAt,
                IsPinned = note.IsPinned,
                Tags = note.Tags,
                FontSize = note.FontSize,
                WordCount = CountWords(note.Content),
                CharacterCount = note.Content.Length
            };

            return CreatedAtAction(nameof(GetNote), new { id = note.Id }, response);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateNote(int id, UpdateNoteRequest request)
        {
            var userId = GetUserId();
            if (userId == null)
                return Unauthorized();

            var note = await _context.Notes
                .Where(n => n.Id == id && n.UserId == userId)
                .FirstOrDefaultAsync();

            if (note == null)
                return NotFound();

            note.Title = request.Title;
            note.Content = request.Content;
            note.ContentType = request.ContentType;
            note.IsPinned = request.IsPinned;
            note.Tags = request.Tags;
            note.FontSize = request.FontSize;
            note.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteNote(int id)
        {
            var userId = GetUserId();
            if (userId == null)
                return Unauthorized();

            var note = await _context.Notes
                .Where(n => n.Id == id && n.UserId == userId)
                .FirstOrDefaultAsync();

            if (note == null)
                return NotFound();

            _context.Notes.Remove(note);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPatch("{id}/pin")]
        public async Task<IActionResult> TogglePin(int id)
        {
            var userId = GetUserId();
            if (userId == null)
                return Unauthorized();

            var note = await _context.Notes
                .Where(n => n.Id == id && n.UserId == userId)
                .FirstOrDefaultAsync();

            if (note == null)
                return NotFound();

            note.IsPinned = !note.IsPinned;
            note.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new { IsPinned = note.IsPinned });
        }

        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<NoteListResponse>>> SearchNotes([FromQuery] string query)
        {
            var userId = GetUserId();
            if (userId == null)
                return Unauthorized();

            if (string.IsNullOrWhiteSpace(query))
                return await GetNotes();

            var notes = await _context.Notes
                .Where(n => n.UserId == userId && 
                           (n.Title.Contains(query) || n.Content.Contains(query) || 
                            (n.Tags != null && n.Tags.Contains(query))))
                .OrderByDescending(n => n.IsPinned)
                .ThenByDescending(n => n.UpdatedAt)
                .Select(n => new NoteListResponse
                {
                    Id = n.Id,
                    Title = n.Title,
                    ContentPreview = n.Content.Length > 100 ? n.Content.Substring(0, 100) + "..." : n.Content,
                    CreatedAt = n.CreatedAt,
                    UpdatedAt = n.UpdatedAt,
                    IsPinned = n.IsPinned,
                    Tags = n.Tags,
                    FontSize = n.FontSize,
                    WordCount = CountWords(n.Content),
                    CharacterCount = n.Content.Length
                })
                .ToListAsync();

            return Ok(notes);
        }

        private int? GetUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdClaim, out var userId) ? userId : null;
        }

        private static int CountWords(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return 0;

            // Remove HTML tags for accurate word count
            var plainText = Regex.Replace(text, "<.*?>", " ");
            
            // Split by whitespace and count non-empty elements
            return plainText.Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries).Length;
        }
    }
}

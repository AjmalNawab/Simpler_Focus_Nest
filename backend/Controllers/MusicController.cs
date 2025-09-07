using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using backend.Models;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using System.IO;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class MusicController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly IConfiguration _configuration;

        public MusicController(AppDbContext context, IWebHostEnvironment environment, IConfiguration configuration)
        {
            _context = context;
            _environment = environment;
            _configuration = configuration;
        }

        // GET: api/music/songs
        [HttpGet("songs")]
        public async Task<ActionResult<List<SongResponse>>> GetSongs([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized("Please log in to access your music library");
            }

            var songs = await _context.Songs
                .Where(s => s.UserId == userId)
                .OrderByDescending(s => s.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(s => MapToResponse(s))
                .ToListAsync();

            return Ok(songs);
        }

        // GET: api/music/songs/search
        [HttpGet("songs/search")]
        public async Task<ActionResult<SearchSongsResponse>> SearchSongs([FromQuery] string? query = null, [FromQuery] string? genre = null, [FromQuery] string? artist = null, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized("Please log in to search music");
            }

            var queryable = _context.Songs.Where(s => s.UserId == userId);

            if (!string.IsNullOrEmpty(query))
            {
                queryable = queryable.Where(s => 
                    s.Title.Contains(query) || 
                    s.Artist.Contains(query) || 
                    s.Genre.Contains(query));
            }

            if (!string.IsNullOrEmpty(genre))
            {
                queryable = queryable.Where(s => s.Genre.Contains(genre));
            }

            if (!string.IsNullOrEmpty(artist))
            {
                queryable = queryable.Where(s => s.Artist.Contains(artist));
            }

            var totalCount = await queryable.CountAsync();
            var songs = await queryable
                .OrderByDescending(s => s.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(s => MapToResponse(s))
                .ToListAsync();

            var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

            return Ok(new SearchSongsResponse
            {
                Songs = songs,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize,
                TotalPages = totalPages
            });
        }

        // GET: api/music/songs/{id}
        [HttpGet("songs/{id}")]
        public async Task<ActionResult<SongResponse>> GetSong(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized("Please log in to access this song");
            }

            var song = await _context.Songs
                .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);

            if (song == null)
                return NotFound("Song not found");

            return Ok(MapToResponse(song));
        }

        // POST: api/music/songs/upload
        [HttpPost("songs/upload")]
        public async Task<ActionResult<SongResponse>> UploadSong([FromForm] CreateSongRequest request, [FromForm] IFormFile file)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized("Please log in to upload music");
            }

            if (file == null || file.Length == 0)
            {
                return BadRequest("No file uploaded");
            }

            // Validate file type
            var allowedExtensions = new[] { ".mp3", ".wav", ".m4a", ".aac" };
            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(fileExtension))
            {
                return BadRequest("Only MP3, WAV, M4A, and AAC files are allowed");
            }

            // Validate file size (max 50MB)
            if (file.Length > 50 * 1024 * 1024)
            {
                return BadRequest("File size cannot exceed 50MB");
            }

            try
            {
                // Create uploads directory if it doesn't exist
                var uploadsPath = Path.Combine(_environment.WebRootPath, "uploads", "music");
                if (!Directory.Exists(uploadsPath))
                {
                    Directory.CreateDirectory(uploadsPath);
                }

                // Generate unique filename
                var fileName = $"{Guid.NewGuid()}{fileExtension}";
                var filePath = Path.Combine(uploadsPath, fileName);

                // Save file
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // Get file duration (simplified - you might want to use a library like TagLib#)
                var duration = TimeSpan.FromMinutes(3); // Default duration, replace with actual duration extraction

                // Create song record
                var song = new Song
                {
                    UserId = userId.Value,
                    Title = request.Title,
                    Artist = request.Artist,
                    Genre = request.Genre,
                    FileName = fileName,
                    FilePath = filePath,
                    FileSizeBytes = file.Length,
                    Duration = duration,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.Songs.Add(song);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetSong), new { id = song.Id }, MapToResponse(song));
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error uploading file: {ex.Message}");
            }
        }

        // PUT: api/music/songs/{id}
        [HttpPut("songs/{id}")]
        public async Task<ActionResult<SongResponse>> UpdateSong(int id, [FromBody] UpdateSongRequest request)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized("Please log in to update this song");
            }

            var song = await _context.Songs
                .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);

            if (song == null)
                return NotFound("Song not found");

            if (!string.IsNullOrEmpty(request.Title))
                song.Title = request.Title;

            if (!string.IsNullOrEmpty(request.Artist))
                song.Artist = request.Artist;

            if (!string.IsNullOrEmpty(request.Genre))
                song.Genre = request.Genre;

            song.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(MapToResponse(song));
        }

        // DELETE: api/music/songs/{id}
        [HttpDelete("songs/{id}")]
        public async Task<ActionResult> DeleteSong(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized("Please log in to delete this song");
            }

            var song = await _context.Songs
                .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);

            if (song == null)
                return NotFound("Song not found");

            try
            {
                // Delete physical file
                if (System.IO.File.Exists(song.FilePath))
                {
                    System.IO.File.Delete(song.FilePath);
                }

                // Delete database record
                _context.Songs.Remove(song);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error deleting song: {ex.Message}");
            }
        }

        // GET: api/music/songs/{id}/stream
        [HttpGet("songs/{id}/stream")]
        public async Task<IActionResult> StreamSong(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized("Please log in to stream this song");
            }

            var song = await _context.Songs
                .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);

            if (song == null)
                return NotFound("Song not found");

            if (!System.IO.File.Exists(song.FilePath))
                return NotFound("Song file not found");

            var fileBytes = await System.IO.File.ReadAllBytesAsync(song.FilePath);
            var contentType = GetContentType(song.FileName);

            return File(fileBytes, contentType, song.FileName);
        }

        // GET: api/music/genres
        [HttpGet("genres")]
        public async Task<ActionResult<List<string>>> GetGenres()
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized("Please log in to access genres");
            }

            var genres = await _context.Songs
                .Where(s => s.UserId == userId && !string.IsNullOrEmpty(s.Genre))
                .Select(s => s.Genre)
                .Distinct()
                .OrderBy(g => g)
                .ToListAsync();

            return Ok(genres);
        }

        private int? GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdClaim, out var userId) ? userId : null;
        }

        private static SongResponse MapToResponse(Song song)
        {
            return new SongResponse
            {
                Id = song.Id,
                Title = song.Title,
                Artist = song.Artist,
                FileName = song.FileName,
                FileSizeBytes = song.FileSizeBytes,
                Duration = song.Duration,
                Genre = song.Genre,
                CreatedAt = song.CreatedAt,
                UpdatedAt = song.UpdatedAt,
                FileUrl = $"/api/music/songs/{song.Id}/stream"
            };
        }

        private static string GetContentType(string fileName)
        {
            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            return extension switch
            {
                ".mp3" => "audio/mpeg",
                ".wav" => "audio/wav",
                ".m4a" => "audio/mp4",
                ".aac" => "audio/aac",
                _ => "application/octet-stream"
            };
        }
    }
}

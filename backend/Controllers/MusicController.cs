using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using backend.Models;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using System.IO;
using System.Text.Json;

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

        // GET: api/music/youtube/search
        [HttpGet("youtube/search")]
        [AllowAnonymous] // Temporarily allow anonymous access for testing
        public async Task<ActionResult<YouTubeSearchResponse>> SearchYouTubeMusic([FromQuery] string query, [FromQuery] int maxResults = 10)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return BadRequest("Search query is required");
            }

            try
            {
                var apiKey = _configuration["YouTubeApi:ApiKey"];
                if (string.IsNullOrEmpty(apiKey) || apiKey == "YOUR_YOUTUBE_API_KEY_HERE")
                {
                    // Return mock data when API key is not configured
                    return Ok(CreateMockYouTubeResults(query, maxResults));
                }

                var httpClient = new HttpClient();
                var searchUrl = $"https://www.googleapis.com/youtube/v3/search?part=snippet&q={Uri.EscapeDataString(query)}&type=video&maxResults={maxResults}&key={apiKey}";

                var response = await httpClient.GetStringAsync(searchUrl);
                var youtubeResponse = JsonSerializer.Deserialize<YouTubeApiResponse>(response, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (youtubeResponse?.Items == null)
                {
                    return Ok(new YouTubeSearchResponse { Videos = new List<YouTubeVideo>() });
                }

                var videos = youtubeResponse.Items.Select(item => new YouTubeVideo
                {
                    VideoId = item.Id.VideoId,
                    Title = item.Snippet.Title,
                    ChannelTitle = item.Snippet.ChannelTitle,
                    ThumbnailUrl = item.Snippet.Thumbnails.Medium.Url,
                    Description = item.Snippet.Description,
                    PublishedAt = item.Snippet.PublishedAt,
                    Duration = "Unknown" // YouTube search API doesn't provide duration, would need video details API
                }).ToList();

                return Ok(new YouTubeSearchResponse
                {
                    Videos = videos,
                    TotalResults = youtubeResponse.PageInfo.TotalResults
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error searching YouTube: {ex.Message}");
            }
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

        private static YouTubeSearchResponse CreateMockYouTubeResults(string query, int maxResults)
        {
            var videos = new List<YouTubeVideo>();
            
            // Create more realistic mock results based on search query
            var searchLower = query.ToLower();
            
            if (searchLower.Contains("focus") || searchLower.Contains("study") || searchLower.Contains("concentration"))
            {
                videos.AddRange(new List<YouTubeVideo>
                {
                    new YouTubeVideo
                    {
                        VideoId = "jfKfPfyJRdk",
                        Title = "Deep Focus Music - Study Concentration",
                        ChannelTitle = "Focus Music Channel",
                        ThumbnailUrl = "https://img.youtube.com/vi/jfKfPfyJRdk/mqdefault.jpg",
                        Duration = "3:00:00",
                        Description = "Perfect focus music for studying and concentration",
                        PublishedAt = DateTime.Now.AddDays(-30)
                    },
                    new YouTubeVideo
                    {
                        VideoId = "5qap5aO4i9A",
                        Title = "Study Beats - Ambient Focus Music",
                        ChannelTitle = "Study Music Hub",
                        ThumbnailUrl = "https://img.youtube.com/vi/5qap5aO4i9A/mqdefault.jpg",
                        Duration = "2:30:00",
                        Description = "Ambient study music for deep focus",
                        PublishedAt = DateTime.Now.AddDays(-15)
                    },
                    new YouTubeVideo
                    {
                        VideoId = "DWcJFNfaw9c",
                        Title = "Concentration Music - Brain Power",
                        ChannelTitle = "Brain Power Music",
                        ThumbnailUrl = "https://img.youtube.com/vi/DWcJFNfaw9c/mqdefault.jpg",
                        Duration = "1:45:00",
                        Description = "Music to enhance concentration and focus",
                        PublishedAt = DateTime.Now.AddDays(-7)
                    },
                    new YouTubeVideo
                    {
                        VideoId = "uY3LA_FJgYU",
                        Title = "Focus Music - Alpha Waves",
                        ChannelTitle = "Alpha Waves Music",
                        ThumbnailUrl = "https://img.youtube.com/vi/uY3LA_FJgYU/mqdefault.jpg",
                        Duration = "2:15:00",
                        Description = "Alpha waves for deep focus and concentration",
                        PublishedAt = DateTime.Now.AddDays(-20)
                    }
                });
            }
            else if (searchLower.Contains("ambient") || searchLower.Contains("relax") || searchLower.Contains("peaceful"))
            {
                videos.AddRange(new List<YouTubeVideo>
                {
                    new YouTubeVideo
                    {
                        VideoId = "rUxyKA_-grg",
                        Title = "Ambient Relaxation Music",
                        ChannelTitle = "Ambient Sounds",
                        ThumbnailUrl = "https://img.youtube.com/vi/rUxyKA_-grg/mqdefault.jpg",
                        Duration = "4:00:00",
                        Description = "Peaceful ambient music for relaxation",
                        PublishedAt = DateTime.Now.AddDays(-20)
                    },
                    new YouTubeVideo
                    {
                        VideoId = "jfKfPfyJRdk",
                        Title = "Nature Sounds - Forest Ambience",
                        ChannelTitle = "Nature Sounds",
                        ThumbnailUrl = "https://img.youtube.com/vi/jfKfPfyJRdk/mqdefault.jpg",
                        Duration = "3:30:00",
                        Description = "Natural forest sounds for focus",
                        PublishedAt = DateTime.Now.AddDays(-10)
                    },
                    new YouTubeVideo
                    {
                        VideoId = "5qap5aO4i9A",
                        Title = "Rain Sounds - Relaxing Ambience",
                        ChannelTitle = "Rain Sounds",
                        ThumbnailUrl = "https://img.youtube.com/vi/5qap5aO4i9A/mqdefault.jpg",
                        Duration = "2:45:00",
                        Description = "Gentle rain sounds for relaxation",
                        PublishedAt = DateTime.Now.AddDays(-5)
                    }
                });
            }
            else if (searchLower.Contains("lofi") || searchLower.Contains("lo-fi") || searchLower.Contains("chill"))
            {
                videos.AddRange(new List<YouTubeVideo>
                {
                    new YouTubeVideo
                    {
                        VideoId = "DWcJFNfaw9c",
                        Title = "Lofi Hip Hop - Chill Study Music",
                        ChannelTitle = "Lofi Music",
                        ThumbnailUrl = "https://img.youtube.com/vi/DWcJFNfaw9c/mqdefault.jpg",
                        Duration = "1:30:00",
                        Description = "Chill lofi hip hop for studying",
                        PublishedAt = DateTime.Now.AddDays(-12)
                    },
                    new YouTubeVideo
                    {
                        VideoId = "uY3LA_FJgYU",
                        Title = "Lofi Beats - Late Night Study",
                        ChannelTitle = "Lofi Beats",
                        ThumbnailUrl = "https://img.youtube.com/vi/uY3LA_FJgYU/mqdefault.jpg",
                        Duration = "2:00:00",
                        Description = "Perfect lofi beats for late night studying",
                        PublishedAt = DateTime.Now.AddDays(-8)
                    }
                });
            }
            else
            {
                // Default results for any other search - more varied
                videos.AddRange(new List<YouTubeVideo>
                {
                    new YouTubeVideo
                    {
                        VideoId = "jfKfPfyJRdk",
                        Title = $"Focus Music - {query}",
                        ChannelTitle = "Focus Music Channel",
                        ThumbnailUrl = "https://img.youtube.com/vi/jfKfPfyJRdk/mqdefault.jpg",
                        Duration = "2:00:00",
                        Description = $"Music related to {query}",
                        PublishedAt = DateTime.Now.AddDays(-30)
                    },
                    new YouTubeVideo
                    {
                        VideoId = "5qap5aO4i9A",
                        Title = $"Study Beats - {query}",
                        ChannelTitle = "Study Music Hub",
                        ThumbnailUrl = "https://img.youtube.com/vi/5qap5aO4i9A/mqdefault.jpg",
                        Duration = "1:30:00",
                        Description = $"Study music for {query}",
                        PublishedAt = DateTime.Now.AddDays(-15)
                    },
                    new YouTubeVideo
                    {
                        VideoId = "DWcJFNfaw9c",
                        Title = $"Concentration Music - {query}",
                        ChannelTitle = "Brain Power Music",
                        ThumbnailUrl = "https://img.youtube.com/vi/DWcJFNfaw9c/mqdefault.jpg",
                        Duration = "1:45:00",
                        Description = $"Focus music inspired by {query}",
                        PublishedAt = DateTime.Now.AddDays(-7)
                    },
                    new YouTubeVideo
                    {
                        VideoId = "uY3LA_FJgYU",
                        Title = $"Ambient Sounds - {query}",
                        ChannelTitle = "Ambient Music",
                        ThumbnailUrl = "https://img.youtube.com/vi/uY3LA_FJgYU/mqdefault.jpg",
                        Duration = "3:00:00",
                        Description = $"Peaceful ambient music for {query}",
                        PublishedAt = DateTime.Now.AddDays(-20)
                    }
                });
            }

            // Limit results to requested amount
            videos = videos.Take(maxResults).ToList();

            return new YouTubeSearchResponse
            {
                Videos = videos,
                TotalResults = videos.Count
            };
        }
    }
}

using System.ComponentModel.DataAnnotations;

namespace backend.Models
{
    public class Song
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Artist { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public long FileSizeBytes { get; set; }
        public TimeSpan Duration { get; set; }
        public string Genre { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation property
        public User? User { get; set; }
    }

    // DTOs for API requests/responses
    public class CreateSongRequest
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        [StringLength(100)]
        public string Artist { get; set; } = string.Empty;
        
        [StringLength(50)]
        public string Genre { get; set; } = string.Empty;
    }

    public class UpdateSongRequest
    {
        [StringLength(200)]
        public string? Title { get; set; }
        
        [StringLength(100)]
        public string? Artist { get; set; }
        
        [StringLength(50)]
        public string? Genre { get; set; }
    }

    public class SongResponse
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Artist { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public long FileSizeBytes { get; set; }
        public TimeSpan Duration { get; set; }
        public string Genre { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string FileUrl { get; set; } = string.Empty;
    }

    public class SearchSongsRequest
    {
        public string? Query { get; set; }
        public string? Genre { get; set; }
        public string? Artist { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }

    public class SearchSongsResponse
    {
        public List<SongResponse> Songs { get; set; } = new();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }
}

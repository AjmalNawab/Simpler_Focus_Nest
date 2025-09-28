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

    // YouTube API Models
    public class YouTubeSearchRequest
    {
        public string Query { get; set; } = string.Empty;
        public int MaxResults { get; set; } = 10;
    }

    public class YouTubeSearchResponse
    {
        public List<YouTubeVideo> Videos { get; set; } = new();
        public int TotalResults { get; set; }
    }

    public class YouTubeVideo
    {
        public string VideoId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string ChannelTitle { get; set; } = string.Empty;
        public string ThumbnailUrl { get; set; } = string.Empty;
        public string Duration { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime PublishedAt { get; set; }
    }

    // YouTube API Response Models
    public class YouTubeApiResponse
    {
        public List<YouTubeApiItem> Items { get; set; } = new();
        public YouTubeApiPageInfo PageInfo { get; set; } = new();
    }

    public class YouTubeApiItem
    {
        public YouTubeApiSnippet Snippet { get; set; } = new();
        public YouTubeApiId Id { get; set; } = new();
    }

    public class YouTubeApiSnippet
    {
        public string Title { get; set; } = string.Empty;
        public string ChannelTitle { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime PublishedAt { get; set; }
        public YouTubeApiThumbnails Thumbnails { get; set; } = new();
    }

    public class YouTubeApiThumbnails
    {
        public YouTubeApiThumbnail Medium { get; set; } = new();
    }

    public class YouTubeApiThumbnail
    {
        public string Url { get; set; } = string.Empty;
    }

    public class YouTubeApiId
    {
        public string VideoId { get; set; } = string.Empty;
    }

    public class YouTubeApiPageInfo
    {
        public int TotalResults { get; set; }
    }
}
